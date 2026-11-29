# CI — pull request pipeline (ST-1.07)

Workflow: [`.github/workflows/ci.yml`](../../.github/workflows/ci.yml). It runs on every pull request to `main` and on
pushes to `main`, `feature/**` and `ci-demo/**`. Actions are pinned by commit SHA and the token is read-only (R-8, T-12).

## Required checks (doc 18 §6)

| doc 18 §6 | Job | What fails it |
|---|---|---|
| 1. Build + lint + typecheck | `dotnet`, `web` | Any compiler or analyzer warning (warnings are errors); ESLint warning; type error; Prettier drift |
| 2. Unit + integration tests, coverage gates | `dotnet`, `web` | A failing test (SQL Server integration tests run in Testcontainers); .NET Domain + Application < 80 % lines or < 70 % branches ([`Assert-Coverage.ps1`](../../.github/scripts/Assert-Coverage.ps1)); web logic < 80 % lines (Vitest thresholds) |
| 3. Architecture tests + authorization matrix | `dotnet` | A layer or module-boundary violation; an endpoint without a policy. The matrix harness arrives with ST-1.17 |
| 4. OpenAPI diff | `dotnet` | The API contract differs from the committed snapshot (`OpenApiContractTests`) |
| 5. i18n parity + pseudo-locale | `web` | A key missing in `es-419` or `en`. Pseudo-locale build: ST-1.26 |
| 6. axe-core | — | ST-1.26 (needs the axe-core dependency) |
| 7. Dependency and secret scanning | `dotnet`, `web`, `secrets`, `dependency-review` | A vulnerable NuGet package (NuGet audit + `dotnet list package --vulnerable`); `npm audit` high or critical; a PR adding a vulnerable package; any gitleaks finding in the history (even a fake key) |
| 8. IaC lint + what-if | `iac` | Bicep lint diagnostics, a secret literal or SQL login in `infra/`. what-if runs locally until the OIDC sign-in of ST-1.08 |
| 9. Human review + `/code-review` | — | Branch protection: one approving review |

E2E (Playwright, production build) runs in the `web` job. Coverage reports are uploaded as the `coverage-dotnet` artifact.

## Run the same checks locally

```bash
dotnet build Alquimio.slnx -c Release
dotnet test --project tests/Alquimio.ArchitectureTests -c Release --no-build      # never with coverage (instrumentation)
dotnet test --project tests/Alquimio.IntegrationTests -c Release --no-build -- --coverlet --coverlet-output-format cobertura --results-directory coverage/dotnet
pwsh .github/scripts/Assert-Coverage.ps1 -ResultsDirectory coverage/dotnet        # after running every gated test project
npm run lint && npm run typecheck && npm run format:check && npm run test:coverage && npm audit --audit-level=high
pwsh infra/scripts/Test-Infrastructure.ps1
```

## Repository settings (owner, GitHub web UI)

These cannot be set from the repository files; they make the checks **block** a merge:

1. **Settings → Branches → Add branch ruleset** for `main`: require a pull request with 1 approval; require status checks
   `.NET build, tests, coverage, vulnerable packages`, `Web lint, types, tests, coverage, audit, E2E`,
   `Secret scan (gitleaks)`, `IaC lint and checks`, `Dependency review`; require branches to be up to date; block force
   pushes; require linear history (doc 17 §5).
2. **Settings → Code security**: enable Dependency graph, Dependabot alerts, Dependabot security updates, Secret scanning
   and **Push protection** (free for public repositories, T-10).

## Evidence

The acceptance runs (failing test, fake secret, vulnerable package) are recorded in `PHASE1_PROGRESS.md` (Report 12).
