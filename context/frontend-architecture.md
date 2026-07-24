# Frontend Architecture

## Status

The Vue application foundation is implemented under `src/frontend/pokedex-web`.

## Established constraints

- Use Vue 3 with TypeScript and Vite.
- Use the Vue 3 Composition API.
- Use `<script setup lang="ts">`.
- Use Pinia for application state when state management is required.
- Keep components focused and reusable.
- Communicate only with the Pokedex ASP.NET Core API.
- Do not call PokéAPI directly from the frontend.

## Foundation structure

- Vue Router provides the Home and Not Found routes.
- Pinia is registered for future cross-route state, with no placeholder stores.
- Global styling uses a small token file and base stylesheet.
- Component-specific styles remain scoped.
- A focused native `fetch` API layer calls only the backend and normalizes Problem Details and network failures.
- Vite proxies relative `/api` and `/health` requests to the ASP.NET Core HTTPS development endpoint.

## Visual design

- The application shell evokes a handheld Pokédex through a red casing, indicator lights, and an inset data screen.
- The Pokedex Lab wordmark uses local CSS, system display fonts, stroke, and shadow effects rather than a downloaded proprietary logo font.
- Shared tokens define the device palette, screen surfaces, shadows, spacing, and accessible focus treatment.
- Cards, controls, loading/error states, details panels, and type badges share the same responsive visual language.
- A centralized typed map provides local inline SVG paths, labels, and colors for all canonical
  Pokémon types. `PokemonTypeBadge` exposes compact icon-only and labeled badge variants, preserves
  text or accessible names alongside color, and falls back safely for unknown types.

## Pokémon list

- `pokemonApi` requests the stable `/api/pokemon` contract.
- `usePokemonList` owns server-list state, cancellation, stale-response protection, and retry behavior.
- The Home route query owns the current page and supports refresh, back, and forward navigation.
- Page size remains fixed at 20 for the initial list.
- Pinia is intentionally not used for request-scoped Pokémon list state.
- Presentational card, grid, pagination, loading, and error components cover all user-facing states.

## Pokémon details

- Cards use semantic `RouterLink` navigation to `/pokemon/{canonicalName}`.
- The route parameter drives details loading and supports direct navigation, refresh, and reused-view parameter changes.
- `usePokemon` owns details server state, cancellation, stale-response protection, retry, and 404 classification.
- Pinia is intentionally not used for Pokémon details data.
- Focused type, ability, and stat components keep details text-readable and accessible; details use
  labeled type icons in the order supplied by the backend.

## Pokémon search

- The Home route query stores normalized `query` and one-based `page`, making search URLs refreshable and compatible with browser history.
- `PokemonSearch` maintains only local input text and emits normalized changes after a 300 ms debounce or immediate Enter submission.
- New and cleared searches reset pagination to page 1; search pagination preserves the active query.
- `usePokemonList` owns the unified normal-list/search request state, retry, cancellation, and stale-response protection.
- Search results are server state in the composable. Pinia is not used for them.
- Search loading, result-count, no-results, error/retry, and clear states reuse the established accessible UI patterns.

## Persisted favorites

- `useFavoritesStore` owns cross-route favorite snapshots and pending operations.
- The application shell initializes the store once; failed initialization can be retried without blocking other features.
- The backend SQLite database is authoritative. localStorage is not a persistence source.
- Add and remove actions conservatively update Pinia only after server confirmation.
- `FavoriteButton` is shared by cards and details. Both surfaces use its accessible icon-only
  variant as a top-right overlay.
- Card navigation and favorite actions remain separate interactive controls. The top-right heart
  button is never nested inside `RouterLink`.
- `/favorites` renders snapshots without details requests and covers loading, empty, error/retry, count, and removal states.

## Containerized runtime

- Node 24 is used only in the Docker build stage to produce the Vue `dist` assets.
- The production-style container serves those static assets with Nginx rather than a Vite or Node development server.
- Browser requests remain relative to the frontend origin. Nginx proxies `/api`, `/health`, `/swagger`, and `/openapi` internally to `http://backend:8080`.
- Nginx uses `try_files` SPA fallback for frontend routes such as `/pokemon/pikachu` and `/favorites`.
- Backend and platform proxy locations are declared separately, so API failures and 404 responses never fall back to the Vue application.
- `/frontend-health` verifies only Nginx and static-server availability.
- Native development continues to use Vite and its existing HTTPS backend proxy.

## Testing

- Vitest and Vue Test Utils cover components and route views without live services.
- Playwright covers list, details, search, favorites, persistence reload, route restoration, failure recovery, and not-found flows in Chromium.
- Browser-level `/api/pokemon` requests are intercepted so end-to-end tests require neither the backend nor PokéAPI.
