namespace ExcelMultisetComparer.Models;

internal sealed record OpenXmlRow(int RowNumber, Dictionary<int, string> Cells);
