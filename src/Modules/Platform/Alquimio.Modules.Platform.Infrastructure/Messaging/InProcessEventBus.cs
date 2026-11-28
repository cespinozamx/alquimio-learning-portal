using Alquimio.BuildingBlocks.Messaging;
using Alquimio.BuildingBlocks.Persistence.Outbox;
using Alquimio.Modules.Platform.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Alquimio.Modules.Platform.Infrastructure.Messaging;

/// <summary>
/// Runs a message's subscribers in this process (ADR-016), in handler-name order. Each success is recorded in
/// <c>platform.ProcessedMessage</c> right away, so when the message is retried only the handlers that have not
/// succeeded run again. A failing handler does not stop the others; the first failure is reported after all ran.
/// A message nobody subscribes to is a failure too: it is retried, then dead-lettered with the alert, never dropped.
/// </summary>
public sealed class InProcessEventBus : IEventBus
{
    /// <summary>Handler name recorded in <c>LastError</c> when an event type has no subscriber.</summary>
    public const string NoSubscriber = "no-subscriber";

    private readonly PlatformDbContext _context;
    private readonly TimeProvider _timeProvider;
    private readonly ILookup<string, IMessageHandler> _handlersByType;

    public InProcessEventBus(PlatformDbContext context, IEnumerable<IMessageHandler> handlers, TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(handlers);
        _context = context;
        _timeProvider = timeProvider;

        var all = handlers.ToList();
        var duplicate = all.GroupBy(h => (h.EventType, h.Name)).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidOperationException(
                $"Handler name '{duplicate.Key.Name}' is registered twice for '{duplicate.Key.EventType}'; names must be unique.");
        }

        _handlersByType = all.OrderBy(h => h.Name, StringComparer.Ordinal).ToLookup(h => h.EventType, StringComparer.Ordinal);
    }

    public async Task DispatchAsync(MessageEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);

        var subscribers = _handlersByType[envelope.EventType].ToList();
        if (subscribers.Count == 0)
        {
            // Typically a publisher deployed ahead of the worker that handles it: retry rather than lose the event.
            throw new MessageHandlerFailedException(NoSubscriber, envelope.MessageId, new InvalidOperationException(
                $"No handler is registered for '{envelope.EventType}'."));
        }

        var done = await _context.ProcessedMessages.AsNoTracking()
            .Where(p => p.MessageId == envelope.MessageId)
            .Select(p => p.Handler)
            .ToListAsync(cancellationToken);

        // Every pending subscriber runs even if another fails, so one broken handler does not hold the others back.
        MessageHandlerFailedException? firstFailure = null;
        foreach (var handler in subscribers.Where(h => !done.Contains(h.Name, StringComparer.Ordinal)))
        {
            try
            {
                await RunAsync(handler, envelope, cancellationToken);
            }
            catch (MessageHandlerFailedException failure)
            {
                firstFailure ??= failure;
            }
        }

        if (firstFailure is not null)
        {
            throw firstFailure;
        }
    }

    private async Task RunAsync(IMessageHandler handler, MessageEnvelope envelope, CancellationToken cancellationToken)
    {
        try
        {
            await handler.HandleAsync(envelope, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Shutdown, not a failure: the lease expires and the message is retried without counting an attempt.
            throw;
        }
#pragma warning disable CA1031 // Any handler failure is retried with back-off, whatever its type (ADR-016).
        catch (Exception exception)
#pragma warning restore CA1031
        {
            DiscardHandlerChanges();
            throw new MessageHandlerFailedException(handler.Name, envelope.MessageId, exception);
        }

        await RecordProcessedAsync(handler, envelope);
    }

    /// <summary>
    /// Bookkeeping ignores shutdown: once a handler has succeeded, its record is written, or the handler would run again.
    /// A duplicate key means another dispatcher already recorded it (a lease that expired): that is success too.
    /// Other database errors propagate as infrastructure failures, which do not count as a failed attempt.
    /// </summary>
    private async Task RecordProcessedAsync(IMessageHandler handler, MessageEnvelope envelope)
    {
        var processed = _context.ProcessedMessages.Add(
            ProcessedMessage.Create(envelope.MessageId, handler.Name, _timeProvider.GetUtcNow()));
        try
        {
            await _context.SaveChangesAsync(CancellationToken.None);
        }
        catch (DbUpdateException exception) when (exception.InnerException is SqlException { Number: 2627 or 2601 })
        {
            processed.State = EntityState.Detached;
        }
        catch (DbUpdateException)
        {
            processed.State = EntityState.Detached;
            throw;
        }
    }

    /// <summary>
    /// A failed handler may have left tracked changes in the shared platform context; they must not be committed by the
    /// next save. The outbox messages being dispatched stay tracked.
    /// </summary>
    private void DiscardHandlerChanges()
    {
        foreach (var entry in _context.ChangeTracker.Entries().Where(e => e.Entity is not OutboxMessage).ToList())
        {
            entry.State = EntityState.Detached;
        }
    }
}
