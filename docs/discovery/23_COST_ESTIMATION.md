# 23 — Cost Estimation (order of magnitude)

> Draft v0.1 · Phase 0 · [Index](README.md)
> **These are indicative ranges in USD/month, not quotes.** Azure figures come from general pricing knowledge and must be
> confirmed in the Azure Pricing Calculator for your region and agreement (Q-05) during Phase 1. LLM prices are Anthropic
> list prices as of 2026-11 (Claude on Microsoft Foundry is billed at the same standard API rates).

## 1. Azure platform (MVP architecture, excluding AI)

| Component | Dev + Staging | Production (≤ 5k MAU) | Notes |
|---|---|---|---|
| Container Apps (web, api, worker) | $0–30 (scale to zero, monthly free grant) | $40–120 (min 1 replica each) | Consumption plan |
| Azure SQL Database (serverless GP) | $0–40 (free offer / auto-pause) | $60–250 | Depends on active hours; reserved/provisioned may be cheaper at steady load |
| Blob Storage + egress | $1–5 | $5–30 | Video is hosted externally (ADR-011) |
| Front Door Standard (CDN + WAF) | $0 (skip in dev) | $35–80 | Base fee + traffic |
| App Insights / Log Analytics | $0–10 | $10–50 | Sampling + retention tuning |
| Key Vault, App Configuration | $1–5 | $2–40 | App Configuration Standard is optional (in-DB flags in MVP) |
| Auth0 (D-05a, D-17) | $0 here (dev/staging tenants are covered by the single Essentials subscription counted in prod) | ≈ $35 (**Essentials**, approved D-17: MFA factors, 3 tenants) | Free plan lacks MFA factors and has 1 tenant (SP-1) |
| Cloudflare Turnstile (D-18) | $0 | $0 (free tier) | Sign-up bot challenge (FR-PLT-10) |
| Email (Communication Services) | ~$0 | $1–10 | Low volume |
| **Subtotal** | **≈ $5–120** | **≈ $185–615** (incl. Auth0 Essentials ≈ $35) | |

Third-party: video host $0–100/month depending on provider (YouTube unlisted free; Vimeo/Mux paid); Figma, GitHub plans; Rive (avatar tooling); illustrator commission (one-off, quote needed).

## 2. Mentor L2/L3: LLM cost model

**Per-turn assumptions:** 2,000 cached tokens (system + policies), 4,100 uncached input tokens (≈ 5 retrieved chunks
+ short history + question), 800 output tokens (≈ 500 visible + ≈ 300 thinking at low effort). Cache-write premiums are
ignored (amortized). **Usage assumption:** 20 % of MAU use the mentor, 10 conversations × 6 turns each per month.

| Model (list price in / out per MTok) | ≈ cost per turn | 1k MAU (12k turns) | 5k MAU (60k turns) | 20k MAU (240k turns) |
|---|---|---|---|---|
| Claude Opus 5.5 ($4 / $20; cache read $0.20) | $0.033 | ≈ $400 | ≈ $2,000 | ≈ $7,900 |
| Claude Sonnet 5.5 ($2 / $10; cache read $0.10) | $0.016 | ≈ $200 | ≈ $1,000 | ≈ $3,900 |
| Claude Haiku 5.5 ($0.10 / $0.50) | $0.001 | ≈ $12 | ≈ $60 | ≈ $240 |

- Embeddings for the content corpus are negligible (a few million tokens, re-embedded only on publish).
- AI translation drafts (R2): ≈ 2× the item length in tokens per translation. Even on the most capable tier, launch content costs a few tens of dollars in total.
- **Controls:** per-user daily quota (proposed 30 messages), global daily cap with automatic L1 fallback, monthly budget alerts.
- **Model choice is yours (D-07).** The recommended process is to run the doc 13 §8 eval set on each tier and pick the cheapest tier that meets the quality bar for chat. A routing option (cheaper model for simple FAQ-style turns, a more capable one for lab debugging) can be evaluated later.

## 3. Lab execution (later releases)

| Model | Cost driver | Indicative |
|---|---|---|
| L0 guided | none | $0 |
| L1 in-browser | static assets; possible commercial runtime licence (e.g., WebContainers for production use) | $0 – licence quote |
| L2 container sessions | per session-second of compute; quotas mandatory | Spike in R3 (e.g., 1,000 sessions × 20 min/month), with a hard per-user quota |
| L3 provisioned cloud sandboxes | per-learner Azure spend | Potentially high; only with budgets + auto-teardown; separate business case |

## 4. Fit against the approved budget (iteration 2)

Inputs: 500 MAU at 12 months (Q-05, F-02), ceiling USD 500–1,000/month (Q-12), region East US. **No free Azure credit: costs are billed to the owner's credit card from day one (A-03 rejected).**

| Item | Estimated monthly (USD) |
|---|---|
| Production platform at 500 users (lower end of §1) | ≈ 150–350 |
| Dev + staging (scale to zero) | ≈ 5–60 |
| Video (YouTube, Q-17) | 0 |
| In-browser labs (Pyodide, DuckDB-WASM; static files) | ≈ 0 |
| Auth0 Essentials (D-17) | ≈ 35 |
| Cloudflare Turnstile (D-18) | 0 |
| Mentor L2/L3 (R2 only): 500 MAU → ≈ 6,000 turns | ≈ 6 (Haiku 5.5) · ≈ 100 (Sonnet 5.5) · ≈ 200 (Opus 5.5) |
| **MVP total (no AI chat)** | **≈ 190–445**, below the $500 warning level (updated 2026-11-28 with Auth0 Essentials) |
| **R2 total (with mentor)** | **≈ 195–645**, within the $1,000 ceiling for every tier |

Because there is no free credit, dev/staging should stay scaled to zero outside working hours, and the $250 budget alert is the first signal.

## 5. One-off / people costs (not estimated, Q-01)

Engineering (doc 20 §5), design, avatar illustration and animation, content authoring (≈ 300–450 h for launch),
native Spanish/English editing, legal review (privacy, terms), trademark search.
