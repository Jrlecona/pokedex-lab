# Changelog

All notable changes to this project will be documented in this file.

The format is based on Keep a Changelog, and the project follows Semantic Versioning.

## [Unreleased]

### Added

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

### Changed

- Health checks and structured request logging now form part of the backend platform baseline.
