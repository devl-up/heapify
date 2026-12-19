# Tasks 002: User registration

- **Status:** Done
- **Based on:** design.md (Approved, 2026-12-19)
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

Tasks marked *pre-SDD* describe work that existed before the workflow was adopted. The rest were done during the 2026-12-19 catch-up.

- [x] T001: Identity setup and registration endpoint *(pre-SDD)*
  - Implements: FR-001, FR-002, FR-003, FR-005, AC-001, AC-005 · Design: §Identity options, §API
  - Depends on: 001/T002
  - Done when: `Post_Register_ReturnsOk_WhenValidRequest` passes
- [x] T002: Registration page with form checks *(pre-SDD)*
  - Implements: FR-006, FR-009, AC-008, AC-010 · Design: §Frontend
  - Depends on: T001
  - Done when: manual check of the form and the redirect
- [x] T003: Shared exception handler that turns validation failures into 400 problems
  - Implements: FR-007 (and specs 006/007) · Design: §API shared component
  - Depends on: none
  - Done when: a thrown `ValidationException` yields a 400 validation problem (covered by T004's tests and by specs 006/007)
- [x] T004: Request validator, unique well-formed email, field-keyed Identity errors
  - Implements: FR-002, FR-004, FR-007, AC-002, AC-003, AC-004, AC-006, AC-011, AC-012, AC-013 · Design: §Identity options, §Request validation, §API error mapping
  - Depends on: T001, T003
  - Done when: all `RegisterTests` pass
- [x] T005: Show the server's reasons on the registration page
  - Implements: FR-007, AC-009 · Design: §Frontend
  - Depends on: T004
  - Done when: frontend gates pass; manual check shows the reasons

## Coverage check

| AC | Task(s) |
| --- | --- |
| AC-001 | T001 |
| AC-002 | T004 |
| AC-003 | T004 |
| AC-004 | T004 |
| AC-005 | T001 |
| AC-006 | T004 |
| AC-007 | 001/T004 |
| AC-008 | T002 |
| AC-009 | T005 |
| AC-010 | T002 |
| AC-011 | T004 |
| AC-012 | T004 |
| AC-013 | T004 |
