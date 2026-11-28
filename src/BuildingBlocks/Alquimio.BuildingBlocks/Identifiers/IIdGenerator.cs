namespace Alquimio.BuildingBlocks.Identifiers;

/// <summary>
/// Generates entity identifiers in the application, never in the database (doc 15 §1).
/// </summary>
public interface IIdGenerator
{
    /// <summary>Returns a new, unique identifier, ordered by creation millisecond.</summary>
    Guid NewId();
}
