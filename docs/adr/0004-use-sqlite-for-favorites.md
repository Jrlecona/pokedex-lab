# ADR 0004: Use SQLite for Favorites

## Context

Favorites must survive frontend and backend restarts. The project has no authentication, user model, or production database infrastructure.

## Decision

Use EF Core 10 with SQLite for one shared local favorites collection. Persist a lightweight snapshot containing Pokémon ID, canonical name, display name, artwork URL, and UTC creation time. Enforce a unique Pokémon ID and evolve the schema through explicit tracked migrations.

Pinia synchronizes server-confirmed favorite state across frontend routes. The backend database, not localStorage, is authoritative.

## Alternatives considered

- `localStorage`: browser-specific and bypasses backend persistence.
- JSON file: lacks relational constraints, migrations, and safe concurrent writes.
- PostgreSQL: suitable for larger multi-user deployments but excessive for this local phase.
- SQL Server: adds platform and operational overhead without a current requirement.

## Consequences

- Local persistence is simple and survives process restarts.
- SQLite has limited schema-alteration support; later migrations may rebuild tables.
- One collection is shared until authentication introduces ownership.
- A future provider can replace SQLite behind the Application persistence abstraction.
