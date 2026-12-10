using System.Xml;
using AuditStream.Domain.Entities;
using AuditStream.Infrastructure.Parsers;
using FluentAssertions;

namespace AuditStream.Application.Tests.Parsers;

public sealed class XmlStreamProviderTests : IDisposable
{
    private readonly string _tempDirectory;

    public XmlStreamProviderTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"AuditStreamTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDirectory);
    }

    [Fact]
    public async Task Should_StreamRecords_When_XmlIsValid()
    {
        var filePath = CreateTempFile("sample.xml", """
            <?xml version="1.0" encoding="utf-8"?>
            <Records>
              <Record>
                <Nom>Durand</Nom>
                <Code>A123</Code>
              </Record>
              <Record>
                <Nom>Lefevre</Nom>
                <Code>B456</Code>
              </Record>
            </Records>
            """);

        var provider = new XmlStreamProvider();
        var records = new List<DataRecord>();

        await foreach (var record in provider.StreamRecordsAsync(filePath))
        {
            records.Add(record);
        }

        records.Should().HaveCount(2);
        records[0].Fields["Nom"].Should().Be("Durand");
        records[0].LineNumber.Should().Be(3);
        records[1].Fields["Code"].Should().Be("B456");
        records[1].LineNumber.Should().Be(7);
    }

    [Fact]
    public async Task Should_ThrowXmlException_When_XmlContainsDtdDeclaration()
    {
        var filePath = CreateTempFile("xxe.xml", """
            <?xml version="1.0" encoding="utf-8"?>
            <!DOCTYPE foo [ <!ENTITY xxe "exploit"> ]>
            <Records>
              <Record>
                <Nom>&xxe;</Nom>
              </Record>
            </Records>
            """);

        var provider = new XmlStreamProvider();

        var act = async () =>
        {
            await foreach (var _ in provider.StreamRecordsAsync(filePath)) { }
        };

        await act.Should().ThrowAsync<XmlException>();
    }

    private string CreateTempFile(string fileName, string content)
    {
        var fullPath = Path.Combine(_tempDirectory, fileName);
        File.WriteAllText(fullPath, content);
        return fullPath;
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
            Directory.Delete(_tempDirectory, recursive: true);
    }

    [Fact]
    public async Task Should_ReturnEmptyFields_When_RecordElementIsSelfClosing()
    {
        var filePath = CreateTempFile("empty_record.xml", """
            <?xml version="1.0" encoding="utf-8"?>
            <Records>
              <Record />
              <Record>
                <Nom>Bernard</Nom>
              </Record>
            </Records>
            """);

        var provider = new XmlStreamProvider();
        var records = new List<DataRecord>();

        await foreach (var record in provider.StreamRecordsAsync(filePath))
        {
            records.Add(record);
        }

        records.Should().HaveCount(2);
        records[0].Fields.Should().BeEmpty();
        records[1].Fields["Nom"].Should().Be("Bernard");
    }
}