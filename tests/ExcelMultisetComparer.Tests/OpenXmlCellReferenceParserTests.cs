using ExcelMultisetComparer.OpenXml;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class OpenXmlCellReferenceParserTests
{
    [TestMethod]
    public void CanParseExcelColumnReferences()
    {
        var parser = new OpenXmlCellReferenceParser();

        Assert.AreEqual(1, parser.ParseColumnIndex("A1"));
        Assert.AreEqual(26, parser.ParseColumnIndex("Z10"));
        Assert.AreEqual(27, parser.ParseColumnIndex("AA3"));
        Assert.AreEqual(16384, parser.ParseColumnIndex("XFD1048576"));
    }
}
