# Validation 10: List a project's work items

- **Status:** Pass
- **Date:** 2026-12-22
- **Validated against:** spec.md (Approved), design.md (Approved, amended 2026-12-22 during T004), task.md (T001–T004 ticked)
- **Branch:** `feature/10-list-work-items`, up to date with `origin/main` (merge: already up to date)

## Quality gates (Article 9)

| Side | Gate | Result |
| --- | --- | --- |
| Backend | `dotnet build` | Pass: 0 warnings, 0 errors |
| Backend | `dotnet test` | Pass: 105 passed, 0 failed, 0 skipped (Testcontainers, postgres) |
| Frontend | `npm run build` | Pass (exit 0) |
| Frontend | `npm run lint` | Pass (exit 0, no findings) |
| Frontend | `npm run fmt:check` | Pass: all 56 files formatted |

## How the manual checks were run

This worktree's app was started with `PORT=5310 node scripts/dev.mjs`; its log showed `Content root path` in `.claude/worktrees/10-list-work-items`. Pages were opened at `http://10.localhost:5310`. The built-in browser was not available in this session, so the checks were driven in headless Chrome (installed Chrome, fresh profile) with a `playwright-core` script kept outside the repository. Each run seeds throwaway data through the API: users Admin, Member, Viewer and a non-member (`*@example.test`), the project "Project Ten …" with 12 work items (`#10` a 200-character title with spaces, `#11` a 200-character title without spaces, `#12` "Fix login") and an empty project "Empty Ten …". Member and Viewer memberships were inserted in the database, since no feature adds members yet. Each user signed in through the login page. Screenshots were reviewed for layout.

AC-018 was additionally run against the production build (`vite preview` of the built SPA, proxied to the backend) during T004.

## Traceability

| FR | AC | Task | Evidence | Result |
| --- | --- | --- | --- | --- |
| FR-001, FR-003 | AC-001 | T001 | `Get_WorkItems_ReturnsOk_WhenViewer`: Viewer gets 200, the entry equals id / number 1 / "First item", total 1, and the JSON item has no `description` property | Pass |
| FR-001 | AC-002 | T001 | `Get_WorkItems_ReturnsOk_WhenUserHasAnyRole(Member)`, `(Admin)`: 200 with the project's item, total 1 | Pass |
| FR-002 | AC-003 | T001 | `Get_WorkItems_ReturnsOnlyProjectWorkItems_WhenOtherProjectsHaveWorkItems`: only Project B's item, total 1 | Pass |
| FR-004, FR-005 | AC-004 | T001 | `Get_WorkItems_ReturnsNewestFirst_WhenPaging`: page 0 size 2 = [3, 2], page 1 = [1], total 3 | Pass |
| FR-006 | AC-005 | T001 | `Get_WorkItems_ReturnsEmptyPage_WhenIndexBeyondLastPage`: page 5 size 10 → no items, total 2 | Pass |
| FR-005 | AC-006 | T001 | `Get_WorkItems_ReturnsEmptyList_WhenProjectHasNoWorkItems`: no items, total 0 | Pass |
| FR-007 | AC-007 | T001 | `Get_WorkItems_ReturnsBadRequest_WhenPagingOutOfRange` (size 0, size 51, index −1, index 42,949,673): 400 with the `size` / `index` key | Pass |
| FR-007 | AC-008 | T001 | `Get_WorkItems_ReturnsBadRequest_WhenPagingMissing` (none, only index, only size): 400 | Pass |
| FR-008 | AC-009 | T001 | `Get_WorkItems_ReturnsForbidden_WhenNotMember`: 403 | Pass |
| FR-008 | AC-010 | T001 | `Get_WorkItems_ReturnsForbidden_WhenProjectDoesNotExist`: 403, same status and same problem body as for a non-member | Pass |
| FR-009 | AC-011 | T001 | `Get_WorkItems_ReturnsNotFound_WhenProjectIdMalformed`: `not-an-id` → 404 | Pass |
| FR-010 | AC-012 | T001 | `Get_WorkItems_ReturnsUnauthorized_WhenNotAuthenticated`: 401 | Pass |
| FR-011 | AC-013 | T003 | Manual: as Viewer, Member and Admin, opened the project page. First row `#12` / "Fix login" for all three; "Add work item" offered to Member and Admin, not to Viewer | Pass |
| FR-011, FR-012, FR-013 | AC-014 | T003 | Manual: as Member, opened the project page without paging. Rows `#12` … `#3`, "Total: 12", "Page: 1 of 2", previous disabled, next enabled. Pressed next: `#2`, `#1`, "Page: 2 of 2", address `?index=1&size=10`, next disabled, previous enabled | Pass |
| FR-013 | AC-015 | T003 | Manual: opened `?index=abc&size=500`. 10 rows shown, address corrected to `?index=0&size=10` | Pass |
| FR-014 | AC-016 | T003 | Manual: opened the empty project. "No work items yet" shown; no table, no "Total:", no "Page:" | Pass |
| FR-015 | AC-017 | T002 | Manual: compared `frontend/src/lib/page.ts` with `PageConstants`. Both: index 0 to `int.MaxValue / 50` (42,949,672), size 1 to 50 | Pass |
| FR-016 | AC-018 | T004 | Manual: as Member, opened page 1, pressed next to page 2, opened "Add work item", saved "New item". Project page shown on `?index=0&size=10` with 10 rows, first row `#13` / "New item", same document (no reload). Passed in dev and on the production build | Pass |
| FR-008 | AC-019 | T003 | Manual: as the non-member, opened the project page by address. "Project not found or no access" with "Back" to `/projects`; no table, "Fix login" not shown | Pass |
| FR-011 | AC-020 | T003 | Manual: `#10` (spaces) and `#11` (no spaces), both 200 characters: full text shown, wrapped onto two lines (45 px high), no horizontal overflow | Pass |

Every FR (FR-001 to FR-016) traces to at least one AC, every AC to a task, and every AC has passing evidence. The spec has no NFR.

Regression check for T002 (spec 007 unchanged): the project list opened with `?index=abc&size=500` was corrected to `?index=0&size=5`.

## Security (Article 11)

- **Authentication:** `GET /api/v1/projects/{projectId}/work-items` sits in the `/api/v1` group, which requires authorization; not marked anonymous. AC-012 proves 401.
- **Antiforgery:** the endpoint is a GET and changes no state, so it isn't subject to antiforgery validation; the group filter still covers every mutating endpoint, so nothing was exempted.
- **Permission:** `ProjectPermission.Read`, the smallest permission, held by Admin, Member and Viewer as the spec requires. AC-001 and AC-002 prove every role passes.
- **Membership:** non-members and missing projects get the same 403 before any data is read (AC-009, AC-010, AC-019); the query is filtered by the authorized project (AC-003).
- **Validation:** paging is validated on the server (AC-007, AC-008); the client mirrors the same limits (AC-017).

## Gaps

None.

## Notes

- T004 changed the design during implementation (Article 6.4): invalidation alone did not refresh an already-cached page in development, because React StrictMode's double mount cancelled the loader's refetch. The design was amended to refetch every cached page before navigating, re-approved by the user, and AC-018 was then verified in dev and production.
- Proposal, outside this feature: the project list (spec 007) uses the same `refetchOnMount: false` pattern, so a project created after the list was loaded may not appear until a reload. Worth checking under its own ticket.
