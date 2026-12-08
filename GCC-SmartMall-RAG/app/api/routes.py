
import os
import tempfile
from pathlib import Path
from pydantic import BaseModel
from enum import Enum
from fastapi import APIRouter, HTTPException, UploadFile, File, Form

from app.rag.answer_generator import generate_answer
from app.rag.document_loader import load_pdf
from app.rag.text_splitter import split_documents
from app.rag.vector_store import store_documents, ALLOWED_NAMESPACES

router = APIRouter()


class QuestionRequest(BaseModel):
    question: str
    
class DocumentNamespace(str, Enum):
    policies = "policies"
    guides = "guides"
    mall_info = "mall-info"
    security = "security"


@router.post("/ask")
def ask_question(request: QuestionRequest):

    try:
        answer = generate_answer(request.question)

        return {
            "question": request.question,
            "answer": answer
        }

    except Exception:
        raise HTTPException(
            status_code=500,
            detail="Unable to generate an AI answer."
        )


@router.post("/upload-pdf")
def upload_pdf(
    file: UploadFile = File(...),
    namespace: DocumentNamespace = Form(...),
    title: str = Form(None)
):

    temp_path = None

    try:
        # Validate file extension
        if Path(file.filename or "").suffix.lower() != ".pdf":
            raise HTTPException(
                status_code=400,
                detail="Only PDF files are allowed."
            )

        # Validate namespace
        if namespace not in ALLOWED_NAMESPACES:
            raise HTTPException(
                status_code=400,
                detail=f"Invalid namespace. Allowed: {sorted(ALLOWED_NAMESPACES)}"
            )

        # Read uploaded file
        file_content = file.file.read()

        if not file_content.startswith(b"%PDF-"):
            raise HTTPException(
                status_code=400,
                detail="Invalid PDF file."
            )

        if len(file_content) > 10 * 1024 * 1024:
            raise HTTPException(
                status_code=413,
                detail="PDF file must be 10 MB or smaller."
            )

        # Generate document title
        document_title = (
            title.strip()
            if title and title.strip()
            else Path(file.filename).stem
        )

        # Save PDF temporarily
        with tempfile.NamedTemporaryFile(
            delete=False,
            suffix=".pdf"
        ) as temp_file:

            temp_file.write(file_content)
            temp_path = temp_file.name

        # Extract PDF content
        documents = load_pdf(temp_path)

        if not documents:
            raise HTTPException(
                status_code=400,
                detail="No readable content found in the PDF."
            )

        # Split into chunks
        chunks = split_documents(documents)

        if not chunks:
            raise HTTPException(
                status_code=400,
                detail="Unable to create document chunks."
            )

        # Upload chunks to Pinecone
        response = store_documents(
            chunks=chunks,
            title=document_title,
            category=namespace.value,
            namespace=namespace.value
        )

        return {
            "message": "PDF uploaded successfully!",
            "filename": file.filename,
            "title": document_title,
            "namespace": namespace,
            "total_pages": len(documents),
            "total_chunks": len(chunks),
            "uploaded_count": response.upserted_count
        }

    except HTTPException:
        raise

    except Exception as e:
        print(f"PDF upload error: {e}")

        raise HTTPException(
            status_code=500,
            detail="Unable to process and upload PDF."
        )

    finally:
        if temp_path and os.path.exists(temp_path):
            os.remove(temp_path)

        file.file.close()
