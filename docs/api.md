# API Documentation

## Auth Endpoints

### `POST /api/auth/register`
Registers a new company & admin user.

### `POST /api/auth/login`
Authenticates a user and returns JWT Access Token & Refresh Token.

### `POST /api/auth/refresh`
Refreshes an expired access token using a valid refresh token.

## Ticket Endpoints

### `POST /api/tickets`
Creates a new customer support ticket. Auto-triggers AI classification for Category, Sentiment, Priority, and Canned Suggested Response.

### `GET /api/tickets/{id}`
Fetches ticket details along with full message thread and SLA metrics.

### `POST /api/tickets/{id}/assign`
Assigns ticket to a support agent.

### `POST /api/tickets/{id}/messages`
Adds a public customer reply or internal staff note to a ticket thread.

## Customer Endpoints

### `POST /api/customers`
Creates a new customer record within the authenticated tenant context.

### `GET /api/customers`
Paginated search & filtering for tenant customer directory.

## Dashboard Endpoints

### `GET /api/dashboard`
Returns high-performance Redis-cached dashboard metrics (Open tickets, SLA breaches, Critical ticket counts).
