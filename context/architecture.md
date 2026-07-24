# Architecture

```text
Native development:

Vue/Vite ──HTTP──▶ ASP.NET Core API
                       ├── Typed HttpClient ──▶ PokéAPI
                       └── EF Core ──────────▶ SQLite

Containerized development:

Browser ──HTTP :3000──▶ Nginx :8080 ──HTTP──▶ ASP.NET Core API :8080
                                                 ├── Typed HttpClient ──▶ PokéAPI
                                                 └── EF Core ──────────▶ SQLite named volume
```

The Vue application communicates only with the ASP.NET Core API. It does not call PokéAPI directly. The backend owns external API integration and does not expose PokéAPI models through its public API.

## Backend platform

- ASP.NET Core controllers define API endpoints.
- Built-in Problem Details and a centralized `IExceptionHandler` provide stable error responses.
- Unexpected exceptions are logged with request path and trace identifier.
- Built-in HTTP logging records method, path, response status, and duration without bodies, cookies, authorization headers, or external payloads.
- Strongly typed `PokeApi` options are validated during startup.
- `/health` reports process health without calling external services.
- OpenAPI and Swagger UI remain available only in Development.

Exception handling is registered before request logging and endpoint middleware so it can handle downstream failures consistently.

## Pokémon list vertical slice

- `PokemonController` validates public query parameters and delegates to `IPokemonListService`.
- Application owns the pagination contract, public list DTO, mapping, and use-case behavior.
- Infrastructure owns the typed `HttpClient`, PokéAPI JSON models, HTTP/deserialization failures, and `IMemoryCache`.
- External list responses are cached for 30 minutes by offset and limit; failures are never cached.
- Resource identifiers are parsed from URL path segments, and artwork URLs are generated from identifiers to avoid N+1 detail calls.
- Upstream failures map to safe 502 Problem Details; configured timeouts map to 504.
- Vue uses native `fetch` against `/api/pokemon`, while `usePokemonList` owns loading, cancellation, stale-response protection, and retry behavior.
- The route query owns one-based page state; Pinia is not used for server list state.

## Pokémon details vertical slice

- `PokemonController` delegates name-or-ID lookup to `IPokemonDetailsService`.
- Application validates and normalizes identifiers and owns the public measurement, type, ability, and named-stat contracts.
- Required stats are mapped by canonical name, never by external array position; missing or duplicate required stats are controlled upstream failures.
- Infrastructure extends the existing typed client and keeps details JSON models private.
- Successful details are cached for 24 hours by normalized identifier. Failures and 404 responses are not cached.
- PokéAPI 404 is distinct from upstream failure and becomes safe public 404 Problem Details.
- Vue cards use `RouterLink` to canonical-name routes.
- `/pokemon/:nameOrId` drives `usePokemon`, which owns loading, retry, not-found classification, cancellation, and stale-response protection without Pinia.

## Pokémon search vertical slice

- `GET /api/pokemon/search` returns the existing paginated list-item contract for partial canonical-name or exact positive-ID matches.
- Application owns query normalization and validation, exact/prefix/contains ranking, deterministic ID ordering, and pagination after filtering.
- Infrastructure loads controlled pages of lightweight `pokemon` resources through the existing typed client. It never calls individual details endpoints to build search results.
- A complete search index is cached in process for 24 hours under `pokeapi:pokemon:search-index`. A shared load lock avoids duplicate cold loads; failed or partial indexes are never cached.
- The Home route query owns both normalized search text and one-based page state. A 300 ms local debounce updates that route; new or cleared searches reset page 1 and pagination preserves the query.
- `usePokemonList` selects list or search requests and continues to own loading, retry, cancellation, and stale-response protection. Search results remain request-scoped server state and do not use Pinia.

## Persisted favorites vertical slice

- `FavoritesController` delegates to `IFavoritePokemonService`; controllers never access EF Core.
- Application owns contracts, structural validation, server timestamps, idempotent behavior, and the focused `IFavoritePokemonStore` boundary.
- Infrastructure owns `PokedexDbContext`, SQLite registration, entity configuration, migrations, and async persistence.
- SQLite stores one lightweight snapshot per unique Pokémon ID. Full details and raw PokéAPI data are not persisted.
- Explicit migrations initialize the database; `EnsureCreated` and automatic startup migration are not used.
- SQLite is authoritative. Pinia synchronizes server-confirmed state across list, search, details, and Favorites views without localStorage.
- Favorite controls use conservative updates and remain separate from card navigation.
- Without authentication, the application instance has one shared local collection.

## Container topology

- Multi-stage Docker builds keep the .NET SDK and Node.js toolchain out of runtime images.
- The backend runtime uses the official ASP.NET Core .NET 10 image, listens on internal HTTP port `8080`, and runs as the image-provided non-root application user.
- The frontend runtime uses Nginx on internal HTTP port `8080` and runs as the image-provided `nginx` user.
- The browser accesses only the frontend origin on host port `3000`. Nginx serves compiled Vue assets and proxies relative `/api`, `/health`, `/swagger`, and `/openapi` requests to the backend service.
- Vue Router history fallback applies only to frontend paths. API and platform paths never receive `index.html`.
- Compose publishes backend host port `8080` for direct local API and Swagger debugging.
- Backend configuration is supplied through Compose environment variables. Local Compose selects Development so Swagger and OpenAPI remain available; production deployments must use a non-Development environment.
- SQLite uses `Data Source=/app/data/pokedex.db`, with `/app/data` backed by the `pokedex-data` named volume. Database, WAL, and SHM files remain outside container writable layers and the repository.
- Migrations remain explicit. `docker compose run --rm backend-migrations` invokes the published API in a one-shot `--migrate` mode before normal startup. The application does not use `EnsureCreated` or migrate on each server start.
- Backend health remains a lightweight HTTP check of `/health` and does not call PokéAPI. Frontend health checks use the Nginx-only `/frontend-health` endpoint.
- Native `dotnet run` plus Vite development and the production-style Compose workflow are both supported.
- Local containers use plain HTTP. TLS termination is intentionally outside this local orchestration scope.

## Continuous integration topology

```text
Pull request / main push / manual dispatch
 ├── Backend
 ├── Frontend ──▶ Frontend E2E
 └── Backend + Frontend + Frontend E2E ──▶ Docker
```

- One GitHub Actions workflow exposes four stable, independent quality-gate names: Backend, Frontend, Frontend E2E, and Docker.
- Backend validation restores through `global.json`, checks formatting, builds Release output, and runs isolated unit and integration tests with TRX and coverage collection.
- Frontend validation restores through `package-lock.json`, then lints, type-checks, tests, and builds. Playwright runs separately because browser installation is heavier.
- Docker validation builds both runtime images without publishing them, applies explicit migrations to a run-specific named volume, and checks only deterministic health, favorites, documentation, and SPA routes.
- No required CI check calls live PokéAPI. Test doubles, browser interception, and smoke-test endpoint selection preserve the backend-only external integration boundary without introducing external availability risk.
- Diagnostic artifacts are limited to backend TRX files and failure-only Playwright reports/test results. Images, SQLite data, source copies, and build output are not uploaded.
- The workflow uses read-only repository permissions. Successful checks are intended as pull-request quality gates, while branch-protection configuration and merging remain owner-controlled.
