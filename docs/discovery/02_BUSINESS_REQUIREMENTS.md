# 02 — Business Requirements

> Draft v0.1 · Phase 0 · [Index](README.md) · Several items depend on **D-01 (business model)**.

## 1. Business context

Alquimio Learning Platform (domain `alquimio.net`) is a greenfield product with no existing content (Q-03). Team: **2 engineers** (F-03), 1 designer,
2 authors and 1 content reviewer at 40 h/week each (Q-01, Q-13, F-04, A-12). Budget ceiling: USD 500–1,000/month (Q-12). Audience baseline: 500 users (Q-05).
Business model: **free with registration (D-01 approved)**. All answers are in [doc 25](25_DECISION_LOG.md).

## 2. Business requirements

| ID | Requirement | Rationale | Priority |
|----|-------------|-----------|----------|
| BR-01 | Offer a single bilingual (ES/EN) destination for structured courses, labs, tips and articles | Core value proposition | Must |
| BR-02 | Allow anonymous visitors to discover and read public content (articles, tips, course catalog) | Acquisition through SEO and sharing | Must |
| BR-03 | Let registered learners track progress, resume learning and earn verifiable achievements | Retention and proof of skill | Must |
| BR-04 | Enable a small editorial team to author, review and publish bilingual content without developer involvement | Content velocity is the growth engine | Must |
| BR-05 | Provide hands-on practice with validation, starting with a zero-infrastructure model | Learning-by-doing differentiator at controlled cost | Must |
| BR-06 | Provide a distinctive mentor experience that evolves toward grounded AI assistance | Differentiation and personalization | Should (L1 Must) |
| BR-07 | Motivate continued learning through professional gamification | Retention | Should |
| BR-08 | Keep monthly operating cost proportional to active usage, with a hard budget alert | Greenfield, unproven demand | Must |
| BR-09 | Protect learner personal data under applicable privacy law (e.g., LFPDPPP Mexico, GDPR if EU users are served) | Legal and trust | Must |
| BR-10 | Support future monetization (subscriptions, premium content, B2B teams) without re-architecture | Optionality pending D-01 | Should |
| BR-11 | Issue completion certificates that third parties can verify | Credential value | Should |
| BR-12 | Provide operational insight: content performance, learner funnel, mentor usage and cost | Data-informed roadmap | Should |

## 3. Business model options (D-01, awaiting your decision)

| Option | Description | Architectural implication |
|---|---|---|
| A. Free / community | All content free; brand building, consulting funnel | Simplest. No billing. Entitlements still modelled for later. |
| B. Freemium **(recommended starting point)** | Articles/tips free; courses partially free; premium paths, certificates and mentor L2+ paid | Entitlement service plus payment provider (e.g., Stripe) in a later phase |
| C. B2B / teams | Organizations buy seats, assign paths, see reports | Multi-tenant org model, SSO per org, reporting |
| D. Paid-only | Subscription wall | Lower SEO reach; conflicts with BR-02 |

**Recommendation:** design the data model for **B and C** (entitlements, organizations as an optional
grouping), but **launch the MVP as A (free, with registration)** to validate demand before building
billing. This keeps BR-10 satisfied at minimal MVP cost.

## 4. Stakeholders

| Stakeholder | Interest | Involvement |
|---|---|---|
| Product owner (you) | Vision, priorities, approvals | Approves every phase gate |
| Technical authors / instructors | Efficient authoring, attribution | Co-design CMS workflow (Phase 4) |
| Learners (segments in doc 05) | Quality, language, practice | Usability tests from Phase 2 |
| Engineering (human + Claude Code/ECC) | Clear specs, maintainable stack | All phases |

## 5. Constraints

- **C-01**: Microsoft Azure, primary region **East US** (D-11 approved, Q-05).
- **C-02**: Two languages at launch; the design must allow more.
- **C-03**: The mentor avatar must be an original design, with no derivation from copyrighted characters.
- **C-05**: Product name is **"Alquimio Learning Platform"**; no ".NET" in the brand (Q-11).
- **C-06**: Adults only (18+) (Q-15).
- **C-07**: Spanish content is written in neutral Latin-American Spanish, es-419 (Q-04).
- **C-04**: ECC is the engineering framework. Its workflow gates (plan → TDD → review → verify) apply to every implementation phase.
