
from pinecone import Pinecone

from app.config import settings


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


def store_documents(chunks, namespace="policies"):

    index = get_pinecone_index()

    documents = []

    for i, chunk in enumerate(chunks):

        document = {
            "_id": f"sample-policy-{i}",
            "chunk_text": chunk.page_content,
            "title": "GCC SmartMall Sample Customer Policy"
        }

        documents.append(document)

    response = index.documents.upsert(
        namespace=namespace,
        documents=documents
    )

    print("Successfully uploaded documents!")
    print("Uploaded count:", response.upserted_count)

    return index
