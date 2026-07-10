using ExcelMultisetComparer.Comparison;
using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Output;

internal sealed class ComparisonConsoleWriter(RowValueFormatter rowValueFormatter)
{
    private readonly RowValueFormatter _rowValueFormatter = rowValueFormatter;

    public void WriteLoadingMessage()
    {
        Console.WriteLine("Loading workbooks from Open XML data...");
    }

    public void WriteComparisonSettings(CommandLineOptions options)
    {
        Console.WriteLine($"Left : {options.LeftPath}");
        Console.WriteLine($"Right: {options.RightPath}");
        Console.WriteLine(
            $"Mode : raw Open XML cell values, trim={options.TrimValues}, caseInsensitive={options.IgnoreCase}, ignoreEmptyRows={options.IgnoreEmptyRows}"
        );

        if (string.IsNullOrWhiteSpace(options.FirstCellEquals) == false)
        {
            Console.WriteLine($"Filter: first cell equals '{options.FirstCellEquals}'");
        }

        Console.WriteLine();
    }

    public void WriteMissingSheet(string sheetName, bool isMissingInLeft, bool isMissingInRight)
    {
        Console.WriteLine($"Sheet '{sheetName}':");

        if (isMissingInLeft)
        {
            Console.WriteLine("  Missing in left workbook.");
        }

        if (isMissingInRight)
        {
            Console.WriteLine("  Missing in right workbook.");
        }

        Console.WriteLine();
    }

    public void WriteComparison(SheetComparison comparison, int sampleSize)
    {
        Console.WriteLine($"Sheet '{comparison.SheetName}':");
        Console.WriteLine(
            $"  Left rows: {comparison.LeftRowCount}, distinct: {comparison.LeftDistinctRowCount}"
        );
        Console.WriteLine(
            $"  Right rows: {comparison.RightRowCount}, distinct: {comparison.RightDistinctRowCount}"
        );

        if (comparison.HasDifferences == false)
        {
            Console.WriteLine("  Equal.");
            Console.WriteLine();
            return;
        }

        var missingInstances = comparison.MissingFromRight.Sum(x => x.Count);
        var extraInstances = comparison.ExtraInRight.Sum(x => x.Count);

        Console.WriteLine(
            $"  Missing from right: {missingInstances} row instance(s), {comparison.MissingFromRight.Count} distinct row(s)."
        );
        Console.WriteLine(
            $"  Extra in right: {extraInstances} row instance(s), {comparison.ExtraInRight.Count} distinct row(s)."
        );

        WriteDifferenceSamples("Missing from right", comparison.MissingFromRight, sampleSize);
        WriteDifferenceSamples("Extra in right", comparison.ExtraInRight, sampleSize);

        Console.WriteLine();
    }

    public void WriteResult(bool hasDifferences)
    {
        Console.WriteLine(
            hasDifferences
                ? "Result: workbooks differ as normalized multisets."
                : "Result: workbooks are equal as normalized multisets."
        );
    }

    private void WriteDifferenceSamples(
        string title,
        List<RowDifference> differences,
        int sampleSize
    )
    {
        if (differences.Count == 0)
        {
            return;
        }

        Console.WriteLine($"  {title} samples:");

        foreach (var difference in differences.Take(sampleSize))
        {
            var rowNumbers = string.Join(", ", difference.RowNumbers);
            Console.WriteLine(
                $"    Count {difference.Count}, source row(s) {rowNumbers}: {_rowValueFormatter.Format(difference.Values)}"
            );
        }
    }
}
