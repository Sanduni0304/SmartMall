
from pinecone import Pinecone, EmbedQuery, TextQuery

from app.config import settings


QUESTION = "What parking rules should visitors follow?"

NAMESPACE = "policies"

SEARCH_TOP_K = 5


pc = Pinecone(api_key=settings.PINECONE_API_KEY)

index = pc.index(settings.PINECONE_INDEX_NAME)


print("\n========== SEMANTIC SEARCH ==========\n")

semantic_response = index.documents.search(
    namespace=NAMESPACE,
    top_k=SEARCH_TOP_K,
    score_by=[
        EmbedQuery(
            field="chunk_text",
            query=QUESTION
        )
    ],
    include_fields=[
        "chunk_text",
        "title",
        "category",
        "source",
        "page"
    ]
)

for rank, match in enumerate(semantic_response.matches, start=1):

    print(f"Rank: {rank}")
    print(f"ID: {match.id}")
    print(f"Score: {match.score}")
    print(f"Title: {getattr(match, 'title', '')}")
    print(f"Content: {getattr(match, 'chunk_text', '')}")
    print("-" * 60)


print("\n========== BM25 SEARCH ==========\n")

bm25_response = index.documents.search(
    namespace=NAMESPACE,
    top_k=SEARCH_TOP_K,
    score_by=[
        TextQuery(
            query=QUESTION,
            fields=["chunk_text"]
        )
    ],
    include_fields=[
        "chunk_text",
        "title",
        "category",
        "source",
        "page"
    ]
)

for rank, match in enumerate(bm25_response.matches, start=1):

    print(f"Rank: {rank}")
    print(f"ID: {match.id}")
    print(f"Score: {match.score}")
    print(f"Title: {getattr(match, 'title', '')}")
    print(f"Content: {getattr(match, 'chunk_text', '')}")
    print("-" * 60)
