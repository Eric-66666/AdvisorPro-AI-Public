import json
import os
from datetime import datetime, timezone
from typing import Any

from fastapi import FastAPI, HTTPException
from openai import OpenAI, OpenAIError
from pydantic import BaseModel, Field
from dotenv import load_dotenv

from app.rag import ingest_document, query_documents
from app.rag_models import (
    RagIngestRequest,
    RagIngestResponse,
    RagQueryRequest,
    RagQueryResponse,
)


load_dotenv()

app = FastAPI(
    title="AdvisorPro AI Service",
    version="0.1.0",
)


class ClientSummaryRequest(BaseModel):
    clientProfile: dict[str, Any]
    portfolioSummary: dict[str, Any]
    assetBreakdown: list[dict[str, Any]]
    investments: list[dict[str, Any]]


class ClientSummaryResponse(BaseModel):
    summary: str
    keyInsights: list[str] = Field(default_factory=list)
    riskWarnings: list[str] = Field(default_factory=list)
    suggestedNextSteps: list[str] = Field(default_factory=list)
    generatedAt: datetime


@app.get("/health")
def health() -> dict[str, str]:
    return {"status": "ok"}


@app.post("/llm/client-summary", response_model=ClientSummaryResponse)
def create_client_summary(request: ClientSummaryRequest) -> ClientSummaryResponse:
    api_key = os.getenv("OPENAI_API_KEY")
    if not api_key:
        raise HTTPException(
            status_code=503,
            detail="AI service is not configured. Set OPENAI_API_KEY in the runtime environment.",
        )

    model = os.getenv("OPENAI_MODEL", "gpt-4.1-mini")
    base_url = os.getenv("OPENAI_BASE_URL") or None
    client = OpenAI(api_key=api_key, base_url=base_url)

    prompt_payload = {
        "clientProfile": request.clientProfile,
        "portfolioSummary": request.portfolioSummary,
        "assetBreakdown": request.assetBreakdown,
        "investments": request.investments,
    }

    try:
        completion = client.chat.completions.create(
            model=model,
            temperature=0,
            response_format={"type": "json_object"},
            messages=[
                {
                    "role": "system",
                    "content": (
                        "You are an assistant for financial advisors. "
                        "Generate concise, factual client portfolio summaries. "
                        "Use only the information provided in the user message. "
                        "Do not invent client details, holdings, risks, preferences, or performance. "
                        "Do not assume a currency unless it is explicitly provided in the input data. "
                        "If no currency is provided, describe amounts without currency symbols or refer "
                        "to them as monetary units. "
                        "If information is insufficient, state that clearly in the relevant JSON field. "
                        "Do not provide personalized financial advice or guarantee outcomes. "
                        "Return only valid JSON with these keys: summary, keyInsights, "
                        "riskWarnings, suggestedNextSteps. The list fields must be arrays of strings."
                    ),
                },
                {
                    "role": "user",
                    "content": json.dumps(prompt_payload, default=str),
                },
            ],
        )
    except OpenAIError as exc:
        raise HTTPException(
            status_code=502,
            detail="AI provider request failed.",
        ) from exc

    message_content = completion.choices[0].message.content
    if not message_content:
        raise HTTPException(
            status_code=502,
            detail="AI provider returned an empty response.",
        )

    try:
        parsed = json.loads(message_content)
        return ClientSummaryResponse(
            summary=parsed["summary"],
            keyInsights=parsed.get("keyInsights", []),
            riskWarnings=parsed.get("riskWarnings", []),
            suggestedNextSteps=parsed.get("suggestedNextSteps", []),
            generatedAt=datetime.now(timezone.utc),
        )
    except (json.JSONDecodeError, KeyError, TypeError, ValueError) as exc:
        raise HTTPException(
            status_code=502,
            detail="AI provider returned a malformed summary response.",
        ) from exc


@app.post("/rag/documents/ingest", response_model=RagIngestResponse)
def ingest_rag_document(request: RagIngestRequest) -> RagIngestResponse:
    return ingest_document(request)


@app.post("/rag/query", response_model=RagQueryResponse)
def query_rag_documents(request: RagQueryRequest) -> RagQueryResponse:
    return query_documents(request)
