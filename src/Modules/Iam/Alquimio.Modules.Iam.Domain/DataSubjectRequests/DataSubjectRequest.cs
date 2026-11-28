namespace Alquimio.Modules.Iam.Domain.DataSubjectRequests;

public enum DataSubjectRequestType
{
    Export,
    Delete,
}

public enum DataSubjectRequestStatus
{
    Submitted,
    InProgress,
    Completed,
    Rejected,
}

/// <summary>A data-subject request handled manually by a PlatformAdmin (FR-IAM-04, Q-16). Workflow arrives in ST-1.20.</summary>
public sealed class DataSubjectRequest
{
    public const int NotesMaxLength = 1000;

    private DataSubjectRequest()
    {
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public DataSubjectRequestType RequestType { get; private set; }

    public DataSubjectRequestStatus Status { get; private set; }

    public DateTimeOffset RequestedAt { get; private set; }

    public Guid? HandledBy { get; private set; }

    public DateTimeOffset? CompletedAt { get; private set; }

    /// <summary>Handling notes; never personal data (ADR-019).</summary>
    public string? Notes { get; private set; }

    public static DataSubjectRequest Submit(Guid id, Guid userId, DataSubjectRequestType type, DateTimeOffset now) =>
        new() { Id = id, UserId = userId, RequestType = type, Status = DataSubjectRequestStatus.Submitted, RequestedAt = now };
}
