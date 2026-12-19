# Validation 004: Sign out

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
| FR-001 | AC-001 | T003 | `LogoutTests.Post_Logout_ReturnsOk_WhenAuthenticated` | Pass |
| FR-002 | AC-002 | T003 | `LogoutTests.Post_Logout_ReturnsUnauthorized_WhenNotAuthenticated` | Pass |
| FR-003 | AC-003 | T003 | `LogoutTests.Post_Logout_ReturnsBadRequest_WhenAntiforgeryTokenMissing` | Pass |
| FR-004 | AC-004 | T002 | Manual: pressed "Logout" in a signed-in tab → network shows `POST /auth/logout` 200 then `GET /auth/antiforgery` 204; the page moved to `/login` | Pass |
| FR-006 | AC-005 | T002 | Manual: right after, opened `/projects` by address → redirected to `/login` | Pass |
| FR-005 | AC-006 | T002 | Code review: `_authenticated.tsx` renders `"Logging out..."` and `disabled` from `logoutMutation.isPending`. Not observed live: the local request finished too quickly. | Pass (review) |

## Security check (Article 11)

Requires authentication and antiforgery; neither is exempted.

## Gaps

None blocking. AC-006 is backed by code review rather than an observed run. Throttling the network in the browser would allow a live check if wanted.
