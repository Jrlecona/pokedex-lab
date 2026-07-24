# Repository Structure

The repository is organized by application layer, test type, project context, and supporting documentation.

```text
.
├── .dockerignore
├── .github/
│   ├── workflows/
│   │   └── ci.yml
│   └── pull_request_template.md
├── .config/
│   └── dotnet-tools.json
├── context/
│   ├── architecture.md
│   ├── current-status.md
│   ├── decisions.md
│   ├── development-workflow.md
│   ├── frontend-architecture.md
│   ├── project-overview.md
│   ├── repository-structure.md
│   ├── roadmap.md
│   └── pokeapi/
│       ├── pokemon-details.md
│       ├── pokemon-list.md
│       └── pokemon-search.md
├── docs/
│   └── adr/
│       ├── 0004-use-sqlite-for-favorites.md
│       ├── 0005-containerize-local-environment.md
│       └── 0006-github-actions-ci.md
├── scripts/
│   └── ci/
│       └── docker-smoke-test.sh
├── skills/
│   ├── pokedex-add-vertical-slice/
│   ├── pokedex-debug-local-runtime/
│   └── pokedex-verify-change/
├── src/
│   ├── backend/
│   │   ├── Pokedex.Api/
│   │   │   ├── Controllers/
│   │   │   ├── ErrorHandling/
│   │   │   └── Dockerfile
│   │   ├── Pokedex.Application/
│   │   │   ├── Favorites/
│   │   │   └── Pokemon/
│   │   ├── Pokedex.Domain/
│   │   └── Pokedex.Infrastructure/
│   │       ├── Configuration/
│   │       ├── Persistence/
│   │       │   ├── Configurations/
│   │       │   ├── Entities/
│   │       │   └── Migrations/
│   │       └── PokeApi/
│   └── frontend/
│       └── pokedex-web/
│           ├── .dockerignore
│           ├── Dockerfile
│           ├── e2e/
│           ├── nginx.conf
│           ├── public/
│           └── src/
│               ├── assets/styles/
│               ├── api/
│               ├── composables/
│               ├── components/common/
│               ├── components/favorites/
│               ├── components/pokemon/
│               ├── models/
│               ├── router/
│               ├── stores/
│               └── views/
├── tests/
│   └── backend/
│       ├── Pokedex.IntegrationTests/
│       └── Pokedex.UnitTests/
├── AGENTS.md
├── CHANGELOG.md
├── compose.yaml
├── Directory.Build.props
├── global.json
├── Pokedex.slnx
└── README.md
```

## Root files

- `AGENTS.md` defines mandatory repository rules for coding agents.
- `README.md` introduces the project and its goals.
- `CHANGELOG.md` records notable changes.
- `global.json` selects the .NET SDK.
- `Directory.Build.props` provides shared .NET project settings.
- `Pokedex.slnx` contains the backend and test projects.
- `.dockerignore` excludes repository, build, test, secret, and database artifacts from root-context image builds.
- `compose.yaml` orchestrates the backend, frontend, explicit migration command, and persistent SQLite volume.
- `.github/workflows/ci.yml` validates backend, frontend, browser, and Docker behavior on GitHub-hosted Linux runners.
- `scripts/ci/docker-smoke-test.sh` provides bounded, deterministic container readiness and smoke checks for CI and local use.
- `skills/` contains concise, version-controlled workflows for scoped verification, safe local
  runtime diagnosis, and full-stack vertical-slice implementation.

## Backend

- `Pokedex.Api` is the ASP.NET Core HTTP entry point and composition root.
- `Pokedex.Application` contains application behavior and depends on Domain.
- `Pokedex.Domain` contains core domain concepts and has no project dependencies.
- `Pokedex.Infrastructure` contains external integration implementations and depends on Application.
- `Pokedex.Api/ErrorHandling` contains centralized API exception handling.
- `Pokedex.Infrastructure/Configuration` contains typed external-service configuration without client implementations.
- `Pokedex.Application/Pokemon` contains the list use case, stable contracts, and mapping.
- `Pokedex.Infrastructure/PokeApi` contains the typed client and private external response models.
- `Pokedex.Application/Favorites` contains favorite contracts, validation, service behavior, and the focused persistence boundary.
- `Pokedex.Infrastructure/Persistence` contains the DbContext, SQLite store, entity configuration, and migrations.
- `Pokedex.Api/Dockerfile` builds and publishes the backend with the .NET 10 SDK, then runs only published output in the ASP.NET Core runtime image.

## Tests

- `Pokedex.UnitTests` contains unit tests for Application and Domain behavior.
- `Pokedex.IntegrationTests` exercises the API through an in-process test host.
- Frontend component tests live alongside source under `src/**/__tests__/`.
- Frontend Playwright smoke tests live under `src/frontend/pokedex-web/e2e/`.

## Frontend

- `pokedex-web` is the Vue 3, TypeScript, and Vite application.
- `components/common` contains reusable application-level components.
- `components/pokemon` contains presentational Pokémon list components.
- `components/favorites` contains the shared favorite action.
- `api` and `models` define the backend HTTP boundary and TypeScript contracts.
- `composables` owns view-facing request state and cancellation.
- `stores` contains Pinia state shared across routes.
- `router` defines the Home and Not Found routes.
- `views` contains route-level views.
- `assets/styles` contains global design tokens and base styles.
- `Dockerfile` compiles Vue with Node 24 and copies only `dist` into the Nginx runtime image.
- `nginx.conf` serves the SPA, provides frontend health, and proxies relative backend paths over the Compose network.
- The frontend `.dockerignore` keeps dependencies, build output, test artifacts, logs, and environment files out of its build context.

## Context

- `project-overview.md` defines the project goal and technology choices.
- `current-status.md` records the current phase, active task, verification state, and remaining work.
- `roadmap.md` defines implementation phases.
- `architecture.md` records the system-level request flow and boundaries.
- `repository-structure.md` documents the target and current repository layout.
- `development-workflow.md` defines the branch, verification, commit, and pull request lifecycle.
- `frontend-architecture.md` records the implemented frontend foundation and its constraints.
- `decisions.md` records accepted and rejected architectural decisions.

Favorites add focused Application and Infrastructure persistence directories plus a frontend store, component, and view. EF Core remains isolated from Domain and frontend code.

Docker support adds only build, runtime-server, orchestration, and documentation files. Runtime containers do not include source trees, SDK tooling, frontend build tooling, or database files.

Repository skills use the Agent Skills folder format: each skill has a required `SKILL.md` and
optional `agents/openai.yaml` interface metadata. They complement `AGENTS.md` without overriding
repository or user instructions.
