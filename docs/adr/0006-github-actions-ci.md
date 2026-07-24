# ADR 0006: Use GitHub Actions for Continuous Integration

## Context

Pokedex Lab has independent .NET, Vue, Playwright, and Docker verification paths. Pull requests need repeatable quality gates that match local commands without publishing artifacts or depending on PokéAPI availability.

## Decision

Use one GitHub Actions workflow with four stable jobs:

- **Backend** restores through `global.json`, verifies formatting, builds Release output, and runs unit and integration tests.
- **Frontend** restores through `package-lock.json`, lints, type-checks, runs unit/component tests, and builds production assets.
- **Frontend E2E** installs only Chromium and runs Playwright after Frontend succeeds.
- **Docker** runs after source checks, validates Compose, builds both images with Buildx, applies explicit migrations, and executes bounded container smoke checks.

Run the workflow for pull requests targeting `main`, pushes to `main`, and manual dispatch. Cancel obsolete runs for the same ref.

Required tests do not call live PokéAPI. Backend tests use test doubles, Playwright intercepts browser requests, and Docker smoke tests use health, favorites, API documentation, and SPA routes.

Set top-level GitHub token permissions to `contents: read`. Build images without pushing or registry authentication. Cache npm downloads by lockfile and Docker build layers through the GitHub Actions cache.

Upload backend TRX files for diagnostics and Playwright reports/test results only on browser-test failure. Always remove CI-specific Compose containers and volumes.

Branch protection should manually require Backend, Frontend, Frontend E2E, and Docker. The workflow does not modify repository settings.

## Alternatives considered

- One sequential job: simpler YAML but slower feedback and weaker failure isolation.
- Multiple workflow files: separates concerns but complicates trigger consistency and required-check management for this small repository.
- Live PokéAPI smoke tests: closer to production integration but creates an unreliable external availability dependency.
- Publishing validation images: unnecessary for CI and would require registry credentials and write permissions.
- Running all Playwright browsers: adds cost without a current cross-browser requirement.

## Consequences

- Pull requests receive clear backend, frontend, browser, and container quality gates.
- Docker work waits for source validation, reducing wasted build resources.
- GitHub-hosted execution remains the final authority; local validation cannot fully prove workflow behavior.
- Diagnostic artifacts expire after seven days and are not deployment assets.
- Deployment and release automation remain separate future decisions with their own permissions and controls.
