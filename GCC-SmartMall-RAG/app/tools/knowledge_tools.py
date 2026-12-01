
from langchain_core.tools import tool
from pinecone import Pinecone, EmbedQuery

from app.config import settings


@tool
def search_mall_documents(question: str) -> str:
    """
    Search GCC SmartMall documents stored in Pinecone.

    Use this tool for questions about:
    - Mall policies
    - Customer guidelines
    - Terms and conditions
    - Parking rules and regulations
    - Other mall-related document information
    """

    pc = Pinecone(api_key=settings.PINECONE_API_KEY)
    index = pc.index(settings.PINECONE_INDEX_NAME)

    response = index.documents.search(
        namespace="policies",
        top_k=3,
        score_by=[
            EmbedQuery(
                field="chunk_text",
                query=question
            )
        ],
        include_fields=["chunk_text", "title"]
    )

    if not response.matches:
        return "No relevant mall documents were found in Pinecone."

    results = []

    for match in response.matches:
        title = getattr(match, "title", "Untitled document")
        chunk = getattr(match, "chunk_text", "")

        if chunk:
            results.append(
                f"Document: {title}\nInformation: {chunk}"
            )

    if not results:
        return "No relevant document content was found."

    return "\n\n".join(results)
