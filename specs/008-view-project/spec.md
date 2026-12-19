# Spec 008: View a project

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19
- **Extended by:** [spec 009](../009-create-work-item/spec.md) FR-018: viewing a project also tells the user their own role in it.

## Summary

A project member can open a project to see its details. Today the details are only its identity and name. The project page is the entry point for future project content.

## Actors and permissions

| Operation | Admin | Member | Viewer | Not a member |
| --- | --- | --- | --- | --- |
| View a project | yes | yes | yes | refused |

## User scenarios

1. **Main flow:** the user opens a project from the project list (spec 007). The header shows the project's name after the user's name, as a breadcrumb that links back to the project. The page body is currently empty.
2. **No access:** the user opens, by address, a project they are not a member of, or one that does not exist. The page shows "Project not found or no access" and a "Back" link to the project list.

## Requirements

- **FR-001:** A member of a project, with any role, can view its identifier and name.
- **FR-002:** A signed-in user who is not a member of the project is refused for lack of permission.
- **FR-003:** A project that does not exist is refused exactly like one the user is not a member of, so the response never reveals whether a project exists.
- **FR-004:** An identifier that is not well formed is treated as not found.
- **FR-005:** Viewing a project requires a signed-in user.
- **FR-006:** While a project is open, the header shows its name as a breadcrumb after the user's name, linking to the project page.
- **FR-007:** When a project can't be shown (refused or not found), the page says "Project not found or no access" and offers a "Back" link to the project list.

## Acceptance criteria

- **AC-001** (FR-001): Given the user is a Viewer of "Project 1", when they view it, then its identifier and name are returned.
- **AC-002** (FR-001): Given the user is a Member of one project and an Admin of another, when they view each, then both are returned.
- **AC-003** (FR-002): Given "Project 1" exists and the user is not a member, when they view it, then they are refused for lack of permission.
- **AC-004** (FR-003): Given no project exists with a given identifier, when the user views it, then they are refused exactly as in AC-003.
- **AC-005** (FR-004): Given the identifier `not-an-id`, when the user views it, then it is reported as not found.
- **AC-006** (FR-005): Given a visitor who is not signed in, when they view any project, then the request is rejected as not signed in.
- **AC-007** (FR-006): Given the project list, when the user opens "Project B", then the header reads "<user name> / Project B" and the project name links to the project page.
- **AC-008** (FR-007): Given a signed-in user, when they open by address a project that doesn't exist or that they can't access, then "Project not found or no access" is shown with a "Back" link to the project list.

## Edge cases

- **Membership removed while the page is open:** the next visit to the project is refused (FR-002) and shows the message from FR-007.
- **Session ended while on the page:** the user is sent to sign in (spec 005 FR-006), not shown the no-access message.

## Out of scope

- Project content (items, members, settings), editing and deleting.

## Clarifications

- 2026-12-19: What should the user see when a project can't be shown? It used to be a generic error. → "Project not found or no access" with a link back to the project list. *(Recommendation accepted by the user.)*
