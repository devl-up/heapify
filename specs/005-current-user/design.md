# Design 005: Current user and protected pages

- **Status:** Approved
- **Based on:** spec.md (Approved, 2026-12-19)
- **Origin:** Retroactive. Describes the existing implementation; no code change was needed during the catch-up, only a test.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Approach

A small "who am I" endpoint backs a cached `me` query in the SPA. A pathless `_authenticated` layout guards every protected route. A global axios response interceptor handles sessions that end mid-use.

## Requirement coverage

| Requirement | Design section |
| --- | --- |
| FR-001, FR-002 | API |
| FR-003 | Frontend: start page |
| FR-004, FR-005 | Frontend: `_authenticated` layout |
| FR-006 | Frontend: unauthenticated handler |

## Domain and data

None. Reads the Identity user.

## Application

None. Uses `UserManager` and the `ClaimsPrincipal.GetUserId()` extension in Presentation.

## API

`GET /api/v1/auth/me` (`MeEndpoint`)
- Requires authentication (group default).
- Reads `NameIdentifier` from the cookie principal and loads the user with `UserManager.FindByIdAsync`. No id, or no user → `401`. Otherwise `200 { name: user.UserName }`.

## Frontend

- **Query:** `meOptions()` (`api/auth/queries.ts`), key `["auth","me"]`, `staleTime` 5 minutes.
- **Start page** (`routes/index.tsx`): shows "Authenticating..." while pending; on error or no data `<Navigate to="/login">`, else `<Navigate to="/projects">`.
- **Layout** (`routes/_authenticated.tsx`): `beforeLoad` runs `queryClient.query(meOptions)` and throws `redirect({ to: "/login" })` on failure. The header shows a `ButtonLink` with the user's name (to `/`), the project breadcrumb (spec 008) and Logout (spec 004).
- **Unauthenticated handler** (`api-client.ts` + `main.tsx`): on any 401 except `/auth/login`, or any failed `/auth/me`, `setOnUnauthenticated` clears `me` and navigates to `/login`, unless already there.

## Decisions and constraints

- **5-minute cache for `me`:** a deleted account can still see its name for up to 5 minutes, but every API call is still checked by the server.
- **No new dependencies.**

## Test strategy

| AC | Proof |
| --- | --- |
| AC-001 | `GetMeTests.Get_Me_ReturnsUserInfo_WhenAuthenticated` |
| AC-002 | `GetMeTests.Get_Me_ReturnsUnauthorized_WhenNotAuthenticated` |
| AC-003 | `GetMeTests.Get_Me_ReturnsUnauthorized_WhenUserDeleted` |
| AC-004 … AC-008 | Manual in the browser |

## Open questions

None.
