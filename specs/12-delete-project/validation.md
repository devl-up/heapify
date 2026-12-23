# Validation 12: Delete a project

- **Status:** Pass
- **Date:** 2026-12-23
- **Based on:** spec.md (Approved), design.md (Approved), task.md (T001–T003 ticked)
- **Branch:** `feature/12-delete-project`, up to date with `origin/main` (1d4b2d1)

## Quality gates

| Side | Gate | Result |
| --- | --- | --- |
| Backend | `dotnet build` | Pass: 0 warnings, 0 errors |
| Backend | `dotnet test` | Pass: 134 passed, 0 failed, 0 skipped (12 new for this feature) |
| Frontend | `npm run build` | Pass |
| Frontend | `npm run lint` | Pass |
| Frontend | `npm run fmt:check` | Pass |

## Manual checks (frontend)

Run against this worktree's app (`PORT=5212 node scripts/dev.mjs`, backend content root in `.claude/worktrees/12-delete-project`), at `http://12.localhost:5212`, signed in as a test user who created three test projects ("Delete me" with two work items, "Keep me", "Role check"). Roles were changed directly in the local database.

- **M1 (AC-013):** As Admin of "Role check", the project page shows "Edit project", "Add work item" and a red "Delete project". After setting the role to Member and reloading: "Edit project" and "Add work item" only. After setting it to Viewer and reloading: no actions. **Pass.**
- **M2 (AC-014):** On "Delete me", "Delete project" opens a dialog titled "Delete project" reading `Delete "Delete me"? Its work items will be deleted too. This cannot be undone.` with "Cancel" and "Delete". "Cancel" closes it; the page stays, and the project and its 2 work items still exist in the database. **Pass.**
- **M3 (AC-016):** On "Role check" (Admin), the dialog was opened, then the role was lowered to Member in the database, then "Delete" was clicked. The dialog shows "Project deletion failed", the user stays on the project page, and the project still exists. After "Cancel" and reopening, the dialog no longer shows the error. **Pass.**
- **M4 (AC-015):** On "Delete me", "Delete" in the dialog leads to the project list showing only "Keep me" and "Role check" (Total: 2), with no message. The database has no project, work item or membership left for it. Opening the deleted project's address then shows "Project not found or no access" with a "Back" link (spec scenario 6). **Pass.**

## Traceability

| FR | AC | Task | Evidence | Result |
| --- | --- | --- | --- | --- |
| FR-001, FR-002 | AC-001 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsNoContent_WhenAdminDeletes` | Pass |
| FR-003 | AC-002 | T001 | `DeleteProjectTests.Delete_DeleteProject_RefusesProjectOperations_WhenProjectDeleted` (view, list work items, add work item, rename: each 403 identical to a missing project) | Pass |
| FR-003 | AC-003 | T001 | `DeleteProjectTests.Delete_DeleteProject_RemovesProjectFromList_WhenProjectDeleted` | Pass |
| FR-004 | AC-004 | T001 | `DeleteProjectTests.Delete_DeleteProject_KeepsOtherProjects_WhenProjectDeleted` | Pass |
| FR-005 | AC-005 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsForbidden_WhenNotAdmin(role: Member)` | Pass |
| FR-005 | AC-006 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsForbidden_WhenNotAdmin(role: Viewer)` | Pass |
| FR-006 | AC-007 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsForbidden_WhenNotMember` | Pass |
| FR-006 | AC-008 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsSameForbidden_WhenProjectDoesNotExist` | Pass |
| FR-006 | AC-009 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsSameForbidden_WhenProjectAlreadyDeleted` | Pass |
| FR-007 | AC-010 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsNotFound_WhenProjectIdMalformed` | Pass |
| FR-008 | AC-011 | T001 | `DeleteProjectTests.Delete_DeleteProject_ReturnsUnauthorized_WhenNotAuthenticated` | Pass |
| FR-008 | AC-012 | T001 | `AntiforgeryProtectionTests.Delete_DeleteProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` | Pass |
| FR-009 | AC-013 | T003 | Manual check M1 | Pass |
| FR-010 | AC-014 | T003 (T002) | Manual check M2 | Pass |
| FR-011 | AC-015 | T003 (T002) | Manual check M4 | Pass |
| FR-011 | AC-016 | T003 (T002) | Manual check M3 | Pass |

Every FR has at least one AC, every AC a task and passing evidence. There are no NFRs.

## Security (Article 11)

- **Authentication:** the endpoint sits under `/api/v1` without `.AllowAnonymous()`; AC-011 proves 401.
- **Antiforgery:** `DELETE` runs `AntiforgeryEndpointFilter`; AC-012 proves 400 without the token.
- **Permission:** `ProjectPermission.Manage`, held only by Admins (spec: Admins only); AC-005 and AC-006 prove Members and Viewers get 403.
- **Membership:** non-members, missing and already-deleted projects get an identical 403 (AC-007 to AC-009), so the response never reveals whether a project exists.

## Gaps

None.
