# 17 — Deployment Strategy

> Draft v0.1 · Phase 0 close-out · [Index](README.md) · Depends on ADR-009, 010 (Accepted), 013, 014, 020 (Proposed). Region: **East US**.

## 1. Environments

| | dev | staging | prod |
|---|---|---|---|
| Purpose | Integration of `main`, engineer testing | Prod-like verification, E2E, ZAP, demos | Learners |
| Deploy trigger | Every merge to `main` | Every merge to `main` (after dev) | Manual approval by the owner |
| Container Apps | web/api/worker **min 0** replicas, scale to zero | min 0 (web min 1 during test runs) | web min 1 / max 3, api min 1 / max 3, worker min 1 / max 1 |
| Azure SQL | Serverless, **auto-pause on** (ADR-006) | Serverless, auto-pause on | Serverless, **auto-pause off**, min capacity set |
| Redis (ADR-013/014) | Smallest tier (shared with staging, separate DB index) | Shared with dev | Dedicated smallest tier |
| Front Door + WAF | No (direct Container Apps ingress) | No | Yes, **from Phase 4 / R0** (D-15 = A); Container Apps ingress with managed certificate before that |
| Auth0 tenant | `alquimio-dev` | `alquimio-staging` | `alquimio-prod` (custom domain `login.alquimio.net`) |
| Data | Synthetic only | Synthetic + copied published content (no PII) | Real |
| Hostnames | `dev.alquimio.net` | `staging.alquimio.net` | `www.alquimio.net` (apex `alquimio.net` → 301 to `www`) |

## 2. Resource naming & tagging

`{type}-alq-{env}-{region}[-{suffix}]`, for example `ca-alq-prod-eus-web`, `sql-alq-prod-eus`, `kv-alq-prod-eus`.
Tags on every resource: `env`, `module`, `owner`, `costCenter=alquimio` (NFR-COST-02).

## 3. Infrastructure as Code (Bicep + azd)

```
infra/
  main.bicep                 # composes modules per environment
  main.{dev,staging,prod}.bicepparam
  modules/
    containerapps-env.bicep  # environment + Log Analytics link
    containerapp.bicep       # reused for web, api, worker
    sql.bicep                # server (Entra-only auth) + database + backup settings
    storage.bicep            # blob, soft delete, versioning, GRS for media container
    keyvault.bicep           # RBAC mode, purge protection
    redis.bicep
    frontdoor.bicep          # prod only; WAF policy
    monitoring.bicep         # App Insights, alerts, action group, dashboards
    budget.bicep             # $250 / $500 / $1,000 alerts (Q-12)
    identity.bicep           # user-assigned managed identities + role assignments
```

- Azure Verified Modules are used where available.
- Pipeline runs `az bicep lint` and **what-if** on every PR touching `infra/`.
- **No secrets in parameter files.** Secrets are created in Key Vault, and apps reference them by Key Vault reference.

## 4. CI/CD pipeline (GitHub Actions)

```mermaid
flowchart LR
  PR[Pull request] --> CI[CI: build, lint, typecheck,<br/>unit + integration tests, coverage,<br/>architecture + authz matrix tests,<br/>OpenAPI diff, i18n parity, axe,<br/>dependency + secret scan, IaC what-if]
  CI -->|merge to main| IMG[Build & sign images<br/>push to registry]
  IMG --> DEV[Deploy dev<br/>migrations → new revision]
  DEV --> STG[Deploy staging]
  STG --> VER[Smoke + E2E (Playwright)<br/>ZAP baseline, header checks]
  VER --> APR{Owner approval}
  APR --> PROD[Deploy prod<br/>new revision at 0 % traffic]
  PROD --> SMK[Prod smoke on revision URL]
  SMK --> SHIFT[Shift 100 % traffic]
```

- **Authentication to Azure:** OIDC workload identity federation; GitHub environments `dev`, `staging` and `prod` with protection rules (prod requires the owner's approval).
- **Images:** one image per app, tagged with the git SHA; the same image is promoted across environments (build once).
- **Database migrations:** an idempotent migration bundle runs as a Container Apps **job** before the new revision takes traffic. Migrations must be backwards-compatible with the previous revision (expand → migrate → contract).
- **Actions pinned by commit SHA** (T-12).

## 5. Branching & release

- **Trunk-based development:** short-lived branches, PR required, at least one human review plus ECC reviewer agents, conventional commits, squash merge.
- Branch protection on `main`: required checks (doc 18 §6), linear history, no force push.
- Releases tagged `vX.Y.Z` when prod traffic shifts; release notes generated from conventional commits.
- **Feature flags** (FR-PLT-07) let unfinished modules ship dark, so deployment is decoupled from release.

## 6. Rollback

| Failure | Action | Time |
|---|---|---|
| Bad app revision | Shift traffic back to the previous Container Apps revision | < 5 min |
| Bad feature | Disable the feature flag | < 1 min |
| Bad migration | Forward-fix (migrations are backwards-compatible); PITR restore as last resort (ADR-020) | 15 min – 4 h |
| Infrastructure drift | Re-run `azd provision` from `main` | < 30 min |

## 7. DNS & certificates

| Record | Target |
|---|---|
| `www.alquimio.net` | Front Door endpoint (managed certificate) |
| `alquimio.net` (apex) | Front Door, with a 301 redirect to `www` |
| `login.alquimio.net` | Auth0 custom domain (CNAME) |
| `labs.alquimio.net` | Front Door → static lab sandbox origin (Phase 5) |
| `dev.` / `staging.alquimio.net` | Container Apps ingress (managed certificates) |
| SPF, DKIM, DMARC TXT records | Azure Communication Services email domain |

## 8. Operations runbook (owner as ops lead, Q-14) — outline

1. **Alerts** (low-noise): availability < 99.5 % over 1 h, 5xx rate > 1 % over 10 min, p95 latency > 800 ms over 15 min, budget thresholds, dead-lettered outbox messages.
2. **Daily (5 min):** check the dashboard and budget.
3. **Weekly:** dependency updates (Dependabot PRs), review security findings.
4. **Quarterly:** restore drill (NFR-BCK-03), secret rotation check, price-table review (ADR-018).
5. **Runbook pages** created in Phase 1: rollback, failed migration, Auth0 outage (login unavailable → banner; public content keeps working), budget alert response.

## 9. Mobile app delivery (R2, D-03a = B)

Built and submitted with Expo Application Services (EAS) or an equivalent CI pipeline; detailed in an R2 revision of this document.
App-store developer accounts (Apple, Google) are an R2 dependency for the owner.
