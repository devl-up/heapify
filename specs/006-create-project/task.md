# Tasks 006: Create a project

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: Project and Member entities, EF configuration, initial migration *(pre-SDD)*
  - Implements: FR-003, FR-005, FR-006 · Design: §Domain and data
  - Depends on: none
  - Done when: the migration applies (integration test fixture)
- [x] T002: `CreateProject` command and endpoint *(pre-SDD)*
  - Implements: FR-001, FR-004, FR-007, AC-001 · Design: §Application, §API
  - Depends on: T001, 001/T002
  - Done when: `Post_CreateProject_ReturnsCreated_WhenValidRequest` passes
- [x] T003: Create-project page *(pre-SDD)*
  - Implements: FR-008, FR-009, AC-008, AC-009 · Design: §Frontend
  - Depends on: T002
  - Done when: manual check of the form and the redirect
- [x] T004: Reject invalid names as 400, trim on the server, check length after trimming
  - Implements: FR-002, FR-010, AC-002, AC-003, AC-004, AC-010, AC-011 · Design: §Application validator, §API, §Decisions
  - Depends on: T002, 002/T003
  - Done when: `…ReturnsBadRequest_WhenNameInvalid` and `…StoresTrimmedName_WhenNameValid` pass
- [x] T005: Tests for duplicate names and unauthenticated access; shared `SeedProjectAsync` test helper
  - Implements: AC-005, AC-006 · Design: §Test strategy
  - Depends on: T002
  - Done when: `…ReturnsCreated_WhenNameAlreadyUsed` and `…ReturnsUnauthorized_WhenNotAuthenticated` pass

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T002 |
| AC-002 | T004 |
| AC-003 | T004 |
| AC-004 | T004 |
| AC-005 | T005 |
| AC-006 | T005 |
| AC-007 | 001/T004 |
| AC-008 | T003 |
| AC-009 | T003 |
| AC-010 | T004 |
| AC-011 | T004 |
