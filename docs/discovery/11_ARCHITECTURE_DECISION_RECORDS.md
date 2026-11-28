# 11 — Architecture Decision Records

> Phase 0 · [Index](README.md) · Statuses updated in iteration 2 from the owner's decisions ([doc 25](25_DECISION_LOG.md)).
> Iteration 5: ADR-001, 002 and 012 confirmed (P-01); ADR-013..020 approved (P-02); D-14 = option (a). **All ADRs 001–020 are now Accepted.**
> Iteration 3: ADR-003 Accepted (variant B), ADR-005 rewritten for Auth0 and Accepted, ADR-008 Accepted with SQL + Python runtimes.
> Format: Context → Options → Decision → Consequences. Each ADR lists the requirements it serves.

---

## ADR-001 — Modular monolith with Clean Architecture per module
- **Status:** **Accepted (P-01, 2026-11-27)** · **Serves:** NFR-MNT-02, NFR-COST-01, BR-08
- **Context:** Greenfield, small team, a domain that will still change, and a single relational store.
- **Options:** (a) Microservices; (b) layered monolith; (c) **modular monolith** with per-module Clean Architecture and an outbox.
- **Decision:** (c). DDD tactical patterns only in Content, Academy and Labs; plain CRUD elsewhere.
- **Consequences:** One deployable and simple ops. Boundaries are enforced by architecture tests. Mentor/Labs can be extracted later.

## ADR-002 — Backend: .NET 10 / ASP.NET Core
- **Status:** **Accepted (P-01, 2026-11-27)** · **Serves:** NFR-PERF-02, NFR-SEC-01
- **Context:** .NET 10 is the current LTS release (Nov 2025, supported ~3 years); first-class on Azure; strong typing, performance, Managed Identity SDKs, `Microsoft.Extensions.AI` for model abstraction.
- **Alternatives:** Node/NestJS (one language across the stack, but weaker fit with the Azure/.NET baseline); Python/FastAPI (strongest AI ecosystem, weaker for the transactional domain).
- **Decision:** .NET 10 with Minimal API endpoints grouped per module, EF Core, FluentValidation, OpenAPI.
- **Consequences:** Two languages (C#, TS). ECC has `csharp-reviewer`, `dotnet-patterns`, `csharp-testing` support.

## ADR-003 — Frontend: React + TypeScript **on Next.js (SSR/ISR)**, not a pure SPA
- **Status:** **Accepted as modified (D-03 + D-03a = variant B)**: Next.js web (SSR/ISR, responsive/PWA) in the MVP; **React Native (Expo) mobile app in R2**, in a monorepo with shared TypeScript packages · **Serves:** FR-ART-06, NFR-PERF-01, BR-02
- **Context:** Public, bilingual, SEO-dependent content (articles, tips, catalog) is the acquisition channel. A client-rendered SPA hurts indexing and LCP, and complicates `hreflang`.
- **Options:**
  | Option | SEO/LCP | Complexity | Azure hosting |
  |---|---|---|---|
  | Vite SPA | Poor without prerender | Low | Static Web Apps |
  | **Next.js (App Router)** | Excellent (SSG/ISR/SSR) | Medium | Container Apps (Node) |
  | Astro + React islands | Excellent for content; weaker for app-like learner UI | Medium | Static/Container |
  | Blazor | Good (SSR) | Medium; fewer ecosystem components; React was requested | App Service/Container |
- **Decision:** Next.js with TypeScript, deployed as a Node container; the same app hosts the BFF auth layer. Monorepo layout prepared in Phase 1 so the R2 Expo app reuses the generated API client, i18n, domain types and design tokens.
- **Consequences:** A Node runtime in production. Some React Server Components learning curve. Vendor-neutral: no Vercel dependency.

## ADR-004 — Content management: build a "Content Core" module (not a headless SaaS CMS) for MVP
- **Status:** **Accepted (D-04)** · **Serves:** FR-CMS-01..11, BR-04
- **Context:** Content is structured learning objects (courses, quizzes, lab steps) with per-locale workflow, revision binding to enrollments, and RAG ingestion. Generic CMSs model pages, not learning objects.
- **Options:** (a) **Build** in-platform (Markdown + allowlisted components, revisions, workflow); (b) headless CMS (Strapi/Payload self-hosted, or Contentful/Sanity SaaS); (c) Git-based content (Markdown in repo, PR = review).
- **Trade-offs:** (b) speeds up the editor but duplicates the domain model, adds a second database/runtime or per-seat/locale SaaS cost, and makes snapshot binding harder. (c) is excellent for developer-authors and free versioning, but is weak for non-technical admins, quizzes and per-locale status.
- **Decision:** (a), using an open-source Markdown editor component (e.g., CodeMirror 6 + live preview). **Fallback:** if editorial UI effort overruns Phase 4 by > 30 %, adopt (c) for authoring with a sync pipeline into the Content module.
- **Consequences:** More build effort in Phase 4, but full control over the differentiating domain.

## ADR-005 — Identity: Auth0 (revised; originally Microsoft Entra External ID)
- **Status:** **Accepted (D-05a = option A, Auth0)**. History: D-05 approved Entra External ID on condition that GitHub login was not required; Q-09 = required, so the decision was re-opened as D-05a · **Serves:** NFR-AUTH-01/02, FR-IAM-01
- **Context:** Azure AD B2C is no longer offered to new customers (since May 2025); Entra External ID is its successor for customer identity. Its free tier covers the first 50,000 MAU (verify current terms).
- **Alternatives:** Auth0 (excellent DX, cost grows quickly with MAU), Keycloak (self-hosted ops burden), ASP.NET Core Identity (we would own password security).
- **Decision:** **Auth0** as the customer identity provider: email (passwordless or password) + **GitHub (required, Q-09)** + Google + Microsoft social connections; MFA enforced for staff roles; BFF uses authorization code + PKCE; the R2 Expo app uses native PKCE. Roles stay in our database. **Phase-1 spike** verifies the free-plan limits against 500 MAU (Q-05), staff MFA on the chosen plan, a custom login domain (e.g., `login.alquimio.net`) and es-419/en localization of the login pages.
- **Why not Entra External ID:** GitHub is OAuth 2.0 without OIDC, so it would need a self-operated bridge, which is too much ops for this team (Q-14).
- **Consequences:** Roles stay in our DB (app-level RBAC), not in the IdP, which keeps authorization testable.

## ADR-006 — Data: Azure SQL Database (serverless); full-text now, native vectors for RAG; dedicated search service later
- **Status:** **Accepted (D-06)**, including the architect-review amendments below · **Serves:** NFR-BCK-01, NFR-PERF-03, NFR-COST-01
- **Context:** Relational, transactional domain. Azure SQL now offers a native `VECTOR` type and vector distance functions, which allows MVP-scale RAG without a separate vector database.
- **Alternatives:** PostgreSQL Flexible Server + pgvector (comparable, cheaper at small scale, very strong vector ecosystem); Cosmos DB (poor fit for relational learning data).
- **Decision:** Azure SQL serverless with auto-pause **in dev only**. **Prod runs without auto-pause** (minimum capacity set, or provisioned compute if steady load makes it cheaper), because cold-resume latency would break NFR-PERF-02. The worker must not keep dev awake by polling: use a timer or KEDA trigger with back-off. SQL full-text search for MVP search.
- **RAG retrieval (revised after architect review):** doc 13 requires hybrid keyword + vector retrieval with reranking. In SQL that means hand-built rank fusion and no managed reranker. **A Phase-1 spike** runs the doc 13 §8 retrieval eval on (a) SQL full-text + `VECTOR` with reciprocal-rank fusion and (b) Azure AI Search hybrid + semantic ranker. If (a) misses the eval threshold, Azure AI Search becomes the R2 baseline rather than a later upgrade.
- **Consequences:** One data store at MVP. Note: ECC's `database-reviewer` agent targets PostgreSQL, so SQL Server reviews rely on `csharp-reviewer` + manual checklist (gap noted). If you prefer PostgreSQL, this is the moment to say so.

## ADR-007 — AI platform: Microsoft Foundry + `Microsoft.Extensions.AI` abstraction
- **Status:** **Accepted (D-07)**. The model tier is chosen by eval in Phase 8, as approved · **Serves:** FR-MEN-05/06, NFR-OBS-03, NFR-COST-01
- **Context:** Microsoft Foundry (formerly Azure AI Foundry) offers multiple model families in one Azure-billed, Managed-Identity-secured, data-resident platform, including Claude models (billed at standard Anthropic API rates through the Microsoft Marketplace) and embedding models.
- **Decision:** Access models through `Microsoft.Extensions.AI` (`IChatClient`, `IEmbeddingGenerator`) so the provider/model is configuration, not code. Default chat model candidate: **Claude Opus 5.5** (`claude-opus-5-5`) at low/medium effort; cost-down alternatives (Claude Sonnet 5.5, Haiku 5.5) are for you to choose based on the eval results and doc 23 numbers. The embedding model is selected in Phase 8 via retrieval evals. Prompts are versioned in the repo with eval suites.
- **Consequences:** Less lock-in at code level, but the abstraction is **not free**. Provider-specific features this design relies on (prompt caching controls, cached-token usage counts for NFR-OBS-03, refusal/stop details) may not be exposed through `IChatClient`. **Phase-1 spike:** confirm that these pass through, or define a thin provider-specific adapter behind the module interface. Also verify data-residency terms for the selected model deployment, and measure time-to-first-token against NFR-PERF-04 per tier before choosing. The model choice is an approved, measured decision rather than a default.

## ADR-008 — Labs: progressive execution models L0 → L1 → L2 → L3
- **Status:** **Accepted as modified (D-08 + D-08a)**: L0 guided + L1 in-browser labs in the MVP, with runtimes **SQL (DuckDB-WASM) and Python (Pyodide)** on `labs.alquimio.net`. L2/L3 unchanged · **Serves:** BR-05, NFR-SEC-01, NFR-COST-01
- **Decision (as modified by D-08):** MVP ships **L0 guided labs and L1 in-browser labs**. L2 (ACA dynamic sessions) in R3 after a threat model. L3 requires its own decision. The lab definition schema is runner-agnostic (`runner: guided | browser | container | cloud`) from day one.
- **Consequences:** No untrusted code execution in MVP, which avoids the largest security and cost risk.

## ADR-009 — Hosting: Azure Container Apps + Front Door
- **Status:** **Accepted (D-11)**, region East US · **Serves:** NFR-SCAL-01/02, NFR-AVAIL-01
- **Alternatives:** App Service (simpler, but no scale-to-zero and per-plan cost); AKS (overkill); Static Web Apps (no Node SSR parity for Next.js).
- **Decision:** Container Apps (consumption) for web, api and worker, with Front Door Standard for CDN/WAF. Front Door can be deferred in dev/staging.
- **Consequences:** Containerized builds from day one. Also aligns with L2 dynamic sessions later.

## ADR-010 — IaC: Bicep + azd; CI/CD: GitHub Actions with OIDC
- **Status:** **Accepted (D-11)** · **Serves:** NFR-SEC-02
- **Alternative:** Terraform (multi-cloud and has an ECC `terraform-patterns` skill, but adds state management; Azure-only scope favours Bicep).
- **Decision:** Bicep with Azure Verified Modules where available; `azd` for environment provisioning; GitHub Actions with federated credentials.

## ADR-011 — Video: external video host, not self-encoded
- **Status:** **Accepted: YouTube (Q-17)**, privacy-enhanced embeds (`youtube-nocookie.com`) loaded only after consent; captions in es-419 and en uploaded per video. Learners may see YouTube ads (A-09, R-27) · **Serves:** NFR-A11Y-05, BR-08
- **Context:** Azure Media Services was retired (June 2024). Self-hosted adaptive streaming needs encoding pipelines.
- **Decision:** Use a managed video host with captions and privacy controls (candidates: Vimeo, Mux, Cloudflare Stream; YouTube unlisted as zero-cost option, decided in Phase 5). Lessons store the provider + ID abstractly.

## ADR-012 — Content body format: Markdown + allowlisted components (no MDX)
- **Status:** **Accepted (P-01, 2026-11-27)** · **Serves:** NFR-SEC-05
- **Context:** MDX is executable JSX, and with multiple authors it becomes an XSS/RCE vector.
- **Decision:** CommonMark/GFM + a small directive syntax (`:::callout`, `:::lab-step`, `:::quiz{id}`), parsed into an AST, sanitized, and rendered by known React components. Mermaid is rendered client-side in a sandboxed renderer.

---

## ADRs required before Phase 1 starts (identified by `ecc:architect` review, 2026-11-27)

| ADR | Topic | Problem it resolves |
|---|---|---|
| ADR-013 | **Web-tier caching, ISR, CSP & invalidation** | Default ISR cache is per-replica on Container Apps, so replicas disagree. Publish must trigger revalidation **and** a Front Door purge. Needs a shared cache handler (Redis/Blob) and the hash-vs-nonce CSP split (NFR-SEC-04). **Highest architectural risk:** the Next.js tier carries SEO, BFF auth, degraded-mode fallback, CWV and CSP |
| ADR-014 | BFF ↔ API trust | Token forwarding vs. on-behalf-of exchange; API audience/scope validation |
| ADR-015 | Authorization model | Policy-based RBAC + ownership + content-state checks; IdP subject → DB roles mapping; how NFR-AUTH-03 matrix tests are generated |
| ADR-016 | Outbox & messaging | Custom outbox vs. Wolverine/MassTransit; idempotency, retries, poison handling |
| ADR-017 | Locale & snapshot binding | Which locale's course snapshot an enrollment binds to; mid-course language switch; certificate language (gap between doc 10 §4 and doc 14 §3) |
| ADR-018 | AI metering & hard spend cap | Azure Budgets lag by hours, so NFR-COST-01 needs an in-app token/cost ledger that trips L1 fallback |
| ADR-019 | Data retention & erasure | Reconcile NFR-DATA-03 (deletion) with NFR-AUD-01 (append-only audit) via pseudonymization; cover backups, logs, IdP, blobs |
| ADR-020 | Region, DR & backup tiers | Primary region, data residency, geo-restore vs. failover groups vs. NFR-BCK-01 RPO/RTO and NFR-AVAIL-01 |

---

# ADR-013 … ADR-020 (written 2026-11-27, Phase 0 close-out) — all **Accepted** (P-02, 2026-11-27)

## ADR-013 — Web tier: rendering, shared cache, invalidation and CSP
- **Status:** **Accepted (P-02, 2026-11-27)** · **Serves:** NFR-PERF-01, NFR-SEC-04, NFR-AVAIL-02, FR-ART-06 · **Resolves:** architect findings 1–2, R-17
- **Context:** Next.js keeps its ISR/data cache on each container's local disk by default, so with more than one replica, pages can disagree after a publish. Front Door adds a second cache layer. A nonce-based CSP forces per-request rendering, which defeats ISR.
- **Decision:**
  1. **Rendering by route class**:

     | Route class | Examples | Rendering | CSP |
     |---|---|---|---|
     | Public content | `/{locale}`, `/articles/*`, `/tips/*`, `/academy/courses/*` | Static + ISR with **tag-based on-demand revalidation** | **Hash-based** (`strict-dynamic` + script hashes) |
     | Personalized | `/me/*`, `/studio/*`, `/admin/*` | Dynamic (per request), `Cache-Control: private, no-store` | **Nonce-based** via middleware |
     | Lab sandbox | `labs.alquimio.net` | Static assets only | Separate, strict CSP; no cookies |

  2. **Shared cache handler** backed by **Azure Cache for Redis (smallest tier)**, so every web replica shares one ISR/data cache. Spike S4 validates the cache-handler library and cost. The fallback is pinning the web app to 1 replica in the MVP (acceptable at 500 MAU, but loses zero-downtime scaling).
  3. **Invalidation chain on publish:** `ContentPublished` (outbox) → worker → authenticated internal revalidation endpoint on the web app (revalidate by content tag and locale list tags) → Front Door purge of the affected paths.
  4. **Front Door caching of HTML** uses a short TTL (`s-maxage=60, stale-while-revalidate=300`), so a failed purge self-heals within minutes. Static assets are immutable (hashed file names, 1-year TTL).
  5. **Degraded mode (NFR-AVAIL-02):** if the API is down, ISR pages keep serving from the shared cache and Front Door. Personalized routes show a localized maintenance state.
- **Alternatives rejected:** nonce CSP everywhere (kills ISR); full SSR without cache (cost and latency); Blob-backed cache handler (no mature library).
- **Consequences:** a Redis instance is added (≈ USD 15–20/month, inside the budget). Invalidation is testable end to end (Phase 4 E2E: publish → page updated in < 60 s).

## ADR-014 — Trust between web BFF, mobile app and API
- **Status:** **Accepted (P-02, 2026-11-27)** · **Serves:** NFR-AUTH-01/04, NFR-SEC-01
- **Decision:**
  - The BFF (Next.js server) performs Auth0 authorization code + PKCE. It keeps the refresh and access tokens **server-side** (encrypted session in Redis, keyed by an HttpOnly, Secure, SameSite=Lax cookie), and the browser never sees a token.
  - The BFF calls the API with the user's **access token** (audience `https://api.alquimio.net`). No token exchange is needed because both clients share one API audience.
  - The API validates issuer (Auth0 custom domain), audience, `RS256` signature (JWKS cached, refreshed on unknown `kid`), expiry (≤ 60 min) and scopes.
  - **MVP network:** API ingress is **internal to the Container Apps environment** (only the web app reaches it). **R2:** the Expo app needs a public API, so ingress becomes external behind Front Door + WAF, using the same JWT validation with native PKCE tokens.
  - Service-to-service calls (worker → web revalidation endpoint) use a Key Vault–held shared secret plus internal ingress in the MVP, and move to Managed Identity tokens when supported end to end.
- **Consequences:** one validation path for both clients. CSRF protection is required on BFF mutation routes (SameSite + anti-forgery token).

## ADR-015 — Authorization model
- **Status:** **Accepted (P-02, 2026-11-27)** · **Serves:** NFR-AUTH-03, FR-IAM-05, doc 05 §3
- **Decision:**
  - **Identity mapping:** Auth0 `sub` → `iam.UserProfile.ExternalSubject` (unique). Created on first authenticated request (just-in-time provisioning).
  - **Roles live in our database** (`iam.RoleAssignment`), not in Auth0. A claims transformation adds role claims per request, cached for 60 s per user, so a role change takes effect within ≤ 60 s.
  - **Default deny:** the ASP.NET Core fallback policy requires an authenticated user, and every endpoint must declare a named policy or anonymous access explicitly. An architecture test fails the build for endpoints without a declaration.
  - **Policies:** role policies (`RequireAuthor`, `RequireContentAdmin`, `RequirePlatformAdmin`, …) plus **resource-based handlers** for ownership (`IsAuthorOf`), content state (`VariantInDraft`) and separation of duties (`NotSelfApproval`).
  - **Matrix tests:** `tests/authz-matrix.yaml` lists the expected outcome for every endpoint × role (Anonymous, Learner, Author, Reviewer, ContentAdmin, PlatformAdmin). A test enumerates the registered endpoints, fails on any endpoint missing from the matrix, and asserts 2xx vs 401/403 for every cell.
  - Staff MFA is enforced at Auth0, and the API additionally requires the `amr` claim to contain `mfa` for staff policies (to be confirmed in spike S1).
- **Consequences:** authorization is code-reviewed and fully testable. Auth0 can be swapped without losing roles.

## ADR-016 — Outbox and in-process messaging
- **Status:** **Accepted (P-02, 2026-11-27)** · **Serves:** NFR-MNT-02, NFR-SCAL-02
- **Context:** modules communicate via domain events (ADR-001); publish → index/revalidate/notify must not be lost.
- **Options:** (a) **custom lightweight outbox**; (b) Wolverine (open source, EF Core + SQL Server outbox); (c) MassTransit (verify current licensing terms of recent major versions before considering).
- **Decision:** (a). In the same EF Core transaction as the business change, events are written to `platform.OutboxMessage`. The worker dispatches them to in-process handlers. Delivery is **at least once**: handlers are **idempotent** via `platform.ProcessedMessage (MessageId, Handler)`. Retries use exponential back-off (max 10 attempts), then the message is marked dead-lettered and an alert fires.
- **Polling without keeping dev SQL awake:** the worker polls every 5 s while events flow, backs off to 60 s when idle, and in dev it is scaled to zero outside working hours (ADR-006 note).
- **Escape hatch:** dispatch goes behind an `IEventBus` interface, so Wolverine or Azure Service Bus can replace it if modules are extracted.
- **Consequences:** about 2–3 days to build, no new infrastructure or licence.

## ADR-017 — Locale and course snapshot binding
- **Status:** **Accepted (P-02, 2026-11-27)** · **Serves:** FR-ACD-04/06/07, FR-CMS-02, NFR-I18N-03 · **Resolves:** gap between doc 10 §4 and doc 14 §3
- **Decision:**
  - A **course snapshot** is created each time any locale variant of a course is published. It records, per lesson, the published revision ID **for each locale** available at that moment.
  - A course is **listed in a locale's catalog only if** every required lesson has a published variant in that locale. Otherwise it appears only in the other locale's catalog.
  - **Progress is tracked by lesson ID, not by locale variant.** A learner can switch language mid-course and keep their progress. If a lesson lacks a variant in the chosen locale, the other locale is shown with a notice (NFR-I18N-03).
  - **Re-publishing a variant (new snapshot):** enrolled learners stay on their snapshot. On a *major* version they are offered "update to latest", and completed lessons that still exist keep their completion.
  - **Certificates** store locale-neutral facts (learner, course, snapshot, date, verification ID) and render in **either language on demand**. The learner chooses the download language, and the verification page follows the visitor's locale.
- **Consequences:** a simple rule set that authors can understand; it is testable with property tests in Phase 5.

## ADR-018 — AI usage metering and hard spend cap
- **Status:** **Accepted (P-02, 2026-11-27)** (implemented in Phase 8; schema reserved now) · **Serves:** NFR-COST-01, NFR-OBS-03, FR-MEN-05
- **Context:** Azure budgets lag by hours and cannot enforce a hard cap.
- **Decision:**
  - Every AI call (mentor, translation drafts) writes a row to `mentor.UsageLedger`: timestamp, user ID (nullable for system jobs), feature, model, input / cached-input / output tokens, and **cost computed from a versioned price table in configuration**.
  - An in-memory running total per UTC day (rebuilt from the ledger at start-up) is checked **before** each call.
  - **Limits (configurable, initial values):** 30 mentor messages per user per day; **global cap USD 15/day** (≈ USD 450/month, keeping total spend inside the USD 1,000 ceiling with the platform). Alerts at 50/80/100 % of the daily cap.
  - **At 100 %:** a circuit breaker switches the mentor to L1 behaviour (scripted, no LLM) until 00:00 UTC, and translation drafts queue for the next day.
- **Consequences:** spend is bounded by design, independent of billing latency. The price table must be updated when provider prices change (quarterly review, R-14).

## ADR-019 — Data retention, erasure and audit compatibility
- **Status:** **Accepted (P-02, 2026-11-27)** · **Serves:** NFR-DATA-02/03, NFR-AUD-01, FR-IAM-04, BR-09 · **Resolves:** conflict between deletion and append-only audit
- **Decision:**
  - **Audit and domain events store opaque IDs only** (user GUID), never email or name. Erasing the person's PII from `iam.UserProfile` therefore leaves audit rows intact but **pseudonymous**.
  - **Retention per data class:**

    | Data class | Store | Retention | On erasure |
    |---|---|---|---|
    | Profile PII (email, display name) | SQL `iam.UserProfile` | Account lifetime | Hard delete of PII; row kept as a tombstone with GUID only |
    | Identity account | Auth0 | Account lifetime | Deleted via Auth0 Management API |
    | Learning records (progress, attempts, XP) | SQL | Account lifetime | Deleted (or kept anonymized only for aggregate statistics) |
    | Certificates | SQL | Until account deletion | Revoked; verification page shows "revoked" |
    | Mentor conversations (R2) | SQL | 90 days rolling | Deleted |
    | Audit events | SQL | ≥ 1 year | Kept (pseudonymous) |
    | Application logs/traces | Log Analytics | 30 days | No PII by design (NFR-OBS-04) |
    | Database backups | Azure SQL PITR | 7 days | Erased data ages out within ≤ 7 days, stated in the privacy policy |
    | Consent records | SQL | Account lifetime + 3 years | Pseudonymized (to be validated by your lawyer) |

  - **MVP process (Q-16):** the learner submits a request → it appears in the admin queue → a PlatformAdmin runs a documented, scripted procedure → completion is audited and the learner is notified by email. It is automated in R2.
- **Consequences:** privacy-by-design with a defensible audit trail. Retention periods must be reviewed by your lawyer (Q-10) before launch.

## ADR-020 — Region, disaster recovery and backup tiers
- **Status:** **Accepted (P-02, 2026-11-27)** · **Serves:** NFR-AVAIL-01, NFR-BCK-01/02/03, D-10, D-11
- **Decision:**
  - **Single region: East US** (Q-05) for all environments. The paired region is used only for recovery.
  - **Azure SQL:** PITR with 7-day retention (MVP) and geo-redundant backup storage, which enables **geo-restore** to another region in a regional outage. No failover group in the MVP (it would roughly double the database cost).
  - **Blob Storage:** content media uses GRS (small volume, high value); everything else uses LRS. Soft delete and versioning are on (NFR-BCK-02).
  - **Compute** is stateless and rebuilt from IaC + container images in the recovery region (an azd environment `prod-dr` kept as code, not provisioned).
  - **Recovery objectives:** in-region data errors are recovered with PITR at **RPO ≤ 15 min**. A **full regional outage** is recovered by geo-restore at **RPO ≈ 1 h** (Azure's stated geo-restore target, to verify), with **RTO ≤ 4 h**.
  - Restore drills: quarterly (NFR-BCK-03), the first one in Phase 7.
- **D-14 decided (approved, option a):** RPO ≈ 1 h is accepted for a full regional disaster (geo-restore, no failover group). RPO ≤ 15 min applies to in-region data errors (PITR).
