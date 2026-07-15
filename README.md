# AdvisorPro-AI - AI-Powered Financial Advisory Management Platform

AdvisorPro is a full-stack financial advisory management system built with **ASP.NET Core Web API (.NET 8)** and **Angular**.

The application simulates an internal platform used by financial advisors to manage **clients, investments, and portfolio summaries** with proper **authentication, authorization, and data isolation**.

AdvisorPro-AI extends the original project with a Python FastAPI AI service, demonstrating how **LLM** functionality can be integrated into an existing **.NET + Angular** enterprise-style application while preserving the .NET backend as the security boundary.

## Key Features

### Authentication & Authorization
- JWT authentication with refresh tokens
- Role-based authorization (**Admin / Advisor**)
- Automatic token refresh via Angular HTTP interceptor
- Angular route guards for protected pages

### Client Management
- Advisors can manage **their own clients** (CRUD)
- Admin users can access **all clients**
- Strong data isolation enforced on the server side

### Investment Management
- Manage investments per client
- Support for different asset types (Stock, ETF, Bond, etc.)
- Calculated position value and profit/loss

### Portfolio Summary
- Aggregated portfolio overview per client
- Total value and profit/loss calculation
- Asset allocation breakdown (pie chart)
- Handles edge cases (e.g. zero investments)

### AI Assistant
- OpenAI-powered structured client summaries
- Client-scoped document Q&A using RAG
- Source-cited answers
- Angular calls only the ASP.NET Core backend
- Python FastAPI AI service remains internal

### User Management (Admin)
- Admin-only user overview
- Role-based access control

## Tech Stack

**Backend**
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- ASP.NET Core Identity
- JWT Authentication + Refresh Tokens
- SQL Server
- Layered architecture inspired by Clean Architecture principles (**Api / Core / Infrastructure**)

**Backend / AI Integration**
- Python FastAPI
- OpenAI API
- OpenAI embeddings
- OpenAI Python SDK
- LangChain
- Chroma
- Environment-based secret configuration with `.env`

**Frontend**
- Angular
- Angular Material
- Reactive Forms
- Route Guards & HTTP Interceptors
- Chart.js (via ng2-charts)

## AI Architecture

```text
Angular -> ASP.NET Core API -> Python FastAPI AI Service -> OpenAI / Chroma
```

- ASP.NET Core remains the security and authorization boundary
- Python handles LLM and RAG processing
- Chroma stores local vector data for RAG

## Project Structure

```text
AdvisorPro-AI
├── AdvisorPro.Api
│   ├── Controllers
│   ├── Security
│   ├── Seed
│   ├── Program.cs
│   ├── appsettings.example.json
│   └── advisorpro-web               // Angular frontend
├── AdvisorPro.Core
│   ├── Domain
│   ├── DTO
│   ├── Interfaces
│   └── Enums
├── AdvisorPro.Infrastructure
│   ├── Data
│   ├── Migrations
│   └── Services
└── ai-service
    ├── app
    ├── requirements.txt
    └── .env.example
```

## Security Design

- User identity is derived from JWT claims
- All data access is validated against the authenticated user
- Unauthorized access returns 404 to prevent data leakage
- Tokens are short-lived with refresh token renewal
- Python does not receive user JWTs
- Python does not make authorization decisions
- ASP.NET Core verifies identity, role, and client access before calling Python
- RAG retrieval is scoped by `advisorId` and `clientId` metadata
- Local Chroma database is ignored by Git
- OpenAI API key is loaded from local `ai-service/.env` and not committed

## Configuration & Secrets

This repository does **not** include sensitive information such as real database connection strings or JWT secret keys.

To run the project locally:

1. Copy:
   - `AdvisorPro.Api/appsettings.example.json`
   to:
   - `AdvisorPro.Api/appsettings.json`

2. Update the following values in `appsettings.json`:
   - `ConnectionStrings:DefaultConnection`
   - `Jwt:Key`

For the AI service:

1. Copy:
   - `ai-service/.env.example`
   to:
   - `ai-service/.env`

2. Update the following values in `ai-service/.env`:
   - `OPENAI_API_KEY`
   - `OPENAI_MODEL` (optional)
   - `OPENAI_EMBEDDING_MODEL` (optional)

3. Do not commit `.env`.

The `ai-service/chroma_db` folder is local generated vector data for RAG and is not committed.

## Getting Started (Development)

### Backend

1. Make sure SQL Server (LocalDB or SQL Server Express) is available
2. Apply Entity Framework Core migrations
3. Start the API

The ASP.NET Core app reads `AiService:BaseUrl` for the Python AI service. For local development, configure it as `http://localhost:8001` in `AdvisorPro.Api/appsettings.json` or rely on the local fallback if present in `Program.cs`.

### AI Service

From the AI service directory:

```powershell
cd ai-service
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8001
```

### Frontend

From the Angular project directory:
```bash
cd AdvisorPro.Api/advisorpro-web
npm install
ng serve
```

Then open:
- http://localhost:4200

To use AI/RAG features locally, run all three services:
- Python ai-service on port 8001
- ASP.NET Core API
- Angular frontend

## Demo Flow

1. Start the Python AI service
2. Start the ASP.NET Core API
3. Start the Angular frontend
4. Login as advisor
5. Open an existing client
6. Generate an AI client summary
7. Ingest a client document
8. Ask a document question
9. View the answer and sources

## Roadmap

- Markdown/TXT file upload
- PDF ingestion
- Document list/delete
- Conversation memory for follow-up questions
- Docker Compose local orchestration

## Screenshots

### Login
![Login](docs/screenshots/Login.png)

### Clients
![Clients](docs/screenshots/Clients.png)

### Investments
![Investments](docs/screenshots/Investments.png)

### Portfolio
![Portfolio](docs/screenshots/Portfolio.png)

### Users (Admin)
![Users](docs/screenshots/Users.png)

### AI Client Summary
![AI Client Summary](docs/screenshots/AI-Client-Summary.png)

### RAG Document Ingest
![RAG Document Ingest](docs/screenshots/RAG-Document-Ingest.png)

### RAG Document Q&A
![RAG Document Q&A](docs/screenshots/RAG-Document-QA.png)

The RAG answer displays retrieved source chunks. Multiple documents may appear when they belong to the same authorized client scope.

## License

This project is intended for **portfolio demonstration purposes**.
