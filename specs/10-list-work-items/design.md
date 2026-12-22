# Design 10: List a project's work items

- **Status:** Approved
- **Based on:** [spec.md](spec.md) (Approved, 2026-12-22)
- **Created:** 2026-12-22
- **Last updated:** 2026-12-22

## Approach

Add a paginated, project-scoped read query alongside the existing `CreateWorkItem` command, and show its result in the body of the project page.

- **Backend:** a `GetWorkItems` query in Application (`WorkItems/Queries`), modelled on `GetProjects` (same paging validation, same `PaginatedResponse<T>`), and a `GetWorkItemsEndpoint` at `GET /api/v1/projects/{projectId:guid}/work-items`. The endpoint authorizes with `ProjectPermission.Read`, like `GetProjectEndpoint`. No schema change: the existing unique index on `(project_id, number)` already serves "filter by project, order by number".
- **Frontend:** `getAll` in `api/work-items/api.ts`, a new `api/work-items/queries.ts`, and response types. The project page (`projects/$projectId/index.tsx`) gets validated `index`/`size` search params (default size 10), prefetches the list in its loader, and renders it with `useAppTable` under the existing "Add work item" action, which stays hidden from Viewers. The create form refetches the project's cached list pages before it navigates back, so the new item appears straight away.

## Requirement coverage

| Requirement | Design sections |
| --- | --- |
| FR-001 | §API (Read permission: Admin, Member, Viewer), §Frontend (list shown to every role) |
| FR-002 | §Application (filter by `ProjectId`) |
| FR-003 | §Application (`Response`: `Id`, `Number`, `Title`) |
| FR-004 | §Application (`OrderByDescending(Number)`), §Domain and data (index) |
| FR-005 | §Application (validator reuses `ValidatePageIndex`/`ValidatePageSize`; `TotalCount`) |
| FR-006 | §Application (`Skip`/`Take`, count over the whole project) |
| FR-007 | §Application (validator), §API (400 for missing or out-of-range paging) |
| FR-008 | §API (403 from `ProjectPermissionAuthorizationHandler` for a non-member or a missing project) |
| FR-009 | §API (`:guid` route constraint → 404) |
| FR-010 | §API (`/api/v1` requires authorization → 401) |
| FR-011 | §Frontend (project page table, `#` number column, wrapping title cell, Viewer sees list without action) |
| FR-012 | §Frontend (existing `Pagination` table component) |
| FR-013 | §Frontend (`createPageSchema(10)` search params, `onPaginationChange`) |
| FR-014 | §Frontend (empty state when `totalCount === 0`) |
| FR-015 | §Frontend (`lib/page.ts` limits unchanged, still mirror `PageConstants`) |
| FR-016 | §Frontend (create form refetches the cached list pages and navigates without search params), §Flows, §Decisions |

## Domain and data

- **Entities:** none added or changed. `WorkItem` (`Id`, `ProjectId`, `Number`, `Title`, `Description`) already holds everything the list needs.
- **EF configuration:** unchanged. The unique index `(ProjectId, Number)` from `WorkItemConfiguration` supports `WHERE project_id = @p ORDER BY number DESC` (backward index scan) and the per-project count.
- **Migration:** none.

## Application

`Heapify.Application/WorkItems/Queries/GetWorkItems.cs`, following the feature-class convention:

```csharp
public static class GetWorkItems
{
    public sealed record Request
    {
        public required Guid ProjectId { get; init; }
        public required int Index { get; init; }
        public required int Size { get; init; }
    }

    public sealed record Response
    {
        public required Guid Id { get; init; }
        public required long Number { get; init; }
        public required string Title { get; init; }
    }

    public sealed class Handler(IApplicationDbContext dbContext, IValidator<Request> validator)
        : IRequestHandler<Request, PaginatedResponse<Response>> { … }

    internal sealed class Validator : AbstractValidator<Request> { … }
}
```

- **Handler:** validates, then queries `Set<WorkItem>().Where(w => w.ProjectId == request.ProjectId)`. `TotalCount` is the count of that query; `Items` are `OrderByDescending(w => w.Number).Skip(Index * Size).Take(Size)` projected to `Response`. The description is never selected (FR-003). Membership is not re-checked here: the endpoint has already authorized the project (§API), the same split as `GetProject` and `CreateWorkItem`.
- **Validation rules:** `ProjectId` not empty; `Index` → `ValidatePageIndex()` (0 to 42,949,672); `Size` → `ValidatePageSize()` (1 to 50). These are the shared extensions `GetProjects` already uses, so the limits come from `PageConstants`.

## API

| | |
| --- | --- |
| Method and route | `GET /api/v1/projects/{projectId:guid}/work-items?index={index}&size={size}` |
| Endpoint | `Heapify.Presentation/WorkItems/Endpoints/GetWorkItemsEndpoint.cs`, tag `WorkItems` |
| Auth | Signed-in user (the `/api/v1` group default). GET, so no antiforgery check. |
| Permission | `ProjectPermission.Read`, the smallest permission held by every role (Admin, Member, Viewer). Checked with `authorizationService.AuthorizeAsync(user, projectId, new PermissionRequirement(ProjectPermission.Read))` before the handler runs. |
| Query | `index` (int, required), `size` (int, required), bound with `[FromQuery] int`, as in `GetProjectsEndpoint` |
| Response 200 | `PaginatedResponse<GetWorkItems.Response>`: `{ "items": [{ "id": "…", "number": 12, "title": "Fix login" }], "totalCount": 12 }` (OpenAPI schema `GetWorkItemsResponse`) |
| 400 | Validation problem: `index` or `size` out of range (field keys `index`, `size`), or missing (rejected by parameter binding, as for the project list) |
| 401 | Not signed in |
| 403 | Not a member of the project, or the project does not exist (same response, FR-008) |
| 404 | `projectId` is not a well-formed GUID (the `:guid` route constraint does not match, FR-009) |

The endpoint declares `.Produces<PaginatedResponse<GetWorkItems.Response>>()`, `.ProducesValidationProblem()` and `.Produces((int)HttpStatusCode.Forbidden)`. Because authorization runs first, a non-member with invalid paging gets 403, not 400, as with `CreateWorkItemEndpoint`.

## Frontend

**Paging helpers (`src/lib/page.ts`):** add `createPageSchema(defaultSize: number)`, which builds the existing schema with the given default size. `pageSchema` becomes `createPageSchema(DEFAULT_PAGE_SIZE)`, so the project list is unchanged. The limits (`INDEX_*`, `PAGE_*`) are not touched and still mirror `PageConstants` (FR-015).

**API layer (`src/api/work-items/`):**
- `types.ts`: `GetWorkItemsRequest { index; size }`, `GetWorkItemsResponse { id: string; number: number; title: string }`.
- `api.ts`: `getAll(projectId, request, signal)` → `GET url(projectId)` with `params: request`, returning `PaginatedResponse<GetWorkItemsResponse>`.
- `queries.ts` (new): `getWorkItemsKey = (projectId) => ["work-items", projectId] as const` and `getWorkItemsOptions(projectId, request)` with key `[...getWorkItemsKey(projectId), request]` and `refetchOnMount: false`, mirroring `getProjectsOptions`.

**Project page route (`src/routes/_authenticated/projects/$projectId/index.tsx`):**
- `validateSearch: z.object({ ...createPageSchema(DEFAULT_WORK_ITEMS_PAGE_SIZE).shape })`, with `DEFAULT_WORK_ITEMS_PAGE_SIZE = 10` defined in the route file. Invalid values fall back to index 0 / size 10 (FR-013, AC-015).
- `loaderDeps` → `{ index, size }`; `context` → `getWorkItemsOptions(params.projectId, deps)`; `loader` → `context.queryClient.query(context.getWorkItemsOptions)`. Property order follows the projects list route.
- The component no longer returns `null` for Viewers. Layout, top to bottom:
  1. the action row with "Add work item", rendered only when `role !== "Viewer"` (spec 009 FR-013, unchanged);
  2. when `totalCount === 0`: the text "No work items yet", and no table or pagination (FR-014);
  3. otherwise the table, with the existing `DataTable` and its `Pagination` ("Total", "Page X of Y", previous/next) (FR-012).
- Columns (`createAppColumnHelper<GetWorkItemsResponse>()`):
  - `number`, header "Number", fixed width (`meta.width`), cell renders `#{value}` (FR-011);
  - `title`, header "Title", cell renders the full title in a span with `wrap-break-word`, so a long title without spaces wraps too instead of overflowing the fixed-layout table (FR-011, AC-020).
- Paging uses `onPaginationChange` from `lib/data-table.ts`, which updates the address (FR-013).
- An unreachable project is still handled by the parent `$projectId/route.tsx`: its loader fails, so its `errorComponent` shows "Project not found or no access" with the "Back" link (FR-008, AC-019).

**Create form (`.../work-items/create/index.tsx`):** in `createMutation.onSuccess`, before navigating, call `queryClient.invalidateQueries({ queryKey: getWorkItemsKey(projectId), refetchType: "all" })` and await it, so every cached page of the project's list, active or not, is refetched before leaving the form. It then navigates, as today, to `/projects/$projectId` without search params, so the project page opens on the first page with size 10, where the new item is at the top (FR-016, AC-018).

No new form and no Zod schema for user input: the only input is the paging in the address, covered by `createPageSchema`.

## Flows

Opening the project page:

```mermaid
sequenceDiagram
    actor U as Member
    participant P as Project page (SPA)
    participant API as GET /projects/{id}/work-items
    participant Auth as ProjectPermissionAuthorizationHandler
    participant H as GetWorkItems.Handler
    participant DB as Postgres

    U->>P: open /projects/{id}?index=0&size=10
    P->>P: validate search params (fallback to 0 / 10)
    P->>API: GET ?index=0&size=10
    API->>Auth: AuthorizeAsync(Read)
    alt not a member or no such project
        Auth-->>API: fail
        API-->>P: 403
        P-->>U: "Project not found or no access"
    else member (any role)
        Auth-->>API: succeed
        API->>H: HandleAsync(request)
        H->>DB: count + page ordered by number desc
        DB-->>H: rows
        H-->>API: PaginatedResponse
        API-->>P: 200
        P-->>U: table, or "No work items yet"
    end
```

After adding a work item:

```mermaid
sequenceDiagram
    actor U as Member
    participant F as Add form (SPA)
    participant Q as Query cache
    participant P as Project page (SPA)

    U->>F: Save "New item"
    F->>F: POST work item → 201
    F->>Q: invalidate ["work-items", projectId], refetchType "all"
    Q->>Q: refetch every cached page (awaited)
    F->>P: navigate to /projects/{id} (no search params)
    P->>Q: query page 0, size 10 (already fresh data)
    Q-->>P: list with "New item" at the top
```

## Decisions and constraints

- **Read permission for listing.** `ProjectPermission.Read` is the smallest permission and the one every role holds (spec: Admin, Member and Viewer may list). It also gives the non-member / missing-project indistinguishability of FR-008 for free, as in `GetProjectEndpoint`.
- **Nested route under the project.** `projects/{projectId}/work-items` matches `CreateWorkItemEndpoint`, so both operations share one resource path.
- **No migration.** The existing `(ProjectId, Number)` unique index covers the filter and the order. *Alternative:* a dedicated descending index; rejected, because Postgres can scan a btree backwards.
- **`createPageSchema(defaultSize)` in `lib/page.ts`.** The project list defaults to 5 and this list to 10 (spec Clarifications), so the default can no longer be a single constant. A factory keeps the limits in one place (FR-015, Article 11.5) and leaves the project list's behaviour unchanged. *Alternative:* copying the schema into the route; rejected, because it duplicates the limits.
- **Paging state on the project page's address.** The list lives on the project page (spec Clarifications), so its `index`/`size` become search params of `/projects/$projectId`. The create form navigates there without search params, which gives the first page (FR-016).
- **Refetch on create instead of `refetchOnMount`.** Queries keep `refetchOnMount: false` like the rest of the app. The create mutation invalidates the project's work-item queries with `refetchType: "all"` and awaits the refetch, the only place this list changes today. *Alternative:* invalidate only (the default `refetchType: "active"`) and let the project page's loader refetch; rejected (2026-12-22, during T004): when the router shows a cached page while its loader runs, React StrictMode's double mount in development removes the last observer, which cancels the loader's fetch and reverts the query to the old list (the query function consumes the abort signal). Production was not affected, but the list must be correct in both. The cost is one request per cached page of this project's list.
- **Empty state in the route, not in `DataTable`.** Only this page shows a dedicated empty message (the project list keeps its empty table, spec 007), so the check lives in the route component instead of changing the shared `DataTable`.
- **Wrapping in a route-specific cell, not in `TextCell`.** Changing the shared `TextCell` would also change the project list. The title cell adds `wrap-break-word` locally.
- **New dependencies:** none (NuGet or npm).
- **Deviations from CLAUDE.md conventions:** none.

## Test strategy

Integration tests in `backend/tests/Heapify.IntegrationTests/WorkItems/GetWorkItemsTests.cs` (URL `/api/v1/projects/{id}/work-items`). A `SeedWorkItemAsync(projectId, number, title, description = null)` helper is added to `IntegrationTestBase`, next to `SeedProjectAsync`, to insert work items directly.

| AC | Evidence |
| --- | --- |
| AC-001 | `Get_WorkItems_ReturnsOk_WhenViewer`: Viewer, one item with a description → 200, entry has id, number 1, title "First item"; the raw JSON item has no `description` property; `totalCount` 1 |
| AC-002 | `Get_WorkItems_ReturnsOk_WhenUserHasAnyRole` (Theory: Member, Admin) → 200 with the project's item |
| AC-003 | `Get_WorkItems_ReturnsOnlyProjectWorkItems_WhenOtherProjectsHaveWorkItems` → only Project B's item, total 1 |
| AC-004 | `Get_WorkItems_ReturnsNewestFirst_WhenPaging` → page 0 size 2 = [3, 2], total 3; page 1 size 2 = [1] |
| AC-005 | `Get_WorkItems_ReturnsEmptyPage_WhenIndexBeyondLastPage` → page 5 size 10: no items, total 2 |
| AC-006 | `Get_WorkItems_ReturnsEmptyList_WhenProjectHasNoWorkItems` → no items, total 0 |
| AC-007 | `Get_WorkItems_ReturnsBadRequest_WhenPagingOutOfRange` (Theory: size 0, size 51, index −1, index 42,949,673) → 400 with the field key |
| AC-008 | `Get_WorkItems_ReturnsBadRequest_WhenPagingMissing` (Theory: none, only index, only size) → 400 |
| AC-009 | `Get_WorkItems_ReturnsForbidden_WhenNotMember` → 403 |
| AC-010 | `Get_WorkItems_ReturnsForbidden_WhenProjectDoesNotExist` → 403 with the same status and body as for a non-member |
| AC-011 | `Get_WorkItems_ReturnsNotFound_WhenProjectIdMalformed` → `not-an-id` → 404 |
| AC-012 | `Get_WorkItems_ReturnsUnauthorized_WhenNotAuthenticated` → 401 |
| AC-013 | Manual (browser, `app` launch config): as Viewer, Member and Admin of a project with item 12 "Fix login", the row reads `#12` / "Fix login"; "Add work item" is shown to Member and Admin only |
| AC-014 | Manual: project with 12 items, no search params → `#12`…`#3`, "Total: 12", "Page 1 of 2", previous disabled; next → `#2`, `#1`, "Page 2 of 2", next disabled, address updated |
| AC-015 | Manual: open `/projects/{id}?index=abc&size=500` → first page of 10, address corrected |
| AC-016 | Manual: project without items → "No work items yet", no table, total or paging |
| AC-017 | Manual check: compare `frontend/src/lib/page.ts` with `PageConstants`: sizes 1–50, indexes 0–42,949,672 on both sides |
| AC-018 | Manual: on page 2 of the list, open the add form, save "New item" → project page on page 1 (size 10), "New item" at the top, no reload |
| AC-019 | Manual: as a non-member, open `/projects/{id}` → "Project not found or no access" with "Back" to the project list, no work items |
| AC-020 | Manual: item with a 200-character title (with and without spaces) → shown in full, wrapping, not cut |

Quality gates (Article 9): backend `dotnet build`, `dotnet test`; frontend `npm run build`, `npm run lint`, `npm run fmt:check`.

## Open questions

None.
