# Tasks 004: Sign out

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: Logout endpoint *(pre-SDD)*
  - Implements: FR-001, FR-002, FR-003 · Design: §API
  - Depends on: 003/T001
  - Done when: signing out clears the session
- [x] T002: Logout button and post-logout navigation *(pre-SDD)*
  - Implements: FR-004, FR-005, FR-006, AC-004, AC-005, AC-006 · Design: §Frontend
  - Depends on: T001
  - Done when: manual check of the logout flow
- [x] T003: Integration tests for logout (none existed)
  - Implements: AC-001, AC-002, AC-003 · Design: §Test strategy
  - Depends on: T001
  - Done when: all three `LogoutTests` pass

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T003 |
| AC-002 | T003 |
| AC-003 | T003 |
| AC-004 | T002 |
| AC-005 | T002 |
| AC-006 | T002 |
