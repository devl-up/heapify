# Design 003: Sign in

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the implementation, including the catch-up changes of 2026-12-19.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

ASP.NET Core Identity `SignInManager<User>` with the application cookie scheme. The endpoint finds the user by email and calls `PasswordSignInAsync` with a persistent session and lockout counting. Every non-success result maps to the same `401`.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001, FR-002, FR-003 | API |
| FR-004, FR-005 | Cookie configuration |
| FR-006, FR-008, FR-009 | Frontend |
| FR-007 | Spec 001 filter |
| FR-010 | Lockout configuration; API |

## Domain and data

Identity columns already present from the initial migration: `access_failed_count`, `lockout_end` and `lockout_enabled`. New users get `lockout_enabled = true` (`Lockout.AllowedForNewUsers`). No migration needed.

## Cookie configuration (`Program.cs`)

`ConfigureApplicationCookie`:
- `HttpOnly = true`, `SecurePolicy = Always`, `SameSite = Strict` (FR-005)
- `ExpireTimeSpan = 7 days`, `SlidingExpiration = true` (FR-004)
- Redirect events overridden to answer `401` / `403` instead of redirecting.

## Lockout configuration (`Program.cs`, *catch-up*)

`Lockout.AllowedForNewUsers = true`, `MaxFailedAccessAttempts = 5`, `DefaultLockoutTimeSpan = 5 minutes`.

## API

`POST /api/v1/auth/login` (`LoginEndpoint`)
- `AllowAnonymous`. Antiforgery required (spec 001).
- Body `{ email, password }`. A missing `required` member fails JSON binding → `400`.
- `UserManager.FindByEmailAsync` (normalized, so case-insensitive). If there is no user → `401`.
- `PasswordSignInAsync(user, password, isPersistent: true, lockoutOnFailure: true)` *(lockout is the catch-up change)*. `Succeeded` → `200` plus the auth cookie. Any other result (failed, locked out) → `401`.

## Frontend

- Route `/login`: TanStack Form + Zod (`z.email`, password min 8), `revalidateLogic`.
- `authApi.login` posts, then calls `antiforgery()`. On success the mutation resets the `me` query and navigates to `/`, which redirects to `/projects` (spec 005).
- On error: `Alert` "Login failed".
- `api-client.ts` excludes `/auth/login` from the 401 → "unauthenticated" handler (FR-009).

## Flows

```mermaid
sequenceDiagram
    participant SPA
    participant API
    participant Identity
    SPA->>API: POST /auth/login {email, password} + X-XSRF-TOKEN
    API->>Identity: FindByEmailAsync(email)
    alt no user
        API-->>SPA: 401
    else user found
        API->>Identity: PasswordSignInAsync(persistent, lockoutOnFailure)
        alt succeeded
            API-->>SPA: 200 + Set-Cookie auth (HttpOnly, Secure, Strict, 7d)
            SPA->>API: GET /auth/antiforgery
            SPA->>API: GET /auth/me
        else failed or locked out
            API-->>SPA: 401
        end
    end
```

## Decisions and constraints

- **Same answer when locked out:** the spec puts not revealing account state above telling the user they are locked out.
- **Identity default thresholds** (5 attempts, 5 minutes) are set explicitly so they are visible in code.
- **Sliding expiration can't be observed in a test** without controlling time. It is verified by configuration review.
- **No new dependencies.**

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001 | `LoginTests.Post_Login_ReturnsOk_WhenValidRequest` (HttpOnly, Secure, SameSite=Strict) |
| AC-002 | `LoginTests.Post_Login_ReturnsOk_WhenEmailCaseDiffers` |
| AC-003 | `LoginTests.Post_Login_ReturnsUnauthorized_WhenInvalidRequest` |
| AC-004 | `LoginTests.Post_Login_ReturnsSameUnauthorized_WhenPasswordWrongOrEmailUnknown` |
| AC-005 | `LoginTests.Post_Login_ReturnsPersistentSevenDayCookie_WhenValidRequest`, plus review of `SlidingExpiration = true` |
| AC-006 | `LoginTests.Post_Login_ReturnsBadRequest_WhenAntiforgeryTokenMissing` |
| AC-007, AC-008, AC-009 | Manual in the browser |
| AC-010 | `LoginTests.Post_Login_ReturnsBadRequest_WhenFieldMissing` |
| AC-011 | `LoginTests.Post_Login_ReturnsUnauthorized_WhenLockedOutAfterFiveFailures` |
| AC-012 | `LoginTests.Post_Login_ReturnsOk_WhenFewerThanFiveFailuresPrecede` |

## Open questions

None.
