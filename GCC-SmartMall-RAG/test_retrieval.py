
from pinecone import Pinecone, EmbedQuery

from app.config import settings


def search_documents(question, namespace="policies"):

    pc = Pinecone(
        api_key=settings.PINECONE_API_KEY
    )

    index = pc.index(
        settings.PINECONE_INDEX_NAME
    )

    response = index.documents.search(
        namespace=namespace,
        top_k=2,
        score_by=[
            EmbedQuery(
                field="chunk_text",
                query=question
            )
        ],
        include_fields=["chunk_text", "title"]
    )

    print("\nSearch Question:", question)
    print("\nRetrieved Documents:")

    for match in response.matches:

        print("\n-------------------------")
        print("Document ID:", match.id)
        print("Similarity Score:", match.score)
        print("Title:", match.title)
        print("Content:", match.chunk_text)


if __name__ == "__main__":

    question = "I lost my wallet. Where should I go?"

    search_documents(question)
