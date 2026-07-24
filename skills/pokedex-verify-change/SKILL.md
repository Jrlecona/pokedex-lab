---
name: pokedex-verify-change
description: Select and run the minimum complete verification for Pokedex Lab changes. Use when validating backend, frontend, Playwright, EF Core and SQLite, Docker, CI, documentation, or mixed full-stack changes before commit or pull-request handoff.
---

# Verify a Pokedex Lab Change

## Inspect scope

1. Run `git status --short`, `git diff --name-only`, and `git diff`.
2. Classify every changed file as backend, frontend, persistence, Docker, CI, documentation, or
   mixed.
3. Include tests for every changed behavior and for affected boundaries.
4. Do not run destructive cleanup or stop user-owned processes to simplify verification.

## Run the applicable matrix

### Backend

Run from the repository root:

```shell
dotnet restore Pokedex.slnx
dotnet format Pokedex.slnx --verify-no-changes --no-restore
dotnet build Pokedex.slnx --configuration Release --no-restore
dotnet test Pokedex.slnx --configuration Release --no-build
```

### Frontend

Run from `src/frontend/pokedex-web`:

```shell
nvm use
npm ci
npm run lint
npm run type-check
npm run test:unit
npm run build
```

Also run `npm run test:e2e` for user-visible behavior, routing, API interaction, shared state,
critical component interaction, or end-to-end workflow changes.

### Persistence

Run backend verification and confirm:

- Migrations build and apply to an isolated database or task-specific Compose volume.
- Relational uniqueness and persistence behavior are tested.
- No runtime SQLite files are tracked or staged.
- Existing developer or named-volume data is not deleted.

### Docker

Use a task-specific Compose project when starting validation containers could conflict with the
user's stack. Run:

```shell
docker compose --profile tools config
docker compose build
```

When runtime behavior changed, apply migrations to the isolated volume, start the isolated stack,
run bounded health and route checks, and remove only that task-specific project. Never use
`down --volumes` against the user's normal project.

### CI

Validate workflow YAML and scripts, then run each represented command locally where practical.
After pushing, report hosted checks as pending until the real GitHub Actions jobs pass.

### Documentation only

At minimum run repository checks. Run broader verification only when documentation changes
executable commands, configuration, public behavior, build instructions, or cross-cutting rules.

## Finish

Always run from the repository root:

```shell
git diff --check
git status
```

Review the complete diff. Confirm no generated output, reports, databases, secrets, or local
configuration are staged. Report each command and exact outcome, including warnings, skipped
checks, sandbox limitations, and hosted checks that remain pending.
