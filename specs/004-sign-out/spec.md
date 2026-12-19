# Spec 004: Sign out

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; test gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

A signed-in user can end their session, so the browser no longer has access to their account.

## Actors and permissions

- **Signed-in users** may sign out.
- No project role is involved.

## User scenarios

1. **Main flow:** the user presses "Logout" in the header. The button shows "Logging out..." and is disabled until done. The session ends and the user is taken to the sign-in page.
2. **After signing out:** opening any page that needs a signed-in user leads back to the sign-in page.

## Requirements

- **FR-001:** A signed-in user can end their session in the current browser.
- **FR-002:** Signing out requires being signed in. Otherwise the request is rejected as not signed in.
- **FR-003:** Signing out is a data-changing action and requires a valid protection token (spec 001).
- **FR-004:** After signing out, the app obtains a new protection token (spec 001 FR-005), forgets the current user and shows the sign-in page.
- **FR-005:** While sign-out is in progress, the control reads "Logging out..." and cannot be pressed again.
- **FR-006:** After signing out, pages that need a signed-in user send the visitor to the sign-in page.

## Acceptance criteria

- **AC-001** (FR-001): Given a signed-in user, when they sign out, then their session ends, and a following request for the current user is rejected as not signed in.
- **AC-002** (FR-002): Given a visitor who is not signed in, when they try to sign out, then the request is rejected as not signed in.
- **AC-003** (FR-003): Given a signed-in user who sends no protection token, when they try to sign out, then the request is rejected as invalid and the session stays active.
- **AC-004** (FR-004): Given a signed-in user in the app, when they press "Logout", then a new protection token is obtained and the sign-in page is shown.
- **AC-005** (FR-006): Given a user who just signed out, when they open their project list by address, then they are sent to the sign-in page.
- **AC-006** (FR-005): Given sign-out is in progress, when the header is shown, then the button reads "Logging out..." and is disabled.

## Edge cases

- **Session already expired when pressing "Logout":** the request is rejected as not signed in, and the app sends the user to the sign-in page anyway (spec 005 FR-006).
- **Signed in in several tabs:** signing out in one tab ends the session for all tabs of that browser. The others are sent to sign in on their next request (spec 005 AC-008).

## Out of scope

- Signing out other browsers or devices, and server-side revocation of all sessions.

## Clarifications

_None needed._
