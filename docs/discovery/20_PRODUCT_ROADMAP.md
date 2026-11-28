# 20 — Product Roadmap & Phase Plan

> Draft v0.4 · Phase 0 · [Index](README.md) · Iteration 5: Phase 1 = **11.2 ew** (bottom-up, D-15 = A: spikes SP-2/SP-3 → Phase 5, Front Door → Phase 4).
> Re-baselined in iteration 3 from [doc 25](25_DECISION_LOG.md):
> **2 engineers** with Claude Code + ECC at ~80 % focus (F-03, A-01), 1 designer (A-02), 2 authors + 1 reviewer at 40 h/week **each** (F-04, A-12 corrected in doc 25 §17),
> **Lean levers applied and R0 kept (D-13)**, Next.js web in MVP + React Native (Expo) app in R2 (D-03a = B), Auth0 (D-05a = A),
> in-browser SQL + Python labs in MVP (D-08, D-08a).
> Effort is in **engineer-weeks (ew)**, given as ranges at ±30 % confidence. Capacity = 2 × 0.8 = **1.6 ew per calendar week**. Re-estimated at the end of Phase 1.

## 1. Changes from the suggested phase structure (and why)

| Suggested | Adjusted | Reason |
|---|---|---|
| Phase 10 "Testing, Security & Optimization" at the end | **Continuous quality gates in every phase**, plus a short hardening phase before each release | Security and testing at the end is the most expensive place to find problems. ECC's workflow (TDD, review per change) assumes continuous gates |
| Phase 1 and 2 sequential | **Run in parallel** (architecture ‖ design) | Independent tracks |
| Phase 3 "Core & Auth" separate from foundations | Merged into **Phase 1 Foundations** as a walking skeleton | Auth is part of the skeleton; it de-risks deployment early |
| Labs (6) before Tips & Articles (7) | **Tips & Articles first (R0)**; Labs (guided + in-browser) built together with the Academy | Simplest content types validate the CMS and start SEO early; course completion depends on labs |
| Mentor AI (8) as one phase | **Split:** L1 in MVP, L2/L3 in R2, L4 later | L1 has no AI risk; L2/L3 need a published corpus and evals |
| Gamification (9) as one phase | **Split:** XP/levels/badges in MVP, streaks/leaderboards in R2 | Basic motivation needed at launch; social features need users |
| Phase 11/12 Production & Handover | Kept, applied **per release** | Every release goes to production |
| — (new) | **Mobile app (React Native / Expo) in R2** | D-03a = B |

## 2. Timeline

```mermaid
gantt
  title Alquimio Learning Platform — indicative plan (2 engineers, Lean MVP)
  dateFormat YYYY-MM-DD
  axisFormat %b %y
  section Phase 0
  Discovery & approvals                         :p0, 2026-11-27, 3w
  section MVP (Release 1)
  P1 Foundations, skeleton, identity (Auth0), admin core :p1, after p0, 7w
  P2 UX & Design System v1                       :p2, after p0, 6w
  P3 Content Core & Studio (Lean)                :p3, after p1, 6w
  P4 Knowledge Hub → R0 public preview           :p4, after p3, 3w
  P5 Academy + Labs (guided + in-browser SQL/Python) :p5, after p4, 9w
  P6 Mentor L1 + Learning Journey v1             :p6, after p5, 3w
  P7 Hardening & R1 launch                       :p7, after p6, 2w
  Avatar commission (off critical path)          :av, after p0, 12w
  Launch content (editorial track, 3 × 40 h/week) :c1, after p0, 24w
  section Release 2
  P8 Mentor L2/L3 (RAG) + AI translation drafts  :p8, after p7, 6w
  P9 Mobile app (React Native / Expo, shared packages) :p9, after p7, 8w
  P10 Gamification v2 + restore Lean items       :p10, after p8, 4w
  section Release 3+
  P11 Payments / Teams / Container labs / Voice   :p11, after p10, 12w
```

**Indicative milestones (from the start of Phase 0):**

| Milestone | Calendar | Basis |
|---|---|---|
| Phase 0 complete | ≈ week 3 | Approvals + gated docs |
| **R0 public preview** (articles + tips) | **≈ month 5** | P1 + P3 + P4 = 23–28 ew ÷ 1.6 ≈ 15–18 weeks after Phase 0 |
| **R1 MVP launch** | **≈ month 8–9** | MVP total 45–58 ew ÷ 1.6 ≈ 28–36 weeks after Phase 0 |
| **R2** (mentor AI + mobile app) | **≈ month 12–15** | R2 total 27–38 ew ÷ 1.6 |

**Interim authoring:** authors start in Phase 0/2, before Studio exists. Until Phase 3 ends they write Markdown with front-matter in a
`content/` Git repository using the ADR-012 directive syntax, and a Phase-3 importer loads it into the Content Core.

**Content capacity check:** launch content ≈ 300–450 h at ≈ 120 h/week (3 people × 40 h, A-12 corrected) ≈ 2.5–4 weeks of editorial work, well inside the 24-week track; content is off the critical path.
The R0 subset (15 articles + 30 tips, ≈ 120–160 h) takes ≈ 1–1.5 weeks of editorial work (A-12 corrected).

## 3. Quality gates that apply to every phase

| Gate | Tool / ECC capability | Threshold |
|---|---|---|
| Plan approved before code | `/ecc:plan` (or `/plan-prd` → `/plan`), `ecc:planner`, `ecc:architect` | Explicit user confirmation |
| Tests first | `ecc:tdd-guide`, `ecc:tdd-workflow`, `ecc:csharp-testing`, `ecc:react-testing` | Red → green → refactor |
| Coverage | `/test-coverage` | ≥ 80 % domain/application |
| Code review | `/code-review`, `ecc:csharp-reviewer`, `ecc:react-reviewer`, `ecc:typescript-reviewer` | No CRITICAL/HIGH open |
| App security | `ecc:security-reviewer` agent + `ecc:security-review` skill + DAST | No High/Critical |
| Agent/config security | `/security-scan` (AgentShield; scans Claude/agent config, **not** app code) | Clean |
| Accessibility | `ecc:a11y-architect`, axe-core in CI | WCAG 2.2 AA |
| i18n parity | `ecc:i18n-sync` skill + CI parity check | 0 missing keys |
| E2E | `ecc:e2e-runner` (Playwright) | Critical journeys green |
| Docs | `/update-docs`, ADRs via `ecc:architecture-decision-records` | Updated per milestone |
| Continuity | `/save-session`, `/resume-session` | Session saved at end of each work block |

## 4. Phase details

### Phase 0 — Discovery & Product Definition (current)
- **Deliverables:** docs 01–25, ADR-013..020, gated docs (06, 09, 12, 15–18, 21), backlog with traceability.
- **ECC:** `ecc:architect`, `ecc:planner` reviews (done in iteration 1); `/ecc:plan` for Phase 1 at the end.
- **DoD:** all decisions in doc 25 resolved (remaining: ADR-001/002/012 confirmation, ADR-013..020 approval); gated docs written. **Effort:** ≈ 3 weeks elapsed.

### Phase 1 — Foundations & Walking Skeleton
- **Scope:** ADR-013..020 accepted; spikes for RAG retrieval (ADR-006), the AI abstraction (ADR-007) and **Auth0 + BFF + GitHub/Google/Microsoft login** (ADR-005); monorepo (Next.js web app, .NET API, shared TS packages prepared for the R2 Expo app); modules + architecture tests; i18n routing (`/es` = es-419, `/en`) and themes; **profile, language preference, consent, 18+ attestation, manual export/delete requests (FR-IAM-03..06, 08), RBAC and role admin, transactional email**; Azure SQL + EF migrations; Bicep/azd for dev/staging/prod in East US; GitHub Actions with OIDC; OpenTelemetry → App Insights; feature flags; budget alerts at $250/$500/$1,000; `www.alquimio.net` DNS, TLS, SPF/DKIM/DMARC; CLAUDE.md + ECC project config.
- **Dependencies:** Azure subscription (Q-02), Auth0 tenant, domain DNS access (A-08).
- **Deliverables:** "hello learner" page in ES/EN behind sign-in in prod; docs 12, 15, 16, 17, 18.
- **Testing:** unit + integration (Testcontainers for SQL), first Playwright smoke, ZAP baseline.
- **Acceptance:** deploy main → staging in < 15 min; prod deploy gated by approval; traces end-to-end; secrets only in Key Vault; GitHub login works.
- **Effort:** **11.2 ew ≈ 7 weeks** (bottom-up backlog, doc 21 §3, after D-15 = A). Spikes in Phase 1: SP-1 (Auth0) and SP-4 (shared cache); Front Door is not provisioned until Phase 4.

### Phase 2 — UX/UI & Design System v1 (parallel to Phase 1)
- **Scope:** "Modern Alchemy" tokens in both themes, component library, key-screen designs, 5–8 user interviews (Q-07), avatar brief and commission (off critical path, needed in Phase 6; **3 states** per Lean lever).
- **Deliverables:** doc 09 DESIGN_SYSTEM, Figma library, Storybook in repo, usability test with 5 users.
- **ECC:** `ecc:a11y-architect`, `ecc:design-system`, `/ui-canvas`, `/gan-design`.
- **Effort:** 4–6 designer-weeks + 2–3 ew.

### Phase 3 — Content Core & Studio (Lean)
- **Scope:** types, per-locale variants, revisions (stored; **diff/restore UI deferred to R2**), workflow, editor + preview (**one theme**), media library (**CDN image transforms instead of resize pipeline**), taxonomy (Q-06 launch set), **email-only notifications**, audit, Git-content importer.
- **Testing:** workflow state machine and permission matrix (every role × transition); XSS corpus for renderer.
- **Effort:** 8–11 ew. Largest MVP risk (R-02); ADR-004 fallback triggers at a 30 % overrun.

### Phase 4 — Knowledge Hub (Tips & Articles) → **R0 public preview**
- **Scope:** **Front Door + WAF provisioning and the publish → revalidate → purge chain (D-15 = A, ADR-013)**, public templates, search over articles/tips, SEO (`hreflang` for `es-419`/`en`, canonical on `www.alquimio.net`), author pages, topic hubs, bookmarks, feedback, admin content overview, analytics incl. retention.
- **Acceptance:** CWV targets met; Lighthouse SEO ≥ 95; 15 articles + 30 tips live in both locales.
- **Effort:** 4–6 ew.

### Phase 5 — Training Academy + Labs (guided + in-browser)
- **Scope:** **standalone courses** (learning paths deferred, Lean), structure snapshots, lessons (reading, YouTube video, quiz), quizzes (**choice and true/false only**, Lean), enrollment, progress, completion rules, **certificate verification page** (PDF deferred, Lean); guided labs (L0) incl. Fabric/Databricks using learners' own trial workspaces (A-10); **in-browser labs: DuckDB-WASM (SQL) and Pyodide (Python) in a sandboxed iframe on `labs.alquimio.net`** with test-based validation (D-08a); courses added to search.
- **Spikes moved here (D-15 = A):** SP-2 (hybrid retrieval: SQL vs Azure AI Search, using the content published by then) and SP-3 (`Microsoft.Extensions.AI` passthrough), both feeding Phase 8.
- **Testing:** completion rules property-tested; snapshot binding; lab → course completion E2E; sandbox boundary security tests (no access to parent origin cookies/storage).
- **Effort:** 13–17 ew (incl. ≈ 1 ew for SP-2 + SP-3).

### Phase 6 — Mentor L1 + Learning Journey v1
- **Scope:** avatar (3 states), onboarding, contextual and progress messages, dashboard, XP, levels, **hard-coded badge rules** (Lean), rules-based recommendations, re-engagement email.
- **Effort:** 4–6 ew.

### Phase 7 — Hardening & Release 1 (MVP) launch
- **Scope:** security sweep, load test (100 concurrent users), a11y manual audit, restore drill, runbooks for the owner as ops lead (Q-14), legal pages reviewed by your lawyer (Q-10), launch checklist, handover pack v1.
- **ECC:** `ecc:security-reviewer`, `ecc:performance-optimizer`, `production-audit`, `delivery-gate`.
- **DoD:** MVP release criteria (doc 19 §4). **Effort:** 3–4 ew.

### Phase 8 — Mentor L2/L3 + AI translation drafts (R2)
- **Scope:** ingestion, retrieval, prompt templates, streaming chat UI, quotas, spend cap, eval suite, AI telemetry; translation drafts in Studio. Model tier chosen by eval (D-07).
- **Dependencies:** ≥ 50 published items as corpus.
- **ECC:** `ecc:rag-pipeline-reviewer`, `eval-harness`, `ai-regression-testing`, `cost-aware-llm-pipeline`, `prompt-caching-strategy`.
- **Effort:** 8–10 ew.

### Phase 9 — Mobile app: React Native / Expo (R2, D-03a = B)
- **Scope:** Expo app (iOS, Android) reusing shared packages (API client, i18n, domain logic, design tokens): catalog, reading, course progress, quizzes, dashboard, mentor. In-browser labs open in a WebView or hand off to the web. App-store accounts and submission.
- **Testing:** component tests + device E2E (e.g., Maestro/Detox, chosen in doc 18).
- **Effort:** 10–15 ew.

### Phase 10 — Gamification v2 + restore Lean items (R2)
- Streaks, opt-in leaderboards, admin-defined badges, learning paths, revision diff/restore UI, certificate PDF, automated export/delete. **Effort:** 9–13 ew.

### Phase 11 — Release 3+ options (each needs its own approval)
- Payments/entitlements (D-01), Organizations & teams, Container labs (L2), .NET in-browser runtime, Voice mentor (L4), Open Badges 3.0.

### Phase 12 — Final certification & technical handover (per major release)
- As-built architecture, runbooks, on-call guide, cost report, ADR log, security and a11y reports, knowledge transfer, `/save-session` archive.

## 5. Effort summary (engineering only, excluding content authoring)

| Release | Phases | Engineer-weeks | Calendar at 1.6 ew/week |
|---|---|---|---|
| R0 (subset of R1) | 1, 3, 4 (+2 in parallel) | ≈ 23–28 ew | ≈ month 5 |
| **R1 (Lean MVP)** | 1–7 | **≈ 45–58 ew** (P1 11.2, P2 2–3, P3 8–11, P4 4–6, P5 13–17, P6 4–6, P7 3–4) | **≈ month 8–9** |
| R2 | 8–10 | ≈ 27–38 ew | ≈ month 12–15 |
| Content (parallel) | — | ≈ 300–450 author/reviewer hours | 2.5–4 weeks at ≈ 120 h/week |
