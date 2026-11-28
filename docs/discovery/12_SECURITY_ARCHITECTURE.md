# 12 — Security Architecture & Threat Model

> Draft v0.1 · Phase 0 close-out · [Index](README.md) · **Scope of this version: Phase 1 (foundations, identity, profile) + the lab sandbox boundary (Phase 5)**.
> Extended per phase (Content/Studio in Phase 3, Mentor AI in Phase 8). Depends on ADR-005, 013, 014, 015, 019 (Proposed).

## 1. Security principles

1. **Default deny.** Every endpoint declares its authorization; anonymous access is explicit (ADR-015).
2. **No secrets in code or in the browser.** Secrets live in Key Vault, accessed via Managed Identity; tokens stay in the BFF (ADR-014).
3. **Least privilege.** Separate managed identities per app, a SQL user with per-schema grants, and the audit table is insert-only.
4. **Minimize PII.** Only email and display name are stored; logs carry opaque IDs only (ADR-019, NFR-OBS-04).
5. **Isolate untrusted code.** Learner code runs only in the browser, on a separate origin (`labs.alquimio.net`).
6. **Continuous verification.** Every PR gets `ecc:security-reviewer`, dependency and secret scanning, and ZAP on staging (doc 18).

## 2. Trust boundaries (Phase 1 + lab sandbox)

```mermaid
flowchart LR
  subgraph Internet
    U[Browser]
  end
  subgraph Edge [Azure Front Door + WAF, prod]
    FD[TLS termination, WAF rules, caching]
  end
  subgraph ACA [Container Apps environment, East US]
    WEB[Web / BFF<br/>Next.js]
    API[Platform API<br/>internal ingress]
    WRK[Worker]
  end
  subgraph Data
    SQL[(Azure SQL<br/>Entra-only auth)]
    KV[(Key Vault)]
    RED[(Redis<br/>sessions + ISR cache)]
    BLOB[(Blob Storage)]
  end
  A0[Auth0<br/>login.alquimio.net]
  LAB[labs.alquimio.net<br/>static sandbox origin]
  U -- HTTPS --> FD --> WEB
  U -- OIDC redirect --> A0
  WEB -- code + PKCE --> A0
  WEB -- Bearer JWT, internal --> API
  API -- managed identity --> SQL
  WEB -- managed identity --> KV
  API -- managed identity --> KV
  WRK -- managed identity --> KV
  WEB -- TLS --> RED
  API -- managed identity --> BLOB
  U -. iframe, postMessage only .-> LAB
```

Boundaries: **B1** Internet → Edge · **B2** Edge → Web/BFF · **B3** BFF → API · **B4** apps → data stores · **B5** app ↔ Auth0 · **B6** main origin ↔ lab sandbox origin.

## 3. Assets

| Asset | Sensitivity | Location |
|---|---|---|
| Learner PII (email, display name) | High | SQL `iam.UserProfile`, Auth0 |
| Session and refresh tokens | Critical | Redis (encrypted), Auth0 |
| Role assignments (staff privileges) | Critical | SQL `iam.RoleAssignment` |
| Audit trail | High (integrity) | SQL `platform.AuditEvent` |
| Consent and age-attestation records | High (legal) | SQL `iam.Consent`, `iam.UserProfile` |
| Secrets (Auth0 client secret, session key, revalidation secret) | Critical | Key Vault |
| Published content and brand | Medium (integrity) | SQL, Blob |

## 4. STRIDE threat model (Phase 1 scope)

| ID | Boundary | Threat (STRIDE) | Control | Verified by |
|----|----------|-----------------|---------|-------------|
| T-01 | B5 | **S**poofing: forged or replayed ID/access tokens | RS256 + JWKS validation, issuer/audience checks, ≤ 60 min expiry, PKCE, `state`/`nonce` | API auth integration tests |
| T-02 | B2 | **S**poofing via session theft (XSS, cookie theft) | HttpOnly + Secure + SameSite=Lax cookie; tokens server-side; strict CSP (ADR-013) | CSP header test, XSS corpus |
| T-03 | B2 | **T**ampering: CSRF on BFF mutations | SameSite + anti-forgery token on POST/PATCH/DELETE | E2E CSRF test |
| T-04 | B3 | **E**levation: missing authorization on an endpoint | Fallback policy, architecture test for undeclared endpoints, authorization matrix | Matrix tests (ADR-015) |
| T-05 | B3 | **E**levation: horizontal access (user A reads user B's data) | `/me` endpoints derive the user from the token, never from a route ID; admin endpoints require PlatformAdmin | Matrix + negative tests |
| T-06 | B3 | **E**levation: role self-assignment or a single rogue admin | Only PlatformAdmin assigns roles; at least 2 PlatformAdmins; every change audited; staff require MFA (`amr`) | Domain tests, audit assertions |
| T-07 | B4 | **T**ampering / **R**epudiation: audit log altered | App SQL user has INSERT/SELECT only on `platform.AuditEvent` | Migration test checks grants |
| T-08 | B4 | **I**nformation disclosure: SQL injection | EF Core parameterized queries; raw SQL banned by analyzer except in reviewed migrations | Analyzer rule + review |
| T-09 | B1 | **D**enial of service / sign-up abuse | Front Door WAF managed rules; ASP.NET Core rate limiter (per IP and per user); Auth0 attack protection on Essentials (brute-force / IP throttling; bot detection is Enterprise-only, SP-1); **Cloudflare Turnstile bot challenge on sign-up (D-18)**; FR-PLT-10 | Load test (Phase 7), config review |
| T-10 | B4 | **I**nformation disclosure: secrets leakage | Key Vault + Managed Identity; GitHub secret scanning + push protection; no secrets in IaC parameters | CI secret scan, IaC review |
| T-11 | all | **I**nformation disclosure: PII in logs and traces | Structured logging with opaque IDs; redaction processor in OpenTelemetry | Log-output unit tests |
| T-12 | B1 | **T**ampering: dependency or supply-chain compromise | Lock files, Dependabot, vulnerable-package gates, GitHub Actions pinned by SHA, OIDC deploy (no stored cloud credentials) | CI gates |
| T-13 | B6 | **E**levation / **I**nfo disclosure: lab code reaches the main origin's cookies or APIs (Phase 5) | Separate origin without cookies; sandboxed iframe (`allow-scripts` only, **no** `allow-same-origin`); `postMessage` with origin check and schema validation; strict CSP on the lab origin; lab code cannot call the API | Sandbox boundary security tests |
| T-14 | B6 | **D**enial of service: lab code freezes the learner's tab | Runtimes in Web Workers with execution time limits and a stop control | Lab E2E |
| T-15 | B2 | **I**nformation disclosure: personalized pages cached publicly | `Cache-Control: private, no-store` on `/me`, `/studio`, `/admin`; Front Door bypasses cache for those paths | Header tests (ADR-013) |
| T-16 | B5 | **R**epudiation: consent or age attestation disputed | Consent rows with policy version and timestamp; audit event per change | Domain tests |

## 5. Identity & access summary

- Customer identity: **Auth0** (ADR-005) with GitHub, Google, Microsoft and email. Staff roles require MFA.
- Workload identity: **Microsoft Entra ID managed identities** for apps → SQL, Key Vault and Storage.
- Human access to Azure: owner + engineers with Entra accounts and MFA, with **no standing Owner role on prod** (just-in-time role activation where the subscription supports it, otherwise least-privilege custom roles).

## 6. Secrets & key management

| Secret | Store | Rotation |
|---|---|---|
| Auth0 client secret (BFF) | Key Vault | 180 days, or on staff change |
| Session encryption key | Key Vault | 90 days (key ring with overlap) |
| Internal revalidation secret | Key Vault | 90 days |
| Certificate-ID signing key (Phase 5) | Key Vault key | Yearly |
| Email (Azure Communication Services) | Managed Identity (no secret) | — |

## 7. Security testing & gates

Defined in doc 18 §5:
- **Per PR:** `ecc:security-reviewer`, dependency and secret scanning, analyzers.
- **Per deploy to staging:** ZAP baseline, header checks.
- **Per release:** full `ecc:security-reviewer` sweep, manual review of the authorization matrix, `/security-scan` on agent config.

## 8. Incident response (MVP, owner as ops lead, Q-14)

1. Alert → owner (email + mobile push from an Azure Monitor action group).
2. Triage with the runbook (doc 17 §8); contain by rolling back the Container Apps revision or disabling a feature flag.
3. If personal data is affected: preserve evidence, notify your lawyer the same day, and notify users as legally required.
4. Post-incident review recorded as an ADR or runbook update within 5 working days.
