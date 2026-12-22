# Heapify Constitution

**Version** 1.1.0 · **Ratified** 2026-12-19 · **Last amended** 2026-12-22

These are the non-negotiable rules for building Heapify with spec-driven development (SDD). Every workflow step (specify, clarify, plan, task, implement, validate) must comply with them. When a request, spec, design or task conflicts with this constitution, the constitution wins: stop and raise the conflict with the user. Do not work around it.

**MUST** / **MUST NOT** are hard requirements. If a **SHOULD** is not followed, the artifact must say why.

---

## Part I: Process

### Article 1: Spec first

1. Feature code, migrations and tests MUST NOT be written until the feature's `spec.md`, `design.md` and `task.md` are all **Approved**.
2. The only exceptions are changes that do not alter observable behaviour: refactors, dependency updates, tooling, and bug fixes that restore behaviour an existing spec already describes. Anything else is a feature and goes through the workflow.

### Article 2: One concern per artifact

1. `spec.md` describes **what** and **why**: requirements, scenarios and acceptance criteria, in domain language. It MUST NOT prescribe implementation (classes, endpoints, tables, libraries, components).
2. `design.md` describes **how**. It MUST NOT add requirements that are not in the spec.
3. `task.md` describes **order and units of work**. It MUST NOT add design decisions that are not in the design.
4. The spec is the source of truth. When a later step finds a gap or error in an earlier artifact, the earlier artifact MUST be corrected first (Article 5.4), then the work continues. Code MUST NOT silently diverge from the spec or the design.

### Article 3: Traceability

1. Every requirement has a stable ID: `FR-###` (functional) or `NFR-###` (non-functional). Every acceptance criterion has an ID `AC-###` and names the requirement it verifies. IDs are never reused or renumbered; a dropped item is marked *Removed*, not deleted.
2. Every FR and NFR is covered by at least one AC.
3. Every FR and NFR is addressed by the design, and every design element names the requirements it serves.
4. Every AC is covered by at least one task, and every task names the ACs and design sections it implements.
5. Every AC has validation evidence: a named, passing test or a recorded manual check (Article 7).
6. A feature's number is the number of its issue or ticket in the team's tracker. The user supplies it; Claude MUST NOT choose, guess or derive one. It is written exactly as in the tracker, without zero-padding, and a ticket has at most one spec. Specs `001` to `009` predate this rule and keep their numbers; their leading zeros keep them distinct from tickets 1 to 9.

### Article 4: No unresolved ambiguity

1. Unknowns MUST be marked inline as `[NEEDS CLARIFICATION: <question>]`. Never fill a gap with a silent guess.
2. Answers come from the user and are recorded, with the date, in the spec's Clarifications log, then folded into the requirements and criteria they affect.
3. An artifact MUST NOT be Approved while it contains a `NEEDS CLARIFICATION` marker or an open question.

### Article 5: Phase gates and human approval

1. The order is fixed: **specify → clarify → plan → task → implement → validate**. A step MUST NOT start until its input artifact is Approved.
2. Every artifact carries a `Status`:
   - `spec.md`: Draft → Clarified → Approved
   - `design.md`: Draft → Approved
   - `task.md`: Draft → Approved → Done
   - `validation.md`: Pass or Fail
3. Only the user approves. Claude MUST NOT set a status to Approved without the user's explicit approval in chat.
4. A change of substance to an Approved artifact (anything beyond typos and wording) returns it to Draft. Downstream artifacts MUST be checked for impact and re-approved before work continues.
5. Every feature is worked on in its own git worktree, on its own branch, from specify through validate. A worktree holds one feature only. Feature artifacts and code MUST NOT be written in the main checkout or in another feature's worktree.

### Article 6: Implementation discipline

1. Tasks are implemented in `task.md` order, respecting their declared dependencies.
2. A task is done only when its code **and** its tests are written, the quality gates pass (Article 9), and its checkbox is ticked in `task.md`.
3. No scope creep: work that does not trace to a task is not done. Record it as a proposal for the user instead.
4. If the design turns out to be wrong or incomplete during implementation, stop. Update the design (Article 5.4) and only then continue.

### Article 7: Validation

1. A feature is done only when validation passes. That means every AC has evidence, every FR/NFR traces to a verified AC, every task is ticked, and all quality gates pass.
2. Evidence is either a test name with its passing result, or a manual check with the steps taken and the result observed.
3. A failure is recorded in `validation.md` and loops back. A defect against an AC gets a new task; a gap in the spec goes back to specify/clarify.

---

## Part II: Engineering

### Article 8: Testing

1. Every backend AC MUST be covered by at least one integration test in `Heapify.IntegrationTests`. The test calls the real HTTP endpoint against a real Postgres database; the database is never mocked.
2. Every new or changed endpoint MUST have tests for: the success path; validation failure (400) when it accepts input; unauthenticated access (401) unless the spec makes it anonymous; and insufficient permission (403) when it is project-scoped.
3. Tests are written in the same task as the code they cover. They are never deferred to a later task.
4. The frontend has no test runner yet. Frontend ACs are validated with the frontend quality gates plus a recorded manual check in the browser. Adding a frontend test runner is a feature with its own spec.

### Article 9: Quality gates

1. Before a task is marked done, and again during validation, these MUST pass for every side the feature touches. They mirror CI:
   - **Backend** (`backend/`): `dotnet build` (warnings are errors) and `dotnet test`
   - **Frontend** (`frontend/`): `npm run build`, `npm run lint` and `npm run fmt:check`
2. Gates MUST NOT be bypassed. Do not disable lint rules, suppress warnings, skip or delete tests, or weaken assertions unless the user explicitly approves it and the reason is recorded in `design.md`.

### Article 10: Architecture

1. Layering is fixed: Domain depends on nothing else in the solution; Application depends on Domain; Infrastructure depends on Application and Domain; Presentation is the composition root. A new project or layer needs an approved design that justifies it.
2. New code follows the conventions in `CLAUDE.md` (for example: feature classes with Request/Response/Handler/Validator, `IEndpoint` endpoints, and `api.ts` / `queries.ts` / `types.ts` on the frontend). A deviation MUST be justified in `design.md`.
3. Schema changes are made only through new EF Core migrations. A migration that has already been shared with others MUST NOT be edited.
4. Every new third-party dependency (NuGet or npm) MUST be named and justified in `design.md`.

### Article 11: Security by default

1. Every API endpoint requires authentication. Anonymous access is allowed only where the spec explicitly requires it.
2. State-changing endpoints are protected by antiforgery validation. They MUST NOT be exempted.
3. The spec MUST state which project role (Admin, Member, Viewer) may perform each operation on project data. The design maps each operation to the smallest sufficient `ProjectPermission`, and the endpoint enforces it.
4. Data from a project MUST NOT be returned to a user who is not a member of it. List queries filter by membership.
5. Server-side validation is authoritative. Client-side validation mirrors it and never replaces it. Limits shared by both sides (lengths, paging bounds) MUST match.

---

## Part III: Governance

### Article 12: Amendments

1. Only the user amends this constitution. Claude may propose an amendment but MUST NOT apply one unasked.
2. Each amendment bumps the version and adds a line to the log below. MAJOR: a rule is removed, or changed so that existing artifacts no longer comply. MINOR: a rule is added. PATCH: wording only.
3. Features in progress are re-checked against the amended version.

## Amendment log

| Version | Date       | Change               |
| ------- | ---------- | -------------------- |
| 1.0.0   | 2026-12-19 | Initial ratification |
| 1.1.0   | 2026-12-22 | Added 3.6 (features are numbered by ticket) and 5.5 (one worktree per feature) |
