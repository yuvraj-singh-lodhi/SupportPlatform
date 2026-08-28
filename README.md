# Customer Support Automation & Ticket Management Platform

[![CI Pipeline](https://github.com/your-username/SupportPlatform/actions/workflows/ci.yml/badge.svg)](https://github.com/your-username/SupportPlatform/actions)
![.NET 8.0](https://img.shields.io/badge/.NET-8.0-purple.svg)
![Type](https://img.shields.io/badge/Project-Backend%20REST%20API-blue.svg)
![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-teal.svg)
![Tests](https://img.shields.io/badge/Tests-Passed%20100%25-brightgreen.svg)
![Docker](https://img.shields.io/badge/Docker-Ready-blue.svg)

> **Note**: This is a production-grade **pure backend application** built with .NET 8 / C#. It exposes clean REST APIs documented with an interactive Swagger/OpenAPI UI, ready to power any Web frontend (React, Next.js, Angular, Vue), Mobile application (Flutter, iOS, Android), or external webhook system.

---

## Technical Overview & Highlights

- **Clean Architecture & CQRS**: Strict 4-layer separation (`Domain`, `Application`, `Infrastructure`, `Api`) with MediatR CQRS pattern.
- **Main Startup Project**: **`SupportPlatform.Api`** (`src/SupportPlatform.Api/SupportPlatform.Api.csproj`).
- **Multi-Tenant SaaS Architecture**: Complete company data isolation resolved via authenticated JWT claims (`TenantId`) and EF Core composite unique indexes.
- **Domain State Machine & Rules**: Enforces valid ticket status transitions (`Open` -> `InProgress` -> `Resolved` -> `Closed`), prevents invalid reopening of closed tickets, and calculates SLA breach deadlines automatically.
- **AI Ticket Classification Engine**: Smart NLP classification engine analyzing incoming customer messages to assign category (`Billing`, `Technical Issue`, `Account`), priority (`Critical`, `High`, `Medium`, `Low`), sentiment analysis, and canned suggested responses.
- **Background Processing Workers**: Non-blocking ASP.NET Core `BackgroundService` implementations for background Gmail email ingestion and SLA breach monitoring.
- **High-Speed Redis Caching**: Cached dashboard metrics (`GET /api/dashboard`) with automated sliding expiration.
- **Production Validation & Error Handling**: `FluentValidation` pipelines, Serilog enriched logging, and standardized RFC 7807 `ProblemDetails` exception middleware.
- **Automated Testing**: 100% test pass rate featuring Domain Unit Tests (`xUnit`) and `WebApplicationFactory` End-to-End Integration Tests.

---

## Architecture Diagram

```mermaid
graph TD
    Client[Web Frontend / Mobile App / Postman] -->|HTTP / REST + JWT| API[SupportPlatform.Api - Startup Project]
    API --> Application[SupportPlatform.Application - CQRS & Validation]
    Application --> Domain[SupportPlatform.Domain - State Machine & SLA Rules]
    Infrastructure[SupportPlatform.Infrastructure] --> Application
    Infrastructure --> Domain

    subgraph Infrastructure Services
        EF[EF Core & SQL Server 2022]
        Redis[Redis Cache - Dashboard Metrics]
        Gmail[Gmail Background Sync Worker]
        SLA[SLA Breach Monitor Worker]
        AI[AI Ticket Classifier Engine]
    end
```

---

## Background Email Ingestion Flow

```mermaid
sequenceDiagram
    participant Customer
    participant GmailAPI as Gmail API / Email Gateway
    participant GmailWorker as GmailSyncWorker (BackgroundService)
    participant DB as SQL Server Database
    participant AI as AI Ticket Classifier

    Customer->>GmailAPI: Sends Customer Support Email
    loop Runs every 30 seconds asynchronously
        GmailWorker->>GmailAPI: Fetch Unprocessed Email Messages
        GmailWorker->>AI: Classify Subject & Email Body
        AI-->>GmailWorker: Return Category, Priority, Sentiment & Suggested Reply
        GmailWorker->>DB: Match Thread or Create Ticket & Append Message
    end
```

---

## SLA Breach Monitoring Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Healthy: Ticket Created (SLA Deadlines Set based on Priority)
    Healthy --> NearBreach: Approaching Deadline (< 1 Hour Left)
    NearBreach --> Breached: Exceeded Response/Resolution Deadline
    Healthy --> Resolved: Ticket Resolved by Support Agent
    NearBreach --> Resolved: Ticket Resolved by Support Agent
    Resolved --> Closed: Ticket Closed
```

---

## Technology Stack

- **Core**: C# / .NET 8 / ASP.NET Core Web API
- **Persistence**: Entity Framework Core 8 / SQL Server 2022 / EF Core Migrations
- **Security**: JWT Authentication / Refresh Tokens / PBKDF2 Password Hashing / Role-Based Authorization (`Admin`, `SupportManager`, `SupportAgent`)
- **Caching**: Redis / `IDistributedCache`
- **Logging**: Serilog with enriched Request, User, and Tenant context
- **Validation**: FluentValidation pipeline behavior
- **Background Jobs**: ASP.NET Core `BackgroundService` Hosted Services
- **Testing**: xUnit / NSubstitute / Microsoft.AspNetCore.Mvc.Testing
- **Containers & CI/CD**: Docker / Docker Compose / GitHub Actions

---

## Main Startup Project & How to Run

### Main Project Path
The startup entry point for the backend solution is **`src/SupportPlatform.Api/SupportPlatform.Api.csproj`**.

### 1. Running via .NET CLI

1. **Clone & Build**:
   ```bash
   git clone https://github.com/your-username/SupportPlatform.git
   cd SupportPlatform
   dotnet build SupportPlatform.sln
   ```

2. **Run the API Backend**:
   ```bash
   dotnet run --project src/SupportPlatform.Api/SupportPlatform.Api.csproj
   ```

3. **Explore Interactive Swagger API UI**:
   Open your browser to:
   - **Swagger UI Documentation**: [http://localhost:5000/swagger](http://localhost:5000/swagger)
   - **Health Status**: [http://localhost:5000/health](http://localhost:5000/health)

---

### 2. Running via Docker Compose (API + SQL Server 2022 + Redis)

To run the API alongside SQL Server 2022 and Redis containers with a single command:

```bash
docker-compose -f docker/docker-compose.yml up --build
```

The backend API will be live at `http://localhost:5000/swagger`.

---

## Testing

Run unit and integration test suites:

```bash
dotnet test SupportPlatform.sln
```

---

## API Reference Overview

| HTTP Method | Endpoint Path | Description | Access |
|---|---|---|---|
| `POST` | `/api/auth/register` | Register Company Admin User | Public |
| `POST` | `/api/auth/login` | Authenticate User & Obtain JWT Access + Refresh Tokens | Public |
| `POST` | `/api/auth/refresh` | Exchange Refresh Token for New Access Token | Public |
| `POST` | `/api/tickets` | Create Ticket (Triggers AI Classification & SLA Setup) | Authenticated |
| `GET` | `/api/tickets/{id}` | Get Ticket Details & Conversation Messages Thread | Authenticated |
| `POST` | `/api/tickets/{id}/assign` | Assign Ticket to Support Agent | Support Agent / Admin |
| `POST` | `/api/tickets/{id}/messages` | Add Public Reply or Internal Staff Note | Support Agent / Admin |
| `POST` | `/api/customers` | Create Customer Record | Authenticated |
| `GET` | `/api/customers` | List & Search Customers (Paginated) | Authenticated |
| `GET` | `/api/dashboard` | Fetch Redis-Cached Support Metrics & SLA Counters | Authenticated |

---

## Connecting Frontend Clients

Since this application is a decoupled REST API backend, frontend applications connect seamlessly via HTTP requests:

1. **Authenticate**: Send credentials to `POST /api/auth/login`.
2. **Set Authorization Header**: Include the returned JWT access token in subsequent requests:
   ```http
   Authorization: Bearer <your_jwt_access_token>
   ```
3. **Multi-Tenancy Context**: Tenant isolation is automatically handled via claims stored in the JWT token or the `X-Tenant-Id` header.

---

## Project Directory Structure

```
E:\projects\SupportPlatform/
├── SupportPlatform.sln             # Solution file
├── src/
│   ├── SupportPlatform.Api/         # [MAIN STARTUP PROJECT] Controllers, Middlewares, Swagger
│   ├── SupportPlatform.Application/ # CQRS Handlers, DTO Records, FluentValidation
│   ├── SupportPlatform.Domain/      # Domain Entities, SLA Rules, Enums & Result Pattern
│   └── SupportPlatform.Infrastructure/# EF Core, SQL Server, Jwt, Redis, Background Workers & AI
├── tests/
│   ├── SupportPlatform.UnitTests/        # Domain Rules & SLA Unit Tests
│   └── SupportPlatform.IntegrationTests/ # WebApplicationFactory Integration Tests
├── docker/
│   ├── Dockerfile                      # Multi-stage production build
│   └── docker-compose.yml              # API, SQL Server 2022, Redis Compose file
├── .github/
│   └── workflows/ci.yml                # GitHub Actions CI Pipeline
└── docs/
    ├── architecture.md                 # Architecture breakdown
    ├── api.md                          # API documentation
    └── database.md                     # Database schema & EF Core design
```

---

## License
Distributed under the MIT License. See `LICENSE` for more information.
