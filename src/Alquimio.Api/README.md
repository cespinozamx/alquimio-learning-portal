# Alquimio.Api — Platform API host

**Purpose:** single deployable host of the modular monolith (ADR-001). It composes the modules (`src/Modules/*`), shared
cross-cutting concerns (`src/BuildingBlocks`) and the HTTP pipeline. It contains **no business logic**.

**Current state (2026-11-27):** an empty host that builds with warnings-as-errors. `public partial class Program` is exposed for
integration tests (`WebApplicationFactory`).

**Planned (test-first, after dependency approval R-1/R-2):**

| Concern | Story | Reference |
|---|---|---|
| Module registration, endpoint groups per module | ST-1.09 | ADR-001, doc 16 §1 |
| RFC 9457 Problem Details, localized (es-419/en) | ST-1.09 | doc 16 §2–3 |
| OpenAPI 3.1 document + generated TS client | ST-1.09 | doc 16 §1 |
| Health checks `/health/live`, `/health/ready` | ST-1.09 | doc 16 §4 |
| Rate limiting | ST-1.09 | doc 16 §2, T-09 |
| JWT validation (Auth0) and authorization policies | ST-1.16, ST-1.17 | ADR-014, ADR-015 |
| OpenTelemetry with PII redaction | ST-1.27 | NFR-OBS-01/04 |

**Ingress:** internal to the Container Apps environment in the MVP; only the web BFF calls it (ADR-014).
