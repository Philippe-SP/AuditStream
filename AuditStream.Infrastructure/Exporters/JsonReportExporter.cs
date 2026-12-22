using System.Security.Cryptography;
using System.Text.Json;
using AuditStream.Domain.Entities;
using AuditStream.Domain.Interfaces;

namespace AuditStream.Infrastructure.Exporters;

public sealed class JsonReportExporter : IReportExporter
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<string> ExportAsync(
        AuditReport report,
        string outputPath,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        var fullOutputPath = Path.GetFullPath(outputPath);
        var directory = Path.GetDirectoryName(fullOutputPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var tempFilePath = $"{fullOutputPath}.{Guid.NewGuid():N}.tmp";

        try
        {
            await using (var writeStream = new FileStream(
                tempFilePath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                bufferSize: 4096,
                useAsync: true))
            {
                await JsonSerializer.SerializeAsync(writeStream, report, JsonOptions, cancellationToken);
                await writeStream.FlushAsync(cancellationToken);
            }

            string sha256Hex;
            await using (var readStream = new FileStream(
                tempFilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                bufferSize: 4096,
                useAsync: true))
            {
                var hashBytes = await SHA256.HashDataAsync(readStream, cancellationToken);
                sha256Hex = Convert.ToHexString(hashBytes).ToLowerInvariant();
            }

            File.Move(tempFilePath, fullOutputPath, overwrite: true);

            var checksumPath = $"{fullOutputPath}.sha256";
            var checksumContent = $"{sha256Hex}  {Path.GetFileName(fullOutputPath)}{Environment.NewLine}";
            await File.WriteAllTextAsync(checksumPath, checksumContent, cancellationToken);

            return sha256Hex;
        }
        catch
        {
            if (File.Exists(tempFilePath))
                File.Delete(tempFilePath);

            throw;
        }
    }
}