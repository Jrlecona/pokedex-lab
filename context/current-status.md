# Current Status

## Current phase

Post-MVP stabilization and developer workflow refinement. This is not a new numbered roadmap
phase.

## Active task

- Task: Strengthen agent guidance and add repository-local skills
- Branch: `docs/agent-guidance-skills`
- Status: Implemented and locally verified
- Pull request: Pending

## Implementation

- `AGENTS.md` reflects the current ASP.NET Core, .NET 10, C#, Vue, TypeScript, Vite, EF Core,
  SQLite, Docker, GitHub Actions, and PokéAPI architecture.
- Durable repository policy remains in `AGENTS.md`; detailed procedures use progressive disclosure
  through repository skills.
- `pokedex-verify-change` selects backend, frontend, Playwright, persistence, Docker, CI, and
  documentation verification.
- `pokedex-debug-local-runtime` provides evidence-first native and Docker diagnosis while
  protecting user-owned containers and SQLite data.
- `pokedex-add-vertical-slice` guides stable ASP.NET Core-to-Vue features with isolated PokéAPI
  integration and complete boundary testing.
- Each skill includes valid `SKILL.md` frontmatter and generated `agents/openai.yaml` interface
  metadata.

## Verification

- All three skills passed the skill-creator `quick_validate.py` validator
- Skill UI metadata and repository paths were reviewed
- Architecture guidance matches the current project references
- Markdown fences and template placeholders were checked
- `git diff --check` passed

## Remaining work

- Commit and push the task branch
- Create a pull request targeting `main`
- Confirm required GitHub Actions checks pass
- Obtain user review and merge approval

## Next recommended task

Forward-test the new skills during real project work and refine only where their guidance proves
incomplete or inefficient.

## Last updated

July 24, 2026
