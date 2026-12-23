# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

Heapify is a BFF-style web app: an ASP.NET Core (.NET 11) minimal-API backend in `backend/` and a React 19 + Vite SPA in `frontend/`. In production the backend serves the built SPA from `wwwroot`; in development the two run separately.

## Spec-driven development (SDD)

All feature work follows a home-grown SDD workflow. Don't introduce spec-kit or any other SDD plugin or toolkit. The constitution below is binding at **every** step. Before ending a step, check the artifact against it and report any violation instead of moving on.

@specs/constitution.md

### Layout and invocation

```
specs/
  constitution.md
  README.md            # index of features with status; update it at every gate
  <number>-short-name/ # one folder per feature; <number> = its issue/ticket number
    spec.md            # specify + clarify
    design.md          # plan
    task.md            # task
    validation.md      # validate
```

The user starts a step with its slash command in `.claude/commands/`: `/sdd-specify 123 <description>`, `/sdd-clarify 123`, `/sdd-plan 123`, `/sdd-task 123`, `/sdd-implement 123 [T003 | T003-T005 | all]`, `/sdd-validate 123`. Each command enters the feature's worktree, checks its gate, then follows the matching step below. Naming the step in plain words ("plan 123") means the same thing. `/sdd 123 [description]` (`.claude/skills/sdd/`) chains all six: it resumes at the first unfinished step, runs each one by following its command file, and moves on only when the next step's gate is met; approvals are unchanged. If the feature is ambiguous, ask which one. The step definitions below are the single source: when one changes, update its command file too. Every artifact starts with a header: feature name, `Status` (Article 5), created and last-updated dates. Each step ends by summarising what changed and, where a gate applies, asking the user for approval.

### Feature numbers

The user passes the issue/ticket number (GitHub, Azure DevOps, …) by hand (Article 3.6). Never look it up in the tracker or pick one yourself. Drop a leading `#` and don't zero-pad. Match numbers exactly: `3` is ticket 3 (`3-…`), `003` is the older spec `003-sign-in`.

### Worktrees

Each feature has one worktree, `.claude/worktrees/<number>-<short-name>`, on branch `feature/<number>-<short-name>` (Article 5.5). Every step starts by getting into it. Run `git worktree list`, then take the first case that applies:

1. **The session is already in the feature's worktree** (its branch is `feature/<number>-…`): continue.
2. **The feature has a worktree elsewhere**: switch to it with `EnterWorktree` and its `path`.
3. **The session is in another feature's worktree** (its branch is `feature/<other number>-…`): stop, and ask the user to start this feature in a new session.
4. **The feature has a branch, local or on origin, but no worktree**: `git worktree add .claude/worktrees/<number>-<short-name> feature/<number>-<short-name>`, copy in the files listed in `.worktreeinclude`, then enter it by `path`.
5. **The feature has neither** (a new spec, or a merged one being reopened): run `git fetch origin`. If the session is in the main checkout, call `EnterWorktree` with `name: <number>-<short-name>`, which branches from `origin/main`. If it is already in a fresh worktree made by the app, with no work in it, use that one. Either way, rename the branch with `git branch -m feature/<number>-<short-name>`.

If the worktree can't be entered, stop and say so; never fall back to the main checkout. Read and write files only under the worktree from then on. Don't remove a worktree unless the user asks.

Working in parallel:

- **Setup**: a new worktree has no `node_modules`; run `npm ci` in `frontend/` before the first frontend command. `.worktreeinclude` lists the gitignored files that Claude copies into new worktrees (the dev `appsettings`).
- **Database**: worktrees share the local `heapify` database by default. If the feature adds a migration, first set `Database=heapify_<number>` in the worktree's own `appsettings.Development.json`, then run `dotnet ef database update`. Integration tests are already isolated.
- **Running the app**: use the `app` launch config (`scripts/dev.mjs`). It starts this checkout's backend and frontend on free ports, wired to each other, so several worktrees can run at once. Check in its logs that `Content root path` is this worktree; if it isn't, run `node scripts/dev.mjs` from the worktree with `PORT` set to a free port. Open it at `http://<number>.localhost:<port>`: browsers share cookies between ports on plain `localhost`, so signing in to one worktree would replace the session of another. The `backend` and `frontend` configs keep the fixed ports and fail if those are taken.
- **Before validating**: merge `origin/main` into the feature branch. If both sides added a migration, regenerate the feature's on top of main's, provided it hasn't been shared (Article 10.3).

### 1. specify → `spec.md` (Draft)

Requires a ticket number from the user. Create the feature's worktree, then the feature folder and `spec.md`. Read the related code and existing specs first so the new spec doesn't contradict current behaviour, but write in domain language only (Article 2). Sections:

- **Summary**: the problem, the goal, and who benefits.
- **Actors and permissions**: for project data, which role (Admin/Member/Viewer) may do each operation (Article 11.3).
- **User scenarios**: the main flow and the alternative or failure flows.
- **Requirements**: `FR-###`, plus `NFR-###` only where relevant.
- **Acceptance criteria**: `AC-###` as Given/When/Then, each tagged with its FR.
- **Edge cases**
- **Out of scope**
- **Clarifications**: an empty log, filled in by clarify.

Mark every unknown `[NEEDS CLARIFICATION: …]`; don't guess.

### 2. clarify → `spec.md` (Clarified → Approved)

Hunt for ambiguity: the markers; missing edge cases (empty input, limits, duplicates, not found, concurrency, permissions); dependencies on other features (including unmerged ones in other worktrees) or existing behaviour; contradictions; ACs that can't be tested. Ask the user with `AskUserQuestion`, at most 4 questions per round, each with a recommended answer. Log every answer as `YYYY-MM-DD: Q → A`, fold it into the FRs and ACs, and remove the marker. Repeat until nothing is open. Set the status to Clarified and ask the user to approve the spec.

### 3. plan → `design.md` (Draft → Approved)

Requires an Approved spec. Read the code the feature touches and follow the conventions in this file. Sections:

- **Approach**
- **Requirement coverage**: a table mapping each FR/NFR to design sections.
- **Domain and data**: entities, EF configuration, migration name.
- **Application**: commands and queries with their Request/Response and validation rules.
- **API**: method, route, auth, `ProjectPermission`, payloads, status codes.
- **Frontend**: routes, api/queries/types, components, forms (Zod mirroring the server rules).
- **Flows**: Mermaid sequence diagrams for the non-trivial ones.
- **Decisions and constraints**: alternatives considered, new dependencies, and any deviation from the conventions, each justified.
- **Test strategy**: for each AC, the integration test or manual check that will prove it.
- **Open questions**: must be empty before approval.

### 4. task → `task.md` (Draft → Approved)

Requires an Approved design. Write an ordered checklist of small units of work. Each unit must leave the build green and includes its own tests (Article 8.3). The usual order is: domain/EF/migration → application handler and validator → endpoint with integration tests → frontend api/queries/types → frontend routes and components. Format:

```
- [ ] T001: <title>
  - Implements: FR-001, AC-001, AC-002 · Design: §API
  - Depends on: none
  - Done when: <named tests pass / checks>
```

End with a coverage check confirming every AC appears in at least one task.

### 5. implement (code + tests)

Requires an Approved `task.md`. Do the tasks the user asks for (one, a range, or all) in order. For each task: write the code and its tests, run the quality gates for the side touched (Article 9), tick the checkbox, and give a short report. If the spec or design turns out to be wrong, stop and propose the correction (Articles 2.4 and 6.4); don't improvise.

### 6. validate → `validation.md` (Pass/Fail)

Requires every task ticked and the branch up to date with `origin/main`. Run all quality gates for the sides touched. For each AC, record its evidence: the test name and result, or the manual check steps and result (frontend checks use the built-in browser against the `app` launch config, see "Worktrees"). Include a traceability table FR → AC → task → evidence, and a verdict. On Pass, set `task.md` to Done. On Fail, list the gaps and route them back (Article 7.3).

## Architecture diagrams

`docs/c4/` holds the C4 model of the current system (context, containers, components) as Mermaid diagrams. The `c4-modeler` agent maintains it. A `Stop` hook in `.claude/settings.json` asks for that agent when a feature branch has a newly passed validation; it is not part of the SDD workflow. Don't update the model by hand during a feature.

## Commands

### Backend (run from `backend/`)

```powershell
dotnet build                     # all projects use TreatWarningsAsErrors
dotnet test                      # integration tests; needs Docker running (Testcontainers spins up postgres:18.6)
dotnet test --filter "FullyQualifiedName~CreateProjectTests"                                   # one class
dotnet test --filter "FullyQualifiedName~CreateProjectTests.Post_CreateProject_ReturnsCreated_WhenValidRequest"  # one test
dotnet run --project src/Heapify.Presentation   # https://localhost:7156, Swagger UI at /swagger in Development
```

If the app is already running (for example from Rider), it locks `bin/`. Build and test into another folder with `--artifacts-path <dir>` instead of stopping it.

EF Core migrations live in Infrastructure but the startup project is Presentation. Migrations are **not** applied on startup:

```powershell
dotnet ef migrations add <Name> --project src/Heapify.Infrastructure --startup-project src/Heapify.Presentation --output-dir Common/Data/Migrations
dotnet ef database update --project src/Heapify.Infrastructure --startup-project src/Heapify.Presentation
```

The dev connection string (`ConnectionStrings:Postgres`) is in `src/Heapify.Presentation/appsettings.Development.json`, which is gitignored (`appsettings.*.json`) — it expects a local Postgres on `localhost:5432`, db `heapify`.

### Frontend (run from `frontend/`)

```powershell
npm run dev        # Vite on :5173 (or PORT), proxies /api -> https://localhost:7156 (or BACKEND_PORT); start the backend too
node ../scripts/dev.mjs   # backend and frontend together: frontend on :5173 (or PORT), backend on a free port
npm run build      # tsc -b && vite build; output goes to ../backend/src/Heapify.Presentation/wwwroot (gitignored)
npm run lint       # oxlint, type-aware with typeCheck, plus TanStack Query/Router rules
npm run lint:fix
npm run fmt        # oxfmt (sorts imports and Tailwind classes)
npm run fmt:check
```

There are no frontend tests. CI (`.github/workflows/pr.yml`) runs only the side that changed: frontend = `npm ci`, build, lint, `fmt:check`; backend = restore, build, test.

## Backend architecture

Clean-architecture layers, each a project under `backend/src/`:

- **Domain**: entities and enums only (`Project`, `Member`, `MemberRole`, Identity `User`/`Role` with `Guid` keys).
- **Application**: use cases. Each feature is a single static class in `<Feature>/Commands` or `<Feature>/Queries` (e.g. `CreateProject`, `GetProjects`) containing nested `Request`, optional `Response`, `Handler` and an `internal Validator` (FluentValidation). Handlers implement `IRequestHandler<TRequest>` / `IRequestHandler<TRequest, TResult>` and call `validator.ValidateAndThrowAsync` themselves. There is no mediator: `AddApplicationLayer()` reflects over the assembly and registers every handler as its **concrete type**, and endpoints inject e.g. `CreateProject.Handler` directly. Data access goes through `IApplicationDbContext.Set<T>()`; current user through `ICurrentUserService`.
- **Infrastructure**: `ApplicationDbContext` (an `IdentityDbContext`, Npgsql, snake_case naming via `EFCore.NamingConventions`), `IEntityTypeConfiguration<T>` classes picked up by `ApplyConfigurationsFromAssembly`, and migrations in `Common/Data/Migrations`. Types are `internal` with `InternalsVisibleTo` for Presentation and the integration tests.
- **Presentation**: `Program.cs` plus endpoints. Each endpoint is an `internal sealed class : IEndpoint` with a `static Map(IEndpointRouteBuilder)`; `MapEndpoints()` discovers them by reflection — no manual registration. All endpoints sit under `/api/v1`, which **requires authorization by default** (use `.AllowAnonymous()` to opt out, as the auth endpoints do) and runs `AntiforgeryEndpointFilter` on every non-GET/HEAD/OPTIONS request (a missing or invalid token → 400 problem).
- **Validation errors**: a FluentValidation `ValidationException` thrown anywhere becomes a `400` validation problem, with camelCased field keys, through `Common/ExceptionHandlers/ValidationExceptionHandler`. Validators are scanned from both Application and Presentation (e.g. `RegisterEndpoint.Validator`). Declare it on endpoints with `.ProducesValidationProblem()`.

Cross-cutting behaviour:

- **Auth** is ASP.NET Identity with a cookie (`IdentityConstants.ApplicationScheme`); redirects are turned into 401/403. Endpoints: `auth/register|login|logout|me|antiforgery`.
- **CSRF**: `GET /api/v1/auth/antiforgery` sets a non-HttpOnly `XSRF-TOKEN` cookie; clients must echo it in the `X-XSRF-TOKEN` header on mutating requests. The token changes after login, so it must be refetched.
- **Project-level authorization** is resource-based and done imperatively inside the endpoint: `authorizationService.AuthorizeAsync(user, projectId, new PermissionRequirement(ProjectPermission.X))`, evaluated by `ProjectPermissionAuthorizationHandler` (Admin = all; Member = Read/Write; Viewer = Read). See `GetProjectEndpoint`.
- Enums serialize as strings. OpenAPI schema ids are derived from nested type names with `Endpoint` stripped (`OpenApiOptionsExtensions`), so `CreateProject.Request` becomes `CreateProjectRequest`.
- IDs are generated in code with `Guid.CreateVersion7()` (`ValueGeneratedNever`).
- Paging uses `Index` (0-based) / `Size` with limits in `PageConstants` (size 1–50) and returns `PaginatedResponse<T>` (`Items`, `TotalCount`). `frontend/src/lib/page.ts` mirrors these limits — keep them in sync.

## Integration tests

`backend/tests/Heapify.IntegrationTests` (xUnit v2). One shared `IntegrationTestFixture` (Testcontainers Postgres + `WebApplicationFactory<Program>`) runs migrations once; the collection disables parallelization. Each test class derives from `IntegrationTestBase`, which before every test resets the DB with Respawn and registers the default `TestUser`. Use `CreateClient().AuthenticateAsync()` for a logged-in client with antiforgery headers set (or `WithAntiforgeryAsync()` for anonymous mutating calls), `SeedProjectAsync(name, role)` to add a project (optionally with the test user as a member), `Database.CreateContext()` to assert on DB state, and `response.ReadComparableProblemAsync()` to compare two error bodies without their trace id. Tests reuse the production `Request` types from Application/Presentation rather than redefining DTOs. Test names follow `Verb_Feature_Returns<Status>_When<Condition>` with Arrange/Act/Assert comments.

## Frontend architecture

- **TanStack Router**, file-based under `src/routes/`; `src/routeTree.gen.ts` is generated by the Vite plugin — never edit it. Files/folders prefixed with `-` (e.g. `-components/`) are not routes. `_authenticated.tsx` is a pathless layout whose `beforeLoad` loads the `me` query and redirects to `/login` when it fails.
- **Data loading pattern**: API calls live in `src/api/<feature>/api.ts` (axios via `api-client.ts`), query factories in `queries.ts` (`queryOptions`, exported key constants), types in `types.ts`. Routes put the query options into route `context`, prefetch them in `loader` with `context.queryClient.query(...)`, and read them in the component with `useQuery(Route.useRouteContext().xOptions)`. Paginated list pages keep `index`/`size` in validated search params (`pageSchema`) and use them as `loaderDeps`.
- `api-client.ts` attaches `X-XSRF-TOKEN` from the cookie and calls an `onUnauthenticated` callback (set in `main.tsx`) on 401s and failed `/me` calls, which clears the user and navigates to `/login`. `main.tsx` fetches the antiforgery token before rendering.
- **Forms** use TanStack Form through `useAppForm` (`src/hooks/form.ts`) with registered field components (`field.TextField`, `form.SubmitButton`) and Zod schemas via `revalidateLogic`. **Tables** use `useAppTable` / `createAppColumnHelper` (`src/hooks/table.ts`) with server-side pagination.
- **UI components** in `src/components/ui/` wrap `@base-ui/react` primitives with Tailwind v4; variants are defined with `cva` in a sibling `*.styles.ts` file and merged with `cn()` from `src/lib/utils.ts`.
- React Compiler is enabled (Babel preset), so manual `useMemo`/`useCallback` is mostly unnecessary. Import alias `@/` → `src/`.
- Lint enforces TanStack rules such as `prefer-query-options`, query `exhaustive-deps`, and route/mutation property ordering — follow the existing property order in `createFileRoute` and `useMutation` calls.
