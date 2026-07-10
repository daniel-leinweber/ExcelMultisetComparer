using ExcelMultisetComparer.Models;
using ExcelMultisetComparer.Normalization;
using ExcelMultisetComparer.OpenXml;

namespace ExcelMultisetComparer.Comparison;

internal sealed class SheetComparer(
    WorksheetRowReader rowReader,
    RowMultisetBuilder rowMultisetBuilder,
    RowDifferenceFinder rowDifferenceFinder
)
{
    private readonly WorksheetRowReader _rowReader = rowReader;
    private readonly RowMultisetBuilder _rowMultisetBuilder = rowMultisetBuilder;
    private readonly RowDifferenceFinder _rowDifferenceFinder = rowDifferenceFinder;

    public SheetComparison Compare(
        OpenXmlWorkbook leftWorkbook,
        OpenXmlWorksheet leftSheet,
        OpenXmlWorkbook rightWorkbook,
        OpenXmlWorksheet rightSheet,
        CommandLineOptions options
    )
    {
        var leftRows = _rowReader.ReadRows(leftWorkbook, leftSheet, options);
        var rightRows = _rowReader.ReadRows(rightWorkbook, rightSheet, options);

        var leftMultiset = _rowMultisetBuilder.Create(leftRows, options.SampleSize);
        var rightMultiset = _rowMultisetBuilder.Create(rightRows, options.SampleSize);

        return new SheetComparison(
            leftSheet.Name,
            leftRows.Count,
            rightRows.Count,
            leftMultiset.Count,
            rightMultiset.Count,
            _rowDifferenceFinder.FindMissingRows(leftMultiset, rightMultiset, options.SampleSize),
            _rowDifferenceFinder.FindMissingRows(rightMultiset, leftMultiset, options.SampleSize)
        );
    }
}
