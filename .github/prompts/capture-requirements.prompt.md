---
description: "Turn a feature idea into US-### user stories with acceptance criteria in docs/requirements"
argument-hint: "Feature idea, e.g. 'product search with filters'"
agent: "requirements-analyst"
---
Capture requirements for: ${input:feature}

Read [PRD](../../docs/requirements/prd.md) and [user stories](../../docs/requirements/user-stories.md) first.

Produce:
1. New or updated `US-###` rows with Given/When/Then acceptance criteria and priority.
2. Non-functional requirements that apply to this feature.
3. Assumptions and open questions, clearly separated from confirmed requirements.

Do not write code or design the solution.
