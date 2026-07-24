# Architectural Decisions

## ADR-001

### Decision

Use ASP.NET Core instead of Next.js.

### Reason

The purpose of the project is to improve backend architecture skills.

---

## ADR-002

### Decision

Use Vue instead of React.

### Reason

Gain practical experience with the Vue ecosystem.

---

## ADR-003

### Decision

Use Clean Architecture Lite.

### Reason

Maintain separation of concerns without introducing unnecessary complexity.

### Rejected

- CQRS
- Event sourcing
- Microservices
- Kafka

---

## ADR-004

### Decision

Use built-in ASP.NET Core platform services for the backend baseline:

- Problem Details with `IExceptionHandler`
- Microsoft.Extensions.Logging and limited HTTP logging
- Startup validation for strongly typed `PokeApi` options
- Process-only health checks with no external dependencies

### Reason

These services provide consistent errors, diagnostics, and configuration safety without adding third-party infrastructure or coupling health checks to services that are not implemented yet.

---

## ADR-005

### Decision

The Vue application calls only the ASP.NET Core API. The Pokémon list uses native `fetch`, keeps pagination in the route query, and manages request state in a composable rather than Pinia.

### Reason

This preserves the backend integration boundary, browser navigation semantics, and a small dependency footprint.

---

## ADR-006

### Decision

The backend derives Pokémon identifiers from list resource URLs and generates official-artwork URLs without detail requests. Successful list responses are cached in process for 30 minutes by offset and limit.

### Reason

This avoids N+1 upstream requests while providing stable public DTOs and reducing repeated PokéAPI traffic.

---

## ADR-007

### Decision

Pokémon details use the canonical name in frontend routes. The backend accepts canonical names or positive numeric identifiers and returns height in decimetres/metres and weight in hectograms/kilograms.

Required stats are mapped by canonical name rather than source position. Successful details are cached in memory for 24 hours. Species descriptions and evolution chains remain separate future work.

### Reason

Readable routes, explicit units, named stat mapping, and isolated future endpoints keep the public contract stable and avoid ambiguous or order-dependent data.

---

## ADR-008

### Decision

Partial-name search filters a 24-hour cached lightweight PokéAPI resource index in the Application layer. Text matches rank exact, prefix, then contains results with stable ID ordering; numeric searches match an exact positive Pokémon ID.

Search text and pagination are encoded in Home route query parameters. A dependency-free local composable debounces typed input for 300 milliseconds, while request state remains in `usePokemonList` rather than Pinia. No fuzzy-search dependency is introduced.

### Reason

PokéAPI has no native partial-name search. A cached resource index avoids per-result detail calls, keeps matching deterministic, preserves shareable browser state, and adds no database or search-engine dependency.

---

## ADR-009

### Decision

Use EF Core with SQLite for one shared local favorites collection. Store only a lightweight Pokémon snapshot, enforce a unique Pokémon ID, and apply explicit tracked migrations instead of `EnsureCreated`.

Use Pinia for cross-route state, with the backend database as the source of truth and conservative server-confirmed updates.

### Reason

Favorites must survive frontend and backend restarts without adding authentication or production database infrastructure. SQLite provides relational constraints and migrations, while Pinia synchronizes confirmed state without treating localStorage as authoritative.

---

## ADR-010

### Decision

Use multi-stage Docker builds with official .NET 10 SDK and ASP.NET Core runtime images for the backend, Node 24 only for frontend compilation, and Nginx for non-root static Vue hosting and internal backend proxying.

Docker Compose connects the services, publishes frontend port `3000` and backend port `8080`, and stores SQLite data in a named volume mounted at `/app/data`. Migrations remain explicit through a one-shot published-application command. Native development remains supported, and local containers use HTTP without embedded TLS.

### Reason

This topology provides a reproducible production-style local runtime while keeping browser API URLs relative, build toolchains out of runtime images, SQLite data outside container layers, and existing architecture and migration boundaries intact.

---

## ADR-011

### Decision

Use one GitHub Actions CI workflow with separate Backend, Frontend, Frontend E2E, and Docker jobs on pull requests to `main`, pushes to `main`, and manual dispatch.

Grant only read access to repository contents. Use the npm lockfile cache and Docker Buildx GitHub Actions cache, build images without publishing, and isolate required checks from live PokéAPI. Keep branch-protection configuration manual.

### Reason

Stable, scoped jobs provide understandable pull-request quality gates and useful failure isolation without introducing deployment authority, secrets, external-service fragility, or disconnected workflow maintenance.

---

## ADR-012

### Decision

Use an inline SVG heart for icon-only favorite controls on Pokémon cards, with dynamic accessible
labels and `aria-pressed`. Keep the card action separate from its details link and retain the
shared component's text presentation on the details page.

### Reason

One reusable control preserves favorite-store behavior across routes, provides an accessible
compact card action, and avoids adding an icon dependency for a single symbol.
