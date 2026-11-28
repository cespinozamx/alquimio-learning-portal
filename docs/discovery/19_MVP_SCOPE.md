# 19 — MVP Scope

> Draft v0.1 · Phase 0 · [Index](README.md) · **Requires approval (D-02).**

## 1. MVP hypothesis

> *Spanish- and English-speaking tech professionals will register, complete a course **including a hands-on lab**,
> and return, if the content is bilingual, practical and well-guided.*

The MVP must prove the full **learn → practice → validate → recognize** loop with real content. It does not
need to prove AI chat, in-browser execution or leaderboards yet.

**Success thresholds and kill criteria (measured over the first 90 days after R1; to be confirmed in D-02):**

| Metric | Success | Pivot / rethink if below |
|---|---|---|
| Visitor → registration | ≥ 4 % | 1.5 % |
| Registered → course enrollment | ≥ 50 % | 25 % |
| Enrolled → course completed (incl. lab) | ≥ 20 % | 8 % |
| **Return:** registered users active in week 4 | ≥ 25 % | 10 % |
| Share of learners using ES content | tracked (validates bilingual thesis) | — |

## 2. In scope (MVP = Release 1)

| Epic | Includes | FRs |
|---|---|---|
| **EP-01 Foundations** | Repo, CI/CD, IaC (dev/staging/prod), observability, feature flags, i18n framework, themes | FR-PLT-01/02/07; NFR-SEC-02/03, NFR-OBS-01/02, NFR-I18N-01, NFR-COST-01/02, NFR-MNT-02 |
| **EP-02 Identity & Profile** | Auth0 sign-up/in (email + GitHub + Google + Microsoft), profile, language preference, consent, 18+ attestation, manual export/delete, RBAC, role admin, transactional email | FR-IAM-01..06, 08, FR-PLT-03 |
| **EP-03 Design System v1** | Tokens, core components, layouts, accessibility baseline, avatar L1 asset | FR-PLT-02; NFR-A11Y-01..04 |
| **EP-04 Content Core & Studio** | Types, per-locale variants, revisions, workflow, Markdown editor + preview, media library, taxonomy | FR-CMS-01..07, 09, 11 (manual) |
| **EP-05 Knowledge Hub** | Articles, Tips, author pages, topic hubs, search (SQL full-text), SEO | FR-ART-01..07, FR-TIP-01..04 |
| **EP-06 Academy** | Catalog, paths, courses, lessons (reading/video/quiz), enrollment, progress, completion, certificate + verification | FR-ACD-01..08 |
| **EP-07 Labs: Guided (L0) + In-browser (L1, D-08)** | Lab definitions, steps, checkpoints, assets, completion; sandboxed in-browser runtimes (SQL + Python, approved D-08a) on `labs.alquimio.net` | FR-LAB-01..05, 08 (scripted) |
| **EP-08 Mentor L1** | Avatar states, onboarding flow, contextual and progress messages, controls | FR-MEN-01..04 |
| **EP-09 Learning Journey v1** | Dashboard, XP, levels, small badge set, rules-based recommendations, re-engagement email | FR-GAM-01..04, 07, FR-PLT-09 |
| **EP-10 Admin & Analytics** | Audit viewer, content status overview, funnel **and retention** analytics, in-app notifications, legal pages | FR-PLT-04..06, 08 |
| **EP-11 Launch content** | Content plan in doc 14 §7 (parallel editorial track) | BR-04 |

## 3. Out of scope for MVP (planned later)

| Deferred | To | Why |
|---|---|---|
| Mentor L2/L3 (chat + RAG) | R2 | Needs published content corpus + eval set; cost/risk controls |
| AI translation drafts | R2 | Same AI foundation as mentor |
| Streaks, leaderboards | R2 | Retention features need a user base to matter |
| Scheduled publishing, semantic related content | R2 | Nice-to-have |
| Container labs (L2), cloud labs (L3) | R3+ | Security and cost; separate decision |
| Payments, organizations/teams, SSO per org | R3 (D-01) | Validate demand first |
| Voice mentor (L4), Open Badges | R3+ | — |
| Public comments / community | Not planned | Moderation cost |

## 4. MVP release criteria (Definition of Done for Release 1)

1. All in-scope FRs have passing acceptance tests. Critical journeys (register → enroll → lesson → quiz → lab → certificate, in both locales) pass E2E in CI.
2. NFR gates: WCAG 2.2 AA (axe clean + manual audit), CWV targets on templates, 0 High/Critical security findings, ≥ 80 % coverage on domain/application layers, load test at target.
3. Launch content in doc 14 §7 is published in **both** locales.
4. Runbooks, backup restore drill and alerting are verified. Budget alerts are active.
5. Privacy policy, terms and accessibility statement are published (legal review, Q-10).

## 5. "Lean MVP" option (from `ecc:planner` review, part of D-02)

To test the hypothesis faster, these can be cut or simplified, saving ≈ 6–9 ew and ≈ 1.5–2 months:

| Item | Lean alternative |
|---|---|
| FR-CMS-04 diff/restore UI | Revisions stored; diff/restore UI in R2 |
| FR-CMS-09 preview in both themes | Preview in one theme |
| FR-CMS-06 image auto-resize | CDN/on-the-fly image transforms |
| FR-PLT-04 in-app notifications | Email only |
| FR-GAM-04 admin-defined badges | Hard-coded badge rules |
| FR-ACD-08 learning paths | Standalone courses at launch |
| FR-ACD-05 "ordering" questions | Choice and true/false only |
| FR-ACD-07 certificate PDF | Verification page only; PDF in R2 |
| FR-MEN-01 six avatar states | 3 states (idle, explain, celebrate) |

**Status: APPLIED to the MVP (D-13 approved).** Every item above is out of the MVP and restored in R2 (doc 20, Phase 10). The epics in §2 are read with these reductions.

## 6. Internal milestone before MVP

**R0 "Knowledge Hub preview"** = EP-01..05 + EP-10 (partial). It is a public, SEO-indexed articles & tips site that
starts building audience and search ranking ~2–3 months before the Academy launch, and validates the content
pipeline in production. Recommended, but optional (part of D-02).
