# Alquimio.BuildingBlocks — shared primitives

**Purpose:** the small set of cross-cutting abstractions that more than one module needs (rule 3 in `CLAUDE.md`: shared code lives here
only when two modules need it). It must **not** reference any module or infrastructure library.

**Current state (2026-11-28):** `Identifiers` and `Messaging` are implemented and tested (`tests/Alquimio.BuildingBlocks.Tests`).

## Public contracts

| Type | Purpose |
|---|---|
| `Identifiers.IIdGenerator` | `Guid NewId()`: application-generated entity keys (doc 15 §1) |
| `Identifiers.SqlServerOrderedIdGenerator` | Keys that SQL Server sorts by creation millisecond (D-20; replaced the UUIDv7 generator, A-28), from an injected `TimeProvider` (the built-in .NET clock abstraction is used instead of a custom `IClock`) |
| `Diagnostics.HealthCheckTags` | `ready` / `sql` tags shared by the host and the modules' health checks |
| `Messaging.IDomainEvent` | Event record with a stable `static EventType` (`{module}.{entity}.{past-verb}`); opaque IDs only (ADR-019) |
| `Messaging.IMessageHandler`, `MessageHandler<TEvent>`, `MessageEnvelope` | Subscriber with a stable `Name`; at-least-once delivery, so handlers are idempotent (ADR-016, ST-1.13) |
| `Messaging.IEventBus`, `MessageHandlerFailedException` | Delivery abstraction (ADR-016 escape hatch); in-process implementation in the Platform module |
| `Messaging.EventJson` | The one JSON format of stored events (camelCase) |

**Data owned:** none.

**Planned contents (test-first):**

| Type | Story | Reference |
|---|---|---|
| Result / error types mapped to Problem Details | ST-1.09 | doc 16 §3 |
| ~~Domain event base + `IEventBus` abstraction~~ Done (`Messaging`) | ST-1.13 | ADR-016 |
| ~~Outbox message contract~~ Done in `Alquimio.BuildingBlocks.Persistence.Outbox` | ST-1.11, ST-1.13 | ADR-016, doc 15 |
| ~~UUIDv7 ID generator, `IClock` (UTC)~~ Done in ST-1.02 as `IIdGenerator` + `TimeProvider`. SQL Server key ordering to confirm in ST-1.11 (D-20) | ST-1.11 | doc 15 §1 |
| ~~Audit event contract~~ Done in `Alquimio.BuildingBlocks.Persistence.Auditing` | ST-1.12 | ADR-019 |
