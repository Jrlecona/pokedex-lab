---
name: pokedex-debug-local-runtime
description: Diagnose and safely resolve Pokedex Lab native-development or Docker runtime failures. Use for unhealthy services, HTTP 500 responses, missing SQLite tables, migration failures, stale frontend assets, proxy or SPA routing failures, occupied ports, and frontend-backend connectivity problems.
---

# Debug the Pokedex Lab Local Runtime

## Start with evidence

1. Confirm whether the user runs native .NET and Vite or Docker Compose.
2. Inspect the Git branch and working tree without changing them.
3. Reproduce the narrow failing request and capture its status and safe response.
4. Inspect process or container health and the relevant logs.
5. Form one evidence-backed hypothesis before changing code or runtime state.

Do not treat a healthy `/health` response as proof that EF migrations, PokéAPI integration, or
frontend proxying works.

## Diagnose Docker

Use read-only checks first:

```shell
docker compose ps
docker compose logs --tail=160 backend
docker compose logs --tail=160 frontend
docker compose config
```

Check:

- Host ports `3000` and `8080`.
- Backend `/health` and frontend `/frontend-health`.
- The failing relative path through `http://localhost:3000`.
- Whether Nginx proxies `/api`, `/health`, `/swagger`, and `/openapi`.
- Whether the served HTML references the asset hashes from the current build.

Do not stop, recreate, or remove the user's stack during diagnosis unless the requested fix
requires it.

## Recognize common failures

### `no such table: FavoritePokemon`

Confirm the backend log contains the SQLite exception. Inspect the migration source and Compose
volume configuration. Apply the tracked migration with:

```shell
docker compose run --rm backend-migrations
```

Do not use `EnsureCreated`, delete the database, or remove the named volume.

### Old UI after code changes

Compare the current Vite build asset hashes with the hashes served by Nginx. Rebuild and recreate
only the frontend when its container is stale:

```shell
docker compose build frontend
docker compose up -d --no-deps frontend
```

Ask the user to hard-refresh after confirming the new asset hash is served.

### Native Vite cannot reach the API

Confirm the backend HTTPS profile is running on the configured Vite proxy target. Check the exact
relative request, certificate behavior, and backend logs. Do not make Vue call PokéAPI or replace
relative URLs with machine-specific addresses.

### SPA route returns 404

Confirm the route is a frontend path and Nginx uses `try_files` fallback. API and platform routes
must never fall back to `index.html`.

### Port conflict

Identify the exact owner of the port. Do not terminate an unrelated process without approval.
Prefer reporting the conflict or using a task-specific port/project for verification.

## Verify the resolution

Re-run the exact failing request, then verify relevant health, persistence, proxy, refresh, and
navigation behavior. Confirm the working tree remains unchanged for runtime-only fixes. If code
changed, use `pokedex-verify-change` before handoff.

State the root cause, evidence, runtime actions, data impact, and any remaining risk. Never claim
data was preserved unless verified.
