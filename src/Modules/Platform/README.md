# Platform module — audit, outbox and feature flags

**Purpose:** cross-cutting platform data: the append-only audit log (NFR-AUD-01), the outbox for domain events (ADR-016) and
feature flags.

| Project | Contents |
|---|---|
| `Alquimio.Modules.Platform.Domain` | `FeatureFlag`. `AuditEvent` is shared in `Alquimio.BuildingBlocks.Persistence.Auditing` (ST-1.12), like the outbox |
| `Alquimio.Modules.Platform.Infrastructure` | `PlatformDbContext` (schema `platform`) and migrations, including the outbox and audit tables and the application-role grants; `Messaging` (outbox dispatcher, ST-1.13) |
| `Alquimio.Modules.Platform.Endpoints` | `PlatformModule` (composition root). The audit viewer (FR-PLT-05) needs the PlatformAdmin + MFA policy (ST-1.17) |

## Public contracts

None yet. The audit entities (`AuditEvent`, `AuditChange`) and the outbox entities (`OutboxMessage`, `ProcessedMessage`) live in
`Alquimio.BuildingBlocks.Persistence` (`Auditing`, `Outbox`), so any module context can write audit rows (ST-1.12) and events (ST-1.13) in its own
transaction; this module owns their migrations.

## Data owned (schema `platform`, doc 15)

| Table | Notes |
|---|---|
| `AuditEvent` | `bigint identity`; INDEX (`TargetType`,`TargetId`,`OccurredAt`) and (`ActorId`,`OccurredAt`); JSON columns with ISJSON. **Append-only** for the application role: INSERT and SELECT only (ST-1.12, T-07) |
| `OutboxMessage` | Filtered INDEX (`NextAttemptAt`) WHERE `ProcessedAt IS NULL AND DeadLettered = 0` |
| `ProcessedMessage` | PK (`MessageId`,`Handler`): idempotent handlers |
| `FeatureFlag` | PK `FlagKey`; optional `RulesJson` |

## Migrations

Same commands as the Iam module (`src/Modules/Iam/README.md`), with `--project src/Modules/Platform/Alquimio.Modules.Platform.Infrastructure`.
History table: `platform.__EFMigrationsHistory`.

## Audit (ST-1.12)

A module audits a change in the **same transaction** as the change: its context maps the table
(`modelBuilder.AddAuditTable(excludeFromMigrations: true)`) and calls `context.AddAuditEvent(new AuditChange(...), now)` before
`SaveChanges`. Action names are `{module}.{entity}.{verb}` (e.g. `iam.role.assigned`); before/after hold opaque IDs and codes only
(ADR-019). The correlation id is the W3C trace id of the request. Admin actions are wired with their stories: role changes
(ST-1.21), data-subject requests (ST-1.20), consent (ST-1.19), feature flags (ST-1.28).

## Messaging (ST-1.13)

`Alquimio.Modules.Platform.Infrastructure.Messaging` holds the outbox dispatcher that the worker host runs
(`src/Alquimio.Worker/README.md`): lease-based claims, the in-process `IEventBus` with per-handler idempotency
(`ProcessedMessage`), back-off and dead-letter with the `alquimio.outbox.dead_lettered` alert signal.

**Stories:** ST-1.11 (persistence), ST-1.12 (audit, grants). ST-1.13 (outbox dispatcher).
