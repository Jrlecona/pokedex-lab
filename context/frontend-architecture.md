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
- Native `fetch` is used locally by `AppStatus` for the backend health check.
- Vite proxies relative `/api` and `/health` requests to the ASP.NET Core HTTPS development endpoint.

## Testing

- Vitest and Vue Test Utils cover components and route views without live services.
- Playwright runs a Chromium application smoke test.
- Browser-level health requests are intercepted in the basic end-to-end suite so it does not require the backend or PokéAPI.
