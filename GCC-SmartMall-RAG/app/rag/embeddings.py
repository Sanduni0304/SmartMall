from langchain_openai import OpenAIEmbeddings

from app.config import settings


def get_embedding_model():

    if not settings.OPENAI_API_KEY:
        raise ValueError("OpenAI API key is missing!")

    embedding_model = OpenAIEmbeddings(
        model=settings.OPENAI_EMBEDDING_MODEL,
        api_key=settings.OPENAI_API_KEY
    )

    return embedding_model