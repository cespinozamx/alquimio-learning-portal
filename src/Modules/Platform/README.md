# Platform module — audit, outbox and feature flags

**Purpose:** cross-cutting platform data: the append-only audit log (NFR-AUD-01), the outbox for domain events (ADR-016) and
feature flags.

| Project | Contents |
|---|---|
| `Alquimio.Modules.Platform.Domain` | `AuditEvent` (opaque IDs only, ADR-019), `FeatureFlag` |
| `Alquimio.Modules.Platform.Infrastructure` | `PlatformDbContext` (schema `platform`) and migrations, including the outbox tables |
| `Alquimio.Modules.Platform.Endpoints` | `PlatformModule` (composition root). The audit viewer arrives with ST-1.12 |

## Public contracts

None yet. The outbox entities (`OutboxMessage`, `ProcessedMessage`) live in `Alquimio.BuildingBlocks.Persistence.Outbox`, so any
module context can write events in its own transaction (ST-1.13); this module owns their migrations.

## Data owned (schema `platform`, doc 15)

| Table | Notes |
|---|---|
| `AuditEvent` | `bigint identity`; INDEX (`TargetType`,`TargetId`,`OccurredAt`) and (`ActorId`,`OccurredAt`); JSON columns with ISJSON. INSERT/SELECT-only grant in ST-1.12 |
| `OutboxMessage` | Filtered INDEX (`NextAttemptAt`) WHERE `ProcessedAt IS NULL AND DeadLettered = 0` |
| `ProcessedMessage` | PK (`MessageId`,`Handler`): idempotent handlers |
| `FeatureFlag` | PK `FlagKey`; optional `RulesJson` |

## Migrations

Same commands as the Iam module (`src/Modules/Iam/README.md`), with `--project src/Modules/Platform/Alquimio.Modules.Platform.Infrastructure`.
History table: `platform.__EFMigrationsHistory`.

**Stories:** ST-1.11 (persistence). Next: ST-1.12 (audit), ST-1.13 (outbox dispatcher).
