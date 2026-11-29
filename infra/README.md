# infra — Azure infrastructure (Bicep + azd)

**Purpose:** one environment (`dev`, `staging`, `prod`) per deployment, in East US (ADR-010, doc 17). Stories ST-1.04 (core),
ST-1.05 (apps and data), ST-1.06 (budget and cost tags). **Scope today is validate-only (D-26):** `what-if` and
`azd provision --preview`; nothing is deployed without the owner's approval.

| File | Contents |
|---|---|
| `main.bicep` | Subscription scope: resource group `rg-alq-{env}-eus`, per-environment settings, the modules below, subscription budget |
| `main.bicepparam` | The only parameter file (azd reads one); values come from the azd/CI environment, **never committed** |
| `modules/core.bicep` | ST-1.04: identities (web, api, worker, migrate), Key Vault (RBAC, purge protection), Log Analytics + App Insights (Entra-only ingestion), Storage (no shared keys, soft delete 14 d, versioning) |
| `modules/apps.bicep` | ST-1.05: container registry, Container Apps environment, web (public) / api (internal) / worker (no ingress), SQL serverless (Entra-only), Redis (Entra auth) |
| `modules/budget.bicep` | ST-1.06: monthly budget $1,000 with alerts at 25/50/100 % ($250/$500/$1,000) |
| `bicepconfig.json` | Linter: security rules as errors |
| `scripts/Test-Infrastructure.ps1` | Validation harness: lint, secret scan, what-if per environment with assertions |

Globally unique names (Key Vault, Storage, registry, SQL, Redis) end in a stable 5-character suffix
(`uniqueString(subscription, environment)`), e.g. `kv-alq-dev-eus-xxxxx`.

All modules are Azure Verified Modules pinned to exact versions (R-7, `docs/engineering/DEPENDENCIES.md`), with AVM
telemetry off. Their production defaults (Premium SKUs, 3 replicas, zone redundancy, closed networks) are overridden for the
MVP budget; every override is in `main.bicep` `settings` or the module call.

## Per environment (doc 17 §1)

| | dev | staging | prod |
|---|---|---|---|
| Replicas web / api / worker | 0–1 / 0–1 / 0–1 | 0–1 / 0–1 / 0–1 | 1–3 / 1–3 / 1–1 |
| Worker | **On demand** (0 replicas; `az containerapp update --min-replicas 1` while testing), so the free SQL offer lasts | Working days 08:00–20:00 (Mexico City), cron scaler | Always on |
| SQL | Serverless GP 0.5–1 vCore, auto-pause 60 min, **free offer** | Auto-pause 60 min | Auto-pause **off** |
| Backups / storage | Local / LRS | Local / LRS | Geo / GRS |
| Log retention | 30 d, 1 GB/day cap | 30 d, 1 GB/day cap | 90 d |

## Environment values (azd)

```bash
azd env new dev --subscription <subscription id> --location eastus
azd env set ALQUIMIO_SQL_ADMIN_OBJECT_ID <Entra group object id>   # SQL admins; the migrate identity joins this group
azd env set ALQUIMIO_SQL_ADMIN_LOGIN <group display name>
azd env set ALQUIMIO_SQL_ADMIN_PRINCIPAL_TYPE Group
azd env set ALQUIMIO_BUDGET_EMAILS <email>[,<email>]                # budget alerts (ST-1.06)
```

The values live in `.azure/<env>/.env` (git-ignored). None of them is a secret; the emails are personal data and therefore
never committed.

## Validate (no changes in Azure)

```bash
pwsh infra/scripts/Test-Infrastructure.ps1               # lint + secrets + what-if for dev, staging, prod
pwsh infra/scripts/Test-Infrastructure.ps1 -SkipWhatIf   # offline: lint + secrets only
azd provision --preview                                  # azd's plan for the selected environment
```

The harness uses placeholders for the SQL administrator and the budget email unless the environment provides them, so it
needs no personal data. **`azd provision` / `azd up` need the owner's approval (D-26).**

## Not yet here

| Item | Story |
|---|---|
| Real images, revisions, migration job, OIDC from GitHub | ST-1.08 |
| Custom domains and managed certificates (`dev.`, `staging.`, `www.alquimio.net`) | ST-1.08 (DNS records at GoDaddy, P-13) |
| Database users for the identities: `CREATE USER … FROM EXTERNAL PROVIDER` for api and worker, `ALTER ROLE alquimio_app ADD MEMBER` (A-47), and a check that they hold no other role (ST-1.12 L12). Adding the `migrate` identity to the SQL admin group is a Microsoft Entra (Graph) step, not Bicep: owner runbook | ST-1.08 migration job |
| Alerts, dashboards, OpenTelemetry | ST-1.27 |
| Communication Services (email) | ST-1.22 |
| Front Door + WAF | Phase 4 (D-15) |

## Known limits (accepted for the MVP, decision log §26)

- No VNet: Key Vault, Storage, SQL and Redis keep public endpoints with Entra/RBAC-only access, TLS 1.2 and audit logs to
  Log Analytics; SQL allows the "Azure services" rule (any Azure tenant can reach the endpoint, not authenticate). Exit:
  VNet + private endpoints with Front Door in Phase 4.
- Placeholder image on port 80; real ports (web 3000, api 8080) and `/health` probes come with the images in ST-1.08.
- The managed resource group of the Container Apps environment and its auto-created resources are untagged (platform-owned).
- Azure Cache for Redis Basic is on Microsoft's retirement path (Azure Managed Redis replaces it): confirm that a Basic C0
  can still be created before the first real provision (what-if does not prove it).
