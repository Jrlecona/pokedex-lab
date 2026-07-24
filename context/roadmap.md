# Roadmap

## Phase 1: Repository Foundation

**Status:** Completed

---

## Phase 2: Backend Foundation

- API
- Application
- Domain
- Infrastructure

**Status:** Completed

---

## Phase 3: Vue Application

**Status:** Completed

---

## Phase 4: Backend Platform Baseline

- Problem Details
- Centralized exception handling
- Health checks
- Typed startup-validated configuration
- Structured request logging

**Status:** Completed

---

## Phase 5: Pokémon List

- Paginated backend list endpoint
- Isolated typed PokéAPI integration
- In-memory list caching
- Vue list, route pagination, and user-facing states
- Unit, integration, component, and end-to-end tests

**Status:** Completed

---

## Phase 6: Pokémon Details

- Name and numeric ID backend lookup
- Stable details, measurement, type, ability, and stat contracts
- Details caching and distinct 400/404/upstream failures
- Route-driven Vue details page and card navigation
- Unit, integration, component, and end-to-end tests

**Status:** Completed

---

## Phase 7: Search

- Partial canonical-name and exact numeric-ID search
- Stable ranking and paginated public API response
- Cached lightweight PokéAPI search index
- Debounced Vue search with URL and pagination synchronization
- Loading, result, no-results, clear, and retry states
- Unit, integration, component, and end-to-end tests

**Status:** Completed

---

## Phase 8: Favorites

- EF Core and SQLite persistence with an initial migration
- One shared local collection because authentication is not implemented
- Lightweight snapshots with unique Pokémon IDs
- Idempotent Favorites API
- Pinia synchronization across list, search, details, and Favorites view
- Unit, relational, integration, component, and end-to-end tests

**Status:** Completed

---

## Phase 9: Docker

- Multi-stage .NET 10 backend image with non-root ASP.NET Core runtime
- Multi-stage Node 24 and Nginx frontend image with non-root static runtime
- Nginx SPA fallback and internal backend proxy
- Compose health-aware orchestration and documented local ports
- Explicit EF Core migration command
- Persistent SQLite named volume
- Health, routing, runtime-user, and persistence verification

**Status:** Completed

---

## Phase 10: GitHub Actions

- Backend formatting, Release build, tests, and diagnostics
- Frontend lint, type-check, unit tests, and production build
- Chromium Playwright validation
- Compose validation and Buildx-cached image builds
- Isolated migration and deterministic container smoke checks
- Minimal permissions, bounded timeouts, artifacts, and unconditional cleanup

**Status:** In progress — locally verified; GitHub-hosted pull-request run pending

---

## Post-MVP

Potential initiatives after the core roadmap is complete:

- Stabilization and release preparation
- Accessibility and UI quality review
- Security and dependency review
- Observability improvements
- Deployment planning
- Species and evolution features
- Optional AI capability

These initiatives are not started and require separate scope approval.
