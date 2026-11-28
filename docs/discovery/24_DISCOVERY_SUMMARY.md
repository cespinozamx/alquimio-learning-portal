# 24 — Discovery Summary & Report

> Phase 0 · Iteration 1 · 2026-11-27 · [Index](README.md)
>
> **Iteration 2 (2026-11-27):** owner answers to Q-01..Q-17 and verdicts on D-01..D-12 are recorded in
> [25_DECISION_LOG.md](25_DECISION_LOG.md), which is the official source. Sections 11–12 below are kept as the iteration-1 record.
> Product renamed to **Alquimio Learning Platform** (Q-11).
>
> **Iteration 3 (2026-11-27):** D-03a (Next.js web + Expo app in R2), D-05a (Auth0), D-08a (SQL + Python in-browser) and D-13 (Lean MVP + R0)
> approved; team corrected to **2 engineers** (F-03). Re-baselined plan: **R0 ≈ month 4–5, MVP ≈ month 7–9, R2 ≈ month 12–14** (doc 20).

## 1. Starting point

- **Repository:** empty (no commits, no code, no CLAUDE.md). This is a true greenfield.
- **ECC installed:** v2.2.3 plugin with 72 agents, all requested commands present (`/ecc:plan`, `/code-review`, `/security-scan`,
  `/test-coverage`, `/update-docs`, `/save-session`, `/resume-session`), rules for `common`, `csharp`, `react`, `typescript`, and
  hooks active on the "standard" profile (including a Fact-Forcing Gate on first file writes).
- **ECC findings that affect the plan:**
  1. `/security-scan` runs AgentShield over **agent/hook/MCP/secret config**, not application code. App security reviews use the `ecc:security-reviewer` agent and the `security-review` skill.
  2. `ecc:database-reviewer` is PostgreSQL-oriented. With Azure SQL there is no dedicated ECC DB reviewer (ADR-006 note).
  3. The `chrome-devtools` MCP server is currently failing to connect. Browser QA will use Playwright (`ecc:e2e-runner`) until it is fixed.
  4. ECC's 80 % coverage rule and plan → TDD → review workflow are adopted as phase gates (doc 20 §3).

## 2. Product vision (doc 01)

A bilingual (ES/EN) learning platform that joins **structured courses, hands-on labs and quick-reference knowledge**
in one premium experience, guided by **Alquimio**, an original, grounded AI mentor. The core loop is *learn → practice → validate → recognize*.

## 3. Scope & functional domains (docs 03, 14)

Eight domains: Academy, Labs, Tips & Tricks, Articles, Mentor, Gamification, plus the enabling domains Content Management and
Identity/Platform. There are **~75 functional requirements** with IDs, release tags and source business requirements.
Main scoping insight: "Architecture", "Troubleshooting" and "Documentation" are **subtypes** of Article/Tip, not separate modules.

## 4. Personas & RBAC (doc 05)

The four learner personas (Developer, Data Engineer, Cloud Architect, Beginner) are **segments of one `Learner` role**,
differentiated by profile data. Operator roles are `Author`, `Reviewer`, `ContentAdmin` and `PlatformAdmin` (later `OrgManager`),
with mandatory MFA for staff roles and separation of duties (no self-approval; admins don't publish).

## 5. Proposed architecture (docs 10, 11)

- **Modular monolith** in .NET 10 (Clean Architecture per module, DDD in Content/Academy/Labs, outbox events).
- **Next.js (React + TypeScript)** for SSR/ISR public content and the learner app, with a BFF for secure sessions. *This changes the baseline's implicit SPA.*
- **Azure SQL serverless** (full-text now, native vectors for RAG; Azure AI Search only when measured need arises).
- **Entra External ID** for identity (B2C is closed to new customers).
- **Microsoft Foundry + `Microsoft.Extensions.AI`** for model-agnostic AI.
- **Container Apps + Front Door**, Bicep + azd, GitHub Actions with OIDC, OpenTelemetry → Azure Monitor.
- **External video host** (Azure Media Services is retired).
- **Markdown + allowlisted components** (no MDX) for safe multi-author content.

**Baseline stack validation:** .NET 10, React/TS, Azure SQL, Azure AI/Foundry, Azure, IaC and CI/CD are all **confirmed as
sound**, with two refinements (React → Next.js SSR; "search infrastructure" deferred behind a measured trigger) and
explicit alternatives documented (PostgreSQL + pgvector, Terraform, Auth0, headless CMS).

## 6. UX/UI direction (docs 07, 08)

"**Modern Alchemy**": deep navy surfaces, electric-blue actions, purple reserved for the mentor/AI, gold for achievements, with
contrast-checked token pairs for both themes. Typography direction A: Fraunces (display) + Inter + JetBrains Mono.
Locale-first IA (`/es`, `/en`), topic hubs that connect all formats, ⌘K search, and a separate `/me`, `/studio` and `/admin`. WCAG 2.2 AA is an acceptance criterion.

## 7. AI Mentor concept (docs 08 §6, 13)

**Alquimio** is an original modern alchemist carrying *the Crucible*, a floating hexagonal flask whose light expresses the
mentor's state. The design deliberately avoids hat/beard/staff wizard tropes, and is built as a Rive state machine.
Evolution: **L1 scripted guide (MVP)** → **L2+L3 together: grounded RAG chat with mandatory citations (R2)** → **L4 voice (R3+)**,
gated by an evaluation suite, quotas and a spend cap with automatic fallback.

## 8. MVP (doc 19)

Release 1 contains Foundations, Identity, Design System v1, Content Core & Studio, Knowledge Hub (articles/tips/search/SEO),
Academy (paths, courses, quizzes, progress, certificates), **Guided Labs (L0)**, **Mentor L1** and Learning Journey v1 (XP, levels,
badges, dashboard). An optional **R0 public preview** (articles & tips) builds SEO about 3 months earlier.

## 9. Roadmap (doc 20)

The phases were re-sequenced: testing/security became continuous gates, design runs in parallel with foundations, Tips &
Articles come before Labs, Guided Labs are built together with the Academy, and Mentor and Gamification are split across releases.
Indicative timeline with 2 engineers: **R0 ≈ month 5–6, MVP ≈ month 9–10, R2 ≈ month 13–14**. MVP engineering ≈ **40–53 engineer-weeks**,
with a Lean MVP lever set (doc 19 §5) saving ≈ 6–9 ew.

**Specialist review (ECC agents, iteration 1):** `ecc:architect` and `ecc:planner` independently reviewed this package. Changes adopted:
- CSP split between hash-based (cached pages) and nonce-based (dynamic routes), so ISR keeps working.
- Prod Azure SQL runs without auto-pause.
- Phase-1 spikes for hybrid RAG retrieval and for the AI abstraction.
- Eight new ADRs required before Phase 1 (ADR-013..020: web caching/invalidation, BFF trust, authorization, outbox, locale/snapshot binding, AI spend cap, retention/erasure, region/DR).
- Effort re-estimated (the first draft's timeline and effort table disagreed).
- Labs merged into the Academy phase to fix a dependency inversion.
- Avatar commission moved off the critical path.
- MVP success and kill criteria added, plus retention metrics and a re-engagement email.
- A rule that certificate labs need a verifiable checkpoint.
- Ten new risks (R-17..R-26).

## 10. Top risks & dependencies (doc 22)

| Top risks | Score |
|---|---|
| R-01 Launch content volume and bilingual quality | 20 |
| R-06 Untrusted code execution in advanced labs (deferred out of MVP) | 20 |
| R-12 Unknown team capacity | 16 |
| R-03 Mentor hallucination | 15 |
| R-17 Next.js web-tier caching/CSP/BFF complexity (architect's top risk) | 12 |

**External dependencies:** Azure subscription & Entra tenant; domain name; illustrator for the avatar; authors and native editors;
video host account; legal review; Foundry model access in the chosen region.

**Costs (doc 23):** platform ≈ $150–580/month in production for MVP scale (non-prod ≈ $5–120). Mentor LLM cost is driven by
model tier and usage (e.g., at 5k MAU: ≈ $60 Haiku 5.5 / ≈ $1,000 Sonnet 5.5 / ≈ $2,000 Opus 5.5 per month under stated assumptions).

## 11. Open questions

| ID | Question | Why it matters |
|----|----------|----------------|
| Q-01 | What team will build this (number of engineers, designer, authors) and with what availability? | Roadmap and estimates |
| Q-02 | Do you already have an Azure subscription / Entra tenant / agreement (EA, MCA, startup credits)? | Pricing, provisioning |
| Q-03 | Is there existing content (courses, articles, labs) to migrate? Who are the first authors? | R-01, critical path |
| Q-04 | Which Spanish variant: neutral Latin American (es-419), Mexico (es-MX) or Spain (es-ES)? | Copy, SEO, voice |
| Q-05 | Expected audience at 6 and 12 months (MAU) and target regions? | Costs, data residency, privacy law |
| Q-06 | Which technologies does the launch catalog cover (Azure, .NET, Data, AI…)? | Taxonomy, labs, authors |
| Q-07 | Can we interview 5–8 target users before Phase 2? | Persona validation |
| Q-08 | Is the name "Alquimio" / "Alquimio Learning Platform" trademark-cleared, and is the domain owned? | R-09 |
| Q-09 | Is GitHub sign-in required at launch? | Identity configuration |
| Q-10 | Who provides legal/privacy review? | R-13, launch criteria |
| Q-11 | Is the ".NET" suffix in the name acceptable from a trademark standpoint, given it may imply Microsoft affiliation? | Brand/legal |
| Q-12 | What is the monthly budget ceiling (platform + AI) for year 1? | Cost caps, model tier |
| Q-13 | Who reviews content in each locale (named Reviewer per language)? | Separation of duties (R-20) |
| Q-14 | Who owns operations and on-call after launch? | Runbooks, SLA (D-10) |
| Q-15 | Minimum age / minors policy? | Privacy law, consent flows |
| Q-16 | Is a manual (admin-assisted) data export/delete acceptable at MVP, automated later? | Scope of FR-IAM-04 |
| Q-17 | Preferred video host (free YouTube unlisted vs. paid privacy-focused host)? | ADR-011, consent (R-23) |

## 12. Decisions requiring your approval

| ID | Decision | Recommendation | Alternatives |
|----|----------|----------------|--------------|
| **D-01** | Business model at launch | Free with registration; model for freemium/B2B later | Freemium at launch; B2B first |
| **D-02** | MVP scope (doc 19), success/kill criteria, optional R0 preview, Lean levers | Approve full MVP **with** R0; pre-approve Lean levers (doc 19 §5) as contingency | Lean MVP from the start; without R0 |
| **D-03** | Frontend rendering (ADR-003) | Next.js SSR/ISR | Vite SPA; Astro; Blazor |
| **D-04** | CMS build vs buy (ADR-004) | Build Content Core, with Git-based fallback | Headless CMS; Git-based from start |
| **D-05** | Identity provider (ADR-005) | Entra External ID, **conditional on Q-09 (GitHub login) and a Phase-1 spike** | Auth0; Keycloak; ASP.NET Identity |
| **D-06** | Database (ADR-006) | Azure SQL serverless + native vectors | PostgreSQL + pgvector |
| **D-07** | AI platform & model tier for the mentor (ADR-007) | Foundry + `Microsoft.Extensions.AI`; choose tier after evals (cost table in doc 23) | Direct provider APIs; other model families |
| **D-08** | Lab execution roadmap (ADR-008) | L0 in MVP, L1 in R2, L2/L3 by separate decision | In-browser labs in MVP |
| **D-09** | Brand direction & typography (doc 08) | "Modern Alchemy", Direction A; commission avatar illustrator | Direction B "Pure Tech" |
| **D-10** | Availability target / SLA | 99.5 % MVP, 99.9 % from R3 | 99.9 % from launch (higher cost) |
| **D-11** | Hosting & IaC (ADR-009/010) | Container Apps + Front Door; Bicep + azd | App Service; Terraform |
| **D-12** | Roadmap re-sequencing (doc 20 §1) | Approve adjusted phases | Keep original 12-phase sequence |

## 13. Recommended next phase

**Complete Phase 0 (iteration 2)**, then start **Phase 1 (Foundations) ‖ Phase 2 (Design)**:

1. You answer Q-01…Q-17 and decide D-01…D-12.
2. I update the ADRs to *Accepted*, write ADR-013..020, write the gated docs (06 User Journeys, 09 Design System brief, 12 Security Architecture/threat
   model, 15 Data Model, 16 API Strategy, 17 Deployment, 18 Testing Strategy, 21 Backlog with FR→story→test traceability).
3. Then I run `/ecc:plan` for Phase 1 (walking skeleton) and wait for your confirmation before any code is written, per ECC's plan gate.
