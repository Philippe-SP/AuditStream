using AuditStream.Domain.Entities;

namespace AuditStream.Domain.Interfaces;

public interface IFileStreamProvider
{
    bool CanHandle(string filePath);

    IAsyncEnumerable<DataRecord> StreamRecordsAsync(
        string filePath,
        CancellationToken cancellationToken = default);
}
