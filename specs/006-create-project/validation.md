# Validation 006: Create a project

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
| FR-001, FR-003, FR-004, FR-005 | AC-001 | T002 | `CreateProjectTests.Post_CreateProject_ReturnsCreated_WhenValidRequest` | Pass |
| FR-002, FR-010 | AC-002 | T004 | `CreateProjectTests.Post_CreateProject_ReturnsBadRequest_WhenNameInvalid(name: "")` (key `name`, no project stored) | Pass |
| FR-002, FR-010 | AC-003 | T004 | `…WhenNameInvalid(name: "   ")` | Pass |
| FR-002, FR-010 | AC-004 | T004 | `…WhenNameInvalid(name: <51 characters>)` | Pass |
| FR-006 | AC-005 | T005 | `CreateProjectTests.Post_CreateProject_ReturnsCreated_WhenNameAlreadyUsed` | Pass |
| FR-007 | AC-006 | T005 | `CreateProjectTests.Post_CreateProject_ReturnsUnauthorized_WhenNotAuthenticated` | Pass |
| FR-007 | AC-007 | 001/T004 | `AntiforgeryProtectionTests.Post_CreateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` | Pass |
| FR-008 | AC-008 | T003 | Manual: Save with an empty name → "Name is required". Typing 51 characters then showed "Name must be at most 50 characters long" (re-checked on change). No `POST /projects` sent. | Pass |
| FR-009 | AC-009 | T003 | Manual: saved "My project" → `POST /projects` 201, then `GET /projects?index=0&size=5`; the list shows "My project", "Total: 1" | Pass |
| FR-002 | AC-010 | T004 | `…StoresTrimmedName_WhenNameValid(name: "  Padded name  ", expectedName: "Padded name")` | Pass |
| FR-002 | AC-011 | T004 | `…StoresTrimmedName_WhenNameValid` (50 characters; 50 characters padded) | Pass |

## Security check (Article 11)

Requires authentication and antiforgery. No project role is needed to create; the creator becomes Admin. Server validation is authoritative and the form mirrors it (trim, 1–50).

## Gaps

None.
