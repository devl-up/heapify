# Level 3: Shared components

What every feature area relies on. The other component diagrams show these in grey.

## Backend

```mermaid
flowchart TB
    spa["<b>Single-page app</b><br/>[Container: React]"]:::external

    subgraph backend["Backend [Container: ASP.NET Core]"]
        direction TB
        filter["<b>Antiforgery filter</b><br/>[Component: Endpoint filter]<br/>Rejects changes without<br/>a valid token"]:::component
        endpoints["<b>Feature endpoints</b><br/>[Components: Minimal API]<br/>Auth, Projects, Work items"]:::external
        permission["<b>Project permission handler</b><br/>[Component: Authorization handler]<br/>Checks the user's role<br/>in the project"]:::component
        handlers["<b>Feature handlers</b><br/>[Components: Use cases]<br/>Projects, Work items"]:::external
        validation["<b>Validation exception handler</b><br/>[Component: Exception handler]<br/>Turns validation failures into<br/>400 problems, per field"]:::component
        currentUser["<b>Current user service</b><br/>[Component: Service]<br/>Gives the signed-in user's id"]:::component
        identity["<b>Identity</b><br/>[Component: ASP.NET Core Identity]<br/>Accounts, passwords, lockout<br/>and the session cookie"]:::component
        dbContext["<b>Application DB context</b><br/>[Component: EF Core]<br/>Data access, raw SQL<br/>and transactions"]:::component
    end

    db[("<b>Database</b><br/>[Container: PostgreSQL]")]:::external

    spa -->|"Sends requests<br/>[JSON/HTTPS]"| filter
    filter -->|"Passes valid requests to"| endpoints
    endpoints -->|"Check project access with"| permission
    endpoints -->|"Run use cases in"| handlers
    endpoints -->|"Manage accounts and sessions with"| identity
    endpoints -.->|"Validation failures go to"| validation
    handlers -.->|"Validation failures go to"| validation
    handlers -->|"Get the user from"| currentUser
    handlers -->|"Query and save with"| dbContext
    permission -->|"Reads the membership with"| dbContext
    identity -->|"Stores accounts with"| dbContext
    dbContext -->|"Reads and writes<br/>[SQL]"| db

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class backend boundary
```

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Antiforgery filter | Validates the `X-XSRF-TOKEN` header on every request under `/api` that isn't GET, HEAD or OPTIONS | [AntiforgeryEndpointFilter.cs](../../../backend/src/Heapify.Presentation/Common/Filters/AntiforgeryEndpointFilter.cs) | [001](../../../specs/001-request-forgery-protection/spec.md) |
| Project permission handler | Maps the user's role to Read, Write or Manage; a missing project and a non-member fail alike | [ProjectPermissionAuthorizationHandler.cs](../../../backend/src/Heapify.Presentation/Common/AuthorizationHandlers/ProjectPermissionAuthorizationHandler.cs) | [008](../../../specs/008-view-project/spec.md) |
| Validation exception handler | Turns any FluentValidation failure into a 400 with camelCased field keys | [ValidationExceptionHandler.cs](../../../backend/src/Heapify.Presentation/Common/ExceptionHandlers/ValidationExceptionHandler.cs) | [002](../../../specs/002-user-registration/spec.md) |
| Current user service | Reads the user id from the session, for the use cases | [CurrentUserService.cs](../../../backend/src/Heapify.Presentation/Users/Services/CurrentUserService.cs) | [006](../../../specs/006-create-project/spec.md) |
| Identity | Hashes and checks passwords, locks accounts out, issues the seven-day sliding cookie | [Program.cs](../../../backend/src/Heapify.Presentation/Program.cs) (configuration) | [002](../../../specs/002-user-registration/spec.md), [003](../../../specs/003-sign-in/spec.md), [004](../../../specs/004-sign-out/spec.md) |
| Application DB context | The only way to the database; the use cases see it as `IApplicationDbContext` | [ApplicationDbContext.cs](../../../backend/src/Heapify.Infrastructure/Common/Data/ApplicationDbContext.cs) | [009](../../../specs/009-create-work-item/spec.md) |

Endpoints and handlers are discovered by reflection at startup, so neither is registered by hand. Every endpoint requires a session unless it opts out.

## Single-page app

```mermaid
flowchart TB
    subgraph spa["Single-page app [Container: React]"]
        direction TB
        bootstrap["<b>Bootstrap</b><br/>[Component: TypeScript]<br/>Gets the antiforgery token,<br/>then starts the app"]:::component
        router["<b>Router</b><br/>[Component: TanStack Router]<br/>Matches pages and<br/>loads their data"]:::component
        pages["<b>Feature pages</b><br/>[Components: React]<br/>Auth, Projects, Work items"]:::external
        queryClient["<b>Query client</b><br/>[Component: TanStack Query]<br/>Caches server data"]:::component
        apiModules["<b>Feature API modules</b><br/>[Components: TypeScript]<br/>Auth, Projects, Work items"]:::external
        apiClient["<b>API client</b><br/>[Component: axios]<br/>Adds the antiforgery header<br/>and detects lost sessions"]:::component
    end

    backend["<b>Backend</b><br/>[Container: ASP.NET Core]"]:::external

    bootstrap -->|"Renders"| router
    bootstrap -->|"Gets the token with"| apiModules
    router -->|"Shows"| pages
    router -->|"Gives pages access to"| queryClient
    pages -->|"Read data through"| queryClient
    pages -->|"Send changes with"| apiModules
    queryClient -->|"Fetches with"| apiModules
    apiModules -->|"Send requests with"| apiClient
    apiClient -.->|"Reports a lost session to"| bootstrap
    apiClient -->|"Calls<br/>[JSON/HTTPS]"| backend

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class spa boundary
```

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Bootstrap | Fetches the antiforgery token before rendering; on a lost session, clears the user and opens the login page | [main.tsx](../../../frontend/src/main.tsx) | [001](../../../specs/001-request-forgery-protection/spec.md), [005](../../../specs/005-current-user/spec.md) |
| Router | File-based routes, with the query client in their context | [router.ts](../../../frontend/src/configs/router.ts) | None |
| Query client | Caches responses; no retry and no refetch on window focus | [query-client.ts](../../../frontend/src/configs/query-client.ts) | None |
| API client | Copies the `XSRF-TOKEN` cookie into the `X-XSRF-TOKEN` header; reports 401s and failed `/me` calls, except a refused sign-in | [api-client.ts](../../../frontend/src/api/api-client.ts) | [001](../../../specs/001-request-forgery-protection/spec.md), [003](../../../specs/003-sign-in/spec.md), [005](../../../specs/005-current-user/spec.md) |
