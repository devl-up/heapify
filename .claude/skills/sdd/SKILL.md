---
name: sdd
description: "Run the whole SDD workflow for a feature, chaining specify → clarify → plan → task → implement → validate. Resumes at the first unfinished step and moves on by itself when the next step's gate is met; human approvals are unchanged."
argument-hint: <ticket number> [feature description, for a new feature]
disable-model-invocation: true
---

Run the SDD workflow for: $ARGUMENTS

This chains the six `/sdd-*` steps so the user doesn't have to type each command. It changes **nothing** in the steps themselves: the constitution (`specs/constitution.md`) and "Spec-driven development" in CLAUDE.md stay binding, and every approval still comes from the user (Article 5.3).

## Arguments

- The first argument is the ticket number; drop a leading `#` and don't zero-pad (Article 3.6). If it's missing or not a number, ask for it and stop. Never pick or look up a number.
- Anything after it is the feature description, used only by specify.

## How to run a step

The command files are the single source of each step. To run step `<step>`:

1. Read `.claude/commands/sdd-<step>.md` (from the checkout you're in; the main checkout has the same file).
2. Ignore its frontmatter, replace `$ARGUMENTS` with the arguments below, and follow its instructions exactly, gate included.
   - specify: `<number> <description>`
   - clarify, plan, task, validate: `<number>`
   - implement: `<number> all` (every remaining task in one go, in `task.md` order, without pausing between tasks)
3. Where a command ends by suggesting the next `/sdd-…` command, don't suggest it: say which step comes next and continue the chain as below.

Announce each step as it starts, e.g. `── Step 3/6: plan ──`.

## Where to start

1. Find out whether the feature exists: run `git worktree list`, `git fetch origin`, and look for a `specs/<number>-*` folder (in the main checkout and in a `feature/<number>-*` worktree) and a `feature/<number>-*` branch, local or on origin. Match the number exactly (`3` ≠ `003`).
2. **It doesn't exist**: if a description was given, start with **specify**. If not, ask for one and stop.
3. **It exists**: if a description was given anyway, say that the feature already exists and that the description is ignored. Enter its worktree ("Worktrees" in CLAUDE.md; if the session is in another feature's worktree, stop and ask for a new session). Then read the `Status` of each artifact in its folder and start at the first row that matches:
   - `spec.md` Draft or Clarified → **clarify**
   - `spec.md` Approved, `design.md` missing or Draft → **plan**
   - `design.md` Approved, `task.md` missing or Draft → **task**
   - `task.md` Approved with unticked tasks → **implement**
   - `task.md` Approved, all ticked, `validation.md` missing or Fail → **validate**
   - `task.md` Done and `validation.md` Pass → report that the feature is finished and stop.

   Say where you're starting and why (the statuses you read).

## When to move on

After each step, re-read the artifacts' statuses from the files (not from memory) and apply the table above again to pick the next step. Start it only if its gate is met:

- **specify → clarify**: straight away; specify needs no approval.
- **clarify → plan**, **plan → task**, **task → implement**: only once the user has explicitly approved the artifact in chat and the step has set it to `Status: Approved`. The approval question is the step's own; ask it, then end your turn and wait. When the user replies:
  - a clear yes: finish the step (set the status as its command says), then continue with the next step in the same turn;
  - changes, questions or a no: stay on the step, revise the artifact, and ask for approval again;
  - a yes plus "stop", "pause" or similar: set the status, then stop the chain.
- **implement → validate**: once every task in `task.md` is ticked and the quality gates passed.
- **validate**: the last step; see below.

Never set a status yourself outside what a step's command allows, and never treat silence, an ambiguous reply or an earlier approval as approval of the current artifact.

## When to stop

Stop the chain, report where it stopped and why, and say that `/sdd <number>` resumes it, when:

- a step's gate isn't met, or a step stops on its own (missing input, worktree case 3, a merge conflict to show the user, …);
- a step finds a gap or error in an earlier artifact (Articles 2.4 and 6.4): propose the correction as the step says; once the user accepts it and the earlier artifact is fixed (back to Draft under Article 5.4), continue from the step the table above now gives;
- the user asks to stop or pause;
- validate ends with **Fail**: report the gaps and where each goes back to (Article 7.3), then stop; don't loop automatically;
- validate ends with **Pass**: give a final summary (artifacts and their statuses, tasks done, gate results). Don't commit, push or open a pull request unless the user asks.

At every stop, and before ending each turn, check the artifact you just worked on against the constitution, as each step requires.
