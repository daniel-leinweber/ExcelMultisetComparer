namespace ExcelMultisetComparer.Models;

internal sealed record SheetComparison(
    string SheetName,
    int LeftRowCount,
    int RightRowCount,
    int LeftDistinctRowCount,
    int RightDistinctRowCount,
    List<RowDifference> MissingFromRight,
    List<RowDifference> ExtraInRight
)
{
    public bool HasDifferences => MissingFromRight.Count > 0 || ExtraInRight.Count > 0;
}
