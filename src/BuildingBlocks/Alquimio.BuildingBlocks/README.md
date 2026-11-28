# Alquimio.BuildingBlocks — shared primitives

**Purpose:** the small set of cross-cutting abstractions that more than one module needs (rule 3 in `CLAUDE.md`: shared code lives here
only when two modules need it). It must **not** reference any module or infrastructure library.

**Current state (2026-11-27):** an empty class library, which builds.

**Planned contents (test-first):**

| Type | Story | Reference |
|---|---|---|
| Result / error types mapped to Problem Details | ST-1.09 | doc 16 §3 |
| Domain event base + `IEventBus` abstraction | ST-1.13 | ADR-016 |
| Outbox message contract (`platform.OutboxMessage`) | ST-1.13 | ADR-016, doc 15 |
| UUIDv7 ID generator, `IClock` (UTC) | ST-1.11 | doc 15 §1 |
| Audit event contract (opaque IDs only) | ST-1.12 | ADR-019 |
