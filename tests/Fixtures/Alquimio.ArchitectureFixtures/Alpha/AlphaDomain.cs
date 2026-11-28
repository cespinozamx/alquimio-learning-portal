// ST-1.10 fixture: Alpha module Domain types (other modules must not depend on them).
namespace Alquimio.Modules.Alpha.Domain;

public sealed class AlphaItem
{
    public Guid Id { get; init; }
}

public abstract class AlphaBase;

[AttributeUsage(AttributeTargets.Class)]
public sealed class AlphaMarkerAttribute : Attribute;
