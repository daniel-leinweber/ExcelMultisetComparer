using ExcelMultisetComparer.OpenXml;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class OpenXmlPackagePathResolverTests
{
    [TestMethod]
    public void CanResolveRelativePackagePaths()
    {
        var resolver = new OpenXmlPackagePathResolver();

        var path = resolver.Resolve("xl", "worksheets/sheet1.xml");

        Assert.AreEqual("xl/worksheets/sheet1.xml", path);
    }

    [TestMethod]
    public void CanResolveParentDirectorySegments()
    {
        var resolver = new OpenXmlPackagePathResolver();

        var path = resolver.Resolve("xl/worksheets", "../sharedStrings.xml");

        Assert.AreEqual("xl/sharedStrings.xml", path);
    }

    [TestMethod]
    public void CanResolveAbsolutePackagePaths()
    {
        var resolver = new OpenXmlPackagePathResolver();

        var path = resolver.Resolve("xl", "/customXml/item1.xml");

        Assert.AreEqual("customXml/item1.xml", path);
    }
}
