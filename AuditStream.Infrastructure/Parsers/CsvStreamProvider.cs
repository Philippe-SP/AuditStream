using System.Runtime.CompilerServices;
using System.Text;
using AuditStream.Domain.Entities;
using AuditStream.Domain.Interfaces;

namespace AuditStream.Infrastructure.Parsers;

public sealed class CsvStreamProvider : IFileStreamProvider
{
    private readonly char _delimiter;

    public CsvStreamProvider(char delimiter = ';')
    {
        _delimiter = delimiter;
    }

    public bool CanHandle(string filePath) => 
        Path.GetExtension(filePath).Equals(".csv", StringComparison.OrdinalIgnoreCase);

    public async IAsyncEnumerable<DataRecord> StreamRecordsAsync(
        string filePath,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
            throw new FileNotFoundException("The specified CSV file was not found.", filePath);

        using var stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 65536,
            useAsync: true);

        using var reader = new StreamReader(stream);

        var headerLine = await reader.ReadLineAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(headerLine))
            yield break;

        var headers = ParseLine(headerLine);
        var lineNumber = 1;

        while (await reader.ReadLineAsync(cancellationToken) is { } line)
        {
            lineNumber++;

            if (string.IsNullOrWhiteSpace(line))
                continue;

            var values = ParseLine(line);
            var fields = new Dictionary<string, string>(headers.Length, StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < headers.Length; i++)
            {
                var header = headers[i].Trim();
                if (string.IsNullOrEmpty(header))
                    continue;

                fields[header] = i < values.Length ? values[i].Trim() : string.Empty;
            }

            yield return new DataRecord(lineNumber, fields);
        }
    }

    private string[] ParseLine(string line)
    {
        var result = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];

            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == _delimiter && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        result.Add(current.ToString());
        return result.ToArray();
    }
}