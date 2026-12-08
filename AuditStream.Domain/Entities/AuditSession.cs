using AuditStream.Domain.Enums;

namespace AuditStream.Domain.Entities;

public sealed class AuditSession
{
    public Guid Id { get; }
    public string FilePath { get; }
    public DateTimeOffset StartedAt { get; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public AuditStatus Status { get; private set; }
    public AuditReport Report { get; }
    public string? ErrorMessage { get; private set; }

    public AuditSession(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));

        Id = Guid.NewGuid();
        FilePath = filePath;
        StartedAt = DateTimeOffset.UtcNow;
        Status = AuditStatus.Pending;
        Report = new AuditReport(Id);
    }

    public void Start()
    {
        if (Status != AuditStatus.Pending)
            throw new InvalidOperationException($"Cannot start a session in '{Status}' status.");

        Status = AuditStatus.Running;
    }

    public void Complete()
    {
        if (Status != AuditStatus.Running)
            throw new InvalidOperationException($"Cannot complete a session in '{Status}' status.");

        CompletedAt = DateTimeOffset.UtcNow;
        Status = AuditStatus.Completed;
        Report.Complete(CompletedAt.Value - StartedAt);
    }

    public void Fail(string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(errorMessage))
            throw new ArgumentException("Error message is required when failing a session.", nameof(errorMessage));

        CompletedAt = DateTimeOffset.UtcNow;
        Status = AuditStatus.Failed;
        ErrorMessage = errorMessage;
    }
}
