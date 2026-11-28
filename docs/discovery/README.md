# Alquimio Learning Platform — Discovery Workspace (Phase 0)

> Status: **Phase 0 — close-out (iteration 5)** · Date: 2026-11-27 · Phase 1 plan approved (P-03); **all ADRs 001–020 Accepted**.
> Official decisions: [25_DECISION_LOG.md](25_DECISION_LOG.md). Remaining before code (doc 25 §8.5): D-16 (repo visibility), G-03 (git identity), then P-04 (first commit + push).

## Document status

Status legend: **Draft v0.1** = substantive content, awaiting review · **Gated** = intentionally not
written yet because its content depends on a pending decision (writing it now would be speculative
placeholder work, which the execution rules forbid).

| #  | Document | Status | Gated on |
|----|----------|--------|----------|
| 01 | [PRODUCT_VISION](01_PRODUCT_VISION.md) | Draft v0.1 | — |
| 02 | [BUSINESS_REQUIREMENTS](02_BUSINESS_REQUIREMENTS.md) | Draft v0.1 | Business model (D-01) |
| 03 | [FUNCTIONAL_REQUIREMENTS](03_FUNCTIONAL_REQUIREMENTS.md) | Draft v0.1 | — |
| 04 | [NON_FUNCTIONAL_REQUIREMENTS](04_NON_FUNCTIONAL_REQUIREMENTS.md) | Draft v0.1 | Availability/SLA target (D-10) |
| 05 | [USER_PERSONAS](05_USER_PERSONAS.md) (incl. RBAC) | Draft v0.1 | — |
| 06 | USER_JOURNEYS | Gated (key journeys summarized in doc 05) | User interviews (Q-07 = yes, to schedule) |
| 07 | [INFORMATION_ARCHITECTURE](07_INFORMATION_ARCHITECTURE.md) | Draft v0.1 | — |
| 08 | [UX_UI_DESIGN_STRATEGY](08_UX_UI_DESIGN_STRATEGY.md) | Draft v0.1 (direction) | Brand direction (D-09) |
| 09 | DESIGN_SYSTEM | Unblocked (D-09 approved) → produced in Phase 2 | — |
| 10 | [TECHNICAL_ARCHITECTURE](10_TECHNICAL_ARCHITECTURE.md) | Draft v0.1 | Stack ADRs (D-03..D-07) |
| 11 | [ARCHITECTURE_DECISION_RECORDS](11_ARCHITECTURE_DECISION_RECORDS.md) | **All 20 ADRs Accepted** | — |
| 12 | [SECURITY_ARCHITECTURE](12_SECURITY_ARCHITECTURE.md) | Draft v0.1 (Phase 1 + lab sandbox scope) | — |
| 13 | [AI_MENTOR_ARCHITECTURE](13_AI_MENTOR_ARCHITECTURE.md) | Draft v0.1 | Model/provider (D-07) |
| 14 | [CONTENT_MANAGEMENT_MODEL](14_CONTENT_MANAGEMENT_MODEL.md) | Draft v0.1 | Build-vs-buy CMS (D-04) |
| 15 | [DATA_MODEL](15_DATA_MODEL.md) | Draft v0.1 (Phase 1 schemas in full; later schemas reserved) | — |
| 16 | [API_STRATEGY](16_API_STRATEGY.md) | Draft v0.1 (conventions + Phase 1 endpoints) | — |
| 17 | [DEPLOYMENT_STRATEGY](17_DEPLOYMENT_STRATEGY.md) | Draft v0.1 (app-store pipeline detailed in R2) | — |
| 18 | [TESTING_STRATEGY](18_TESTING_STRATEGY.md) | Draft v0.1 | — |
| 19 | [MVP_SCOPE](19_MVP_SCOPE.md) | Draft v0.1 | Your approval (D-02) |
| 20 | [PRODUCT_ROADMAP](20_PRODUCT_ROADMAP.md) | Draft v0.4 (Phase 1 = 11.2 ew) | — |
| 21 | [PROJECT_BACKLOG](21_PROJECT_BACKLOG.md) | Draft v0.2 (Phase 1 stories, D-15 = A applied) | — |
| 22 | [RISK_REGISTER](22_RISK_REGISTER.md) | Draft v0.1 | — |
| 23 | [COST_ESTIMATION](23_COST_ESTIMATION.md) | Draft v0.1 (order of magnitude) | Traffic assumptions (Q-05) |
| 24 | [DISCOVERY_SUMMARY](24_DISCOVERY_SUMMARY.md) | Draft v0.2 | — |
| 25 | [DECISION_LOG](25_DECISION_LOG.md) | **Official** (iterations 2–5) | — |

## Traceability conventions

| Prefix | Meaning | Defined in |
|--------|---------|------------|
| `BR-nn` | Business requirement | 02 |
| `FR-<DOM>-nn` | Functional requirement (DOM = ACD, LAB, TIP, ART, MEN, GAM, CMS, IAM, PLT) | 03 |
| `NFR-<CAT>-nn` | Non-functional requirement | 04 |
| `ADR-nnn` | Architecture decision | 11 |
| `D-nn` | Decision awaiting approval | 24 |
| `Q-nn` | Open question | 24 (answers in 25) |
| `A-nn` | Assumption (to validate) | 25 |
| `F-nn` | Owner follow-up | 25 |
| `R-nn` | Risk | 22 |
| `EP-nn` | Epic | 19 (→ 21) |

Each FR cites its source BR; each epic cites the FRs it covers; each ADR cites the NFRs it serves.
