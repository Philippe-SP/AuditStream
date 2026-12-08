using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Interfaces;

public interface IFileStreamProvider
{
    IAsyncEnumerable<DataRecord> StreamRecordsAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}
