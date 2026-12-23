# Tasks 12: Delete a project

- **Status:** Approved
- **Based on:** design.md (Approved, 2026-12-23)
- **Created:** 2026-12-23
- **Last updated:** 2026-12-23

Quality gates (Article 9) apply to every task, for each side it touches:
- **Backend** (`backend/`): `dotnet build` and `dotnet test`.
- **Frontend** (`frontend/`): `npm run build`, `npm run lint` and `npm run fmt:check`.

There is no domain or migration task: the design changes neither the entities nor the schema (deletes cascade through the existing foreign keys).

- [x] T001: `DeleteProject` command and endpoint, with integration tests
  - Implements: FR-001 to FR-008, AC-001 to AC-012 · Design: §Domain and data, §Application (`DeleteProject`, `UpdateProject` comment), §API, §Decisions
  - Depends on: none
  - Scope:
    - add `Application/Projects/Commands/DeleteProject` (request, validator, handler using `ExecuteDeleteAsync` and returning whether a row was deleted);
    - add `Presentation/Projects/Endpoints/DeleteProjectEndpoint` (`Manage` permission, 403 when not authorised or when nothing was deleted, 204 otherwise, metadata from the design);
    - correct the stale comment in `UpdateProject.Handler`;
    - add `Projects/DeleteProjectTests` and the antiforgery test.
  - Done when the following pass:
    - every `DeleteProjectTests` test listed in the design's test strategy: AC-001 to AC-011;
    - `AntiforgeryProtectionTests.Delete_DeleteProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (AC-012);
    - the rest of the backend suite.
- [ ] T002: Frontend delete API call and dialog primitives
  - Implements: groundwork for FR-010 and FR-011; their ACs are verified in T003 · Design: §Frontend (api, `alert-dialog` UI component, `danger` button intent)
  - Depends on: T001
  - Scope:
    - add `projectApi.remove` in `src/api/projects/api.ts`;
    - add `src/components/ui/alert-dialog.tsx` and `alert-dialog.styles.ts` wrapping `@base-ui/react/alert-dialog`;
    - add the `danger` intent to `button.styles.ts`.
  - Done when: the frontend quality gates pass (the additions are not yet used by any page, so behaviour is unchanged).
- [ ] T003: Delete project dialog on the project page
  - Implements: FR-009, FR-010, FR-011, AC-013 to AC-016 · Design: §Frontend (`DeleteProjectDialog`, route), §Flows
  - Depends on: T002
  - Scope:
    - add `routes/_authenticated/projects/$projectId/-components/delete-project-dialog.tsx` (trigger, texts, Cancel/Delete, mutation with cache invalidation, navigation and cache removal, failure alert, mutation reset on reopen);
    - render it on `projects/$projectId/index.tsx` for Admins only.
  - Done when:
    - the frontend quality gates pass;
    - the manual browser checks for AC-013 to AC-016 in the design's test strategy pass against the `app` launch config.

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

Every AC is covered by at least one task.
