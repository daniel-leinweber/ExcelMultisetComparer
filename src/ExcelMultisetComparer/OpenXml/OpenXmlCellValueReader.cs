using System.Globalization;
using System.Xml.Linq;

namespace ExcelMultisetComparer.OpenXml;

internal sealed class OpenXmlCellValueReader(Dictionary<int, string> sharedStrings)
{
    private readonly Dictionary<int, string> _sharedStrings = sharedStrings;

    public string ReadCellValue(XElement cellElement)
    {
        var type = OpenXmlAttributeReader.ReadString(cellElement, "t");
        var value = cellElement.Elements().FirstOrDefault(x => x.Name.LocalName == "v")?.Value;
        var formula = cellElement.Elements().FirstOrDefault(x => x.Name.LocalName == "f")?.Value;

        return type switch
        {
            "s" => ReadSharedString(value),
            "inlineStr" => ReadInlineString(cellElement),
            "b" => value == "1" ? "TRUE"
            : value == "0" ? "FALSE"
            : value ?? string.Empty,
            _ => value ?? formula ?? string.Empty,
        };
    }

    private string ReadSharedString(string indexText)
    {
        if (
            int.TryParse(
                indexText,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var index
            ) && _sharedStrings.TryGetValue(index, out var value)
        )
        {
            return value;
        }

        return indexText ?? string.Empty;
    }

    private static string ReadInlineString(XElement cellElement)
    {
        return string.Concat(
            cellElement.Descendants().Where(x => x.Name.LocalName == "t").Select(x => x.Value)
        );
    }
}
