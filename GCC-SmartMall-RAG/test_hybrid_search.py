
from pinecone import Pinecone, EmbedQuery, TextQuery
from app.config import settings

pc = Pinecone(api_key=settings.PINECONE_API_KEY)
index = pc.index(settings.PINECONE_INDEX_NAME)

namespaces = ["policies", "guides", "mall-info", "security"]

questions = [
    "What should I do if I notice smoke?",
    "How should visitors behave in the food court?"
]

for question in questions:

    print("\n" + "=" * 70)
    print("QUESTION:", question)
    print("=" * 70)

    for namespace in namespaces:

        print(f"\n######## NAMESPACE: {namespace} ########")

        searches = [
            (
                "SEMANTIC",
                EmbedQuery(field="chunk_text", query=question)
            ),
            (
                "BM25",
                TextQuery(query=question, fields=["chunk_text"])
            )
        ]

        for method_name, method in searches:

            response = index.documents.search(
                namespace=namespace,
                top_k=3,
                score_by=[method],
                include_fields=[
                    "chunk_text",
                    "title",
                    "category"
                ]
            )

            print(f"\n--- {method_name} ---")

            for rank, doc in enumerate(response.matches, start=1):

                print(f"\nRank: {rank}")
                print("ID:", doc.id)
                print("Score:", doc.score)
                print("Text:", doc.chunk_text)
