# Tasks 10: List a project's work items

- **Status:** Approved
- **Based on:** design.md (Approved, 2026-12-22)
- **Created:** 2026-12-22
- **Last updated:** 2026-12-22

Quality gates (Article 9) apply to every task, for each side it touches:
- **Backend** (`backend/`): `dotnet build` and `dotnet test`.
- **Frontend** (`frontend/`): `npm run build`, `npm run lint` and `npm run fmt:check`.

No domain, EF or migration task: the design changes no entity or schema (§Domain and data).

- [x] T001: `GetWorkItems` query and endpoint, with integration tests
  - Implements: FR-001 to FR-010, AC-001 to AC-012 · Design: §Application, §API, §Decisions (Read permission, nested route, no migration), §Test strategy
  - Depends on: none
  - Scope:
    - add `Heapify.Application/WorkItems/Queries/GetWorkItems.cs` (`Request` with `ProjectId`/`Index`/`Size`, `Response` with `Id`/`Number`/`Title`, `Handler` filtering by project and ordering by number descending, `Validator` using `ValidatePageIndex`/`ValidatePageSize`);
    - add `Heapify.Presentation/WorkItems/Endpoints/GetWorkItemsEndpoint.cs`: `GET projects/{projectId:guid}/work-items`, `[FromQuery] int index`/`size`, `ProjectPermission.Read` checked before the handler, declared 200/400/403 responses, tag `WorkItems`;
    - add `SeedWorkItemAsync(projectId, number, title, description = null)` to `IntegrationTestBase`;
    - add `WorkItems/GetWorkItemsTests.cs` with the tests listed for AC-001 to AC-012 in the design's test strategy.
  - Done when:
    - `Get_WorkItems_ReturnsOk_WhenViewer`, `Get_WorkItems_ReturnsOk_WhenUserHasAnyRole`, `Get_WorkItems_ReturnsOnlyProjectWorkItems_WhenOtherProjectsHaveWorkItems`, `Get_WorkItems_ReturnsNewestFirst_WhenPaging`, `Get_WorkItems_ReturnsEmptyPage_WhenIndexBeyondLastPage`, `Get_WorkItems_ReturnsEmptyList_WhenProjectHasNoWorkItems`, `Get_WorkItems_ReturnsBadRequest_WhenPagingOutOfRange`, `Get_WorkItems_ReturnsBadRequest_WhenPagingMissing`, `Get_WorkItems_ReturnsForbidden_WhenNotMember`, `Get_WorkItems_ReturnsForbidden_WhenProjectDoesNotExist`, `Get_WorkItems_ReturnsNotFound_WhenProjectIdMalformed` and `Get_WorkItems_ReturnsUnauthorized_WhenNotAuthenticated` pass;
    - all existing backend tests still pass, and `dotnet build` has no warnings.

- [x] T002: Frontend paging helper and work item list API layer
  - Implements: FR-015, AC-017; prepares FR-011 to FR-013 (verified in T003) · Design: §Frontend (paging helpers, API layer), §Decisions (`createPageSchema(defaultSize)`)
  - Depends on: T001
  - Scope:
    - add `createPageSchema(defaultSize)` to `src/lib/page.ts` and define `pageSchema` as `createPageSchema(DEFAULT_PAGE_SIZE)`; limits unchanged;
    - add `GetWorkItemsRequest` and `GetWorkItemsResponse` to `src/api/work-items/types.ts`;
    - add `getAll(projectId, request, signal)` to `src/api/work-items/api.ts`;
    - add `src/api/work-items/queries.ts` with `getWorkItemsKey(projectId)` and `getWorkItemsOptions(projectId, request)` (`refetchOnMount: false`).
  - Done when:
    - the frontend quality gates pass;
    - manual check AC-017: the limits in `src/lib/page.ts` match `PageConstants` (sizes 1–50, indexes 0–42,949,672);
    - the project list still opens on 5 entries per page and falls back to its defaults for `?index=abc&size=500` (spec 007 unchanged).

- [x] T003: Work item list on the project page
  - Implements: FR-008 (page side), FR-011, FR-012, FR-013, FR-014, AC-013, AC-014, AC-015, AC-016, AC-019, AC-020 · Design: §Frontend (project page route), §Flows (opening the project page), §Decisions (paging state on the project page's address, empty state in the route, wrapping in a route-specific cell)
  - Depends on: T002
  - Scope:
    - in `src/routes/_authenticated/projects/$projectId/index.tsx`: `DEFAULT_WORK_ITEMS_PAGE_SIZE = 10`, `validateSearch` with `createPageSchema(DEFAULT_WORK_ITEMS_PAGE_SIZE)`, `loaderDeps`, `context` with `getWorkItemsOptions`, `loader` prefetch;
    - render for every role: the "Add work item" row only when the role isn't Viewer, then "No work items yet" when `totalCount === 0`, otherwise the table (Number column showing `#n`, Title column with `wrap-break-word`) with its pagination, paging through `onPaginationChange`.
  - Done when:
    - the frontend quality gates pass;
    - manual checks AC-013, AC-014, AC-015, AC-016, AC-019 and AC-020 pass in the browser against the `app` launch config, following the steps in the design's test strategy.

- [x] T004: Refresh the list after adding a work item
  - Implements: FR-016, AC-018 · Design: §Frontend (create form), §Flows (after adding a work item), §Decisions (refetch on create)
  - Depends on: T003
  - Scope:
    - in `src/routes/_authenticated/projects/$projectId/work-items/create/index.tsx`, invalidate `getWorkItemsKey(projectId)` with `refetchType: "all"`, awaited, in `createMutation.onSuccess` before navigating to `/projects/$projectId` without search params.
  - Done when:
    - the frontend quality gates pass;
    - manual check AC-018 passes: from page 2 of the list, adding "New item" returns to page 1 with 10 entries and "New item" at the top, without reloading.

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T001 |
| AC-002 | T001 |
| AC-003 | T001 |
| AC-004 | T001 |
| AC-005 | T001 |
| AC-006 | T001 |
| AC-007 | T001 |
| AC-008 | T001 |
| AC-009 | T001 |
| AC-010 | T001 |
| AC-011 | T001 |
| AC-012 | T001 |
| AC-013 | T003 |
| AC-014 | T003 |
| AC-015 | T003 |
| AC-016 | T003 |
| AC-017 | T002 |
| AC-018 | T004 |
| AC-019 | T003 |
| AC-020 | T003 |

Every AC is covered by at least one task. Every FR is reached through those ACs: FR-001 to FR-010 in T001, FR-015 in T002, FR-008 (page side) and FR-011 to FR-014 in T003, FR-016 in T004. The spec has no NFR.
