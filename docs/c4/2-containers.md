# Level 2: Containers

```mermaid
flowchart TB
    user["<b>User or visitor</b><br/>[Person]"]:::person

    subgraph heapify["Heapify [Software System]"]
        direction TB
        spa["<b>Single-page app</b><br/>[Container: React, TypeScript]<br/>The user interface,<br/>running in the browser"]:::container
        backend["<b>Backend</b><br/>[Container: ASP.NET Core]<br/>JSON API under /api/v1;<br/>also serves the built SPA"]:::container
        db[("<b>Database</b><br/>[Container: PostgreSQL]<br/>Accounts, projects,<br/>members and work items")]:::container
    end

    user -->|"Uses<br/>[Browser]"| spa
    user -->|"Loads the app from<br/>[HTTPS]"| backend
    spa -->|"Calls the API, with a session cookie<br/>[JSON/HTTPS]"| backend
    backend -->|"Reads and writes<br/>[EF Core, Npgsql]"| db

    classDef person fill:#08427b,stroke:#052e56,color:#ffffff
    classDef container fill:#2f74b5,stroke:#1f5588,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class heapify boundary
```

| Container | Responsibility | Code |
| --- | --- | --- |
| Single-page app | Pages, forms and client-side caching | [frontend](../../frontend) |
| Backend | Authentication, authorization, use cases and persistence | [backend/src](../../backend/src) |
| Database | Stores all data; its schema changes through EF Core migrations | [Migrations](../../backend/src/Heapify.Infrastructure/Common/Data/Migrations) |

In development the SPA is served by Vite, which proxies `/api` to the backend.

The backend is one deployable, built from four layers: Presentation (endpoints), Application (use cases), Infrastructure (EF Core) and Domain (entities).
