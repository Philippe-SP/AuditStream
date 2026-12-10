using AuditStream.Domain.Entities;
using AuditStream.Infrastructure.Parsers;
using FluentAssertions;

namespace AuditStream.Application.Tests.Parsers;

public sealed class CsvStreamProviderTests : IDisposable
{
    private readonly string _tempDirectory;

    public CsvStreamProviderTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"AuditStreamTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_tempDirectory);
    }

    [Fact]
    public async Task Should_StreamRecordsWithExactLineNumbers_When_CsvIsValid()
    {
        var filePath = CreateTempFile("sample.csv", """
            Nom;Email;Montant
            Dupont;dupont@exemple.fr;150.50

            Martin;martin@exemple.fr;320.00
            """);

        var provider = new CsvStreamProvider();
        var records = new List<DataRecord>();

        await foreach (var record in provider.StreamRecordsAsync(filePath))
        {
            records.Add(record);
        }

        records.Should().HaveCount(2);
        records[0].LineNumber.Should().Be(2);
        records[0].Fields["Nom"].Should().Be("Dupont");
        records[0].Fields["montant"].Should().Be("150.50");
        records[1].LineNumber.Should().Be(4);
        records[1].Fields["Email"].Should().Be("martin@exemple.fr");
    }

    [Fact]
    public async Task Should_PreserveDelimiterInsideQuotes_When_FieldIsQuoted()
    {
        var filePath = CreateTempFile("quoted.csv", """"
            Societe;Ville
            "Dupont & Fils";"Lyon; France"
            "Société ""Alpha"""; Paris
            """");

        var provider = new CsvStreamProvider();
        var records = new List<DataRecord>();

        await foreach (var record in provider.StreamRecordsAsync(filePath))
        {
            records.Add(record);
        }

        records.Should().HaveCount(2);
        records[0].Fields["Ville"].Should().Be("Lyon; France");
        records[1].Fields["Societe"].Should().Be("Société \"Alpha\"");
    }

    [Fact]
    public async Task Should_ThrowFileNotFoundException_When_FileDoesNotExist()
    {
        var missingPath = Path.Combine(_tempDirectory, "inexistant.csv");
        var provider = new CsvStreamProvider();

        var act = async () =>
        {
            await foreach (var _ in provider.StreamRecordsAsync(missingPath)) { }
        };

        await act.Should().ThrowAsync<FileNotFoundException>();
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
    public async Task Should_ReturnEmptyStream_When_CsvFileIsEmpty()
    {
        var filePath = CreateTempFile("empty.csv", string.Empty);
        var provider = new CsvStreamProvider();
        var records = new List<DataRecord>();

        await foreach (var record in provider.StreamRecordsAsync(filePath))
        {
            records.Add(record);
        }

        records.Should().BeEmpty();
    }
}