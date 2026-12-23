# Level 3: Auth components

Accounts, sessions and request forgery protection.

## Backend

```mermaid
flowchart TB
    spa["<b>Single-page app</b><br/>[Container: React]"]:::external

    subgraph backend["Backend [Container: ASP.NET Core]"]
        direction TB
        antiforgeryEndpoint["<b>Antiforgery endpoint</b><br/>[Component: GET /auth/antiforgery]<br/>Issues the token cookie"]:::component
        registerEndpoint["<b>Register endpoint</b><br/>[Component: POST /auth/register]<br/>Creates an account"]:::component
        loginEndpoint["<b>Login endpoint</b><br/>[Component: POST /auth/login]<br/>Opens a session"]:::component
        logoutEndpoint["<b>Logout endpoint</b><br/>[Component: POST /auth/logout]<br/>Ends the session"]:::component
        meEndpoint["<b>Me endpoint</b><br/>[Component: GET /auth/me]<br/>Returns the signed-in user"]:::component
        identity["<b>Identity</b><br/>[Component: ASP.NET Core Identity]"]:::external
    end

    spa -->|"Gets a token<br/>[HTTPS]"| antiforgeryEndpoint
    spa -->|"Registers<br/>[JSON/HTTPS]"| registerEndpoint
    spa -->|"Signs in<br/>[JSON/HTTPS]"| loginEndpoint
    spa -->|"Signs out<br/>[HTTPS]"| logoutEndpoint
    spa -->|"Gets the user<br/>[JSON/HTTPS]"| meEndpoint
    registerEndpoint -->|"Creates the user with"| identity
    loginEndpoint -->|"Checks the password with"| identity
    logoutEndpoint -->|"Clears the cookie with"| identity
    meEndpoint -->|"Finds the user with"| identity

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class backend boundary
```

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Antiforgery endpoint | Anonymous. Sets the script-readable `XSRF-TOKEN` cookie | [AntiforgeryEndpoint.cs](../../../backend/src/Heapify.Presentation/Auth/Endpoints/AntiforgeryEndpoint.cs) | [001](../../../specs/001-request-forgery-protection/spec.md) |
| Register endpoint | Anonymous. Validates the input and creates the account, without confirming that an email is taken | [RegisterEndpoint.cs](../../../backend/src/Heapify.Presentation/Auth/Endpoints/RegisterEndpoint.cs) | [002](../../../specs/002-user-registration/spec.md) |
| Login endpoint | Anonymous. Signs in by email; a locked-out account gets the same answer as wrong credentials | [LoginEndpoint.cs](../../../backend/src/Heapify.Presentation/Auth/Endpoints/LoginEndpoint.cs) | [003](../../../specs/003-sign-in/spec.md) |
| Logout endpoint | Ends the session | [LogoutEndpoint.cs](../../../backend/src/Heapify.Presentation/Auth/Endpoints/LogoutEndpoint.cs) | [004](../../../specs/004-sign-out/spec.md) |
| Me endpoint | Returns the user's name | [MeEndpoint.cs](../../../backend/src/Heapify.Presentation/Auth/Endpoints/MeEndpoint.cs) | [005](../../../specs/005-current-user/spec.md) |

## Single-page app

```mermaid
flowchart TB
    subgraph spa["Single-page app [Container: React]"]
        direction TB
        indexPage["<b>Start page</b><br/>[Component: Route /]<br/>Redirects to the projects<br/>or the login page"]:::component
        registerPage["<b>Register page</b><br/>[Component: Route /register]<br/>Sign-up form"]:::component
        loginPage["<b>Login page</b><br/>[Component: Route /login]<br/>Sign-in form"]:::component
        authLayout["<b>Authenticated layout</b><br/>[Component: Layout route]<br/>Guards the pages inside it;<br/>header with Logout"]:::component
        authQueries["<b>Auth queries</b><br/>[Component: TanStack Query]<br/>Caches the signed-in user"]:::component
        authApi["<b>Auth API module</b><br/>[Component: TypeScript]<br/>Calls the auth endpoints"]:::component
        apiClient["<b>API client</b><br/>[Component: axios]"]:::external
    end

    indexPage -->|"Reads the user from"| authQueries
    loginPage -->|"Resets the user in"| authQueries
    authLayout -->|"Requires the user from"| authQueries
    registerPage -->|"Registers with"| authApi
    loginPage -->|"Signs in with"| authApi
    authLayout -->|"Signs out with"| authApi
    authQueries -->|"Fetches the user with"| authApi
    authApi -->|"Sends requests with"| apiClient

    classDef component fill:#85bbf0,stroke:#5d82a8,color:#000000
    classDef external fill:#6b6b6b,stroke:#4a4a4a,color:#ffffff
    classDef boundary fill:none,stroke:#808080,stroke-dasharray:5 5
    class spa boundary
```

| Component | Responsibility | Code | Specs |
| --- | --- | --- | --- |
| Start page | Sends signed-in users to `/projects` and others to `/login` | [index.tsx](../../../frontend/src/routes/index.tsx) | [005](../../../specs/005-current-user/spec.md) |
| Register page | Creates an account, then opens the login page | [register/index.tsx](../../../frontend/src/routes/register/index.tsx) | [002](../../../specs/002-user-registration/spec.md) |
| Login page | Signs in, then opens the start page | [login/index.tsx](../../../frontend/src/routes/login/index.tsx) | [003](../../../specs/003-sign-in/spec.md) |
| Authenticated layout | Redirects to `/login` without a user; shows the user's name, the project breadcrumb and Logout | [_authenticated.tsx](../../../frontend/src/routes/_authenticated.tsx) | [004](../../../specs/004-sign-out/spec.md), [005](../../../specs/005-current-user/spec.md), [008](../../../specs/008-view-project/spec.md) |
| Auth queries | The `me` query, fresh for five minutes | [queries.ts](../../../frontend/src/api/auth/queries.ts) | [005](../../../specs/005-current-user/spec.md) |
| Auth API module | Refetches the antiforgery token after sign-in and sign-out, because it changes | [api.ts](../../../frontend/src/api/auth/api.ts) | [001](../../../specs/001-request-forgery-protection/spec.md), [002](../../../specs/002-user-registration/spec.md), [003](../../../specs/003-sign-in/spec.md), [004](../../../specs/004-sign-out/spec.md), [005](../../../specs/005-current-user/spec.md) |
