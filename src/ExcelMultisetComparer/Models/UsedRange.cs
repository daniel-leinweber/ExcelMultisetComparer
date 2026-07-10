namespace ExcelMultisetComparer.Models;

internal sealed record UsedRange(int FirstRowNumber, int LastColumnIndex)
{
    public static UsedRange Empty { get; } = new(0, 0);

    public bool IsEmpty => LastColumnIndex == 0;
}
