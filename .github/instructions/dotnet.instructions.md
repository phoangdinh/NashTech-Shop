---
description: "C# and ASP.NET Core conventions for the NashTech Shop"
applyTo: "**/*.cs"
---
# C# / ASP.NET Core Conventions

- Target .NET 9, C# 13. Nullable reference types and implicit usings are enabled.
- File-scoped namespaces; one public type per file; `sealed` by default.
- Layering: `Domain` references nothing; `Application` references `Domain`;
  `Infrastructure` references `Application`; `Web` references `Application` + `Infrastructure`.
- Money is `decimal` with `HasPrecision(18, 2)` in EF Core configuration.
- Async all the way: suffix `Async`, accept and pass `CancellationToken`, never `.Result`/`.Wait()`.
- Read-only queries use `AsNoTracking()`; avoid N+1 by projecting with `Select` into DTOs.
- Controllers: constructor-inject services, return `IActionResult`, `[ValidateAntiForgeryToken]`
  on POST/PUT/DELETE, `[Authorize]` on anything non-public, explicit view models (no entity binding).
- Validate with DataAnnotations on view models plus domain guard clauses; throw
  `DomainException` for invariant violations, not `Exception`.
- Log with `ILogger<T>` and structured templates: `_logger.LogInformation("Order {OrderId} placed", id)`.
- No raw SQL string concatenation. Use LINQ or parameterized `FromSqlInterpolated`.
