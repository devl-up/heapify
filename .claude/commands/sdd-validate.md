---
description: "SDD step 6: verify the implementation matches the spec and record evidence in validation.md"
argument-hint: <ticket number, e.g. 123>
disable-model-invocation: true
---

Run the **validate** step of the SDD workflow for feature: $ARGUMENTS

Follow "6. validate" in CLAUDE.md and the constitution (`specs/constitution.md`).

1. Enter the feature's worktree ("Worktrees" in CLAUDE.md) and find its folder in `specs/` (ask if ambiguous). Read `spec.md`, `design.md` and `task.md`.
2. Gate: every task in `task.md` must be ticked. If not, list the open tasks and stop. Then merge `origin/main` into the feature branch ("Worktrees" in CLAUDE.md); if that conflicts in anything but the specs index, show the user before resolving.
3. Run all quality gates for each side the feature touches (Article 9) and record the results.
4. For every AC in the spec, gather evidence (Article 7.2):
   - **Backend**: the integration test(s) that prove it, run and passing. Read each test to confirm it really asserts the AC, not just that it exists.
   - **Frontend**: run this worktree's app ("Running the app" under "Worktrees" in CLAUDE.md), then exercise the scenario in the built-in browser. Record the steps and what you observed.
5. Check traceability: every FR/NFR → at least one AC → task(s) → evidence. Also check the security rules for the new endpoints (Article 11): auth, antiforgery, permission level and membership filtering.
6. Write `validation.md` with the header (date, `Status: Pass` or `Fail`), the gate results, a table (FR | AC | task | evidence | result), and a list of gaps.
7. On **Pass**, set `task.md` to `Status: Done`. On **Fail**, don't patch the code here. For each gap, propose where it goes back to (Article 7.3): a new task for a defect, or specify/clarify for a spec gap.
8. Report the verdict and the gaps to the user.
