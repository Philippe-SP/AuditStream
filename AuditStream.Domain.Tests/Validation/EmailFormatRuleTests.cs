using AuditStream.Domain.Entities;
using AuditStream.Domain.Validation;
using FluentAssertions;

namespace AuditStream.Domain.Tests.Validation;

public sealed class EmailFormatRuleTests
{
    [Theory]
    [InlineData("jean.dupont@entreprise.fr")]
    [InlineData("contact+support@domain.co.uk")]
    public void Should_ReturnNoAnomaly_When_EmailFormatIsValid(string email)
    {
        var rule = new EmailFormatRule();
        var record = new DataRecord(3, new Dictionary<string, string> { ["Email"] = email });

        var anomalies = rule.Validate(record).ToList();

        anomalies.Should().BeEmpty();
    }


    [Theory]
    [InlineData("jean.dupont.fr")]
    [InlineData("jean@")]
    [InlineData("@entreprise.fr")]
    [InlineData("jean dupont@entreprise.fr")]
    public void Should_ReturnAnomaly_When_EmailFormatIsInvalid(string invalidEmail)
    {
        var rule = new EmailFormatRule();
        var record = new DataRecord(4, new Dictionary<string, string> { ["Email"] = invalidEmail });

        var anomalies = rule.Validate(record).ToList();

        anomalies.Should().ContainSingle();
        anomalies[0].LineNumber.Should().Be(4);
        anomalies[0].RuleName.Should().Be("EmailFormat");
        anomalies[0].FieldName.Should().Be("Email");
        anomalies[0].RawValue.Should().Be(invalidEmail);
    }


    [Fact]
    public void Should_ReturnNoAnomaly_When_EmailFieldIsMissingOrEmpty()
    {
        var rule = new EmailFormatRule();
        var record = new DataRecord(6, new Dictionary<string, string> { ["Email"] = "" });

        var anomalies = rule.Validate(record).ToList();

        anomalies.Should().BeEmpty();
    }
}