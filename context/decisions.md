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
