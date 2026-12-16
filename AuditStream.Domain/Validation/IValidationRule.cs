using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Validation;

public interface IValidationRule
{
    string Name { get; }
    IEnumerable<Anomaly> Validate(DataRecord record);
}
