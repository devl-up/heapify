# Spec 001: Request forgery protection

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

A malicious site must not be able to make a user's browser change data in Heapify on their behalf. Every action that changes data must prove it was sent by Heapify's own pages, using a protection token that only those pages can read.

## Actors and permissions

- **Any visitor**, signed in or not, may obtain a protection token.
- No project role is involved.

## User scenarios

1. **App start:** before the first page is shown, the app obtains a protection token for the visitor.
2. **Changing data:** a visitor performs an action that changes data (register, sign in, sign out, create a project). The app sends the token along and the action is accepted.
3. **Identity change:** after signing in or out, the visitor's previous token no longer matches who they are. The app obtains a new one straight away.
4. **Forged request:** another site makes the visitor's browser submit a change. The request has no valid token, so it is rejected as an invalid request and nothing changes.

## Requirements

- **FR-001:** Any visitor, signed in or not, can obtain a protection token.
- **FR-002:** The token is readable by Heapify's own pages, so they can send it back. The browser never sends it along with requests that start from another site.
- **FR-003:** Every request that changes data must carry a valid token issued to the same visitor. Otherwise it is rejected as an invalid request and nothing changes.
- **FR-004:** Requests that only read data do not need a token.
- **FR-005:** A token is tied to the visitor's identity. After signing in or signing out, a token obtained before the change is no longer valid, and the app obtains a new one.
- **FR-006:** The app obtains a token before it shows its first page.
- **NFR-001:** The token is only ever transmitted over a secure (encrypted) connection.

## Acceptance criteria

- **AC-001** (FR-001): Given a visitor who is not signed in, when they ask for a protection token, then they receive one.
- **AC-002** (FR-003): Given a signed-in user who sends no token, when they try to create a project, then the request is rejected as invalid and no project is created.
- **AC-003** (FR-003): Given a visitor who sends a token that was altered, when they try to register, then the request is rejected as invalid and no account is created.
- **AC-004** (FR-004): Given a signed-in user who sends no token, when they list their projects, then the list is returned.
- **AC-005** (FR-005): Given a visitor who obtained a token while signed out, when they sign in and then try to create a project with that old token, then the request is rejected as invalid.
- **AC-006** (FR-005): Given a visitor who just signed in through the app, when they create a project, then it succeeds, because the app fetched a new token after signing in.
- **AC-007** (FR-002, NFR-001): Given a token has been issued, when its delivery is inspected, then it is readable by page scripts, restricted to secure connections, and never sent with requests from other sites.
- **AC-008** (FR-006): Given a visitor opens the app, when the first page appears, then a protection token was already obtained.

## Edge cases

- Signing in and registering change data, so they also need a token, obtained while still signed out.
- A visitor who is not signed in and calls a protected action is rejected as not signed in. The token check is not reached.
- The token does not survive a browser restart, but the sign-in session can (spec 003). The app fetches a new token on every start, so this causes no failure.

## Out of scope

- Protection for anything other than data-changing requests (for example clickjacking).

## Clarifications

- 2026-12-19: How should a missing or invalid token be reported? It used to surface as a server error. → Report it as an invalid request (bad request). *(Recommendation accepted by the user.)*
