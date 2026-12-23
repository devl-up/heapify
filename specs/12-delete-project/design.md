# Design 12: Delete a project

- **Status:** Approved
- **Based on:** [spec 12](spec.md) (Approved)
- **Created:** 2026-12-23
- **Last updated:** 2026-12-23

## Approach

A new `DELETE /api/v1/projects/{id}` endpoint, restricted to `ProjectPermission.Manage` (Admins only), calls a new `DeleteProject` command. The command deletes the project row with a single `ExecuteDeleteAsync`; the database's existing `ON DELETE CASCADE` foreign keys remove its memberships and work items in the same statement. No schema change is needed.

On the frontend, the project page gets a "Delete project" button for Admins that opens a confirmation dialog built on base-ui's `AlertDialog` (wrapped as a new `components/ui/alert-dialog.tsx`). Confirming calls the API; on success the app goes to the project list and drops the deleted project's cached queries; on failure the dialog stays open and shows "Project deletion failed".

## Requirement coverage

| Requirement | Design sections |
| --- | --- |
| FR-001 | §Application `DeleteProject`, §API |
| FR-002 | §Domain and data (cascades), §Application `DeleteProject` |
| FR-003 | §Domain and data (cascades remove the memberships every other operation checks), §API, §Frontend (cache removal) |
| FR-004 | §Application `DeleteProject` (deletes by id only), §Domain and data (cascades only from the project row) |
| FR-005 | §API (`Manage` permission) |
| FR-006 | §API (membership check; zero rows deleted → same 403) |
| FR-007 | §API (`{id:guid}` route constraint) |
| FR-008 | §API (auth by default, antiforgery filter) |
| FR-009 | §Frontend (button shown when `role === "Admin"`) |
| FR-010 | §Frontend `DeleteProjectDialog` |
| FR-011 | §Frontend `DeleteProjectDialog` (navigation, failure alert), §Flows |

## Domain and data

- No new entity and no change to `Project`, `Member` or `WorkItem`.
- `MemberConfiguration` and `WorkItemConfiguration` already declare their foreign keys to `Project` with `DeleteBehavior.Cascade`, and the `Initial` and `AddWorkItems` migrations created them with `ON DELETE CASCADE`. Deleting a `project` row therefore deletes its `member` and `work_item` rows atomically, and nothing else: users and other projects have no foreign key to the deleted project (FR-002, FR-004).
- **Migration:** none.

## Application

### `Projects/Commands/DeleteProject` (FR-001, FR-002, FR-004)

```csharp
public static class DeleteProject
{
    public sealed record Request { public required Guid Id { get; init; } }

    public sealed class Handler(IApplicationDbContext dbContext, IValidator<Request> validator)
        : IRequestHandler<Request, bool>
    // Returns true when the project was deleted, false when no project had that id.
}
```

- Validates, then runs `dbContext.Set<Project>().Where(p => p.Id == request.Id).ExecuteDeleteAsync(ct)` and returns `affectedRows > 0`. The cascades run in the same statement, so there is no explicit transaction.
- **Validator:** `Id` NotEmpty (as `UpdateProject`).
- The `bool` result lets the endpoint refuse a delete that raced another delete of the same project (spec edge case "Two Admins delete at the same time").

### `UpdateProject` comment (no behaviour change)

Its handler comment says the affected rows aren't checked because "projects can't be deleted", which is no longer true. The comment is corrected to say that a project deleted between the authorization and the update leaves nothing to update, so the save does nothing and the user then sees "Project not found or no access" on the project page. Spec 11's behaviour is unchanged; see §Decisions.

## API

### `DELETE /api/v1/projects/{id:guid}`: `Projects/Endpoints/DeleteProjectEndpoint`

| | |
| --- | --- |
| Auth | Required (default for `/api/v1`, FR-008) |
| Antiforgery | `AntiforgeryEndpointFilter`, as for every non-GET request (FR-008) |
| Permission | `ProjectPermission.Manage`, the smallest permission held by Admins only (FR-005) |
| Request | Route `id`; no body |
| Response | No body |

Steps: `authorizationService.AuthorizeAsync(user, id, new PermissionRequirement(ProjectPermission.Manage))`; on failure `Results.Forbid()`. Then `DeleteProject.Handler`; if it returns `false`, `Results.Forbid()` (the project vanished after the check, refused like a missing one, FR-006); otherwise `Results.NoContent()`.

| Status | When |
| --- | --- |
| 204 No Content | Admin deleted the project (FR-001) |
| 400 Bad Request | Missing or invalid antiforgery token (FR-008) |
| 401 Unauthorized | Not signed in (FR-008) |
| 403 Forbidden | Member, Viewer, not a member, project missing or already deleted (FR-005, FR-006) |
| 404 Not Found | Id not a GUID: route constraint doesn't match (FR-007) |

Declared with `.Produces(204)`, `.Produces(403)`, `.WithTags("Projects")`. It accepts no input other than the route id, so it doesn't declare `.ProducesValidationProblem()`.

## Frontend

### api / queries / types

- `src/api/projects/api.ts`: add `remove(projectId, signal?)` → `apiClient.delete<void>(\`${url}/${projectId}\`)`, exported as `projectApi.remove` (`delete` is a reserved word).
- No new types or query options.

### UI component: `src/components/ui/alert-dialog.tsx` + `alert-dialog.styles.ts`

Thin Tailwind wrappers over `@base-ui/react/alert-dialog` (`Root`, `Trigger`, `Portal`, `Backdrop`, `Popup`, `Title`, `Description`, `Close`), exported as `AlertDialog`, `AlertDialogTrigger`, `AlertDialogPopup` (renders portal, backdrop and popup), `AlertDialogTitle`, `AlertDialogDescription`, `AlertDialogClose`. Styles via `cva` in the sibling `*.styles.ts` and `cn()`, following `button`/`alert`.

`button.styles.ts` gets a `danger` intent (`border border-red-500 bg-red-500 text-white hover:bg-red-500/80`), reusing the red already used by `Alert` `intent="error"`, for the destructive buttons.

### Component: `src/routes/_authenticated/projects/$projectId/-components/delete-project-dialog.tsx`

`DeleteProjectDialog({ projectId, projectName })` (FR-010, FR-011):

- Trigger: `Button intent="danger"` with a `Trash2` icon and "Delete project".
- Popup: title "Delete project", description `Delete "<projectName>"? Its work items will be deleted too. This cannot be undone.`, an `AlertDialogClose` "Cancel" button (`intent="ghost"`) and a "Delete" button (`intent="danger"`, disabled while the mutation is pending).
- `useMutation({ mutationKey: ["delete-project"], mutationFn: () => projectApi.remove(projectId), onSuccess })`. `onSuccess`: invalidate `getProjectsKey`, `navigate({ to: "/projects" })`, then `removeQueries` for `getProjectKey(projectId)` and `getWorkItemsKey(projectId)`. Navigating before removing avoids the still-mounted project page refetching the deleted project and flashing its error page.
- On error the dialog stays open and shows `<Alert intent="error">Project deletion failed</Alert>`; reopening after cancel resets the mutation so an old error isn't shown.
- No success message (spec Clarifications).

### Route: `projects/$projectId/index.tsx`

The actions row stays visible to non-Viewers; inside it, `DeleteProjectDialog` is rendered only when `projectQuery.data.role === "Admin"` (FR-009). Members keep "Edit project" and "Add work item". No new route: the dialog has no address, so there is no "opened by address" case.

### Forms

None: the dialog takes no input, so there is no Zod schema.

## Flows

```mermaid
sequenceDiagram
    actor A as Admin
    participant P as Project page (SPA)
    participant API as DELETE /api/v1/projects/{id}
    participant Auth as ProjectPermissionAuthorizationHandler
    participant H as DeleteProject.Handler
    participant DB as Postgres

    A->>P: "Delete project"
    P-->>A: Dialog (name, warning, Delete / Cancel)
    A->>P: "Delete"
    P->>API: DELETE + X-XSRF-TOKEN
    API->>Auth: Manage on project id
    Auth->>DB: member (project, user)
    alt not Admin / not member / missing
        API-->>P: 403
        P-->>A: "Project deletion failed" in dialog
    else Admin
        API->>H: Request(id)
        H->>DB: DELETE FROM project WHERE id (cascades members, work items)
        alt 0 rows (deleted concurrently)
            API-->>P: 403
            P-->>A: "Project deletion failed" in dialog
        else 1 row
            API-->>P: 204
            P->>P: invalidate project list, navigate /projects, drop project caches
            P-->>A: Project list without the project
        end
    end
```

## Decisions and constraints

- **Hard delete via database cascades** rather than loading and removing entities in EF or a soft-delete flag: the spec makes deletion permanent (Clarifications), and the cascades already exist, so one statement deletes everything atomically and no migration is needed.
- **`ProjectPermission.Manage`**: the existing permission held only by Admins; `Write` would let Members delete (FR-005).
- **`Handler` returns `bool`**: the only deviation from "commands without a response" like `UpdateProject`. It lets the endpoint honour the spec edge case where a concurrent delete wins the race (refused as missing, FR-006) rather than answering 204 for a delete that did nothing.
- **Races with other features (accepted, not changed):** a rename or a new work item whose authorization passed just before the project was deleted finds nothing to write. Renaming then does nothing and returns 204, after which the edit page navigates to the project page, which shows "Project not found or no access". Adding a work item fails (the number reservation finds no project) and the form shows its failure message. Both match spec 12's edge case for other members ("next action or visit is refused … or the form's failure message"). Making those endpoints answer 403 in the race would change specs 009 and 11 and is not required by spec 12.
- **Dialog instead of a page:** the spec asks for a confirmation dialog on the project page (FR-010); base-ui's `AlertDialog` gives focus trapping and Escape handling. It is added as a `components/ui` wrapper to follow the existing convention.
- **New dependencies:** none (`@base-ui/react`, `lucide-react` and `@tanstack/react-query` are already used).

## Test strategy

Integration tests in `backend/tests/Heapify.IntegrationTests/Projects/DeleteProjectTests.cs`, plus one in `Auth/AntiforgeryProtectionTests.cs` beside the other endpoints' antiforgery tests. Frontend ACs are manual browser checks against the `app` launch config (Article 8.4).

| AC | Evidence |
| --- | --- |
| AC-001 | `Delete_DeleteProject_ReturnsNoContent_WhenAdminDeletes`: project with a second member and two work items; asserts 204 and no project, member or work item rows left for it |
| AC-002 | `Delete_DeleteProject_RefusesProjectOperations_WhenProjectDeleted`: after deletion, GET project, GET work items, POST work item and PUT project each answer as for a random missing id (same status and comparable problem) |
| AC-003 | `Delete_DeleteProject_RemovesProjectFromList_WhenProjectDeleted`: GET projects returns only the remaining project with `totalCount` 1 |
| AC-004 | `Delete_DeleteProject_KeepsOtherProjects_WhenProjectDeleted`: second project with work items and a shared member is unchanged; both users still exist |
| AC-005, AC-006 | `Delete_DeleteProject_ReturnsForbidden_WhenNotAdmin` (theory: Member, Viewer): 403 and the project still exists |
| AC-007 | `Delete_DeleteProject_ReturnsForbidden_WhenNotMember`: 403 and the project still exists |
| AC-008 | `Delete_DeleteProject_ReturnsSameForbidden_WhenProjectDoesNotExist`: same status and comparable problem as AC-007 |
| AC-009 | `Delete_DeleteProject_ReturnsSameForbidden_WhenProjectAlreadyDeleted`: second delete answers like a missing project |
| AC-010 | `Delete_DeleteProject_ReturnsNotFound_WhenProjectIdMalformed` |
| AC-011 | `Delete_DeleteProject_ReturnsUnauthorized_WhenNotAuthenticated`: 401 and the project still exists |
| AC-012 | `Delete_DeleteProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (in `AntiforgeryProtectionTests`): 400 and the project still exists |
| AC-013 | Manual: as Admin, "Delete project" is shown; as Member and as Viewer (role changed in the database), it is not |
| AC-014 | Manual: open the dialog, check the name and warning text, choose "Cancel"; the project page remains and the project is still listed |
| AC-015 | Manual: open the dialog, choose "Delete"; the project list is shown without the project and with no message |
| AC-016 | Manual: open the dialog, lower the role to Member in the database, choose "Delete"; "Project deletion failed" shows in the dialog, the project page remains and the project still exists |

The 400 (antiforgery), 401 and 403 cases required by Article 8.2 are AC-012, AC-011 and AC-005 to AC-009. The endpoint takes no body, so there is no other 400 case.

## Open questions

None.
