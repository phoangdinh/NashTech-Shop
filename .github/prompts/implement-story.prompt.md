---
description: "Implement one US-### user story across domain, application, infrastructure and web layers"
argument-hint: "Story ID, e.g. US-004"
agent: "implementer"
---
Implement story ${input:story}.

1. Read the story in [user stories](../../docs/requirements/user-stories.md) and its design doc in `docs/design/`.
2. Restate the acceptance criteria you will satisfy.
3. Implement Domain → Application → Infrastructure → Web, following the repository conventions.
4. Add an EF Core migration if the schema changed.
5. Run `dotnet build` and `dotnet test`, and report the result.

Stop and ask if the design is missing or contradicts the story.
