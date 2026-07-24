# ADR 0005: Containerize the Local Environment

## Context

Pokedex Lab has independent native .NET and Vite workflows plus a SQLite database. A reproducible full-stack local runtime must preserve backend-only PokéAPI access, explicit migrations, SPA navigation, and favorites across container recreation.

## Decision

Use Docker Compose with two long-running services:

- A multi-stage .NET 10 backend image publishes the API into the ASP.NET Core runtime image and listens on HTTP port `8080`.
- A multi-stage frontend image compiles Vue with Node 24 and serves only built assets from Nginx on HTTP port `8080`.

The browser uses the frontend origin. Nginx proxies relative `/api`, `/health`, `/swagger`, and `/openapi` paths to `http://backend:8080`, while other paths use Vue Router SPA fallback.

Store `/app/data/pokedex.db` in a named `pokedex-data` volume. Apply EF Core migrations explicitly with the published backend's one-shot `--migrate` command before starting the services. Do not use `EnsureCreated` or automatic server-start migrations.

Run both runtime containers as their official image-provided non-root users. Keep native `dotnet run` and Vite development available. Use plain HTTP locally; external deployment infrastructure owns TLS.

## Alternatives considered

- Vite development server in the runtime container: does not model production static hosting and retains Node tooling.
- Browser calls directly to the backend container hostname: Docker service names are not browser-resolvable and would require environment-specific frontend URLs and CORS.
- Bind-mounting the SQLite file: less portable and introduces host ownership and path differences.
- Automatic startup migrations: obscures schema operations and can create concurrency risk in future multi-instance deployments.
- A .NET SDK migration container: retains build tooling solely for a runtime database operation.

## Consequences

- Image builds are larger than highly specialized chiseled or distroless variants, but SQLite, health tooling, globalization, and local diagnostics remain straightforward.
- A migration command is required before first startup and after schema changes.
- Favorites survive container recreation and rebuilds until the named volume is deliberately removed.
- Swagger is available in local Compose because it selects Development; production deployments must select a non-Development environment.
- The official image families support the developer's Apple Silicon environment without a forced platform override.

## Future production considerations

A production deployment should supply environment-specific configuration, TLS termination, secret management when required, controlled migration execution, and a managed database if multi-user or multi-instance operation is introduced.
