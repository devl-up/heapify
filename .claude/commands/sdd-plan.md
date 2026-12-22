---
description: "SDD step 3: turn an approved spec into design.md (architecture, flows, constraints)"
argument-hint: <ticket number, e.g. 123>
disable-model-invocation: true
---

Run the **plan** step of the SDD workflow for feature: $ARGUMENTS

Follow "3. plan" in CLAUDE.md and the constitution (`specs/constitution.md`).

1. Enter the feature's worktree ("Worktrees" in CLAUDE.md) and find its folder in `specs/` (ask if ambiguous). Read `spec.md`.
2. Gate: `spec.md` must be `Status: Approved`. If it isn't, stop and say which step is missing (Article 5.1).
3. Read the code this feature touches (entities, EF configurations, handlers, endpoints, frontend routes and api files) and follow the conventions in CLAUDE.md. Any deviation needs a justification under "Decisions and constraints" (Article 10.2).
4. Write `design.md` with the header (`Status: Draft`, dates, and which spec it is based on) and every section listed in CLAUDE.md. In particular:
   - a coverage table in which every FR/NFR maps to at least one design section (Article 3.3)
   - for each endpoint: auth, the smallest sufficient `ProjectPermission`, and its status codes (Article 11)
   - every new NuGet/npm dependency, named and justified (Article 10.4)
   - a test strategy that gives every AC an integration test or a manual check, including the 400/401/403 cases (Article 8)
5. Don't add requirements that aren't in the spec (Article 2.2). If the spec turns out to have a gap, stop and propose the spec change instead.
6. Ask the user about any open technical question (`AskUserQuestion`, recommended answer first) and record each decision in the design.
7. Check the design against the constitution, summarise it, and ask the user to approve it. Only on their explicit yes set `Status: Approved` and suggest `/sdd-task <number>` next.
