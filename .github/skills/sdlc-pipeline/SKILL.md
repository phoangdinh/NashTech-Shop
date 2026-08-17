---
name: sdlc-pipeline
description: "Run the full SDLC harness for a NashTech Shop feature — requirements, architecture, implementation, testing, review, and deployment — with quality gates between stages. Use when the user asks to build a feature end to end, run the delivery pipeline, or take an idea from requirement to deployment."
argument-hint: "Feature idea or US-### story ID"
---

# SDLC Pipeline

End-to-end delivery loop for the online sales website. Each stage has an owner, an input,
an artifact, and a gate that must pass before the next stage starts.

## Stages

| # | Stage | Agent | Artifact | Gate |
|---|-------|-------|----------|------|
| 1 | Requirements | `requirements-analyst` | `docs/requirements/user-stories.md` | Every story has Given/When/Then criteria |
| 2 | Design | `solution-architect` | `docs/adr/`, `docs/design/` | ADR recorded, layering respected |
| 3 | Implement | `implementer` | code in `src/` | `dotnet build` succeeds |
| 4 | Test | `test-engineer` | tests in `tests/` | `dotnet test` passes, all criteria covered |
| 5 | Review | `code-reviewer` | review report | Verdict = APPROVE |
| 6 | Deploy | `devops-engineer` | workflow run | CI green, rollback documented |

## How to Run

1. Create a todo list with the six stages for the requested feature.
2. Run each stage by delegating to its agent (subagent), or by running the matching prompt:
   `/capture-requirements` → `/implement-story` → `/write-tests` → `/release-gate`.
3. Pass the previous stage's output forward as context. Never start a stage whose input is missing.
4. If a gate fails, return to the owning stage with the specific findings. After two failed
   loops on the same stage, stop and escalate to the user.

## Templates

- Story row: `US-### | Epic | As a <role> I want <goal> so that <benefit> | GIVEN … WHEN … THEN … | P1`
- ADR: [template](./templates/adr-template.md)
- Test plan row: `US-### | Test name | Type (unit/integration) | Status`

## Definition of Done

- All acceptance criteria for the story have passing tests.
- No blocking findings from `code-reviewer`.
- Migrations generated and reviewed.
- Deployment workflow succeeded for the target environment, with rollback documented.
