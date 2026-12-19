# Validation 005: Current user and protected pages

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
| FR-001 | AC-001 | T001 | `GetMeTests.Get_Me_ReturnsUserInfo_WhenAuthenticated` | Pass |
| FR-002 | AC-002 | T001 | `GetMeTests.Get_Me_ReturnsUnauthorized_WhenNotAuthenticated` | Pass |
| FR-002 | AC-003 | T003 | `GetMeTests.Get_Me_ReturnsUnauthorized_WhenUserDeleted` | Pass |
| FR-003 | AC-004 | T002 | Manual: after signing in, the app went through `/` to `/projects?index=0&size=5` | Pass |
| FR-003 | AC-005 | T002 | Manual: opened `https://localhost:7157/` while signed out → landed on `/login` | Pass |
| FR-004 | AC-006 | T002 | Manual: opened `/projects` while signed out → landed on `/login` | Pass |
| FR-005 | AC-007 | T002 | Manual: on `/projects` the header has link "sdd-user" (href `/`) and button "Logout" | Pass |
| FR-006 | AC-008 | T002 | Manual: signed out in a second tab; in the first tab clicked "Back" to the project list → `GET /projects` 401 → page moved to `/login` | Pass |

## Security check (Article 11)

The endpoint requires authentication. The SPA guard is a convenience; the server checks every call.

## Gaps

None.
