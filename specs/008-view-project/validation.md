# Validation 008: View a project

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
| FR-001 | AC-001 | T002 | `GetProjectTests.Get_Project_ReturnsOk_WhenMemberWithAnyRole(role: Viewer)` | Pass |
| FR-001 | AC-002 | T005 | `…WhenMemberWithAnyRole(role: Member)` and `(role: Admin)` | Pass |
| FR-002 | AC-003 | T002 | `GetProjectTests.Get_Project_ReturnsForbidden_WhenNotViewer` | Pass |
| FR-003 | AC-004 | T005 | `GetProjectTests.Get_Project_ReturnsSameForbidden_WhenProjectDoesNotExist` (same status and problem body as for a non-member) | Pass |
| FR-004 | AC-005 | T005 | `GetProjectTests.Get_Project_ReturnsNotFound_WhenIdMalformed` | Pass |
| FR-005 | AC-006 | T005 | `GetProjectTests.Get_Project_ReturnsUnauthorized_WhenNotAuthenticated` | Pass |
| FR-006 | AC-007 | T003 | Manual: opened "Project B" from the list → header has link "sdd-user" (`/`) followed by link "Project B" (`/projects/01a28e38-a107-…`) | Pass |
| FR-007 | AC-008 | T004 | Manual: opened `/projects/01a28e38-0000-7000-8000-000000000000` → "Project not found or no access" with a "Back" link to `/projects`. A non-member's project returns the same 403 (AC-004), so it shows the same view. | Pass |

## Security check (Article 11)

Requires authentication. Uses the smallest sufficient permission (`Read`) through the project permission handler (11.3). Never returns a project to a non-member, and doesn't reveal whether a project exists (11.4).

## Gaps

None.
