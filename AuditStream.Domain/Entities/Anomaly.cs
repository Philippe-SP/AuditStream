namespace AuditStream.Domain.Entities;

public sealed record Anomaly(
    long LineNumber,
    string RuleName,
    string FieldName,
    string? RawValue,
    string Message
);
