# 21 — Project Backlog

> Draft v0.1 · Phase 0 close-out · [Index](README.md) · **Scope of this version: Phase 1 (Foundations & Walking Skeleton)**, broken down from the approved `/ecc:plan`.
> Later phases are added as epics are planned. Owners: **E1** = backend/infrastructure engineer, **E2** = web/identity engineer.
> Estimates are **ideal engineer-days** with Claude Code + ECC. Every acceptance criterion (AC) becomes at least one automated test named with the story ID (doc 18 §1).

## 1. Epics

| Epic | Name | Release | Stories |
|---|---|---|---|
| EP-01 | Foundations | R0/R1 | ST-1.01 … ST-1.13, ST-1.24 … ST-1.28 |
| EP-02 | Identity & Profile | R0/R1 | ST-1.14 … ST-1.23 |
| — | Spikes | Phase 1 | SP-1 … SP-4 |
| — | Phase gate | Phase 1 | ST-1.29 |

## 2. Phase 1 stories

### Plan step 1 — Repository & conventions

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.01 | Monorepo layout and `CLAUDE.md` with conventions and commands | NFR-MNT-03, ADR-001/003 | Folders as in plan step 1; `CLAUDE.md` lists build/test commands and ECC gates; README explains setup | E1+E2 | 2 | P-01 |
| ST-1.02 | .NET baseline: solution, central package management, nullable, analyzers as errors | NFR-MNT-01, ECC `csharp` rules | `dotnet build` passes with warnings-as-errors; one sample test runs | E1 | 1 | ST-1.01 |
| ST-1.03 | Web baseline: pnpm workspaces, strict TS, ESLint (incl. no literal strings in JSX), Prettier, Vitest | NFR-I18N-01, ECC `typescript` rules | `pnpm lint`, `typecheck`, `test` pass; a JSX literal string fails lint | E2 | 1 | ST-1.01 |

### Plan step 2 — Infrastructure as code

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.04 | Core resources: managed identities, Key Vault (RBAC, purge protection), Log Analytics + App Insights, Storage (soft delete, versioning) | NFR-SEC-02, NFR-BCK-02, ADR-020 | `azd provision` creates dev; what-if clean; no secrets in parameters | E1 | 2 | ST-1.01 |
| ST-1.05 | Apps & data: Container Apps env + web/api/worker, SQL serverless (Entra-only auth, auto-pause per env), Redis. **Front Door + WAF moved to Phase 4 (D-15 = A)**; prod uses Container Apps ingress with managed certificate until then | ADR-006/009/013/014, NFR-SCAL-02 | dev, staging, prod provisioned in East US; API ingress internal; prod SQL auto-pause off | E1 | 2 | ST-1.04 |
| ST-1.06 | Budgets and cost tags | NFR-COST-01/02, Q-12 | Alerts at $250/$500/$1,000 reach the owner; every resource tagged | E1 | 0.5 | ST-1.04 |

### Plan step 3 — CI/CD

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.07 | PR pipeline with the required checks in doc 18 §6 | NFR-SEC-02/06, doc 18 | A PR with a failing test, a leaked fake secret, or a vulnerable package is blocked | E1 | 2 | ST-1.02/03 |
| ST-1.08 | Delivery pipeline: OIDC to Azure, build once, dev → staging → owner approval → prod, migration job, revision traffic shift | ADR-010, doc 17 §4/6 | Merge reaches staging in < 15 min; prod needs approval; rollback to previous revision < 5 min (rehearsed) | E1 | 2.5 | ST-1.05/07 |

### Plan step 4 — API skeleton

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.09 | API host: module registration, Problem Details (localized), OpenAPI 3.1 + generated TS client, health checks, rate limiting | doc 16 §2, NFR-OBS-01 | `/health/ready` checks DB and Key Vault; errors follow RFC 9457 in es-419/en; 429 with `Retry-After`; TS client generated in CI | E1 | 2 | ST-1.02 |
| ST-1.10 | Architecture tests: module boundaries, endpoints must declare a policy | NFR-MNT-02, ADR-001/015 | A cross-module reference or an undeclared endpoint fails the build | E1 | 1 | ST-1.09 |
| ST-1.11 | Persistence: DbContext per module, `iam` and `platform` schemas (doc 15), migration bundle | doc 15, ADR-006 | Migrations apply on a clean Testcontainers DB; constraints from doc 15 §3 tested | E1 | 2 | ST-1.09 |
| ST-1.12 | Append-only audit log | NFR-AUD-01, ADR-019, T-07 | Audit writes on admin actions; app SQL user cannot UPDATE/DELETE audit rows (grant test) | E1 | 1 | ST-1.11 |
| ST-1.13 | Outbox + worker dispatcher with idempotent handlers, retries, dead-letter alert | ADR-016 | Event persisted atomically with business change; handler runs once per message under retry; dead-letter raises an alert | E1 | 2.5 | ST-1.11 |

### Plan step 5 — Identity (Auth0 + BFF)

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.14 | Auth0 tenants (dev/staging/prod), connections GitHub, Google, Microsoft, email; `login.alquimio.net`; es-419/en login pages; MFA for staff | ADR-005, FR-IAM-01, NFR-AUTH-02 | Each connection signs in on staging; login pages localized; staff test user challenged for MFA | E2 | 1.5 | SP-1 |
| ST-1.15 | BFF login, callback, logout; encrypted server-side session in Redis; CSRF protection | ADR-014, NFR-AUTH-04, T-02/T-03 | No token reachable from browser JS (test); cookie flags HttpOnly/Secure/SameSite; CSRF test fails without anti-forgery token | E2 | 3 | ST-1.14 |
| ST-1.16 | API JWT validation and just-in-time user provisioning | ADR-014/015, T-01 | Wrong issuer/audience/expired token → 401; first call creates exactly one `UserProfile` even under concurrent requests | E1 | 1.5 | ST-1.11, ST-1.14 |
| ST-1.17 | Authorization: role claims from DB (60 s cache), named policies, `amr=mfa` for staff, matrix harness (`authz-matrix.yaml`) | ADR-015, NFR-AUTH-03, T-04/T-05/T-06 | Every endpoint present in the matrix; all cells pass; role change effective ≤ 60 s | E1 | 2.5 | ST-1.16 |

### Plan step 6 — Profile, compliance & communications

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.18 | Profile and preferences (`GET/PATCH /me`) + settings page | FR-IAM-02/03 | Locale/theme changes persist and apply immediately; ETag/If-Match enforced | E1+E2 | 2 | ST-1.17, ST-1.24 |
| ST-1.19 | 18+ attestation and consent (terms, privacy, optional emails), blocking the app until done | FR-IAM-06/08, T-16 | Without attestation or current consent, protected endpoints return the matching Problem Details; consent records carry policy version | E1+E2 | 2 | ST-1.18 |
| ST-1.20 | Data-subject requests: submit, admin queue, status updates, email on completion | FR-IAM-04 (manual, Q-16), ADR-019 | Request idempotent by key; only PlatformAdmin sees the queue; completion audited and emailed | E1+E2 | 2 | ST-1.19, ST-1.22 |
| ST-1.21 | Role administration (API + minimal admin UI) with last-PlatformAdmin guard | FR-IAM-05, T-06 | Assign/revoke audited; removing the last PlatformAdmin is rejected; non-admins get 403 | E1+E2 | 2 | ST-1.17 |
| ST-1.22 | Transactional email (Azure Communication Services), localized templates, SPF/DKIM/DMARC | FR-PLT-03, R-24 | Test email in both locales delivered; DMARC record passes validation | E1 | 1.5 | ST-1.05 |
| ST-1.23 | Sign-up abuse protection | FR-PLT-10, T-09, D-18 | Cloudflare Turnstile bot challenge on sign-up (secret in Key Vault, A-27); rate limits on auth-adjacent endpoints verified | E2 | 1 | ST-1.14 |

### Plan step 7 — Web skeleton

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.24 | App shell: `/es` (es-419) and `/en` routing, language switcher mapping to the equivalent page, dark/light themes, layout, "hello learner" page | FR-PLT-01/02, NFR-I18N-02 | Both locales and themes render; switcher keeps the page; `hreflang` present | E2 | 3 | ST-1.03 |
| ST-1.25 | CSP per route class + security headers | ADR-013, NFR-SEC-03/04, T-15 | Hash-based CSP on static pages, nonce on `/me`; `/me` sends `private, no-store`; header tests pass | E2 | 1.5 | ST-1.24 |
| ST-1.26 | i18n parity, pseudo-locale build and axe-core in CI | NFR-I18N-01/05, NFR-A11Y-01 | Missing key fails CI; pseudo-locale shows no truncation on the shell; axe reports 0 serious/critical | E2 | 1 | ST-1.24 |

### Plan step 8 — Observability & operations

| ID | Story | Traces to | Acceptance criteria | Owner | Est. | Depends |
|----|-------|-----------|---------------------|-------|-----:|---------|
| ST-1.27 | OpenTelemetry in web, API and worker with PII redaction; dashboards; low-noise alerts; first runbook pages | NFR-OBS-01/02/04, doc 17 §8 | One trace spans web → API → SQL; a log containing an email is redacted (test); test alert reaches the owner | E1 | 2.5 | ST-1.09, ST-1.24 |
| ST-1.28 | Feature flags (DB-backed) with admin endpoints | FR-PLT-07 | A flagged route is hidden for learners and visible for the configured role | E1 | 1 | ST-1.17 |

### Plan step 9 — Spikes (time-boxed; output is an ADR update, not production code)

| ID | Question | Updates | Owner | Est. | Note |
|----|----------|---------|-------|-----:|------|
| SP-1 | Auth0 plan: 500 MAU, staff MFA, `amr` claim, custom domain, localization, attack protection | ADR-005, ADR-015, doc 23 | E2 | 2 | **First task of Phase 1**: gates ST-1.14 |
| ~~SP-2~~ | Hybrid retrieval: SQL full-text + VECTOR vs Azure AI Search | ADR-006 | — | — | **Moved to Phase 5 (D-15 = A)**: runs once published content exists |
| ~~SP-3~~ | `Microsoft.Extensions.AI` passthrough of caching, usage and refusal details | ADR-007 | — | — | **Moved to Phase 5 (D-15 = A)**: before Phase 8 AI work |
| SP-4 | Next.js shared cache handler on Redis + Front Door purge chain | ADR-013 | E2 | 2 | Gates ST-1.25 |

### Plan step 10 — Phase gate

| ID | Story | Traces to | Acceptance criteria | Owner | Est. |
|----|-------|-----------|---------------------|-------|-----:|
| ST-1.29 | Phase 1 gate: `/code-review` with language reviewers, `ecc:security-reviewer` sweep, `/security-scan`, `/test-coverage`, staging restore drill, `/update-docs`, `/save-session` | Doc 20 §3, doc 18 §7 | All Phase 1 acceptance criteria in the plan checked; no High/Critical findings; docs updated | E1+E2 | 2.5 |

## 3. Estimate roll-up and variance

| Block | Engineer-days |
|---|---:|
| Stories ST-1.01 … ST-1.28 (ST-1.05 now 2 days) | 49.5 |
| Spikes SP-1, SP-4 | 4 |
| Phase gate ST-1.29 | 2.5 |
| **Total (bottom-up, after D-15 = A)** | **56 days ≈ 11.2 ew ≈ 7 weeks with 2 engineers** |

**D-15 approved (option A, 2026-11-27):** SP-2 and SP-3 move to Phase 5 (≈ 5 days), and Front Door + WAF provisioning moves to Phase 4 (≈ 1 day), when the site first goes public (R0).
History: the first bottom-up total was 62 days ≈ 12.4 ew versus 8.5–10 ew in the approved plan. The roadmap (doc 20) was updated accordingly.

## 4. Suggested sequencing (two engineers)

| Week | E1 (backend/infra) | E2 (web/identity) |
|---|---|---|
| 0 (pre-start) | Owner: Azure, Auth0, DNS and GitHub access ready (P-05); git author identity configured | — |
| 1 | ST-1.01–02, ST-1.04 | ST-1.01, ST-1.03, **SP-1** |
| 2 | ST-1.05–06, ST-1.07 | ST-1.14, **SP-4**, ST-1.24 |
| 3 | ST-1.08, ST-1.09–10 | ST-1.24, ST-1.25–26 |
| 4 | ST-1.11–13 | ST-1.15, ST-1.23 |
| 5 | ST-1.16–17, ST-1.22 | ST-1.18 (UI), ST-1.19 (UI) |
| 6 | ST-1.18–21 (API), ST-1.28 | ST-1.20–21 (UI) |
| 7 | ST-1.27, ST-1.29 | ST-1.29, buffer |
