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
