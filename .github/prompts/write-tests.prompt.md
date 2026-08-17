---
description: "Write unit and integration tests covering a US-### story's acceptance criteria"
argument-hint: "Story ID, e.g. US-004"
agent: "test-engineer"
---
Write tests for story ${input:story}.

1. List every acceptance criterion from [user stories](../../docs/requirements/user-stories.md).
2. Add unit tests for domain/application logic and integration tests for the controller path.
3. Include negative and boundary cases (invalid quantity, out of stock, unauthorized, empty cart).
4. Tag tests with `[Trait("Story", "${input:story}")]`.
5. Run `dotnet test` and report a `criterion | test | status` table.

Report defects instead of changing production code.
