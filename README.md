# NashTech Shop

Online sales website built end-to-end with an AI **agent harness**: requirements → design →
implementation → testing → review → deployment.

## Agent Harness

| File | Role |
|------|------|
| [.github/copilot-instructions.md](.github/copilot-instructions.md) | Always-on project rules (stack, layout, non-negotiables) |
| [.github/instructions/](.github/instructions) | Scoped rules: C#, Razor/jQuery, tests, DevOps |
| [.github/agents/](.github/agents) | Specialists: analyst, architect, implementer, test engineer, reviewer, devops, orchestrator |
| [.github/prompts/](.github/prompts) | Slash commands for single tasks |
| [.github/skills/sdlc-pipeline/SKILL.md](.github/skills/sdlc-pipeline/SKILL.md) | The full delivery loop with gates |

### How to use it

1. `/sdlc-pipeline build product search with category filter` — runs all six stages, or
2. drive stages manually:
   - `/capture-requirements` → stories in [user-stories.md](docs/requirements/user-stories.md)
   - `/implement-story US-004`
   - `/write-tests US-004`
   - `/release-gate`
3. Or select the **Delivery Orchestrator** agent in the chat agent picker and describe the feature.

## Solution Layout

```
src/NashTech.Shop.Domain          entities, invariants (no dependencies)
src/NashTech.Shop.Application     use cases, DTOs, abstractions
src/NashTech.Shop.Infrastructure  EF Core DbContext, queries, migrations
src/NashTech.Shop.Web             ASP.NET Core MVC + jQuery front-end
tests/NashTech.Shop.UnitTests     xUnit + FluentAssertions + Moq
tests/NashTech.Shop.IntegrationTests  WebApplicationFactory + SQLite
docs/                             PRD, user stories, ADRs, runbooks
```

Layering is enforced by [ADR-001](docs/adr/ADR-001-layered-architecture.md).

## Getting Started

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/NashTech.Shop.Web   # migrates + seeds in Development
```

Then open `/Products` for the catalogue slice (US-001, US-002, US-003).

Local database defaults to LocalDB; override with user-secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:ShopDb" "<value>" --project src/NashTech.Shop.Web
```

## CI/CD

[ci.yml](.github/workflows/ci.yml) builds, tests, publishes the app and an idempotent
`migrate.sql`. [deploy.yml](.github/workflows/deploy.yml) applies migrations, deploys to the
Azure App Service staging slot, smoke-tests `/health`, and swaps to production on approval.
Setup and rollback steps: [deployment runbook](docs/runbooks/deployment.md).
