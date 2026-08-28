# Database Schema & EF Core Design

## Entity Relationships

```
Company (1) ------ (*) User
Customer (1) ----- (*) Ticket
Ticket (1) ------- (*) TicketMessage
TicketMessage (1) - (*) TicketAttachment
Ticket (1) ------- (*) TicketAssignment
Ticket (1) ------- (*) TicketTag
```

## Multi-Tenancy & Indexing Strategy

1. **Multi-Tenant Isolation**:
   Every entity inherits `TenantEntity` containing `TenantId`. Composite unique index on `(TenantId, Email)` and `(TenantId, TicketNumber)` guarantees data isolation.
2. **Performance Indexes**:
   - `TenantId`
   - `Status`
   - `Priority`
   - `AssignedAgentId`
   - `CustomerId`
   - `CreatedAt`
3. **Soft Deletion**:
   Entities implement soft deletion using `IsDeleted` and `DeletedAt` timestamps. Global query filters prevent soft-deleted records from returning in normal queries.
