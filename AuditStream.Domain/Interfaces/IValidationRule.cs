using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Interfaces;

public interface IValidationRule
{
    string Name { get; }
    IEnumerable<Anomaly> Validate(DataRecord record);
}
