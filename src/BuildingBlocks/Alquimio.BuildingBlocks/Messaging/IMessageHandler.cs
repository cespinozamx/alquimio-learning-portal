namespace Alquimio.BuildingBlocks.Messaging;

/// <summary>A stored event as the dispatcher hands it to handlers (ADR-016).</summary>
public sealed record MessageEnvelope(Guid MessageId, string EventType, string PayloadJson, DateTimeOffset OccurredAt);

/// <summary>
/// Reacts to one event type. Delivery is <b>at least once</b>: the dispatcher records each handler's success by
/// <see cref="Name"/>, so a retried message does not run a handler that already succeeded, but a crash between the
/// handler's work and that record can repeat it. Handlers must therefore be idempotent (ADR-016).
/// </summary>
public interface IMessageHandler
{
    /// <summary>Stable handler name, kept when the class is renamed, e.g. <c>search.index-article</c>.</summary>
    string Name { get; }

    /// <summary>The <see cref="IDomainEvent.EventType"/> this handler subscribes to.</summary>
    string EventType { get; }

    Task HandleAsync(MessageEnvelope envelope, CancellationToken cancellationToken);
}
