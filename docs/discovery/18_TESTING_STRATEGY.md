# 18 — Testing Strategy

> Draft v0.1 · Phase 0 close-out · [Index](README.md) · Applies ECC rules `common/testing.md`, `csharp/testing.md`, `typescript/testing.md`, `react/testing.md` (TDD, ≥ 80 % coverage).

## 1. Principles

1. **Tests first (TDD).** For each story: write a failing test that encodes an acceptance criterion, make it pass, then refactor (`ecc:tdd-guide`, `tdd-workflow` skill).
2. **Test behaviour, not implementation.** Domain rules are tested through aggregates and application handlers; UI through what the user sees.
3. **Every acceptance criterion maps to at least one automated test.** Story IDs in doc 21 appear in test names, for example `ST-1.12_role_change_is_audited`.
4. **Fast feedback.** The PR pipeline finishes in under 15 minutes; slow suites (load, full ZAP) run on schedule or before release.
5. **No flaky tests on `main`.** A flaky test is quarantined within 24 h with a linked issue, and fixed or deleted within 5 working days.

## 2. Test pyramid and tools

| Layer | Scope | .NET (API, worker) | Web (Next.js) |
|---|---|---|---|
| **Unit** | Domain logic, validators, policies, pure functions | xUnit v3, Shouldly (assertions), NSubstitute | Vitest, Testing Library |
| **Integration** | Endpoint → handler → real SQL; EF mappings; migrations; authorization | `WebApplicationFactory` + **Testcontainers (SQL Server image)** | Vitest + MSW for API mocking; route handler tests |
| **Architecture** | Module boundaries; endpoints must declare policies | ArchUnitNET or NetArchTest (chosen in Phase 1 step 4) | ESLint import boundaries |
| **Contract** | OpenAPI breaking-change detection | `oasdiff` against committed `openapi/v1.json` | Generated client compiles |
| **Authorization matrix** | Every endpoint × every role (ADR-015) | Data-driven test from `tests/authz-matrix.yaml` | — |
| **E2E** | Critical journeys in a real browser, both locales and themes | — | **Playwright** (`ecc:e2e-runner`) |
| **Accessibility** | WCAG 2.2 AA automated checks | — | `@axe-core/playwright` on every page template |
| **i18n** | Key parity ES/EN, pseudo-locale expansion | Resource parity test | Parity script + pseudo-locale build (`ecc:i18n-sync`) |
| **Security** | Headers, CSP, DAST, dependency/secret scanning | Analyzers, vulnerable-package gate | ZAP baseline (staging), `npm audit` gate |
| **Performance** | Latency and throughput targets (NFR-PERF, NFR-SCAL) | k6 against staging (Phase 7, then monthly) | Lighthouse CI on templates |
| **AI evals** (Phase 8) | Retrieval, groundedness, refusal, injection (doc 13 §8) | Eval harness (`eval-harness` skill) | — |
| **Mobile** (R2) | Components and device journeys | — | Jest/Testing Library for React Native + Maestro or Detox (decided in R2) |

## 3. Coverage targets

| Area | Target | Enforced |
|---|---|---|
| Domain + application layers (.NET) | **≥ 80 % lines**, ≥ 70 % branches | CI gate (`/test-coverage`) |
| Web: shared packages and server logic (BFF, i18n, utils) | ≥ 80 % lines | CI gate |
| Web: React components | Behavioural tests for every interactive component; no numeric gate | Review |
| Authorization matrix | **100 % of endpoints** | CI gate |
| Critical E2E journeys | 100 % passing in both locales | Release gate |

## 4. Test data and environments

- **Synthetic data only** in dev, staging and tests. A deterministic seed builder creates users per role (`learner@test`, `author@test`, …).
- **Auth in tests:** integration tests use a local test token issuer with the same validation rules as Auth0. E2E tests in staging use dedicated Auth0 test users with MFA bypass limited to the staging tenant.
- Each integration test class gets an isolated database via Testcontainers, with migrations applied at start-up so migrations are tested on every run.

## 5. Security testing cadence

| When | What |
|---|---|
| Every PR | `ecc:security-reviewer` agent on the diff; analyzers; dependency + secret scan; authorization matrix |
| Every staging deploy | ZAP baseline scan; security header and CSP checks; cookie flag checks |
| Before each release | Full `ecc:security-reviewer` sweep; manual review of the matrix and new endpoints; `/security-scan` (AgentShield) on agent configuration |
| Phase 5 | Lab sandbox boundary tests (T-13, T-14 in doc 12) |
| Phase 8 | Prompt-injection and data-leakage eval suites |

## 6. Required PR checks (branch protection on `main`)

1. Build + lint + typecheck (.NET and web)
2. Unit + integration tests, coverage gates
3. Architecture tests + authorization matrix
4. OpenAPI diff (no unapproved breaking change)
5. i18n parity + pseudo-locale build
6. axe-core on changed page templates (Playwright smoke)
7. Dependency and secret scanning
8. IaC lint + what-if (when `infra/` changes)
9. Human review + `/code-review` with the language reviewer agent (`ecc:csharp-reviewer`, `ecc:typescript-reviewer`, `ecc:react-reviewer`)

## 7. Definition of Done (per story)

- [ ] Acceptance criteria encoded as tests that were written first and now pass
- [ ] Coverage gates hold; no new flaky tests
- [ ] Authorization matrix updated for new endpoints
- [ ] UI strings in both locales; axe clean; keyboard path verified
- [ ] Logs contain no PII; traces present
- [ ] Docs/ADRs updated if behaviour or architecture changed (`/update-docs`)
- [ ] Reviewed by a human and the ECC reviewer agent; no CRITICAL/HIGH findings open
