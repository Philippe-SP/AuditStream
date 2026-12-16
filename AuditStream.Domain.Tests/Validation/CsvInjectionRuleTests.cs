using AuditStream.Domain.Entities;
using AuditStream.Domain.Validation;
using FluentAssertions;

namespace AuditStream.Domain.Tests.Validation;

public sealed class CsvInjectionRuleTests
{
    [Theory]
    [InlineData("=CMD|' /C calc'!A0")]
    [InlineData("+SUM(A1:A10)")]
    [InlineData("-10+20")]
    [InlineData("@SUM(1+1)")]
    [InlineData("   =HYPERLINK(\"http://evil.com\")")]
    public void Should_ReturnAnomaly_When_FieldStartsWithFormulaTrigger(string payload)
    {
        var rule = new CsvInjectionRule();
        var record = new DataRecord(8, new Dictionary<string, string>
        {
            ["Nom"] = "Martin",
            ["Commentaire"] = payload
        });

        var anomalies = rule.Validate(record).ToList();

        anomalies.Should().ContainSingle();
        anomalies[0].LineNumber.Should().Be(8);
        anomalies[0].RuleName.Should().Be("CsvInjection");
        anomalies[0].FieldName.Should().Be("Commentaire");
        anomalies[0].RawValue.Should().Be(payload);
    }


    [Fact]
    public void Should_ReturnNoAnomaly_When_FieldsContainSafeValues()
    {
        var rule = new CsvInjectionRule();
        var record = new DataRecord(9, new Dictionary<string, string>
        {
            ["Nom"] = "Jean-Pierre",
            ["Email"] = "jp@entreprise.fr"
        });

        var anomalies = rule.Validate(record).ToList();

        anomalies.Should().BeEmpty();
    }
}