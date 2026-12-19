# Tasks 008: View a project

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: Project permission authorization handler *(pre-SDD)*
  - Implements: FR-002, FR-003 · Design: §API authorization
  - Depends on: 006/T001
  - Done when: non-members are refused
- [x] T002: `GetProject` query and endpoint *(pre-SDD)*
  - Implements: FR-001, FR-004, FR-005, AC-001, AC-003 · Design: §Application, §API
  - Depends on: T001
  - Done when: the original Viewer and non-member tests pass
- [x] T003: Project route with loader and header breadcrumb *(pre-SDD)*
  - Implements: FR-006, AC-007 · Design: §Frontend
  - Depends on: T002
  - Done when: manual check of the breadcrumb
- [x] T004: "Project not found or no access" error view
  - Implements: FR-007, AC-008 · Design: §Frontend
  - Depends on: T003
  - Done when: frontend gates pass; manual check with an unknown id
- [x] T005: Tests for every role, missing project, malformed id and unauthenticated access
  - Implements: AC-002, AC-004, AC-005, AC-006 · Design: §Test strategy
  - Depends on: T002, 006/T005, 003/T004
  - Done when: all `GetProjectTests` pass

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T002 |
| AC-002 | T005 |
| AC-003 | T002 |
| AC-004 | T005 |
| AC-005 | T005 |
| AC-006 | T005 |
| AC-007 | T003 |
| AC-008 | T004 |
