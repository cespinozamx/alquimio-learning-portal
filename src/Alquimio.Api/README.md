# Alquimio.Api — Platform API host

**Purpose:** single deployable host of the modular monolith (ADR-001). It composes the modules (`src/Modules/*`), shared
cross-cutting concerns (`src/BuildingBlocks`) and the HTTP pipeline. It contains **no business logic**.

**Current state (2026-11-28, ST-1.09):** the HTTP pipeline is in place and tested in `tests/Alquimio.Api.Tests`.
No modules are registered yet (they arrive from ST-1.11).

## Pipeline (`Program.cs`)

| Concern | Where | Behaviour |
|---|---|---|
| Localization | `Hosting/LocalizationSetup.cs` | `Accept-Language` selects `es-419` (default) or `en`; other languages fall back to es-419 |
| Problem Details (RFC 9457) | `Hosting/ProblemDetailsSetup.cs`, `Resources/ProblemMessages*.resx` | Stable `type` = `https://alquimio.net/problems/{code}` (doc 16 §3), localized `title`/`detail`, `traceId`; exception messages are never returned |
| Rate limiting | `Hosting/RateLimitingSetup.cs` | Fixed window per `sub` claim (120/min) or per client IP (60/min); policy `sensitive-writes` (10/min); 429 + `Retry-After` + `rate-limited` problem. Limits bind from `RateLimiting:*` |
| OpenAPI 3.1 | `Hosting/EndpointSetup.cs` | `/openapi/v1.json`, no server URLs. Contract snapshot: `packages/api-client/openapi/v1.json` (see `packages/api-client/README.md`) (refresh with `ALQUIMIO_UPDATE_OPENAPI=1 dotnet test --solution Alquimio.slnx`) |
| Health | `Hosting/EndpointSetup.cs`, `Hosting/RequiredSettingsHealthCheck.cs` | `/health/live` (process only), `/health/ready` (checks tagged `ready`: secret-backed settings listed in `Readiness:RequiredSettings` are present, A-21; DB check from ST-1.11). Only the overall status is returned. Not rate limited |
| Modules | `Alquimio.BuildingBlocks.Web` | `AddModules(...)` / `MapModules()` under `/api/v1/{module}` |

## Still planned

| Concern | Story | Reference |
|---|---|---|
| SQL readiness check (`DbContext.CanConnectAsync`) | ST-1.11 | doc 16 §4 |
| JWT validation (Auth0) and authorization policies (default deny) | ST-1.16, ST-1.17 | ADR-014, ADR-015 |
| OpenTelemetry with PII redaction | ST-1.27 | NFR-OBS-01/04 |

**Ingress:** internal to the Container Apps environment in the MVP; only the web BFF calls it (ADR-014).
