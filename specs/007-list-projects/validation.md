# Validation 007: List my projects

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
| FR-001 | AC-001 | T006 | `GetProjectsTests.Get_Projects_ReturnsOnlyMemberProjects_WhenOtherProjectsExist` | Pass |
| FR-001 | AC-002 | T006 | `GetProjectsTests.Get_Projects_ReturnsProjects_WhenUserHasAnyRole` | Pass |
| FR-003, FR-004 | AC-003 | T001 | `GetProjectsTests.Get_Projects_ReturnsOk_WhenAuthenticated` | Pass |
| FR-005 | AC-004 | T006 | `GetProjectsTests.Get_Projects_ReturnsEmptyPage_WhenIndexBeyondLastPage` | Pass |
| FR-006 | AC-005 | T003 | `GetProjectsTests.Get_Projects_ReturnsBadRequest_WhenPagingOutOfRange` (0/0 → size, 0/51 → size, −1/5 → index, 42949673/5 → index) | Pass |
| FR-006 | AC-006 | T003 | `GetProjectsTests.Get_Projects_ReturnsBadRequest_WhenPagingMissing` ("", "?index=0", "?size=5") | Pass |
| FR-008 | AC-007 | T006 | `GetProjectsTests.Get_Projects_ReturnsUnauthorized_WhenNotAuthenticated` | Pass |
| FR-002, FR-007 | AC-008 | T002 | Manual with 6 projects: `/projects` became `?index=0&size=5`; 5 rows, "Total: 6", "Page: 1 of 2", previous disabled and next enabled. Next → `?index=1&size=5`, "Project F", "Page: 2 of 2", next disabled and previous enabled. | Pass |
| FR-002 | AC-009 | T002 | Manual: activated "View project Project B" → `/projects/01a28e38-a107-…` opened | Pass |
| FR-009 | AC-010 | T005 | Review: `PageConstants` (0, int.MaxValue/50, 1, 50) matches `lib/page.ts` (0, floor(2147483647/50), 1, 50) | Pass |
| FR-003 | AC-011 | T004 | `GetProjectsTests.Get_Projects_ReturnsCreationOrder_WhenNamesAreEqual` | Pass |
| FR-007 | AC-012 | T005 | Manual: opened `/projects?index=abc&size=500` → address corrected to `?index=0&size=5`, first page shown | Pass |

## Security check (Article 11)

Requires authentication. Results are filtered by membership (11.4), which AC-001 proves. Paging limits match on both sides (11.5).

## Gaps

None.
