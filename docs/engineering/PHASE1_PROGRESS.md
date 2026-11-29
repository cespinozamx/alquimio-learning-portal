# Phase 1 — Progress Report & Evidence

> Branch `feature/phase-1-foundations` · Plan: approved `/ecc:plan` · Backlog: `docs/discovery/21_PROJECT_BACKLOG.md`
> Updated at the end of every module (Phase 1 authorization §5). Commits are local only until push is authorized.

## Report 1 — 2026-11-28

### Stories

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.01 | Monorepo layout and conventions | **Done** | `CLAUDE.md` (layout, commands, rules, approvals, ECC responsibilities), `README.md` (setup), `.gitattributes` (LF), `.editorconfig`, extended `.gitignore` (Node/Next.js, Playwright, local secrets, key files) |
| ST-1.02 | .NET baseline | **Partial** (≈ 70 %) | `global.json`, `Directory.Build.props` (nullable, warnings as errors, analyzers `latest-recommended`, code style in build, NuGet audit of transitive packages), `Directory.Packages.props` (central versions, transitive pinning), `Alquimio.slnx` with `Alquimio.Api` and `Alquimio.BuildingBlocks`. **Pending:** "one sample test runs" needs the test packages (D-19 / R-2) |
| SP-1 | Auth0 plan verification | **Partial** (desk research done; 3 items need a test tenant) | `docs/spikes/SP-1-auth0-plan.md`; raised D-17 and D-18 |
| ST-1.03 … ST-1.29, SP-4 | — | **Blocked** | Waiting for dependency approval D-19 (R-1 … R-4); IaC also needs the Azure CLI/Bicep tooling (R-4) |

**Phase 1 progress:** ≈ **7 %** of the 56 estimated engineer-days (ST-1.01 2 d + 70 % of ST-1.02 1 d + 70 % of SP-1 2 d ≈ 4.1 d).

### Quality control (authorization §5)

| Step | Result |
|---|---|
| 1. Build | `dotnet build Alquimio.slnx -c Release` → **Build succeeded, 0 warnings, 0 errors** |
| 1b. Gate proof | A temporary file with an unused, non-readonly field failed the build with `error CS0169` and `error IDE0044`, proving warnings fail the build; the probe file was removed |
| 2. Tests | **None yet.** No test framework is installed until R-2 is approved, and no behavioural code was written (TDD: tests come first) |
| 3. Code review | `ecc:code-reviewer`: **APPROVE**, 0 critical/high findings. All 4 medium and the actionable low findings were fixed: NU1900 no longer fails the build; `.editorconfig` CRLF for `*.cmd/*.bat/*.ps1`; line endings renormalized; progress file created; `*.local.json` narrowed to `appsettings.*.local.json`; duplicate `out/` removed; `*.pem`, `*.key`, `*.p12`, `secrets.json` ignored; SDK/Node wording corrected; BOM removed from a `.csproj` |
| 4. Vulnerabilities | `dotnet list package --vulnerable --include-transitive` → **no vulnerable packages** (no packages yet). No secrets in the changes (reviewed) |
| 5. Documentation | `CLAUDE.md`, `README.md`, module READMEs (`src/Alquimio.Api`, `src/BuildingBlocks/Alquimio.BuildingBlocks`), `docs/engineering/DEPENDENCIES.md`, SP-1 report, decision log §10 |
| 6. Evidence | This report |

### Coverage

Not available: there are no tests yet (see step 2).

### Pending decisions (owner)

- **D-19:** approve dependency requests R-1 … R-4 (`docs/engineering/DEPENDENCIES.md`). This is the main blocker.
- **D-17:** Auth0 plan (recommended Essentials ≈ USD 35/month).
- **D-18:** sign-up bot protection (recommended: a free CAPTCHA service).
- **Push:** not performed. The branch exists only locally.

### Risks observed

| Risk | Note |
|---|---|
| No Docker on this machine | SQL integration tests (Testcontainers) will run only in CI. Docker Desktop is optional (R-4) |
| No Azure CLI/Bicep locally | IaC stories (ST-1.04..06) cannot be validated until the tooling is approved and installed |
| Auth0 plan cost | ≈ USD 35/month not yet in doc 23 (pending D-17) |

## Report 2 — 2026-11-28 (ST-1.02 closed)

### Stories

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.02 | .NET baseline | **Done** | `tests/Alquimio.BuildingBlocks.Tests` (xUnit v3 + Shouldly, approved in R-2) runs 4 tests on `Identifiers.UuidV7IdGenerator` (written test-first: RED on a missing type, then GREEN). `global.json` selects Microsoft.Testing.Platform. CA1707 is relaxed for `tests/` so story IDs fit in test names |
| ST-1.03 | Web baseline | **Next** | Unblocked by R-3/R-4 (npm workspaces) |

**Phase 1 progress:** ≈ **8 %** (ST-1.01 2 d + ST-1.02 1 d + 70 % of SP-1 2 d ≈ 4.4 of 56 engineer-days).

### Quality control

| Step | Result |
|---|---|
| 1. Build | `dotnet build Alquimio.slnx -c Release` → **0 warnings, 0 errors** |
| 2. Tests | `dotnet test --solution Alquimio.slnx -c Release` → **4/4 passed**. Mutation check: when the generator ignored `TimeProvider`, the timestamp test failed (1 failed / 3 passed); the code was then restored |
| 3. Code review | `ecc:csharp-reviewer`: **APPROVE**, 0 critical/high. Low findings fixed: millisecond-ordering wording in the XML docs, a test comment on `Guid.ToString` byte order, `.editorconfig` glob `[tests/**/*.cs]`. Medium finding (doc 15 §1 UUIDv7/SQL Server ordering) raised as **D-20** |
| 4. Vulnerabilities | `dotnet list Alquimio.slnx package --vulnerable --include-transitive` → **no vulnerable packages** in the 3 projects. Licences confirmed from nuspec: xunit.v3 Apache-2.0, Shouldly BSD-3-Clause |
| 5. Documentation | `CLAUDE.md`/`README.md` commands, BuildingBlocks README (public contracts), `DEPENDENCIES.md` (installation log, MTP finding), decision log §11 |

### Coverage

Not measured yet: `coverlet.collector` does not work under MTP. An MTP coverage extension will be requested as R-5 before ST-1.29.

### Pending decisions (owner)

D-17 (Auth0 plan), D-18 (bot protection), **D-20** (key ordering on Azure SQL, needed before ST-1.11), push authorization.

## Report 3 — 2026-11-28 (ST-1.03 closed)

### Stories

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.03 | Web baseline | **Done** | npm workspaces root (`package.json`, `.npmrc`, `tsconfig.base.json`, Prettier); `apps/web` with strict TypeScript, ESLint (Next.js core-web-vitals + TypeScript + i18n rules), Vitest + Testing Library. Sample component `SkipLink` (WCAG 2.4.1). Backlog wording said pnpm; npm workspaces per R-4 |
| ST-1.09 | API host skeleton | **Next** | Needs R-1 packages (approved) |

**Phase 1 progress:** ≈ **10 %** (ST-1.01 2 d + ST-1.02 1 d + ST-1.03 1 d + 70 % of SP-1 2 d ≈ 5.4 of 56 engineer-days).

### Quality control

| Step | Result |
|---|---|
| 1. Build | `dotnet build` 0 warnings/0 errors (unchanged); `npm run typecheck` exit 0 |
| 2. Tests | `npm run test` → **13/13 passed** (written first: RED on missing component and missing rules, then GREEN); `dotnet test` 4/4. Acceptance proof: ESLint CLI on `<h1>Hola</h1>` and `alt="Logo"` exits 1 |
| 3. Code review | `ecc:typescript-reviewer` (also React/a11y): **REQUEST CHANGES** → fixed. The i18n selector missed `{'x'}`, template literals, ternaries and concatenations in attributes and ternaries/fallbacks in children; 4 selectors now, pinned by 8 new tests. Also `testTimeout` 30 s, explicit `overrideConfigFile`, `ReactElement` return type |
| 4. Vulnerabilities | `npm audit` → **0 vulnerabilities** (457 packages). Lockfile has no registry URLs or credentials |
| 5. Documentation | `apps/web/README.md`, `CLAUDE.md` (web commands, npm proxy note), `README.md`, `DEPENDENCIES.md` (installation log, npm finding), decision log §12 (P-07, P-08, P-09) |

### Carried to ST-1.24

- `.skip-link` CSS (visible on focus) and `tabIndex={-1}` on the main-content target.
- Next's `no-html-link-for-pages` prints "Pages directory cannot be found" (console notice, not a lint warning); configure it when `src/app` exists.
- Known i18n lint limits: ternaries nested more than one level; `createElement` in `.ts` files.

### Pending decisions (owner)

D-17, D-18, D-20 (before ST-1.11), push authorization.

## Report 4 — 2026-11-28 (ST-1.09 mostly done)

### Stories

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.09 | API host skeleton | **Partial** (≈ 80 %) | Module contract (`Alquimio.BuildingBlocks.Web`: `IModule`, `AddModules`/`MapModules` under `/api/v1/{module}`, kebab-case and duplicate checks); RFC 9457 Problem Details with stable types and es-419/en messages; rate limiting (per `sub` / per client IP via trusted forwarded headers, IPv6 /64, `sensitive-writes` policy, 429 + `Retry-After`); OpenAPI 3.1 (Development only) with committed contract snapshot; `/health/live`, `/health/ready`. **Pending:** SQL readiness check → ST-1.11; Key Vault readiness → A-21; generated TS client → D-21 |

**Phase 1 progress:** ≈ **13 %** (≈ 7.0 of 56 engineer-days; ST-1.09 counted at 80 %).

### Quality control

| Step | Result |
|---|---|
| 1. Build | `dotnet build Alquimio.slnx -c Release` → 0 warnings, 0 errors |
| 2. Tests | `dotnet test --solution Alquimio.slnx` → **26/26** (22 API + 4 BuildingBlocks), written first (RED on missing types, then on each review finding). Mutation: removing `UseRequestLocalization` fails 4 tests. Web: 13/13 unchanged |
| 3. Code review | `ecc:csharp-reviewer` (security focus, doc 16 §5): **REQUEST CHANGES** → fixed. H1 rate limiter before authentication (ordering comment + authenticated-partition test; `sub` claim constant); H2 IP partition behind the ingress (trusted `X-Forwarded-For`, IPv4-mapped/IPv6 /64 normalization, `unknown` fallback, A-22); M3 endpoint title/detail preserved and catalog extended (A-23); M4 OpenAPI only in Development; M5 health exposure documented; M6 1-hour window in tests; low: module-name validation, locale parity test, `HasStarted` guard |
| 4. Vulnerabilities | `dotnet list package --vulnerable --include-transitive` → none in 5 projects; `npm audit` 0 |
| 5. Documentation | `src/Alquimio.Api/README.md`, `src/BuildingBlocks/Alquimio.BuildingBlocks.Web/README.md`, `DEPENDENCIES.md`, decision log §13; `.gitignore` now keeps the root `packages/` workspace (the NuGet rule had hidden it) |

### Pending decisions (owner)

D-21 (generated TS client), A-21 (Key Vault readiness), A-22 (BFF forwards client IP), D-20 (before ST-1.11), D-17, D-18, push authorization.

## Report 5 — 2026-11-28 (ST-1.09: A-21 and D-21 done)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.09 | API host skeleton | **Partial** (≈ 95 %) | Key Vault readiness (A-21): `RequiredSettingsHealthCheck` (tag `ready`, list `Readiness:RequiredSettings`, reports neither names nor values). Generated TS client (D-21 a): `packages/api-client` (`openapi-fetch`, `openapi-typescript` with the TS 6.0.3 override), test fails if `src/schema.d.ts` is stale. **Only pending:** SQL readiness check → ST-1.11 (blocked by D-20) |

**Phase 1 progress:** ≈ **13 %** (≈ 7.3 of 56 engineer-days).

| Step | Result |
|---|---|
| 1. Build | `dotnet build` 0 warnings; `npm run typecheck` exit 0 (web + api-client with TypeScript 6.0.3) |
| 2. Tests | `dotnet test` **28/28** (RED first for the missing-secret case); web 13/13; api-client 1/1 (RED on missing `schema.d.ts`, then generated) |
| 3. Code review | `ecc:code-reviewer`: **APPROVE**, 0 critical/high. Low fixed: generator log path (`fileURLToPath`). Low noted: `./schema` import without extension (recheck when Next.js consumes it, ST-1.16) |
| 4. Vulnerabilities | none (.NET, 5 projects); `npm audit` 0 |
| 5. Documentation | `packages/api-client/README.md`, `src/Alquimio.Api/README.md`, `CLAUDE.md` (generate command), `DEPENDENCIES.md`, decision log §14, doc 16 §3 (A-23/A-24) |

### Risks observed

| Risk | Note |
|---|---|
| Lockfile integrity hashes | 383 of 563 `package-lock.json` entries carry `sha1` integrity (the local npm mirror serves no `sha512` for them). `npm ci` on the public registry still verifies them, but SHA-1 is weaker. Proposed for ST-1.07: refresh the lockfile hashes once from the public registry in CI (`npm install --package-lock-only`), review the diff, commit |
| Config formatter file | `.prettierignore` gained one line (the generated `packages/api-client/src/schema.d.ts`); no lint or format rule was weakened |

## Report 6 — 2026-11-28 (ST-1.10 closed)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.10 | Architecture tests | **Done** | `tests/Alquimio.ArchitectureTests` (ArchUnitNET, R-2): module boundaries (only `Contracts`, never the host), layer allowlists (Domain/Application/Contracts), Infrastructure ↛ Endpoints, BuildingBlocks independence, layer namespaces, module-assembly namespaces, every `src/Modules` project analysed, and ADR-015 endpoint declarations (registered named policy or `AllowAnonymous`, group policies honoured). Every rule is proven against `tests/Fixtures/Alquimio.ArchitectureFixtures` (generic arguments, base types, attributes, method bodies). Health and OpenAPI endpoints now declare `AllowAnonymous` |

**Phase 1 progress:** ≈ **15 %** (≈ 8.3 of 56 engineer-days).

| Step | Result |
|---|---|
| 1. Build | 0 warnings, 0 errors (7 .NET projects) |
| 2. Tests | `dotnet test --solution Alquimio.slnx` → **53/53** (15 architecture + 34 API + 4 BuildingBlocks). RED first: host endpoints without declarations failed. Mutations: disabling the Application allowlist or the policy-existence check fails 3 tests |
| 3. Code review | `ecc:csharp-reviewer`: **REQUEST CHANGES** → fixed: H1 types outside layer namespaces and module assemblies with foreign namespaces; H2 denylist → allowlist, modules ↛ host; H3 module projects must be analysed; M4 more dependency kinds; M5 Infrastructure ↛ Endpoints; M6 non-route endpoints reported; M7 policy must be registered; group policy case |
| 4. Vulnerabilities | none (7 projects); ArchUnitNET licence Apache-2.0 |
| 5. Documentation | `tests/Alquimio.ArchitectureTests/README.md`, `CLAUDE.md` layout, `DEPENDENCIES.md`, decision log §16 (A-30 module naming, A-31 runtime fallback policy in ST-1.16) |

## Report 7 — 2026-11-28 (ST-1.11 closed)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.11 | Persistence | **Done** | `Alquimio.BuildingBlocks.Persistence` (module DbContext registration, SQL readiness, doc 15 conventions, outbox tables); modules `Iam` (schema `iam`) and `Platform` (schema `platform`), each Domain / Infrastructure / Endpoints with its `InitialSchema` migration and own history table; `SqlServerOrderedIdGenerator` (D-20) registered as `IIdGenerator`; D-24 allowlist; migration bundle built and run (`--help`) with `dotnet-ef` (R-5) |
| ST-1.09 | API host skeleton | **Done** | SQL readiness check (`sql-iam`, `sql-platform`, tags `ready`/`sql`): 200 with a reachable database, 503 with an unreachable or **missing** connection string (the missing case returned 500 before the fix; found by a test) |

**Phase 1 progress:** ≈ **19 %** (≈ 10.3 of 56 engineer-days).

| Step | Result |
|---|---|
| 1. Build | `dotnet build -c Release` 0 warnings, 0 errors (13 .NET projects). EF migrations are marked `generated_code` in `.editorconfig` |
| 2. Tests | `dotnet test --solution Alquimio.slnx` → **105/105**, including 32 SQL Server integration tests (Testcontainers, `mssql/server:2022-latest`, local Docker). RED first: missing-connection readiness (500), D-24 and persistence rules, id ordering, attestation mutation |
| 3. Code review | `ecc:csharp-reviewer`: **REQUEST CHANGES** (1 high, 4 medium, 5 low). Fixed: M4 (CHECK, outbox JSON and processed-message key tests), M5 (`AttestAge` activates a pending profile that already has a date), L6 (`IIdGenerator` registered). Deferred with owner stories: H1 → ST-1.16, M2/L7 → ST-1.13, L9 → ST-1.12, M3 → A-40 (decision log §19.3) |
| 4. Vulnerabilities | none (all projects, transitive); `Azure.Identity` pinned to the R-1 version 1.21.0 |
| 5. Documentation | READMEs for `src/Modules/Iam`, `src/Modules/Platform`, `Alquimio.BuildingBlocks.Persistence`; doc 15 (D-28); `DEPENDENCIES.md` (R-5, installation log); decision log §19; architecture tests README |

### Pending decisions (owner)

- Delete `UuidV7IdGenerator.cs` and `UuidV7IdGeneratorTests.cs` (replaced, A-28).

## Report 8 — 2026-11-28 (ST-1.24 closed — first visible milestone)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.24 | App shell | **Done** | `apps/web`: `/es` (es-419) and `/en` with localized slugs (`/es/acerca-de` ↔ `/en/about`), locale negotiation in `src/proxy.ts`, language switcher keeping the page, system / light / dark themes (doc 08 tokens, `light-dark()`, pre-paint script with pinned CSP hash), layout with skip link, header, footer, "hello learner" page, localized 404, hreflang + canonical (absolute, `SITE_URL` required in production builds). All pages statically generated |
| — | Cleanup | Done | `UuidV7IdGenerator` removed (P-11) |

**Phase 1 progress:** ≈ **24 %** (≈ 13.3 of 56 engineer-days).

**See it locally:** `npm run dev -w @alquimio/web` → http://localhost:3000 (redirects to `/es` or `/en`).

| Step | Result |
|---|---|
| 1. Build | `next build` OK (SSG for both locales); `npm run lint` and `npm run typecheck` exit 0; `dotnet test` 101/101 (−4 removed UuidV7 tests) |
| 2. Tests | Vitest **31/31** (RED first: catalogs, hreflang map, themes, `SITE_URL`, script hash). Playwright **14/14** against the production build (Chromium): redirects by browser language, html lang, hreflang/canonical, switcher, skip link, themes vs OS, localized 404 (RED first for the 404) |
| 3. Code review | `ecc:react-reviewer`: **APPROVE**; H1, M2, M5, L1, L3 fixed; M3 accepted (A-46); M4 → ST-1.18, L2 → ST-1.19, L4 → ST-1.26 (decision log §21.2) |
| 4. Vulnerabilities | `npm audit`: 0 vulnerabilities (re-run after a transient rate limit of the corporate feed) |
| 5. Documentation | `apps/web/README.md` (routing, themes, commands), decision log §20-21, `DEPENDENCIES.md` installation log. Finding: `.prettierignore` had hidden all TypeScript sources from Prettier since ST-1.03; fixed |

## Report 9 — 2026-11-28 (ST-1.12 closed)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.12 | Append-only audit log | **Done** (persistence level; admin actions are wired in ST-1.19/20/21/28) | Role `alquimio_app` and grants in the `AppRoleGrants` migrations (iam, platform): DML on module schemas, no DDL, no migration-history changes, `platform.AuditEvent` INSERT/SELECT only (T-07). `AuditEvent` shared in `BuildingBlocks.Persistence.Auditing` (A-48); `AddAuditEvent` stages the row in the module's own `SaveChanges` (one transaction); W3C trace id as correlation; ADR-019 guard (A-49) |

**Phase 1 progress:** ≈ **26 %** (≈ 14.3 of 56 engineer-days).

| Step | Result |
|---|---|
| 1. Build | `dotnet build -c Release` 0 warnings, 0 errors |
| 2. Tests | `dotnet test --solution Alquimio.slnx` → **124/124**, including 66 SQL Server integration tests. Grant tests run as a database user that is only a member of the role (`EXECUTE AS`, unpooled). RED first (compile), then mutations: removing the DENYs fails exactly the 5 tamper/history tests; disabling the ADR-019 guard fails its 2 tests |
| 3. Code review | `ecc:csharp-reviewer`: **REQUEST CHANGES** → fixed H1, H2, M4, M5, M7, L9, L10; H3 recorded; M6 owner choice; L11 → ST-1.29; L12 → ST-1.05/06 (decision log §22.1) |
| 4. Vulnerabilities | no new packages |
| 5. Documentation | READMEs of `Alquimio.BuildingBlocks.Persistence`, `src/Modules/Platform`, `src/Modules/Iam`; decision log §22 (A-47..A-51) |

### Pending decisions (owner)

- ~~M6: audit table schema~~ → **D-29 (a)**: stays in `platform` (decision log §23).

## Report 10 — 2026-11-28 (ST-1.13 closed — EP-01 foundations stories ST-1.11..13 done)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.13 | Outbox + worker dispatcher | **Done** | `AddOutboxMessage` stages events in the module's own `SaveChanges` (atomic, tested with rollback); new host `src/Alquimio.Worker` (dispatcher loop, health probes); lease-based claims (`UPDLOCK, READPAST`) fenced by a concurrency token; in-process bus with per-handler idempotency (`ProcessedMessage`); back-off 5 s doubling (max 1 h), 10 attempts, dead-letter → counter `alquimio.outbox.dead_lettered` + Error log (alert rule in ST-1.27); events without a subscriber are retried, never dropped |
| — | ST-1.11 deferred items | Closed | M2 (A-58), M4 (Iam maps outbox and audit tables excluded from its migrations), L7 (A-54) |

**Phase 1 progress:** ≈ **30 %** (≈ 16.8 of 56 engineer-days).

| Step | Result |
|---|---|
| 1. Build | `dotnet build -c Release` 0 errors; the only warnings are NU1900 (corporate feed timed out serving vulnerability data) |
| 2. Tests | `dotnet test --solution Alquimio.slnx` → **148/148** (82 SQL Server integration, 3 consecutive green runs). RED first (compile), then mutations, each failing its test: ignoring `ProcessedMessage`, no lease, no alert metric, no concurrency token, no lease check, no discard of failed-handler changes, no duplicate-key handling |
| 3. Code review | `ecc:csharp-reviewer`: **REQUEST CHANGES** → H1, H2, M1–M5 fixed, L1/L3 documented (decision log §24.1) |
| 4. Vulnerabilities | No new packages. `dotnet list package --vulnerable` could not complete: the corporate feed timed out / closed the connection (retry pending) |
| 5. Documentation | `src/Alquimio.Worker/README.md` (new), READMEs of BuildingBlocks, BuildingBlocks.Persistence, Platform, Iam; `CLAUDE.md` layout; decision log §23 (D-29) and §24 (A-52..A-59) |

## Report 11 — 2026-11-28 (ST-1.04..06 closed at validate level)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.04 | Core resources | **Done — validate only (A-68)** | `infra/modules/core.bicep`: 4 identities, Key Vault (RBAC, purge protection, audit), Log Analytics + App Insights (Entra-only ingestion), Storage (no shared keys, soft delete, versioning, 90-day version expiry) |
| ST-1.05 | Apps & data | **Done — validate only** | `infra/modules/apps.bicep`: registry, Container Apps environment, web (public) / api (internal) / worker (no ingress), SQL serverless Entra-only (auto-pause 60 min dev/staging, off in prod; free offer in dev), Redis C0 Entra-only |
| ST-1.06 | Budget & tags | **Done — validate only** | `infra/modules/budget.bicep` (USD 1,000/month, alerts 25/50/100 %); every billable resource tagged `env`, `module`, `owner`, `costCenter` (asserted) |

**Phase 1 progress:** ≈ **36 %** (≈ 20.4 of 56 engineer-days; ST-1.04..06 counted at 80 % until the first real provisioning).

| Step | Result |
|---|---|
| 1. Build | `bicep lint` clean with security rules as errors (`infra/bicepconfig.json`) |
| 2. Tests | `pwsh infra/scripts/Test-Infrastructure.ps1`: lint, secret scan, what-if for **dev, staging and prod** with assertions → pass; `azd provision --preview` (dev) → 12 resources, nothing applied. Mutations: a SQL login in the sources, an external API ingress, a missing `owner` tag, Redis access keys and wrong budget thresholds each fail the harness |
| 3. Code review | `ecc:security-reviewer`: **REQUEST CHANGES** → H1, M3–M6, M9, L14 fixed; H2 partly (rest in ST-1.08); M7 → ST-1.08; M8 open risk (decision log §26.1) |
| 4. Vulnerabilities | Azure Verified Modules pinned (R-7). .NET/npm unchanged |
| 5. Documentation | `infra/README.md` (new), `docs/engineering/DEPENDENCIES.md` (R-7 + versions), decision log §25 (P-12..P-14, D-30) and §26 (A-60..A-68) |

### Pending (owner)

- Before the first real provisioning: approve changing D-26 (validate-only), create the Entra group for SQL administrators,
  and confirm Redis Basic C0 or Azure Managed Redis (M8).

## Report 12 — 2026-11-28 (ST-1.07 closed)

| ID | Story | Status | Evidence |
|----|-------|--------|----------|
| ST-1.07 | PR pipeline | **Done** | `.github/workflows/ci.yml` (jobs: .NET, web, gitleaks, IaC, dependency review), `.github/dependabot.yml`, coverage gates (`.github/scripts/Assert-Coverage.ps1`, Vitest thresholds), `docs/engineering/CI.md`. Blocking on `main` needs the branch ruleset (owner setting, CI.md) |

**Acceptance on GitHub Actions** (temporary branches, P-15, deleted afterwards):

| Run | Commit | Result | Failing job / step |
|---|---|---|---|
| 46208628842 | `58ad5a3` feature | **success** | — (all jobs green) |
| 46208667131 | `1d41fe9` failing test | **failure** | `.NET …` / Tests with coverage |
| 46208671298 | `68d2cd7` fake secret | **failure** | `Secret scan (gitleaks)` / Scan |
| 46208675661 | `160d61e` vulnerable package (System.Text.Json 8.0.0) | **failure** | `.NET …` / Restore (NuGet audit) |

Each demo fails only the job that matches its fault. A first round (runs 46208245162, …248721, …252848) exposed a defect —
gitleaks scanned every fetched branch, so the fake secret failed all three — fixed in `58ad5a3` (decision log §27.1).

**Phase 1 progress:** ≈ **40 %** (≈ 22.4 of 56 engineer-days).

| Step | Result |
|---|---|
| 1. Build | `dotnet build -c Release` 0 warnings; web lint, typecheck, format clean |
| 2. Tests | `dotnet test` **166/166** (+18 Iam domain unit tests); Vitest 35 + 2; coverage: Iam.Domain 98 % lines / 94 % branches, Platform.Domain 100 %, web 92 %, API client 100 %. Gate mutations: a partial report (missing assembly) and the pre-existing gaps (48 %) both fail |
| 3. Code review | `ecc:code-reviewer`: **APPROVE**; M1–M5 and L6 fixed (decision log §27.2) |
| 4. Vulnerabilities | CI `dotnet list package --vulnerable`, `npm audit` and gitleaks green on GitHub (nuget.org/npm reachable there) |
| 5. Documentation | `docs/engineering/CI.md` (new), `CLAUDE.md` commands, `DEPENDENCIES.md` (R-6, R-8 + versions), decision log §27 |

### Pending (owner, GitHub web UI — `docs/engineering/CI.md` §Repository settings)

- Branch ruleset on `main` with the five required checks, 1 approval, no force push, linear history.
- Enable Dependabot alerts/security updates, secret scanning and push protection.
