---
description: "CI/CD and Azure deployment conventions"
applyTo: ".github/workflows/**,infra/**,Dockerfile"
---
# DevOps Conventions

- Pin action versions (`actions/checkout@v4`), never `@master`.
- Least privilege `permissions:` per workflow; deployment jobs need `id-token: write` for OIDC.
- Never reference a secret in a workflow `run:` echo; pass via `env:` only.
- Build once, deploy the same artifact to every environment.
- Database changes deploy as an idempotent script:
  `dotnet ef migrations script --idempotent -o migrate.sql`, applied before the app swap.
- Production deployments require a GitHub Environment with a required reviewer.
- Every deployment must be revertible: keep the previous artifact and use slot swap for prod.
