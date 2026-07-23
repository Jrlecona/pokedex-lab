# Architecture

```text
Vue
 │
 │ HTTP
 ▼
ASP.NET Core API
 │
 │ Typed HttpClient
 ▼
PokéAPI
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
