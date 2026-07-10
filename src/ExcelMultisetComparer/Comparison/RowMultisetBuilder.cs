using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Comparison;

internal sealed class RowMultisetBuilder
{
    public Dictionary<string, RowBucket> Create(List<NormalizedRow> rows, int sampleSize)
    {
        var multiset = new Dictionary<string, RowBucket>(StringComparer.Ordinal);

        foreach (var row in rows)
        {
            if (multiset.TryGetValue(row.Key, out var bucket) == false)
            {
                bucket = new RowBucket(row.Values);
                multiset.Add(row.Key, bucket);
            }

            bucket.Count++;

            if (bucket.RowNumbers.Count < sampleSize)
            {
                bucket.RowNumbers.Add(row.RowNumber);
            }
        }

        return multiset;
    }
}
