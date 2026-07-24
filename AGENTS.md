# AGENTS.md

## Project overview

Pokedex Lab is a learning-focused full-stack application using:

- ASP.NET Core and .NET 10
- C#
- Vue 3, TypeScript, and Vite
- Pinia and Vue Router
- Entity Framework Core and SQLite
- Docker Compose and Nginx
- GitHub Actions
- PokéAPI

The Vue frontend communicates only with the ASP.NET Core backend. The backend is the only
application component allowed to call PokéAPI.

## Working principles

- Inspect the repository before making changes.
- Follow the established architecture and repository conventions.
- Make small, focused, reviewable changes.
- Do not modify unrelated files or preserve changes by hiding them.
- Preserve existing public behavior unless the task explicitly changes it.
- Prefer built-in platform capabilities over new dependencies.
- Explain every new dependency and update the relevant lockfile.
- Do not expose secrets, credentials, private connection strings, raw upstream payloads, internal
  exception details, or stack traces.
- Add or update tests whenever behavior changes.
- Update documentation when architecture, workflow, configuration, dependencies, or public
  behavior changes.
- Report assumptions, risks, failed verification, and incomplete work clearly.
- Do not begin a subsequent task or roadmap phase automatically.

## Required context reading order

Before a repository-changing task, read:

1. `AGENTS.md`
2. `README.md`
3. `context/project-overview.md`
4. `context/current-status.md`
5. `context/roadmap.md`
6. `context/architecture.md`
7. `context/repository-structure.md`
8. `context/frontend-architecture.md`
9. `context/development-workflow.md`
10. `context/decisions.md`

Inspect only when relevant:

- Related files under `context/pokeapi/`
- Related ADRs under `docs/adr/`
- Existing implementation and tests for the affected feature
- `.github/workflows/ci.yml`
- `compose.yaml`, Dockerfiles, and Nginx configuration
- `Directory.Build.props`, `global.json`, and `.nvmrc`
- Frontend `package.json` and `package-lock.json`
- Application configuration and EF Core migrations

Do not reread or summarize unrelated files in the final report.

## Repository skills

Use the repository-local skills under `skills/` when their description matches the task:

- `skills/pokedex-verify-change`: choose and run verification appropriate to the changed files.
- `skills/pokedex-debug-local-runtime`: diagnose native or Docker runtime, proxy, port, migration,
  database, and stale-asset failures without risking user data.
- `skills/pokedex-add-vertical-slice`: implement an end-to-end ASP.NET Core, PokéAPI, and Vue
  feature while preserving project boundaries.

Read the selected `SKILL.md` completely before following it. Skills add procedural guidance; they
do not override this file or the user's instructions.

## Git and pull-request workflow

Every repository-changing task must use a dedicated branch. Analysis-only requests do not require
one.

Before implementation:

1. Read the required context.
2. Inspect the current branch and working tree.
3. Stop if the working tree is not clean. Do not discard, overwrite, commit, or stash existing
   changes.
4. Switch to `main`.
5. Run `git pull --ff-only origin main`.
6. Confirm the working tree remains clean.
7. Create and report a dedicated branch before modifying files.

Use lowercase, hyphen-separated names with one of these prefixes:

- `feature/`
- `fix/`
- `refactor/`
- `test/`
- `docs/`
- `chore/`
- `ci/`

Use Conventional Commits. Keep commits focused.

Do not:

- Commit or push directly to `main`.
- Force-push or rewrite shared history.
- Merge or approve your own pull request.
- Delete branches without approval.
- Begin another task before the active pull request is reviewed and merged.
- Stash user changes without approval.

After successful verification:

1. Review the complete diff and repository status.
2. Confirm no unrelated, generated, runtime, secret, or local-configuration files are staged.
3. Commit and push the dedicated branch.
4. Create a pull request targeting `main` using the repository template.
5. Return the pull-request URL and wait for user review.

Continue on the same branch and pull request when addressing review feedback.

If GitHub CLI or authentication is unavailable, push the branch when possible, provide the exact
pull-request title and complete body, and state that the pull request was not created. Distinguish
local implementation status from pending pull-request or hosted-check status.

After the user confirms a merge, switch to `main`, pull with `--ff-only`, confirm a clean working
tree, and create a new task branch.

## Architecture boundaries

Preserve the existing lightweight Clean Architecture direction:

```text
Pokedex.Api ─────────────▶ Pokedex.Application ──▶ Pokedex.Domain
      └──────────────────▶ Pokedex.Infrastructure ──▶ Pokedex.Application
```

- Domain must not depend on Infrastructure, ASP.NET Core, EF Core, or frontend code.
- Application owns use cases and stable public contracts; it must not expose Infrastructure or
  PokéAPI response models.
- Infrastructure owns external HTTP and database implementation details.
- API is the composition root. Controllers must not contain external integration or persistence
  logic.
- Vue must never call PokéAPI directly.
- Public backend contracts must remain stable and independent of upstream response shapes.
- Public image URLs may be mapped contract data; do not expose PokéAPI endpoint URLs, raw resource
  links, or response models as implementation details.
- Avoid abstractions that do not solve a current requirement.

Do not introduce the following unless explicitly requested and justified:

- MediatR or AutoMapper
- Generic repositories or a generic Unit of Work
- Event sourcing, Kafka, Redis, Kubernetes, or microservices
- Authentication or ASP.NET Core Identity
- Axios or a frontend server-state library
- A frontend UI framework

## Backend conventions

- Use nullable reference types and treat compiler warnings as errors.
- Use async APIs end to end and propagate `CancellationToken`.
- Do not use `.Result`, `.Wait()`, synchronous HTTP, or synchronous EF Core calls.
- Use dependency injection, `System.Text.Json`, and built-in ASP.NET Core capabilities where
  practical.
- Keep controllers thin and avoid catch-all controller `try/catch` blocks.
- Use centralized exception handling and Problem Details for API failures.
- Never return raw exception messages, stack traces, upstream bodies, or internal configuration.
- Propagate client cancellation without converting it to a generic HTTP 500.
- Preserve `/health`, development-only OpenAPI, and Swagger behavior unless explicitly changed.
- Update OpenAPI metadata and API tests when a public endpoint changes.
- Automated tests must not depend on live PokéAPI.

## EF Core and SQLite conventions

- Keep EF Core implementation in `Pokedex.Infrastructure`; controllers must not access
  `PokedexDbContext`.
- Use async EF Core APIs, cancellation, and `AsNoTracking()` for appropriate read-only queries.
- Use explicit entity configuration and database constraints for important invariants.
- Manage schema changes with tracked migrations. Never use `Database.EnsureCreated()` or combine
  it with migrations.
- Commit migration source files and the model snapshot.
- Do not expose persistence entities through public contracts.
- Use relational SQLite tests rather than the EF Core InMemory provider.
- Isolate automated-test databases from developer data.
- Never commit `*.db`, `*.db-shm`, or `*.db-wal`.

## PokéAPI integration conventions

- Keep all PokéAPI calls and private JSON models in Infrastructure.
- Reuse the typed `HttpClient`, timeout, error mapping, and caching patterns.
- Model only fields required by the current feature.
- Avoid N+1 external calls and details requests when lightweight list data is sufficient.
- Do not cache failures or partial results.
- Map upstream failures to stable, safe Problem Details.
- Respect cancellation.
- Use deterministic `HttpMessageHandler` implementations or test doubles; never call live PokéAPI
  from automated tests.

## Frontend conventions

- Use Vue 3 Composition API and `<script setup lang="ts">`.
- Use strict TypeScript; avoid `any` without a documented reason.
- Use native `fetch` through the existing frontend API abstraction.
- Keep backend JSON contracts aligned with frontend models.
- Keep views focused on orchestration, components focused and reusable, and request state in
  composables.
- Use Pinia only for shared cross-route client state such as favorites.
- Keep established search and pagination state in route query parameters.
- Cancel or ignore stale requests.
- Provide applicable loading, empty, error, and retry states.
- Preserve browser back, forward, direct-navigation, and refresh behavior.
- Do not store backend-authoritative data only in `localStorage`.
- Preserve server-confirmed state when mutations fail.

## Accessibility conventions

- Use semantic HTML and native interactive elements.
- Give every icon-only control an accessible name.
- Use `aria-pressed` for toggle buttons when appropriate.
- Use live regions only when they provide useful status or error feedback.
- Do not rely only on color, position, or icons to communicate meaning.
- Preserve visible keyboard focus and meaningful image alternative text.
- Use native disabled behavior for unavailable or pending actions.
- Keep touch targets comfortably usable.
- Never nest buttons inside links or links inside buttons.
- Prefer role, accessible-name, and behavior-based test selectors.

## Docker conventions

- Preserve native-development and Docker workflows.
- Keep multi-stage, non-root runtime images free of SDK and Node build tooling.
- Browser requests must use relative paths; Nginx proxies backend paths using the Compose service
  name.
- Preserve SPA fallback for frontend routes and exclude API routes from that fallback.
- Keep SQLite data in the named volume and migrations explicit.
- Never use host networking, privileged containers, or Docker socket mounts.
- Do not bake secrets into images or publish images unless requested.
- Keep health checks bounded and independent of live PokéAPI.
- Do not stop the user's existing stack merely to run validation.
- Stop only temporary processes and task-specific Compose projects started for the task.
- Never remove a persistent volume or user data without explicit authorization.

## GitHub Actions conventions

- Keep required validation independent of live PokéAPI and repository secrets.
- Use minimal permissions; never use `pull_request_target`.
- Keep job names stable for branch protection.
- Use lockfiles and pinned runtime versions.
- Build Docker images without publishing unless requested.
- Upload only useful diagnostics and clean task-specific Docker resources.
- Use bounded timeouts and do not suppress failures.
- CI changes remain pending until the real hosted checks pass.

## Dependency conventions

Before adding a dependency:

1. Confirm the platform or repository does not already provide the capability.
2. Explain why it is required.
3. Select a stable version compatible with the pinned runtime.
4. Keep related package versions aligned.
5. Update the relevant lockfile.
6. Report the exact package and version.

Do not add a dependency to avoid a small, clear implementation or update unrelated dependencies
during a scoped task.

## Documentation conventions

Review `CHANGELOG.md` and `context/current-status.md` for every repository-changing pull request.
Update them when the task affects user-visible behavior, architecture, workflow, project status,
configuration, dependencies, or infrastructure.

Update `README.md`, context files, PokéAPI notes, repository structure, roadmap, or ADRs only when
relevant. Do not add documentation that merely repeats another source of truth. Pure formatting,
typo, internal cleanup, and test-only corrections do not require status documentation unless they
change documented behavior.

## Testing conventions

- Test observable behavior and meaningful rules.
- Use controlled HTTP handlers for backend external-call tests.
- Use isolated relational SQLite databases for persistence behavior.
- Mock browser network responses in Playwright.
- Prefer accessible selectors and behavior-focused assertions.
- Test cancellation, error handling, and stale-response prevention when relevant.
- Avoid complete HTML/SVG snapshots, arbitrary delays, execution-order dependencies, and shared
  mutable persistence.
- Do not commit coverage, TRX, screenshots, videos, Playwright reports, build output, or runtime
  databases.

## Verification and completion

Use `skills/pokedex-verify-change/SKILL.md` to select the verification matrix. Always run:

```shell
git diff --check
git status
```

Manual verification supplements, but never replaces, automated tests. Protect user-owned processes,
containers, and data while verifying.

Before committing, confirm:

- The requested scope is satisfied and the diff contains no unrelated changes.
- Public contracts changed only intentionally.
- Tests cover changed behavior and affected behavior remains green.
- Documentation is accurate.
- No generated, runtime, sensitive, or local-machine artifacts are staged.
- Frontend code still does not call PokéAPI directly.
- Cancellation, error, accessibility, and persistence behavior remain correct where relevant.

Report implementation, local verification, push, pull-request, and hosted-check status separately.
Do not claim a stage succeeded when it failed or could not be performed.

Keep the final report concise and include the branch, main decisions, tests and documentation,
changed files, verification results, commit, pull request, hosted-check status, and remaining risk
when applicable.
