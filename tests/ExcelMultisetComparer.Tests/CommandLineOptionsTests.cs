using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class CommandLineOptionsTests
{
    [TestMethod]
    public void CanParseComparisonOptions()
    {
        var options = CommandLineOptions.Parse(
            [
                "--left",
                "left.xlsx",
                "--right",
                "right.xlsx",
                "--sheet",
                "Sheet1",
                "--skipRows",
                "2",
                "--firstCellEquals",
                "DoB",
                "--sampleSize",
                "3",
                "--caseInsensitive",
                "--preserveWhitespace",
                "--includeEmptyRows",
            ]
        );

        Assert.AreEqual("left.xlsx", options.LeftPath);
        Assert.AreEqual("right.xlsx", options.RightPath);
        Assert.AreEqual("Sheet1", options.SheetName);
        Assert.AreEqual(2, options.SkipRows);
        Assert.AreEqual("DoB", options.FirstCellEquals);
        Assert.AreEqual(3, options.SampleSize);
        Assert.IsTrue(options.IgnoreCase);
        Assert.IsFalse(options.TrimValues);
        Assert.IsFalse(options.IgnoreEmptyRows);
    }

    [TestMethod]
    public void ItRejectsUnknownOptions()
    {
        Assert.ThrowsExactly<ArgumentException>(() =>
            CommandLineOptions.Parse(["--left", "left.xlsx", "--unexpected"])
        );
    }
}
