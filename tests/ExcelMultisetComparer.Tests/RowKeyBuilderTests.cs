using ExcelMultisetComparer.Normalization;

namespace ExcelMultisetComparer.Tests;

[TestClass]
public sealed class RowKeyBuilderTests
{
    [TestMethod]
    public void CanCreateStableKeyForRowValues()
    {
        var builder = new RowKeyBuilder();

        var key = builder.Build(["A", string.Empty, "B:C;"]);

        Assert.AreEqual("1:A;0:;4:B:C;;", key);
    }

    [TestMethod]
    public void ItDistinguishesValuesThatWouldCollideWithSeparators()
    {
        var builder = new RowKeyBuilder();

        var firstKey = builder.Build(["A:B", "C"]);
        var secondKey = builder.Build(["A", "B:C"]);

        Assert.AreNotEqual(firstKey, secondKey);
    }
}
