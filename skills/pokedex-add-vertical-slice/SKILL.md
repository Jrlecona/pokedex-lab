---
name: pokedex-add-vertical-slice
description: Plan and implement a complete Pokedex Lab feature across ASP.NET Core .NET 10, C#, PokéAPI integration, Vue 3, TypeScript, and Vite. Use for new Pokémon endpoints and UI workflows such as species, evolution, moves, abilities, filters, or other backend-to-frontend vertical slices.
---

# Add a Pokedex Lab Vertical Slice

## Establish the contract

1. Read the analogous implemented slice and its tests before designing files.
2. Define the user behavior, public endpoint, stable JSON contract, validation, and failure states.
3. Decide whether the feature needs lightweight list data or detail requests. Avoid N+1 PokéAPI
   calls.
4. Keep the public model independent of PokéAPI response shapes and persistence entities.
5. Do not add abstractions, dependencies, or state libraries without a current requirement.

## Implement the backend boundary

Preserve this flow:

```text
Controller → Application use case and contract → Infrastructure implementation → PokéAPI/SQLite
```

- Keep controllers limited to HTTP validation, delegation, and response mapping.
- Put use-case behavior, normalization, ranking, mapping, and public DTOs in Application.
- Put typed HTTP models, serialization, caching, EF Core, and external failures in Infrastructure.
- Use async APIs, dependency injection, and cancellation end to end.
- Reuse centralized Problem Details, typed `HttpClient`, options validation, and caching patterns.
- Cache only complete successful results. Distinguish validation, not-found, upstream, timeout,
  cancellation, and unexpected failures.
- Add OpenAPI metadata when the public endpoint changes.

## Implement the frontend boundary

Use the existing native-fetch API layer against a relative backend path.

- Add or update strict TypeScript models matching the stable backend JSON contract.
- Keep request-scoped server state in a composable.
- Use Pinia only when state must synchronize across routes.
- Keep route-owned search, pagination, or identifiers in Vue Router.
- Keep views responsible for orchestration and components focused on presentation.
- Provide loading, empty, error, retry, not-found, stale-response, and image-fallback behavior as
  applicable.
- Preserve direct navigation, refresh, browser history, keyboard use, visible focus, accessible
  names, and semantic interaction boundaries.
- Never call PokéAPI from Vue.

## Test the slice

Add focused coverage at each changed boundary:

- Application unit tests for validation, mapping, ordering, cancellation, and failures.
- Infrastructure tests with deterministic HTTP handlers or isolated relational SQLite.
- API integration tests for status codes, Problem Details, contracts, and cancellation where
  practical.
- Vue API, composable, component, and route-view tests for observable states.
- Playwright scenarios with intercepted backend requests; never depend on live PokéAPI.

Avoid brittle snapshots, complete SVG assertions, arbitrary delays, shared databases, and
execution-order dependencies.

## Document and verify

Update `CHANGELOG.md` and `context/current-status.md`. Update architecture, frontend architecture,
PokéAPI notes, repository structure, roadmap, README, or ADRs only when the change affects them.

Use `pokedex-verify-change` to run every applicable backend, frontend, end-to-end, persistence,
Docker, and repository check. Report local verification, pull-request creation, and hosted CI as
separate statuses.
