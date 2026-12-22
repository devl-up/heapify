# Spec 10: List a project's work items

- **Status:** Clarified
- **Created:** 2026-12-22
- **Last updated:** 2026-12-22

## Summary

Project members can add work items to a project (spec 009), but they can't see them afterwards: the project page shows nothing except the "Add work item" action. This feature lets every member of a project, whatever their role, see the project's work items on the project page, newest first and page by page, each with its number and title. The team can then see what work is tracked and refer to an item by its number. It is also where work item numbers first appear, written as `#12` (spec 009, Clarifications).

## Actors and permissions

| Operation | Admin | Member | Viewer | Not a member |
| --- | --- | --- | --- | --- |
| List a project's work items | yes | yes | yes | refused |

Listing is read-only, so every role may do it, as with viewing the project itself (spec 008).

## User scenarios

1. **Main flow:** a member opens a project (spec 008). The body of the project page shows a table of the project's work items, under the "Add work item" action when the user is offered it. Each row shows the work item's number (as `#12`) and its title.
2. **Order:** work items are listed newest first, by number descending, so the most recently added work item is at the top of the first page.
3. **Paging:** below the table are the total number of work items, "Page X of Y", and previous/next buttons, as on the project list (spec 007). The buttons are disabled on the first and last page. A page shows 10 work items by default. The page number and page size are kept in the project page's address, so the page can be bookmarked or shared.
4. **After adding:** a Member adds a work item (spec 009) and returns to the project page. It opens on the first page of the list, with the new work item at the top.
5. **Viewer:** a Viewer opens the project. They see the same list as Admins and Members, but without "Add work item" (spec 009 FR-013).
6. **No work items:** the project has no work items yet. Instead of the table, the page shows "No work items yet", without the total or the paging controls.
7. **Bad address:** the address holds invalid paging values (for example `size=500`). The list opens with the defaults instead.
8. **No access:** a user who is not a member of the project, or a user asking for a project that does not exist, is refused, and the response doesn't reveal whether the project exists. The project page shows "Project not found or no access" (spec 008 FR-007).

## Requirements

- **FR-001:** A member of a project, with any role (Admin, Member or Viewer), can list the project's work items.
- **FR-002:** The list contains only the work items of that project, never those of another project.
- **FR-003:** Each entry gives the work item's identifier, number and title. The description is not part of the list.
- **FR-004:** Entries are sorted by number, descending (newest first). Numbers are unique within a project (spec 009 FR-005), so the order is stable while paging.
- **FR-005:** The list is paged with the same limits as the project list (spec 007 FR-004): page numbers start at 0 (shown as page 1) and go up to 42,949,672, and a page holds 1 to 50 entries. Every page also reports the total number of work items in the project.
- **FR-006:** A page past the last one returns no entries, with the correct total.
- **FR-007:** A page size outside 1–50, a page number outside its range, or a missing page number or size is rejected as invalid, with a reason for the offending field where one applies.
- **FR-008:** A signed-in user who is not a member of the project is refused for lack of permission. A project that does not exist is refused in exactly the same way, so the response never shows whether a project exists (as spec 008 FR-003).
- **FR-009:** A project identifier that is not well formed is treated as not found (as spec 008 FR-004).
- **FR-010:** Listing work items requires a signed-in user.
- **FR-011:** The body of the project page shows the project's work items in a table to every member of the project, under the "Add work item" action when it is offered. Each row shows the number, written as `#` followed by the number (for example `#12`), and the title. Titles are shown in full and wrap onto several lines when they are long.
- **FR-012:** Below the table are the total number of work items, "Page X of Y", and previous/next buttons, disabled on the first and last page respectively.
- **FR-013:** The page of the list shown is taken from the project page's address, defaulting to the first page with 10 entries. Invalid values in the address fall back to these defaults. Changing page updates the address.
- **FR-014:** When the project has no work items, the page shows "No work items yet" in place of the table, and no total or paging controls.
- **FR-015:** The client and the server enforce the same paging limits.
- **FR-016:** A work item added to the project appears in the list the next time the project's work items are shown. After saving a new work item (spec 009 FR-015), the user lands on the first page of the list with the default page size, where the new work item is at the top.

## Acceptance criteria

- **AC-001** (FR-001, FR-003): Given the user is a Viewer of "Project 1", which has work item 1 "First item" with a description, when they list its work items, then the entry for work item 1 is returned with its identifier, number 1 and title "First item" but no description, and the total is 1.
- **AC-002** (FR-001): Given the user is a Member of one project and an Admin of another, each with one work item, when they list the work items of each, then each list is returned.
- **AC-003** (FR-002): Given "Project A" has work items 1 and 2 and "Project B" has work item 1, when a member of both lists the work items of "Project B", then only "Project B"'s work item is returned and the total is 1.
- **AC-004** (FR-004, FR-005): Given "Project 1" has work items 1, 2 and 3, when the user asks for page 0 with size 2, then work items 3 and 2 are returned, in that order, and the total is 3; page 1 with size 2 returns work item 1.
- **AC-005** (FR-006): Given "Project 1" has 2 work items, when the user asks for page 5 with size 10, then no entries are returned and the total is 2.
- **AC-006** (FR-005): Given "Project 1" has no work items, when a member lists them, then no entries are returned and the total is 0.
- **AC-007** (FR-007): Given a member of "Project 1", when they ask for size 0, size 51, page −1 or page 42,949,673, then each request is rejected as invalid with a reason for that field.
- **AC-008** (FR-007): Given a member of "Project 1", when they ask without a page number, without a size, or without both, then the request is rejected as invalid.
- **AC-009** (FR-008): Given "Project 1" exists and the user is not a member, when they list its work items, then they are refused for lack of permission.
- **AC-010** (FR-008): Given no project exists with a given identifier, when the user lists its work items, then they are refused exactly as in AC-009.
- **AC-011** (FR-009): Given the project identifier `not-an-id`, when the user lists its work items, then it is reported as not found.
- **AC-012** (FR-010): Given a visitor who is not signed in, when they list the work items of any project, then the request is rejected as not signed in.
- **AC-013** (FR-011): Given a Viewer, a Member and an Admin of "Project 1", which has work item 12 "Fix login", when each opens the project page, then each sees a row reading `#12` and "Fix login". The Member and the Admin see the table under "Add work item"; the Viewer sees no "Add work item".
- **AC-014** (FR-011, FR-012, FR-013): Given "Project 1" has 12 work items, when a member opens the project page without paging in the address, then work items `#12` to `#3` are shown with "Total: 12" and "Page 1 of 2", previous is disabled and next is enabled. Pressing next shows `#2` and `#1`, "Page 2 of 2", disables next, enables previous and updates the address.
- **AC-015** (FR-013): Given the address of "Project 1"'s page with `?index=abc&size=500`, when the user opens it, then the first page with 10 entries is shown and the address is corrected.
- **AC-016** (FR-014): Given "Project 1" has no work items, when a member opens the project page, then "No work items yet" is shown, with no table, total or paging controls.
- **AC-017** (FR-015): Given the paging limits of the client and the server, when they are compared, then both allow page sizes 1–50 and page numbers 0–42,949,672.
- **AC-018** (FR-016): Given a Member of "Project 1" viewing page 2 of its work items, when they open the add form and save the title "New item", then the project page shows the first page of the list, with the default page size, and the new work item at the top with its number and title, without the user reloading the page.
- **AC-019** (FR-008): Given a signed-in user who is not a member of "Project 1", when they open its project page by address, then "Project not found or no access" is shown with a "Back" link to the project list, and no work items are shown.
- **AC-020** (FR-011): Given "Project 1" has a work item whose title is 200 characters long, when a member opens the project page, then the whole title is shown, wrapping onto several lines, without being cut short.

## Edge cases

- **Membership removed or project unreachable while the page is open:** the next load of the page is refused and shows "Project not found or no access" (FR-008, AC-019).
- **Session ended while on the page:** the user is sent to sign in (spec 005), not shown the no-access message.
- **Work items added by someone else while the page is open:** they appear the next time the list is loaded; the list does not update live. Because the list is newest first, a page other than the first may then show items that were on the previous page.
- **Long titles:** shown in full and wrapped (FR-011, AC-020).
- **Duplicate titles:** allowed (spec 009 FR-016); the number tells them apart in the list.
- **Page past the end in the address:** no rows are shown, with the correct total and paging controls (FR-006), so the user can go back with "previous". "No work items yet" is shown only when the project has no work items at all (FR-014).
- **Other actions on the project page:** feature 11 (edit a project, in progress) may add an "Edit project" action to the project page. The list stays in the body, under the page's actions.

## Out of scope

- Viewing a single work item, editing it, deleting it or moving it to another project. Rows therefore have no "open" action.
- Showing descriptions in the list.
- Search, filtering, and sorting by anything other than the number.
- Live updates of the list while it is open.
- Status, assignee, type, priority, labels, due dates, creator and creation time: work items don't have them (spec 009).
- A project key or prefix for work item numbers (for example `HEAP-12`).

## Clarifications

- 2026-12-22: Where is the list shown? → In the body of the project page, under the "Add work item" action. *(Recommendation accepted by the user.)*
- 2026-12-22: What does each row show? → The number (as `#12`) and the title only; no description. *(Recommendation accepted by the user.)*
- 2026-12-22: In which order are work items listed? → Newest first: by number, descending. *(Recommendation accepted by the user.)*
- 2026-12-22: How many work items does a page show by default? → 10, within the shared 1–50 limit. *(Recommendation accepted by the user.)*
- 2026-12-22: What is shown when the project has no work items? → "No work items yet", in place of the table, with no total or paging controls. *(Recommendation accepted by the user.)*
- 2026-12-22: How are long titles shown? → In full, wrapping onto several lines. *(Recommendation accepted by the user.)*
- 2026-12-22: Which page does the user land on after adding a work item? → The first page with the default size, where the new item is at the top. *(Recommendation accepted by the user.)*
