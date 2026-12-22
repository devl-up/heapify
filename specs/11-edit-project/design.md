# Design 11: Edit a project

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-22)
- **Created:** 2026-12-22
- **Last updated:** 2026-12-22

## Approach

- **No schema change:** a project's name already has the column the rules need (required, at most 50 characters). There is no migration.
- **Rename in one statement:** a new `UpdateProject` command validates the name, then runs a single `ExecuteUpdateAsync` that sets the trimmed name on the project row. It doesn't load the entity, so `Project.Name` keeps its `init` accessor. There is no concurrency token, so the last save wins (NFR-001).
- **Endpoint:** `PUT /projects/{id}` checks `ProjectPermission.Write` before calling the handler, like `CreateWorkItemEndpoint`.
- **One definition of the name rule:** the 50-character limit becomes one backend constant and one frontend Zod schema, shared by create and edit, so the two sides can't drift (Article 11.5). This is a refactor of the create code with no change in behaviour (Article 1.2).
- **Form:** a new edit route under the project route reuses the parent's project query (for the current name and the user's role) and its error handling, like the add-work-item route (spec 009).

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001 | Application: `UpdateProject`; API: authorization (`Write`) |
| FR-002 | Application: `UpdateProject` validator and handler (trimming), `ProjectConstants`; Domain and data (column length) |
| FR-003 | Domain and data: no uniqueness on the name |
| FR-004 | Application: `UpdateProject` handler (sets only `Name`) |
| FR-005 | Application: validator runs before the update; API: 400 |
| FR-006, FR-007 | API: authorization (`Write`) |
| FR-008 | API: route constraint |
| FR-009 | API: group defaults (authentication, antiforgery) |
| FR-010 | Frontend: mutation `onSuccess` (cache invalidation) |
| FR-011 | Frontend: project page action, edit route |
| FR-012 | Frontend: shared Zod name schema |
| FR-013 | Frontend: mutation `onSuccess` / error alert |
| FR-014 | Frontend: edit route, Viewer branch |
| FR-015 | Frontend: existing `errorComponent` of the parent project route |
| FR-016 | Application: `UpdateProject` handler (writing the same name is a no-op) |
| NFR-001 | Application: `UpdateProject` handler (no concurrency token); Flows |

## Domain and data

- **Entity:** `Project` is unchanged. `Name` stays `init`, because the handler updates the row without loading the entity (see Decisions).
- **Configuration:** `ProjectConfiguration` keeps `Name` required with max length 50. Its literal `50` is replaced by `ProjectConstants.MaximumNameLength` (Infrastructure already depends on Application), with no change to the model. There is no uniqueness on the name (FR-003); the existing non-unique index stays.
- **Migration:** none. The model snapshot doesn't change.

## Application

### `Application/Projects/Constants/ProjectConstants` (new)

```csharp
public static class ProjectConstants
{
    public const int MaximumNameLength = 50;
}
```

`CreateProject.Validator` replaces its private `MaximumNameLength` with this constant. Its rule and message stay the same.

### `Application/Projects/Commands/UpdateProject` (new)

- `Request { Id: Guid, Name: string }`, with no Response; the handler implements `IRequestHandler<Request>`.
- `Validator`:
  - `Id`: `NotEmpty`.
  - `Name`: the same rule as `CreateProject`. That's `Cascade(Stop)`, then `NotEmpty` (which also rejects whitespace-only), then `Must(n => n.Trim().Length <= ProjectConstants.MaximumNameLength)` with the message "'Name' must be 50 characters or fewer." (FR-002, FR-005).
- `Handler(IApplicationDbContext, IValidator<Request>)`:
  1. `ValidateAndThrowAsync`. Invalid input fails here and nothing is written (FR-005).
  2. `var name = request.Name.Trim();`
  3. `await dbContext.Set<Project>().Where(p => p.Id == request.Id).ExecuteUpdateAsync(s => s.SetProperty(p => p.Name, name), ct);`
     - Only `name` is set: identifier, members, roles, work items and `next_number` are untouched (FR-004).
     - Writing the current name again simply rewrites the same value (FR-016).
     - With no version check, each statement takes the row lock in turn and the later one overwrites the earlier one (NFR-001).
  4. The affected-row count isn't checked: authorization has just confirmed membership, and no feature deletes projects (see Decisions).

## API

### `PUT /api/v1/projects/{id:guid}` (`Presentation/Projects/Endpoints/UpdateProjectEndpoint`)

- **Auth:** authentication is required (group default) → `401`. Antiforgery is validated (group filter) → `400` when the token is missing or invalid (FR-009).
- **Route:** the `{id:guid}` constraint makes a malformed id match no route → `404` (FR-008).
- **Authorization:** `AuthorizeAsync(user, id, new PermissionRequirement(ProjectPermission.Write))`.
  - `Write` is the smallest sufficient permission: Admin and Member have it, Viewer doesn't (FR-001, FR-006). `Manage` would wrongly exclude Members.
  - A non-member and a missing project both fail the membership lookup → `Results.Forbid()` → identical `403` (FR-007).
  - Authorization runs before validation, as in the other project endpoints, so a Viewer sending an invalid name gets `403`.
- **Body:** `UpdateProjectEndpoint.Body { Name: string }`. The OpenAPI schema id is `UpdateProjectBody`. The endpoint maps it to `UpdateProject.Request { Id = id, Name = body.Name }`, which keeps the id out of the JSON contract, as in `CreateWorkItemEndpoint`.
- **Success:** `204 No Content`.
- **Validation:** a `400` validation problem with the key `name`, through `ValidationExceptionHandler` (FR-005).
- **Metadata:** `.Produces(204)`, `.ProducesValidationProblem()`, `.Produces(403)`, `.WithTags("Projects")`.

## Frontend

**Shared name rule** (`src/lib/project.ts`, new)
- `projectNameSchema = z.string().trim().min(1, { message: "Name is required" }).max(PROJECT_NAME_MAX_LENGTH, { message: "Name must be at most 50 characters long" })`, with `PROJECT_NAME_MAX_LENGTH = 50` and a comment "Mirrors backend ProjectConstants: keep both in sync", like `src/lib/page.ts`.
- The create-project route uses `z.object({ name: projectNameSchema })` in place of its inline rule. Its messages and behaviour stay the same.

**API layer**
- `src/api/projects/types.ts`: `UpdateProjectRequest { readonly name: string }`.
- `src/api/projects/api.ts`: `projectApi.update(projectId, request, signal?)` → `apiClient.put<void>(`${url}/${projectId}`, request, { signal })`.
- `queries.ts` is unchanged: the existing `getProjectKey` and `getProjectsKey` are what the mutation invalidates.

**Project page** (`routes/_authenticated/projects/$projectId/index.tsx`, FR-011)
- In the existing actions row, for non-Viewers, add a `ButtonLink` (Pencil icon) "Edit project" to `/projects/$projectId/edit`, next to "Add work item". Viewers keep seeing neither.

**Edit route** (`routes/_authenticated/projects/$projectId/edit/index.tsx`, new)
- It's nested under the project route, so the parent loader has already loaded the project. If the user can't view the project, the parent's `errorComponent` shows "Project not found or no access" with a "Back" link to `/projects` (FR-015, no new code).
- It reads the project query from the route context.
- **Viewer branch (FR-014):** a "Back" `NavLink` to `/projects/$projectId` and `<Alert intent="error">You can't edit this project</Alert>`, with no form.
- **Otherwise:**
  - a "Back" `NavLink` to the project page, and the heading "Edit Project";
  - `useAppForm` with `defaultValues: { name: projectQuery.data.name }`, `revalidateLogic({ mode: "submit", modeAfterSubmission: "change" })` and `onDynamic: z.object({ name: projectNameSchema })`, plus a "Name" `TextField` (FR-012);
  - an error `Alert` "Project update failed" while the mutation is in error, and a `SubmitButton` "Save" (FR-013).
- `useMutation({ mutationKey: ["update-project"], mutationFn, onSuccess })`, where `onSuccess`:
  1. awaits `invalidateQueries({ queryKey: getProjectKey(projectId) })`, which refetches the project and so the header breadcrumb;
  2. awaits `invalidateQueries({ queryKey: getProjectsKey })`, so the project list refetches when it's next opened (both use `refetchOnMount: false`, so they must be invalidated) (FR-010);
  3. navigates to `/projects/$projectId`, with no confirmation (FR-013).
- On error the form keeps its value, because TanStack Form doesn't reset on submit (FR-013).

## Flows

```mermaid
sequenceDiagram
    participant C as Client
    participant E as UpdateProjectEndpoint
    participant A as ProjectPermissionAuthorizationHandler
    participant H as UpdateProject.Handler
    participant DB as Postgres

    C->>E: PUT /projects/{id} {name}
    E->>A: Authorize Write on id
    A->>DB: SELECT role FROM member
    alt not member / missing project / Viewer
        E-->>C: 403
    end
    E->>H: Request {id, name}
    H->>H: Validate (400 on failure, nothing written)
    H->>DB: UPDATE project SET name = trimmed name WHERE id = {id}
    Note over DB: No version check. A concurrent UPDATE waits<br/>for the row lock, then overwrites: last save wins
    H-->>E: done
    E-->>C: 204
```

## Decisions and constraints

- **`ExecuteUpdateAsync`, `Name` stays `init` (user's decision):** one `UPDATE` statement, with no read first and no change tracking. *Alternative considered:* loading the tracked entity and making `Name` settable, which costs an extra query and opens up the entity. This is the first use of `ExecuteUpdateAsync` in the codebase; it runs on `IApplicationDbContext.Set<T>()`, so no new context member is needed. It bypasses `SaveChanges`, which is fine because nothing hooks into `SaveChanges` today.
- **Last save wins (spec NFR-001):** no concurrency token or `If-Match` header. A version check would be the alternative, but the spec rules it out.
- **Affected rows not checked:** after `Write` authorization the project exists, and no feature deletes projects. If project deletion is added later, that feature must revisit this (zero rows → `404` or `403`).
- **`PUT` with `204`:** the body is the project's whole editable state (just the name), so the request is a full replacement; `PATCH` would suggest a partial update. The client already has the new name and refetches the project, so nothing needs returning.
- **Endpoint `Body` type:** the same pattern as `CreateWorkItemEndpoint` (spec 009 design). Tests send `UpdateProjectEndpoint.Body`, still a production type.
- **Shared name limit:** `ProjectConstants` (backend) and `src/lib/project.ts` (frontend) are new single sources for the 50-character limit, used by both create and edit (Article 11.5). Moving the create code onto them changes no behaviour (Article 1.2).
- **Form prefilled from cache:** the edit form takes the name from the project query the parent route already loaded, with no extra fetch. If someone else renamed the project meanwhile, the form shows the older name and the last save wins (spec edge case).
- **No new dependencies** (NuGet or npm).

## Test strategy

Backend tests live in a new class, `Heapify.IntegrationTests/Projects/UpdateProjectTests`, unless stated otherwise. Each test uses `SeedProjectAsync` with the needed role and checks the stored state through `Database.CreateContext()`.

| AC | Proof |
| --- | --- |
| AC-001 | `Put_UpdateProject_ReturnsNoContent_WhenAdminRenames`: Admin; the project has two work items and `next_number` 3; after `204` the name is "Renamed project", and the id, the member and role, both work items and `next_number` are unchanged |
| AC-002 | `Put_UpdateProject_ReturnsNoContent_WhenMemberRenames`: Member; the name is updated |
| AC-003, AC-004, AC-005 | `Put_UpdateProject_ReturnsBadRequest_WhenNameInvalid` (Theory: "", "   ", 51 characters): a `name` key in the validation problem, name unchanged |
| AC-006 | `Put_UpdateProject_StoresTrimmedName_WhenNameValid` (Theory: "  Padded name  ", 50 characters, 50 characters padded) |
| AC-007 | `Put_UpdateProject_ReturnsNoContent_WhenNameUsedByAnotherProject`: "Beta" renamed to "Alpha"; both exist, named "Alpha" |
| AC-008 | `Put_UpdateProject_ReturnsForbidden_WhenViewer` (name unchanged) |
| AC-009 | `Put_UpdateProject_ReturnsForbidden_WhenNotMember` (name unchanged) |
| AC-010 | `Put_UpdateProject_ReturnsSameForbidden_WhenProjectDoesNotExist` (compared with AC-009's response using `ReadComparableProblemAsync`) |
| AC-011 | `Put_UpdateProject_ReturnsNotFound_WhenProjectIdMalformed` |
| AC-012 | `Put_UpdateProject_ReturnsUnauthorized_WhenNotAuthenticated` (name unchanged) |
| AC-013 | `AntiforgeryProtectionTests.Put_UpdateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (name unchanged) |
| AC-021 | `Put_UpdateProject_ReturnsNoContent_WhenNameUnchanged`: saving "Project 1" as "Project 1" succeeds; the project is unchanged |
| AC-022 | `Put_UpdateProject_KeepsLastSavedName_WhenTwoUsersSave`: a second user is seeded and added as Member; the Admin saves "Name A", then the Member saves "Name B"; both `204`, final name "Name B" |
| AC-014 | Manual in the browser: as a Member and an Admin, "Edit project" is shown and opens a form with "Name" prefilled, "Save" and "Back"; "Back" returns to the project page and the name is unchanged |
| AC-015 | Manual: as a Viewer, "Edit project" is absent from the project page |
| AC-016 | Manual: an empty name and a 51-character name each show their message, and no request appears in the network log |
| AC-017 | Manual: save "New name" → the project page shows "New name" in the header, with no message; the project list shows "New name" |
| AC-018 | Manual: open the form as a Member, lower the role to Viewer in the database, save → "Project update failed" and the typed name is kept |
| AC-019 | Manual: as a Viewer, open `/projects/{id}/edit` → "You can't edit this project" with "Back" to the project page, no form |
| AC-020 | Manual: as a non-member, open `/projects/{id}/edit` → "Project not found or no access" with "Back" to the project list |

The refactor of the create code is covered by the existing `CreateProjectTests` (the name limits, AC-002 to AC-004, AC-010 and AC-011 of spec 006), which must keep passing, and by a manual re-check of the create form messages.

Endpoint coverage required by Article 8.2: success (AC-001, AC-002), 400 (AC-003 to AC-005), 401 (AC-012) and 403 (AC-008 to AC-010).

## Open questions

None.
