# Tasks 001: Request forgery protection

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: Token endpoint and antiforgery configuration *(pre-SDD)*
  - Implements: FR-001, FR-002, NFR-001, AC-001, AC-007 · Design: §API token endpoint
  - Depends on: none
  - Done when: `Get_AntiforgeryToken_ReturnsToken` passes
- [x] T002: Validation filter on the API group *(pre-SDD)*
  - Implements: FR-003, FR-004 · Design: §API validation filter
  - Depends on: T001
  - Done when: state-changing requests without a token are refused
- [x] T003: SPA bootstrap, header interceptor and refresh after sign-in/out *(pre-SDD)*
  - Implements: FR-005, FR-006, AC-006, AC-008 · Design: §Frontend
  - Depends on: T001
  - Done when: the app works end-to-end after signing in
- [x] T004: Answer a failed token check with 400 instead of 500
  - Implements: FR-003, AC-002, AC-003, AC-005 · Design: §API validation filter, §Decisions
  - Depends on: T002
  - Done when: `AntiforgeryProtectionTests` (all four) pass
- [x] T005: Test cookie attributes and that reads don't need a token
  - Implements: AC-004, AC-007 · Design: §Test strategy
  - Depends on: T001
  - Done when: `Get_AntiforgeryToken_ReturnsScriptReadableSecureStrictCookie` and `Get_Projects_ReturnsOk_WhenAntiforgeryTokenMissing` pass

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T001 |
| AC-002 | T004 |
| AC-003 | T004 |
| AC-004 | T005 |
| AC-005 | T004 |
| AC-006 | T003 |
| AC-007 | T001, T005 |
| AC-008 | T003 |
