using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Comparison;

internal sealed class RowDifferenceFinder(RowValueFormatter rowValueFormatter)
{
    private readonly RowValueFormatter _rowValueFormatter = rowValueFormatter;

    public List<RowDifference> FindMissingRows(
        Dictionary<string, RowBucket> expected,
        Dictionary<string, RowBucket> actual,
        int sampleSize
    )
    {
        var differences = new List<RowDifference>();

        foreach (var (key, expectedBucket) in expected)
        {
            actual.TryGetValue(key, out var actualBucket);

            var actualCount = actualBucket?.Count ?? 0;
            var missingCount = expectedBucket.Count - actualCount;

            if (missingCount <= 0)
            {
                continue;
            }

            differences.Add(
                new RowDifference(
                    expectedBucket.Values,
                    missingCount,
                    [.. expectedBucket.RowNumbers.Take(sampleSize)]
                )
            );
        }

        return
        [
            .. differences
                .OrderBy(x => x.RowNumbers.Length == 0 ? int.MaxValue : x.RowNumbers[0])
                .ThenBy(x => _rowValueFormatter.Format(x.Values)),
        ];
    }
}
