using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Normalization;

internal sealed class UsedRangeDetector
{
    public UsedRange Detect(List<OpenXmlRow> rawRows)
    {
        if (rawRows.Count == 0)
        {
            return UsedRange.Empty;
        }

        var usedCells = rawRows
            .SelectMany(row => row.Cells.Select(cell => new { Row = row, Cell = cell }))
            .Where(x => string.IsNullOrEmpty(x.Cell.Value) == false)
            .ToList();

        if (usedCells.Count == 0)
        {
            return UsedRange.Empty;
        }

        return new UsedRange(
            usedCells.Min(x => x.Row.RowNumber),
            usedCells.Max(x => x.Cell.Key)
        );
    }
}
