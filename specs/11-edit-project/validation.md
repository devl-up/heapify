# Validation 11: Edit a project

- **Status:** Pass
- **Based on:** spec.md, design.md, task.md (all Approved, 2026-12-22)
- **Validated at:** `63084a1` on `feature/11-edit-project`, up to date with `origin/main` (`197c23f`, nothing to merge)
- **Created:** 2026-12-22
- **Last updated:** 2026-12-22

## Quality gates (Article 9)

| Side | Gate | Result |
| --- | --- | --- |
| Backend | `dotnet build` (warnings as errors) | Pass: 0 warnings, 0 errors |
| Backend | `dotnet test` | Pass: 104 passed, 0 failed, 0 skipped |
| Frontend | `npm run build` | Pass |
| Frontend | `npm run lint` | Pass: no findings |
| Frontend | `npm run fmt:check` | Pass: all 57 files formatted |

No migration (design §Domain and data), no new dependency, no suppressed rule or skipped test.

## Manual checks (frontend, Article 8.4)

Run on 2026-12-22 against this worktree's app (`node scripts/dev.mjs`, `PORT=5311`; the backend log showed this worktree as `Content root path`), opened at `http://11.localhost:5311` in Chrome through Claude in Chrome. Four test users were registered (Admin, Member, Viewer, non-member). The Admin created the project; the Member and Viewer roles were set in the local database. The code under test is `353875e`; `63084a1` only ticks `task.md`.

| Check | Steps | Observed | Result |
| --- | --- | --- | --- |
| Create form re-check (T003; spec 006 AC-008, AC-009) | Admin opens "Create Project"; saves empty; types 51 characters and saves; enters a valid name and saves | "Name is required"; "Name must be at most 50 characters long"; the project is created and listed | Pass |
| AC-014 (Admin) | Project page → "Edit project" → "Back" | Form "Edit Project" with a single "Name" field containing the current name, "Save" and "Back"; "Back" returns to the project page with the name unchanged | Pass |
| AC-014 (Member) | Signed in as the Member, project page → "Edit project" | "Edit project" shown; the form opens with the current name prefilled, "Save" and "Back" | Pass |
| AC-015 | Signed in as the Viewer, open the project page | No "Edit project" (and no "Add work item") action | Pass |
| AC-016 | Network log cleared; empty name → Save; 51 characters → Enter | "Name is required", then "Name must be at most 50 characters long"; no `/api/` request in the network log | Pass |
| AC-017 | Name "New name" → Save; then open the project list | One `PUT /api/v1/projects/{id}` → 204, then the project is refetched; the project page header shows "New name" with no message; the list shows "New name" | Pass |
| AC-018 | As the Member, open the form; lower the Member to Viewer in the database; type "Member typed" and save | `PUT` → 403; "Project update failed" shown; the field still holds "Member typed" | Pass |
| AC-019 | As the Viewer, open `/projects/{id}/edit` | "You can't edit this project" with a "Back" link to `/projects/{id}`; no form | Pass |
| AC-020 | As the non-member, open `/projects/{id}/edit` | "Project not found or no access" with a "Back" link to `/projects` | Pass |

## Traceability

Backend tests are in `Heapify.IntegrationTests/Projects/UpdateProjectTests` unless stated otherwise. Each was read to confirm it asserts its AC, including the stored state where the AC says "unchanged".

| FR / NFR | AC | Task | Evidence | Result |
| --- | --- | --- | --- | --- |
| FR-001, FR-004 | AC-001 | T002 | `Put_UpdateProject_ReturnsNoContent_WhenAdminRenames`: 204; the project row equals id, "Renamed project", `NextNumber` 3; the member and its Admin role and both work items (numbers 1 and 2) are unchanged | Pass |
| FR-001 | AC-002 | T002 | `Put_UpdateProject_ReturnsNoContent_WhenMemberRenames`: 204, name stored | Pass |
| FR-002, FR-005 | AC-003, AC-004, AC-005 | T001, T002 | `Put_UpdateProject_ReturnsBadRequest_WhenNameInvalid` ("", "   ", 51 characters): 400 with a `name` key; name unchanged | Pass |
| FR-002 | AC-006 | T001, T002 | `Put_UpdateProject_StoresTrimmedName_WhenNameValid` ("  Padded name  ", 50 characters, 50 characters padded): 204, stored trimmed | Pass |
| FR-003 | AC-007 | T002 | `Put_UpdateProject_ReturnsNoContent_WhenNameUsedByAnotherProject`: both projects named "Alpha" | Pass |
| FR-006 | AC-008 | T002 | `Put_UpdateProject_ReturnsForbidden_WhenViewer`: 403, name unchanged | Pass |
| FR-007 | AC-009 | T002 | `Put_UpdateProject_ReturnsForbidden_WhenNotMember`: 403, name unchanged | Pass |
| FR-007 | AC-010 | T002 | `Put_UpdateProject_ReturnsSameForbidden_WhenProjectDoesNotExist`: 403, body equal to the non-member response (`ReadComparableProblemAsync`) | Pass |
| FR-008 | AC-011 | T002 | `Put_UpdateProject_ReturnsNotFound_WhenProjectIdMalformed`: 404 | Pass |
| FR-009 | AC-012 | T002 | `Put_UpdateProject_ReturnsUnauthorized_WhenNotAuthenticated`: 401, name unchanged | Pass |
| FR-009 | AC-013 | T002 | `AntiforgeryProtectionTests.Put_UpdateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing`: 400, name unchanged | Pass |
| FR-011 | AC-014, AC-015 | T004 | Manual checks AC-014 (Admin, Member), AC-015 | Pass |
| FR-012 | AC-016 | T003, T004 | Manual check AC-016, plus the create form re-check | Pass |
| FR-010, FR-013 | AC-017 | T004 | Manual check AC-017 | Pass |
| FR-013 | AC-018 | T004 | Manual check AC-018 | Pass |
| FR-014 | AC-019 | T004 | Manual check AC-019 | Pass |
| FR-015 | AC-020 | T004 | Manual check AC-020 | Pass |
| FR-016 | AC-021 | T002 | `Put_UpdateProject_ReturnsNoContent_WhenNameUnchanged`: 204, project row unchanged | Pass |
| NFR-001 | AC-022 | T002 | `Put_UpdateProject_KeepsLastSavedName_WhenTwoUsersSave`: Admin saves "Name A", Member saves "Name B", both 204, final name "Name B" | Pass |

Every FR and NFR has at least one AC, every AC has a task and passing evidence, and all four tasks are ticked. The create-project refactor (T001, T003) is also covered by the existing `CreateProjectTests`, which pass within the 104.

## Security (Article 11)

- **Authentication (11.1):** `PUT /api/v1/projects/{id}` sits in the `/api/v1` group, which requires authorization; it is not `AllowAnonymous` (AC-012).
- **Antiforgery (11.2):** the group's `AntiforgeryEndpointFilter` applies; no exemption (AC-013).
- **Permission (11.3):** the endpoint checks `ProjectPermission.Write` before the handler runs: Admin and Member allowed, Viewer refused (AC-001, AC-002, AC-008), as the spec's permission table requires.
- **Membership (11.4):** a non-member and a missing project get the same 403, and no project data is returned (AC-009, AC-010). The endpoint returns no body on success.
- **Shared limits (11.5):** the 50-character limit has one source per side, `ProjectConstants.MaximumNameLength` and `src/lib/project.ts` (`PROJECT_NAME_MAX_LENGTH`), and both trim before checking.

## Gaps

None blocking. Notes:

- The manual checks used Chrome through Claude in Chrome rather than the desktop app's built-in browser that CLAUDE.md names. The steps and the app under test are the same.
- AC-022 is proved with two saves in sequence, as the design's test strategy specifies. Truly simultaneous requests rely on Postgres row locking (design §Flows) and aren't exercised by a test.
