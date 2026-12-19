# Spec 007: List my projects

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

A signed-in user sees the projects they belong to, page by page, and can open one or start a new one. The project list is the user's home in Heapify.

## Actors and permissions

| Operation | Who may do it |
| --- | --- |
| List projects | Any signed-in user. They see only projects where they are a member with any role (Viewer, Member or Admin). |

## User scenarios

1. **Main flow:** the user opens the project list. It shows a table of their projects sorted by name, 5 per page by default. Each row has a "view" action that opens the project (spec 008).
2. **Paging:** below the table are the total number of projects, "Page X of Y", and previous/next buttons. The buttons are disabled on the first and last page. The page number and page size are kept in the address, so the page can be bookmarked or shared.
3. **Create:** a "Create Project" button leads to the create form (spec 006).
4. **No projects:** the table is empty, with "Total: 0" and "Page 1 of 1".
5. **Bad address:** the address holds invalid paging values (for example `size=500`). The list opens with the defaults instead.

## Requirements

- **FR-001:** The list contains only projects in which the user is a member, whatever their role.
- **FR-002:** Each entry shows the project's name and identifier, plus an action to open it. The action is labelled "View project <name>" for assistive technology.
- **FR-003:** Entries are sorted by name, ascending. Projects with the same name keep their creation order, so paging through them is stable.
- **FR-004:** The list is paged. Page numbers start at 0 (displayed as page 1) and go up to 42,949,672; a page holds 1 to 50 entries. Every page also reports the total number of projects across all pages.
- **FR-005:** A page past the last one returns no entries, with the correct total.
- **FR-006:** A page size outside 1–50, a page number outside its range, or a missing page number or size is rejected as invalid, with a reason for the offending field where one applies.
- **FR-007:** The page shown is taken from the address, defaulting to the first page with 5 entries. Invalid values in the address fall back to these defaults. Changing page updates the address.
- **FR-008:** Listing projects requires a signed-in user.
- **FR-009:** The client and the server enforce the same paging limits.

## Acceptance criteria

- **AC-001** (FR-001): Given the user is a member of "A" and "B", and "C" exists without them, when they list projects, then only "A" and "B" are returned and the total is 2.
- **AC-002** (FR-001): Given the user is a Viewer in one project, a Member in another and an Admin in a third, when they list projects, then all three are returned.
- **AC-003** (FR-003, FR-004): Given the user belongs to "Project 2" and "Project 1", when they ask for page 0 with size 1, then only "Project 1" is returned and the total is 2.
- **AC-004** (FR-005): Given the user belongs to 2 projects, when they ask for page 5 with size 10, then no entries are returned and the total is 2.
- **AC-005** (FR-006): Given a signed-in user, when they ask for size 0, size 51, page −1 or page 42,949,673, then each request is rejected as invalid with a reason for that field.
- **AC-006** (FR-006): Given a signed-in user, when they ask without a page number, without a size, or without both, then the request is rejected as invalid.
- **AC-007** (FR-008): Given a visitor who is not signed in, when they list projects, then the request is rejected as not signed in.
- **AC-008** (FR-002, FR-007): Given a user with 6 projects, when they open the project list without paging in the address, then 5 rows are shown with "Total: 6" and "Page 1 of 2", previous is disabled and next is enabled. Pressing next shows the 6th project, "Page 2 of 2", disables next and updates the address.
- **AC-009** (FR-002): Given the project list, when the user activates a row's view action, then that project's page opens.
- **AC-010** (FR-009): Given the paging limits of the client and the server, when they are compared, then both allow page sizes 1–50 and page numbers 0–42,949,672.
- **AC-011** (FR-003): Given two projects with the same name created one after the other, when the user pages through with size 1, then the older one is on page 0 and the newer one on page 1.
- **AC-012** (FR-007): Given the address `?index=abc&size=500`, when the user opens the project list, then the first page with 5 entries is shown and the address is corrected.

## Edge cases

- **The user has no projects:** see scenario 4. No dedicated empty-state message is shown.
- **Projects created in the same millisecond with the same name:** their relative order is stable but arbitrary.

## Out of scope

- Search, filtering, sorting by other columns, and projects the user is not a member of.

## Clarifications

- 2026-12-19: How are out-of-range paging values reported? They used to surface as a server error. → Reject all of them as invalid. *(Recommendation accepted by the user.)*
- 2026-12-19: Tie-breaker for equal names? → Creation order. *(Recommendation accepted by the user.)*
- 2026-12-19: Invalid paging values in the address? → Fall back to the defaults (first page, 5 entries). *(Recommendation accepted by the user.)*
