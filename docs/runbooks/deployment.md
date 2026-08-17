# Deployment Runbook — Azure App Service

## Required GitHub configuration

| Type | Name | Purpose |
|------|------|---------|
| Secret | `AZURE_CLIENT_ID` | OIDC federated app registration |
| Secret | `AZURE_TENANT_ID` | Entra tenant |
| Secret | `AZURE_SUBSCRIPTION_ID` | Target subscription |
| Secret | `AZURE_SQL_CONNECTION_STRING` | Used only to apply `migrate.sql` |
| Variable | `AZURE_WEBAPP_NAME` | App Service name |
| Variable | `AZURE_RESOURCE_GROUP` | Resource group name |

Environments `staging` and `production` must exist in GitHub; `production` requires a reviewer.

## One-time Azure setup

```powershell
az group create -n rg-nashtech-shop -l southeastasia
az appservice plan create -g rg-nashtech-shop -n plan-nashtech-shop --sku P1v3 --is-linux
az webapp create -g rg-nashtech-shop -p plan-nashtech-shop -n app-nashtech-shop --runtime "DOTNETCORE:9.0"
az webapp deployment slot create -g rg-nashtech-shop -n app-nashtech-shop --slot staging
az sql server create -g rg-nashtech-shop -n sql-nashtech-shop --admin-user shopadmin --admin-password <prompted>
az sql db create -g rg-nashtech-shop -s sql-nashtech-shop -n NashTechShop --service-objective S1
```

Set the runtime connection string as an App Service setting (never in source):

```powershell
az webapp config connection-string set -g rg-nashtech-shop -n app-nashtech-shop `
  --settings ShopDb="<value>" --connection-string-type SQLAzure
```

Federated credential for GitHub OIDC (subject `repo:<org>/<repo>:environment:staging` and `:production`)
must be added to the app registration used by `AZURE_CLIENT_ID`.

## Release procedure

1. Merge to `main` → CI builds, tests, publishes `webapp` artifact + `migrate.sql`.
2. Deploy workflow applies migrations, deploys to the `staging` slot, and smoke-tests `/health`.
3. Run Deploy manually with `environment: production` to swap staging into production.

## Rollback

- Immediate: `az webapp deployment slot swap ... --slot staging --target-slot production` again to swap back.
- Artifact-based: re-run Deploy against the previous successful CI run id.
- Database: migrations are additive; destructive changes require a reviewed down-script before release.
