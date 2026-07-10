using ExcelMultisetComparer.Comparison;
using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class RowDifferenceFinderTests
{
    [TestMethod]
    public void CanFindMissingRowInstances()
    {
        var expected = new Dictionary<string, RowBucket>
        {
            ["a"] = CreateBucket(["A"], 3, [2, 5]),
            ["b"] = CreateBucket(["B"], 1, [8]),
        };
        var actual = new Dictionary<string, RowBucket>
        {
            ["a"] = CreateBucket(["A"], 1, [9]),
        };
        var finder = new RowDifferenceFinder(new RowValueFormatter());

        var differences = finder.FindMissingRows(expected, actual, 10);

        Assert.HasCount(2, differences);
        Assert.AreEqual(2, differences[0].Count);
        CollectionAssert.AreEqual(new[] { 2, 5 }, differences[0].RowNumbers);
        CollectionAssert.AreEqual(new[] { "A" }, differences[0].Values);
        Assert.AreEqual(1, differences[1].Count);
        CollectionAssert.AreEqual(new[] { 8 }, differences[1].RowNumbers);
    }

    private static RowBucket CreateBucket(string[] values, int count, int[] rowNumbers)
    {
        var bucket = new RowBucket(values)
        {
            Count = count,
        };

        bucket.RowNumbers.AddRange(rowNumbers);
        return bucket;
    }
}
