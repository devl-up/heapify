# Spec 009: Create a work item

- **Status:** Approved
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

A project is meant to hold a team's work, but so far it holds nothing: its page shows only its name (spec 008). This feature lets project members record the work they want to track as **work items**. Each has a title, an optional description and a number. Heapify assigns the number automatically, and it is unique within the project, so the team can refer to an item briefly. Admins and Members of a project benefit: it is the first step toward tracking work in Heapify.

## Actors and permissions

| Operation | Admin | Member | Viewer | Not a member |
| --- | --- | --- | --- | --- |
| Add a work item to a project | yes | yes | refused | refused |
| Learn their own role when viewing a project | yes | yes | yes | refused (spec 008) |

Viewers have read-only access to a project (spec 008), so adding work is reserved for Admins and Members.

## User scenarios

1. **Main flow:** a Member opens a project (spec 008) and chooses "Add work item". A form page opens. They enter a title and, optionally, a description, then press "Save". The work item is created with the next number in the project, and the user returns to the project page. No confirmation message is shown.
2. **Form check:** the user saves with an empty title, a title over 200 characters, or a description over 10,000 characters. The form shows "Title is required", "Title must be at most 200 characters long" or "Description must be at most 10,000 characters long" and sends nothing. After the first attempt, the fields are re-checked as the user types.
3. **Failure:** the work item cannot be created, for example because the user's role was lowered to Viewer while the form was open. The user stays on the form, keeps what they entered and sees "Work item creation failed".
4. **Back:** a "Back" link on the form returns to the project page without creating anything.
5. **Viewer:** a Viewer opens the project. "Add work item" is not offered.
6. **Viewer by address:** a Viewer opens the add form by its address. Instead of the form, they see "You can't add work items to this project" and a "Back" link to the project page.
7. **No access:** a user who is not a member tries to add a work item, or the project does not exist. They are refused, and the response does not reveal whether the project exists. If they open the add form by address, they see "Project not found or no access" (spec 008 FR-007).

## Requirements

- **FR-001:** An Admin or a Member of a project can add a work item to it by giving a title and, optionally, a description.
- **FR-002:** Leading and trailing spaces are removed from the title. What remains is required (not empty) and at most 200 characters long.
- **FR-003:** The description is optional plain text. Leading and trailing spaces and blank lines are removed, but line breaks inside the text are kept. What remains is at most 10,000 characters long. A description that is missing or empty after trimming is stored as "no description".
- **FR-004:** Each work item gets a number automatically. The project's item numbering starts at 1 (spec 006 FR-005). Each new work item takes the current value, and the numbering then moves on by one. The user cannot choose or change the number.
- **FR-005:** Numbers are unique within a project. Each project has its own numbering, so work items in different projects can share a number.
- **FR-006:** A new work item gets a unique identifier. The result gives its identifier and number.
- **FR-007:** Invalid input is rejected as invalid, with a reason for each offending field. Nothing is created and the numbering does not move on.
- **FR-008:** A Viewer of the project is refused for lack of permission, and nothing is created.
- **FR-009:** A signed-in user who is not a member of the project is refused for lack of permission. A project that does not exist is refused in exactly the same way, so the response never shows whether a project exists (as spec 008 FR-003).
- **FR-010:** A project identifier that is not well formed is treated as not found (as spec 008 FR-004).
- **FR-011:** Adding a work item requires a signed-in user and a valid protection token (spec 001).
- **FR-012:** *Removed* (2026-12-19). Work items don't record their creator or creation time; see Clarifications.
- **FR-013:** The project page offers an "Add work item" action to Admins and Members, but not to Viewers. It opens a separate form page with a single-line "Title" field, a multi-line "Description" field, a "Save" button and a "Back" link to the project page.
- **FR-014:** The form applies the rules of FR-002 and FR-003 before sending and shows the messages from scenario 2.
- **FR-015:** After success, the user is taken to the project page and no confirmation message is shown. On failure, "Work item creation failed" is shown and the form keeps what the user entered.
- **FR-016:** Work item titles do not have to be unique within a project.
- **FR-017:** *Removed* (2026-12-19). This feature never shows a work item number, so a display format has nothing to verify here. The agreed format, `#12`, is recorded in Clarifications for the features that will show numbers.
- **FR-018:** Viewing a project also tells the user their own role in it: Admin, Member or Viewer. This extends spec 008 FR-001; who may view a project is unchanged.
- **FR-019:** A Viewer who opens the add form by its address sees "You can't add work items to this project" and a "Back" link to the project page instead of the form.
- **FR-020:** Opening the add form by address for a project the user cannot view (not a member, or the project does not exist) shows "Project not found or no access" with a "Back" link to the project list, as spec 008 FR-007 describes.
- **NFR-001:** Work items added to the same project at the same moment get different numbers. Successful creations leave no gaps and no duplicates in the numbering.

## Acceptance criteria

- **AC-001** (FR-001, FR-004, FR-006): Given the user is a Member of "Project 1", which has no work items, when they add a work item titled "First item" with the description "Some details", then it exists in "Project 1" with that title, description and number 1, and the result gives its identifier and number 1.
- **AC-002** (FR-001): Given the user is an Admin of "Project 1", when they add a work item, then it is created.
- **AC-003** (FR-004): Given "Project 1" already has work items 1 and 2, when the user adds another, then it gets number 3.
- **AC-004** (FR-005): Given "Project A" has work items 1 and 2 and "Project B" has none, when the user adds a work item to "Project B", then it gets number 1, and "Project A"'s next number is still 3.
- **AC-005** (NFR-001, FR-005): Given "Project 1" has no work items, when 10 work items are added to it at the same moment, then all 10 are created with the numbers 1 to 10, each used exactly once.
- **AC-006** (FR-002, FR-007): Given a Member of "Project 1", when they add a work item with an empty title, then it is rejected as invalid with a reason for the title, nothing is created, and the next work item added still gets number 1.
- **AC-007** (FR-002, FR-007): Given a Member of "Project 1", when they add a work item whose title is only spaces, then it is rejected as invalid with a reason for the title.
- **AC-008** (FR-002, FR-007): Given a Member of "Project 1", when they add a work item with a 201-character title, then it is rejected as invalid with a reason for the title.
- **AC-009** (FR-002): Given a Member of "Project 1", when they add a work item titled "  Padded title  ", then it is stored as "Padded title". A title of exactly 200 characters, with or without surrounding spaces, is accepted and stored without the spaces.
- **AC-010** (FR-003, FR-007): Given a Member of "Project 1", when they add a work item whose description is 10,001 characters after trimming, then it is rejected as invalid with a reason for the description. A description of exactly 10,000 characters surrounded by spaces and blank lines is accepted and stored without them.
- **AC-011** (FR-003): Given a Member of "Project 1", when they add a work item with no description, or one made only of spaces and blank lines, then it is created with no description.
- **AC-012** (FR-008): Given the user is a Viewer of "Project 1", when they add a work item, then they are refused for lack of permission and nothing is created.
- **AC-013** (FR-009): Given "Project 1" exists and the user is not a member, when they add a work item to it, then they are refused for lack of permission and nothing is created.
- **AC-014** (FR-009): Given no project exists with a given identifier, when the user adds a work item to it, then they are refused exactly as in AC-013.
- **AC-015** (FR-010): Given the project identifier `not-an-id`, when the user adds a work item to it, then it is reported as not found.
- **AC-016** (FR-011): Given a visitor who is not signed in, when they add a work item to any project, then the request is rejected as not signed in and nothing is created.
- **AC-017** (FR-011): Given a signed-in Member who sends no protection token, when they add a work item, then the request is rejected as invalid and nothing is created.
- **AC-018** *Removed* (2026-12-19), along with FR-012.
- **AC-019** (FR-013): Given a Member or an Admin viewing "Project 1", when they choose "Add work item", then a form page opens with a single-line "Title" field, a multi-line "Description" field, a "Save" button and a "Back" link. "Back" returns to the project page without creating anything.
- **AC-020** (FR-013): Given a Viewer viewing "Project 1", then "Add work item" is not offered.
- **AC-021** (FR-014): Given the add form, when the user saves with an empty title, a 201-character title or a 10,001-character description, then the matching message from scenario 2 is shown and nothing is sent.
- **AC-022** (FR-015): Given the add form of "Project 1", when the user saves the title "My first item", then the project page of "Project 1" is shown without a confirmation message, and the work item exists in "Project 1" with the next number.
- **AC-023** (FR-015): Given the add form is open and the user's role has been lowered to Viewer, when they save, then "Work item creation failed" is shown and the title and description they entered are kept.
- **AC-024** (FR-016): Given "Project 1" has a work item titled "Fix login", when another work item titled "Fix login" is added, then both exist with different numbers.
- **AC-025** *Removed* (2026-12-19), along with FR-017.
- **AC-026** (FR-018): Given the user is a Viewer of one project, a Member of a second and an Admin of a third, when they view each, then the role returned is Viewer, Member and Admin respectively.
- **AC-027** (FR-003): Given a Member of "Project 1", when they add a work item whose description is a blank line, then "Line one", a blank line, "Line two" followed by spaces, then another blank line, then it is stored as "Line one", a blank line, "Line two", with the inner blank line kept.
- **AC-028** (FR-019): Given a Viewer of "Project 1", when they open the add form of "Project 1" by its address, then "You can't add work items to this project" is shown with a "Back" link to the project page, and no form is shown.
- **AC-029** (FR-020): Given a signed-in user who is not a member of "Project 1", when they open its add form by address, then "Project not found or no access" is shown with a "Back" link to the project list.

## Edge cases

- **Simultaneous additions:** two members save at the same moment. Each work item gets its own number (NFR-001, AC-005).
- **Rejected attempts:** an invalid or refused attempt does not use up a number (FR-007, AC-006).
- **Role lowered or membership removed while the form is open:** saving is refused and the failure message is shown (AC-023). The project page reflects the new role on the next visit.
- **Session ended while the form is open:** the user is sent to sign in (spec 005), not shown the failure message.
- **Title sent directly to the server with surrounding spaces:** trimmed before checking and storing (AC-009).
- **Description with surrounding spaces or blank lines:** trimmed before checking and storing; inner line breaks are kept (AC-010, AC-027). A blank description counts as no description (AC-011).
- **Duplicate titles:** allowed; the number tells the items apart (AC-024).

## Out of scope

- Listing the project's work items. This is a separate feature, planned next, and it is where numbers first appear (as `#12`).
- A confirmation message after a work item is added.
- Recording who created a work item and when.
- Viewing a single work item, editing it, deleting it, or moving it to another project.
- Formatted descriptions (for example Markdown).
- Status or workflow, assignee, type, priority, labels, due dates, comments and attachments.
- A project key or prefix for work item numbers (for example `HEAP-12`).

## Clarifications

- 2026-12-19: Where does the "Add work item" form live? → On its own page, with a "Back" link to the project page, like the project creation form. *(Recommendation accepted by the user.)*
- 2026-12-19: The project page lists no work items yet, so what does the user see after saving? → They return to the project page. Listing work items is a separate feature, planned next. *(Recommendation accepted by the user.)*
- 2026-12-19: Is "Add work item" hidden for Viewers? → Yes. To make that possible, viewing a project also tells the user their role in it (FR-018). *(Recommendation accepted by the user.)*
- 2026-12-19: How is the change to spec 008 recorded? → Spec 009 owns it (FR-018, AC-026). Spec 008 gets only a wording note pointing here and stays Approved. *(Recommendation accepted by the user.)*
- 2026-12-19: What is the maximum title length? → 200 characters after trimming. *(Recommendation accepted by the user.)*
- 2026-12-19: Is the description required? → No, it's optional. A blank description counts as none. *(Recommendation accepted by the user.)*
- 2026-12-19: What is the maximum description length? → 10,000 characters after trimming. *(Recommendation accepted by the user.)*
- 2026-12-19: What format is the description? → Plain text, with line breaks kept. *(Recommendation accepted by the user.)*
- 2026-12-19: Is the description trimmed? → Yes: leading and trailing spaces and blank lines are removed, and inner line breaks are kept. The limit applies to the trimmed text. *(Recommendation accepted by the user.)*
- 2026-12-19: Should a work item record who created it and when? → Neither. FR-012 and AC-018 are removed. *(User's choice; the recommendation was both.)*
- 2026-12-19: How is a work item number written? → `#12`. This feature never shows a number, so FR-017 and AC-025 are removed. The format applies to the features that will show numbers. *(Recommendation accepted by the user.)*
- 2026-12-19: Is a confirmation shown after saving? → No, "nothing for now". The user simply returns to the project page. *(User's choice; the recommendation was an auto-hiding notification.)*
- 2026-12-19: What does a Viewer see when opening the add form by address? → "You can't add work items to this project" with a "Back" link to the project page, and no form. *(Recommendation accepted by the user.)*
