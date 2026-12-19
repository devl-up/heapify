# Tasks 003: Sign in

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: Cookie authentication and login endpoint *(pre-SDD)*
  - Implements: FR-001, FR-002, FR-003, FR-004, FR-005, AC-001, AC-003 · Design: §Cookie configuration, §API
  - Depends on: 002/T001
  - Done when: `Post_Login_ReturnsOk_WhenValidRequest` and `Post_Login_ReturnsUnauthorized_WhenInvalidRequest` pass
- [x] T002: Sign-in page *(pre-SDD)*
  - Implements: FR-006, FR-008, FR-009, AC-007, AC-008, AC-009 · Design: §Frontend
  - Depends on: T001, 001/T003
  - Done when: manual sign-in works end-to-end
- [x] T003: Lockout after 5 consecutive failures
  - Implements: FR-010, AC-011, AC-012 · Design: §Lockout configuration, §API
  - Depends on: T001
  - Done when: both lockout tests pass
- [x] T004: Close test gaps for case, same rejection, cookie lifetime, missing fields and antiforgery
  - Implements: AC-001, AC-002, AC-004, AC-005, AC-006, AC-010 · Design: §Test strategy
  - Depends on: T001
  - Done when: all `LoginTests` pass (adds the shared test helper `ReadComparableProblemAsync`)

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T001, T004 |
| AC-002 | T004 |
| AC-003 | T001 |
| AC-004 | T004 |
| AC-005 | T004 |
| AC-006 | T004 |
| AC-007 | T002 |
| AC-008 | T002 |
| AC-009 | T002 |
| AC-010 | T004 |
| AC-011 | T003 |
| AC-012 | T003 |
