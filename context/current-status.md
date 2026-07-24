# Current Status

## Current phase

Phase 10, GitHub Actions Continuous Integration, is in progress.

## Active task

- Task: Add GitHub Actions continuous integration
- Branch: `feature/github-actions-ci`
- Status: Implemented and locally verified; GitHub-hosted validation pending
- Pull request: Pending

## Workflow jobs

- **Backend**: .NET restore, formatting, Release build, unit/integration tests, coverage collection, TRX artifacts, and repository hygiene
- **Frontend**: npm lockfile install, lint, type-check, unit/component tests, production build, and repository hygiene
- **Frontend E2E**: Chromium installation, deterministic Playwright scenarios, and failure-only diagnostics
- **Docker**: Compose validation, Buildx-cached image builds, explicit migrations, health-aware startup, deterministic smoke checks, and unconditional cleanup

The workflow runs for pull requests targeting `main`, pushes to `main`, and manual dispatch. It uses read-only repository permissions and cancels obsolete runs for the same ref.

## Local verification

- Workflow YAML parses successfully
- CI smoke script passes Bash syntax validation
- `dotnet restore Pokedex.slnx`
- `dotnet format Pokedex.slnx --verify-no-changes --no-restore`
- Release build with 0 warnings and 0 errors
- 74 backend unit tests passed with TRX and coverage output
- 52 backend integration tests passed with TRX and coverage output
- Node 24 dependency installation completed from `package-lock.json`
- Frontend lint and type-check passed
- 58 frontend unit/component tests passed
- Frontend production build passed
- 10 Chromium Playwright scenarios passed
- Compose configuration and both image builds passed
- A CI-named temporary SQLite volume applied the tracked migration and was removed by the cleanup trap
- The bounded smoke script passed against the healthy local Compose stack
- The full CI-named stack could not bind locally because the user's existing stack already owns ports `3000` and `8080`; it cleaned its temporary containers, network, and volume successfully
- `git diff --check` passed

## GitHub-hosted verification

The first pull-request run exposed missing production assets in the isolated Frontend E2E job. The Frontend job's `dist` directory is not shared across GitHub-hosted runners, so the E2E job now builds its own Vite preview assets before Playwright starts.

The correction is locally verified and awaiting a new hosted run. Phase 10 cannot be considered complete until Backend, Frontend, Frontend E2E, and Docker all pass on the hosted runner.

## Remaining work

- Commit and push the CI branch
- Create the pull request
- Monitor the real GitHub Actions workflow
- Fix any hosted-run failures on this branch
- Confirm all four required checks pass
- Obtain user review and merge approval

## Next recommended task

After Phase 10 is verified and merged, begin stabilization and release preparation. Do not treat it as a new numbered roadmap phase until scope is approved and documented.

## Last updated

July 23, 2026
