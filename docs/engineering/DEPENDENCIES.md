# Dependency Register & Approval Requests

> Phase 1 authorization §6: **no new external dependency is added without the owner's prior approval.**
> Each request lists the story it serves, the latest stable version found on 2026-11-27 (queried from nuget.org via
> `dotnet package search` and from the npm registry via `npm view`), its licence, and why a built-in alternative is not enough.
> Versions are pinned centrally (`Directory.Packages.props`, `package-lock.json`). Status: **Requested** → **Approved** / **Rejected**.

## Principles applied

- Prefer the .NET 10 / Node built-ins. Avoided on purpose: FluentValidation (built-in Minimal API validation), YamlDotNet (the authorization matrix uses JSON), a Key Vault configuration provider (Container Apps injects Key Vault references as environment variables), and a .NET Redis client (only the web BFF uses Redis).
- Framework-aligned Microsoft packages stay on **10.0.x** (ADR-002), even though 11.0.0 exists.
- Only permissive licences (MIT, Apache-2.0, BSD). One MPL-2.0 test-only package is flagged.

## Request R-1 — .NET runtime packages (API, worker)

| Package | Version | Licence | Story | Why needed |
|---|---|---|---|---|
| Microsoft.AspNetCore.OpenApi | 10.0.15 | MIT | ST-1.09 | OpenAPI 3.1 document generation (doc 16) |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.15 | MIT | ST-1.11 | Data access to Azure SQL (ADR-006) |
| Microsoft.EntityFrameworkCore.Design | 10.0.15 | MIT | ST-1.11 | Migrations tooling (design-time only, not shipped) |
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.15 | MIT | ST-1.16 | Validate Auth0 access tokens (ADR-014) |
| Azure.Identity | 1.21.0 | MIT | ST-1.11, ST-1.22 | Managed Identity for SQL and email (doc 12) |
| Azure.Monitor.OpenTelemetry.AspNetCore | 1.6.0 | MIT | ST-1.27 | OpenTelemetry → Application Insights (NFR-OBS-01) |
| Azure.Communication.Email | 1.1.0 | MIT | ST-1.22 | Transactional email (FR-PLT-03) |

## Request R-2 — .NET test packages (test projects only, never shipped)

| Package | Version | Licence | Story | Why needed |
|---|---|---|---|---|
| xunit.v3 | 4.0.3 | Apache-2.0 | all | Test framework (doc 18) |
| xunit.runner.visualstudio | 4.0.1 | Apache-2.0 | all | `dotnet test` runner |
| Microsoft.NET.Test.Sdk | 18.12.0 | MIT | all | Test host |
| Shouldly | 4.3.0 | BSD-3-Clause (verify at install) | all | Assertions (doc 18 avoids FluentAssertions' commercial licence) |
| NSubstitute | 6.2.0 | BSD-3-Clause (verify at install) | all | Test doubles |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.15 | MIT | ST-1.09, ST-1.17 | In-memory API host (`WebApplicationFactory`) |
| Testcontainers.MsSql | 4.17.0 | MIT | ST-1.11+ | Real SQL Server in integration tests (image `mcr.microsoft.com/mssql/server:2022-latest`). Runs locally and in CI (D-22) |
| TngTech.ArchUnitNET.xUnitV3 | 0.13.5 | Apache-2.0 | ST-1.10 | Architecture/boundary tests (NFR-MNT-02) |
| coverlet.collector | 10.1.1 | MIT | ST-1.29 | Coverage for the ≥ 80 % gate |

## Request R-3 — Web packages (`apps/web`, npm)

| Package | Version | Licence | Story | Why needed |
|---|---|---|---|---|
| next | 16.4.6 | MIT | ST-1.24 | Web framework (ADR-003) |
| react, react-dom | 19.3.1 | MIT | ST-1.24 | UI runtime |
| typescript | **6.0.3** (not 7.0.2) | Apache-2.0 | ST-1.03 | Strict typing. 6.x is proposed because the 7.x native compiler is new and lint/tooling compatibility is unproven |
| @types/react, @types/node | 19.3.0 / 26.6.6 | MIT | ST-1.03 | Type definitions |
| next-intl | 4.15.3 | MIT | ST-1.24 | es-419/en routing and ICU messages |
| @auth0/nextjs-auth0 | 4.33.0 | MIT | ST-1.15 | BFF login/callback/logout/session with Auth0 (ADR-005/014) |
| openapi-typescript, openapi-fetch | 7.13.0 / 0.17.0 | MIT | ST-1.09 | Generated typed API client in `packages/api-client` |
| eslint, eslint-config-next | 10.15.0 / 16.4.6 | MIT | ST-1.03 | Linting, including `react/jsx-no-literals` for the i18n rule |
| prettier | 3.10.1 | MIT | ST-1.03 | Formatting |
| vitest, @vitejs/plugin-react, jsdom | 5.1.1 / 6.3.0 / 31.0.1 | MIT | ST-1.03 | Unit/component tests |
| @testing-library/react, @testing-library/jest-dom | 16.3.3 / 8.0.0 | MIT | ST-1.03 | Component testing |
| @playwright/test | 1.65.1 | Apache-2.0 | ST-1.24, ST-1.26 | E2E (doc 18) |
| @axe-core/playwright | 4.14.0 | **MPL-2.0** (test-only, not shipped) | ST-1.26 | Accessibility checks (NFR-A11Y-01) |

**Deferred (requested later with its spike):** a Redis client for the BFF session store and the Next.js cache handler. Chosen after SP-4 (ADR-013/014).

## Request R-4 — Tooling and minor deviations

| Item | Proposal | Why |
|---|---|---|
| Package manager | **npm workspaces** instead of pnpm (docs 17/21 said pnpm) | npm is already installed (corepack/pnpm are not). This avoids a new tool, with no architectural impact |
| Azure CLI + Bicep CLI + azd | Install on the engineering machines | Needed to lint/what-if the Bicep in ST-1.04..06 (local validation only; **no deployment** without separate approval) |
| Docker Desktop (optional) | Install for local integration tests | Without it, Testcontainers tests run only in CI |
| Authorization matrix format | `tests/authz-matrix.json` instead of `.yaml` (ADR-015 named YAML) | Avoids a YAML parser dependency; same content. Test-fixture format only |

## Request R-5 — EF Core CLI tool (ST-1.11)

| Tool | Version | Licence | Story | Why needed |
|---|---|---|---|---|
| dotnet-ef (local tool, `dotnet-tools.json` at the repository root) | 10.0.15 | MIT | ST-1.11 | `migrations add` per module and `migrations bundle` (doc 17: the migration job runs a bundle before the new revision takes traffic). Engineers and CI only; never shipped |

## Request R-7 — Azure Verified Modules for Bicep (ST-1.04..06)

ADR-010 (Accepted) says "Bicep with Azure Verified Modules where available"; the modules themselves are external code, so
they are requested here. Source: the public Bicep registry (`br/public:avm/res/...`, served from `mcr.microsoft.com`),
maintained by Microsoft, licence MIT. Each module is pinned to an exact version (recorded in the installation log when first
restored); `bicep restore` downloads them on engineering machines and in CI. Nothing is deployed (D-26: validate only).

| Module (`avm/res/...`) | Story | Use |
|---|---|---|
| `managed-identity/user-assigned-identity` | ST-1.04 | Identities for web, api, worker and the migration job |
| `key-vault/vault` | ST-1.04 | RBAC mode, purge protection, soft delete |
| `operational-insights/workspace`, `insights/component` | ST-1.04 | Log Analytics + Application Insights |
| `storage/storage-account` | ST-1.04 | Blob soft delete, versioning |
| `app/managed-environment`, `app/container-app` | ST-1.05 | Container Apps environment and web/api/worker |
| `container-registry/registry` | ST-1.05 | Image registry for ST-1.08 (pulled by managed identity) |
| `sql/server` | ST-1.05 | Entra-only auth, serverless database, auto-pause per environment |
| `cache/redis` | ST-1.05 | Sessions (ADR-014) and Next cache (ADR-013) |
| `consumption/budget`, `insights/action-group` | ST-1.06 | $250 / $500 / $1,000 alerts to the owner |

**Alternative:** plain Bicep resources (no external modules). It needs no approval but deviates from ADR-010's "where
available" and means more code to maintain.

## Request R-6 — Test coverage tools (ST-1.07 coverage gates, doc 18 §3)

| Package | Licence | Where | Why |
|---|---|---|---|
| `coverlet.MTP` (NuGet, test projects only) | MIT | `tests/*` | Line/branch coverage on Microsoft.Testing.Platform (xUnit v3), gate ≥ 80 % lines / ≥ 70 % branches on Domain + Application (doc 18 §3) |
| `@vitest/coverage-v8` (npm, dev only) | MIT | `apps/web`, `packages/*` | Coverage of the web logic, gate ≥ 80 % lines (doc 18 §3) |

## Request R-8 — CI building blocks (ST-1.07)

| Item | Licence | Why |
|---|---|---|
| GitHub Actions `actions/checkout`, `actions/setup-dotnet`, `actions/setup-node`, `actions/upload-artifact`, `actions/dependency-review-action` | MIT (GitHub) | Standard CI steps; **pinned by commit SHA** (T-12). `dependency-review-action` blocks a PR that adds a package with a known vulnerability |
| gitleaks CLI (release binary, checksum verified) | MIT | Secret scan of the PR's commits: a leaked (even fake) secret fails the check (NFR-SEC-02, T-10). GitHub secret scanning + push protection is enabled too (repository setting, no dependency) |
| Dependabot (`.github/dependabot.yml`) | GitHub service | Weekly update PRs for NuGet, npm and Actions (NFR-SEC-06, doc 17 §8). Configuration only |

## Approval log

| Request | Requested | Decision | Date |
|---|---|---|---|
| R-1 | 2026-11-27 | **Approved** ("R-1, R-2, R-3 y R-4: APPROVED") | 2026-11-28 |
| R-2 | 2026-11-27 | **Approved** ("R-1, R-2, R-3 y R-4: APPROVED") | 2026-11-28 |
| R-3 | 2026-11-27 | **Approved** ("R-1, R-2, R-3 y R-4: APPROVED") | 2026-11-28 |
| R-4 | 2026-11-27 | **Approved** ("R-1, R-2, R-3 y R-4: APPROVED") | 2026-11-28 |
| Microsoft.Extensions.Logging.Abstractions 10.0.x (Application layer, D-24) | 2026-11-28 | **Approved** ("3b") | 2026-11-28 |
| R-5 (`dotnet-ef` 10.0.15) | 2026-11-28 | **Approved** ("Aprobar R-5 (Recommended)") | 2026-11-28 |
| R-7 (Azure Verified Modules) | 2026-11-28 | **Approved** ("Approve R-7 (Recommended)") | 2026-11-28 |
| R-6 (coverlet.MTP, @vitest/coverage-v8) | 2026-11-28 | **Approved** ("Approve R-6 and R-8 (Recommended)") | 2026-11-28 |
| R-8 (GitHub Actions pinned by SHA, gitleaks, Dependabot) | 2026-11-28 | **Approved** ("Approve R-6 and R-8 (Recommended)") | 2026-11-28 |

## Installation log

| Date | Story | Package | Version | Licence (from nuspec) | Note |
|---|---|---|---|---|---|
| 2026-11-28 | ST-1.02 | xunit.v3 | 4.0.3 | Apache-2.0 | Version unchanged from R-2 |
| 2026-11-28 | ST-1.02 | Shouldly | 4.3.0 | BSD-3-Clause (confirmed, A-20) | Version unchanged from R-2 |
| 2026-11-28 | ST-1.03 | prettier, typescript (root) | 3.10.1, 6.0.3 | MIT, Apache-2.0 | Versions unchanged from R-3 |
| 2026-11-28 | ST-1.03 | react, react-dom, next (`apps/web`) | 19.3.1, 19.3.1, 16.4.6 | MIT | `next` installed earlier than ST-1.24: `eslint-config-next` loads its parser from `next` |
| 2026-11-28 | ST-1.03 | eslint, eslint-config-next, vitest, @vitejs/plugin-react, jsdom, @testing-library/react, @testing-library/jest-dom, @types/react, @types/node (`apps/web`, dev) | as in R-3 | MIT | Versions unchanged from R-3. Peer `@testing-library/dom` is installed by npm automatically (transitive). `npm audit`: 0 vulnerabilities (457 packages) |
| 2026-11-28 | ST-1.09 | Microsoft.AspNetCore.OpenApi | 10.0.15 | MIT | Version unchanged from R-1 |
| 2026-11-28 | ST-1.09 | Microsoft.AspNetCore.Mvc.Testing (tests) | 10.0.15 | MIT | Version unchanged from R-2 |
| 2026-11-28 | ST-1.09 | openapi-fetch; openapi-typescript, vitest, @types/node (dev) (`packages/api-client`) | 0.17.0; 7.13.0, 5.1.1, 26.6.6 | MIT | Versions from R-3. `openapi-typescript` peer `typescript ^5.x` overridden to 6.0.3 in the root `overrides` (D-21 a); `npm audit` 0 |
| 2026-11-28 | ST-1.10 | TngTech.ArchUnitNET.xUnitV3 (tests) | 0.13.5 | Apache-2.0 | Version unchanged from R-2 |
| 2026-11-28 | ST-1.11 | Microsoft.EntityFrameworkCore.SqlServer; Microsoft.EntityFrameworkCore.Design (design-time, `PrivateAssets=all`) | 10.0.15 | MIT | Versions unchanged from R-1 |
| 2026-11-28 | ST-1.11 | Azure.Identity (transitive pin) | 1.21.0 | MIT | Not referenced directly: `Microsoft.Data.SqlClient` 6.1.7 brings it for managed-identity auth; pinned centrally to the R-1 version instead of 1.17.1 |
| 2026-11-28 | ST-1.11 | Testcontainers.MsSql (tests) | 4.17.0 | MIT | Version unchanged from R-2; runs locally and in CI (D-22) |
| 2026-11-28 | ST-1.11 | dotnet-ef (local tool) | 10.0.15 | MIT | R-5. `dotnet tool restore` installs it. The .NET 10 SDK writes the manifest to `dotnet-tools.json` at the root, not `.config/` |
| 2026-11-28 | ST-1.24 | next-intl (`apps/web`) | 4.15.3 | MIT | Version unchanged from R-3. Its transitive `@swc/core` postinstall stays blocked by npm 12 (not needed for build or tests) |
| 2026-11-28 | ST-1.24 | @playwright/test (`apps/web`, dev) | 1.65.1 | Apache-2.0 | Version unchanged from R-3; Chromium 1255 downloaded by `playwright install chromium` (test-only). `npm audit`: 0 vulnerabilities |
| 2026-11-28 | ST-1.04..06 | Azure Verified Modules (R-7), from `br/public:avm/res/…` | `managed-identity/user-assigned-identity` 0.6.0, `key-vault/vault` 0.15.0, `operational-insights/workspace` 0.16.2, `insights/component` 0.8.0, `storage/storage-account` 0.33.3, `app/managed-environment` 0.17.1, `app/container-app` 0.23.1, `container-registry/registry` 0.13.3, `sql/server` 0.23.2, `cache/redis` 0.18.1, `consumption/budget` 0.3.8 | MIT | Latest versions on the registry on 2026-11-28; `insights/action-group` (requested) is not used: the budget emails its contacts directly. AVM telemetry disabled in every call |
| 2026-11-28 | ST-1.07 | coverlet.MTP (tests, R-6) | 10.1.1 | MIT | Coverage on Microsoft.Testing.Platform; not in the architecture tests (instrumentation would show as a layer dependency) |
| 2026-11-28 | ST-1.07 | @vitest/coverage-v8 (`apps/web`, `packages/api-client`, dev, R-6) | 5.1.1 | MIT | Same version as vitest; installed through the upstream feed on the command only (P-07) |
| 2026-11-28 | ST-1.07 | GitHub Actions (R-8), pinned by SHA | checkout v7.0.1, setup-dotnet v6.1.0, setup-node v7.1.0, upload-artifact v7.0.2, dependency-review-action v5.0.1 | MIT | SHAs in `.github/workflows/ci.yml`; Dependabot keeps them current |
| 2026-11-28 | ST-1.07 | gitleaks CLI (R-8) | 8.30.1 | MIT | Downloaded in CI with a pinned SHA-256; local run over the full history: no leaks |

**Finding (ST-1.02): xUnit v3 4.x runs on Microsoft.Testing.Platform (MTP).** The .NET 10 SDK no longer runs MTP projects through
VSTest, so `global.json` sets `"test": { "runner": "Microsoft.Testing.Platform" }` and the command is `dotnet test --solution Alquimio.slnx`.
Consequences for the approved R-2 list (no new package added):

- `Microsoft.NET.Test.Sdk` and `xunit.runner.visualstudio` are VSTest-only and **not installed**. Visual Studio 2022 17.14+ and Rider run MTP tests natively.
- `coverlet.collector` is a VSTest data collector and **does not work under MTP**. Coverage for the ≥ 80 % gate (ST-1.29) will need an
  MTP coverage extension (for example `coverlet.MTP` or `Microsoft.Testing.Extensions.CodeCoverage`). This will be requested as **R-6** before ST-1.29 (R-5 went to `dotnet-ef`, ST-1.11).

**Finding (ST-1.03): npm install path on this machine.** The local npm proxy redirects tarballs to another host, and npm 12 refuses them
(`allow-remote=none`, `EALLOWREMOTE`). Packages are installed with `--registry=<upstream feed>` on the command (owner authorization P-07,
decision log §12); integrity hashes matched. The project `.npmrc` sets `omit-lockfile-registry-resolved=true`, so `package-lock.json`
holds no registry URLs and CI resolves from the public npm registry.
