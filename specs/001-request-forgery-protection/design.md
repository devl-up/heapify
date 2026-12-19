# Design 001: Request forgery protection

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the implementation, including the catch-up change of 2026-12-19.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

ASP.NET Core Antiforgery with a "cookie-to-header" scheme. The server issues a request token in a script-readable cookie; the SPA copies it into the `X-XSRF-TOKEN` header on every request. One endpoint filter on the `/api` group validates all state-changing methods, so no endpoint can forget it.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001 | API: token endpoint |
| FR-002, NFR-001 | API: token endpoint (cookie options) |
| FR-003 | API: validation filter |
| FR-004 | API: validation filter (safe methods skipped) |
| FR-005 | Frontend: token refresh; API (antiforgery binds tokens to the user's claims) |
| FR-006 | Frontend: bootstrap |

## Domain and data

None. Antiforgery uses its own cookie token and Data Protection; nothing is stored in the database.

## Application

None. This is a Presentation concern.

## API

**Token endpoint:** `GET /api/v1/auth/antiforgery` (`AntiforgeryEndpoint`)
- `AllowAnonymous`. Calls `IAntiforgery.GetAndStoreTokens`, which sets the antiforgery cookie token, and appends the request token as cookie `XSRF-TOKEN` with `HttpOnly = false`, `Secure = true`, `SameSite = Strict`.
- Returns `204 No Content`.

**Validation filter:** `AntiforgeryEndpointFilter`, registered on the `api` route group in `Program.cs`.
- Skips GET, HEAD and OPTIONS.
- Otherwise calls `IAntiforgery.IsRequestValidAsync`. On failure it returns `400` with a problem body titled "Missing or invalid antiforgery token." Endpoint filters run after authentication and authorization, so an anonymous call to a protected endpoint gets `401` first.
- Header name configured in `Program.cs`: `AddAntiforgery(o => o.HeaderName = "X-XSRF-TOKEN")`.

## Frontend

- **Bootstrap** (`main.tsx`): `await authApi.antiforgery()` runs before `createRoot(...).render`.
- **Header** (`api-client.ts`): a request interceptor reads `XSRF-TOKEN` from `document.cookie` and sets `X-XSRF-TOKEN`.
- **Token refresh** (`api/auth/api.ts`): `login` and `logout` call `antiforgery()` after the server answers, because the old token is bound to the previous identity.

## Flows

```mermaid
sequenceDiagram
    participant SPA
    participant API
    SPA->>API: GET /auth/antiforgery
    API-->>SPA: 204 + Set-Cookie XSRF-TOKEN (readable, Secure, Strict)
    SPA->>API: POST /auth/login (X-XSRF-TOKEN)
    API-->>SPA: 200 + auth cookie
    SPA->>API: GET /auth/antiforgery (token now bound to the user)
    SPA->>API: POST /projects (X-XSRF-TOKEN)
    API-->>SPA: 201
```

## Decisions and constraints

- **The filter returns 400 itself (catch-up change).** `ValidateRequestAsync` threw `AntiforgeryValidationException`, which the exception handler turned into a 500. `IsRequestValidAsync` lets the filter answer with a 400 problem directly.
- **Global filter rather than per-endpoint `RequireAntiforgery`:** one place to enforce Article 11.2.
- **No new dependencies.**

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001 | `GetAntiforgeryTests.Get_AntiforgeryToken_ReturnsToken` |
| AC-002 | `AntiforgeryProtectionTests.Post_CreateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` |
| AC-003 | `AntiforgeryProtectionTests.Post_Register_ReturnsBadRequest_WhenAntiforgeryTokenAltered` |
| AC-004 | `AntiforgeryProtectionTests.Get_Projects_ReturnsOk_WhenAntiforgeryTokenMissing` |
| AC-005 | `AntiforgeryProtectionTests.Post_CreateProject_ReturnsBadRequest_WhenTokenIssuedBeforeSignIn` |
| AC-006 | Manual: sign in through the UI, then create a project |
| AC-007 | `GetAntiforgeryTests.Get_AntiforgeryToken_ReturnsScriptReadableSecureStrictCookie` |
| AC-008 | Manual: on app load, the network log shows the token request before any other API call |

## Open questions

None.
