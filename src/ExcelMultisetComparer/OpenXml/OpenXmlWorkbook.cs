using System.IO.Compression;
using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.OpenXml;

internal sealed class OpenXmlWorkbook : IDisposable
{
    private readonly ZipArchive _archive;
    private readonly OpenXmlWorksheetReader _worksheetReader;

    private OpenXmlWorkbook(
        ZipArchive archive,
        List<OpenXmlWorksheet> worksheets,
        OpenXmlWorksheetReader worksheetReader
    )
    {
        _archive = archive;
        _worksheetReader = worksheetReader;
        Worksheets = worksheets;
    }

    public IReadOnlyList<OpenXmlWorksheet> Worksheets { get; }

    public static OpenXmlWorkbook Load(string path)
    {
        var archive = new ZipArchive(File.OpenRead(path), ZipArchiveMode.Read);

        try
        {
            var xmlReader = new OpenXmlPartXmlReader(archive);
            var packagePathResolver = new OpenXmlPackagePathResolver();
            var sharedStrings = new SharedStringTableReader(xmlReader).Read();
            var worksheets = new WorkbookRelationshipReader(
                xmlReader,
                packagePathResolver
            ).ReadWorksheets();
            var worksheetReader = new OpenXmlWorksheetReader(
                xmlReader,
                new OpenXmlCellValueReader(sharedStrings),
                new OpenXmlCellReferenceParser()
            );

            return new OpenXmlWorkbook(archive, worksheets, worksheetReader);
        }
        catch
        {
            archive.Dispose();
            throw;
        }
    }

    public OpenXmlWorksheet FindSheet(string sheetName)
    {
        return Worksheets.FirstOrDefault(x =>
            string.Equals(x.Name, sheetName, StringComparison.OrdinalIgnoreCase)
        );
    }

    public List<OpenXmlRow> ReadRows(OpenXmlWorksheet worksheet)
    {
        return _worksheetReader.ReadRows(worksheet);
    }

    public void Dispose()
    {
        _archive.Dispose();
    }
}
