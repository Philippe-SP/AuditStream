using System.Runtime.CompilerServices;
using AuditStream.Application.Services;
using AuditStream.Domain.Entities;
using AuditStream.Domain.Enums;
using AuditStream.Domain.Interfaces;
using AuditStream.Domain.Validation;
using FluentAssertions;

namespace AuditStream.Application.Tests.Services;

public sealed class AuditOrchestratorTests
{
    [Fact]
    public async Task Should_SelectMatchingProviderAndCompleteSession_When_FileIsSupported()
    {
        // Arrange
        var csvProvider = new FakeStreamProvider(".csv",
        [
            new DataRecord(1, new Dictionary<string, string?> { ["email"] = "ok@test.com" }),
            new DataRecord(2, new Dictionary<string, string?> { ["email"] = "ok2@test.com" })
        ]);
        var xmlProvider = new FakeStreamProvider(".xml", []);

        var validator = new RecordValidator([]);
        var exporter = new FakeReportExporter("abc123");
        var orchestrator = new AuditOrchestrator([xmlProvider, csvProvider], validator, exporter);

        // Act
        var result = await orchestrator.ExecuteAsync("data/input.csv", "out/report.json");

        // Assert
        result.Session.Status.Should().Be(AuditStatus.Completed);
        result.Session.Report.TotalRecordsProcessed.Should().Be(2);
        result.ChecksumSha256.Should().Be("abc123");
        result.OutputPath.Should().Be("out/report.json");
        exporter.WasCalled.Should().BeTrue();
    }

    [Fact]
    public async Task Should_ThrowNotSupportedExceptionAndFailSession_When_NoProviderHandlesExtension()
    {
        // Arrange
        var csvProvider = new FakeStreamProvider(".csv", []);
        var validator = new RecordValidator([]);
        var exporter = new FakeReportExporter("unused");
        var orchestrator = new AuditOrchestrator([csvProvider], validator, exporter);

        // Act
        var act = async () => await orchestrator.ExecuteAsync("data/input.txt", "out/report.json");

        // Assert
        await act.Should().ThrowAsync<NotSupportedException>();
        exporter.WasCalled.Should().BeFalse();
    }

    private sealed class FakeStreamProvider(string extension, IReadOnlyList<DataRecord> records) : IFileStreamProvider
    {
        public bool CanHandle(string filePath) =>
            Path.GetExtension(filePath).Equals(extension, StringComparison.OrdinalIgnoreCase);

        public async IAsyncEnumerable<DataRecord> StreamRecordsAsync(
            string filePath,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            foreach (var record in records)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Task.Yield();
                yield return record;
            }
        }
    }

    private sealed class FakeReportExporter(string checksumToReturn) : IReportExporter
    {
        public bool WasCalled { get; private set; }

        public Task<string> ExportAsync(
            AuditReport report,
            string outputPath,
            CancellationToken cancellationToken = default)
        {
            WasCalled = true;
            return Task.FromResult(checksumToReturn);
        }
    }
}