using System.Globalization;
using System.Xml.Linq;

namespace ExcelMultisetComparer.OpenXml;

internal static class OpenXmlAttributeReader
{
    public static int? ReadInt(XElement element, string name)
    {
        var value = ReadString(element, name);

        return int.TryParse(
            value,
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var result
        )
            ? result
            : null;
    }

    public static string ReadString(XElement element, string name)
    {
        return element.Attribute(name)?.Value;
    }
}
