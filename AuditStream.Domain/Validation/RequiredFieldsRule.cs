using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Validation;

public sealed class RequiredFieldsRule : IValidationRule
{
    private readonly IReadOnlyList<string> _requiredFields;

    public string Name => "RequiredFields";

    public RequiredFieldsRule(IEnumerable<string> requiredFields)
    {
        ArgumentNullException.ThrowIfNull(requiredFields);

        var fields = requiredFields
            .Where(f => !string.IsNullOrWhiteSpace(f))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (fields.Count == 0)
            throw new ArgumentException("At least one required field must be specified.", nameof(requiredFields));

        _requiredFields = fields;
    }

    public IEnumerable<Anomaly> Validate(DataRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        foreach (var fieldName in _requiredFields)
        {
            if (!record.Fields.TryGetValue(fieldName, out var value) || string.IsNullOrWhiteSpace(value))
            {
                yield return new Anomaly(
                    record.LineNumber,
                    Name,
                    fieldName,
                    value,
                    $"Required field '{fieldName}' is missing or empty.");
            }
        }
    }
}