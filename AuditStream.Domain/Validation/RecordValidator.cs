using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Validation;

public sealed class RecordValidator
{
    private readonly IReadOnlyList<IValidationRule> _rules;

    public RecordValidator(IEnumerable<IValidationRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules.ToList();
    }

    public IReadOnlyList<Anomaly> Validate(DataRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        var anomalies = new List<Anomaly>();

        foreach (var rule in _rules)
        {
            anomalies.AddRange(rule.Validate(record));
        }

        return anomalies;
    }
}