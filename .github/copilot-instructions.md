# NashTech Shop — Agent Instructions

Online sales website (e-commerce) built end-to-end with an AI agent harness covering
requirements → design → coding → testing → deployment.

## Stack

| Layer | Technology |
|-------|------------|
| Web | ASP.NET Core 9 MVC (Razor views) |
| Client | jQuery 3.x + Bootstrap 5, unobtrusive validation, AJAX for cart/search |
| Domain/Application | C# class libraries (`NashTech.Shop.Domain`, `NashTech.Shop.Application`) |
| Data | EF Core 9, SQL Server (LocalDB for dev, Azure SQL for cloud) |
| Tests | xUnit + FluentAssertions + Moq (unit), WebApplicationFactory (integration) |
| CI/CD | GitHub Actions → Azure App Service |

## Repository Layout

```
docs/            requirements, ADRs, test plans, runbooks
src/             application projects
tests/           unit + integration test projects
.github/         agent harness, workflows
```

## Delivery Workflow

Every change follows the harness pipeline. Do not skip stages.

1. **Requirements** — `requirements-analyst` writes/updates `docs/requirements/`.
2. **Design** — `solution-architect` records decisions in `docs/adr/`.
3. **Implement** — `implementer` writes code in `src/`.
4. **Test** — `test-engineer` writes tests in `tests/`; all must pass.
5. **Review** — `code-reviewer` gates quality and security.
6. **Deploy** — `devops-engineer` owns workflows and Azure infrastructure.

Use the `/sdlc-pipeline` skill or the `delivery-orchestrator` agent to run the full loop.

## Non-negotiables

- Never commit secrets. Configuration comes from `appsettings.json` + user-secrets locally,
  and App Service settings / Key Vault in Azure.
- All money values use `decimal`, never `double` or `float`.
- All user input is validated server-side even when validated client-side.
- Every new behaviour ships with tests. A feature is not done until `dotnet test` passes.
- Prefer async EF Core APIs (`ToListAsync`, `SaveChangesAsync`) with `CancellationToken`.

## Commands

```powershell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/NashTech.Shop.Web
dotnet ef migrations add <Name> --project src/NashTech.Shop.Infrastructure --startup-project src/NashTech.Shop.Web
```
