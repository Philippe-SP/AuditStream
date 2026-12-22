using System.Security.Cryptography;
using System.Text.Json;
using AuditStream.Domain.Entities;
using AuditStream.Infrastructure.Exporters;
using FluentAssertions;

namespace AuditStream.Application.Tests.Exporters;

public sealed class JsonReportExporterTests : IDisposable
{
    private readonly string _tempDirectory;

    public JsonReportExporterTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"AuditStream_ExporterTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDirectory);
    }

    [Fact]
    public async Task Should_CreateJsonReportAndMatchingSha256File_When_ExportingValidReport()
    {
        // Arrange
        var exporter = new JsonReportExporter();
        var report = new AuditReport(Guid.NewGuid());
        report.RegisterProcessedRecord();
        report.Complete(TimeSpan.FromMilliseconds(42));

        var outputPath = Path.Combine(_tempDirectory, "report.json");

        // Act
        var returnedChecksum = await exporter.ExportAsync(report, outputPath);

        // Assert
        File.Exists(outputPath).Should().BeTrue();
        var checksumPath = $"{outputPath}.sha256";
        File.Exists(checksumPath).Should().BeTrue();

        var actualBytes = await File.ReadAllBytesAsync(outputPath);
        var expectedHash = Convert.ToHexString(SHA256.HashData(actualBytes)).ToLowerInvariant();

        returnedChecksum.Should().Be(expectedHash);

        var sidecarContent = await File.ReadAllTextAsync(checksumPath);
        sidecarContent.Should().StartWith($"{expectedHash}  report.json");

        using var doc = JsonDocument.Parse(actualBytes);
        doc.RootElement.GetProperty("totalRecordsProcessed").GetInt64().Should().Be(1);
    }

    [Fact]
    public async Task Should_NotLeaveTempFilesBehind_When_ExportSucceeds()
    {
        // Arrange
        var exporter = new JsonReportExporter();
        var report = new AuditReport(Guid.NewGuid());
        var outputPath = Path.Combine(_tempDirectory, "clean_report.json");

        // Act
        await exporter.ExportAsync(report, outputPath);

        // Assert
        Directory.GetFiles(_tempDirectory, "*.tmp").Should().BeEmpty();
    }

    [Fact]
    public async Task Should_OverwriteExistingReportAtomically_When_TargetFileAlreadyExists()
    {
        // Arrange
        var exporter = new JsonReportExporter();
        var outputPath = Path.Combine(_tempDirectory, "overwrite.json");
        await File.WriteAllTextAsync(outputPath, "{ \"old\": true }");

        var report = new AuditReport(Guid.NewGuid());
        report.RegisterProcessedRecord();

        // Act
        var checksum = await exporter.ExportAsync(report, outputPath);

        // Assert
        checksum.Should().NotBeNullOrWhiteSpace();
        var content = await File.ReadAllTextAsync(outputPath);
        content.Should().NotContain("\"old\"");
        content.Should().Contain("\"totalRecordsProcessed\": 1");
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
            Directory.Delete(_tempDirectory, recursive: true);
    }
}