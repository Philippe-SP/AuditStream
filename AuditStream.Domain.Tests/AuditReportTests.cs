using AuditStream.Domain.Entities;
using FluentAssertions;

namespace AuditStream.Domain.Tests;

public sealed class AuditReportTests
{
    [Fact]
    public void Should_Throw_When_SessionIdIsEmpty()
    {
        var act = () => new AuditReport(Guid.Empty);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("sessionId");
    }

    [Fact]
    public void Should_StartCompliantAndEmpty_When_Created()
    {
        var sessionId = Guid.NewGuid();
        var report = new AuditReport(sessionId);

        report.SessionId.Should().Be(sessionId);
        report.TotalRecordsProcessed.Should().Be(0);
        report.AnomalyCount.Should().Be(0);
        report.Anomalies.Should().BeEmpty();
        report.IsCompliant.Should().BeTrue();
    }

    [Fact]
    public void Should_IncrementCounter_When_RecordRegistered()
    {
        var report = new AuditReport(Guid.NewGuid());

        report.RegisterProcessedRecord();
        report.RegisterProcessedRecord();

        report.TotalRecordsProcessed.Should().Be(2);
    }

    [Fact]
    public void Should_BecomeNonCompliant_When_AnomalyAdded()
    {
        var report = new AuditReport(Guid.NewGuid());
        var anomaly = new Anomaly(12, "RequiredFieldRule", "Amount", null, "Amount is required.");

        report.AddAnomaly(anomaly);

        report.AnomalyCount.Should().Be(1);
        report.IsCompliant.Should().BeFalse();
        report.Anomalies.Should().ContainSingle().Which.Should().Be(anomaly);
    }

    [Fact]
    public void Should_Throw_When_AnomalyIsNull()
    {
        var report = new AuditReport(Guid.NewGuid());

        var act = () => report.AddAnomaly(null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Should_Throw_When_DurationIsNegative()
    {
        var report = new AuditReport(Guid.NewGuid());

        var act = () => report.Complete(TimeSpan.FromSeconds(-1));

        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("duration");
    }
}
