using System.Xml.Linq;
using ExcelMultisetComparer.OpenXml;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class OpenXmlCellValueReaderTests
{
    [TestMethod]
    public void CanResolveSharedStringValues()
    {
        var reader = new OpenXmlCellValueReader(new Dictionary<int, string> { [0] = "Apple" });
        var cell = XElement.Parse("""<c t="s"><v>0</v></c>""");

        var value = reader.ReadCellValue(cell);

        Assert.AreEqual("Apple", value);
    }

    [TestMethod]
    public void CanReadInlineStringValues()
    {
        var reader = new OpenXmlCellValueReader([]);
        var cell = XElement.Parse("""<c t="inlineStr"><is><t>A</t><r><t>B</t></r></is></c>""");

        var value = reader.ReadCellValue(cell);

        Assert.AreEqual("AB", value);
    }

    [TestMethod]
    public void CanReadBooleanValues()
    {
        var reader = new OpenXmlCellValueReader([]);

        Assert.AreEqual("TRUE", reader.ReadCellValue(XElement.Parse("""<c t="b"><v>1</v></c>""")));
        Assert.AreEqual("FALSE", reader.ReadCellValue(XElement.Parse("""<c t="b"><v>0</v></c>""")));
    }
}
