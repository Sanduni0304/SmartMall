
from pinecone import Pinecone, EmbedQuery, TextQuery

from app.config import settings
from app.tools.knowledge_tools import reciprocal_rank_fusion


QUESTION = "What parking rules should visitors follow?"
NAMESPACE = "policies"

SEARCH_TOP_K = 5

pc = Pinecone(api_key=settings.PINECONE_API_KEY)
index = pc.index(settings.PINECONE_INDEX_NAME)

include_fields = [
    "chunk_text",
    "title",
    "category",
    "source",
    "page"
]

# 1. Semantic Search
semantic_response = index.documents.search(
    namespace=NAMESPACE,
    top_k=SEARCH_TOP_K,
    score_by=[
        EmbedQuery(
            field="chunk_text",
            query=QUESTION
        )
    ],
    include_fields=include_fields
)

# 2. BM25 Search
bm25_response = index.documents.search(
    namespace=NAMESPACE,
    top_k=SEARCH_TOP_K,
    score_by=[
        TextQuery(
            query=QUESTION,
            fields=["chunk_text"]
        )
    ],
    include_fields=include_fields
)

# 3. Combine both retrieval results
search_results = {
    NAMESPACE: {
        "semantic": semantic_response.matches,
        "bm25": bm25_response.matches
    }
}

# 4. Apply the actual production RRF function
final_results = reciprocal_rank_fusion(search_results)

# 5. Display final ranking
print("\n========== FINAL RRF RESULTS ==========\n")

for rank, result in enumerate(final_results, start=1):

    print(f"Rank: {rank}")
    print(f"ID: {result['id']}")
    print(f"RRF Score: {result['score']:.5f}")
    print(f"Title: {result['title']}")
    print(f"Category: {result['category']}")
    print(f"Namespace: {result['namespace']}")
    print(f"Matched Methods: {result['matched_methods']}")
    print(f"Content: {result['chunk_text']}")
    print("-" * 60)
