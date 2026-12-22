# Spec 11: Edit a project

- **Status:** Draft
- **Created:** 2026-12-22
- **Last updated:** 2026-12-22

## Summary

Once a project is created (spec 006), its details can't be changed: a typo in the name, or a project whose purpose has shifted, stays as it was. This feature lets the people responsible for a project edit its details. Today a project's only editable detail is its **name**; its identifier and its work item numbering are managed by Heapify and never change. The project's members benefit, because the project list (spec 007), the project page header (spec 008) and every place the name appears show the current name.

[NEEDS CLARIFICATION: Is the name the only detail to edit, or should this feature also introduce new project details (for example a description)? The recommendation is the name only; new details would be their own feature.]

## Actors and permissions

| Operation | Admin | Member | Viewer | Not a member |
| --- | --- | --- | --- | --- |
| Edit a project's details | yes | [NEEDS CLARIFICATION] | refused | refused |
| Be offered the "Edit project" action | yes | [NEEDS CLARIFICATION] | no | refused (spec 008) |

[NEEDS CLARIFICATION: The ticket says "as a project member". Does that mean anyone with the Member role (so Admins and Members may edit, like adding work items in spec 009), or is editing a project's details reserved for Admins, as project management? The recommendation is Admins and Members, as the ticket's wording suggests.]

Viewers have read-only access to a project (spec 008), so they never edit it.

## User scenarios

1. **Main flow:** a user allowed to edit opens a project (spec 008) and chooses "Edit project". A form opens with a "Name" field filled in with the current name. They change it and press "Save". The project's name is updated and the user returns to the project page, whose header shows the new name. [NEEDS CLARIFICATION: Where is "Edit project" offered: on the project page only (recommended), or also on each row of the project list? Is the form on its own page with a "Back" link, like the create forms (recommended), or in a dialog over the project page?]
2. **Form check:** the user saves with an empty name or a name longer than 50 characters. The form shows "Name is required" or "Name must be at most 50 characters long" (the messages of spec 006) and sends nothing. After the first attempt, the name is re-checked as the user types.
3. **Failure:** the project cannot be updated, for example because the user's role was lowered while the form was open. The user stays on the form, keeps what they entered and sees an error message. [NEEDS CLARIFICATION: Message text. Recommended: "Project update failed", in line with "Project creation failed" (spec 006).]
4. **Back:** a "Back" link on the form returns to the project page without changing anything.
5. **Not allowed to edit:** a user who may view the project but not edit it opens the project. "Edit project" is not offered.
6. **Not allowed to edit, by address:** that user opens the edit form by its address. Instead of the form, they see a message and a "Back" link to the project page. [NEEDS CLARIFICATION: Message text. Recommended: "You can't edit this project", in line with spec 009 FR-019.]
7. **No access:** a user who is not a member tries to edit a project, or the project does not exist. They are refused, and the response does not reveal whether the project exists. If they open the edit form by address, they see "Project not found or no access" (spec 008 FR-007).

## Requirements

- **FR-001:** A user with the edit permission (see Actors and permissions) can change a project's name.
- **FR-002:** The new name follows the same rules as at creation (spec 006 FR-002): leading and trailing spaces are removed, and what remains is required (not empty) and at most 50 characters long.
- **FR-003:** Project names do not have to be unique (spec 006 FR-006), so a project can take the name of another project.
- **FR-004:** Editing changes only the name. The project's identifier, its members and their roles, its work items and its work item numbering are unchanged.
- **FR-005:** Invalid input is rejected as invalid, with a reason for the name field, and the project is left unchanged.
- **FR-006:** A user who may view the project but not edit it is refused for lack of permission, and the project is left unchanged.
- **FR-007:** A signed-in user who is not a member of the project is refused for lack of permission. A project that does not exist is refused in exactly the same way, so the response never shows whether a project exists (as spec 008 FR-003).
- **FR-008:** A project identifier that is not well formed is treated as not found (as spec 008 FR-004).
- **FR-009:** Editing a project requires a signed-in user and a valid protection token (spec 001).
- **FR-010:** After a successful edit, every place that shows the project's name (the project list, the project page header) shows the new name.
- **FR-011:** The project page offers an "Edit project" action to users with the edit permission, and not to the others. It opens a form with a single-line "Name" field filled in with the current name, a "Save" button and a "Back" link to the project page.
- **FR-012:** The form applies the rules of FR-002 before sending and shows the messages from scenario 2.
- **FR-013:** After success, the user is taken to the project page. On failure, the message from scenario 3 is shown and the form keeps what the user entered. [NEEDS CLARIFICATION: Is a confirmation shown after saving? Recommended: no, as in spec 009, since the new name is visible in the header.]
- **FR-014:** A user who may view the project but not edit it, and who opens the edit form by its address, sees the message from scenario 6 and a "Back" link to the project page instead of the form.
- **FR-015:** Opening the edit form by address for a project the user cannot view (not a member, or the project does not exist) shows "Project not found or no access" with a "Back" link to the project list, as spec 008 FR-007 describes.
- **FR-016:** Saving the form without changing the name succeeds and leaves the project unchanged.
- **NFR-001:** When two users save the project at about the same moment, the outcome is predictable. [NEEDS CLARIFICATION: Does the last save win (recommended: the project has a single short detail, so the risk of losing work is low), or should the second save be refused because the project changed since the form was opened?]

## Acceptance criteria

- **AC-001** (FR-001, FR-004): Given the user is an Admin of "Project 1", which has work items, when they rename it to "Renamed project", then the project is named "Renamed project", and its identifier, members, roles, work items and next work item number are unchanged.
- **AC-002** (FR-001): Given the user has the Member role in "Project 1", when they rename it, then the outcome matches the answer to the permissions question: renamed if Members may edit, refused for lack of permission otherwise.
- **AC-003** (FR-002, FR-005): Given a user allowed to edit "Project 1", when they rename it with an empty name, then it is rejected as invalid with a reason for the name and the name is unchanged.
- **AC-004** (FR-002, FR-005): Given a user allowed to edit "Project 1", when they rename it with a name made only of spaces, then it is rejected as invalid with a reason for the name.
- **AC-005** (FR-002, FR-005): Given a user allowed to edit "Project 1", when they rename it with a 51-character name, then it is rejected as invalid with a reason for the name.
- **AC-006** (FR-002): Given a user allowed to edit "Project 1", when they rename it to "  Padded name  ", then it is stored as "Padded name". A name of exactly 50 characters, with or without surrounding spaces, is accepted and stored without the spaces.
- **AC-007** (FR-003): Given projects "Alpha" and "Beta" exist, when "Beta" is renamed to "Alpha", then both projects exist, named "Alpha".
- **AC-008** (FR-006): Given the user is a Viewer of "Project 1", when they rename it, then they are refused for lack of permission and the name is unchanged.
- **AC-009** (FR-007): Given "Project 1" exists and the user is not a member, when they rename it, then they are refused for lack of permission and the name is unchanged.
- **AC-010** (FR-007): Given no project exists with a given identifier, when the user renames it, then they are refused exactly as in AC-009.
- **AC-011** (FR-008): Given the project identifier `not-an-id`, when the user renames it, then it is reported as not found.
- **AC-012** (FR-009): Given a visitor who is not signed in, when they rename any project, then the request is rejected as not signed in and nothing changes.
- **AC-013** (FR-009): Given a signed-in user allowed to edit "Project 1" who sends no protection token, when they rename it, then the request is rejected as invalid and the name is unchanged.
- **AC-014** (FR-011): Given a user allowed to edit, viewing "Project 1", when they choose "Edit project", then a form opens with a single-line "Name" field containing "Project 1", a "Save" button and a "Back" link. "Back" returns to the project page without changing anything.
- **AC-015** (FR-011): Given a Viewer viewing "Project 1", then "Edit project" is not offered.
- **AC-016** (FR-012): Given the edit form, when the user saves with an empty name or a 51-character name, then the matching message from scenario 2 is shown and nothing is sent.
- **AC-017** (FR-010, FR-013): Given the edit form of "Project 1", when the user saves the name "New name", then the project page is shown with "New name" in the header, and the project list shows "New name" instead of "Project 1".
- **AC-018** (FR-013): Given the edit form is open and the user's role has been lowered to Viewer, when they save, then the failure message from scenario 3 is shown and the name they entered is kept.
- **AC-019** (FR-014): Given a Viewer of "Project 1", when they open the edit form of "Project 1" by its address, then the message from scenario 6 is shown with a "Back" link to the project page, and no form is shown.
- **AC-020** (FR-015): Given a signed-in user who is not a member of "Project 1", when they open its edit form by address, then "Project not found or no access" is shown with a "Back" link to the project list.
- **AC-021** (FR-016): Given a user allowed to edit "Project 1", when they save it with the name "Project 1", then it succeeds and the project is unchanged.
- **AC-022** (NFR-001): Given two users allowed to edit "Project 1", when both save a new name one after the other from forms opened before either save, then the outcome matches the answer to the concurrency question.

## Edge cases

- **Role lowered or membership removed while the form is open:** saving is refused and the failure message is shown (AC-018). The project page reflects the new role on the next visit.
- **Session ended while the form is open:** the user is sent to sign in (spec 005), not shown the failure message.
- **Project renamed by someone else while the form is open:** see NFR-001 and AC-022.
- **Name sent directly to the server with surrounding spaces:** trimmed before checking and storing (AC-006).
- **Same name as another project:** allowed (AC-007).
- **Unchanged name:** saving succeeds without changing anything (AC-021).

## Out of scope

- Deleting a project.
- Managing members and their roles.
- New project details such as a description, unless the clarification in the Summary decides otherwise.
- A history of past names or of who renamed the project.
- Editing work items.

## Clarifications

_None yet._
