# Design 004: Sign out

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the existing implementation; no code change was needed during the catch-up, only tests.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

`SignInManager.SignOutAsync` clears the application cookie. The endpoint inherits the `api` group's authorization requirement and antiforgery filter, so FR-002 and FR-003 need no extra code.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001 | API |
| FR-002 | API (group `RequireAuthorization`) |
| FR-003 | Spec 001 filter |
| FR-004, FR-005, FR-006 | Frontend |

## Domain and data

None.

## Application

None.

## API

`POST /api/v1/auth/logout` (`LogoutEndpoint`)
- No `AllowAnonymous`: unauthenticated → `401`. Antiforgery required.
- `SignInManager.SignOutAsync()` expires the auth cookie → `200 OK`.

## Frontend

- `_authenticated.tsx` header: the `Logout` button is bound to `logoutMutation`. Its label is `"Logging out..."` and it is `disabled` while `isPending`.
- `authApi.logout` posts, then calls `antiforgery()`. `onSuccess` sets the `me` query data to `null` and navigates to `/login`.
- Protected pages redirect afterwards through `_authenticated.beforeLoad` (spec 005).

## Decisions and constraints

- **Cookie-only sign-out:** there is no server-side session store, so other browsers stay signed in until their cookie expires (out of scope).
- **No new dependencies.**

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001 | `LogoutTests.Post_Logout_ReturnsOk_WhenAuthenticated` (then `GET /auth/me` → 401) |
| AC-002 | `LogoutTests.Post_Logout_ReturnsUnauthorized_WhenNotAuthenticated` |
| AC-003 | `LogoutTests.Post_Logout_ReturnsBadRequest_WhenAntiforgeryTokenMissing` (then `GET /auth/me` → 200) |
| AC-004, AC-005 | Manual in the browser |
| AC-006 | Code review of the button binding. The pending state lasts only as long as one local request, too short to observe reliably. |

## Open questions

None.
