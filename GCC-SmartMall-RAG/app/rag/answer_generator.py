
from langchain_openai import ChatOpenAI

from app.config import settings
from pinecone import Pinecone, EmbedQuery


def generate_answer(question, namespace="policies"):

    # Connect to Pinecone
    pc = Pinecone(
        api_key=settings.PINECONE_API_KEY
    )

    index = pc.index(
        settings.PINECONE_INDEX_NAME
    )

    # Retrieve relevant documents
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

    # Build context
    context = ""

    for match in response.matches:
        context += match.chunk_text + "\n\n"

    if not context.strip():
        return "Sorry, I couldn't find relevant information."

    # Initialize LLM
    llm = ChatOpenAI(
        model=settings.OPENAI_CHAT_MODEL,
        api_key=settings.OPENAI_API_KEY,
        temperature=0
    )

    # Prepare prompt
    prompt = f"""
    You are the GCC SmartMall customer assistant.

    Answer the customer's question using ONLY
    the information provided in the context.

    Do not invent information.

    If the answer is not available in the context,
    clearly say that you don't have that information.

    Context:
    {context}

    Customer Question:
    {question}

    Answer:
    """

    # Generate answer
    result = llm.invoke(prompt)

    return result.content
