import os
from datetime import datetime, timezone
from pathlib import Path

from fastapi import HTTPException
from langchain_chroma import Chroma
from langchain_core.documents import Document
from langchain_openai import ChatOpenAI, OpenAIEmbeddings
from langchain_text_splitters import RecursiveCharacterTextSplitter

from app.rag_models import (
    RagIngestRequest,
    RagIngestResponse,
    RagQueryRequest,
    RagQueryResponse,
    RagSource,
)


COLLECTION_NAME = "advisorpro_documents"
CHROMA_DIR = Path(__file__).resolve().parents[1] / "chroma_db"
DEFAULT_EMBEDDING_MODEL = "text-embedding-3-small"


def require_openai_api_key() -> str:
    api_key = os.getenv("OPENAI_API_KEY")
    if not api_key:
        raise HTTPException(
            status_code=503,
            detail="AI service is not configured. Set OPENAI_API_KEY in the runtime environment.",
        )

    return api_key


def get_embeddings() -> OpenAIEmbeddings:
    api_key = require_openai_api_key()
    model = os.getenv("OPENAI_EMBEDDING_MODEL", DEFAULT_EMBEDDING_MODEL)
    base_url = os.getenv("OPENAI_BASE_URL") or None

    return OpenAIEmbeddings(
        api_key=api_key,
        model=model,
        base_url=base_url,
    )


def get_chat_model() -> ChatOpenAI:
    api_key = require_openai_api_key()
    model = os.getenv("OPENAI_MODEL", "gpt-4.1-mini")
    base_url = os.getenv("OPENAI_BASE_URL") or None

    return ChatOpenAI(
        api_key=api_key,
        model=model,
        base_url=base_url,
        temperature=0,
    )


def get_vector_store() -> Chroma:
    return Chroma(
        collection_name=COLLECTION_NAME,
        embedding_function=get_embeddings(),
        persist_directory=str(CHROMA_DIR),
    )


def ingest_document(request: RagIngestRequest) -> RagIngestResponse:
    if not request.text.strip():
        raise HTTPException(status_code=400, detail="Document text must not be empty.")

    splitter = RecursiveCharacterTextSplitter(
        chunk_size=800,
        chunk_overlap=120,
    )
    chunks = splitter.split_text(request.text)

    documents: list[Document] = []
    ids: list[str] = []

    for index, chunk in enumerate(chunks):
        documents.append(
            Document(
                page_content=chunk,
                metadata={
                    "documentId": request.documentId,
                    "clientId": request.clientId,
                    "advisorId": request.advisorId,
                    "sourceTitle": request.sourceTitle,
                    "chunkIndex": index,
                },
            )
        )
        ids.append(f"{request.documentId}:{index}")

    try:
        vector_store = get_vector_store()
        vector_store.add_documents(documents, ids=ids)
    except Exception as exc:
        raise HTTPException(
            status_code=502,
            detail="RAG provider failed while ingesting document.",
        ) from exc

    return RagIngestResponse(
        documentId=request.documentId,
        chunksStored=len(documents),
        sourceTitle=request.sourceTitle,
    )


def query_documents(request: RagQueryRequest) -> RagQueryResponse:
    if not request.question.strip():
        raise HTTPException(status_code=400, detail="Question must not be empty.")

    try:
        vector_store = get_vector_store()
        docs = vector_store.similarity_search(
            request.question,
            k=request.topK,
            # Restrict retrieval to documents owned by the current advisor and client.
            filter={
                "$and": [
                    {"advisorId": {"$eq": request.advisorId}},
                    {"clientId": {"$eq": request.clientId}},
                ]
            },
        )
    except Exception as exc:
        raise HTTPException(
            status_code=502,
            detail="RAG provider failed while retrieving document context.",
        ) from exc

    generated_at = datetime.now(timezone.utc)
    if not docs:
        return RagQueryResponse(
            answer="No relevant document context was found for this client.",
            sources=[],
            generatedAt=generated_at,
        )

    context = "\n\n".join(
        f"Source {index + 1}: {doc.page_content}"
        for index, doc in enumerate(docs)
    )

    try:
        chat_model = get_chat_model()
        response = chat_model.invoke(
            [
                (
                    "system",
                    "You answer advisor document questions using only the retrieved context. "
                    "If the context does not contain enough information, say that the document "
                    "context does not provide enough information. Do not infer currencies, dates, "
                    "or financial assumptions that are not present in the retrieved document context. "
                    "Do not use outside knowledge.",
                ),
                (
                    "user",
                    f"Question:\n{request.question}\n\nRetrieved context:\n{context}",
                ),
            ]
        )
    except Exception as exc:
        raise HTTPException(
            status_code=502,
            detail="AI provider request failed during RAG answer generation.",
        ) from exc

    sources = [
        RagSource(
            documentId=str(doc.metadata.get("documentId", "")),
            sourceTitle=str(doc.metadata.get("sourceTitle", "")),
            chunkIndex=int(doc.metadata.get("chunkIndex", 0)),
        )
        for doc in docs
    ]

    return RagQueryResponse(
        answer=str(response.content),
        sources=sources,
        generatedAt=generated_at,
    )
