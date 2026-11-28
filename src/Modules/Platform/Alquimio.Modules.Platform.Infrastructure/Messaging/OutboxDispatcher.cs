using Alquimio.BuildingBlocks.Messaging;
using Alquimio.BuildingBlocks.Persistence.Outbox;
using Alquimio.Modules.Platform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Alquimio.Modules.Platform.Infrastructure.Messaging;

/// <summary>Batch size and lease of one dispatch round (ADR-016).</summary>
public sealed class OutboxDispatcherOptions
{
    public int BatchSize { get; init; } = 20;

    /// <summary>How long a claimed message stays reserved; longer than a whole batch of handlers should run.</summary>
    public TimeSpan Lease { get; init; } = TimeSpan.FromMinutes(5);
}

/// <summary>
/// One dispatch round (ST-1.13, ADR-016): claims due messages, hands each to the <see cref="IEventBus"/>, then marks it
/// processed or records the failure (back-off, dead-letter after 10 attempts with an alert signal).
/// <para>
/// Fencing: <c>NextAttemptAt</c> holds the lease and is a concurrency token, so the outcome is written only while the
/// lease is still this dispatcher's. A message whose lease ran out before its turn is skipped. Logs carry opaque ids, the
/// event type, the handler name and the exception type only (ADR-019).
/// </para>
/// </summary>
public sealed partial class OutboxDispatcher(
    PlatformDbContext context,
    IEventBus eventBus,
    TimeProvider timeProvider,
    ILogger<OutboxDispatcher> logger,
    OutboxDispatcherOptions options)
{
    /// <returns>How many messages were claimed; 0 means nothing was due.</returns>
    public async Task<int> DispatchDueAsync(CancellationToken cancellationToken)
    {
        var ids = await OutboxClaims.ClaimDueAsync(
            context, timeProvider.GetUtcNow(), options.Lease, options.BatchSize, cancellationToken);

        foreach (var id in ids)
        {
            // One message at a time with a clean tracker: nothing from the previous message is saved with this one.
            context.ChangeTracker.Clear();
            var message = await context.OutboxMessages.SingleOrDefaultAsync(m => m.Id == id, cancellationToken);
            if (message is null || message.ProcessedAt is not null || message.DeadLettered)
            {
                continue;
            }

            if (timeProvider.GetUtcNow() >= message.NextAttemptAt)
            {
                LogLeaseLost(message.Id, message.Type);
                continue;
            }

            await DispatchAsync(message, cancellationToken);
        }

        context.ChangeTracker.Clear();
        return ids.Count;
    }

    private async Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await DispatchToBusAsync(message, cancellationToken);
            // The outcome is written even during shutdown, so finished work is not repeated.
            await context.SaveChangesAsync(CancellationToken.None);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another dispatcher claimed it after our lease ended; its outcome wins.
            LogLeaseLost(message.Id, message.Type);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
#pragma warning disable CA1031 // An infrastructure failure on one message must not stop the round; the lease returns it.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            LogInfrastructureFailure(message.Id, message.Type, exception.GetType().FullName ?? nameof(Exception));
        }
    }

    private async Task DispatchToBusAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        try
        {
            await eventBus.DispatchAsync(
                new MessageEnvelope(message.Id, message.Type, message.PayloadJson, message.OccurredAt), cancellationToken);
            message.MarkProcessed(timeProvider.GetUtcNow());
        }
        catch (MessageHandlerFailedException failure)
        {
            // Never the exception message: it may hold personal data (ADR-019).
            var exceptionType = failure.InnerException?.GetType().FullName ?? nameof(Exception);
            if (message.RecordFailure($"{failure.HandlerName}: {exceptionType}", timeProvider.GetUtcNow()))
            {
                LogDeadLettered(message.Id, message.Type, message.Attempts, failure.HandlerName, exceptionType);
                OutboxMetrics.RecordDeadLettered(message.Type);
            }
            else
            {
                LogRetryScheduled(message.Id, message.Type, message.Attempts, failure.HandlerName, exceptionType, message.NextAttemptAt);
            }
        }
    }

    [LoggerMessage(EventId = 1301, Level = LogLevel.Warning,
        Message = "Outbox message {MessageId} ({EventType}) failed attempt {Attempts} in handler {Handler} ({ExceptionType}); next attempt at {NextAttemptAt}")]
    private partial void LogRetryScheduled(
        Guid messageId, string eventType, int attempts, string handler, string exceptionType, DateTimeOffset nextAttemptAt);

    [LoggerMessage(EventId = 1302, Level = LogLevel.Error,
        Message = "Outbox message {MessageId} ({EventType}) dead-lettered after {Attempts} attempts; last failure in handler {Handler} ({ExceptionType})")]
    private partial void LogDeadLettered(Guid messageId, string eventType, int attempts, string handler, string exceptionType);

    [LoggerMessage(EventId = 1303, Level = LogLevel.Warning,
        Message = "Outbox message {MessageId} ({EventType}) skipped: its lease ended before this dispatcher finished")]
    private partial void LogLeaseLost(Guid messageId, string eventType);

    [LoggerMessage(EventId = 1304, Level = LogLevel.Error,
        Message = "Outbox message {MessageId} ({EventType}) could not be dispatched ({ExceptionType}); it returns when its lease ends")]
    private partial void LogInfrastructureFailure(Guid messageId, string eventType, string exceptionType);
}
