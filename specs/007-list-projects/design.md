# Design 007: List my projects

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the implementation, including the catch-up changes of 2026-12-19.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

A paged query in the Application layer (`GetProjects`) filters by the current user's membership, orders by name and then id, and returns `PaginatedResponse<T>`. The SPA keeps `index`/`size` in validated search params and prefetches in the route loader.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001, FR-003, FR-004, FR-005 | Application: handler |
| FR-006 | Application: validator; API |
| FR-002, FR-007 | Frontend |
| FR-008 | API |
| FR-009 | Shared paging limits |

## Domain and data

No change. Uses `Project.Members`. `Project.Id` is a version 7 GUID, so ordering by id equals creation order (to the millisecond).

## Application

`Application/Projects/Queries/GetProjects`
- `Request { Index, Size }`, `Response { Id, Name }`
- `Validator`: `Index.ValidatePageIndex()`, `Size.ValidatePageSize()` (`RuleBuilderExtensions`, bounds from `PageConstants`).
- `Handler`: `Where(p => p.Members.Any(m => m.UserId == currentUser.Id))`, `CountAsync` for the total, then `OrderBy(Name).ThenBy(Id)` *(catch-up tie-breaker)*, `Skip(Index * Size).Take(Size)`, projected to `Response`.

## Shared paging limits

- Backend `PageConstants`: `MinimumIndex 0`, `MaximumIndex = int.MaxValue / MaximumSize` (= 42,949,672, so `Index * Size` can't overflow), `MinimumSize 1`, `MaximumSize 50`.
- Frontend `lib/page.ts` mirrors all four *(catch-up: added `INDEX_MAX_VALUE`, with a comment to keep them in sync)*.

## API

`GET /api/v1/projects?index=&size=` (`GetProjectsEndpoint`)
- Requires authentication. No antiforgery (GET).
- `index` and `size` are required `int` query parameters. If either is missing or not a number, binding fails → `400`.
- Out of range → `ValidationException` → `400` validation problem with key `index` or `size` (shared handler, spec 002) *(catch-up)*. Declared with `.ProducesValidationProblem()`.
- `200 { items: [{ id, name }], totalCount }`.

## Frontend

- Route `/_authenticated/projects/`: `validateSearch` uses `pageSchema`. Each field is `int` with bounds, then `.default(...)` and `.catch(...)` *(catch-up: invalid values fall back to the defaults instead of failing the route)*. `loaderDeps` are `{ index, size }`; route `context` builds `getProjectsOptions(deps)`; the `loader` prefetches.
- The table uses `useAppTable` with `manualPagination`, `rowCount = totalCount`, and `onPaginationChange` navigating with new search params. Columns: name (`TextCell`) and an actions column with a `NavLink` icon (sr-only "View project {name}").
- The `Pagination` component shows "Total: N", "Page: X of max(1, pages)", and previous/next buttons disabled by `getCanPreviousPage` / `getCanNextPage`.

## Decisions and constraints

- **Tie-breaker on id:** no extra column is needed because version 7 ids are time-ordered. Ties within one millisecond are stable but arbitrary (see spec edge cases).
- **`.catch` in the search schema:** a bad shared link still opens the list instead of an error screen.
- **No new dependencies.**

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001 | `GetProjectsTests.Get_Projects_ReturnsOnlyMemberProjects_WhenOtherProjectsExist` |
| AC-002 | `GetProjectsTests.Get_Projects_ReturnsProjects_WhenUserHasAnyRole` |
| AC-003 | `GetProjectsTests.Get_Projects_ReturnsOk_WhenAuthenticated` |
| AC-004 | `GetProjectsTests.Get_Projects_ReturnsEmptyPage_WhenIndexBeyondLastPage` |
| AC-005 | `GetProjectsTests.Get_Projects_ReturnsBadRequest_WhenPagingOutOfRange` (4 cases) |
| AC-006 | `GetProjectsTests.Get_Projects_ReturnsBadRequest_WhenPagingMissing` (3 cases) |
| AC-007 | `GetProjectsTests.Get_Projects_ReturnsUnauthorized_WhenNotAuthenticated` |
| AC-008, AC-009, AC-012 | Manual in the browser |
| AC-010 | Review: `PageConstants.cs` vs `lib/page.ts` |
| AC-011 | `GetProjectsTests.Get_Projects_ReturnsCreationOrder_WhenNamesAreEqual` |

## Open questions

None.
