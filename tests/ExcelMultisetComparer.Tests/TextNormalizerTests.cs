using ExcelMultisetComparer.Models;
using ExcelMultisetComparer.Normalization;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class TextNormalizerTests
{
    [TestMethod]
    public void CanTrimAndUppercaseValues()
    {
        var options = CommandLineOptions.Parse([
            "--left",
            "left.xlsx",
            "--right",
            "right.xlsx",
            "--caseInsensitive",
        ]);
        var normalizer = new TextNormalizer();

        var value = normalizer.Normalize("  FruVa  ", options);

        Assert.AreEqual("FRUVA", value);
    }

    [TestMethod]
    public void CanPreserveWhitespaceWhenRequested()
    {
        var options = CommandLineOptions.Parse([
            "--left",
            "left.xlsx",
            "--right",
            "right.xlsx",
            "--preserveWhitespace",
        ]);
        var normalizer = new TextNormalizer();

        var value = normalizer.Normalize("  FruVa  ", options);

        Assert.AreEqual("  FruVa  ", value);
    }
}
