---
description: "SDD step 4: break an approved design into ordered, implementation-ready tasks in task.md"
argument-hint: <ticket number, e.g. 123>
disable-model-invocation: true
---

Run the **task** step of the SDD workflow for feature: $ARGUMENTS

Follow "4. task" in CLAUDE.md and the constitution (`specs/constitution.md`).

1. Enter the feature's worktree ("Worktrees" in CLAUDE.md) and find its folder in `specs/` (ask if ambiguous). Read `spec.md` and `design.md`.
2. Gate: both must be `Status: Approved`. If not, stop and say which step is missing.
3. Write `task.md` with the header (`Status: Draft`, dates) and an ordered checklist using the format in CLAUDE.md (`T###`, Implements, Depends on, Done when).
   - Each task is a single focused change that leaves every quality gate green.
   - Each task includes the tests for its own code (Article 8.3). Never use a separate "write tests later" task.
   - Follow the usual order from CLAUDE.md: domain/EF/migration → application → endpoint with integration tests → frontend api → frontend UI.
   - Don't add design decisions that aren't in the design (Article 2.3). If the design is missing something, stop and propose the design change.
4. End the file with a coverage check: a table showing each AC and the task(s) that cover it. Every AC must be covered (Article 3.4).
5. Check `task.md` against the constitution, summarise the plan (task count and order), and ask the user to approve it. Only on their explicit yes set `Status: Approved` and suggest `/sdd-implement <number>` next.
