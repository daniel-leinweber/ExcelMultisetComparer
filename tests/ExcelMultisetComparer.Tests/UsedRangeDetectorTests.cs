using ExcelMultisetComparer.Models;
using ExcelMultisetComparer.Normalization;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class UsedRangeDetectorTests
{
    [TestMethod]
    public void CanDetectFirstUsedRowAndLastUsedColumn()
    {
        var rawRows = new List<OpenXmlRow>
        {
            new(1, new Dictionary<int, string> { [1] = string.Empty }),
            new(3, new Dictionary<int, string> { [2] = "A", [5] = "B" }),
            new(4, new Dictionary<int, string> { [4] = string.Empty }),
        };
        var detector = new UsedRangeDetector();

        var usedRange = detector.Detect(rawRows);

        Assert.AreEqual(3, usedRange.FirstRowNumber);
        Assert.AreEqual(5, usedRange.LastColumnIndex);
        Assert.IsFalse(usedRange.IsEmpty);
    }

    [TestMethod]
    public void ItReturnsEmptyRangeWhenRowsHaveNoValues()
    {
        var rawRows = new List<OpenXmlRow>
        {
            new(1, new Dictionary<int, string> { [1] = string.Empty }),
        };
        var detector = new UsedRangeDetector();

        var usedRange = detector.Detect(rawRows);

        Assert.AreEqual(UsedRange.Empty, usedRange);
        Assert.IsTrue(usedRange.IsEmpty);
    }
}
