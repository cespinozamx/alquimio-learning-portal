# SP-1 — Auth0 plan verification (Phase 1)

> Spike from `docs/discovery/21_PROJECT_BACKLOG.md` · Gates ST-1.14 · Feeds ADR-005, ADR-015, doc 23 · Date: 2026-11-27
> **Method:** desk research on Auth0's official pricing and documentation pages (no account or tenant created).
> Sources: https://auth0.com/pricing, and Auth0 docs on GitHub/Google social connections, custom domains, MFA, MFA factors and attack protection.
> **Limit of this method:** the pricing page is a summary, so the live Auth0 dashboard must be checked before purchase. Items marked *Unconfirmed* need a test tenant.

## Findings

| # | Question | Free plan | Minimum plan that covers it | Evidence (quoted) |
|---|---|---|---|---|
| 1 | Covers 500 MAU (Q-05)? | **Yes** | Free | "Up to 25,000 monthly active users" |
| 2 | GitHub, Google, Microsoft social login (Q-09)? | **GitHub/Google: yes** ("Social Connections: Unlimited**", "subject to system limitations"). Microsoft: *Unconfirmed* (page not read) | Free | Pricing table |
| 3 | Custom domain `login.alquimio.net`? | **Yes, 1 domain**, requires a credit card on file | Free | "Custom Domains* \| 1", "Custom domains require credit card verification" |
| 4 | **MFA for staff roles (NFR-AUTH-02)?** | **No:** "Pro MFA Factors \| Not available", "Enterprise MFA Factors \| Not available" | **Essentials** (Pro MFA factors included). Per-factor mapping *Unconfirmed* | Pricing table; MFA docs: "factors are subject to plan availability" |
| 4b | MFA only for some users (staff) | Possible via Auth0 Actions (Free includes 5 Actions), but Free has no factors to enforce | Essentials | MFA docs: "You can require MFA only in specific circumstances" |
| 5 | `amr` claim contains `mfa` (ADR-015)? | *Unconfirmed* | — | Not stated on the pages read: verify on a test tenant |
| 6 | Attack protection | Brute-force protection: **included**. Suspicious IP throttling: **included**. Breached password detection: **not on Free** (Professional). **Bot detection: Enterprise add-on only** | Bot detection: Enterprise | Pricing table |
| 7 | es-419 / en login pages | *Unconfirmed* ("Configurable Login Experience: Included"; languages not listed) | — | Verify in the Universal Login localization docs or a test tenant |
| 8 | **Tenants for dev, staging, prod (doc 17)?** | **No:** Free includes **1** tenant | **Essentials (3 tenants)** | "Number of Tenants Included \| 1 \| 3 \| 12 \| Unlimited" |
| — | Other Free limits | 1-day log retention; 3 admins; community support only | — | Pricing table |
| — | Price | Essentials B2C at 500 MAU: **≈ USD 35/month** (Professional from ≈ USD 240/month) | — | Pricing page |

## Conclusions

1. **Auth0 remains viable (ADR-005 stands)**: MAU, GitHub/Google social login and a custom domain fit the Free plan.
2. **The Free plan does not meet two approved requirements:** staff MFA (NFR-AUTH-02, ADR-015) and three environments (doc 17).
   **Essentials (≈ USD 35/month)** covers both and keeps the total inside the USD 500 warning level (doc 23 MVP estimate ≈ USD 155–410 + 35).
3. **Bot protection for sign-up (FR-PLT-10, T-09) cannot come from Auth0** below Enterprise. Alternatives:
   (a) a free CAPTCHA service on the sign-up path (for example Cloudflare Turnstile): a new external service, needs approval;
   (b) Azure Front Door WAF bot protection: requires the Premium tier (much higher cost than Standard);
   (c) MVP with rate limiting + Auth0 brute-force/IP throttling only, accepting residual risk until R2.
4. **Three items need a test tenant** (Microsoft social login, `amr` claim, es-419 localization). They are verified at ST-1.14 once the tenant exists.

## Decisions requested (recorded in doc 25)

- **D-17:** Auth0 plan → recommended **Essentials** (≈ USD 35/month) for staff MFA and 3 tenants.
- **D-18:** Sign-up bot protection → recommended **(a) a free CAPTCHA service**, requested as a dependency when ST-1.23 starts. Alternative (c) is acceptable for the MVP if you prefer no new vendor.

## Impact on documents (applied only after D-17/D-18 are decided)

- ADR-005: add the plan tier. Doc 23: add the Auth0 line (≈ USD 35/month). Doc 12 T-09: bot-control source. Backlog ST-1.14 / ST-1.23 acceptance criteria.
