# Tasks 007: List my projects

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: `GetProjects` query, paging constants and endpoint *(pre-SDD)*
  - Implements: FR-001, FR-004, FR-005, FR-008, AC-003 · Design: §Application, §API
  - Depends on: 006/T001
  - Done when: `Get_Projects_ReturnsOk_WhenAuthenticated` passes
- [x] T002: Project list page with table and pagination *(pre-SDD)*
  - Implements: FR-002, FR-007, AC-008, AC-009 · Design: §Frontend
  - Depends on: T001
  - Done when: manual check of paging and the view action
- [x] T003: Reject out-of-range paging as 400
  - Implements: FR-006, AC-005, AC-006 · Design: §API
  - Depends on: T001, 002/T003
  - Done when: `…WhenPagingOutOfRange` and `…WhenPagingMissing` pass
- [x] T004: Stable tie-breaker by creation order
  - Implements: FR-003, AC-011 · Design: §Application, §Decisions
  - Depends on: T001
  - Done when: `Get_Projects_ReturnsCreationOrder_WhenNamesAreEqual` passes
- [x] T005: Address fallback to defaults and mirrored index limit
  - Implements: FR-007, FR-009, AC-010, AC-012 · Design: §Shared paging limits, §Frontend
  - Depends on: T002
  - Done when: frontend gates pass; manual check of `?index=abc&size=500`
- [x] T006: Tests for membership filter, roles, empty page and unauthenticated access
  - Implements: AC-001, AC-002, AC-004, AC-007 · Design: §Test strategy
  - Depends on: T001, 006/T005
  - Done when: the four tests pass

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T006 |
| AC-002 | T006 |
| AC-003 | T001 |
| AC-004 | T006 |
| AC-005 | T003 |
| AC-006 | T003 |
| AC-007 | T006 |
| AC-008 | T002 |
| AC-009 | T002 |
| AC-010 | T005 |
| AC-011 | T004 |
| AC-012 | T005 |
