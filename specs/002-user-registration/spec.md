# Spec 002: User registration

- **Status:** Approved
- **Origin:** Retroactive. Documents behaviour built before SDD was adopted; gaps closed during the 2026-12-19 catch-up.
- **Created:** 2026-12-19
- **Last updated:** 2026-12-19

## Summary

New visitors need an account before they can use Heapify. Registration creates an account from a username, an email address and a password. The visitor then signs in separately (spec 003).

## Actors and permissions

- **Any visitor** may register. Being signed in is not required.
- No project role is involved.

## User scenarios

1. **Main flow:** the visitor opens the registration page and enters a username, email address and password. They submit, the account is created, and they are taken to the sign-in page. They are not signed in automatically.
2. **Form check:** the visitor submits with an empty username, a malformed email address or a password shorter than 8 characters. The problem is flagged next to the field and nothing is sent. After the first submit, fields are re-checked as the visitor types.
3. **Refused:** the account cannot be created, for example because the username is taken. The visitor stays on the page and sees "Registration failed" followed by the reasons.
4. **Navigation:** the registration page links to the sign-in page, and the sign-in page links back to it.

## Requirements

- **FR-001:** A visitor can create an account with a username, an email address and a password.
- **FR-002:** The username is required and must be unique, ignoring case. It is at most 256 characters long and may contain only letters (a–z, A–Z), digits and the characters `- . _ @ +`.
- **FR-003:** The password must be at least 8 characters long. Nothing else is required: digits, upper case and symbols are all optional.
- **FR-004:** The email address is required, must be well formed, must be unique ignoring case, and is at most 256 characters long. These rules are enforced by the server, not only by the form.
- **FR-005:** The password is never stored or retrievable in readable form.
- **FR-006:** Registering does not sign the visitor in. After success, they are taken to the sign-in page.
- **FR-007:** When registration is refused, no account is created and the visitor is told why, one reason per problem. A reason about the email address is always the same generic message ("This email address can't be used."), so registration can't be used to find out whether an address is already registered.
- **FR-008:** Registration is a data-changing action and requires a valid protection token (spec 001).
- **FR-009:** Before sending, the form checks that the username is not empty, the email address is well formed and the password has at least 8 characters. Problems are shown next to the field: "Invalid username", "Invalid email address", "Password must be at least 8 characters long". The browser may flag an obviously malformed address (no `@`) with its own message first.

## Acceptance criteria

- **AC-001** (FR-001, FR-005): Given a new username and email address and a valid password, when the visitor registers, then the account exists and the stored password matches the one entered.
- **AC-002** (FR-002): Given an account named `test` exists, when a visitor registers as `TEST`, then the request is rejected as invalid with a username reason, and no account is created.
- **AC-003** (FR-002): Given a username containing a space, or an empty username, when the visitor registers, then the request is rejected as invalid with a username reason.
- **AC-004** (FR-003): Given an empty or 7-character password, when the visitor registers, then the request is rejected as invalid with a password reason.
- **AC-005** (FR-003): Given the password `abcdefgh` (8 lower-case letters), when the visitor registers, then the account is created.
- **AC-006** (FR-001, FR-004): Given a request with the username, email address or password missing, when the visitor registers, then the request is rejected as invalid.
- **AC-007** (FR-008): Given an altered protection token, when the visitor registers, then the request is rejected and no account is created.
- **AC-008** (FR-006): Given the registration page, when registration succeeds, then the visitor sees the sign-in page and is not signed in.
- **AC-009** (FR-007): Given the registration page, when the username and email address are both taken, then "Registration failed" is shown with "Username '…' is already taken." and "This email address can't be used.", and the visitor stays on the page.
- **AC-010** (FR-009): Given the registration page, when the visitor submits an empty username, the email address `a@b` and the password `short`, then each field shows its message and nothing is sent.
- **AC-011** (FR-004): Given an email address that is empty or not well formed (`not-an-email`), when the visitor registers, then the request is rejected as invalid with an email reason.
- **AC-012** (FR-004, FR-007): Given an account with `test@heapify.dev` exists, when a visitor registers with `TEST@HEAPIFY.DEV`, then the request is rejected as invalid with exactly the reason "This email address can't be used.".
- **AC-013** (FR-002): Given a 257-character username, when the visitor registers, then the request is rejected as invalid.

## Edge cases

- **Surrounding spaces in the username:** these count as invalid characters, so the request is rejected.
- **Registering while signed in:** this is allowed. The new account is created and the current session is unchanged.
- **Accounts that shared an email address before the catch-up:** this is no longer possible for new accounts. Existing duplicates, if any, are not cleaned up by this feature.

## Out of scope

- Email confirmation, password reset, and changing a username or email address.

## Clarifications

- 2026-12-19: Must email addresses be unique and well formed when checked on the server? → Yes: unique (ignoring case) and well formed. *(Recommendation accepted by the user.)*
- 2026-12-19: Should a refused registration say why? → Yes, one reason per problem; any email reason is generic so registered addresses aren't revealed. *(Recommendation accepted by the user.)*
