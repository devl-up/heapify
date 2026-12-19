# Design 006: Create a project

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the implementation, including the catch-up changes of 2026-12-19.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

A command in the Application layer (`CreateProject`) validates, trims and stores the project together with the creator's Admin membership in one `SaveChangesAsync`. A thin endpoint maps it to `POST /projects` and returns `201 Created` with a `Location`.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001, FR-003, FR-004, FR-005 | Application: handler; Domain and data |
| FR-002, FR-010 | Application: validator; API error mapping |
| FR-006 | Domain and data (non-unique index) |
| FR-007 | API |
| FR-008, FR-009 | Frontend |

## Domain and data

- `Project { Id: Guid, Name: string, NextNumber: long, Members }`: `ProjectConfiguration` sets the key, `ValueGeneratedNever`, `Name` required with max length 50, `NextNumber` default 1, and a **non-unique** index on `Name`.
- `Member { ProjectId, UserId, Role }`: composite key, cascade delete from Project and User; `MemberRole` is Viewer, Member or Admin.
- No migration change.

## Application

`Application/Projects/Commands/CreateProject`
- `Request { Name }`
- `Validator`: `Name` with `Cascade(Stop)`, `NotEmpty` (covers whitespace-only), and `Must(name.Trim().Length <= 50)` with the message "'Name' must be 50 characters or fewer." *(catch-up: the check now runs on the trimmed value)*.
- `Handler`: `ValidateAndThrowAsync`, then creates `Project { Id = Guid.CreateVersion7(), Name = request.Name.Trim() (catch-up), NextNumber = 1 }` and `Member { Role = Admin, UserId = currentUser.Id }`, then saves. Returns the id.

## API

`POST /api/v1/projects` (`CreateProjectEndpoint`)
- Requires authentication and antiforgery (group defaults).
- `201 Created`, `Location: /api/v1/projects/{id}`, no body.
- Validation failure → `400` validation problem with key `name`, through the shared `ValidationExceptionHandler` (spec 002 design). Declared with `.ProducesValidationProblem()` *(catch-up)*.

## Frontend

- Route `/projects/create`: TanStack Form + Zod (`trim().min(1)`, `max(50)`, same messages as the spec), `revalidateLogic`.
- `useMutation` → `projectApi.create`. `onSuccess`: navigate to `/projects` and invalidate `getProjectsKey`. On error: `Alert` "Project creation failed".
- "Back" `NavLink` to `/projects`.

## Decisions and constraints

- **Trim on the server too (catch-up):** the Article 11.5 rule must hold for any client, not only the form.
- **Length check on the trimmed value:** FluentValidation 12's `Transform` isn't used. A `Must` keeps the rule explicit and avoids depending on an API whose support status is unclear.
- **No new dependencies.**

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001 | `CreateProjectTests.Post_CreateProject_ReturnsCreated_WhenValidRequest` |
| AC-002, AC-003, AC-004 | `CreateProjectTests.Post_CreateProject_ReturnsBadRequest_WhenNameInvalid` ("", "   ", 51 characters) |
| AC-005 | `CreateProjectTests.Post_CreateProject_ReturnsCreated_WhenNameAlreadyUsed` |
| AC-006 | `CreateProjectTests.Post_CreateProject_ReturnsUnauthorized_WhenNotAuthenticated` |
| AC-007 | `AntiforgeryProtectionTests.Post_CreateProject_ReturnsBadRequest_WhenAntiforgeryTokenMissing` |
| AC-008, AC-009 | Manual in the browser |
| AC-010, AC-011 | `CreateProjectTests.Post_CreateProject_StoresTrimmedName_WhenNameValid` (50 characters, padded name, padded 50 characters) |

## Open questions

None.
