# 16 — API Strategy

> Draft v0.1 · Phase 0 close-out · [Index](README.md) · Scope: conventions for all phases + the **Phase 1 endpoint catalog**. Depends on ADR-003, 014, 015.

## 1. Style and clients

- **REST + JSON** over HTTPS, resource-oriented, served by the modular-monolith host as **ASP.NET Core Minimal API endpoint groups, one group per module**.
- **Clients:** the Next.js BFF (MVP) and the React Native / Expo app (R2). Both use the **TypeScript client generated from OpenAPI** in `packages/api-client`; nobody hand-writes DTOs.
- **Contract first in review, code first in build.** OpenAPI 3.1 is generated from code on every build, committed as `openapi/v1.json`, and **diffed in CI** to block unannounced breaking changes.

## 2. Conventions

| Topic | Rule |
|---|---|
| Base path | `/api/v1/...`; health at `/health/live` and `/health/ready` (not versioned) |
| Naming | Plural nouns, kebab-case paths (`/data-requests`), camelCase JSON |
| Current user | `/api/v1/me/...`; the user is derived from the token, never from the path (T-05) |
| IDs | UUIDv7 strings |
| Time | ISO 8601 UTC (`2026-11-27T16:00:00Z`) |
| Locale | `Accept-Language: es-419` or `en` drives localized messages; content locale is an explicit query/path parameter |
| Errors | **RFC 9457 Problem Details**: `type` (stable URI per error code), `title` and `detail` localized, `status`, `traceId`, `errors` for validation |
| Validation | 400 with field-level `errors`; FluentValidation-style validators at the endpoint boundary |
| Auth errors | 401 when unauthenticated, 403 when authenticated but not allowed; no information about whether a resource exists for unauthorized callers (404 for others' resources) |
| Pagination | Cursor-based: `?limit=20&cursor=...` → `{ items, nextCursor }`; max limit 100 |
| Filtering/sorting | Explicit allow-listed query parameters per endpoint |
| Concurrency | `ETag` on mutable resources; `If-Match` required on PUT/PATCH, otherwise 428; mismatch → 412 |
| Idempotency | `Idempotency-Key` header required on POSTs that create side effects (data requests, later progress/XP writes); keys stored 24 h |
| Partial update | `PATCH` with JSON Merge Patch (RFC 7396) |
| Rate limiting | Per user: 120 req/min (general), 10 req/min on sensitive writes; per IP for anonymous: 60 req/min; 429 with `Retry-After` |
| Caching | Public catalog reads cacheable (`Cache-Control: public, max-age=60`); personal data `private, no-store` |
| Versioning | URL major version. Additive changes are non-breaking. A breaking change needs a new major version; the old one stays ≥ 6 months after the R2 mobile app ships (app stores delay updates) |
| Streaming | Server-Sent Events for mentor answers (R2) |
| Observability | W3C `traceparent` accepted and propagated; `traceId` returned in errors |

## 3. Error code catalog (initial; extended 2026-11-28, A-23)

| Code (`type` suffix) | Status | Meaning |
|---|---|---|
| `validation-failed` | 400 | Field errors |
| `age-attestation-required` | 403 | 18+ attestation missing (FR-IAM-08) |
| `consent-required` | 403 | Current terms/privacy version not accepted |
| `mfa-required` | 403 | Staff policy requires MFA (`amr`) |
| `not-found` | 404 | Resource missing or not visible to caller |
| `precondition-failed` | 412 | ETag mismatch |
| `precondition-required` | 428 | `If-Match` missing |
| `rate-limited` | 429 | Too many requests |
| `self-approval-forbidden` | 409 | Separation of duties (Phase 3) |
| `unauthenticated` | 401 | No valid token (A-23) |
| `forbidden` | 403 | Authenticated but not allowed, no specific code (A-23) |
| `method-not-allowed` | 405 | HTTP method not supported (A-23) |
| `conflict` | 409 | Conflicts with the current resource state (A-23) |
| `unsupported-media-type` | 415 | Request content type not supported (A-23) |
| `internal-error` | 500 | Unexpected error; never includes exception details (A-23) |
| `error` | any other | Fallback for statuses without a code (A-23) |

`type` = `https://alquimio.net/problems/{code}` (A-24). Endpoint-specific codes set their own `type`; the host fills the generic ones (decision log §13–14).

## 4. Phase 1 endpoint catalog

| Method & path | Purpose | Policy (ADR-015) | FR |
|---|---|---|---|
| `GET /api/v1/me` | Current profile (JIT-provisioned on first call) | Authenticated | FR-IAM-03 |
| `PATCH /api/v1/me` | Update display name, locale, theme, interests, level, public flag | Authenticated | FR-IAM-02/03 |
| `POST /api/v1/me/age-attestation` | Record 18+ attestation | Authenticated | FR-IAM-08 |
| `GET /api/v1/me/consents` | Current consent state + required policy versions | Authenticated | FR-IAM-06 |
| `POST /api/v1/me/consents` | Grant/withdraw a consent type | Authenticated | FR-IAM-06 |
| `POST /api/v1/me/data-requests` | Request export or deletion (Idempotency-Key) | Authenticated | FR-IAM-04 |
| `GET /api/v1/me/data-requests` | Status of own requests | Authenticated | FR-IAM-04 |
| `GET /api/v1/admin/users?query=&role=&cursor=` | Search users | PlatformAdmin + MFA | FR-IAM-05 |
| `PUT /api/v1/admin/users/{id}/roles/{role}` | Assign role (audited) | PlatformAdmin + MFA | FR-IAM-05 |
| `DELETE /api/v1/admin/users/{id}/roles/{role}` | Revoke role (audited; cannot remove last PlatformAdmin) | PlatformAdmin + MFA | FR-IAM-05 |
| `GET /api/v1/admin/data-requests?status=` | Manual processing queue | PlatformAdmin + MFA | FR-IAM-04 |
| `PATCH /api/v1/admin/data-requests/{id}` | Move request status; completion triggers email | PlatformAdmin + MFA | FR-IAM-04 |
| `GET /api/v1/admin/audit?targetType=&targetId=&actorId=&cursor=` | Audit viewer | PlatformAdmin + MFA | FR-PLT-05 |
| `GET /api/v1/admin/features` / `PUT /api/v1/admin/features/{key}` | Feature flags | PlatformAdmin + MFA | FR-PLT-07 |
| `GET /api/v1/platform/features` | Flags visible to the current caller | Anonymous allowed | FR-PLT-07 |
| `GET /health/live`, `GET /health/ready` | Liveness / readiness (DB, Key Vault) | Anonymous, internal ingress only | NFR-OBS |

**BFF routes (Next.js, not part of the public API):** `/auth/login`, `/auth/callback`, `/auth/logout`, and the internal revalidation endpoint (ADR-013). These are covered by web E2E tests, not the API matrix.

## 5. API governance

- Each new endpoint PR must include: matrix entries (ADR-015), OpenAPI diff, Problem Details cases, localized messages in both locales, and tests.
- Reviewed by `ecc:csharp-reviewer` and `ecc:security-reviewer`. The ECC `api-design` skill provides the checklist.
