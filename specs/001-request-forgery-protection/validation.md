# Validation 001: Request forgery protection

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
| FR-001 | AC-001 | T001 | `GetAntiforgeryTests.Get_AntiforgeryToken_ReturnsToken` | Pass |
| FR-002, NFR-001 | AC-007 | T001, T005 | `GetAntiforgeryTests.Get_AntiforgeryToken_ReturnsScriptReadableSecureStrictCookie` | Pass |
| FR-003 | AC-002 | T004 | `AntiforgeryProtectionTests.Post_CreateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (also checks no project created) | Pass |
| FR-003 | AC-003 | T004 | `AntiforgeryProtectionTests.Post_Register_ReturnsBadRequest_WhenAntiforgeryTokenAltered` (also checks no account created) | Pass |
| FR-004 | AC-004 | T005 | `AntiforgeryProtectionTests.Get_Projects_ReturnsOk_WhenAntiforgeryTokenMissing` | Pass |
| FR-005 | AC-005 | T004 | `AntiforgeryProtectionTests.Post_CreateProject_ReturnsBadRequest_WhenTokenIssuedBeforeSignIn` | Pass |
| FR-005 | AC-006 | T003 | Manual: signed in through the UI, created "My project" → `POST /projects` 201. The network log shows `GET /auth/antiforgery` right after `POST /auth/login`. | Pass |
| FR-006 | AC-008 | T003 | Manual: opened the app; the first API request in the network log is `GET /auth/antiforgery` (204), before `GET /auth/me` | Pass |

## Security check (Article 11)

The filter covers every state-changing endpoint under `/api`, with no exemptions. The token endpoint is the only anonymous GET here, as the spec requires.

## Gaps

None.
