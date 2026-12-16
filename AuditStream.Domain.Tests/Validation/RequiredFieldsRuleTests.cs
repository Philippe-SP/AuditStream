using AuditStream.Domain.Entities;
using AuditStream.Domain.Validation;
using FluentAssertions;

namespace AuditStream.Domain.Tests.Validation;

public sealed class RequiredFieldsRuleTests
{
    [Fact]
    public void Should_ReturnNoAnomaly_When_AllRequiredFieldsArePresent()
    {
        var rule = new RequiredFieldsRule(["Id", "Nom"]);
        var record = new DataRecord(2, new Dictionary<string, string>
        {
            ["Id"] = "101",
            ["Nom"] = "Durand"
        });

        var anomalies = rule.Validate(record).ToList();

        anomalies.Should().BeEmpty();
    }


    [Fact]
    public void Should_ReturnAnomalyForEachMissingOrBlankField_When_RequiredFieldsAreInvalid()
    {
        var rule = new RequiredFieldsRule(["Id", "Nom", "Service"]);
        var record = new DataRecord(5, new Dictionary<string, string>
        {
            ["Id"] = "101",
            ["Nom"] = "   "
        });

        var anomalies = rule.Validate(record).ToList();

        anomalies.Should().HaveCount(2);
        anomalies.Select(a => a.FieldName).Should().BeEquivalentTo(["Nom", "Service"]);
        anomalies.Should().AllSatisfy(a =>
        {
            a.LineNumber.Should().Be(5);
            a.RuleName.Should().Be("RequiredFields");
        });
    }

    [Fact]
    public void Should_ThrowArgumentException_When_RequiredFieldsListIsEmpty()
    {
        var act = () => new RequiredFieldsRule([]);

        act.Should().Throw<ArgumentException>();
    }
}