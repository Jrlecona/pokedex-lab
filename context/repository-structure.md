# Repository Structure

The repository is organized by application layer, test type, project context, and supporting documentation.

```text
.
├── .github/
│   └── pull_request_template.md
├── context/
│   ├── architecture.md
│   ├── current-status.md
│   ├── decisions.md
│   ├── development-workflow.md
│   ├── frontend-architecture.md
│   ├── project-overview.md
│   ├── repository-structure.md
│   └── roadmap.md
├── src/
│   └── backend/
│       ├── Pokedex.Api/
│       ├── Pokedex.Application/
│       ├── Pokedex.Domain/
│       └── Pokedex.Infrastructure/
├── tests/
│   └── backend/
│       ├── Pokedex.IntegrationTests/
│       └── Pokedex.UnitTests/
├── AGENTS.md
├── CHANGELOG.md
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

## Backend

- `Pokedex.Api` is the ASP.NET Core HTTP entry point and composition root.
- `Pokedex.Application` contains application behavior and depends on Domain.
- `Pokedex.Domain` contains core domain concepts and has no project dependencies.
- `Pokedex.Infrastructure` contains external integration implementations and depends on Application.

## Tests

- `Pokedex.UnitTests` contains unit tests for Application and Domain behavior.
- `Pokedex.IntegrationTests` exercises the API through an in-process test host.

## Context

- `project-overview.md` defines the project goal and technology choices.
- `current-status.md` records the current phase, active task, verification state, and remaining work.
- `roadmap.md` defines implementation phases.
- `architecture.md` records the system-level request flow and boundaries.
- `repository-structure.md` documents the target and current repository layout.
- `development-workflow.md` defines the branch, verification, commit, and pull request lifecycle.
- `frontend-architecture.md` records established frontend constraints and will be expanded during Phase 3.
- `decisions.md` records accepted and rejected architectural decisions.

The frontend application directories will be added during the Vue Application phase.
