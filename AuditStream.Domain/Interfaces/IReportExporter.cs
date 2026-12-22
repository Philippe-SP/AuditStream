using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Interfaces;

public interface IReportExporter
{
    Task<string> ExportAsync(
        AuditReport report,
        string outputPath,
        CancellationToken cancellationToken = default);
}
