---
description: "SDD step 1: capture a new feature's requirements, scenarios and acceptance criteria in spec.md"
argument-hint: <ticket number> <feature description>
disable-model-invocation: true
---

Run the **specify** step of the SDD workflow for this feature:

$ARGUMENTS

Follow "1. specify" in CLAUDE.md and the constitution (`specs/constitution.md`).

1. The first argument is the issue/ticket number, the rest is the description. If either is missing, or the first argument isn't a number (a leading `#` is fine), ask the user for it and stop. Never pick a number or look one up (Article 3.6).
2. If the ticket already has a spec folder, branch or worktree, on this machine or on origin, say so and stop. Otherwise choose a short kebab-case name and create the feature's worktree and branch ("Worktrees" in CLAUDE.md). In it, create `specs/<number>-<short-name>/spec.md` with the header (feature, `Status: Draft`, created and last-updated dates set to today). Add the feature's row to `specs/README.md`.
3. Before writing, read the related code and any existing specs so the new spec doesn't contradict current behaviour.
4. Fill every section listed in CLAUDE.md. Use domain language only: no classes, endpoints, tables or libraries (Article 2.1). Give every requirement an `FR-###`/`NFR-###` ID and every criterion an `AC-###` ID tagged with its FR (Article 3). Make sure each FR has at least one AC.
5. Mark every unknown as `[NEEDS CLARIFICATION: …]` instead of guessing (Article 4).
6. Check the spec against the constitution and fix any violation.
7. End with: the worktree and branch, the file path, a count of FRs/ACs, the list of open clarification markers, and a suggestion to run `/sdd-clarify <number>` next. Don't ask for approval yet: the spec isn't Clarified.
