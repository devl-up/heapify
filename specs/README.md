# Specs index

All features and their SDD status. The rules are in [constitution.md](constitution.md); the workflow is described in `CLAUDE.md`. Add a row at the end when `/sdd-specify` creates a feature, and update the statuses at each gate.

The number is the feature's issue/ticket number. Each feature is built in its own worktree, so this index shows a feature only once its branch is merged; `git worktree list` shows the ones in progress. Git merges this file with `merge=union` (see `.gitattributes`), so rows added in parallel are both kept.

Features 001–009 were numbered in sequence, before ticket numbers were used. Features 001–008 are **retroactive**: they document behaviour that existed before SDD was adopted, one feature per existing endpoint. The gaps they found were closed during the 2026-12-19 catch-up. In their task lists, *pre-SDD* tasks mark the original work.

| # | Feature | Spec | Design | Tasks | Validation | Endpoint |
| --- | --- | --- | --- | --- | --- | --- |
| 001 | [Request forgery protection](001-request-forgery-protection/spec.md) | Approved | Approved | Done | Pass | `GET /api/v1/auth/antiforgery` |
| 002 | [User registration](002-user-registration/spec.md) | Approved | Approved | Done | Pass | `POST /api/v1/auth/register` |
| 003 | [Sign in](003-sign-in/spec.md) | Approved | Approved | Done | Pass | `POST /api/v1/auth/login` |
| 004 | [Sign out](004-sign-out/spec.md) | Approved | Approved | Done | Pass | `POST /api/v1/auth/logout` |
| 005 | [Current user and protected pages](005-current-user/spec.md) | Approved | Approved | Done | Pass | `GET /api/v1/auth/me` |
| 006 | [Create a project](006-create-project/spec.md) | Approved | Approved | Done | Pass | `POST /api/v1/projects` |
| 007 | [List my projects](007-list-projects/spec.md) | Approved | Approved | Done | Pass | `GET /api/v1/projects` |
| 008 | [View a project](008-view-project/spec.md) | Approved | Approved | Done | Pass | `GET /api/v1/projects/{id}` |
| 009 | [Create a work item](009-create-work-item/spec.md) | Approved | Approved | Done | Pass | `POST /api/v1/projects/{projectId}/work-items` |
| 10 | [List a project's work items](10-list-work-items/spec.md) | Approved | Approved | Done | Pass | `GET /api/v1/projects/{projectId}/work-items` |
| 11 | [Edit a project](11-edit-project/spec.md) | Approved | Approved | Done | Pass | `PUT /api/v1/projects/{id}` |
| 12 | [Delete a project](12-delete-project/spec.md) | Approved | Approved | Done | Pass | `DELETE /api/v1/projects/{id}` |
