using ExcelMultisetComparer.Comparison;
using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class RowMultisetBuilderTests
{
    [TestMethod]
    public void CanCountDuplicateRowsAndLimitSamples()
    {
        var rows = new List<NormalizedRow>
        {
            new("key-a", 2, ["A"]),
            new("key-b", 3, ["B"]),
            new("key-a", 4, ["A"]),
            new("key-a", 5, ["A"]),
        };
        var builder = new RowMultisetBuilder();

        var multiset = builder.Create(rows, 2);

        Assert.HasCount(2, multiset);
        Assert.AreEqual(3, multiset["key-a"].Count);
        CollectionAssert.AreEqual(new[] { 2, 4 }, multiset["key-a"].RowNumbers);
        Assert.AreEqual(1, multiset["key-b"].Count);
        CollectionAssert.AreEqual(new[] { 3 }, multiset["key-b"].RowNumbers);
    }
}
