
from app.rag.document_loader import load_pdf
from app.rag.text_splitter import split_documents
from app.rag.vector_store import store_documents


def main():

    # Step 1: Load PDF
    documents = load_pdf("documents/policies/sample_policy.pdf")

    # Step 2: Split into chunks
    chunks = split_documents(documents)

    # Step 3: Store chunks in Pinecone
    store_documents(chunks, namespace="policies")


if __name__ == "__main__":
    main()
