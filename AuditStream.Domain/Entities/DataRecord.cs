namespace AuditStream.Domain.Entities;

public sealed record DataRecord
(
    long LineNumber,
    IReadOnlyDictionary<string, string?> Fields
);

