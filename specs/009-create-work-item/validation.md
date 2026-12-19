# Validation 009: Create a work item

- **Status:** Pass
- **Date:** 2026-12-19
- **Based on:** spec.md, design.md, task.md (all Approved; T001–T005 ticked)

## Quality gates

| Gate | Result |
| --- | --- |
| `dotnet build` | Pass: 0 warnings, 0 errors |
| `dotnet test` | Pass: 87/87 (whole suite; 28 cases for this feature) |
| `npm run build` | Pass |
| `npm run lint` | Pass: exit 0, no issues |
| `npm run fmt:check` | Pass |

The running dev backend locked `bin/`, so the backend gates were run with `--artifacts-path` (CLAUDE.md).

## Manual check setup

- **Servers:** the backend (`https://localhost:7156`) and `npm run dev` (`:5173`), started from `.claude/launch.json`, with the `AddWorkItems` migration applied to the dev database.
- **User:** signed in as the test user from `TestUser.cs`.
- **Projects:** "WI Member project" (Member), "WI Admin project" (Admin), "WI Viewer project" (Viewer) and "WI Not mine" (no membership). Roles were set through `psql`.

## Traceability

| FR | AC | Task | Evidence | Result |
| --- | --- | --- | --- | --- |
| FR-001, FR-004, FR-006 | AC-001 | T003 | `CreateWorkItemTests.Post_CreateWorkItem_ReturnsCreated_WhenValidRequest`: 201, body number 1, no `Location`, row stored with title, description and number 1 | Pass |
| FR-001 | AC-002 | T003 | `…ReturnsCreated_WhenMemberOrAdmin(role: Member)`, `(role: Admin)` | Pass |
| FR-004 | AC-003 | T003 | `…ReturnsNextNumber_WhenProjectHasWorkItems`: third item gets 3 | Pass |
| FR-005 | AC-004 | T003 | `…ReturnsNumberOne_WhenOtherProjectHasWorkItems`: project B gets 1, project A's next number is still 3 | Pass |
| FR-005, NFR-001 | AC-005 | T003 | `…ReturnsDistinctNumbers_WhenCreatedConcurrently`: 10 concurrent requests all 201, numbers {1..10} in the responses and in the database, next number 11. Rerun 3 more times during implement, all passed | Pass |
| FR-002, FR-007 | AC-006 | T003 | `…ReturnsBadRequest_WhenTitleInvalid(title: "")`: key `title`, nothing stored, next number still 1 | Pass |
| FR-002, FR-007 | AC-007 | T003 | `…WhenTitleInvalid(title: "   ")` | Pass |
| FR-002, FR-007 | AC-008 | T003 | `…WhenTitleInvalid(title: <201 characters>)` | Pass |
| FR-002 | AC-009 | T003 | `…StoresTrimmedTitle_WhenTitleValid` (padded title; 200 characters; 200 padded) | Pass |
| FR-003, FR-007 | AC-010 | T003 | `…ReturnsBadRequest_WhenDescriptionTooLong` (10,001 once trimmed: key `description`, nothing stored, next number 1). Accepted case: `…StoresTrimmedDescription_WhenDescriptionValid` (10,000 padded with spaces and blank lines → stored as 10,000) | Pass |
| FR-003 | AC-011 | T003 | `…StoresNoDescription_WhenDescriptionBlank` (null; ""; spaces and blank lines): stored as no description | Pass |
| FR-008 | AC-012 | T003 | `…ReturnsForbidden_WhenViewer`: 403, nothing stored, next number 1 | Pass |
| FR-009 | AC-013 | T003 | `…ReturnsForbidden_WhenNotMember`: 403, nothing stored | Pass |
| FR-009 | AC-014 | T003 | `…ReturnsSameForbidden_WhenProjectDoesNotExist`: same status and problem body as a non-member | Pass |
| FR-010 | AC-015 | T003 | `…ReturnsNotFound_WhenProjectIdMalformed` (`not-an-id` → 404) | Pass |
| FR-011 | AC-016 | T003 | `…ReturnsUnauthorized_WhenNotAuthenticated`: 401, nothing stored | Pass |
| FR-011 | AC-017 | T003 | `AntiforgeryProtectionTests.Post_CreateWorkItem_ReturnsBadRequest_WhenAntiforgeryTokenMissing`: 400, nothing stored | Pass |
| FR-012 | AC-018 | — | *Removed in the spec* | — |
| FR-013 | AC-019 | T005 | Manual, Member: project list → "View project WI Member project" → "Add work item" shown. Clicking it opens "Add Work Item" with one text input (Title), one textarea (Description), "Save", and a "Back" link to the project. Admin: on "WI Admin project" the action is shown, the form opens, and "Back" returns to the project page | Pass |
| FR-013 | AC-020 | T005 | Manual, Viewer: on "WI Viewer project" the header shows the project and the page has no "Add work item" | Pass |
| FR-014 | AC-021 | T004 | Manual: Save on the empty form → "Title is required". A 201-character title → "Title must be at most 200 characters long". A valid title with a 10,001-character description → "Description must be at most 10,000 characters long". Save is disabled while invalid, and the network log shows no request to `…/work-items` | Pass |
| FR-015 | AC-022 | T004 | Manual: saved "My first item" with an empty description → `POST` 201 `{"number":2}` (item 1 came from the implement check), back on the project page with no message. In the database: number 2, no description, next number 3 | Pass |
| FR-015 | AC-023 | T004 | Manual: form filled with "Kept title" and "Kept description", role lowered to Viewer in the database, Save → `POST` 403. "Work item creation failed" shows and both values are kept. Next number was unchanged by the refusal | Pass |
| FR-016 | AC-024 | T003 | `…ReturnsCreated_WhenTitleAlreadyUsed`: two "Fix login" items, numbers 1 and 2. Also seen manually: two "My first item" items, numbers 1 and 2 | Pass |
| FR-017 | AC-025 | — | *Removed in the spec* | — |
| FR-018 | AC-026 | T002 | `GetProjectTests.Get_Project_ReturnsOk_WhenMemberWithAnyRole(role: Viewer / Member / Admin)`: role returned equals the seeded role. The test refuses integer enum values, so the role must be serialized as a name | Pass |
| FR-003 | AC-027 | T003 | `…StoresTrimmedDescription_WhenDescriptionValid("\n  Line one\n\nLine two  \n\n")` → `"Line one\n\nLine two"` | Pass |
| FR-019 | AC-028 | T004 | Manual, Viewer: opened `/projects/<WI Viewer project>/work-items/create` → "Back" (to the project) and "You can't add work items to this project"; no form | Pass |
| FR-020 | AC-029 | T004 | Manual, non-member: opened `/projects/<WI Not mine>/work-items/create` → "Back" (to `/projects`) and "Project not found or no access"; no form | Pass |

Every active FR and NFR traces to at least one passing AC. FR-012 and FR-017, with AC-018 and AC-025, were removed during clarification.

## Security check (Article 11)

- **11.1 Authentication:** `POST /api/v1/projects/{projectId}/work-items` sits in the authenticated `/api/v1` group, so an anonymous request gets 401 (AC-016).
- **11.2 Antiforgery:** the endpoint is covered by the group's antiforgery filter, so a missing token gets 400 (AC-017).
- **11.3 Permission:** the endpoint requires `ProjectPermission.Write` (Admin and Member). A Viewer gets 403 (AC-012). Viewing a project still requires `Read` (spec 008).
- **11.4 Membership:**
  - Non-members and missing projects get an identical 403 (AC-013, AC-014).
  - The role in the view-project response is read only after the `Read` check passes, and only for the current user.
  - No list query was added.
- **11.5 Matching limits:** the server validator is authoritative: title 1–200 and description up to 10,000, both after trimming, with matching column lengths. The Zod schema mirrors both limits and the trimming (AC-021).

## Gaps

None.

## Observations (not gaps)

- **Console error after a failed save (resolved 2026-12-19):** the browser logged "Uncaught (in promise) AxiosError" because the form's `onSubmit` didn't catch the rejection from `mutateAsync`. The create-project form had the same pattern. Both forms now catch it (`.catch(() => undefined)`) and still show the failure through the mutation's error state. This is a refactor with no observable behaviour change (Article 1.2).
  - **Re-checked in the browser:** a save without the protection token got 400 in both forms. Each showed its failure message, and no "Uncaught (in promise)" was logged.
  - **Frontend gates after the fix:** build, lint and format check all pass.
- **Design correction during implement:** the table names in `design.md` were corrected to singular, recorded under its "Corrections" section. This was wording only, with your approval.
