---
description: "Testing conventions for unit and integration tests"
applyTo: "tests/**"
---
# Testing Conventions

- xUnit + FluentAssertions + Moq. Integration tests use `WebApplicationFactory<Program>`.
- Naming: `Method_Scenario_ExpectedResult`. One logical assertion per test.
- Arrange/Act/Assert with blank lines between sections.
- Use `[Theory]` + `[InlineData]` for boundary values instead of copy-pasted tests.
- Test data via builders (`new ProductBuilder().WithPrice(10m).Build()`), never shared mutable statics.
- Integration tests get an isolated SQLite in-memory database per test class; seed explicitly.
- Never assert on log output or private members.
- Each test references the story it covers: `[Trait("Story", "US-001")]`.
