using AuditStream.Domain.Entities;
using AuditStream.Domain.Validation;
using FluentAssertions;

namespace AuditStream.Domain.Tests.Validation;

public sealed class RecordValidatorTests
{
    [Fact]
    public void Should_AggregateAnomaliesFromAllRules_When_RecordViolatesMultipleRules()
    {
        var validator = new RecordValidator(
        [
            new RequiredFieldsRule(["Id", "Nom"]),
            new EmailFormatRule(),
            new CsvInjectionRule()
        ]);

        var record = new DataRecord(12, new Dictionary<string, string>
        {
            ["Id"] = "",
            ["Nom"] = "=malicious()",
            ["Email"] = "invalid-email"
        });

        var anomalies = validator.Validate(record);

        anomalies.Should().HaveCount(3);
        anomalies.Select(a => a.RuleName).Should().BeEquivalentTo(
            ["RequiredFields", "EmailFormat", "CsvInjection"]);
    }

    [Fact]
    public void Should_ReturnEmptyList_When_RecordSatisfiesAllRules()
    {
        var validator = new RecordValidator(
        [
            new RequiredFieldsRule(["Id", "Nom"]),
        new EmailFormatRule(),
        new CsvInjectionRule()
        ]);

        var record = new DataRecord(1, new Dictionary<string, string>
        {
            ["Id"] = "42",
            ["Nom"] = "Martin",
            ["Email"] = "martin@entreprise.fr"
        });

        var anomalies = validator.Validate(record);

        anomalies.Should().BeEmpty();
    }
}