# AGENTS.md

## Project overview

Pokedex Lab is a learning-focused full-stack application using:

- ASP.NET Core
- .NET 10
- C#
- Vue 3
- TypeScript
- Vite
- PokéAPI

## Working principles

- Inspect the repository before making changes.
- Make small, reviewable changes.
- Do not modify unrelated files.
- Do not add dependencies without explaining their purpose.
- Do not expose secrets or credentials.
- Add or update tests when behavior changes.
- Update documentation when architecture or public behavior changes.
- Report assumptions and incomplete work clearly.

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

## Mandatory Git and pull request workflow

Every repository-changing task must use a dedicated branch. This includes features, bug fixes, refactoring, tests, dependency updates, infrastructure changes, and documentation changes. Analysis-only requests that do not modify files do not require a branch.

Before implementation:

1. Read the repository context in the required order.
2. Inspect the current branch and working tree.
3. Confirm the working tree is clean. If it is not clean, stop and report the existing changes.
4. Switch to `main`.
5. Synchronize `main` with `origin/main` using a fast-forward-only pull.
6. Confirm the working tree is still clean.
7. Create a dedicated branch from the updated `main` branch.
8. Report the branch name before changing files.

Do not:

- Discard user changes.
- Stash user changes without approval.
- Commit directly to `main`.
- Force-push.
- Rewrite shared history.
- Merge or approve your own pull request.
- Delete branches without approval.

Use one of these branch prefixes:

- `feature/`
- `fix/`
- `refactor/`
- `test/`
- `docs/`
- `chore/`

Branch names must be lowercase and hyphen-separated. Examples:

- `feature/backend-foundation`
- `feature/pokemon-list-endpoint`
- `fix/pokemon-pagination-validation`
- `refactor/pokeapi-client-mapping`
- `test/pokemon-controller-integration`
- `docs/update-development-guide`
- `chore/configure-ci`

Use Conventional Commits for commit messages.

For every implementation pull request, review and update:

- `CHANGELOG.md`
- `context/current-status.md`

Update these files when relevant:

- `context/roadmap.md`
- `context/architecture.md`
- `context/repository-structure.md`
- `context/frontend-architecture.md`
- `context/decisions.md`
- `docs/adr/`
- `README.md`

Run all required verification before committing. Do not mark a task complete when required verification fails.

After successful verification:

1. Commit the scoped changes.
2. Push the dedicated branch.
3. Create a pull request targeting `main`.
4. Return the pull request URL.
5. Wait for user review.

Codex must never merge or approve its own pull request. When addressing review feedback, continue using the same branch and pull request.

If GitHub CLI or authentication is unavailable, push the branch if possible and provide the exact pull request title and complete pull request body. Clearly state that the pull request was not created.

After the user confirms a merge, begin the next task by switching to `main`, pulling `origin/main` with `--ff-only`, confirming a clean working tree, and creating a new task branch.

## Backend conventions

- Use nullable reference types.
- Use async APIs end to end.
- Propagate CancellationToken.
- Use dependency injection.
- Use System.Text.Json.
- Do not expose external PokéAPI models through the public API.
- Treat compiler warnings as errors.
- Prefer explicit and readable code over unnecessary abstractions.

## Frontend conventions

- Use Vue 3 Composition API.
- Use `<script setup lang="ts">`.
- Do not call PokéAPI directly from the frontend.
- Keep components focused and reusable.

## Architecture constraints

Do not introduce the following unless explicitly requested:

- MediatR
- AutoMapper
- Generic repositories
- Event sourcing
- Kafka
- Kubernetes
- Microservices

## Verification

Backend changes must pass:

```shell
dotnet build
dotnet test
```
