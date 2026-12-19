# Design 008: View a project

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the implementation, including the catch-up change of 2026-12-19.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

The endpoint first runs a resource-based authorization check (`ProjectPermission.Read`) against the project id, then runs the `GetProject` query. Because the check looks up membership, a missing project fails it exactly like a project the user isn't in. That is how FR-003 holds without any special case.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001 | Application; API |
| FR-002, FR-003 | API: authorization |
| FR-004 | API: route constraint |
| FR-005 | API |
| FR-006, FR-007 | Frontend |

## Domain and data

No change.

## Application

`Application/Projects/Queries/GetProject`
- `Request { Id }` (validator: NotEmpty), `Response { Id, Name }`
- `Handler`: `FirstAsync` by id, projected. It is only reached after authorization succeeds, so the project exists.

## API

`GET /api/v1/projects/{id:guid}` (`GetProjectEndpoint`)
- Requires authentication (group default) → `401` otherwise.
- The `{id:guid}` route constraint means a malformed id matches no route → `404`.
- `IAuthorizationService.AuthorizeAsync(user, id, new PermissionRequirement(ProjectPermission.Read))`, evaluated by `ProjectPermissionAuthorizationHandler`: it loads the caller's `Member.Role` for that project. No membership row → fail. Role mapping: Admin → all; Member → Read/Write; Viewer → Read.
- Failure → `Results.Forbid()` → `403`. Success → `200 { id, name }`.

## Frontend

- Route `/_authenticated/projects/$projectId` (`route.tsx`): `context` builds `getProjectOptions(projectId)`; the `loader` prefetches.
- `errorComponent: ProjectErrorComponent` *(catch-up)*: a "Back" `NavLink` to `/projects` plus `Alert` "Project not found or no access".
- `ProjectBreadcrumb` (`routes/-components`) is rendered by `_authenticated.tsx` when the project route matches. It shows "/" and a `ButtonLink` with the project name; it renders nothing while there is no data (for example on error).
- Index page body: empty placeholder.

## Decisions and constraints

- **403 for missing projects, not 404:** prevents probing for project ids (FR-003). The frontend shows one message for both cases.
- **No new dependencies.**

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001, AC-002 | `GetProjectTests.Get_Project_ReturnsOk_WhenMemberWithAnyRole` (Viewer, Member, Admin) |
| AC-003 | `GetProjectTests.Get_Project_ReturnsForbidden_WhenNotViewer` |
| AC-004 | `GetProjectTests.Get_Project_ReturnsSameForbidden_WhenProjectDoesNotExist` |
| AC-005 | `GetProjectTests.Get_Project_ReturnsNotFound_WhenIdMalformed` |
| AC-006 | `GetProjectTests.Get_Project_ReturnsUnauthorized_WhenNotAuthenticated` |
| AC-007, AC-008 | Manual in the browser |

## Open questions

None.
