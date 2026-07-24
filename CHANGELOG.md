# Changelog

All notable changes to this project will be documented in this file.

The format is based on Keep a Changelog, and the project follows Semantic Versioning.

## [Unreleased]

### Added

- Repository-local agent skills for scoped verification, safe runtime debugging, and full-stack
  vertical-slice delivery.
- Initial repository structure.
- .NET SDK and Node.js version configuration.
- Shared repository formatting and build settings.
- Backend foundation projects for API, Application, Domain, and Infrastructure.
- Unit and integration test projects.
- Health-check endpoint at `/health`.
- OpenAPI support for the ASP.NET Core API.
- Integration coverage for API startup and the health-check endpoint.
- Repository-wide branch and pull request workflow.
- Development-only Swagger UI backed by the built-in OpenAPI document.
- Vue 3 frontend foundation with TypeScript, Router, Pinia, Vitest, and Playwright.
- RFC 7807 Problem Details with centralized exception handling.
- Startup-validated strongly typed PokéAPI configuration.
- Paginated Pokémon list API with validation and stable public DTOs.
- Typed PokéAPI client with 30-minute in-memory list caching and safe upstream error mapping.
- Responsive Vue Pokémon grid with route-based pagination and complete loading, empty, and error states.
- Backend, frontend, and browser coverage for the first end-to-end vertical slice.
- Pokémon details API with name or ID lookup, explicit measurements, and stable type, ability, and stat contracts.
- Responsive Pokémon details page linked from list cards.
- Deterministic backend, component, composable, and browser coverage for the details vertical slice.
- Paginated Pokémon search API supporting partial canonical names and exact numeric IDs.
- Cached lightweight PokéAPI resource index for local search without detail-request fan-out.
- Debounced Vue search with URL-synchronized query and pagination state.
- Deterministic backend, component, composable, and browser coverage for the search vertical slice.
- SQLite-backed favorite persistence with an initial EF Core migration.
- Shared Favorites API with idempotent add and delete behavior.
- Pinia favorites state synchronized across list, search, details, and Favorites routes.
- Accessible favorite controls and a persisted Favorites page.
- Relational, integration, store, component, and browser coverage for favorites.
- Multi-stage .NET 10 backend and Node 24/Nginx frontend container images.
- Docker Compose orchestration with service health checks and health-aware startup.
- Persistent SQLite named volume with an explicit one-shot migration command.
- Nginx static SPA hosting and internal proxying for relative backend requests.
- GitHub Actions CI for backend, frontend, Playwright, and Docker validation.
- Diagnostic backend test and failure-only Playwright artifacts.
- Buildx-cached backend and frontend image builds without registry publishing.
- Isolated Compose migration, health, routing, and favorites smoke checks.
- Reusable, accessible inline SVG icons for all canonical Pokémon types, including compact and
  labeled presentation variants with an unknown-type fallback.

### Changed

- Expanded and consolidated agent guidance for the current .NET, Vue, EF Core, Docker, and CI
  architecture.
- Favorites are now ordered by ascending Pokémon number in the API and frontend.
- Replaced card and details favorite actions with accessible top-right heart controls.
- Health checks and structured request logging now form part of the backend platform baseline.
- The Vue interface now uses a responsive, accessible handheld Pokédex-inspired visual design.
- The Pokedex Lab wordmark now uses an original Pokémon-inspired CSS treatment without external font assets.
- Pokémon details now present types with reference-inspired colored symbols alongside their names.
