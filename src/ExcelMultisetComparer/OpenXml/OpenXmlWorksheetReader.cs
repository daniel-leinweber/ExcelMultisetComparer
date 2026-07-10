using System.Xml.Linq;
using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.OpenXml;

internal sealed class OpenXmlWorksheetReader(
    OpenXmlPartXmlReader xmlReader,
    OpenXmlCellValueReader cellValueReader,
    OpenXmlCellReferenceParser cellReferenceParser
)
{
    private readonly OpenXmlPartXmlReader _xmlReader = xmlReader;
    private readonly OpenXmlCellValueReader _cellValueReader = cellValueReader;
    private readonly OpenXmlCellReferenceParser _cellReferenceParser = cellReferenceParser;

    public List<OpenXmlRow> ReadRows(OpenXmlWorksheet worksheet)
    {
        var worksheetXml = _xmlReader.Read(worksheet.Path);
        var rowElements = worksheetXml
            .Descendants()
            .Where(x => x.Name.LocalName == "sheetData")
            .Elements()
            .Where(x => x.Name.LocalName == "row");

        var rows = new List<OpenXmlRow>();
        var fallbackRowNumber = 0;

        foreach (var rowElement in rowElements)
        {
            fallbackRowNumber++;

            var rowNumber = OpenXmlAttributeReader.ReadInt(rowElement, "r") ?? fallbackRowNumber;
            var cells = new Dictionary<int, string>();
            var fallbackColumnIndex = 1;

            foreach (var cellElement in rowElement.Elements().Where(x => x.Name.LocalName == "c"))
            {
                var reference = OpenXmlAttributeReader.ReadString(cellElement, "r");
                var columnIndex = string.IsNullOrWhiteSpace(reference)
                    ? fallbackColumnIndex
                    : _cellReferenceParser.ParseColumnIndex(reference);

                fallbackColumnIndex = columnIndex + 1;
                cells[columnIndex] = _cellValueReader.ReadCellValue(cellElement);
            }

            rows.Add(new OpenXmlRow(rowNumber, cells));
        }

        return rows;
    }
}
