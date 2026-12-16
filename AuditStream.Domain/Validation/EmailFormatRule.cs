using System.Text.RegularExpressions;
using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Validation;

public sealed partial class EmailFormatRule : IValidationRule
{
    private readonly string _emailFieldName;

    public string Name => "EmailFormat";

    public EmailFormatRule(string emailFieldName = "Email")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(emailFieldName);
        _emailFieldName = emailFieldName;
    }

    public IEnumerable<Anomaly> Validate(DataRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        if (!record.Fields.TryGetValue(_emailFieldName, out var rawValue) || string.IsNullOrWhiteSpace(rawValue))
            yield break;

        if (!EmailRegex().IsMatch(rawValue))
        {
            yield return new Anomaly(
                record.LineNumber,
                Name,
                _emailFieldName,
                rawValue,
                $"Field '{_emailFieldName}' contains an invalid email address.");
        }
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex EmailRegex();
}