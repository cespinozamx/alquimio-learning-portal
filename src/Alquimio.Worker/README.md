# Alquimio.Worker — background worker host

**Purpose:** the "Background Worker" container of doc 10. It dispatches the outbox (ADR-016) to in-process message
handlers; later stories add indexing, certificates and email jobs. It contains **no business logic**: handlers live in the
modules and are registered here explicitly.

| Concern | Where | Behaviour |
|---|---|---|
| Dispatch loop | `OutboxDispatcherService` | One round per DI scope: claim due messages with a 5-minute lease, run their handlers, mark them processed or schedule a retry. Next round at once after a full batch (20), after 5 s while events flow, after 60 s when idle (`PollingSchedule`) |
| Dispatcher | `Alquimio.Modules.Platform.Infrastructure.Messaging` | `OutboxClaims` (`UPDLOCK, READPAST` lease), `InProcessEventBus` (per-handler success in `platform.ProcessedMessage`), `OutboxDispatcher` (back-off, dead-letter) |
| Alert signal | `OutboxMetrics` | Counter `alquimio.outbox.dead_lettered` (meter `Alquimio.Outbox`, tag `event.type`) and an Error log (event id 1302). ST-1.27 exports them and adds the alert rule |
| Health | `WorkerHost` | `/health/live` (process only), `/health/ready` (`sql-platform` check); overall status only |

## Delivery guarantees (ADR-016)

- **Atomic with the change:** a module stages the event with `context.AddOutboxMessage(...)` before its own `SaveChanges`.
- **At least once:** a message is retried until every subscriber has succeeded once. A handler that succeeded is not run
  again on retry, but a crash between a handler's work and its `ProcessedMessage` row, or a handler slower than the lease,
  can repeat it. **Handlers must be idempotent.**
- **Retries:** 5 s, 10 s, 20 s … (at most 1 h) for 10 attempts; then the message is dead-lettered and the alert signal fires.
  `LastError` stores the handler name and exception type only, never the exception message (ADR-019).
- **No subscriber is a failure**, not a silent success: a publisher deployed ahead of its handler is retried and, if the
  handler never arrives, dead-lettered with the alert. Every published event type needs a handler registered here.
- **Fencing:** `NextAttemptAt` holds the lease and is a concurrency token, so a dispatcher whose lease ended cannot overwrite
  the new owner's state, and a message whose lease ended before its turn is skipped. A failed handler's tracked changes in
  the platform context are discarded; bookkeeping writes ignore shutdown so finished work is not repeated.
- **Infrastructure failures** (database errors outside a handler) do not count as attempts; the message returns when its
  lease ends. A failed round is retried after 5 s.
- **Several replicas are safe** (claims never overlap), although prod runs one replica (doc 17).
- **Handler authors:** never put personal data in exception messages; only the exception type is stored and logged, but an
  unhandled crash log would show the message.

## Adding a handler

```csharp
// In the handling module (Infrastructure), subscribed to an event from another module's Contracts:
public sealed class IndexArticle : MessageHandler<ArticlePublished> { public override string Name => "search.index-article"; ... }

// In WorkerHost.Build:
builder.Services.AddMessageHandler<IndexArticle>();
```

The handler `Name` is stored in `platform.ProcessedMessage`: never rename it, or the message runs the handler again.

**Configuration:** `ConnectionStrings:Alquimio` (managed identity in Azure, no secret; doc 12). The worker's identity is a
member of `alquimio_app` only (A-47).

**Stories:** ST-1.13. Tests: `tests/Alquimio.IntegrationTests/OutboxTests.cs`, `WorkerTests.cs`.
