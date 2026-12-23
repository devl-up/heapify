# Spec 12: Delete a project

- **Status:** Approved
- **Created:** 2026-12-23
- **Last updated:** 2026-12-23

## Summary

Projects can be created (spec 006) and edited (spec 11), but never removed: a project created by mistake, a test project or one whose work is over stays in every member's project list (spec 007) forever. This feature lets a project's Admins delete it from the project page. Once deleted, the project and everything it holds disappear for all of its members. Admins benefit because they can keep their team's project list relevant; every member benefits from a list without dead projects.

## Actors and permissions

| Operation | Admin | Member | Viewer | Not a member |
| --- | --- | --- | --- | --- |
| Delete a project | yes | refused | refused | refused |
| Be offered the "Delete project" action | yes | no | no | refused (spec 008) |

Deleting a project removes it for every member, which is a decision about the whole project, so only Admins may make it (as the ticket asks: "as a project admin"). Members may edit a project (spec 11) but not delete it.

## User scenarios

1. **Main flow:** an Admin opens a project (spec 008) and chooses "Delete project". A confirmation dialog names the project, warns that its work items will be deleted too and that this cannot be undone, and offers "Delete" and "Cancel". They choose "Delete". The project is deleted and the Admin is taken to the project list, where the project no longer appears. No confirmation message is shown.
2. **Cancel:** the Admin chooses "Delete project" and then "Cancel" in the dialog. Nothing is deleted and they stay on the project page.
3. **Failure:** the project cannot be deleted, for example because the Admin's role was lowered while the page was open. The project is not deleted, the user stays on the project page and the dialog shows "Project deletion failed".
4. **Member or Viewer:** a Member or a Viewer opens the project. "Delete project" is not offered.
5. **No access:** a user who is not a member tries to delete a project, or the project does not exist. They are refused, and the response does not reveal whether the project exists.
6. **Other members afterwards:** another member had the project open, or opens it later by its address. They see "Project not found or no access" (spec 008 FR-007), and the project is gone from their project list.

## Requirements

- **FR-001:** An Admin of a project can delete it.
- **FR-002:** Deleting a project also deletes everything that belongs to it: its work items and its memberships. Nothing of the project remains visible to anyone afterwards. The deletion is permanent: a deleted project cannot be restored.
- **FR-003:** After deletion, the project no longer appears in any member's project list, and viewing it, listing its work items, adding a work item to it or editing it is refused exactly as for a project that does not exist (spec 008 FR-003).
- **FR-004:** Deleting a project does not affect any other project, its members or its work items, nor the user accounts of the deleted project's members.
- **FR-005:** A Member or a Viewer of the project is refused for lack of permission, and the project is left unchanged.
- **FR-006:** A signed-in user who is not a member of the project is refused for lack of permission. A project that does not exist (including one already deleted) is refused in exactly the same way, so the response never shows whether a project exists (as spec 008 FR-003).
- **FR-007:** A project identifier that is not well formed is treated as not found (as spec 008 FR-004).
- **FR-008:** Deleting a project requires a signed-in user and a valid protection token (spec 001).
- **FR-009:** The project page offers a "Delete project" action to Admins only, never to Members or Viewers.
- **FR-010:** Choosing "Delete project" opens a confirmation dialog before anything is deleted. It names the project, states that its work items will be deleted too and that this cannot be undone, and offers "Delete" and "Cancel". "Cancel" closes the dialog, leaves the project unchanged and keeps the user on the project page.
- **FR-011:** After a successful deletion the user is taken to the project list, which no longer shows the project, and no confirmation message is shown. On failure the project is not deleted, the user stays on the project page and the dialog shows "Project deletion failed".

## Acceptance criteria

- **AC-001** (FR-001, FR-002): Given the user is an Admin of "Project 1", which has members and work items, when they delete it, then "Project 1", its work items and its memberships no longer exist.
- **AC-002** (FR-003): Given "Project 1" has been deleted, when any of its former members views it, lists its work items, adds a work item to it or edits it, then they are refused exactly as for a project that does not exist.
- **AC-003** (FR-003): Given "Project 1" has been deleted, when one of its former members lists their projects, then "Project 1" is not in the list and the total no longer counts it.
- **AC-004** (FR-004): Given projects "Project 1" and "Project 2" with work items and shared members, when an Admin deletes "Project 1", then "Project 2", its members and its work items are unchanged, and the members' accounts still exist.
- **AC-005** (FR-005): Given the user is a Member of "Project 1", when they delete it, then they are refused for lack of permission and the project still exists.
- **AC-006** (FR-005): Given the user is a Viewer of "Project 1", when they delete it, then they are refused for lack of permission and the project still exists.
- **AC-007** (FR-006): Given "Project 1" exists and the user is not a member, when they delete it, then they are refused for lack of permission and the project still exists.
- **AC-008** (FR-006): Given no project exists with a given identifier, when the user deletes it, then they are refused exactly as in AC-007.
- **AC-009** (FR-006): Given an Admin deleted "Project 1", when they (or another Admin) delete it again, then they are refused exactly as in AC-007.
- **AC-010** (FR-007): Given the project identifier `not-an-id`, when the user deletes it, then it is reported as not found.
- **AC-011** (FR-008): Given a visitor who is not signed in, when they delete any project, then the request is rejected as not signed in and nothing is deleted.
- **AC-012** (FR-008): Given a signed-in Admin of "Project 1" who sends no protection token, when they delete it, then the request is rejected as invalid and the project still exists.
- **AC-013** (FR-009): Given an Admin viewing "Project 1", then "Delete project" is offered; given a Member or a Viewer viewing it, then "Delete project" is not offered.
- **AC-014** (FR-010): Given an Admin viewing "Project 1", when they choose "Delete project", then a dialog names "Project 1", says its work items will be deleted and that this cannot be undone, and offers "Delete" and "Cancel"; when they choose "Cancel", then they stay on the project page and the project still exists.
- **AC-015** (FR-011): Given an Admin viewing "Project 1", when they choose "Delete project" and then "Delete", then the project list is shown without "Project 1" and no confirmation message.
- **AC-016** (FR-011): Given an Admin viewing "Project 1" whose role has since been lowered to Member, when they choose "Delete project" and then "Delete", then "Project deletion failed" is shown, they stay on the project page and the project still exists.

## Edge cases

- **Role lowered or membership removed while the page is open:** deleting is refused and "Project deletion failed" is shown (AC-016).
- **Session ended while the page is open:** the user is sent to sign in (spec 005), not shown the failure message.
- **Two Admins delete at the same time:** the first deletion succeeds; the second is refused as for a project that does not exist (AC-009), and its Admin sees "Project deletion failed".
- **Another member is on the project page, or on its edit or add-work-item form, when it is deleted:** their next action or visit is refused and shows "Project not found or no access" or the form's failure message (specs 008, 009, 11).
- **The only Admin deletes the project:** allowed; there is no rule requiring a project to keep an Admin once it is deleted.
- **Project with no work items:** deleted like any other.

## Out of scope

- Restoring a deleted project: deletion is permanent (FR-002).
- Confirming by typing the project's name.
- A confirmation message after deleting.
- Deleting several projects at once, or deleting from the project list.
- Archiving a project (hiding it without deleting it).
- Leaving a project, or managing members and their roles.
- Deleting individual work items.
- Notifying the other members that a project was deleted.
- A history or audit trail of deleted projects.

## Clarifications

- 2026-12-23: Who may delete a project; may Members, who may edit it (spec 11)? → Admins only; Members and Viewers are refused and not offered the action. *(Recommendation accepted by the user.)*
- 2026-12-23: Is deleting permanent, or can a deleted project be restored? → Permanent; restoring is out of scope. *(Recommendation accepted by the user.)*
- 2026-12-23: How is the deletion confirmed? → A dialog that names the project, warns about its work items and irreversibility, and offers "Delete" and "Cancel"; no typing of the name. *(Recommendation accepted by the user.)*
- 2026-12-23: Which messages are shown? → No message after success; on failure, "Project deletion failed" in the dialog. *(Recommendation accepted by the user.)*
