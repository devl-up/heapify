# Tasks 005: Current user and protected pages

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: Current-user endpoint *(pre-SDD)*
  - Implements: FR-001, FR-002, AC-001, AC-002 · Design: §API
  - Depends on: 003/T001
  - Done when: both original `GetMeTests` pass
- [x] T002: Start page, protected layout with header, unauthenticated handler *(pre-SDD)*
  - Implements: FR-003, FR-004, FR-005, FR-006, AC-004, AC-005, AC-006, AC-007, AC-008 · Design: §Frontend
  - Depends on: T001
  - Done when: manual checks of the redirects and the header
- [x] T003: Test that a deleted account is rejected
  - Implements: AC-003 · Design: §Test strategy
  - Depends on: T001
  - Done when: `Get_Me_ReturnsUnauthorized_WhenUserDeleted` passes

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T001 |
| AC-002 | T001 |
| AC-003 | T003 |
| AC-004 | T002 |
| AC-005 | T002 |
| AC-006 | T002 |
| AC-007 | T002 |
| AC-008 | T002 |
