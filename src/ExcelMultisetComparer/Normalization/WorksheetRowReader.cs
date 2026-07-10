using ExcelMultisetComparer.Models;
using ExcelMultisetComparer.OpenXml;

namespace ExcelMultisetComparer.Normalization;

internal sealed class WorksheetRowReader(
    UsedRangeDetector usedRangeDetector,
    TextNormalizer textNormalizer,
    RowKeyBuilder rowKeyBuilder
)
{
    private const int FIRST_COLUMN_INDEX = 1;

    private readonly UsedRangeDetector _usedRangeDetector = usedRangeDetector;
    private readonly TextNormalizer _textNormalizer = textNormalizer;
    private readonly RowKeyBuilder _rowKeyBuilder = rowKeyBuilder;

    public List<NormalizedRow> ReadRows(
        OpenXmlWorkbook workbook,
        OpenXmlWorksheet worksheet,
        CommandLineOptions options
    )
    {
        var rawRows = workbook.ReadRows(worksheet);
        var rows = new List<NormalizedRow>();
        var usedRange = _usedRangeDetector.Detect(rawRows);

        if (usedRange.IsEmpty)
        {
            return rows;
        }

        var firstCellFilter = string.IsNullOrWhiteSpace(options.FirstCellEquals)
            ? null
            : _textNormalizer.Normalize(options.FirstCellEquals, options);

        foreach (
            var rawRow in rawRows.Where(row =>
                row.RowNumber >= usedRange.FirstRowNumber + options.SkipRows
            )
        )
        {
            var values = new List<string>(usedRange.LastColumnIndex - FIRST_COLUMN_INDEX + 1);

            for (
                var columnIndex = FIRST_COLUMN_INDEX;
                columnIndex <= usedRange.LastColumnIndex;
                columnIndex++
            )
            {
                rawRow.Cells.TryGetValue(columnIndex, out var value);
                values.Add(_textNormalizer.Normalize(value ?? string.Empty, options));
            }

            while (values.Count > 0 && values[^1].Length == 0)
            {
                values.RemoveAt(values.Count - 1);
            }

            if (options.IgnoreEmptyRows && values.All(string.IsNullOrEmpty))
            {
                continue;
            }

            if (firstCellFilter is not null && (values.Count == 0 || values[0] != firstCellFilter))
            {
                continue;
            }

            rows.Add(
                new NormalizedRow(_rowKeyBuilder.Build(values), rawRow.RowNumber, [.. values])
            );
        }

        return rows;
    }
}
