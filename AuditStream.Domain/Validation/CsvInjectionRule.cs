using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Validation;

public sealed class CsvInjectionRule : IValidationRule
{
    private static readonly char[] DangerousPrefixes = ['=', '+', '-', '@', '\t', '\r'];

    public string Name => "CsvInjection";

    public IEnumerable<Anomaly> Validate(DataRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        foreach (var (fieldName, rawValue) in record.Fields)
        {
            if (string.IsNullOrEmpty(rawValue))
                continue;

            var trimmedStart = rawValue.TrimStart(' ');
            if (trimmedStart.Length > 0 && DangerousPrefixes.Contains(trimmedStart[0]))
            {
                yield return new Anomaly(
                    record.LineNumber,
                    Name,
                    fieldName,
                    rawValue,
                    $"Potential formula injection detected in field '{fieldName}'.");
            }
        }
    }
}