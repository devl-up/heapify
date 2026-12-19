# Design 002: User registration

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the implementation, including the catch-up changes of 2026-12-19.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

ASP.NET Core Identity (`UserManager<User>`) creates the account. Its options carry the username, email and password rules. A FluentValidation validator on the request catches empty and over-long values before Identity runs. Both kinds of failure come back as a `400` validation problem whose errors are keyed by field, and the SPA lists those messages.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001, FR-006 | API; Frontend |
| FR-002, FR-003, FR-004 | Identity options; Request validation |
| FR-005 | Identity password hashing (default `PasswordHasher`) |
| FR-007 | API: error mapping; Frontend |
| FR-008 | Spec 001 filter applies to the `api` group |
| FR-009 | Frontend: form |

## Domain and data

- `User : IdentityUser<Guid>`, stored in the Identity tables of `ApplicationDbContext`. `user_name` and `email` are `varchar(256)`, with normalized columns for case-insensitive lookup.
- No migration needed: email uniqueness is enforced by Identity (`RequireUniqueEmail`), not by a database constraint.

## Identity options (`Program.cs`)

- Password: `RequiredLength = 8`; digit, lower, upper and non-alphanumeric not required.
- User: `RequireUniqueEmail = true` *(catch-up)*. This turns on both the email format check and the uniqueness check.
- Username: default `AllowedUserNameCharacters` (letters, digits, `-._@+`); uniqueness on the normalized name.

## Request validation

`RegisterEndpoint.Validator` (FluentValidation, *catch-up*):
- `Username`: NotEmpty, MaximumLength(256)
- `Email`: NotEmpty, EmailAddress, MaximumLength(256)
- `Password`: NotEmpty

Presentation validators are registered with `AddValidatorsFromAssemblyContaining<Program>(includeInternalTypes: true)` *(catch-up)*.

## API

`POST /api/v1/auth/register` (`RegisterEndpoint`)
- `AllowAnonymous`. Antiforgery required (spec 001).
- Body: `{ username, email, password }`. A missing `required` member fails JSON binding → `400`.
- `200 OK` on success.
- **Error mapping** *(catch-up)*: `400` validation problem.
  - Validator failures are thrown as `ValidationException` and translated by `ValidationExceptionHandler`. Keys are camelCased property names.
  - Identity errors are grouped by code: `Password*` → `password`, `*Email*` → `email`, `*UserName*` → `username`, anything else → `""`. `DuplicateEmail` is replaced by the generic "This email address can't be used."

**Shared component** *(catch-up)*: `Common/ExceptionHandlers/ValidationExceptionHandler` (an `IExceptionHandler` registered in `Program.cs`). It turns any FluentValidation `ValidationException` into `Results.ValidationProblem`. Specs 006 and 007 rely on it too.

## Frontend

- Route `/register` (`routes/register/index.tsx`): TanStack Form with a Zod schema (`username` min 1, `email` z.email, `password` min 8) and `revalidateLogic` (submit, then on change).
- On success: navigate to `/login`.
- On error: an `Alert` reads "Registration failed" and lists `getValidationMessages(error)` *(catch-up)*. The helper in `api/common/errors.ts` flattens `errors` from the `ValidationProblem` type in `api/common/types.ts`.

## Decisions and constraints

- **Generic email message:** chosen over "already registered" to avoid account enumeration (FR-007). Usernames are not protected this way; they are public display names.
- **No unique index on email:** existing data could contain duplicates from before the catch-up. Adding a unique index needs a data clean-up first and is out of scope.
- **Password length lives only in Identity:** the validator checks NotEmpty but not the length, so each rule has a single source and a single message.
- **No new dependencies:** FluentValidation was already referenced through Application.

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001 | `RegisterTests.Post_Register_ReturnsOk_WhenValidRequest` |
| AC-002, AC-003, AC-004, AC-011 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenFieldInvalid` (7 cases: TEST, "with space", empty username, not-an-email, empty email, short12, empty password) |
| AC-005 | `RegisterTests.Post_Register_ReturnsOk_WhenPasswordHasOnlyLowercaseLetters` |
| AC-006 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenFieldMissing` |
| AC-007 | `AntiforgeryProtectionTests.Post_Register_ReturnsBadRequest_WhenAntiforgeryTokenAltered` |
| AC-008, AC-009, AC-010 | Manual in the browser |
| AC-012 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenEmailTakenWithoutConfirmingIt` |
| AC-013 | `RegisterTests.Post_Register_ReturnsBadRequest_WhenUsernameTooLong` |

## Open questions

None.
