# Architecture Documentation

## Overview
The Customer Support Automation & Ticket Management Platform is built using **Clean Architecture** principles and **CQRS pattern** via MediatR.

```
                  +--------------------------+
                  |    SupportPlatform.Api   |
                  +------------+-------------+
                               |
                               v
                  +--------------------------+
                  | SupportPlatform.App      |
                  +------------+-------------+
                               |
                               v
                  +--------------------------+
                  |  SupportPlatform.Domain  |
                  +------------+-------------+
                               ^
                               |
                  +------------+-------------+
                  | SupportPlatform.Infra    |
                  +--------------------------+
```

### Clean Architecture Layers
1. **Domain**: Pure C# domain entity state machine, value objects, business guard rules, SLA tracking calculations, Result pattern, and repository interfaces. No external dependencies.
2. **Application**: Use cases, CQRS Command & Query handlers, record DTOs, FluentValidation rules.
3. **Infrastructure**: Database persistence using EF Core & SQL Server, JWT Token Generation, PBKDF2 Password Hashing, Background Hosted Services (`GmailSyncWorker`, `TicketSlaMonitorWorker`), Redis Caching, and Smart AI Classifier.
4. **Api**: ASP.NET Core Web API controllers, JWT authentication middleware, Tenant resolution middleware, Serilog enriched logging, and OpenAPI / Swagger configuration.
