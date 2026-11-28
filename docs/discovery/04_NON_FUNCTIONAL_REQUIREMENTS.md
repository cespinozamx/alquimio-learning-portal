# 04 — Non-Functional Requirements

> Draft v0.1 · Phase 0 · [Index](README.md)
> Each NFR has a **measurable acceptance criterion** and a **verification method**. Targets marked † depend on D-10 (SLA) or Q-05 (traffic).

## Security (SEC)

| ID | Requirement | Acceptance criterion | Verification |
|----|-------------|----------------------|--------------|
| NFR-SEC-01 | OWASP ASVS 4.x Level 2 for the web app and API | 0 open High/Critical findings at release gate | `ecc:security-reviewer` agent per PR + DAST (OWASP ZAP baseline) in CI |
| NFR-SEC-02 | No secrets in code or config | Secret scanning blocks merge; all runtime secrets in Key Vault, accessed via Managed Identity | GitHub secret scanning + push protection; IaC review |
| NFR-SEC-03 | Transport security | TLS 1.2+ only; HSTS; A grade on SSL Labs | Automated check in release pipeline |
| NFR-SEC-04 | Security headers | CSP: **hash-based + `strict-dynamic` on cached (ISR/static) pages, nonce-based only on dynamic routes** (`/me`, `/studio`, `/admin`), because nonces force per-request rendering and would defeat ISR (see ADR-013); X-Content-Type-Options, Referrer-Policy, frame-ancestors; Mozilla Observatory ≥ B+ | CI header test |
| NFR-SEC-05 | Content safety | Authored Markdown is sanitized; only allowlisted components render; no author-supplied script execution | Unit tests with XSS payload corpus |
| NFR-SEC-06 | Dependency hygiene | No known Critical CVEs in shipped dependencies older than 7 days | Dependabot + `dotnet list package --vulnerable` + `npm audit` gate |
| NFR-SEC-07 | AI safety (L2+) | Prompt-injection test suite pass rate ≥ 95 %; mentor never reveals system prompt or other users' data | AI eval suite in CI (doc 13 §8) |
| NFR-SEC-08 | Agent tooling hygiene | ECC `/security-scan` (AgentShield) clean on the repo's Claude/agent config | Run each phase gate |

## Authentication & Authorization (AUTH)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-AUTH-01 | Standards-based identity (OIDC/OAuth 2.1, PKCE) through a managed identity provider | No passwords stored by the application |
| NFR-AUTH-02 | MFA available to all users; **mandatory** for Author, Reviewer, Content Admin, Platform Admin | Policy enforced at IdP; verified by test accounts |
| NFR-AUTH-03 | Authorization enforced server-side on every API call (policy-based; resource ownership checks) | Automated authorization matrix tests: every endpoint × every role |
| NFR-AUTH-04 | Session security | Access tokens ≤ 60 min; refresh rotation; secure, HttpOnly, SameSite cookies (BFF pattern) |

## Performance (PERF)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-PERF-01 | Core Web Vitals on public pages (p75, mobile) | LCP ≤ 2.5 s, INP ≤ 200 ms, CLS ≤ 0.1 |
| NFR-PERF-02 | API latency (excluding AI) | p95 ≤ 300 ms, p99 ≤ 800 ms at target load † |
| NFR-PERF-03 | Search latency | p95 ≤ 500 ms |
| NFR-PERF-04 | Mentor L2/L3 responsiveness | Time-to-first-token p95 ≤ 3 s (streaming); full answer p95 ≤ 20 s |
| NFR-PERF-05 | JS budget | Initial JS for content pages ≤ 170 KB gzipped |

## Scalability & Availability (SCAL / AVAIL)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-SCAL-01 | Horizontal scale of stateless tiers | Baseline 500 users (Q-05, A-04). Load test sustains 10× expected peak (proposed 100 concurrent users) with NFR-PERF-02 met |
| NFR-SCAL-02 | Scale to zero / low idle cost in non-prod | Non-prod monthly cost ≤ budget in doc 23 |
| NFR-AVAIL-01 | Monthly availability for public content | ≥ 99.5 % for MVP (≥ 99.9 % from R3), **approved D-10**; single region East US; best-effort on-call by the owner (Q-14) |
| NFR-AVAIL-02 | Graceful degradation | If the AI provider is down, the mentor falls back to L1 behaviour; content remains readable if the API is degraded (static/ISR pages) |

## Observability (OBS)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-OBS-01 | Distributed tracing, metrics and structured logs via OpenTelemetry | 100 % of API requests carry a trace ID propagated from the frontend |
| NFR-OBS-02 | Alerting | Alerts on availability, p95 latency, error rate > 1 %, AI spend > daily budget; routed to on-call channel |
| NFR-OBS-03 | AI observability | Per-request: model, tokens in/out/cached, latency, cost, retrieval sources, feedback score, all queryable |
| NFR-OBS-04 | No PII in logs | Log scrubbing tests; email/IP hashed or omitted |

## Accessibility (A11Y)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-A11Y-01 | WCAG 2.2 Level AA | 0 axe-core violations (serious/critical) in CI on all page templates; manual audit with screen readers (NVDA, VoiceOver) before each release |
| NFR-A11Y-02 | Keyboard operability | All flows completable by keyboard; visible focus indicators in both themes |
| NFR-A11Y-03 | Reduced motion | `prefers-reduced-motion` disables avatar animation and non-essential transitions |
| NFR-A11Y-04 | Contrast | Text ≥ 4.5:1, large text/UI ≥ 3:1 in both themes (checked on design tokens) |
| NFR-A11Y-05 | Media | Captions for all video (both locales); transcripts for lessons with video |

## Internationalization (I18N)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-I18N-01 | No hard-coded UI strings | Lint rule fails build on literal strings in JSX; resource parity check (ES keys = EN keys) in CI (`ecc:i18n-sync` skill) |
| NFR-I18N-02 | Locale-aware formatting | Dates, numbers, durations via `Intl` / .NET `CultureInfo` |
| NFR-I18N-03 | Content fallback | If a locale variant is missing, show the other locale with a clear notice and `hreflang` correct; never mix languages silently within one page |
| NFR-I18N-04 | Extensibility | Adding a third locale requires no schema change (verified by test with a pseudo-locale) |
| NFR-I18N-05 | Pseudo-localization | Pseudo-locale build in CI catches truncation (+40 % text expansion) |

## Data Protection, Backup & Recovery (DATA / BCK)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-DATA-01 | Encryption at rest and in transit | Platform-managed keys for MVP; CMK optional later |
| NFR-DATA-02 | Data minimization and retention | Documented retention per data class; mentor conversations retained ≤ 90 days by default † |
| NFR-DATA-03 | Data subject rights | Export within 30 days, deletion within 30 days (automated) |
| NFR-BCK-01 | Database backup | Point-in-time restore ≥ 7 days (MVP), ≥ 35 days (R3); **RPO ≤ 15 min, RTO ≤ 4 h** † for in-region data errors; **full regional outage: RPO ≈ 1 h via geo-restore, RTO ≤ 4 h (D-14 = option a, ADR-020)** |
| NFR-BCK-02 | Object storage | Soft delete + versioning enabled; 30-day retention |
| NFR-BCK-03 | Restore tested | Quarterly restore drill documented |

## Content Versioning & Auditability (VER / AUD)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-VER-01 | Immutable content revisions | Every published version reproducible by revision ID |
| NFR-AUD-01 | Audit log | Role changes, workflow transitions, publications, admin actions, data exports recorded with actor, timestamp, before/after; append-only; retained ≥ 1 year |

## Cost (COST)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-COST-01 | Budget guardrails | **Monthly ceiling USD 500–1,000 (Q-12):** Azure Budget alerts at $250, $500 (warning) and $1,000 (ceiling); AI spend hard cap per day with automatic fallback to L1 |
| NFR-COST-02 | Cost attribution | All resources tagged (env, module, owner); monthly cost report |

## Maintainability (MNT)

| ID | Requirement | Acceptance criterion |
|----|-------------|----------------------|
| NFR-MNT-01 | Test coverage | ≥ 80 % line coverage on domain/application layers (ECC rule `common/testing.md`); critical journeys covered by E2E |
| NFR-MNT-02 | Architecture conformance | Module boundary tests (e.g., NetArchTest) fail build on illegal references |
| NFR-MNT-03 | Documentation | ADR for every significant decision; docs updated per milestone (`/update-docs`) |
