---
description: "Run the pre-deployment gate: build, tests, security review, and release readiness checklist"
agent: "code-reviewer"
---
Run the release gate for the current working tree.

1. `dotnet build -warnaserror` and `dotnet test`.
2. Layering and OWASP Top 10 review of changed files.
3. Confirm configuration has no secrets and required App Service settings are documented.
4. Confirm pending EF Core migrations are safe and backward compatible.
5. Output the verdict block (APPROVE / CHANGES REQUESTED) with blocking and non-blocking findings.
