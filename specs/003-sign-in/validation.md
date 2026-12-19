# Validation 003: Sign in

- **Status:** Pass
- **Date:** 2026-12-19

## Quality gates

| Gate | Result |
| --- | --- |
| `dotnet build` | Pass: 0 warnings, 0 errors |
| `dotnet test` | Pass: 62/62 (whole suite) |
| `npm run build` | Pass |
| `npm run lint` | Pass: 0 issues |
| `npm run fmt:check` | Pass |

## Traceability

| FR | AC | Task | Evidence | Result |
| --- | --- | --- | --- | --- |
| FR-001, FR-005 | AC-001 | T001, T004 | `LoginTests.Post_Login_ReturnsOk_WhenValidRequest` (auth cookie has HttpOnly, Secure, SameSite=Strict) | Pass |
| FR-002 | AC-002 | T004 | `LoginTests.Post_Login_ReturnsOk_WhenEmailCaseDiffers` | Pass |
| FR-003 | AC-003 | T001 | `LoginTests.Post_Login_ReturnsUnauthorized_WhenInvalidRequest` | Pass |
| FR-003 | AC-004 | T004 | `LoginTests.Post_Login_ReturnsSameUnauthorized_WhenPasswordWrongOrEmailUnknown` (same status and same problem body, trace id excluded) | Pass |
| FR-004 | AC-005 | T004 | `LoginTests.Post_Login_ReturnsPersistentSevenDayCookie_WhenValidRequest` (expires within ±1 min of now + 7 days). Sliding renewal checked by reviewing `Program.cs`: `SlidingExpiration = true`. | Pass |
| FR-007 | AC-006 | T004 | `LoginTests.Post_Login_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (also checks no auth cookie) | Pass |
| FR-006 | AC-007 | T002 | Manual: signed in as `sdd-user` → network shows `POST /auth/login` 200, `GET /auth/antiforgery` 204, `GET /auth/me` 200, `GET /projects?index=0&size=5` 200. The project list is shown with link "sdd-user" in the header. | Pass |
| FR-009 | AC-008 | T002 | Manual: wrong password → "Login failed" shown, still on `/login`, no redirect | Pass |
| FR-008 | AC-009 | T002 | Manual: `a@b` and `short` → "Invalid email address" and "Password must be at least 8 characters long"; no `/auth/login` request | Pass |
| FR-001 | AC-010 | T004 | `LoginTests.Post_Login_ReturnsBadRequest_WhenFieldMissing` | Pass |
| FR-010 | AC-011 | T003 | `LoginTests.Post_Login_ReturnsUnauthorized_WhenLockedOutAfterFiveFailures` | Pass |
| FR-010 | AC-012 | T003 | `LoginTests.Post_Login_ReturnsOk_WhenFewerThanFiveFailuresPrecede` | Pass |

## Security check (Article 11)

Anonymous by design, as the spec requires, and protected by antiforgery. The session cookie is not script-readable, is Secure and SameSite=Strict. Lockout answers like wrong credentials.

## Gaps

None. Note: AC-005's sliding-renewal part is backed by configuration review, not by a test, because it would need control over time.
