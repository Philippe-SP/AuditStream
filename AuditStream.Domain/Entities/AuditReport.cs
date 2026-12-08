namespace AuditStream.Domain.Entities;

public sealed class AuditReport
{
    private readonly List<Anomaly> _anomalies = [];

    public Guid SessionId { get; }
    public long TotalRecordsProcessed { get; private set; }
    public int AnomalyCount => _anomalies.Count;
    public IReadOnlyList<Anomaly> Anomalies => _anomalies.AsReadOnly();
    public TimeSpan ExecutionDuration { get; private set; }
    public bool IsCompliant => _anomalies.Count == 0;

    public AuditReport(Guid sessionId)
    {
        if (sessionId == Guid.Empty)
            throw new ArgumentException("Session identifier cannot be empty.", nameof(sessionId));

        SessionId = sessionId;
    }

    public void RegisterProcessedRecord() => TotalRecordsProcessed++;

    public void AddAnomaly(Anomaly anomaly)
    {
        ArgumentNullException.ThrowIfNull(anomaly);
        _anomalies.Add(anomaly);
    }

    public void Complete(TimeSpan duration)
    {
        if (duration < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(duration), "Duration cannot be negative.");

        ExecutionDuration = duration;
    }
}
