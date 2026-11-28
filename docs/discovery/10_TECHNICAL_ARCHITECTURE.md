# 10 — Technical Architecture (proposed)

> Draft v0.1 · Phase 0 · [Index](README.md) · Decisions referenced as ADR-nnn are in [doc 11](11_ARCHITECTURE_DECISION_RECORDS.md) with status *Proposed*.

## 1. Architecture style

**Modular monolith** (ADR-001): one deployable ASP.NET Core API composed of bounded-context modules, each
internally layered (Clean Architecture: Domain → Application → Infrastructure → API endpoints), plus a separate
React frontend. Modules communicate in-process via application interfaces and **domain events through an outbox**,
so that any module (most likely Mentor/AI or Lab Runner) can be extracted into its own service later without rewriting contracts.

Microservices are rejected for the MVP: a small team, a single database and a not-yet-stable domain make
distributed overhead (deployment, tracing, consistency) cost more than it returns.

## 2. C4 Level 1: System context

```mermaid
C4Context
  title Alquimio Learning Platform — System Context
  Person(learner, "Learner", "Developer, Data Engineer, Architect, Beginner")
  Person(author, "Author / Reviewer / Content Admin", "Creates and curates bilingual content")
  Person(admin, "Platform Admin", "Operates the platform")
  System(alq, "Alquimio Learning Platform", "Bilingual learning platform: Academy, Labs, Tips, Articles, Mentor")
  System_Ext(idp, "Auth0", "Customer identity (OIDC): GitHub, Google, Microsoft, email; MFA")
  System_Ext(ai, "Microsoft Foundry", "LLM + embedding models")
  System_Ext(video, "Video host", "Streaming, captions (e.g., Vimeo / Mux / YouTube unlisted)")
  System_Ext(email, "Email service", "Azure Communication Services Email")
  System_Ext(git, "GitHub", "Lab starter repos; CI/CD")
  Rel(learner, alq, "Learns, practices, asks mentor", "HTTPS")
  Rel(author, alq, "Authors, reviews, publishes", "HTTPS")
  Rel(admin, alq, "Administers", "HTTPS")
  Rel(alq, idp, "Authenticates users", "OIDC")
  Rel(alq, ai, "Chat completions, embeddings", "HTTPS / Managed Identity")
  Rel(alq, video, "Embeds video")
  Rel(alq, email, "Sends transactional email")
  Rel(alq, git, "Links starter repos")
```

## 3. C4 Level 2: Containers

```mermaid
C4Container
  title Alquimio Learning Platform — Containers (MVP + R2)
  Person(user, "Any user")
  System_Boundary(b, "Alquimio Learning Platform (Azure)") {
    Container(cdn, "Azure Front Door", "CDN + WAF", "TLS, caching of static/ISR pages, WAF rules")
    Container(web, "Web App", "Next.js (React, TypeScript)", "SSR/ISR public content, i18n routing, learner UI, Studio, Admin; BFF for auth cookies")
    Container(api, "Platform API", "ASP.NET Core .NET 10", "Modular monolith: IAM, Content, Academy, Labs, Engagement, Mentor, Search, Admin")
    Container(worker, "Background Worker", ".NET 10 hosted service", "Outbox dispatch, indexing/embeddings, certificates (PDF), emails")
    ContainerDb(sql, "Azure SQL Database", "Serverless", "Relational data, revisions, audit, full-text; vectors (R2, ADR-006)")
    ContainerDb(blob, "Azure Blob Storage", "", "Media, attachments, lab assets, certificates")
    Container(kv, "Azure Key Vault", "", "Secrets, certificate signing key")
    Container(obs, "Azure Monitor / App Insights", "OpenTelemetry", "Traces, metrics, logs, AI telemetry")
  }
  System_Ext(idp, "Auth0")
  System_Ext(ai, "Microsoft Foundry")
  Rel(user, cdn, "HTTPS")
  Rel(cdn, web, "HTTPS")
  Rel(web, api, "REST/JSON, user token via BFF", "HTTPS (internal)")
  Rel(web, idp, "OIDC code + PKCE")
  Rel(api, sql, "EF Core", "Managed Identity")
  Rel(api, blob, "SDK, SAS for downloads", "Managed Identity")
  Rel(worker, sql, "Outbox, jobs")
  Rel(worker, ai, "Embeddings")
  Rel(api, ai, "Mentor chat (streaming)")
  Rel(api, kv, "Secrets")
```

### Mobile client (R2, D-03a = B)
A React Native (Expo) app joins in R2 as a second client of the same Platform API. It reuses shared TypeScript packages from the monorepo
(generated API client, i18n messages, domain types, design tokens) and authenticates with Auth0 using the native PKCE flow. The API
therefore validates tokens from two clients: the BFF and the mobile app (ADR-014).

## 4. C4 Level 3: API modules (bounded contexts)

| Module | Responsibility | DDD depth | Key aggregates |
|---|---|---|---|
| **Identity & Access** | User profile, preferences, roles, consent, data-subject requests (identity itself lives in the IdP) | Light | UserProfile, RoleAssignment, Consent |
| **Content** | Content items, locale variants, revisions, workflow, taxonomy, media metadata | **Rich** | ContentItem (root) → LocaleVariant → Revision; Taxonomy |
| **Academy** | Paths, course structure snapshots, enrollment, progress, quizzes, completion, certificates | **Rich** | Enrollment, QuizAttempt, Certificate |
| **Labs** | Lab definitions (from Content), lab sessions, checkpoints, validation, runners (L0 now; L1/L2 adapters later) | Rich | LabSession, CheckpointResult |
| **Engagement** | XP ledger, levels, badges, streaks, bookmarks, feedback, recommendations | Medium (rules engine) | XpLedger, BadgeAward |
| **Mentor** | L1 rules/messages; L2/L3 conversations, retrieval, prompt templates, quotas, AI telemetry | Medium | Conversation, PromptTemplate, UsageQuota |
| **Search** | Query API over full-text (MVP) / hybrid index (R2) | Light | — (read model) |
| **Platform** | Audit log, feature flags, notifications, settings | Light (CRUD) | AuditEvent |

Boundary rules: a module owns its tables (schema per module, e.g., `content.*`, `academy.*`); no cross-module joins in
write paths; read models may be composed via query services. These rules are enforced by architecture tests (NFR-MNT-02).

**Content → Academy contract:** when a course is published, Academy receives a `CoursePublished` event carrying an
immutable **structure snapshot** (revision IDs). Enrollments bind to that snapshot, so later edits never corrupt a learner's progress.

## 5. Lab execution models (ADR-008)

| Model | How it works | Security | Cost | Infra | Release |
|---|---|---|---|---|---|
| **L0 Guided** | Instructions + checkpoints (quiz, output match, attestation) in the learner's own environment | Minimal surface (no code runs on our side) | ~0 | None | **MVP** |
| **L1 In-browser** | Editor + client-side runtimes: **Pyodide (Python) and DuckDB-WASM (SQL), approved for MVP (D-08a)**; tests run in a Web Worker | Runs in the learner's browser sandbox, on a separate origin (`labs.alquimio.net`) so lab code can't reach session cookies | ~0 server cost; both proposed runtimes are open source | Static assets | **MVP (D-08)** |
| **L2 Ephemeral containers** | Server-side isolated sessions via **Azure Container Apps dynamic sessions** (Hyper-V isolated, pooled) or similar; time-boxed, network-restricted | Untrusted code execution: strong isolation, egress deny-by-default, quotas, abuse monitoring required | Per-session compute; must be quota-gated (registered users only, N/day) | Session pool, image pipeline | R3 |
| **L3 Cloud labs** | (a) Learner's own subscription + read-only validation via a scoped, time-limited delegated grant; or (b) platform-provisioned sandbox subscriptions with Azure Policy + budgets + auto-teardown | (a) consent and least-privilege scope; (b) high blast radius and crypto-mining abuse risk | (a) low; (b) high and unpredictable | Provisioning automation | R3+, separate decision |

## 6. Conceptual data model (detailed model gated to doc 15)

```mermaid
erDiagram
  CONTENT_ITEM ||--|{ LOCALE_VARIANT : "has (es, en)"
  LOCALE_VARIANT ||--|{ REVISION : "versioned by"
  CONTENT_ITEM }o--o{ TAXONOMY_TERM : "tagged"
  CONTENT_ITEM }o--o{ CONTENT_ITEM : "related / prerequisite / contains"
  CONTENT_ITEM }o--|| AUTHOR_PROFILE : "authored by"
  USER_PROFILE ||--o{ ENROLLMENT : "enrolls"
  ENROLLMENT }o--|| COURSE_SNAPSHOT : "binds to"
  ENROLLMENT ||--o{ LESSON_PROGRESS : tracks
  USER_PROFILE ||--o{ QUIZ_ATTEMPT : takes
  USER_PROFILE ||--o{ LAB_SESSION : runs
  LAB_SESSION ||--o{ CHECKPOINT_RESULT : records
  USER_PROFILE ||--o{ XP_ENTRY : earns
  USER_PROFILE ||--o{ BADGE_AWARD : receives
  USER_PROFILE ||--o{ CERTIFICATE : "is issued"
  USER_PROFILE ||--o{ CONVERSATION : "talks to mentor"
  CONTENT_CHUNK }o--|| REVISION : "embedded from (R2)"
```

## 7. API principles (detailed strategy gated to doc 16)

- REST/JSON, resource-oriented, versioned by URL prefix (`/api/v1`), OpenAPI 3.1 generated from code and published; typed TS client generated from OpenAPI (no hand-written DTOs on the frontend).
- RFC 9457 Problem Details for errors; localized `title`/`detail` via `Accept-Language`.
- Cursor pagination; ETags for content reads; idempotency keys on progress/XP writes.
- **BFF pattern:** the browser holds only a secure HttpOnly session cookie issued by the Next.js server; tokens never reach browser JS (NFR-AUTH-04).
- Mentor streaming over Server-Sent Events.
- Rate limiting (ASP.NET Core rate limiter) per user and per IP; stricter on mentor and auth-adjacent endpoints.

## 8. Deployment outline (detailed strategy gated to doc 17)

- **Region:** East US (Q-05, D-11). Single region for MVP; DR approach in ADR-020.
- **Environments:** `dev` (scale-to-zero, free/serverless SQL tiers), `staging` (prod-like, scaled down), `prod`.
- **Compute:** Azure Container Apps for `web`, `api`, `worker` (ADR-009), consumption plan with min replicas 0 in dev and 1 in prod.
- **IaC:** Bicep modules + Azure Developer CLI (`azd`) (ADR-010).
- **CI/CD:** GitHub Actions with OIDC workload identity federation to Azure (no stored cloud credentials); build → test → security scans → deploy to staging → smoke/E2E → manual approval → prod (revision-based blue/green on Container Apps).
- **Identity between services:** user-assigned Managed Identities; Key Vault references; SQL with Entra-only auth.

## 9. Cross-cutting concerns

| Concern | Approach |
|---|---|
| i18n (frontend) | `next-intl` (or equivalent) with ICU messages; locale in route; resource parity check in CI |
| i18n (backend) | `IStringLocalizer` + resource files for emails/problem details; content localization is data, not resources |
| Observability | OpenTelemetry SDKs in .NET and Next.js → Azure Monitor; GenAI semantic conventions for AI spans |
| Caching | ISR/edge caching for published content; output caching in API for catalog reads; cache-busting on publish events |
| Feature flags | Azure App Configuration feature management (or in-DB flags in MVP) |
| Background jobs | Worker with outbox; no external queue in MVP (ADR-001); Azure Service Bus if/when modules are extracted |
| Certificates | PDF generation in worker; public verification page; certificate ID signed (HMAC/Key Vault key) |
