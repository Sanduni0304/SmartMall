# GCC SmartMall RAG

An AI-powered customer assistance system for GCC SmartMall using Retrieval-Augmented Generation (RAG).

The system answers customer questions using mall-related documents stored in Pinecone and generates responses using OpenAI.

## Technologies

- Python
- FastAPI
- LangChain
- Pinecone
- OpenAI
- Uvicorn

## Setup

### 1. Clone the repository

```bash
git clone <YOUR_REPOSITORY_URL>
cd GCC-SmartMall-RAG
```

### 2. Create a virtual environment

```bash
python -m venv .venv
.venv\Scripts\activate
```

### 3. Install dependencies

```bash
pip install -r requirements.txt
```

### 4. Configure environment variables

Create a `.env` file in the project root:

```env
OPENAI_API_KEY=your_openai_api_key
PINECONE_API_KEY=your_pinecone_api_key
PINECONE_INDEX_NAME=gcc-smartmall-knowledge
OPENAI_CHAT_MODEL=gpt-4o-mini
OPENAI_EMBEDDING_MODEL=text-embedding-3-small
```

### 5. Run the application

```bash
uvicorn main:app --reload
```

### 6. Open API documentation

http://127.0.0.1:8000/docs

## Important

- Keep your `.env` file private. Never upload API keys to GitHub.
- Pinecone is cloud-hosted. Use authorized credentials to access the shared knowledge base.
- The FastAPI application runs locally during development.

## Project

**GCC SmartMall – AI Customer Assistant**

## testing
http://localhost:8000/docs