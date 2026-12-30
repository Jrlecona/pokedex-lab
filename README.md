# Pokedex Lab!

Pokedex Lab is a learning-focused full-stack application built with:

- ASP.NET Core and .NET 10
- C#
- Vue 3
- TypeScript
- Vite
- PokéAPI
- AI-assisted development with Codex

## Project goals

The project is intended to practice:

- ASP.NET Core Web API development
- Vue 3 Composition API
- External API integration
- Clean Architecture principles
- Caching and resilience
- Automated testing
- Git-based development workflows
- Responsible use of coding agents

## Repository structure

```text
src/backend/      .NET backend projects
src/frontend/     Vue frontend application
tests/backend/    Backend automated tests
tests/frontend/   Frontend and end-to-end tests
docs/             Architecture and development documentation
context/          Project context for developers and agents
skills/           Reusable project-specific agent workflows
```

The frontend and backend foundations and the Pokémon list, details, search, and persisted favorites vertical slices are present. The `context/` directory contains the current project overview, status, roadmap, architecture, integration notes, and architectural decisions.

## Run locally without Docker

Install a .NET 10 SDK compatible with [global.json](global.json) and Node.js 24, as specified in [.nvmrc](.nvmrc). Start both terminals in the repository root.

### Terminal 1 — API

Trust the local HTTPS development certificate and apply the SQLite migrations before starting the API. Reapply migrations after pulling changes that add a migration.

```shell
dotnet dev-certs https --trust
dotnet tool restore
dotnet ef database update \
  --project src/backend/Pokedex.Infrastructure \
  --startup-project src/backend/Pokedex.Api
dotnet run --project src/backend/Pokedex.Api --launch-profile https
```

In the Development environment:

- Swagger UI is available at <https://localhost:7191/swagger>.
- The built-in OpenAPI document is available at <https://localhost:7191/openapi/v1.json>.
- The health check is available at <https://localhost:7191/health>.

Swagger UI and the OpenAPI document are not exposed in Production.

### Terminal 2 — Vue

If you use nvm, run `nvm use` from the repository root to select Node.js 24. Then install the locked dependencies and start Vite:

```shell
cd src/frontend/pokedex-web
npm ci
npm run dev
```

Open <http://localhost:5173> and keep both terminals running. Vite forwards `/api` and `/health` to <https://localhost:7191>. If Favorites reports a missing table, run the migration command above against the same SQLite database the API uses.

### Backend platform configuration

The API uses built-in ASP.NET Core Problem Details and centralized exception handling. Unexpected failures return a generic `application/problem+json` response with a trace identifier; internal exception details are not returned to clients.

The PokéAPI client is configured through:

```json
{
  "PokeApi": {
    "BaseUrl": "https://pokeapi.co/api/v2/",
    "TimeoutSeconds": 10
  }
}
```

Configuration can be overridden through standard ASP.NET Core sources, including environment variables such as `PokeApi__BaseUrl` and `PokeApi__TimeoutSeconds`. Startup fails when the base URL is not an absolute HTTP/HTTPS URI or the timeout is outside 1–120 seconds.

The configuration drives a typed PokéAPI client used by the Pokémon list feature. The `/health` endpoint remains process-only and does not call external services.

### Pokémon list endpoint

`GET /api/pokemon` returns stable frontend-facing Pokémon models. It accepts:

- `page`: optional one-based page number; default `1`, minimum `1`
- `pageSize`: optional page size; default `20`, minimum `1`, maximum `100`

Example:

```shell
curl --insecure "https://localhost:7191/api/pokemon?page=2&pageSize=10"
```

Invalid pagination returns HTTP 400 Problem Details. PokéAPI network and response failures return HTTP 502; configured timeouts return HTTP 504. Successful upstream list responses are cached in memory for 30 minutes by offset and limit.

### Pokémon details endpoint

`GET /api/pokemon/{nameOrId}` accepts a canonical name or positive numeric identifier. Names are case-insensitive and normalized before the backend calls PokéAPI.

```shell
curl --insecure "https://localhost:7191/api/pokemon/pikachu"
curl --insecure "https://localhost:7191/api/pokemon/25"
```

The response contains stable Pokémon identity, official artwork, ordered types and abilities, hidden-ability information, and six named base stats. Measurements include explicit source and display units:

- Height: decimetres and metres
- Weight: hectograms and kilograms

Invalid identifiers return HTTP 400 Problem Details, missing Pokémon return HTTP 404, upstream failures return HTTP 502, and timeouts return HTTP 504. Successful details are cached in memory for 24 hours by normalized identifier; failures and not-found responses are not cached.

### Pokémon search endpoint

`GET /api/pokemon/search` searches canonical Pokémon names by case-insensitive partial match or finds an exact positive Pokédex number. It accepts:

- `query`: required search text or positive numeric ID, trimmed and normalized to lowercase, maximum 100 characters
- `page`: optional one-based result page; default `1`, minimum `1`
- `pageSize`: optional page size; default `20`, minimum `1`, maximum `100`

```shell
curl --insecure "https://localhost:7191/api/pokemon/search?query=pika"
curl --insecure "https://localhost:7191/api/pokemon/search?query=25"
curl --insecure "https://localhost:7191/api/pokemon/search?query=char&page=2&pageSize=10"
```

Text results rank exact names first, then names beginning with the query, then other containing names; IDs provide stable ordering within each group. Numeric searches match only the exact ID. Pagination is applied after matching, and no matches return HTTP 200 with an empty paginated result. Invalid queries return HTTP 400 Problem Details.

The backend builds a lightweight searchable index from controlled pages of the PokéAPI resource list and caches only a complete index for 24 hours. It does not fetch details for individual search results.

### Persisted favorites

Favorites use Entity Framework Core and a local SQLite database. The default connection string is `Data Source=pokedex.db` under `ConnectionStrings:PokedexDatabase`. Override it through standard ASP.NET Core configuration such as `ConnectionStrings__PokedexDatabase`. Runtime `.db`, `.db-wal`, and `.db-shm` files are ignored by Git.

Follow the [local API startup steps](#terminal-1--api) to apply migrations.

Create future tracked migrations with:

```shell
dotnet ef migrations add <MigrationName> \
  --project src/backend/Pokedex.Infrastructure \
  --startup-project src/backend/Pokedex.Api \
  --output-dir Persistence/Migrations
```

The application does not use `EnsureCreated` or automatically apply migrations at startup.

Favorites are one shared local collection because authentication is not implemented. SQLite stores only the Pokémon ID, canonical name, display name, artwork URL, and server-assigned creation time. PokéAPI remains authoritative.

- `GET /api/favorites` returns favorites ordered by ascending Pokémon number.
- `GET /api/favorites/{pokemonId}` returns one favorite or 404 Problem Details.
- `POST /api/favorites` returns 201 when created and 200 when already saved.
- `DELETE /api/favorites/{pokemonId}` returns 204 whether or not it existed.

To reset development data, stop the API and remove its SQLite database plus matching WAL/SHM files, then reapply migrations. This permanently deletes local favorites, so back up the database first if its data matters.

## Run with Docker

Docker provides a production-style local environment while the native .NET and Vite workflows remain available.

### Prerequisites

- Docker Desktop or a compatible Docker Engine
- Docker Compose v2

Verify both:

```shell
docker version
docker compose version
```

### Build and start

Build the backend and frontend images:

```shell
docker compose build
```

Apply the tracked EF Core migrations to the named SQLite volume:

```shell
docker compose run --rm backend-migrations
```

Migrations are explicit: normal backend startup does not run migrations and never uses `EnsureCreated`.

Start the services:

```shell
docker compose up -d
docker compose ps
```

Local URLs:

- Frontend: <http://localhost:3000>
- Frontend health: <http://localhost:3000/frontend-health>
- Backend: <http://localhost:8080>
- Backend health: <http://localhost:8080/health>
- Swagger UI: <http://localhost:8080/swagger>
- OpenAPI: <http://localhost:8080/openapi/v1.json>

The browser calls relative frontend-origin paths. Nginx proxies `/api`, `/health`, `/swagger`, and `/openapi` to the internal backend service; Vue never calls PokéAPI directly. Local Compose runs the backend in Development so Swagger is available. Production deployments should use a non-Development environment.

### Logs, rebuild, and shutdown

```shell
docker compose logs -f
docker compose logs -f backend
docker compose up -d --build
docker compose down
```

`docker compose down` removes containers and the Compose network but keeps favorites in the `pokedex-data` named volume. A later `docker compose up -d` or image rebuild reuses that data.

To permanently reset containerized favorite data:

```shell
docker compose down --volumes
docker compose run --rm backend-migrations
docker compose up -d
```

Warning: `docker compose down --volumes` permanently deletes the SQLite favorites database in the named volume.

### Troubleshooting

- If the backend reports `no such table: FavoritePokemon`, stop the stack and run `docker compose run --rm backend-migrations`, then start it again.
- If a service is not healthy, inspect `docker compose ps` and `docker compose logs <service>`.
- If port `3000` or `8080` is occupied, stop the conflicting local process before starting Compose.
- Direct Vue routes such as `/pokemon/pikachu` and `/favorites` are served through Nginx SPA fallback. Paths under `/api` never use that fallback.
- Do not delete the named volume when normal container recreation or rebuild persistence is desired.

## Continuous integration

GitHub Actions validation is defined in `.github/workflows/ci.yml`. It runs for pull requests targeting `main`, pushes to `main`, and manual workflow dispatches.

The workflow exposes four stable checks suitable for branch protection:

- **Backend** restores with `global.json`, verifies formatting, builds in Release, runs unit and integration tests with TRX and coverage collection, and checks repository hygiene.
- **Frontend** restores from `package-lock.json`, lints, type-checks, runs unit/component tests, builds production assets, and checks repository hygiene.
- **Frontend E2E** installs only Playwright Chromium and runs the deterministic browser suite against Vite preview.
- **Docker** validates Compose, builds both images without publishing, applies migrations to a CI-specific SQLite volume, starts the stack, runs bounded smoke checks, and always removes its containers and volume.

Backend TRX files are retained for seven days. Playwright reports and test results are retained for seven days only when the E2E job fails. Docker images, SQLite databases, build output, and dependency caches are not uploaded as artifacts.

Required CI paths do not call live PokéAPI. Backend tests use test doubles, Playwright intercepts browser API requests, and Docker smoke tests call only health, favorites, Swagger/OpenAPI, and static SPA routes.

Local equivalents are:

```shell
dotnet restore Pokedex.slnx
dotnet format Pokedex.slnx --verify-no-changes --no-restore
dotnet build Pokedex.slnx --configuration Release --no-restore
dotnet test Pokedex.slnx --configuration Release --no-build
```

```shell
nvm use
cd src/frontend/pokedex-web
npm ci
npm run lint
npm run type-check
npm run test:unit
npm run build
npm run test:e2e
```

```shell
docker compose --profile tools config
docker compose build
docker compose run --rm backend-migrations
docker compose up -d --no-build
scripts/ci/docker-smoke-test.sh
docker compose down
```

Recommended `main` branch protection should require **Backend**, **Frontend**, **Frontend E2E**, and **Docker**. Branch-protection settings remain a manual repository-owner responsibility.

## Frontend development

Follow the [local startup guide](#run-locally-without-docker) to start both applications.

The home page requests `/api/pokemon` through that proxy and displays a responsive card grid. Its search field waits 300 milliseconds after typing before requesting `/api/pokemon/search`. Search and pagination state use `/?query=pika&page=1`; new and cleared searches reset to page 1, while pagination preserves the query. Refresh and browser back/forward restore both values. The Vue application never calls PokéAPI directly.

Favorite controls on cards and details use a shared Pinia store backed by SQLite through the Favorites API. `/favorites` renders stored snapshots without detail requests. The backend database—not localStorage—is authoritative.

Each card links to `/pokemon/{name}`. The route supports direct navigation and refresh, displays explicit metric measurements, types, abilities, and base stats, and provides dedicated loading, not-found, retry, and image-fallback states.

The frontend uses a responsive handheld Pokédex-inspired design. Its title lettering is an original CSS treatment built from local system fonts, colored stroke, and shadow effects; it does not download or bundle a proprietary Pokémon logo font.

Frontend verification commands:

```shell
npm run lint
npm run type-check
npm run test:unit
npm run test:e2e
npm run build
```

Backend verification from the repository root:

```shell
dotnet restore
dotnet build Pokedex.slnx
dotnet test Pokedex.slnx
dotnet format Pokedex.slnx --verify-no-changes
```
