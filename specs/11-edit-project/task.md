# Tasks 11: Edit a project

- **Status:** Approved
- **Based on:** design.md (Approved, 2026-12-22)
- **Created:** 2026-12-22
- **Last updated:** 2026-12-22

Quality gates (Article 9) apply to every task, for each side it touches:
- **Backend** (`backend/`): `dotnet build` and `dotnet test`.
- **Frontend** (`frontend/`): `npm run build`, `npm run lint` and `npm run fmt:check`.

There is no domain or migration task: the design changes neither the entity nor the schema.

- [x] T001: Shared project name limit on the backend
  - Implements: FR-002 (one definition of the 50-character limit). A refactor with no change in behaviour (Article 1.2); its ACs are verified through the endpoint in T002. · Design: §Application (`ProjectConstants`), §Domain and data (configuration)
  - Depends on: none
  - Scope:
    - add `Application/Projects/Constants/ProjectConstants` with `MaximumNameLength = 50`;
    - use it in `CreateProject.Validator`, in place of its private constant, with the same rule and message;
    - use it in `ProjectConfiguration` for the name's max length.
  - Done when:
    - `dotnet ef migrations has-pending-model-changes` (with the project options from CLAUDE.md) reports no changes, so no migration is needed;
    - the existing `CreateProjectTests` and the rest of the backend suite still pass.
- [x] T002: `UpdateProject` command and endpoint, with integration tests
  - Implements: FR-001 to FR-009, FR-016, NFR-001, AC-001 to AC-013, AC-021, AC-022 · Design: §Application (`UpdateProject`), §API (`PUT /projects/{id}`), §Flows, §Decisions
  - Depends on: T001
  - Scope:
    - add the `UpdateProject` command (request, validator, handler using `ExecuteUpdateAsync`);
    - add `UpdateProjectEndpoint` with its `Body` type and the metadata from the design;
    - add `Projects/UpdateProjectTests` and the antiforgery test.
  - Done when the following pass:
    - every `UpdateProjectTests` test listed in the design's test strategy: AC-001 to AC-012, AC-021 and AC-022;
    - `AntiforgeryProtectionTests.Put_UpdateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (AC-013);
    - the rest of the backend suite.
- [ ] T003: Shared project name schema on the frontend
  - Implements: FR-012 (one definition of the client-side name rule, mirroring `ProjectConstants`). A refactor with no change in behaviour (Article 1.2). · Design: §Frontend (shared name rule), §Decisions (shared name limit)
  - Depends on: none
  - Scope:
    - add `src/lib/project.ts` with `PROJECT_NAME_MAX_LENGTH` and `projectNameSchema`, plus the "keep in sync" comment;
    - make the create-project route use `projectNameSchema`.
  - Done when:
    - the frontend gates pass;
    - a manual re-check of the create-project form (spec 006 AC-008, AC-009) shows "Name is required" for an empty name and "Name must be at most 50 characters long" for 51 characters, and a valid name still creates the project.
- [ ] T004: Frontend API, edit page and "Edit project" action
  - Implements: FR-010, FR-011, FR-012, FR-013, FR-014, FR-015, AC-014 to AC-020 · Design: §Frontend (API layer, project page, edit route)
  - Depends on: T002, T003
  - Scope:
    - add `UpdateProjectRequest` in `api/projects/types.ts` and `projectApi.update` in `api/projects/api.ts`;
    - add the route `routes/_authenticated/projects/$projectId/edit/index.tsx`: Viewer branch, form prefilled with the current name, mutation that invalidates `getProjectKey(projectId)` and `getProjectsKey` and then navigates to the project page, and the "Project update failed" alert;
    - add the "Edit project" `ButtonLink` (Pencil icon) to the project page for non-Viewers.
  - Done when:
    - the frontend gates pass;
    - the manual checks in the design's test strategy for AC-014 to AC-020 pass in the browser against the `app` launch config, and the results are noted in the task report.

## Coverage check

| AC | Task |
| --- | --- |
| AC-001 | T002 |
| AC-002 | T002 |
| AC-003 | T002 |
| AC-004 | T002 |
| AC-005 | T002 |
| AC-006 | T002 |
| AC-007 | T002 |
| AC-008 | T002 |
| AC-009 | T002 |
| AC-010 | T002 |
| AC-011 | T002 |
| AC-012 | T002 |
| AC-013 | T002 |
| AC-014 | T004 |
| AC-015 | T004 |
| AC-016 | T004 |
| AC-017 | T004 |
| AC-018 | T004 |
| AC-019 | T004 |
| AC-020 | T004 |
| AC-021 | T002 |
| AC-022 | T002 |

Every AC is covered by at least one task. Every FR and NFR is reached through those ACs: FR-001 to FR-009, FR-016 and NFR-001 in T002; FR-010 to FR-015 in T004. FR-003 is covered by AC-007 in T002.
