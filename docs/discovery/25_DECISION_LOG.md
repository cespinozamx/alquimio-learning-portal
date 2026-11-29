# 25 — Decision Log (official source of project decisions)

> Phase 0 · Iteration 2 · Recorded 2026-11-27 · [Index](README.md)
> **Source:** product owner's "Discovery Response", 2026-11-27. Owner answers are recorded **verbatim** (column "Answer").
> Interpretation, impact and follow-ups are kept in separate columns so the original answer is never altered.
> Status legend: **Answered** · **Partially answered** (a follow-up is needed) · **Approved** · **Modified** · **Pending**.

## 1. Answers to open questions

| ID | Question (short) | Answer (verbatim) | Status | Impact / interpretation | Docs updated |
|----|------------------|-------------------|--------|--------------------------|--------------|
| Q-01 | Team | "1 enginner and 1 designer role and 2 authors" | **Superseded by F-03 (iteration 3): 2 engineers** | Capacity is **half** the planning assumption (2 engineers). The roadmap must be re-baselined (D-13) | 20, 22, 24 |
| Q-02 | Azure subscription / credits | "Yes with usd. 200 of credits" | Answered | $200 credit (A-03: assumed to be the time-limited new-account credit) covers early dev only; the monthly budget comes from Q-12 | 23 |
| Q-03 | Existing content | "No" | Answered | All launch content is new. R-01 (content bottleneck) stays the top risk. The Git-based interim authoring path (doc 20) is required | 14, 22 |
| Q-04 | Spanish variant | "neutral Latin American (es-419)" | Answered | Locale codes are `es-419` and `en`. URLs stay `/es/` and `/en/` (A-07) | 08, 10 |
| Q-05 | Audience & region | "Audience: 500 users and EastUS for Region" | Answered | 500 users is the sizing baseline (A-04: interpreted as MAU at 12 months). Primary region **East US** | 04, 10, 23 |
| Q-06 | Launch technologies | "Data Engineering, Microsoft Fabric, Azure Databricks, AI, .NET, DevOps and Agile Process" | Answered | Defines the taxonomy and the in-browser lab runtimes (D-08a). Fabric/Databricks labs can't run in-browser | 07, 14, 10, 19 |
| Q-07 | User interviews | "Yes" | Answered | 5–8 interviews scheduled before Phase 2 design work | 05, 20 |
| Q-08 | Trademark & domain | "Yes, is my domain (https://wwww.alquimio.net)" | **Partially answered** | Domain ownership is confirmed: `alquimio.net` (A-08: "wwww" is read as a typo). **Trademark clearance is not stated** → follow-up F-01 to your lawyer | 22 |
| Q-09 | GitHub login | "Yes" | Answered | GitHub sign-in is **required at launch**. This breaks the condition attached to D-05 → **D-05a pending** | 03, 11 |
| Q-10 | Legal review | "I have a lawer" | Answered | Lawyer reviews privacy policy, terms, age policy, trademark (F-01) | 22 |
| Q-11 | ".NET" in name | "No, use only "Alquimio Learning Platform"" | Answered | **Product renamed to "Alquimio Learning Platform"** in all docs. The domain `alquimio.net` is unchanged | all |
| Q-12 | Monthly budget ceiling | "USD. 500 - 1000" | Answered | NFR-COST-01: Azure budget alerts at $500 (warning) and $1,000 (ceiling) per month for platform + AI (A-05) | 04, 23 |
| Q-13 | Content reviewer | "I have a content reviewer" | Answered | Separation of duties is feasible. R-20 is reduced. A-06: one reviewer covers both locales | 05, 22 |
| Q-14 | Ops / on-call owner | "Me" | Answered | Product owner is the ops owner → alerting must be low-noise; on-call is best-effort (consistent with 99.5 % in D-10). See A-01 | 04, 22 |
| Q-15 | Minimum age | "18 years old" | Answered | New FR-IAM-08: adult-only age attestation at sign-up; terms reviewed by lawyer | 03 |
| Q-16 | Manual export/delete at MVP | "Yes" | Answered | FR-IAM-04 becomes admin-assisted in the MVP and automated in R2 (scope reduction) | 03, 19 |
| Q-17 | Video host | "YouTube free (I have a premium subscription)" | Answered | ADR-011 → YouTube, embedded via privacy-enhanced mode, behind consent. The owner's Premium subscription does **not** remove ads for learners (A-09) | 11, 22 |

## 2. Decisions

| ID | Decision | Recommendation presented | Owner verdict (verbatim) | Status | Consequence |
|----|----------|--------------------------|--------------------------|--------|-------------|
| D-01 | Business model | Free with registration; model for freemium/B2B later | "APPROVED" | **Approved** | BR-10 kept as design constraint |
| D-02 | MVP scope + R0 + Lean levers as contingency | Full MVP with R0; Lean levers pre-approved | "APPROVED" | **Approved** | With 1 engineer, the Lean contingency is relevant immediately → see D-13 |
| D-03 | Frontend rendering | Next.js SSR/ISR | "MODIFY - React Native (support mobile devices)" | **Modified** | React Native adopted. **Variant pending (D-03a)**, see §3 |
| D-04 | CMS build vs buy | Build Content Core with Git fallback | "APPROVED" | **Approved** | ADR-004 Accepted |
| D-05 | Identity provider | Entra External ID, *conditional on Q-09 = no GitHub* | "APPROVED" | **Approved, but its condition failed** (Q-09 = Yes) | **D-05a pending**, see §3 |
| D-06 | Database | Azure SQL serverless + vectors | "APPROVED" | **Approved** | ADR-006 Accepted (incl. architect amendments) |
| D-07 | AI platform & model tier | Foundry + `Microsoft.Extensions.AI`; tier chosen after evals | "APPROVED" | **Approved** | ADR-007 Accepted. The **model tier is still chosen later by eval** (Phase 8), as approved |
| D-08 | Lab roadmap | L0 in MVP, L1 in R2 | "MODIFY - In-browser labs in MVP" | **Modified** | L1 in-browser labs move into the MVP. **Runtime scope pending (D-08a)** |
| D-09 | Brand & typography | Modern Alchemy, Direction A | "APPROVED" | **Approved** | Doc 09 can be produced in Phase 2 |
| D-10 | Availability | 99.5 % MVP, 99.9 % from R3 | "APPROVED" | **Approved** | NFR-AVAIL-01 confirmed |
| D-11 | Hosting & IaC | Container Apps + Front Door; Bicep + azd | "APPROVED" | **Approved** | ADR-009/010 Accepted; region East US |
| D-12 | Roadmap re-sequencing | Adjusted phases | "APPROVED" | **Approved** | Phase order kept; durations re-baselined by D-13 |

## 3. New decisions raised by the answers (iteration 2; **all resolved in iteration 3, see §6**)

### D-03a — Which React Native approach? (from D-03 = React Native)
"Support mobile devices" can mean a mobile-friendly **web** experience or **native store apps** (iOS/Android). The variants differ greatly in effort for a 1-engineer team:

| Variant | Description | Pros | Cons | Δ MVP effort |
|---|---|---|---|---|
| A. Universal Expo app (React Native + Expo Router → web, iOS, Android) | One React Native codebase; web output via React Native for Web with static rendering | One codebase; native apps available | Web SEO/SSR less mature than Next.js; code editor, Mermaid and WASM lab runtimes are web-only (WebView on native); app-store work | +6–10 ew |
| **B. Next.js web now + Expo (React Native) app in R2, monorepo with shared TS packages** | Responsive web/PWA in MVP; React Native app later, reusing API client, domain logic, i18n, tokens | Best SEO and labs on web; no app-store work in MVP | Native app arrives later; two UI layers eventually | +0 ew in MVP (+10–15 ew in R2) |
| C. Next.js web + Expo native app both in MVP | Two front ends in MVP | Mobile apps at launch | Heaviest scope for one engineer | +12–18 ew |

**Recommendation:** **B**. It keeps your intent (React Native for mobile devices) while protecting SEO, labs and the timeline. **Decision needed from you.** Until then ADR-003 is *Modified — variant pending* and the frontend-specific documents (16, 17, ADR-013) stay gated.

### D-05a — How to provide GitHub sign-in (from Q-09 = Yes)
Entra External ID supports custom identity providers via OIDC/SAML, but **GitHub uses OAuth 2.0 without OIDC**, so it is not expected to be supported natively (to be confirmed in a Phase-1 spike).

| Option | Notes |
|---|---|
| **A. Auth0 instead of Entra External ID** | GitHub, Google, Microsoft supported natively; free tier expected to cover 500 users (verify current limits); fastest for one engineer |
| B. Entra External ID + self-hosted GitHub→OIDC bridge | Keeps the Microsoft stack; we operate a security-critical bridge (more ops for a one-person ops team) |
| C. ASP.NET Core Identity + GitHub/Google/Microsoft OAuth handlers | No IdP vendor; we own account security, MFA and recovery flows |

**Recommendation:** **A (Auth0)**, which re-opens D-05. **Decision needed from you.**

### D-08a — Which in-browser runtimes in the MVP (from D-08 = in-browser labs in MVP)
The launch catalog (Q-06) limits what can run in a browser:

| Technology (Q-06) | In-browser feasible? | Proposed MVP lab model |
|---|---|---|
| Data Engineering (SQL, Python/pandas) | **Yes**: DuckDB-WASM (SQL), Pyodide (Python, pandas) | **L1 in-browser** |
| AI (Python logic, prompt/RAG concepts) | Partially: Pyodide for Python logic; real model calls would need a server proxy (not in MVP) | L1 (logic) + L0 |
| .NET (C#) | Technically possible (WASM .NET runtime + compiler) but heavy (tens of MB download) | L0 in MVP; L1 later |
| Microsoft Fabric, Azure Databricks | **No**: managed cloud services | L0 guided, using the learner's own trial/free workspace (A-10) |
| DevOps (Git, YAML pipelines) | Limited (YAML validation only) | L0 (+ small L1 validators) |
| Agile Process | Not code | Quizzes and scenario exercises |

**Recommendation:** MVP L1 ships **two runtimes, SQL (DuckDB-WASM) and Python (Pyodide)**, inside a sandboxed iframe on a separate origin (e.g., `labs.alquimio.net`). Effort +5–7 ew. **Decision needed from you.**

### D-13 — Re-baseline for one engineer (from Q-01)
Current MVP estimate: 40–53 ew (2-engineer plan) + in-browser labs 5–7 ew (D-08) + D-03a delta → **45–60 ew with variant B**. With one engineer at ~80 % focus (A-01), that is **≈ 13–17 months after Phase 0**.

| Option | MVP effort | MVP launch (after Phase 0) |
|---|---|---|
| Full MVP (as approved) | 45–60 ew | ≈ 13–17 months |
| **Full MVP with the pre-approved Lean levers applied now (doc 19 §5) + R0 preview** | 39–51 ew | ≈ 11–14 months; R0 public preview at ≈ month 6–8 |

**Recommendation:** apply the Lean levers now and keep R0. **Decision needed from you.**

## 4. Follow-ups (owner actions, not decisions)

| ID | Follow-up | Source |
|----|-----------|--------|
| F-01 | Ask your lawyer about trademark clearance for "Alquimio" / "Alquimio Learning Platform" in target markets | Q-08 |
| F-02 | Confirm whether "500 users" is registered users or monthly active users, and at what horizon (6 or 12 months) | Q-05 |
| F-03 | Confirm who the engineer is (you or another person), since you are also the ops owner (Q-14) | Q-01, Q-14 |
| F-04 | Confirm the availability (hours/week) of the 2 authors and the reviewer | Q-01, Q-13 |

## 5. Assumptions identified (to be validated, never treated as decisions)

| ID | Assumption | Basis | Validate by |
|----|-----------|-------|-------------|
| A-01 | The single engineer works full-time with Claude Code + ECC at ~80 % focus | Q-01 | F-03 |
| A-02 | The designer is available for Phase 2 (~6 weeks) and part-time after | Q-01 | Owner |
| A-03 | The $200 is the time-limited new-account Azure credit, so it does not offset ongoing monthly cost | Q-02 | Azure portal |
| A-04 | 500 users = MAU at 12 months after launch | Q-05 | F-02 |
| A-05 | The $500–1,000/month ceiling covers Azure + AI + paid SaaS, excluding people | Q-12 | Owner |
| A-06 | One content reviewer is fluent in both es-419 and English | Q-13 | Owner |
| A-07 | URL prefixes remain `/es/` and `/en/` while content is written in es-419 | Q-04 | Default unless you object |
| A-08 | "wwww.alquimio.net" is a typo for `www.alquimio.net` / `alquimio.net` | Q-08 | Owner |
| A-09 | YouTube may show ads to learners on embedded videos; the owner's Premium subscription doesn't change that | Q-17 | Accepted risk R-27 |
| A-10 | Learners can use free/trial Fabric and Databricks workspaces for L0 labs | Q-06 | Phase 5 content spike |
| A-11 | Mentor L2/L3 stays in R2 (D-08 only moved labs, not the mentor) | D-08 | Default |

---

## 6. Iteration 3 — owner response (recorded 2026-11-27)

### 6.1 Pending decisions resolved

| ID | Owner verdict (verbatim) | Status | Consequence | Docs updated |
|----|--------------------------|--------|-------------|--------------|
| D-03a | "APPROVED (variant B)" | **Approved** | Next.js web (responsive/PWA) in MVP; React Native (Expo) app in R2 from a monorepo with shared TS packages. ADR-003 → Accepted (variant B) | 01, 10, 11, 20 |
| D-05a | "APPROVED (option A)" | **Approved** | **Auth0 replaces Entra External ID** for customer identity (GitHub, Google, Microsoft, email). ADR-005 rewritten → Accepted. Entra ID is still used for Azure workload identity (Managed Identity, SQL auth) | 10, 11, 19, 20, 22, 23 |
| D-08a | "APPROVED" | **Approved** | MVP in-browser runtimes: **SQL (DuckDB-WASM) and Python (Pyodide)** on `labs.alquimio.net`; Fabric/Databricks/.NET/DevOps labs are guided (L0) | 03, 10, 11, 19, 20 |
| D-13 | "APPROVED (apply the Lean levers now and keep R0)" | **Approved** | All 9 Lean levers in doc 19 §5 are applied to the MVP and restored in R2 (Phase 10). R0 public preview kept | 19, 20 |

### 6.2 Follow-ups answered

| ID | Answer (verbatim) | Status | Consequence |
|----|-------------------|--------|-------------|
| F-01 | "Lawer recommendation is "Alquimio Learning Platform"" | **Closed** | Name confirmed on legal advice. Formal trademark registration status is not stated; R-09 kept at low score |
| F-02 | "500 active users on the next 12 months" | **Closed** | Confirms A-04 (500 MAU at 12 months) |
| F-03 | "Other person (2 enginners for the project)" | **Closed — corrects Q-01** | **Team has 2 engineers**, neither of whom is the owner. Q-01's earlier answer ("1 enginner") is superseded by this later answer. R-12 and R-28 re-scored |
| F-04 | "40 hours/week" | **Closed** (interpretation A-12) | Editorial capacity for authors + reviewer |

### 6.3 Assumptions validated

| ID | Owner answer (verbatim) | Result |
|----|-------------------------|--------|
| A-01 | "There are 2 enginners with Claude Code + ECC (80% focus)" | **Validated as amended:** 2 engineers at 80 % focus → 1.6 ew/week |
| A-02 | "Yes" | Validated |
| A-03 | "No, is from my credit card" | **Rejected.** The $200 is not a free Azure credit; Azure is billed to the owner's credit card from day one. Budget ceiling Q-12 still applies |
| A-04 | "Yes" | Validated (see F-02) |
| A-05 | "Yes" | Validated |
| A-06 | "Yes" | Validated |
| A-07 | "Yes" | Validated: URLs `/es/` (es-419) and `/en/` |
| A-08 | "Yes (www.alquimio.net)" | Validated: canonical host **`www.alquimio.net`** |
| A-09 | "Yes" | Validated: YouTube ads accepted (R-27) |
| A-10 | "Yes" | Validated |
| A-11 | "Yes" | Validated: mentor L2/L3 in R2 |

### 6.4 New assumption from this response

| ID | Assumption | Basis | Validate by |
|----|-----------|-------|-------------|
| A-12 | "40 hours/week" is the **combined** editorial capacity of the 2 authors + reviewer (the conservative reading). If it is 40 h/week **each**, content is not on the critical path at all | F-04 | Owner (optional, low impact) |

### 6.5 Still pending after iteration 3

| ID | Item | Why still open |
|----|------|----------------|
| P-01 | Confirm ADR-001 (modular monolith), ADR-002 (.NET 10), ADR-012 (Markdown, no MDX) | No separate decision was requested for them |
| P-02 | Approve ADR-013..020 (web caching/CSP, BFF trust, authorization, outbox, locale/snapshot binding, AI spend cap, retention/erasure, region/DR) | To be written next; they depend on decisions now made |
| P-03 | Approve the Phase 1 plan (`/ecc:plan`) before any code | ECC plan gate |

## 7. Iteration 4 — Phase 1 plan approved; Phase 0 close-out (recorded 2026-11-27)

### 7.1 Decisions received

| ID | Owner verdict (verbatim) | Status | Consequence |
|----|--------------------------|--------|-------------|
| P-03 | "Sí" (to the `/ecc:plan` Phase 1 plan) | **Approved** | Prerequisites (plan §3) executed: ADR-013..020 written in doc 11; docs 12, 15, 16, 17, 18 and 21 written for Phase 1 scope. **No code written; no commits made** |

### 7.2 Status of pending items

| ID | Item | Status |
|----|------|--------|
| P-01 | Confirm ADR-001, ADR-002, ADR-012 | **Pending** (owner) |
| P-02 | Approve ADR-013..020 | **Written, awaiting approval** (doc 11) |
| P-04 | Authorize the first commit of the discovery docs and create branch `main` (plan prerequisite 0.6) | **Pending** (owner) |
| P-05 | Provide access: Azure subscription, Auth0 account, DNS for `alquimio.net`, GitHub repository (plan prerequisite 0.5) | **Pending** (owner) |

### 7.3 New decisions raised while writing the prerequisites

| ID | Decision | Options | Recommendation | Source |
|----|----------|---------|----------------|--------|
| **D-14** | RPO for a full regional outage (NFR-BCK-01 did not distinguish it) | (a) RPO ≈ 1 h via geo-restore, no extra cost; (b) SQL failover group to keep ≤ 15 min, ≈ +USD 60–250/month | **(a)** | ADR-020 |
| **D-15** | Phase 1 estimate variance: bottom-up backlog is 12.4 ew vs 8.5–10 ew approved | (A) move spikes SP-2/SP-3 to Phase 5 (they need a content corpus) and Front Door to Phase 4 → 11.2 ew, ≈ 7 weeks; (B) keep the plan as approved → 12.4 ew, ≈ 8 weeks | **(A)** | Doc 21 §3 |

## 8. Iteration 5 — owner response (recorded 2026-11-27)

### 8.1 Decisions received

| ID | Owner verdict (verbatim) | Status | Interpretation / consequence | Docs updated |
|----|--------------------------|--------|------------------------------|--------------|
| P-01 | "Confirm ADR-001 - Modular monolith with Clean Architecture per module / Confirm ADR-002 - .NET 10 / Confirm ADR-012 - Markdown sin MDX" | **Approved** (A-13) | ADR-001, 002, 012 → Accepted | 11 |
| P-02 | "ADR-013 - APPROVED" … "ADR-020 - APPROVED" (each listed individually) | **Approved** | ADR-013..020 → Accepted. **All ADRs 001–020 are Accepted** | 11 |
| D-14 | "APPROVED" | **Approved: option (a)**, the recommendation (A-14) | Regional-outage RPO ≈ 1 h via geo-restore; RPO ≤ 15 min for in-region errors; no failover group | 04, 11 |
| D-15 | "APPROVED" | **Approved: option (A)**, the recommendation (A-14) | Phase 1 = 11.2 ew ≈ 7 weeks; SP-2/SP-3 → Phase 5; Front Door → Phase 4. Milestones: R0 ≈ month 5, MVP ≈ month 8–9, R2 ≈ month 12–15 | 17, 20, 21 |
| P-04 | "AUTORIZED - git repo: https://github.com/cespinozamx/alquimio-learning-portal" | **Authorized, execution on hold** (§8.3) | Remote added as `origin` and fetched (read-only). Nothing committed or pushed yet | — |
| P-05 | "AUTORIZED" | **Authorized** (A-15) | Access to Azure, Auth0, DNS and GitHub is granted in principle; the actual accounts and credentials are provided at Phase 1 start, outside the repo | 21 §4 |

### 8.2 Assumptions from this response

| ID | Assumption | Basis | Validate by |
|----|-----------|-------|-------------|
| A-13 | "Confirm ADR-…" (without the word APPROVED) is read as approval of ADR-001, 002 and 012 | P-01 wording | Owner: say so if not intended |
| A-14 | "APPROVED" on D-14 and D-15 approves the **recommended** option, (a) and (A) respectively, as with earlier decisions | D-14, D-15 wording | Owner |
| A-15 | P-05 authorizes access; no credentials are shared in chat or committed to the repo. They are configured directly in GitHub/Azure/Auth0 | P-05 + security principle 2 (doc 12) | Phase 1 week 0 |

### 8.3 Findings while preparing P-04 (first commit)

| ID | Finding | Impact | Needed from owner |
|----|---------|--------|-------------------|
| G-01 | The remote repo already has a commit on `main` (`8e13407 Initial commit`: README.md, MIT LICENSE, Visual Studio `.gitignore`) | The local history must be built **on top of** `origin/main`, with no force push. The remote `.gitignore` covers .NET only; Node/Next.js entries are added in Phase 1 (ST-1.01) | — (handled) |
| G-02 | **The repository is public** (GitHub API answers without authentication) | Pushing `docs/discovery/` publishes the budget (Q-12), costs, risk register, ops arrangement (owner as sole on-call) and the security threat model | **Decision D-16** |
| G-03 | No git author identity (`user.name`, `user.email`) is configured on this machine | A commit cannot be created | Owner configures it (or states the name/email to use) |

### 8.4 New decision

| ID | Decision | Options | Recommendation |
|----|----------|---------|----------------|
| **D-16** | Visibility of the discovery documents | (a) **Make the repo private** before the first push (it can be made public later, e.g., at R0); (b) keep the repo public and push all docs; (c) keep the repo public but leave sensitive docs (02, 12, 22, 23, 25) out of it, in a private location | **(a)**. It protects the threat model and budget while the platform is being built; the MIT licence and README can stay |

### 8.5 Still pending

| ID | Item |
|----|------|
| D-16 | Repository visibility (above) |
| G-03 | Git author identity |
| P-04 | Execute the first commit + push once D-16 and G-03 are resolved |

## 9. Iteration 6 — repository visibility (recorded 2026-11-27)

| ID | Owner verdict (verbatim) | Status | Consequence |
|----|--------------------------|--------|-------------|
| D-16 | "repositorio público" | **Decided: option (b)**. The repository stays public and all discovery documents are pushed | Budget, costs, risks, ops arrangement and threat model become public. The threat model contains no secrets or exploit details (pre-push scan: no personal data or credentials found in `docs/`) |
| G-03 | (not answered in words; identity configured on the machine as `cespinozamx`) | **Resolved** | The configured commit email is **not** a GitHub noreply address, so it will be public in commit history. Confirmation requested before pushing (G-04) |
| G-04 | Push with the configured email, or switch to the GitHub noreply address first? | **Resolved: noreply address** (owner reconfigured `user.email` to the GitHub noreply address, then said "continúa") | Local commit author reset to the noreply identity before the first push; P-04 executed |

## 10. Iteration 7 — Phase 1 implementation authorized (recorded 2026-11-28)

### 10.1 Authorization received

| ID | Owner instruction (verbatim excerpts) | Status | Consequence |
|----|---------------------------------------|--------|-------------|
| P-06 | "Autorizo formalmente el inicio de la implementación de la Fase 1" · "No ejecutes push sin autorización" · "No modifiques main directamente" · "Solicita mi autorización antes de: Incorporar dependencias externas nuevas … Desplegar recursos en Azure … Publicar código en repositorios remotos" | **Approved, with controls** | Work on branch `feature/phase-1-foundations`; local commits only; dependencies requested in `docs/engineering/DEPENDENCIES.md` |

### 10.2 Assumptions

| ID | Assumption | Basis |
|----|-----------|-------|
| A-16 | The authorization's phrase "Fase 1 de **Sales Intelligence Platform**" is a copy error; it refers to **Alquimio Learning Platform** (the document title and all references say so) | P-06 wording |
| A-17 | Packages already named in accepted documents (e.g., EF Core, Next.js, xUnit) still count as "new external dependencies" and need explicit approval | §6 of the authorization (conservative reading) |

### 10.3 New decisions requested

| ID | Decision | Options | Recommendation | Source |
|----|----------|---------|----------------|--------|
| **D-17** | Auth0 plan | Free (no MFA factors, 1 tenant) · **Essentials ≈ USD 35/month** (MFA factors, 3 tenants) · Professional ≈ USD 240/month | **Essentials** | `docs/spikes/SP-1-auth0-plan.md` |
| **D-18** | Sign-up bot protection (FR-PLT-10), not available from Auth0 below Enterprise | (a) free CAPTCHA service (new external service); (b) Front Door Premium WAF bot rules (high cost); (c) rate limiting + Auth0 brute-force/IP throttling only in the MVP | **(a)** | SP-1 |
| **D-19** | Dependency requests R-1 … R-4 (runtime, test, web packages; npm workspaces instead of pnpm; Azure CLI/Bicep/azd tooling; JSON authorization matrix) | Approve all / approve some / reject | **Approve all** | `docs/engineering/DEPENDENCIES.md` |

## 11. Iteration 8 — dependency requests approved (recorded 2026-11-28)

### 11.1 Decisions received

| ID | Owner answer (verbatim) | Status | Interpretation / consequence |
|----|-------------------------|--------|------------------------------|
| D-19 | "R-1, R-2, R-3 y R-4: APPROVED" | **Approved (all)** | Every package in R-1 (runtime NuGet), R-2 (test NuGet) and R-3 (npm) may be added at the listed versions, pinned centrally. R-4 is approved as proposed (see 11.2) |

### 11.2 Decisions modified by D-19 (through the R-4 deviations)

| Previous decision | New decision | Source |
|-------------------|--------------|--------|
| Docs 17/21: pnpm workspaces | **npm workspaces** | R-4 |
| ADR-015: authorization matrix in YAML | **`tests/authz-matrix.json`** (same content; test-fixture format only, ADR intent unchanged) | R-4 |
| TypeScript version not fixed | **TypeScript 6.0.3** (not 7.x) | R-3 |

### 11.3 Assumptions

| ID | Assumption | Basis |
|----|-----------|-------|
| A-18 | Approving R-4 approves **using** Azure CLI / Bicep / azd / Docker; the owner installs them on the machine (Claude does not install system software). Until then, Bicep lint/what-if and Testcontainers tests run in CI only. Deploying to Azure still needs separate approval | R-4 wording ("Install on the engineering machines") + authorization §6 |
| A-19 | Versions may move to a newer **patch** of the same major.minor at install time (security fixes), recorded in `DEPENDENCIES.md`; any minor/major change is requested again | Approval was for the listed versions |
| A-20 | Shouldly and NSubstitute licences are confirmed from the package metadata at install time; if not permissive, the package is not added and the owner is asked | R-2 note "verify at install" |

### 11.4 Still pending

D-17 (Auth0 plan), D-18 (sign-up bot protection), push authorization for `feature/phase-1-foundations`, and assumptions A-12, A-13, A-14, A-16, A-17.

### 11.5 New decision raised during ST-1.02

| ID | Decision | Options | Recommendation | Source |
|----|----------|---------|----------------|--------|
| **D-20** | Key ordering on Azure SQL. Doc 15 §1 says UUIDv7 keys "avoid index fragmentation", but SQL Server sorts `uniqueidentifier` by its **last** 6 bytes first, while a .NET UUIDv7 puts its timestamp in the first bytes. Stored as-is, inserts land in random index positions, like `Guid.NewGuid()` | (a) generator that writes the timestamp in SQL Server's sort order (like EF Core's `SequentialGuidValueGenerator`); the ID stays application-generated, no new dependency, but it is no longer a strict RFC UUIDv7 · (b) keep UUIDv7 and accept fragmentation at MVP scale (fill factor + index maintenance) · (c) keep UUIDv7 with a non-clustered PK and a clustered `bigint identity` | **(a)**, behind the existing `IIdGenerator` port, plus correcting the wording in doc 15 §1. Needed before ST-1.11 (first migration) | `ecc:csharp-reviewer` review of ST-1.02 |

## 12. Iteration 9 — npm installation path (recorded 2026-11-28)

| ID | Owner answer (verbatim) | Status | Interpretation / consequence |
|----|-------------------------|--------|------------------------------|
| P-07 | "Autorizo a que instales todo lo requerido" | **Approved** | On this machine, the R-3 packages are installed from the upstream feed that the local npm proxy redirects to, passed with `--registry` on the command only (no global/user config change; npm `allow-remote` protection left as is). `package-lock.json` keeps integrity hashes but no registry URLs (project `.npmrc`), so CI uses the public npm registry. The scope is the approved R-1…R-4 list only |
| P-08 | "Opción 1" (to: delete and recreate `apps/web/eslint.config.mjs` because the ECC `config-protection` hook blocks edits to an existing ESLint config) | **Approved** | One-off for this uncommitted file, to **add** the i18n rules (`react/jsx-no-literals`, `no-restricted-syntax` on translatable attributes). Later lint-config changes are asked again; the hook stays enabled |
| P-09 | "Aprobado" (to: apply the reviewer's i18n lint fixes to `apps/web/eslint.config.mjs`) | **Approved** | Applied as option 1 again (delete and recreate the uncommitted file): `no-restricted-syntax` now has 4 selectors (attribute literal, `{'x'}`/template literal, composed expressions in attributes, composed expressions in children). Validated by 13 Vitest cases |

## 13. Iteration 10 — findings while building ST-1.09 (recorded 2026-11-28)

### 13.1 Assumptions

| ID | Assumption | Basis |
|----|-----------|-------|
| A-21 | **Key Vault readiness** (doc 16 §4) is not implemented yet. The API has no Key Vault SDK (`DEPENDENCIES.md`: Container Apps injects Key Vault references as environment variables, and a revision whose references fail does not start). Proposed: readiness checks that the required secret-backed settings are present. A live Key Vault call would need a new package (`Azure.Security.KeyVault.Secrets`) | Doc 16 §4 vs `DEPENDENCIES.md` principles |
| A-22 | The API ingress is internal, so every anonymous request reaches it from the BFF. Per-IP limits only work if the **BFF forwards the end user's IP in `X-Forwarded-For`** and the API trusts that header only from the BFF/ingress network (`ForwardedHeaders:KnownNetworks`, set per environment in ST-1.05/ST-1.15) | `ecc:csharp-reviewer` finding H2 |
| A-23 | The Problem Details catalog (doc 16 §3, "initial") is extended with generic codes the host emits: `unauthenticated` 401, `forbidden` 403, `method-not-allowed` 405, `conflict` 409, `unsupported-media-type` 415, `internal-error` 500, and the fallback `error` | Doc 16 §2 (stable type per error) |
| A-24 | Problem `type` URIs use `https://alquimio.net/problems/{code}` | Doc 16 §2 ("stable URI per error code"); domain from `login.alquimio.net` |

### 13.2 New decision requested

| ID | Decision | Options | Recommendation | Source |
|----|----------|---------|----------------|--------|
| **D-21** | Generated TypeScript client (ST-1.09). `openapi-typescript` (R-3, latest 7.13.0) declares the peer `typescript ^5.x`, but R-3 fixed **TypeScript 6.0.3**; npm refuses the install | (a) install `openapi-typescript` with an npm `overrides` entry that accepts TS 6 (and a test that the generated types compile); (b) give `packages/api-client` its own TypeScript 5.x dev dependency (a new version to approve); (c) postpone the generated client to ST-1.07/ST-1.16, when the first real endpoint exists | **(c)**, with (a) as the fallback: today the contract has no paths, so the generated client would be empty. The OpenAPI snapshot is already committed and tested | npm peer metadata |

## 14. Iteration 11 — owner response on ST-1.09 items (recorded 2026-11-28)

Owner answer (verbatim): "D-21 aprobar opción "a", A-21 aprobado, A-22 confirmado, A-23 aprobado, A-24 aprobado"

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| D-21 | **Approved: option (a)** | Install `openapi-typescript` 7.13.0 (R-3) with an npm `overrides` entry so its `typescript ^5.x` peer resolves to the approved TypeScript 6.0.3. Guarded by a test that the generated client type-checks with TS 6. No other package or version changes |
| A-21 | **Approved** | Key Vault readiness = a `ready` health check that the required secret-backed settings (Key Vault references injected by Container Apps) are present and non-empty. No Key Vault SDK |
| A-22 | **Confirmed** | The BFF forwards the end user's IP in `X-Forwarded-For`; the API trusts it only from the BFF/ingress network (`ForwardedHeaders:KnownNetworks` per environment, ST-1.05/ST-1.15) |
| A-23 | **Approved** | The Problem Details catalog includes the generic codes of §13.1 (`unauthenticated`, `forbidden`, `method-not-allowed`, `conflict`, `unsupported-media-type`, `internal-error`, `error`) |
| A-24 | **Approved** | Problem `type` URIs are `https://alquimio.net/problems/{code}` |

### 14.1 Assumptions from this response

| ID | Assumption | Basis |
|----|-----------|-------|
| A-25 | Until a module needs a secret, the required-secret list for A-21 is empty (readiness passes); each module that consumes a Key Vault reference adds its setting name to the list (e.g., the ACS email connection in ST-1.22) | A-21; no secrets are consumed yet |
| A-26 | Doc 16 §3 (error catalog) is updated to list the A-23 codes and the A-24 URI, because the owner approved them | A-23, A-24 |

## 15. Iteration 12 — pending decisions answered (recorded 2026-11-28)

Owner answer (verbatim):

```
D-20: opción (a)
D-17: Essentials, agregar al presupuesto (doc 23)
D-18: opción (a) con Cloudflare Turnstile
Push: autorizo push de feature/phase-1-foundations a origin, sin PR, al final de cada historia tras el QC
```

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| D-20 | **Approved: option (a)** | Keys stay application-generated `uniqueidentifier`s behind `IIdGenerator`, but the bytes are laid out so SQL Server's sort order follows creation time (like EF Core's `SequentialGuidValueGenerator`). They are no longer strict RFC 9562 UUIDv7. Doc 15 §1 updated |
| D-17 | **Approved: Auth0 Essentials** (≈ USD 35/month: 3 tenants, MFA factors) | Added to doc 23 (§1 and §4 totals) |
| D-18 | **Approved: option (a), Cloudflare Turnstile** | A free CAPTCHA service (new external service) on sign-up for FR-PLT-10 / T-09 / ST-1.23. Doc 12 T-09 and backlog ST-1.23 updated |
| P-10 | **Approved: push** | `git push origin feature/phase-1-foundations` at the end of each story, after its QC. **No Pull Request**, never `main`. Before each push: tests green, and the outgoing diff checked for secrets and internal URLs |

### 15.1 Assumptions from this response

| ID | Assumption | Basis |
|----|-----------|-------|
| A-27 | Turnstile runs on the Alquimio sign-up entry (BFF) before the user is sent to Auth0 sign-up, because Auth0 bot detection is Enterprise-only (SP-1). The Turnstile secret key lives in Key Vault; any client/server package it needs is requested in `DEPENDENCIES.md` at ST-1.23 | D-18, SP-1, doc 12 |
| A-28 | `UuidV7IdGenerator` (ST-1.02) is replaced test-first in ST-1.11 by a SQL Server-ordered generator behind the same `IIdGenerator` port | D-20 |
| A-29 | Stories already closed after QC (ST-1.01, ST-1.02, ST-1.03) and the QC'd ST-1.09 work are pushed now under P-10; ST-1.09 is pushed again when its SQL readiness check lands in ST-1.11 | P-10 |

## 16. Iteration 13 — conventions fixed while building ST-1.10 (recorded 2026-11-28)

| ID | Assumption | Basis |
|----|-----------|-------|
| A-30 | Module code lives in namespaces/projects `Alquimio.Modules.{Module}.{Domain|Application|Infrastructure|Endpoints|Contracts}`; `Contracts` is the module's **published contract** (the only thing other modules may reference). Enforced by `tests/Alquimio.ArchitectureTests` | CLAUDE.md rules 2–3, doc 10 §1, ADR-001 |
| A-31 | ADR-015's runtime default deny (fallback policy = authenticated user) is switched on in ST-1.16, together with JWT authentication; without an authentication scheme the fallback policy cannot challenge. Until then, the ST-1.10 test already fails the build for any endpoint without a named policy or explicit anonymous access | ADR-015, ST-1.16 |

## 17. Iteration 14 — local tooling, story order, logging and open assumptions (recorded 2026-11-28)

Context: the owner reported Docker, Azure CLI, Bicep and azd as installed. Verified on the machine: Docker 29.9.3 (Linux engine,
8 GB), Azure CLI 2.93.0, Bicep 0.49.2, azd 1.40.0; Azure CLI and azd are **not signed in**. Seven items were then asked.

Owner answer (verbatim):

```
1a, 2a, 3b, 4: A-12: 40 horas es la capacidad por persona, A-13: APPROVED, A-14: APPROVED, A-16 Si, se refiere a "Alquimio Learning Plaform", A-17: APPROVED
```

### 17.1 Decisions received

| ID | Question | Status | Interpretation / consequence |
|----|----------|--------|------------------------------|
| D-22 | (1) Run Testcontainers integration tests locally? | **Approved: option (a)** | Testcontainers.MsSql (R-2) runs on this machine and in CI, using the official image `mcr.microsoft.com/mssql/server:2022-latest`. A-18's "CI only" limit no longer applies to Docker |
| D-23 | (2) Story order | **Approved: option (a)** | ST-1.24 (app shell) is built right after ST-1.11, so the owner can see the portal locally (milestones H1/H2) |
| D-24 | (3) `ILogger` in the Application layer? | **Approved: option (b)** | Application projects may reference `Microsoft.Extensions.Logging.Abstractions` (and nothing else beyond Domain). CLAUDE.md rule 2 updated; the ST-1.10 Application allowlist gains the `Microsoft.Extensions.Logging` namespace, test-first, when the first Application project lands (ST-1.11). ADR-019 applies: opaque IDs only |

### 17.2 Assumptions validated

| ID | Owner answer (verbatim) | Result |
|----|-------------------------|--------|
| A-12 | "40 horas es la capacidad por persona" | **Rejected, corrected:** 40 h/week **per person** → ≈ 120 h/week for the 2 authors + reviewer. Launch content (≈ 300–450 h) ≈ 2.5–4 weeks of editorial work; content is **off the critical path**. Docs 02 and 20 updated |
| A-13 | "APPROVED" | Validated |
| A-14 | "APPROVED" | Validated |
| A-16 | "Si, se refiere a "Alquimio Learning Plaform"" | Validated |
| A-17 | "APPROVED" | Validated: packages named in accepted documents still need explicit approval |

### 17.3 Assumptions from this response

| ID | Assumption | Basis |
|----|-----------|-------|
| A-32 | Testcontainers tests run both locally and in CI; a missing Docker engine makes them fail (not skip) so CI cannot silently pass | D-22 |
| A-33 | Signing in to Azure (`az login`, `azd auth login`) does not authorize deployments; provisioning still needs explicit approval per deployment | Authorization §6 |
| A-34 | Approving D-24 approves the `Microsoft.Extensions.Logging.Abstractions` package (same 10.0.x patch line as the rest of the runtime packages), recorded in `DEPENDENCIES.md` | D-24 option (b) wording |

### 17.4 Still pending

| # | Item |
|---|------|
| 5 | Owner signs in (`! az login`, `! azd auth login`) and names the Azure subscription to use |
| 6 | Azure scope: (a) validate only (`bicep build`, `what-if`, `azd provision --preview`) or (b) also provision dev |
| 7 | Update `CLAUDE.md` / `DEPENDENCIES.md` environment notes that still say the tools are not installed |

## 18. Iteration 15 — Azure subscription, Azure scope and local files (recorded 2026-11-28)

Context: the owner signed in with `az login` and `azd auth login` (both use the same account). Verified read-only: one
subscription visible (**Visual Studio Enterprise Subscription**, `Enabled`, default), owner role **Owner** at subscription
scope, 6 existing resource groups not related to Alquimio. Resource providers `Microsoft.Storage`, `Sql`, `KeyVault`, `Web`
and `OperationalInsights` were registered; `Microsoft.App` (Container Apps, ADR-009) was not. On the owner's answer "si",
`Microsoft.App` was registered (no resources created, no cost); state `Registered`.

Owner answer (verbatim):

```
1: sí, 2: a, 3: agrega a .gitignore, D-17: Essentials
```

### 18.1 Decisions received

| ID | Question | Status | Interpretation / consequence |
|----|----------|--------|------------------------------|
| D-25 | (1) Azure subscription to use | **Approved: Visual Studio Enterprise Subscription** | Closes §17.4 item 5. The subscription ID is not recorded in the repository |
| D-26 | (2) Azure scope for ST-1.04..06 | **Approved: option (a), validate only** | `bicep build`, `az deployment ... what-if` and `azd provision --preview` only. No resource is created; provisioning dev (option b) is asked again, expected after ST-1.24 |
| D-27 | (3) Untracked local files | **Approved: add to `.gitignore`** | `/.vscode/` and `docs/discovery/Prompt-implementa-Fases.txt` are ignored |
| D-17 | Auth0 plan | **Re-confirmed: Essentials** | No change from §15; already in doc 23 |

### 18.2 Assumptions from this response

| ID | Assumption | Basis |
|----|-----------|-------|
| A-35 | "agrega a .gitignore" applies to both untracked items, so the working-notes file stays only on the owner's machine | Item 3 listed both files |
| A-36 | Alquimio resources will live in their own resource group (for example `rg-alquimio-dev`), never in the 6 existing groups | Existing groups are not Alquimio's |

### 18.3 Status of §17.4

| # | Item | Status |
|---|------|--------|
| 5 | Sign in and name the subscription | **Done** (D-25) |
| 6 | Azure scope | **Done** (D-26) |
| 7 | Update environment notes | **Done** (`CLAUDE.md` environment notes) |

## 19. Iteration 16 — ST-1.11 persistence decisions (recorded 2026-11-28)

Owner answers (verbatim, given through the question dialog):

```
R-5: "Aprobar R-5 (Recommended)"
D-28: "Estado PendingAttestation (Recommended)"
```

### 19.1 Decisions received

| ID | Question | Status | Interpretation / consequence |
|----|----------|--------|------------------------------|
| R-5 | Add the `dotnet-ef` CLI tool (needed for `migrations add` and the migration bundle of doc 17) | **Approved** | `dotnet-ef` 10.0.15 as a repository-local tool (`dotnet-tools.json` at the root; the .NET 10 SDK puts it there, not in `.config/`). Engineers and CI only. The MTP coverage request planned as R-5 becomes **R-6** |
| D-28 | Doc 15 §3 CHECK `AgeAttestedAt IS NOT NULL OR Status = 'Erased'` blocked JIT provisioning (ST-1.16) before the 18+ attestation (`POST /me/age-attestation`, doc 16) | **Approved: `PendingAttestation` status** | `Status` = `PendingAttestation` \| `Active` \| `Erased`; CHECK `Status <> 'Active' OR AgeAttestedAt IS NOT NULL`. JIT creates pending profiles; the attestation activates them. Doc 15 §2-3 updated |

### 19.2 Assumptions from ST-1.11

| ID | Assumption | Basis |
|----|-----------|-------|
| A-37 | Experience levels are `Beginner`, `Intermediate`, `Advanced` (doc 15 left them undefined) | FR-IAM-03 |
| A-38 | On erasure, interests become an empty JSON array `[]` instead of NULL (no personal data either way; the column stays NOT NULL) | Doc 15 §4 says NULL |
| A-39 | `OutboxMessage` / `ProcessedMessage` are defined in `Alquimio.BuildingBlocks.Persistence.Outbox`, so every module context can write events in its own transaction (ADR-016); the platform context owns their migrations | ADR-016 |
| A-40 | Each module's SQL readiness check (`sql-iam`, `sql-platform`) only checks connectivity; the migration job always runs before a revision takes traffic (doc 17), so readiness does not check pending migrations | Doc 17, review finding M3 |

### 19.3 Review findings deferred to their stories

| Finding (ecc:csharp-reviewer) | Goes to | Note |
|---|---|---|
| H1 — SQL duplicate-key errors (2601/2627) quote the key value, e.g. an email: logging the exception or its inner message would leak PII (ADR-019) | **ST-1.16** (first inserts; JIT race) | Map 2601/2627 to a typed conflict result and never log inner SQL messages; test that a duplicate insert writes no email to logs or responses. The global exception-handler logging is reviewed again in ST-1.27 |
| M2 — `EnableRetryOnFailure` rejects user-started transactions outside `CreateExecutionStrategy().ExecuteAsync` | **ST-1.13** | The atomic business-change + outbox write needs a unit-of-work helper that runs inside the execution strategy |
| M4 (part) — `AddOutboxTables(excludeFromMigrations: true)` is not exercised | **ST-1.13** | Test with the first non-platform context that maps the outbox |
| L7 — outbox has no claim/lease strategy for several workers | **ST-1.13** | `UPDLOCK, READPAST` or a lease column |
| L9 — append-only `AuditEvent` is not enforced yet | **ST-1.12** | Grant test (INSERT/SELECT only) |
| Pending owner approval | — | Delete `UuidV7IdGenerator` (+ its tests), now replaced by `SqlServerOrderedIdGenerator` (A-28); deleting files needs approval |

## 20. Iteration 17 — file deletion and next story (recorded 2026-11-28)

Owner answer (verbatim):

```
Aprobado borrar UuidV7IdGenerator, continúa con ST-1.24
```

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| P-11 | **Approved: delete** | `UuidV7IdGenerator.cs` and `UuidV7IdGeneratorTests.cs` removed (replaced by `SqlServerOrderedIdGenerator`, A-28). Closes the §19.3 pending item |
| — | Next story | ST-1.24 (app shell), as ordered by D-23 |

## 21. Iteration 18 — ST-1.24 app shell conventions (recorded 2026-11-28)

No owner question was needed; these assumptions follow accepted documents and are flagged for review.

| ID | Assumption | Basis |
|----|-----------|-------|
| A-41 | Internal locales are BCP 47 tags `es-419` and `en` (html `lang`, `Intl`, catalogs); the URL shows the short prefixes `/es` and `/en` (next-intl custom prefixes) | Doc 07 §1 (`/es/...`), Q-04 (es-419) |
| A-42 | The theme preference lives in the browser (`localStorage`) and a fixed inline `<head>` script applies it before the first paint, so public pages stay static (SSG); signed-in learners also store it server-side in ST-1.18. ST-1.25 allows the script by CSP hash | FR-PLT-02, ADR-013, FR-IAM-02 |
| A-43 | Until D-09 (brand direction) the shell uses the doc 08 §2 proposed palette and the system font stack (no third-party font CDN) | Doc 08 §2-3 |
| A-44 | The language switcher shows each language by its own name (`Español`, `English`) in both catalogs, marked with `lang` | Usability / WCAG 3.1.2 |
| A-45 | An `About` page (`/es/acerca-de` ↔ `/en/about`) is added as the first page with a localized slug, so "the switcher keeps the page" is tested on a real slug | ST-1.24 acceptance, doc 07 §3 footer |

### 21.1 Findings while building ST-1.24

| Finding | Action |
|---|---|
| `.prettierignore` listed `src/` (for the .NET root folder), which also matched `apps/web/src` and `packages/*/src`: **Prettier never checked the TypeScript sources** since ST-1.03 | Patterns anchored to the root (`/src/`, `/tests/`, `/docs/`, `/infra/`) and the 8 affected files formatted; no rule weakened |
| npm 12 blocks the `postinstall` script of `@swc/core` (transitive dependency of `next-intl`) | Left blocked on purpose (no install-script approval); `next build`, tests and E2E pass without it |
| Playwright needs a Chromium build (`npx -w @alquimio/web playwright install chromium`, downloaded by `@playwright/test` itself) | Recorded in the web README; CI installs it in ST-1.07 |

### 21.2 Review findings (ecc:react-reviewer, verdict APPROVE)

| Finding | Action |
|---|---|
| H1 — `metadataBase` fell back to `http://localhost:3000`, which a production build would bake into canonical and hreflang URLs | **Fixed:** `src/config/site-url.ts` makes `next build` fail without `SITE_URL`; E2E asserts absolute URLs on the configured origin |
| M2 — unknown URLs got Next's default 404 (no `lang`, no shell) | **Fixed:** `[locale]/not-found.tsx` + catch-all `[locale]/[...rest]`; E2E asserts 404 status, `lang` and localized text |
| M5 — the client provider received the whole catalog | **Fixed:** only the `LanguageSwitcher` namespace reaches the client |
| L1 — `aria-current="true"` | **Fixed:** `aria-current="page"` |
| L3 — a silent edit of the inline theme script would break the future CSP hash | **Fixed:** `THEME_BOOTSTRAP_SCRIPT_HASH` pinned by a unit test (ST-1.25 uses it) |
| M3 — the footer year is set at build time on static pages | **Accepted (A-46):** it refreshes on every deploy |
| M4 — the theme select shows "System" for one frame before the stored value (the theme itself applies before paint) | **Deferred** to ST-1.18 (settings page); cosmetic |
| L2 — next-intl sets the `NEXT_LOCALE` cookie (strictly necessary, remembers the language) | **To ST-1.19** (privacy/cookie notice lists it) |
| L4 — no axe-core run, contrast of the tokens unverified | **ST-1.26** (axe-core in CI, NFR-A11Y-01/04) |

| ID | Assumption | Basis |
|----|-----------|-------|
| A-46 | The footer copyright year is computed at build time; static pages refresh it on each deploy | Review M3, ADR-013 |

## 22. Iteration 19 — ST-1.12 append-only audit log (recorded 2026-11-28)

Owner answer (verbatim):

```
confirmo que puedas continuar
```

Interpreted as approval to start ST-1.12 and then ST-1.13 (D-23 order). No owner question was needed; these assumptions follow
accepted documents and are flagged for review.

| ID | Assumption | Basis |
|----|-----------|-------|
| A-47 | The application SQL user gets its rights only through the database role `alquimio_app`, created by the module migrations: DML on each module schema, no DDL, no changes to `__EFMigrationsHistory`, and `DENY UPDATE, DELETE` on `platform.AuditEvent`. Deployment (ST-1.05/06) adds the API managed identity to this role **only**; migrations run as a separate privileged identity | Doc 12 §1 (least privilege), doc 15 §1, T-07 |
| A-48 | `AuditEvent` moves from `Platform.Domain` to `BuildingBlocks.Persistence.Auditing` (file moved, logic unchanged), like the outbox: each module context maps `platform.AuditEvent` with `excludeFromMigrations: true` and stages the row with `AddAuditEvent` before `SaveChanges`, so a change and its audit row commit in **one transaction** without a cross-context transaction. Platform owns the migration | NFR-AUD-01, ADR-016 pattern, CLAUDE.md rule 3 (Iam and Platform both need it) |
| A-49 | ADR-019 is enforced in code, not only documented: a target id, key or before/after value containing `@` or longer than 64 characters is rejected, and the error never echoes the value | ADR-019, review M4 |
| A-50 | `iam.Consent` stays writable by the application role (not append-only by grant): its retention is "account lifetime + 3 years" (ADR-019), so a retention job must delete rows; T-16 is covered by an audit event per change | ADR-019 table, T-16 |
| A-51 | The audit log's ≥ 1-year retention purge (NFR-AUD-01) will run as a privileged job, never as the application role | NFR-AUD-01, T-07 |

### 22.1 Review findings (ecc:csharp-reviewer, verdict REQUEST CHANGES → fixed)

| Finding | Action |
|---|---|
| H1 — the rollback test could pass if EF sent the failing audit insert first | **Fixed:** a second test fails the *profile* insert (duplicate external subject) and asserts the audit row is absent; between them both statement orders are covered |
| H2 — EF's own SQL was never run under the application role | **Fixed:** an EF context on an impersonated, unpooled session saves three audit events in one `SaveChanges` and reads them back |
| H3 — no production caller writes audit rows on admin actions yet | **Recorded:** acceptance is met at the persistence level (mechanism + grants); each admin action is wired and asserted in its story: ST-1.19 consent, ST-1.20 data-subject requests, ST-1.21 role changes, ST-1.28 feature flags |
| M4 — ADR-019 only documented | **Fixed:** A-49 guard + tests (mutation run fails them) |
| M5 — DDL/TRUNCATE tests asserted only "some error" | **Fixed:** exact error numbers (229, 262, 1088, 3701) |
| M7 — Iam's copy of the audit mapping could drift from Platform's | **Fixed:** a test compares both models' columns, types and nullability |
| L9 — identifiers interpolated into DDL unescaped | **Fixed:** only letters, digits and underscores accepted |
| L10 — probe user created lazily, could race | **Fixed:** created once in the fixture |
| M6 — a table-level DENY is lost if a future migration recreates the table, and a later column GRANT overrides it | **Open, owner choice:** keep `platform.AuditEvent` (doc 15) with the mutation-tested grant tests as the safety net, or move it to its own schema (`audit`, SELECT/INSERT only), which changes doc 15 |
| L11 — the app role can insert forged `OccurredAt`/`ActorId` (append-only ≠ tamper-proof) | **Deferred** to the Phase 1 gate review (ST-1.29): option of a server-side default/check or a hash chain |
| L12 — db_owner/db_ddladmin membership would bypass the grants | **To ST-1.05/06:** a deployment check that the API identity is only in `alquimio_app` |
| L8 — CRLF in generated snapshots | `.gitattributes` normalizes to LF on commit |

## 23. Iteration 20 — audit table location (recorded 2026-11-28)

Owner answer (verbatim):

```
Decisión pendiete: (a) y continúa por favor
```

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| D-29 | **Approved: (a)** | `AuditEvent` stays in the `platform` schema (doc 15 unchanged), append-only through the object-level `DENY UPDATE, DELETE`; the mutation-tested grant tests are the safety net if a migration ever recreates the table. Closes §22.1 M6 |
| — | Next story | ST-1.13 (outbox + worker dispatcher) |

## 24. Iteration 21 — ST-1.13 outbox and worker (recorded 2026-11-28)

No owner question was needed; these assumptions follow ADR-016 and doc 10 and are flagged for review.

| ID | Assumption | Basis |
|----|-----------|-------|
| A-52 | The worker is a separate host, `src/Alquimio.Worker` (the "Background Worker" container of doc 10), built on the ASP.NET Core shared framework only to answer `/health/live` and `/health/ready`; no new packages. Its managed identity is a member of `alquimio_app` only (A-47) | Doc 10, doc 17 (worker container), ADR-016 |
| A-53 | Messaging contracts live in the framework-free `Alquimio.BuildingBlocks.Messaging` (`IDomainEvent` with a static `EventType`, `IMessageHandler`, `MessageHandler<T>`, `IEventBus`); the in-process bus and dispatcher live in `Platform.Infrastructure.Messaging` (Platform owns the outbox tables). Names avoid the reserved `EventHandler` suffix (CA1711) | ADR-016, CLAUDE.md rule 3 |
| A-54 | Claims are leases, not locks: one `UPDATE … WITH (ROWLOCK, UPDLOCK, READPAST)` moves `NextAttemptAt` 5 minutes ahead (batch 20). `NextAttemptAt` is the concurrency token that fences a dispatcher whose lease ended. No schema change was needed | ST-1.11 review L7, ADR-016 |
| A-55 | A message with **no subscriber is a failure** (retried, then dead-lettered with the alert), never silently completed; every published event type must have a handler registered in the worker | ST-1.13 review H1 (no lost events) |
| A-56 | "Handler runs once per message under retry" means: a handler that succeeded is recorded in `ProcessedMessage` and not run again when another handler of the same message fails. A crash between a handler's work and that record, or a handler slower than the lease, can repeat it, so handlers stay idempotent (ADR-016 at-least-once) | ADR-016, review M1 |
| A-57 | The dead-letter **alert signal** is the counter `alquimio.outbox.dead_lettered` (meter `Alquimio.Outbox`, tag `event.type`) plus an Error log (event 1302); ST-1.27 exports it with OpenTelemetry and creates the Azure Monitor alert (doc 17 §8 lists "dead-lettered outbox messages") | Doc 17 §8, ST-1.27 |
| A-58 | ST-1.11 review M2 (retry strategy vs. user transactions) is closed without a unit-of-work helper: a module stages its change, audit row and events in **one** `SaveChanges`, which is already one transaction and compatible with `EnableRetryOnFailure` | ADR-016, A-48 |
| A-59 | Polling: next round at once after a full batch, 5 s while events flow, 60 s when idle, 5 s after a failed round. Dev scale-to-zero outside working hours is infrastructure (ST-1.05/06) | ADR-016 |

### 24.1 Review findings (ecc:csharp-reviewer, verdict REQUEST CHANGES → fixed)

| Finding | Action |
|---|---|
| H1 — events without a subscriber were marked processed (lost) | **Fixed (A-55)** + test |
| H2 — a slow batch could outlive the lease with no fencing | **Fixed (A-54):** concurrency token on `NextAttemptAt` and lease check before each message; tests for both races (mutation-checked) |
| M1 — shutdown could cancel the bookkeeping after a handler succeeded | **Fixed:** `ProcessedMessage` and outcome writes ignore cancellation; limits documented (A-56) |
| M2 — a failed handler's tracked changes could be committed by the next save | **Fixed:** discarded on failure; one message per clean tracker; test. A per-handler DI scope is revisited when the first real handlers land |
| M3 — every `DbUpdateException` counted as a handler failure | **Fixed:** duplicate key (2627/2601) = success; other database errors are infrastructure failures that do not burn an attempt; test |
| M4 — one failing save aborted the whole round | **Fixed:** failures are per message |
| M5 — a failed round waited 60 s | **Fixed:** 5 s |
| L1 — `OUTPUT` without `INTO` breaks if a trigger is added | Comment in `OutboxClaims`; the table must stay trigger-free |
| L2, L4, L5 — no cross-message ordering guarantee; DI and architecture rules correct; worker test timing generous | Noted; no change |
| L3 — handler authors must keep PII out of exception messages | Documented in the worker README |

## 25. Iteration 22 — Auth0 tenant and DNS (recorded 2026-11-28)

Owner answer (verbatim):

```
dominio del tenant: alquimio-dev.us.auth0.com, DNS es: alquimio.net, correo: DMARC
```

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| P-12 | **Received** | Auth0 development tenant `alquimio-dev.us.auth0.com` (US region, plan per D-17). Unblocks ST-1.14 (dev tenant) and the SP-1 items that need a real tenant. Staging and prod tenants come later |
| P-13 | **Clarification requested** | "DNS es: alquimio.net": the domain is confirmed, but the DNS **provider** (where records are created) is not stated yet. Needed for `login.alquimio.net` (ST-1.14) and the email records (ST-1.22) |
| P-14 | **Clarification requested** | "correo: DMARC": either a DMARC record already exists for `alquimio.net`, or the email setup should cover DMARC (ST-1.22 already requires SPF, DKIM and DMARC). To confirm |
| — | Next story | Not chosen yet (options (a) ST-1.04..06, (b) ST-1.07, (c) ST-1.26) |

Follow-up answer (verbatim):

```
DNS: GoDaddy (ns27.domaincontrol.com), De acuerdo con lo que indicas en ST-1.22 (si necesitas algo más indícame), y con la siguiente historia continúa con la opción (a)
```

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| P-13 | **Answered** | DNS for `alquimio.net` is managed at **GoDaddy** (`ns27.domaincontrol.com`). Records are created by the owner from exact lists that each story provides; no credentials are shared |
| P-14 | **Answered** | No existing DMARC is assumed: ST-1.22 creates SPF, DKIM and DMARC as planned |
| D-30 | **Approved: (a)** | Next stories ST-1.04..ST-1.06 (Bicep + azd), validate-only (D-26) |

## 26. Iteration 23 — ST-1.04..06 infrastructure (recorded 2026-11-28)

Owner answer (verbatim, question dialog):

```
Approve R-7 (Recommended)
```

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| R-7 | **Approved** | Azure Verified Modules pinned to exact versions (`docs/engineering/DEPENDENCIES.md` installation log) |

Assumptions (no owner question needed; flagged for review):

| ID | Assumption | Basis |
|----|-----------|-------|
| A-60 | One `main.bicepparam` for all environments, with per-environment settings in `main.bicep` selected by `AZURE_ENV_NAME` (azd reads a single parameter file), instead of `main.{dev,staging,prod}.bicepparam` (doc 17 §3 sketch). Modules are grouped `core` / `apps` / `budget` because the AVM modules replace the per-service files of the sketch | ADR-010 (azd), doc 17 §3 |
| A-61 | AVM production defaults are overridden for the MVP budget: Basic registry and Redis C0, standard Key Vault, no zone redundancy, 0–1 replicas outside prod, 30-day logs with a 1 GB/day cap outside prod, AVM telemetry off | Doc 23, NFR-COST-01 |
| A-62 | Dev SQL uses the Azure SQL **free offer** (pauses when the monthly free limit is used); the dev worker is **on demand** (0 replicas) because a polling worker keeps serverless SQL awake (review M3); staging runs it on working days 08:00–20:00 Mexico City (est. ≈ USD 70/month of SQL compute); prod always on | ADR-006, ADR-016 note, review M3 |
| A-63 | No VNet in the MVP: Key Vault, Storage, SQL and Redis keep public endpoints, compensated by Entra/RBAC-only access, no keys (Storage shared keys, Redis access keys and App Insights local auth disabled), TLS 1.2 and audit logs to Log Analytics; SQL allows the "Azure services" firewall rule. Exit: VNet + private endpoints in Phase 4 with Front Door | Doc 12, D-15, review L11/L12 |
| A-64 | Least privilege per identity: Key Vault Secrets User for api and worker only; Monitoring Metrics Publisher for web, api, worker; Blob Data Contributor on the `media` container for api and worker; AcrPull for all four (migrate runs from the API image); Redis Data Contributor for web only | Doc 12 §1, review M4 |
| A-65 | Globally unique names end in `take(uniqueString(subscription, environment), 5)` (Key Vault purge protection reserves a name for 90 days) | Review M6 |
| A-66 | One monthly subscription budget of USD 1,000 with actual-cost alerts at 25/50/100 % (USD 250/500/1,000), emailed to `ALQUIMIO_BUDGET_EMAILS` (the same value in every azd environment, so redeploys do not flap); email only, no spending cap | ST-1.06, Q-12 |
| A-67 | The `owner` tag holds a role (`product-owner`), never a person's name or email (public repository) | NFR-COST-02, ADR-019 |
| A-68 | ST-1.04..06 are **done at validate level** (D-26): lint, secret scan, what-if for dev/staging/prod and `azd provision --preview` pass; "`azd provision` creates dev" and "alerts reach the owner" are verified at the first real provisioning, which needs the owner's approval | D-26 |

### 26.1 Review findings (ecc:security-reviewer, verdict REQUEST CHANGES → fixed)

| Finding | Action |
|---|---|
| H1 — placeholder image listens on 80, ingress targeted 8080/3000 | **Fixed:** placeholder port 80 until ST-1.08 sets the real ports and probes |
| H2 — no database users, no migrate job; Group/Application admin mislabelled | **Partly fixed:** admin type passes through or fails; migrate gets AcrPull. DB users, `alquimio_app` membership and the membership check are **ST-1.08** (migration job); adding `migrate` to the admin group is an owner Entra step (documented) |
| M3 — dev worker keeps SQL awake and exhausts the free offer | **Fixed (A-62)** |
| M4 — RBAC broader than needed | **Fixed (A-64)** |
| M5 — no audit/diagnostics | **Fixed:** Key Vault, blob and Redis diagnostics and SQL auditing to Log Analytics. Defender for SQL (≈ USD 15/month per server) left to the Phase 1 gate (ST-1.29) |
| M6 — global names without suffix | **Fixed (A-65)** |
| M7 — no probes | **To ST-1.08** (needs the real images) |
| M8 — Redis Basic on a retirement path; sessions lost with the cache | **Open risk:** confirm Basic C0 creation (or move to Azure Managed Redis) before the first real provision; session loss documented |
| M9 — harness could pass falsely, missing checks | **Fixed:** worker/app existence, budget thresholds, Redis, registry admin, SQL firewall, Storage TLS/public access, prod replicas; `-SkipWhatIf` warns it is partial; mutations fail the new checks. Role-assignment principals are unresolved in what-if, so least privilege is reviewed in code |
| L10 — fixed budget start date; flapping emails | Start date fixed on purpose (stable redeploys); same emails in every environment (A-66) |
| L11, L12 — public endpoints | Accepted (A-63) |
| L13 — managed environment RG untagged | Known gap (platform-owned) |
| L14 — versions grow without bound | **Fixed:** versions deleted after 90 days |
| L15, L16 — outputs/secrets fine; AcrPull propagation race | Noted for ST-1.08 (retry the first pull) |

## 27. Iteration 24 — ST-1.07 CI pipeline (recorded 2026-11-28)

Owner instruction (verbatim): `continúa con ST-1.07`. Owner answers (verbatim, question dialog):

```
Approve R-6 and R-8 (Recommended)
Temporary demo branches (Recommended)
```

| ID | Status | Interpretation / consequence |
|----|--------|------------------------------|
| R-6 | **Approved** | `coverlet.MTP` 10.1.1 and `@vitest/coverage-v8` 5.1.1 (coverage gates of doc 18 §3) |
| R-8 | **Approved** | GitHub Actions pinned by commit SHA, gitleaks 8.30.1 (checksum verified), Dependabot |
| P-15 | **Approved (one-off exception to P-10)** | Three temporary branches `ci-demo/failing-test`, `ci-demo/fake-secret`, `ci-demo/vulnerable-package` pushed to prove the CI blocks; deleted after the evidence is recorded (PHASE1_PROGRESS Report 12). The fake key is random, not a credential |

Assumptions (flagged for review):

| ID | Assumption | Basis |
|----|-----------|-------|
| A-69 | One workflow, `ci.yml`, with five required checks (`.NET …`, `Web …`, `Secret scan (gitleaks)`, `IaC lint and checks`, `Dependency review`). It runs on PRs to `main` and on pushes to `main`, `feature/**` and `ci-demo/**` (the owner pushes feature branches without PRs, P-10) | Doc 18 §6, P-10 |
| A-70 | The .NET coverage gate applies **per assembly** to `Alquimio.Modules.*.Domain` and `*.Application` (≥ 80 % lines, ≥ 70 % branches), merging the reports of all test projects; every such project must appear. The web gate covers every TypeScript module except Next pages (`src/app`) and type files (≥ 80 % lines); pages and components are covered by E2E | Doc 18 §3, review M2/M3 |
| A-71 | Architecture tests run **without** coverage: instrumentation injects Coverlet's tracker, which the layer rules correctly report as a dependency | Found while building ST-1.07 |
| A-72 | gitleaks scans the full history of the commit under test; reviewed exceptions go into `.gitleaksignore` by fingerprint and are recorded here. GitHub secret scanning + push protection (repository setting) complement it | NFR-SEC-02, T-10, review M4 |
| A-73 | The vulnerable-package checks fail closed: NuGet audit in restore/build, `dotnet list package --vulnerable` (also fails when advisory data cannot be loaded), `npm audit --audit-level=high` (dev dependencies included) and, on PRs, `dependency-review-action` (high or critical) | NFR-SEC-06, review M1 |
| A-74 | Not yet enforced by CI and tracked in their stories: authorization matrix (ST-1.17), pseudo-locale and axe-core (ST-1.26), what-if in CI (ST-1.08, needs OIDC). Branch protection and GitHub secret scanning are repository settings for the owner (`docs/engineering/CI.md`) | Doc 18 §6, review M5 |

### 27.1 Findings while building ST-1.07

| Finding | Action |
|---|---|
| The coverage gate found **real gaps**: Iam domain 48 % lines (ST-1.11 entities), web `page-metadata.ts`, `request.ts` and the API client wrapper untested | Tests added (characterization tests of existing code, written after it): Iam domain → 98 % lines / 94 % branches; web 92 %; API client 100 % |
| Cobertura reports of different test projects use different source roots, so a naive merge under-counted coverage | `Assert-Coverage.ps1` keys lines by the path inside the assembly folder |
| **The CI demo exposed a defect:** with `fetch-depth: 0` gitleaks scanned every fetched branch, so the fake secret on one demo branch failed every branch | Fixed: `--log-opts=HEAD`; verified locally (feature clean, demo branch caught) and on GitHub |
| `*.env` files are git-ignored: the first fake-secret commit was empty | Demo file uses `.txt` (the ignore rule is a useful guard by itself) |

### 27.2 Review findings (ecc:code-reviewer, verdict APPROVE)

| Finding | Action |
|---|---|
| M1 — vulnerable check could pass if advisory data failed to load | **Fixed (A-73)** |
| M2 — aggregate coverage could hide a weak module; a missing assembly passed | **Fixed (A-70)**; tested with a partial report (fails) |
| M3 — narrow Vitest include lists | **Fixed (A-70)** |
| M4 — one gitleaks finding blocks forever, no sanctioned suppression | **Fixed:** `.gitleaksignore`; scan scoped to the tested history |
| M5 — header claimed checks were already required | **Fixed:** reworded; missing checks tracked (A-74) |
| L6 — main runs cancelled by newer pushes; duplicate runs push + PR | **Fixed** for main; duplicates accepted while PRs are not used (P-10) |
| L7, L8 — `as never` casts / identity mock in small tests | Accepted: smoke tests of thin wrappers; E2E covers the wiring |
| L9 — Dependabot groups mix security and version updates | Noted; revisit when the first Dependabot PRs arrive |
| L10 — npm audit and loop semantics | Confirmed correct (fail closed) |
