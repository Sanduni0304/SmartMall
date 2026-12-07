
from uuid import uuid4

from pinecone import Pinecone

from app.config import settings


# Supported Pinecone namespaces
ALLOWED_NAMESPACES = {
    "policies",
    "guides",
    "mall-info",
    "security"
}


def get_pinecone_index():

    if not settings.PINECONE_API_KEY:
        raise ValueError("Pinecone API key is missing!")

    pc = Pinecone(
        api_key=settings.PINECONE_API_KEY
    )

    index = pc.index(
        settings.PINECONE_INDEX_NAME
    )

    print("Successfully connected to Pinecone Document Index!")

    return index


def store_documents(
    chunks,
    title,
    category,
    namespace
):

    # Validate namespace
    if namespace not in ALLOWED_NAMESPACES:
        raise ValueError(
            f"Invalid namespace: {namespace}. "
            f"Allowed namespaces: {ALLOWED_NAMESPACES}"
        )

    if not chunks:
        raise ValueError("No document chunks available to upload.")

    index = get_pinecone_index()

    documents = []

    # Generate a unique ID for this uploaded PDF
    document_id = str(uuid4())

    for i, chunk in enumerate(chunks):

        document = {
            "_id": f"{document_id}-{i}",
            "chunk_text": chunk.page_content,
            "title": title,
            "category": category,
            "source": chunk.metadata.get("source", ""),
            "page": chunk.metadata.get("page", 0)
        }

        documents.append(document)

    # Upload document chunks to the selected namespace
    response = index.documents.upsert(
        namespace=namespace,
        documents=documents
    )

    print("Successfully uploaded documents!")
    print("Document ID:", document_id)
    print("Document title:", title)
    print("Category:", category)
    print("Namespace:", namespace)
    print("Uploaded count:", response.upserted_count)

    return response
