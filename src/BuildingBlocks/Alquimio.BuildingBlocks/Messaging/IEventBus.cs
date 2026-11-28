namespace Alquimio.BuildingBlocks.Messaging;

/// <summary>
/// Delivers a stored event to its subscribers (ADR-016 escape hatch): in process today, replaceable by Wolverine or Azure
/// Service Bus if modules are extracted.
/// </summary>
public interface IEventBus
{
    /// <exception cref="MessageHandlerFailedException">A subscriber failed; the message is retried later.</exception>
    Task DispatchAsync(MessageEnvelope envelope, CancellationToken cancellationToken);
}

/// <summary>A subscriber failed. Carries the handler name and the original exception for the retry record.</summary>
public sealed class MessageHandlerFailedException : Exception
{
    public MessageHandlerFailedException()
    {
        HandlerName = string.Empty;
    }

    public MessageHandlerFailedException(string message)
        : base(message)
    {
        HandlerName = string.Empty;
    }

    public MessageHandlerFailedException(string message, Exception innerException)
        : base(message, innerException)
    {
        HandlerName = string.Empty;
    }

    public MessageHandlerFailedException(string handlerName, Guid messageId, Exception innerException)
        : base($"Handler {handlerName} failed for message {messageId}.", innerException)
    {
        HandlerName = handlerName;
    }

    public string HandlerName { get; }
}
