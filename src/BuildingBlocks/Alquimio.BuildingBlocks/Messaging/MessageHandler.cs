namespace Alquimio.BuildingBlocks.Messaging;

/// <summary>Base for a handler of <typeparamref name="TEvent"/>: subscribes to its type and receives it deserialized.</summary>
public abstract class MessageHandler<TEvent> : IMessageHandler
    where TEvent : IDomainEvent
{
    public abstract string Name { get; }

    public string EventType => TEvent.EventType;

    public Task HandleAsync(MessageEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        var domainEvent = EventJson.Deserialize<TEvent>(envelope.PayloadJson)
                          ?? throw new InvalidOperationException($"Message {envelope.MessageId} has no {TEvent.EventType} payload.");
        return HandleAsync(domainEvent, envelope, cancellationToken);
    }

    protected abstract Task HandleAsync(TEvent domainEvent, MessageEnvelope envelope, CancellationToken cancellationToken);
}
