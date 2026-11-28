# 22 — Risk Register

> Draft v0.1 · Phase 0 · [Index](README.md) · Scoring: Probability (1–5) × Impact (1–5).

| ID | Risk | P | I | Score | Mitigation | Owner |
|----|------|:-:|:-:|:-:|------------|-------|
| R-01 | **Content is the bottleneck:** not enough bilingual, quality content at launch | 4 | 5 | 20 | Start the editorial track in Phase 2; R0 preview; content plan with named authors (Q-03); AI translation drafts in R2 | Content Admin |
| R-02 | Custom CMS effort overruns | 3 | 4 | 12 | Reuse editor components; strict MVP editor scope; ADR-004 fallback to Git-based authoring | Tech lead |
| R-03 | Mentor hallucinations damage credibility | 3 | 5 | 15 | L3 grounding with mandatory citations, refusal threshold, eval gate before enablement, feedback loop | AI lead |
| R-04 | AI cost overrun | 3 | 4 | 12 | Quotas, daily spend cap with L1 fallback, prompt caching, model-tier decision based on measured cost (doc 23) | Platform Admin |
| R-05 | Prompt injection / misuse of mentor | 3 | 4 | 12 | Injection eval set, scoped tools (none with side effects), monitoring, rate limits | Security |
| R-06 | Untrusted code execution (L2/L3 labs) abused (crypto-mining, exfiltration) | 4 | 5 | 20 | Not in MVP; ACA dynamic sessions with Hyper-V isolation, egress deny, quotas, threat model before R3 | Security |
| R-07 | Bilingual parity drifts over time | 4 | 3 | 12 | Translation status + "outdated" detection; parity KPI on editorial dashboard; CI parity for UI strings | Content Admin |
| R-08 | Gamification feels juvenile to senior professionals | 3 | 3 | 9 | Professional naming, opt-in social features, user testing with Architect persona | UX |
| R-09 | Avatar perceived as derivative of a copyrighted character; trademark conflict with "Alquimio" | 2 | 4 | 8 | Archetype guardrails (doc 08 §6), work-for-hire IP assignment, trademark search in target markets (Q-08) | Product owner |
| R-10 | Accessibility gaps from heavy visual identity (glow, glass, animation) | 3 | 4 | 12 | Tokens contrast-tested, reduced-motion, a11y review per component, manual audits | UX |
| R-11 | SEO underperforms (SPA rendering, duplicate locales) | 2 | 4 | 8 | SSR/ISR (ADR-003), `hreflang`, canonical, sitemaps, structured data | Frontend lead |
| R-12 | Team capacity: **2 engineers confirmed (F-03)** at 80 % focus; residual risk is velocity below estimate | 3 | 4 | 12 | Resolve Q-01; re-estimate after Phase 1 velocity; scope levers defined (R0 optional, Journey v1 minimal) | Product owner |
| R-13 | Privacy non-compliance (LFPDPPP / GDPR) | 2 | 5 | 10 | Privacy by design, DPIA for mentor, legal review (Q-10), data-subject automation | Product owner |
| R-14 | Vendor/platform changes (model deprecations, service renames/retirements) | 3 | 3 | 9 | `Microsoft.Extensions.AI` abstraction; ADRs record versions; quarterly dependency review | Tech lead |
| R-15 | ECC tooling gaps (e.g., `database-reviewer` is PostgreSQL-oriented; `chrome-devtools` MCP currently failing to connect) | 3 | 2 | 6 | Use `csharp-reviewer` + SQL checklist; Playwright via `e2e-runner`; fix MCP connection before Phase 2 | Tech lead |
| R-16 | Over-engineering for scale not yet needed | 3 | 3 | 9 | Modular monolith, serverless tiers, measured triggers for AI Search / service extraction | Architect |
| R-17 | **Next.js web tier complexity:** ISR cache per replica, CSP vs ISR conflict, BFF, second runtime (architect's top risk) | 3 | 4 | 12 | ADR-013 before Phase 1; shared cache handler; publish → revalidate → Front Door purge; hash-based CSP on cached pages | Frontend lead |
| R-18 | AI abstraction hides provider features (caching, usage counts) | 3 | 3 | 9 | Phase-1 spike (ADR-007); thin provider adapter if needed | AI lead |
| R-19 | Certificate credibility weakened by self-attested lab checkpoints | 3 | 3 | 9 | FR-LAB-02 rule: ≥ 1 verifiable checkpoint for certificate labs | Content Admin |
| R-20 | Too few reviewers for separation of duties (reduced: a content reviewer exists, Q-13; still a single point of failure) | 2 | 3 | 6 | Named reviewer per locale (Q-13); cross-review between authors; lightweight Tip workflow | Content Admin |
| R-21 | Review bandwidth: 2 engineers reviewing a high volume of agent-generated code; key-person dependency | 3 | 4 | 12 | Small PRs, ECC reviewer agents as first pass, mandatory human review on security-relevant code, pairing rotation, docs per milestone | Tech lead |
| R-22 | Auth0 vendor risk: free-plan limits or pricing changes, staff-MFA plan requirements, lock-in (D-05a) | 3 | 3 | 9 | Phase-1 spike on plan limits; standard OIDC in the BFF/API so the IdP can be swapped; roles kept in our DB | Tech lead |
| R-23 | Video host third-party cookies and consent; cost and lock-in | 3 | 2 | 6 | Privacy-enhanced embeds, consent gating, provider-neutral lesson model (ADR-011) | Frontend lead |
| R-24 | Email deliverability (SPF/DKIM/DMARC) and bot sign-ups | 3 | 3 | 9 | Domain authentication in Phase 1; FR-PLT-10 abuse protection | Platform Admin |
| R-25 | Content decay as technologies change versions | 4 | 3 | 12 | "Last reviewed" date + technology version on every item; review reminders after 12 months; mentor feedback flags stale content | Content Admin |
| R-27 | YouTube may show ads and related videos on embeds; dependency on a free consumer service (Q-17, A-09) | 3 | 2 | 6 | Privacy-enhanced embeds; provider-neutral lesson model (ADR-011) allows switching host later | Product owner |
| R-28 | **Ops concentration:** the owner is the sole ops/on-call person while 2 other engineers build (Q-14, F-03) | 3 | 3 | 9 | Low-noise alerting; managed services; runbooks; documented ADRs; `/save-session` continuity; ECC reviewer agents as first-line review | Product owner |
| R-29 | In-browser labs in MVP add an editor, two runtimes and sandbox security to the MVP (D-08, D-08a) | 3 | 3 | 9 | Limit to 2 runtimes (D-08a); separate origin; lazy-load runtimes; security tests for the sandbox boundary | Tech lead |
| R-26 | R0's 2–3 month lead is too short to earn search ranking | 3 | 2 | 6 | Treat R0 as content-pipeline validation first; SEO as long-term; add social/community distribution | Product owner |
