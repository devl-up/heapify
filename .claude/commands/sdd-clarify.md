---
description: "SDD step 2: resolve ambiguity, dependencies and edge cases in a feature's spec.md"
argument-hint: <feature number, e.g. 001>
disable-model-invocation: true
---

Run the **clarify** step of the SDD workflow for feature: $ARGUMENTS

Follow "2. clarify" in CLAUDE.md and the constitution (`specs/constitution.md`).

1. Resolve the feature folder in `specs/` from the number or name given. If none was given and more than one feature is in progress, ask which one. Read its `spec.md`.
2. Gate: the spec must exist and be Draft or Clarified. If it's already Approved, say so and ask whether the user wants to reopen it (that returns it to Draft, Article 5.4).
3. Find everything that is still open:
   - `NEEDS CLARIFICATION` markers
   - missing edge cases: empty or invalid input, limits, duplicates, not found, concurrency, permissions per role
   - dependencies on other features or on existing behaviour in the code
   - contradictions between scenarios, FRs and ACs
   - ACs that can't be tested, and FRs without an AC
4. Ask the user with `AskUserQuestion`, at most 4 questions per round, each with a recommended answer first. Never answer on the user's behalf.
5. For each answer: add `YYYY-MM-DD: Q → A` to the Clarifications log, update the affected FRs/ACs/edge cases, and remove the marker. New FRs/ACs get new IDs; never renumber (Article 3.1).
6. Repeat rounds until nothing is open. Then set `Status: Clarified`, update the last-updated date, and check the spec against the constitution.
7. Summarise what changed and ask the user to approve the spec. Only on their explicit yes set `Status: Approved` (Article 5.3) and suggest `/sdd-plan NNN` next.
