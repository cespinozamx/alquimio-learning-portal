# CLAUDE.md — Alquimio Learning Platform

Bilingual (es-419 / en) technology learning platform. Product and architecture decisions live in `docs/discovery/`;
**`docs/discovery/25_DECISION_LOG.md` is the official source of decisions** and `11_ARCHITECTURE_DECISION_RECORDS.md` holds ADR-001..020 (all Accepted).
Do not re-open an accepted decision without the owner's approval.

## Current phase

**Phase 1 — Foundations & Walking Skeleton** (plan: `/ecc:plan` approved; backlog: `docs/discovery/21_PROJECT_BACKLOG.md`).
Branch: `feature/phase-1-foundations`. Progress and evidence: `docs/engineering/PHASE1_PROGRESS.md`.

## Repository layout

| Path | Contents | Story |
|---|---|---|
| `src/Alquimio.Api/` | ASP.NET Core host of the modular monolith (ADR-001) | ST-1.09 |
| `src/Alquimio.Worker/` | Background worker host: outbox dispatcher (ADR-016) and health probes | ST-1.13 |
| `src/BuildingBlocks/` | Cross-cutting primitives shared by modules (results, errors, outbox abstractions) | ST-1.09, ST-1.13 |
| `src/Modules/<Module>/` | One bounded context per folder, layered Domain → Application → Infrastructure → Endpoints | ST-1.11+ |
| `apps/web/` | Next.js (React + TypeScript) web app and BFF (ADR-003, ADR-014) | ST-1.03, ST-1.24 |
| `packages/` | Shared TypeScript packages (generated API client, i18n, design tokens) reused by the R2 Expo app | ST-1.09, ST-1.24 |
| `infra/` | Bicep + azd (ADR-010) | ST-1.04..06 |
| `tests/` | .NET test projects, architecture rules (`tests/Alquimio.ArchitectureTests/README.md`) and the authorization matrix | ST-1.10, ST-1.17 |
| `docs/` | Discovery (`docs/discovery`), engineering notes (`docs/engineering`), spikes (`docs/spikes`) | — |

## Commands

```bash
dotnet build Alquimio.slnx -c Release      # must pass with 0 warnings (warnings are errors)
dotnet test --solution Alquimio.slnx       # Microsoft.Testing.Platform runner (global.json "test.runner"), xUnit v3
dotnet list Alquimio.slnx package --vulnerable --include-transitive
```
CI (`.github/workflows/ci.yml`) runs every check of doc 18 §6; how to run them locally and the required GitHub settings:
`docs/engineering/CI.md`.

Web (npm workspaces, from the root; see `apps/web/README.md`):

```bash
npm install && npm run lint && npm run typecheck && npm run test && npm run format:check
npm audit
npm run test:coverage                      # web coverage gate (>= 80 % lines, ST-1.07)
npm run generate -w @alquimio/api-client   # after refreshing the OpenAPI snapshot (ALQUIMIO_UPDATE_OPENAPI=1 dotnet test ...)
```

## Engineering rules (summary — ECC rules `common`, `csharp`, `typescript`, `react` apply in full)

1. **Plan → TDD → review → verify.** Write the failing test first; name tests with the story ID (`ST-1.12_...`).
2. **Clean Architecture per module:** Domain has no framework dependencies; Application depends only on Domain (plus `Microsoft.Extensions.Logging.Abstractions`, D-24); Infrastructure implements Application ports; Endpoints are thin. No cross-module references except through published contracts (enforced by architecture tests, ST-1.10).
3. **SOLID, small files, no duplication:** shared code goes to `BuildingBlocks` only when two modules need it.
4. **Default deny:** every endpoint declares an authorization policy (ADR-015).
5. **No secrets in code, config or chat.** Key Vault + Managed Identity only (doc 12).
6. **No PII in logs:** log opaque IDs only (ADR-019).
7. **i18n:** no literal UI strings; every key exists in `es-419` and `en`.
8. **Traceability:** commits, tests and PRs reference story IDs (ST-x.yy) and the FR/NFR/ADR they implement.
9. **Document each module** with a `README.md` (purpose, public contracts, data owned, stories).

## Owner approval required before (Phase 1 authorization §6)

- Adding any new external dependency (NuGet, npm, CLI tool): request it in `docs/engineering/DEPENDENCIES.md`.
- Changing an accepted architectural decision.
- Deleting existing files or running destructive operations.
- Deploying resources to Azure.
- Pushing to any remote. **Never commit directly to `main`.**

## Git

- Feature branches from `main`; conventional commits (`feat:`, `fix:`, `docs:`, `test:`, `chore:`, `build:`), with the story ID in the body.
- Commit identity is the owner's GitHub noreply address (public repository).
- Line endings are normalized by `.gitattributes` (LF).

## ECC responsibilities (installed agents, skills and commands only)

| Area | Agents | Skills / commands |
|---|---|---|
| Software architecture | `ecc:architect`, `ecc:code-architect` | `ecc:architecture-decision-records`, `ecc:hexagonal-architecture`, `/ecc:plan` |
| Backend (.NET) | `ecc:csharp-reviewer`, `ecc:tdd-guide`, `ecc:build-error-resolver` | `ecc:dotnet-patterns`, `ecc:csharp-testing`, `ecc:api-design`, `ecc:backend-patterns` |
| Frontend (React/TS) | `ecc:react-reviewer`, `ecc:typescript-reviewer`, `ecc:a11y-architect`, `ecc:react-build-resolver` | `ecc:react-patterns`, `ecc:frontend-patterns`, `ecc:react-testing`, `ecc:i18n-sync`, `ecc:frontend-a11y` |
| Database | `ecc:database-reviewer` (PostgreSQL-oriented: use its general checks only) + `ecc:csharp-reviewer` for EF Core | `ecc:database-migrations` |
| Quality assurance | `ecc:tdd-guide`, `ecc:pr-test-analyzer`, `ecc:e2e-runner`, `ecc:silent-failure-hunter` | `ecc:tdd-workflow`, `ecc:e2e-testing`, `/test-coverage`, `ecc:verification-loop` |
| Security | `ecc:security-reviewer` | `ecc:security-review`, `/security-scan` (agent/MCP config only, not app code) |
| Documentation | `ecc:doc-updater` | `/update-docs`, `/save-session` |
| General review | `ecc:code-reviewer` | `/code-review` |

## Environment notes

- Windows; Git Bash + PowerShell. .NET SDK: `global.json` requires 10.0.404 or a later 10.0 feature band (`rollForward: latestFeature`).
- Node: minimum Node 24 LTS (this machine has Node 26 / npm 12).
- `.editorconfig` `:warning` rules become build errors (warnings-as-errors + `EnforceCodeStyleInBuild`), by design.
- npm on this machine goes through a corporate proxy; with `allow-remote=none`, installs need `--registry=<upstream feed>` on the command (decision log P-07). Never commit registry URLs (`.npmrc` omits them from the lockfile).
- Installed locally: Docker (Testcontainers integration tests run here and in CI, D-22), Azure CLI, Bicep, azd. Signed in to the
  Azure subscription named in D-25; signing in does not authorize deployments (A-33). Azure scope is validate-only (D-26).
- Not installed locally: pnpm, gh, Python.
