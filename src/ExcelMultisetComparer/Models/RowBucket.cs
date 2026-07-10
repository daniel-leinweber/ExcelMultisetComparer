namespace ExcelMultisetComparer.Models;

internal sealed class RowBucket(string[] values)
{
    public string[] Values { get; } = values;

    public int Count { get; set; }

    public List<int> RowNumbers { get; } = [];
}
