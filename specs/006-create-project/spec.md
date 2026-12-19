# Spec 006: Create a project

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

Projects are the containers for a team's work in Heapify. Any signed-in user can start a new project and automatically becomes its administrator.

## Actors and permissions

| Operation | Who may do it |
| --- | --- |
| Create a project | Any signed-in user. No existing project role is needed. |

The creator becomes the new project's **Admin**.

## User scenarios

1. **Main flow:** from the project list, the user chooses "Create Project", enters a name and presses "Save". The project is created and the user returns to the project list, which now includes it.
2. **Form check:** the user saves with an empty name, or a name longer than 50 characters. The form shows "Name is required" or "Name must be at most 50 characters long" and sends nothing. After the first attempt, the name is re-checked as the user types.
3. **Failure:** the project cannot be created. The user stays on the form and sees "Project creation failed".
4. **Back:** a "Back" link returns to the project list without creating anything.

## Requirements

- **FR-001:** A signed-in user can create a project by giving it a name.
- **FR-002:** Leading and trailing spaces are removed from the name. What remains is required (not empty) and at most 50 characters long.
- **FR-003:** The creator becomes the project's only member, with the Admin role.
- **FR-004:** A new project gets a unique identifier. The response tells the client where the new project can be found.
- **FR-005:** A new project starts its item numbering at 1. This is reserved for items a future feature will add to projects.
- **FR-006:** Project names do not have to be unique.
- **FR-007:** Creating a project requires a signed-in user and a valid protection token (spec 001).
- **FR-008:** The form applies the same rules as FR-002 before sending and shows the messages from scenario 2.
- **FR-009:** After success, the user is taken to the project list, refreshed to include the new project. On failure, "Project creation failed" is shown.
- **FR-010:** An invalid name is rejected as invalid, with a reason for the name field, and nothing is created.

## Acceptance criteria

- **AC-001** (FR-001, FR-003, FR-004, FR-005): Given a signed-in user, when they create a project named "Test Project", then it exists with that name and item numbering at 1. The response points to it, and the user is its only member, as Admin.
- **AC-002** (FR-002, FR-010): Given a signed-in user, when they create a project with an empty name, then it is rejected as invalid with a name reason and nothing is created.
- **AC-003** (FR-002, FR-010): Given a signed-in user, when they create a project whose name is only spaces, then it is rejected as invalid with a name reason.
- **AC-004** (FR-002, FR-010): Given a signed-in user, when they create a project with a 51-character name, then it is rejected as invalid with a name reason.
- **AC-005** (FR-006): Given a project named "Alpha" exists, when another project named "Alpha" is created, then both exist.
- **AC-006** (FR-007): Given a visitor who is not signed in, when they try to create a project, then the request is rejected as not signed in and nothing is created.
- **AC-007** (FR-007): Given a signed-in user who sends no protection token, when they try to create a project, then the request is rejected as invalid and nothing is created.
- **AC-008** (FR-008): Given the create form, when the user saves with an empty name or a 51-character name, then the matching message is shown and nothing is sent.
- **AC-009** (FR-009): Given the create form, when the user saves "My project", then the project list is shown and contains "My project".
- **AC-010** (FR-002): Given a signed-in user, when they create a project named "  Padded name  ", then it is stored as "Padded name".
- **AC-011** (FR-002): Given a signed-in user, when they create a project with exactly 50 characters, or 50 characters surrounded by spaces, then it is accepted and stored without the spaces.

## Edge cases

- **Name sent directly to the server with surrounding spaces:** trimmed before checking and storing (AC-010, AC-011).
- **Failure message:** "Project creation failed" covers server-side refusals the form could not catch.

## Out of scope

- Renaming or deleting projects, managing members, and project descriptions.

## Clarifications

- 2026-12-19: How is an invalid name reported? It used to surface as a server error. → Reject as invalid, with a reason per field. *(Recommendation accepted by the user.)*
- 2026-12-19: Should project names be unique? → No, duplicates allowed. *(Recommendation accepted by the user.)*
- 2026-12-19: Should the server also trim surrounding spaces? → Yes, before checking and storing. *(Recommendation accepted by the user.)*
