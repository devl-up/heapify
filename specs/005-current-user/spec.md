# Spec 005: Current user and protected pages

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; test gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

The app needs to know who is signed in to decide where to send the visitor and to show their name. Every page except sign-in and registration is for signed-in users only. When a session ends, the user is sent back to sign in.

## Actors and permissions

- **Signed-in users** may retrieve their own identity.
- **Visitors who are not signed in** are rejected and are sent to the sign-in page by the app.
- No project role is involved.

## User scenarios

1. **Start page, signed in:** the visitor opens the app's root address. "Authenticating..." is shown while the app checks, and then the user lands on their project list.
2. **Start page, not signed in:** the same check sends the visitor to the sign-in page.
3. **Protected page, not signed in:** the visitor opens a protected page (for example the project list) by address and is sent to the sign-in page.
4. **Header:** on every protected page, the header shows the user's name, which links to the start page, and a "Logout" control (spec 004).
5. **Session ends mid-use:** a request is rejected because the session is no longer valid. The app forgets the user and shows the sign-in page.

## Requirements

- **FR-001:** A signed-in user can retrieve their own identity. Today this is their name: the username chosen at registration.
- **FR-002:** If the visitor is not signed in, or their account no longer exists, the request is rejected as not signed in.
- **FR-003:** The start page sends signed-in users to their project list and everyone else to the sign-in page. It shows "Authenticating..." while checking.
- **FR-004:** Every page except sign-in and registration requires a signed-in user. Visitors who are not signed in are sent to the sign-in page.
- **FR-005:** Protected pages show a header with the user's name (linking to the start page) and the sign-out control.
- **FR-006:** When a request is rejected as not signed in, or retrieving the current user fails, the app forgets the user and shows the sign-in page, unless it is already shown. A rejected sign-in attempt is the exception (spec 003 FR-009).

## Acceptance criteria

- **AC-001** (FR-001): Given a signed-in user registered as `test`, when they retrieve their identity, then the name `test` is returned.
- **AC-002** (FR-002): Given a visitor who is not signed in, when they retrieve their identity, then the request is rejected as not signed in.
- **AC-003** (FR-002): Given a signed-in user whose account has been deleted, when they retrieve their identity, then the request is rejected as not signed in.
- **AC-004** (FR-003): Given a user who has just signed in, when the app opens the start page, then they land on their project list.
- **AC-005** (FR-003): Given a visitor who is not signed in, when they open the root address, then they land on the sign-in page.
- **AC-006** (FR-004): Given a visitor who is not signed in, when they open the project list by address, then they land on the sign-in page.
- **AC-007** (FR-005): Given a signed-in user on a protected page, when the page is shown, then the header shows their name, linking to the start page, and a "Logout" control.
- **AC-008** (FR-006): Given a signed-in user whose session was ended elsewhere (for example signed out in another tab), when they navigate within the app, then they are taken to the sign-in page.

## Edge cases

- **Account deleted while signed in:** the next identity check is rejected (AC-003), and the user is sent to sign in.
- **Being on the sign-in page already:** the app does not redirect again (no loop).

## Out of scope

- Profile details beyond the name (email address, avatar) and editing them.

## Clarifications

_None needed._
