using AuditStream.Domain.Entities;
using AuditStream.Domain.Interfaces;
using AuditStream.Domain.Validation;

namespace AuditStream.Application.Services;

public sealed record AuditExecutionResult(AuditSession Session, string? OutputPath, string? ChecksumSha256);

public sealed class AuditOrchestrator
{
    private readonly IEnumerable<IFileStreamProvider> _streamProviders;
    private readonly RecordValidator _validator;
    private readonly IReportExporter _reportExporter;

    public AuditOrchestrator(
        IEnumerable<IFileStreamProvider> streamProviders,
        RecordValidator validator,
        IReportExporter reportExporter)
    {
        ArgumentNullException.ThrowIfNull(streamProviders);
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(reportExporter);

        _streamProviders = streamProviders;
        _validator = validator;
        _reportExporter = reportExporter;
    }

    public async Task<AuditExecutionResult> ExecuteAsync(
        string inputPath,
        string outputPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        var session = new AuditSession(inputPath);
        session.Start();

        try
        {
            var provider = _streamProviders.FirstOrDefault(p => p.CanHandle(inputPath))
                ?? throw new NotSupportedException($"No stream provider supports file '{inputPath}'.");

            await foreach (var record in provider.StreamRecordsAsync(inputPath, cancellationToken))
            {
                cancellationToken.ThrowIfCancellationRequested();

                session.Report.RegisterProcessedRecord();

                var anomalies = _validator.Validate(record);
                foreach (var anomaly in anomalies)
                {
                    session.Report.AddAnomaly(anomaly);
                }
            }

            session.Complete();

            var checksum = await _reportExporter.ExportAsync(session.Report, outputPath, cancellationToken);
            return new AuditExecutionResult(session, outputPath, checksum);
        }
        catch (Exception ex)
        {
            session.Fail(ex.Message);
            throw;
        }
    }
}