# Current Status

## Current phase

Phase 9, Docker and Local Container Orchestration, is complete. Phase 10, GitHub Actions, is next.

## Active task

- Task: Containerize Pokedex Lab
- Branch: `feature/docker-local-environment`
- Status: Implemented and verified
- Pull request: Pending

## Completed work

- Repository, backend, frontend, Pokémon list, details, search, and persisted favorites vertical slices
- Multi-stage backend image using official .NET 10 SDK and ASP.NET Core runtime images
- Release publish with only runtime output copied into the backend image
- Backend execution as the official image-provided non-root `app` user
- Lightweight HTTP backend health check against `/health`
- Multi-stage frontend image using Node 24 for compilation and Nginx for static runtime hosting
- Frontend execution as the official image-provided non-root `nginx` user
- Vue Router SPA fallback with separate backend proxy locations
- Relative `/api`, `/health`, `/swagger`, and `/openapi` proxying to the internal backend service
- Compose orchestration on frontend host port `3000` and backend host port `8080`
- Health-aware frontend dependency on the backend
- Explicit one-shot published-application migration command
- SQLite named volume mounted at `/app/data`
- Verified favorites persistence across container recreation and backend image rebuild
- Container topology ADR and Docker/native workflow documentation
- Root and frontend Docker build-context exclusions

## Container verification

- Docker Desktop 4.41.2 with Engine 28.1.1 and Compose 2.35.1
- Docker engine architecture: `linux/arm64`
- `docker compose config` and the tools-profile configuration validate
- Backend and frontend images build successfully
- Backend and frontend containers become healthy
- Frontend root, query, details, favorites, and unknown SPA routes return HTML successfully
- Backend health, Swagger, OpenAPI, Pokémon list, details, search, and favorites return successful responses
- `/api` 404 responses remain Problem Details and never receive SPA fallback
- Static JavaScript uses the correct content type
- Backend container runs as UID/GID `1654`; frontend runs as UID/GID `101`
- Backend runtime contains no SDK; frontend runtime contains no Node executable
- Backend image size: 440 MB
- Frontend image size: 92.2 MB
- SQLite database, WAL, and SHM files remain in `pokedex-lab_pokedex-data`

## Automated verification

- `dotnet restore`
- `dotnet build Pokedex.slnx`
- `dotnet test Pokedex.slnx`
- `dotnet format Pokedex.slnx --verify-no-changes`
- `npm ci`
- `npm run lint`
- `npm run type-check`
- `npm run test:unit`
- `npm run build`
- `npm run test:e2e`
- `docker version`
- `docker compose version`
- `docker compose config`
- `docker compose build`
- `docker compose run --rm backend-migrations`
- `docker compose up -d`
- `docker compose ps`
- Deterministic HTTP smoke and SQLite persistence checks
- `git diff --check`

The backend suite contains 74 unit tests and 52 integration tests. The frontend contains 58 unit/component tests and 10 Playwright scenarios.

## Remaining work

- Create and review the Docker pull request
- Implement Phase 10 GitHub Actions after this pull request is merged
- Expand resilience only when a later feature requires it
- Define a cloud deployment target in a future phase

## Next recommended task

After this pull request is reviewed and merged, begin Phase 10: GitHub Actions on a new dedicated branch.

## Last updated

July 23, 2026
