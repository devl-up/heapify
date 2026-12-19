# Validation 002: User registration

- **Status:** Pass
- **Date:** 2026-12-19

## Quality gates

| Gate | Result |
| --- | --- |
| `dotnet build` | Pass: 0 warnings, 0 errors |
| `dotnet test` | Pass: 62/62 (whole suite) |
| `npm run build` | Pass |
| `npm run lint` | Pass: 0 issues |
| `npm run fmt:check` | Pass |

## Traceability

| FR | AC | Task | Evidence | Result |
| --- | --- | --- | --- | --- |
| FR-001, FR-005 | AC-001 | T001 | `RegisterTests.Post_Register_ReturnsOk_WhenValidRequest` (checks the stored password with `CheckPasswordAsync`) | Pass |
| FR-002 | AC-002 | T004 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenFieldInvalid(username: "TEST", …)` | Pass |
| FR-002 | AC-003 | T004 | `…WhenFieldInvalid(username: "with space", …)` and `(username: "", …)` | Pass |
| FR-003 | AC-004 | T004 | `…WhenFieldInvalid(…, password: "short12", …)` and `(…, password: "", …)` | Pass |
| FR-003 | AC-005 | T001 | `RegisterTests.Post_Register_ReturnsOk_WhenPasswordHasOnlyLowercaseLetters` | Pass |
| FR-001, FR-004 | AC-006 | T004 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenFieldMissing` | Pass |
| FR-008 | AC-007 | 001/T004 | `AntiforgeryProtectionTests.Post_Register_ReturnsBadRequest_WhenAntiforgeryTokenAltered` | Pass |
| FR-006 | AC-008 | T002 | Manual: registered `sdd-user` → landed on `/login`; no `GET /auth/me` succeeded, so not signed in | Pass |
| FR-007 | AC-009 | T005 | Manual: registered `SDD-USER` with the same email → page showed "Registration failed", "Username 'SDD-USER' is already taken.", "This email address can't be used."; stayed on `/register` | Pass |
| FR-009 | AC-010 | T002 | Manual: empty username, `a@b`, `short` → "Invalid username", "Invalid email address", "Password must be at least 8 characters long"; no request sent. With `abc` the browser's own email popup appeared first, also with no request. | Pass |
| FR-004 | AC-011 | T004 | `…WhenFieldInvalid(…, email: "not-an-email", …)` and `(…, email: "", …)` | Pass |
| FR-004, FR-007 | AC-012 | T004 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenEmailTakenWithoutConfirmingIt` | Pass |
| FR-002 | AC-013 | T004 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenUsernameTooLong` | Pass |

## Security check (Article 11)

Registration is anonymous, as the spec requires, and protected by antiforgery. Server-side validation is authoritative; the form mirrors it (non-empty username, email format, 8+ characters).

## Gaps

None.
