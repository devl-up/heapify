---
description: "SDD step 5: implement tasks from an approved task.md, code and tests together"
argument-hint: <ticket number> [T### | T###-T### | all]
disable-model-invocation: true
---

Run the **implement** step of the SDD workflow for: $ARGUMENTS

Follow "5. implement" in CLAUDE.md and the constitution (`specs/constitution.md`).

1. Enter the feature's worktree ("Worktrees" in CLAUDE.md) and find its folder in `specs/` (ask if ambiguous). Read `spec.md`, `design.md` and `task.md`.
2. Gate: all three must be `Status: Approved` (Article 1.1). If not, stop and say what's missing.
3. Choose the tasks: the ones named (a single `T###`, a range, or `all`). With no task given, take the next unticked task whose dependencies are all ticked. Never start a task whose dependencies aren't done.
4. For each task, in order:
   1. Implement exactly what the task and its design sections describe, following the conventions in CLAUDE.md. Nothing extra (Article 6.3). Note anything else worth doing as a proposal in your report.
   2. Write the task's tests in the same change (Article 8). For endpoints, cover success, 400, 401 and 403 as applicable.
   3. Run the quality gates for each side touched (Article 9): `dotnet build` and `dotnet test` in `backend/`; `npm run build`, `npm run lint` and `npm run fmt:check` in `frontend/`. Fix the code until they pass, never by weakening the gates.
   4. Tick the task's checkbox in `task.md` and update its last-updated date.
5. If the spec or design turns out to be wrong or incomplete, stop at once. Don't improvise. Explain the problem and propose the change to the earlier artifact (Articles 2.4 and 6.4).
6. Report per task: what changed, which tests were added, and the gate results. Then say what's next: the next task, or `/sdd-validate <number>` when all tasks are ticked.
