namespace Alquimio.BuildingBlocks.Messaging;

/// <summary>
/// A domain event published through the outbox (ADR-016). Events are immutable records in a module's Contracts that hold
/// opaque IDs and codes only, never personal data (ADR-019).
/// </summary>
public interface IDomainEvent
{
    /// <summary>Stable, versionable name stored with the message, <c>{module}.{entity}.{past-verb}</c>, e.g. <c>iam.user.provisioned</c>.</summary>
    static abstract string EventType { get; }
}
