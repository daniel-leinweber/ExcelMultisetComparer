namespace ExcelMultisetComparer.Models;

internal sealed record RowDifference(string[] Values, int Count, int[] RowNumbers);
