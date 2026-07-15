from datetime import datetime
from typing import Any

from pydantic import BaseModel, Field


class RagIngestRequest(BaseModel):
    documentId: str
    clientId: str
    advisorId: str
    sourceTitle: str
    text: str


class RagIngestResponse(BaseModel):
    documentId: str
    chunksStored: int
    sourceTitle: str


class RagQueryRequest(BaseModel):
    question: str
    clientId: str
    advisorId: str
    topK: int = Field(default=4, ge=1, le=10)


class RagSource(BaseModel):
    documentId: str
    sourceTitle: str
    chunkIndex: int


class RagQueryResponse(BaseModel):
    answer: str
    sources: list[RagSource] = Field(default_factory=list)
    generatedAt: datetime


Metadata = dict[str, Any]
