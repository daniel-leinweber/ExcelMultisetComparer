using ExcelMultisetComparer.Comparison;
using ExcelMultisetComparer.Models;
using ExcelMultisetComparer.Normalization;
using ExcelMultisetComparer.OpenXml;
using ExcelMultisetComparer.Output;

namespace ExcelMultisetComparer.Application;

internal sealed class ExcelMultisetComparerApp(
    SheetNameResolver sheetNameResolver,
    SheetComparer sheetComparer,
    ComparisonConsoleWriter consoleWriter
)
{
    private readonly SheetNameResolver _sheetNameResolver = sheetNameResolver;
    private readonly SheetComparer _sheetComparer = sheetComparer;
    private readonly ComparisonConsoleWriter _consoleWriter = consoleWriter;

    public static ExcelMultisetComparerApp CreateDefault()
    {
        var rowValueFormatter = new RowValueFormatter();

        return new ExcelMultisetComparerApp(
            new SheetNameResolver(),
            new SheetComparer(
                new WorksheetRowReader(
                    new UsedRangeDetector(),
                    new TextNormalizer(),
                    new RowKeyBuilder()
                ),
                new RowMultisetBuilder(),
                new RowDifferenceFinder(rowValueFormatter)
            ),
            new ComparisonConsoleWriter(rowValueFormatter)
        );
    }

    public int Run(CommandLineOptions options)
    {
        _consoleWriter.WriteLoadingMessage();

        using var leftWorkbook = OpenXmlWorkbook.Load(options.LeftPath);
        using var rightWorkbook = OpenXmlWorkbook.Load(options.RightPath);

        _consoleWriter.WriteComparisonSettings(options);

        var sheetNames = _sheetNameResolver.Resolve(leftWorkbook, rightWorkbook, options);
        var hasDifferences = false;

        foreach (var sheetName in sheetNames)
        {
            var leftSheet = leftWorkbook.FindSheet(sheetName);
            var rightSheet = rightWorkbook.FindSheet(sheetName);

            if (leftSheet is null || rightSheet is null)
            {
                hasDifferences = true;
                _consoleWriter.WriteMissingSheet(sheetName, leftSheet is null, rightSheet is null);
                continue;
            }

            var comparison = _sheetComparer.Compare(
                leftWorkbook,
                leftSheet,
                rightWorkbook,
                rightSheet,
                options
            );

            _consoleWriter.WriteComparison(comparison, options.SampleSize);
            hasDifferences |= comparison.HasDifferences;
        }

        _consoleWriter.WriteResult(hasDifferences);

        return hasDifferences ? 1 : 0;
    }
}
