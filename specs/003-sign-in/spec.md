# Spec 003: Sign in

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

A registered user signs in with their email address and password and gets a session. The session lets them use Heapify for up to 7 days without signing in again. Repeated wrong passwords lock the account for a short time to slow down guessing.

## Actors and permissions

- **Any visitor** with an account may sign in.
- No project role is involved.

## User scenarios

1. **Main flow:** the user opens the sign-in page and enters their email address and password. They are signed in and taken to their project list.
2. **Wrong credentials:** the email address is unknown or the password is wrong. The user stays on the page and sees "Login failed", with no hint about which of the two was wrong.
3. **Form check:** a malformed email address or a password shorter than 8 characters is flagged next to the field before anything is sent.
4. **Returning user:** within 7 days of their last activity, the user reopens Heapify, even after restarting the browser, and is still signed in.
5. **Locked out:** after 5 wrong passwords in a row, sign-in is refused for 5 minutes, even with the right password. The user sees the same "Login failed".

## Requirements

- **FR-001:** A user signs in with their email address and password.
- **FR-002:** The email address is matched ignoring case.
- **FR-003:** An unknown email address and a wrong password produce the same rejection. The response does not reveal which was wrong.
- **FR-004:** A session lasts 7 days and is extended by activity. It survives browser restarts.
- **FR-005:** The session credential cannot be read by page scripts, is only sent over secure connections, and is never sent with requests that start from another site.
- **FR-006:** After signing in, the app obtains a new protection token (spec 001 FR-005), refreshes what it knows about the current user (spec 005) and takes the user to the start page, which leads to their project list.
- **FR-007:** Signing in is a data-changing action and requires a valid protection token (spec 001).
- **FR-008:** Before sending, the form checks that the email address is well formed and the password has at least 8 characters. It shows "Invalid email address" or "Password must be at least 8 characters long" next to the field. The browser may flag an address without `@` with its own message first.
- **FR-009:** A rejected sign-in shows "Login failed" on the form. It is not treated as an expired session (spec 005 FR-006).
- **FR-010:** After 5 consecutive wrong passwords, the account is locked for 5 minutes. While locked, every attempt is rejected exactly like wrong credentials. A successful sign-in resets the count.

## Acceptance criteria

- **AC-001** (FR-001, FR-005): Given a registered user, when they sign in with the correct email address and password, then a session is created whose credential is hidden from page scripts, sent over secure connections only and never sent cross-site.
- **AC-002** (FR-002): Given a user registered as `test@heapify.dev`, when they sign in as `TEST@HEAPIFY.DEV` with the correct password, then they are signed in.
- **AC-003** (FR-003): Given an unknown email address, when someone tries to sign in, then the request is rejected as not signed in.
- **AC-004** (FR-003): Given a registered user, when they sign in with a wrong password, then the request is rejected in exactly the same way as AC-003.
- **AC-005** (FR-004): Given a successful sign-in, when the session is inspected, then it is persistent (survives a browser restart), expires 7 days later, and is configured to be extended by activity.
- **AC-006** (FR-007): Given no protection token, when a user tries to sign in, then the request is rejected as invalid and no session is created.
- **AC-007** (FR-006): Given the sign-in page, when sign-in succeeds, then a new protection token is obtained and the user's project list is shown with their name in the header.
- **AC-008** (FR-009): Given the sign-in page, when the user submits wrong credentials, then "Login failed" is shown and they stay on the page.
- **AC-009** (FR-008): Given the sign-in page, when the user submits `a@b` and `short`, then both fields show their messages and nothing is sent.
- **AC-010** (FR-001): Given a request without an email address or password, when it is sent, then it is rejected as invalid.
- **AC-011** (FR-010): Given a user who has entered a wrong password 5 times in a row, when they sign in with the correct password, then they are rejected as in AC-003.
- **AC-012** (FR-010): Given a user who has entered a wrong password 4 times in a row, when they sign in with the correct password, then they are signed in.

## Edge cases

- **Signing in while already signed in:** the new session replaces the old one.
- **Missing fields in the request:** rejected as invalid (AC-010).
- **Unknown email addresses** don't count towards any lockout (no account to lock).
- **Accounts that shared an email address before the catch-up** (see spec 002) would still fail to sign in with that address. New accounts can no longer share one.

## Out of scope

- Signing in with a username, external identity providers, two-factor authentication, "remember me" choices, and telling the user that the account is locked.

## Clarifications

- 2026-12-19: Should repeated failed attempts lock the account? → Yes: 5 consecutive failures lock it for 5 minutes, answered like wrong credentials so lockout reveals nothing. *(Recommendation accepted by the user; thresholds are the ASP.NET Identity defaults.)*
