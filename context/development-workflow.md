# Development Workflow

## Standard task lifecycle

```text
Task request
  → repository inspection
  → implementation plan
  → user approval
  → branch creation
  → implementation
  → tests and verification
  → documentation updates
  → diff review
  → commit
  → push
  → pull request
  → GitHub Actions checks
  → user review
  → corrections
  → user-approved merge
```

One active implementation branch at a time is preferred while the project is developed by one user and one agent.

## Roles

### User

The user acts as Tech Lead and:

- Approves implementation plans.
- Reviews pull requests.
- Approves merges.
- Makes architecture decisions.

### Codex

Codex acts as the pair-programming and implementation agent and:

- Inspects repository context.
- Proposes implementation plans.
- Creates dedicated branches.
- Implements the approved scope.
- Runs required tests and verification.
- Updates documentation.
- Creates Conventional Commits.
- Pushes task branches.
- Creates pull requests targeting `main`.
- Monitors GitHub Actions checks and fixes failures on the same branch.
- Addresses review feedback on the same branch and pull request.
- Never approves or merges its own work.

## Branch preparation

Run these commands before changing repository files:

```shell
git status
git switch main
git pull --ff-only origin main
git status
git switch -c <branch-name>
```

If the working tree is not clean, stop and report the existing changes. Do not discard or stash them without user approval.

Branch names must be lowercase, hyphen-separated, and use an approved prefix:

- `feature/`
- `fix/`
- `refactor/`
- `test/`
- `docs/`
- `chore/`

## Implementation

- Keep the implementation limited to the approved scope.
- Preserve established architecture boundaries.
- Do not modify unrelated files.
- Use a matching repository skill under `skills/` when it provides a relevant workflow.
- Add or update tests when behavior changes.
- Review `CHANGELOG.md` and `context/current-status.md` for every implementation pull request.
- Update other context, architecture, roadmap, ADR, and README documentation when relevant.

## Verification

Run the commands that apply to the changed areas.

Use `skills/pokedex-verify-change/SKILL.md` to select the complete verification matrix for mixed,
persistence, Docker, CI, or documentation changes.

### Backend

```shell
dotnet restore
dotnet build Pokedex.slnx
dotnet test Pokedex.slnx
dotnet format Pokedex.slnx --verify-no-changes
```

### Frontend

```shell
npm ci
npm run lint
npm run type-check
npm run test:unit
npm run build
```

### End-to-end

When applicable:

```shell
npm run test:e2e
```

### Repository

```shell
git diff --check
git status
git diff
```

Do not mark a task completed if any required verification command fails.

## Pull request

After successful verification:

1. Review the final diff.
2. Stage only relevant files.
3. Commit using a Conventional Commit message.
4. Push the dedicated branch.
5. Create a pull request targeting `main`.
6. Wait for Backend, Frontend, Frontend E2E, and Docker checks to pass.
7. Address failures on the same branch and push corrections.
8. Return the pull request and workflow-run URLs for user review.

Each pull request must document:

- Summary
- Scope
- Implementation details
- Tests
- Verification results
- Documentation updates
- Screenshots for UI changes
- Known limitations
- Follow-up work

If GitHub CLI or authentication is unavailable, push the branch if possible, provide the exact pull request title and complete pull request body, and clearly state that the pull request was not created.

Codex must never approve or merge its own pull request. Corrections requested during review remain on the same task branch and pull request.

The user reviews and merges only after all required GitHub Actions checks pass. Branch protection should require the stable Backend, Frontend, Frontend E2E, and Docker checks, but repository settings remain manually controlled by the owner.

After the user confirms the pull request was merged, the next task begins by switching to `main`, pulling `origin/main` with `--ff-only`, confirming a clean working tree, and creating a new dedicated branch.
