using AuditStream.Domain.Entities;
using AuditStream.Domain.Enums;
using FluentAssertions;

namespace AuditStream.Domain.Tests;

public sealed class AuditSessionTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Should_Throw_When_FilePathIsInvalid(string invalidPath)
    {
        var act = () => new AuditSession(invalidPath);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("filePath");
    }

    [Fact]
    public void Should_StartInPendingStatus_When_Created()
    {
        var session = new AuditSession("data/sample.csv");

        session.Id.Should().NotBeEmpty();
        session.FilePath.Should().Be("data/sample.csv");
        session.Status.Should().Be(AuditStatus.Pending);
        session.CompletedAt.Should().BeNull();
        session.Report.SessionId.Should().Be(session.Id);
    }

    [Fact]
    public void Should_CompleteLifecycle_When_StartedThenCompleted()
    {
        var session = new AuditSession("data/sample.csv");

        session.Start();
        session.Status.Should().Be(AuditStatus.Running);

        session.Complete();
        session.Status.Should().Be(AuditStatus.Completed);
        session.CompletedAt.Should().NotBeNull();
        session.Report.ExecutionDuration.Should().BeGreaterThanOrEqualTo(TimeSpan.Zero);
    }

    [Fact]
    public void Should_Throw_When_CompletedBeforeStarting()
    {
        var session = new AuditSession("data/sample.csv");

        var act = () => session.Complete();

        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Should_SetFailedStatus_When_FailCalled()
    {
        var session = new AuditSession("data/sample.csv");
        session.Start();

        session.Fail("Corrupted CSV header.");

        session.Status.Should().Be(AuditStatus.Failed);
        session.ErrorMessage.Should().Be("Corrupted CSV header.");
        session.CompletedAt.Should().NotBeNull();
    }
}
