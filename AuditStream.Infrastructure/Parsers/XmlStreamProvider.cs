using System.Runtime.CompilerServices;
using System.Xml;
using AuditStream.Domain.Entities;
using AuditStream.Domain.Interfaces;

namespace AuditStream.Infrastructure.Parsers;

public sealed class XmlStreamProvider : IFileStreamProvider
{
    private readonly string _recordElementName;

    public XmlStreamProvider(string recordElementName = "Record")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(recordElementName);
        _recordElementName = recordElementName;
    }

    public bool CanHandle(string filePath) => 
        Path.GetExtension(filePath).Equals(".xml", StringComparison.OrdinalIgnoreCase);

    public async IAsyncEnumerable<DataRecord> StreamRecordsAsync(
        string filePath,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
            throw new FileNotFoundException("The specified XML file was not found.", filePath);

        var settings = new XmlReaderSettings
        {
            Async = true,
            IgnoreWhitespace = true,
            IgnoreComments = true,
            DtdProcessing = DtdProcessing.Prohibit
        };

        using var stream = new FileStream(
            filePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 65536,
            useAsync: true);

        using var reader = XmlReader.Create(stream, settings);

        var recordIndex = 0;

        while (await reader.ReadAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (reader.NodeType != XmlNodeType.Element ||
                !string.Equals(reader.Name, _recordElementName, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            recordIndex++;
            var lineNumber = reader is IXmlLineInfo lineInfo && lineInfo.HasLineInfo()
                ? lineInfo.LineNumber
                : recordIndex;

            var fields = await ReadRecordFieldsAsync(reader, cancellationToken);
            yield return new DataRecord(lineNumber, fields);
        }
    }

    private static async Task<Dictionary<string, string>> ReadRecordFieldsAsync(
        XmlReader reader,
        CancellationToken cancellationToken)
    {
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (reader.IsEmptyElement)
            return fields;

        var recordDepth = reader.Depth;
        var hasMoreNodes = await reader.ReadAsync();

        while (hasMoreNodes)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (reader.NodeType == XmlNodeType.EndElement && reader.Depth == recordDepth)
                break;

            if (reader.NodeType == XmlNodeType.Element && reader.Depth == recordDepth + 1)
            {
                var fieldName = reader.Name;
                var fieldValue = await reader.ReadElementContentAsStringAsync();
                fields[fieldName] = fieldValue.Trim();
                continue;
            }

            hasMoreNodes = await reader.ReadAsync();
        }

        return fields;
    }
}