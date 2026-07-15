# AdvisorPro AI Service

Local FastAPI service for AdvisorPro AI features. It provides a health endpoint, an LLM-powered client summary endpoint, and Phase 2A single-turn RAG document Q&A.

## Setup

From the repository root:

```powershell
cd ai-service
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
```

Key packages include FastAPI, OpenAI, LangChain, LangChain OpenAI, LangChain Chroma, and ChromaDB.

Set runtime environment variables. Do not commit real secrets.

```powershell
$env:OPENAI_API_KEY="your_openai_api_key_here"
$env:OPENAI_MODEL="gpt-4o-mini"
$env:OPENAI_EMBEDDING_MODEL="text-embedding-3-small"
```

For OpenAI-compatible providers, optionally set:

```powershell
$env:OPENAI_BASE_URL="https://your-compatible-provider.example/v1"
```

## Run

```powershell
uvicorn app.main:app --reload --port 8001
```

## Health Check

```powershell
curl http://localhost:8001/health
```

Expected response:

```json
{"status":"ok"}
```

## Client Summary

```powershell
curl -X POST http://localhost:8001/llm/client-summary `
  -H "Content-Type: application/json" `
  -d '{
    "clientProfile": {
      "name": "Example Client",
      "riskLevel": "Balanced",
      "investmentPreferences": "Long-term diversified growth"
    },
    "portfolioSummary": {
      "totalValue": 125000,
      "totalProfitLoss": 8200
    },
    "assetBreakdown": [
      { "assetType": "Stock", "totalValue": 75000 },
      { "assetType": "ETF", "totalValue": 50000 }
    ],
    "investments": [
      {
        "assetType": "Stock",
        "symbol": "MSFT",
        "units": 50,
        "averagePrice": 300,
        "currentPrice": 420
      }
    ]
  }'
```

The service returns:

```json
{
  "summary": "...",
  "keyInsights": ["..."],
  "riskWarnings": ["..."],
  "suggestedNextSteps": ["..."],
  "generatedAt": "2026-07-03T12:00:00Z"
}
```

If `OPENAI_API_KEY` is not set, the endpoint returns a controlled configuration error.

## RAG Document Ingest

RAG v1 stores local generated vector data in `ai-service/chroma_db`. This folder should not contain secrets. The Chroma collection name is `advisorpro_documents`.

```powershell
curl -X POST http://localhost:8001/rag/documents/ingest `
  -H "Content-Type: application/json" `
  -d '{
    "documentId": "doc-001",
    "clientId": "client-123",
    "advisorId": "advisor-456",
    "sourceTitle": "Investment Policy.md",
    "text": "The client has a balanced mandate with emphasis on diversification. Main risks include equity market volatility and concentration risk."
  }'
```

Expected response:

```json
{
  "documentId": "doc-001",
  "chunksStored": 1,
  "sourceTitle": "Investment Policy.md"
}
```

## RAG Query

```powershell
curl -X POST http://localhost:8001/rag/query `
  -H "Content-Type: application/json" `
  -d '{
    "question": "What are the main risks mentioned in this document?",
    "clientId": "client-123",
    "advisorId": "advisor-456",
    "topK": 4
  }'
```

The service returns:

```json
{
  "answer": "...",
  "sources": [
    {
      "documentId": "doc-001",
      "sourceTitle": "Investment Policy.md",
      "chunkIndex": 0
    }
  ],
  "generatedAt": "2026-07-08T12:00:00Z"
}
```

RAG v1 is single-turn only. It does not include conversation memory, chat history, file upload, document deletion, or .NET integration yet.
