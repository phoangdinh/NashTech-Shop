# ADR-001: Layered Architecture for NashTech Shop

- **Status**: Accepted
- **Date**: 2026-08-17
- **Stories**: US-001 … US-010

## Context

The shop must stay testable and let the AI harness work stage by stage. Business rules such as
pricing, stock, and order totals must be unit-testable without a database or web host.

## Decision

Use four projects with a strict one-way dependency chain:

```
Web  ──►  Application  ──►  Domain
 │             ▲
 └──► Infrastructure ──┘
```

- `Domain`: entities, value objects, domain exceptions. No external package references.
- `Application`: use-case services, DTOs, abstractions (`IProductRepository`, `IUnitOfWork`).
- `Infrastructure`: EF Core `DbContext`, configurations, repository implementations, migrations.
- `Web`: ASP.NET Core MVC controllers, Razor views, jQuery assets, composition root.

## Alternatives Considered

| Option | Pros | Cons | Why not chosen |
|--------|------|------|----------------|
| Single MVC project | Fastest start | Business logic mixes with UI; hard to unit test | Fails the testing gate |
| Full Clean Architecture + CQRS + MediatR | Strong separation | Extra ceremony for a training-scale shop | Cost outweighs benefit for MVP |

## Consequences

- Controllers must not reference `DbContext`; the reviewer enforces this.
- Adding a use case touches Application + Infrastructure + Web, which is the intended shape.
- EF Core migrations live in `Infrastructure` and need `--startup-project src/NashTech.Shop.Web`.
