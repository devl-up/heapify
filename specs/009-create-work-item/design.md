# Design 009: Create a work item

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

- **New entity:** `WorkItem` belongs to a `Project`. A unique index on `(ProjectId, Number)` backs FR-005.
- **Numbers:** a `ReserveNextNumber` command in the Projects feature runs one atomic SQL statement. It increments the project's existing `next_number` and returns the value before the increment. `CreateWorkItem` opens a transaction, reserves the number, inserts the work item and commits. The project row stays locked until commit, so concurrent creations are serialised (NFR-001). A rollback releases the number, so failures leave no gap.
- **Endpoint:** `POST /projects/{projectId}/work-items` checks `ProjectPermission.Write` before calling the handler, like `GetProjectEndpoint`.
- **Role on view:** `GetProject` also returns the caller's role (FR-018). The frontend uses it to hide "Add work item" from Viewers.
- **Form:** a new route under the project route reuses the parent's project query and error handling (FR-019, FR-020).

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001 | Application: `CreateWorkItem`; API |
| FR-002, FR-003 | Application: `CreateWorkItem` validator and handler (trimming); Domain and data (column lengths) |
| FR-004, FR-005, NFR-001 | Application: `ReserveNextNumber`, `CreateWorkItem` handler (transaction); Domain and data (unique index); Flows |
| FR-006 | Application: `CreateWorkItem.Response`; API: response |
| FR-007 | Application: validator runs before the transaction; API: 400 |
| FR-008, FR-009 | API: authorization (`Write`) |
| FR-010 | API: route constraint |
| FR-011 | API: group defaults (authentication, antiforgery) |
| FR-012, FR-017 | *Removed in the spec*. Nothing to design. |
| FR-013 | Frontend: project page action, create route |
| FR-014 | Frontend: Zod schema |
| FR-015 | Frontend: mutation `onSuccess` / error alert |
| FR-016 | Domain and data: no uniqueness on `Title` |
| FR-018 | Application: `GetProject` change; Frontend: `GetProjectResponse.role` |
| FR-019 | Frontend: create route, Viewer branch |
| FR-020 | Frontend: existing `errorComponent` of the parent project route |

## Domain and data

**Entity** `Heapify.Domain/WorkItems/Entities/WorkItem.cs`:

```csharp
public sealed class WorkItem
{
    public required Guid Id { get; init; }
    public required Guid ProjectId { get; init; }
    public required long Number { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
}
```

**Configuration** `Heapify.Infrastructure/WorkItems/Configurations/WorkItemConfiguration.cs`:
- Key `Id`, `ValueGeneratedNever`.
- `Title` is required, with max length 200 (FR-002).
- `Description` is optional, with max length 10,000 (FR-003). `null` means "no description".
- `Number` is required.
- `HasOne<Project>().WithMany().HasForeignKey(w => w.ProjectId).IsRequired().OnDelete(Cascade)`. No navigation is added to `Project`.
- **Unique** index on `(ProjectId, Number)` (FR-005). It also serves the foreign-key lookups. There is no index or uniqueness on `Title` (FR-016).

**Existing data:** `Project.NextNumber` (`next_number`, bigint, default 1) is reused as-is (spec 006 FR-005). The `ReserveNextNumber` command changes it, not the entity, so its `init` accessor stays.

**Migration:** `AddWorkItems`. It creates `work_item` (`id uuid PK`, `project_id uuid FK`, `number bigint`, `title varchar(200)`, `description varchar(10000) NULL`) and the unique index `ix_work_item_project_id_number`.

## Application

### `IApplicationDbContext`: two new members

```csharp
IQueryable<T> SqlQuery<T>(FormattableString sql);                                    // wraps Database.SqlQuery<T>
Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken); // wraps Database.BeginTransactionAsync
```

`ApplicationDbContext` implements both by delegating to `Database`. `FormattableString` keeps interpolated values parameterised.

### `Application/Projects/Commands/ReserveNextNumber` (no endpoint)

- `Request { ProjectId: Guid }`, returns `long`.
- `Validator`: `ProjectId` `NotEmpty`.
- `Handler`: after `ValidateAndThrowAsync`, it runs:

  ```sql
  UPDATE project SET next_number = next_number + 1
  WHERE id = {projectId}
  RETURNING next_number - 1 AS "Value"
  ```

  It runs this through `dbContext.SqlQuery<long>(…)`, then `.ToListAsync()`, then `.Single()` in memory. No LINQ operator is composed onto the query, because Postgres doesn't accept an `UPDATE … RETURNING` as a subquery. If no row comes back, the handler throws `InvalidOperationException`. That can't happen after authorization, because projects can't be deleted.
- Contract: the caller runs it inside its own transaction. The row lock taken by the `UPDATE` lasts until that transaction ends.

### `Application/WorkItems/Commands/CreateWorkItem`

- `Request { ProjectId: Guid, Title: string, Description: string? }`
- `Response { Id: Guid, Number: long }` (FR-006)
- `Validator`:
  - `ProjectId`: `NotEmpty`.
  - `Title`: `Cascade(Stop)`, then `NotEmpty` (which also rejects whitespace-only), then `Must(t => t.Trim().Length <= 200)` with the message "'Title' must be 200 characters or fewer." (FR-002).
  - `Description`: `When(d is not null)`, `Must(d => d.Trim().Length <= 10_000)` with the message "'Description' must be 10000 characters or fewer." (FR-003). `string.Trim()` removes spaces, tabs and line breaks at both ends and leaves inner line breaks alone.
- `Handler(IApplicationDbContext, ReserveNextNumber.Handler, IValidator<Request>)`:
  1. `ValidateAndThrowAsync`. Invalid input fails here, before any number is reserved (FR-007).
  2. `await using var transaction = await dbContext.BeginTransactionAsync(ct)`.
  3. `number = await reserveNextNumber.HandleAsync(new() { ProjectId }, ct)`.
  4. Add `WorkItem { Id = Guid.CreateVersion7(), ProjectId, Number = number, Title = Title.Trim(), Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim() }`.
  5. `SaveChangesAsync`, then `transaction.CommitAsync`. If anything throws, the transaction is disposed without a commit and rolls back, releasing the number.
  6. Return `Response { Id, Number }`.

### `Application/Projects/Queries/GetProject`: change (FR-018)

- `Response` gains `Role: MemberRole`.
- The handler injects `ICurrentUserService` and projects `Role = p.Members.Where(m => m.UserId == currentUser.Id).Select(m => m.Role).First()`. It only runs after the `Read` authorization succeeds, so the membership exists.

## API

### `POST /api/v1/projects/{projectId:guid}/work-items` (`Presentation/WorkItems/Endpoints/CreateWorkItemEndpoint`)

- **Auth:** authentication is required (group default) → `401`. Antiforgery is validated (group filter) → `400` when the token is missing or invalid (FR-011).
- **Route:** the `{projectId:guid}` constraint makes a malformed id match no route → `404` (FR-010).
- **Authorization:** `AuthorizeAsync(user, projectId, new PermissionRequirement(ProjectPermission.Write))`.
  - `Write` is the smallest sufficient permission: Admin and Member have it, Viewer doesn't (FR-001, FR-008).
  - A non-member and a missing project both fail the membership lookup → `Results.Forbid()` → identical `403` (FR-009).
  - Authorization runs before validation, so a Viewer sending an invalid body gets `403`.
- **Body:** `CreateWorkItemEndpoint.Body { Title: string, Description: string? }`. The OpenAPI schema id is `CreateWorkItemBody`. The endpoint maps it to `CreateWorkItem.Request { ProjectId = projectId, … }`.
- **Success:** `201 Created` with body `{ id, number }` (`CreateWorkItemResponse`) and **no** `Location` header: `Results.Created((string?)null, response)`.
- **Validation:** a `400` validation problem with keys `title` and/or `description`, through `ValidationExceptionHandler` (FR-007).
- **Metadata:** `.Produces<CreateWorkItem.Response>(201)`, `.ProducesValidationProblem()`, `.Produces(403)`, `.WithTags("WorkItems")`.

### `GET /api/v1/projects/{id:guid}`: response change

- `200 { id, name, role }`, with `role` as `"Viewer" | "Member" | "Admin"` (enums serialise as strings). Authorization and status codes are unchanged (spec 008).

## Frontend

**API layer**
- `src/api/projects/types.ts`: add `type ProjectRole = "Viewer" | "Member" | "Admin"`, and add `readonly role: ProjectRole` to `GetProjectResponse`.
- `src/api/work-items/types.ts`:
  - `CreateWorkItemRequest { readonly title: string; readonly description?: string }`
  - `CreateWorkItemResponse { readonly id: string; readonly number: number }`
- `src/api/work-items/api.ts`: `workItemApi.create(projectId, request, signal?)` → `apiClient.post<CreateWorkItemResponse>(`/api/v1/projects/${projectId}/work-items`, request, { signal })`.
- There is no `queries.ts` for work items: nothing queries them yet (see Decisions).

**Form component**
- `src/components/ui/form.tsx`: a new `TextAreaField({ label, rows? })`. It is built like `TextField`, but renders `FieldControl` as a `<textarea>` through Base UI's `render` prop. It is registered in `fieldComponents` in `src/hooks/form.ts`.

**Project page** (`routes/_authenticated/projects/$projectId/index.tsx`, FR-013)
- It reads `useQuery(Route.useRouteContext().getProjectOptions)`.
- When `role !== "Viewer"`, it renders a `ButtonLink` (Plus icon) "Add work item" to `/projects/$projectId/work-items/create`.

**Create route** (`routes/_authenticated/projects/$projectId/work-items/create/index.tsx`)
- Nested under the project route, so the parent loader has already loaded the project. If the user can't view the project, the parent's `errorComponent` shows "Project not found or no access" with a "Back" link to `/projects` (FR-020, no new code).
- It reads the project query from the route context.
- **Viewer branch (FR-019):** a "Back" `NavLink` to `/projects/$projectId` and `<Alert intent="error">You can't add work items to this project</Alert>`, with no form.
- **Otherwise:**
  - a "Back" `NavLink` to the project page, and the heading "Add Work Item";
  - `useAppForm` with `revalidateLogic({ mode: "submit", modeAfterSubmission: "change" })`, a Title `TextField` and a Description `TextAreaField`;
  - an error `Alert` "Work item creation failed" while the mutation is in error, and a `SubmitButton` "Save".
- Zod schema (FR-014, mirrors the server):
  - `title`: `z.string().trim().min(1, "Title is required").max(200, "Title must be at most 200 characters long")`
  - `description`: `z.string().trim().max(10000, "Description must be at most 10,000 characters long")`
- `useMutation({ mutationKey: ["create-work-item"], mutationFn, onSuccess })`, where `onSuccess` navigates to `/projects/$projectId` (FR-015). There's no confirmation and no cache invalidation, since nothing shows work items yet. On error the form keeps its values, because TanStack Form doesn't reset on submit.

## Flows

```mermaid
sequenceDiagram
    participant C as Client
    participant E as CreateWorkItemEndpoint
    participant A as ProjectPermissionAuthorizationHandler
    participant H as CreateWorkItem.Handler
    participant R as ReserveNextNumber.Handler
    participant DB as Postgres

    C->>E: POST /projects/{projectId}/work-items {title, description}
    E->>A: Authorize Write on projectId
    A->>DB: SELECT role FROM members
    alt not member / missing project / Viewer
        E-->>C: 403
    end
    E->>H: Request {projectId, title, description}
    H->>H: Validate (400 on failure, nothing reserved)
    H->>DB: BEGIN
    H->>R: Reserve(projectId)
    R->>DB: UPDATE project SET next_number = next_number + 1 ... RETURNING next_number - 1
    Note over DB: row lock held until COMMIT/ROLLBACK.<br/>A concurrent UPDATE waits, then sees the new value
    R-->>H: number
    H->>DB: INSERT work_item (id, project_id, number, title, description)
    H->>DB: COMMIT
    H-->>E: {id, number}
    E-->>C: 201 {id, number}
```

## Decisions and constraints

- **Number reservation (user's decision):**
  - There's a dedicated `ReserveNextNumber` command and two new `IApplicationDbContext` members (`SqlQuery<T>`, `BeginTransactionAsync`).
  - *Alternatives considered:* optimistic concurrency on `xmin` with retries (many retries under contention), and a single CTE that both inserts and increments (bypasses the EF model for the insert).
  - Under Postgres Read Committed, the `UPDATE` row lock serialises concurrent reservations and the increment is applied to the latest committed value, so numbers are distinct. A rollback undoes the increment, so successful creations leave no gaps (NFR-001).
- **Handler calling a handler (deviation):** no handler has called another one before. `CreateWorkItem.Handler` injects `ReserveNextNumber.Handler` as a concrete type, which is the same registration mechanism endpoints use. `ReserveNextNumber` has no endpoint. Keeping it separate lets future numbered entities reuse it.
- **Raw SQL:**
  - It hard-codes the snake_case names (`project`, `id`, `next_number`). Tables are singular because `EFCore.NamingConventions` derives them from the entity class name. The integration tests for AC-001, AC-003, AC-004 and AC-005 catch any drift.
  - The scalar column is aliased `"Value"`, as `SqlQuery<T>` expects for scalar types.
  - It must not be composed, so it uses `ToListAsync()` and then `Single()`.
- **Endpoint `Body` type (user's decision):** this is the first endpoint that combines a route parameter with a body. The Application `Request` keeps `ProjectId`, so the validator and handler see the full input. The endpoint-local `Body` keeps `ProjectId` out of the JSON contract. *Alternative considered:* a `[JsonIgnore]` on `Request.ProjectId`, which would put a serialization concern in Application. Tests post `CreateWorkItemEndpoint.Body`, still a production type.
- **`201` without `Location` (user's decision):** nothing serves a single work item yet. A `Location` will be added when a view-work-item feature exists. The body carries the id and number (FR-006).
- **Authorization before validation:** this is consistent with `GetProjectEndpoint`, and it never reveals validation details to a user who can't write.
- **No `queries.ts` for work items (deviation):** the convention pairs `api.ts`/`queries.ts`/`types.ts`, but there is no query to define until listing exists. `queries.ts` will be added with the listing feature.
- **`TextAreaField`:** a new registered field component, needed for the multi-line description (FR-013). It reuses `FieldControl` through Base UI's `render` prop, so the field styling stays shared.
- **Limits:** title 200 and description 10,000. They are enforced by the server validator (authoritative), the column lengths, and the client Zod schema (Article 11.5).
- **No new dependencies** (NuGet or npm).

## Test strategy

Backend tests live in a new class, `Heapify.IntegrationTests/WorkItems/CreateWorkItemTests`, unless stated otherwise. Each test uses `SeedProjectAsync` with the needed role. "Next number" is checked through `Database.CreateContext()`.

| AC | Proof |
| --- | --- |
| AC-001 | `Post_CreateWorkItem_ReturnsCreated_WhenValidRequest`: Member; body `{ id, number: 1 }`, no `Location`, row stored with title and description |
| AC-002 | `Post_CreateWorkItem_ReturnsCreated_WhenMemberOrAdmin` (Theory: Member, Admin) |
| AC-003 | `Post_CreateWorkItem_ReturnsNextNumber_WhenProjectHasWorkItems`: two created first, the third gets 3 |
| AC-004 | `Post_CreateWorkItem_ReturnsNumberOne_WhenOtherProjectHasWorkItems`: project A's `next_number` is still 3 |
| AC-005 | `Post_CreateWorkItem_ReturnsDistinctNumbers_WhenCreatedConcurrently`: 10 requests via `Task.WhenAll`; numbers {1..10}; `next_number` is 11 |
| AC-006, AC-007, AC-008 | `Post_CreateWorkItem_ReturnsBadRequest_WhenTitleInvalid` (Theory: "", "   ", 201 characters): `title` key, nothing stored, `next_number` still 1 |
| AC-009 | `Post_CreateWorkItem_StoresTrimmedTitle_WhenTitleValid` (Theory: padded title, 200 characters, padded 200 characters) |
| AC-010 | `Post_CreateWorkItem_ReturnsBadRequest_WhenDescriptionTooLong` (10,001 characters after trimming, `description` key); the accepted case is in AC-027's test |
| AC-011 | `Post_CreateWorkItem_StoresNoDescription_WhenDescriptionBlank` (Theory: null, "", spaces and blank lines) |
| AC-012 | `Post_CreateWorkItem_ReturnsForbidden_WhenViewer` (nothing stored) |
| AC-013 | `Post_CreateWorkItem_ReturnsForbidden_WhenNotMember` (nothing stored) |
| AC-014 | `Post_CreateWorkItem_ReturnsSameForbidden_WhenProjectDoesNotExist` (compared with `ReadComparableProblemAsync`) |
| AC-015 | `Post_CreateWorkItem_ReturnsNotFound_WhenProjectIdMalformed` |
| AC-016 | `Post_CreateWorkItem_ReturnsUnauthorized_WhenNotAuthenticated` (nothing stored) |
| AC-017 | `AntiforgeryProtectionTests.Post_CreateWorkItem_ReturnsBadRequest_WhenAntiforgeryTokenMissing` |
| AC-024 | `Post_CreateWorkItem_ReturnsCreated_WhenTitleAlreadyUsed`: both stored, numbers 1 and 2 |
| AC-026 | `GetProjectTests.Get_Project_ReturnsOk_WhenMemberWithAnyRole`, updated to expect `Role` equal to the seeded role |
| AC-027 | `Post_CreateWorkItem_StoresTrimmedDescription_WhenDescriptionValid` (Theory: surrounding blank lines and spaces with an inner blank line kept; 10,000 characters padded) |
| AC-019, AC-020 | Manual in the browser: as a Member and an Admin the action is shown and opens the form, and "Back" returns to the project; as a Viewer the action is absent |
| AC-021 | Manual: empty title, 201-character title and 10,001-character description each show their message, and no request appears in the network log |
| AC-022 | Manual: save "My first item" → the project page shows with no message; the network response is `201 { number }` |
| AC-023 | Manual: open the form as a Member, lower the role to Viewer in the database, save → "Work item creation failed" and the values are kept |
| AC-028 | Manual: as a Viewer, open `/projects/{id}/work-items/create` → the message and the "Back" link, no form |
| AC-029 | Manual: as a non-member, open `/projects/{id}/work-items/create` → "Project not found or no access" with "Back" |
| AC-018, AC-025 | *Removed in the spec* |

Endpoint coverage required by Article 8.2: success (AC-001), 400 (AC-006–AC-008, AC-010), 401 (AC-016) and 403 (AC-012–AC-014).

## Open questions

None.

## Corrections

- 2026-12-19 (during T001, wording only, approved by the user): the table names were corrected to the singular names the naming convention generates. That means `project` (not `projects`), `work_item` (not `work_items`) and the index `ix_work_item_project_id_number`. No decision changed.
