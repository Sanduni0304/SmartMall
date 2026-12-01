import os
from dotenv import load_dotenv

load_dotenv()


class Settings:

    OPENAI_API_KEY = os.getenv("OPENAI_API_KEY")

    PINECONE_API_KEY = os.getenv("PINECONE_API_KEY")

    PINECONE_INDEX_NAME = os.getenv(
        "PINECONE_INDEX_NAME",
        "gcc-smartmall-knowledge"
    )

    OPENAI_CHAT_MODEL = os.getenv(
        "OPENAI_CHAT_MODEL",
        "gpt-4o-mini"
    )

    OPENAI_EMBEDDING_MODEL = os.getenv(
        "OPENAI_EMBEDDING_MODEL",
        "text-embedding-3-small"
    )


settings = Settings()