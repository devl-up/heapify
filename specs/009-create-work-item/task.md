# Tasks 009: Create a work item

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Quality gates (Article 9) apply to every task, for each side it touches:
- **Backend** (`backend/`): `dotnet build` and `dotnet test`.
- **Frontend** (`frontend/`): `npm run build`, `npm run lint` and `npm run fmt:check`.

- [x] T001: `WorkItem` entity, EF configuration and `AddWorkItems` migration
  - Implements: FR-002, FR-003 (column lengths), FR-005 (unique `(ProjectId, Number)` index), FR-016 (no uniqueness on title). Their ACs are verified through the endpoint in T003. · Design: §Domain and data
  - Depends on: none
  - Done when:
    - the migration is generated with the `dotnet ef migrations add` command from CLAUDE.md and creates `work_item` as designed;
    - the integration test fixture applies it, and the existing backend tests still pass.
- [x] T002: Viewing a project returns the caller's role
  - Implements: FR-018, AC-026 · Design: §Application (`GetProject` change), §API (`GET /projects/{id}` response change)
  - Depends on: none
  - Done when:
    - `GetProject.Response` has `Role` and the handler fills it from the current user's membership;
    - `GetProjectTests.Get_Project_ReturnsOk_WhenMemberWithAnyRole` expects the seeded role and passes, and the other `GetProjectTests` still pass.
- [x] T003: Number reservation, `CreateWorkItem` command and endpoint, with integration tests
  - Implements: FR-001 to FR-011, FR-016, NFR-001, AC-001 to AC-017, AC-024, AC-027 · Design: §Application (`IApplicationDbContext`, `ReserveNextNumber`, `CreateWorkItem`), §API (`POST …/work-items`), §Flows, §Decisions
  - Depends on: T001
  - Scope:
    - add `SqlQuery<T>` and `BeginTransactionAsync` to `IApplicationDbContext` and implement them in `ApplicationDbContext`;
    - add the `ReserveNextNumber` command;
    - add the `CreateWorkItem` command (request, response, validator, transactional handler);
    - add `CreateWorkItemEndpoint` with its `Body` type.
  - Done when the following pass:
    - every `CreateWorkItemTests` test listed in the design's test strategy: AC-001 to AC-016, AC-024 and AC-027;
    - `AntiforgeryProtectionTests.Post_CreateWorkItem_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (AC-017).
- [x] T004: Frontend API types and the add-work-item page
  - Implements: FR-013 (form page), FR-014, FR-015, FR-018 (client type), FR-019, FR-020, AC-021, AC-022, AC-023, AC-028, AC-029 · Design: §Frontend (API layer, form component, create route)
  - Depends on: T002, T003
  - Scope:
    - add `ProjectRole` and `GetProjectResponse.role` in `api/projects/types.ts`;
    - add `api/work-items/types.ts` and `api.ts`;
    - add `TextAreaField` in `components/ui/form.tsx` and register it in `hooks/form.ts`;
    - add the route `projects/$projectId/work-items/create/index.tsx`, with the Viewer branch, the form with the Zod schema, and the mutation that navigates to the project page.
  - The API layer is folded into this task because nothing else uses it yet, so the task has acceptance criteria of its own.
  - Done when:
    - the frontend gates pass;
    - a browser check against `npm run dev`, with the backend running, shows AC-021, AC-022, AC-023, AC-028 and AC-029 behaving as specified.
- [x] T005: "Add work item" action on the project page
  - Implements: FR-013 (action, hidden for Viewers), AC-019, AC-020 · Design: §Frontend (project page)
  - Depends on: T004
  - Done when:
    - the frontend gates pass;
    - a browser check shows the action for a Member and an Admin, opening the form, with "Back" returning to the project (AC-019);
    - the same check shows no action for a Viewer (AC-020).

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T003 |
| AC-002 | T003 |
| AC-003 | T003 |
| AC-004 | T003 |
| AC-005 | T003 |
| AC-006 | T003 |
| AC-007 | T003 |
| AC-008 | T003 |
| AC-009 | T003 |
| AC-010 | T003 |
| AC-011 | T003 |
| AC-012 | T003 |
| AC-013 | T003 |
| AC-014 | T003 |
| AC-015 | T003 |
| AC-016 | T003 |
| AC-017 | T003 |
| AC-018 | *Removed in the spec* |
| AC-019 | T005 |
| AC-020 | T005 |
| AC-021 | T004 |
| AC-022 | T004 |
| AC-023 | T004 |
| AC-024 | T003 |
| AC-025 | *Removed in the spec* |
| AC-026 | T002 |
| AC-027 | T003 |
| AC-028 | T004 |
| AC-029 | T004 |

Every active AC is covered by at least one task. Every FR and NFR is reached through those ACs: FR-012 and FR-017 are removed, and NFR-001 is covered by AC-005 in T003.
