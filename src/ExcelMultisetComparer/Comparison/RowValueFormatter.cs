namespace ExcelMultisetComparer.Comparison;

internal sealed class RowValueFormatter
{
    private const int MAX_LENGTH = 240;

    public string Format(IReadOnlyList<string> values)
    {
        var formatted = string.Join(
            " | ",
            values.Select(value => value.Length == 0 ? "<empty>" : value)
        );

        return formatted.Length <= MAX_LENGTH ? formatted : formatted[..MAX_LENGTH] + "...";
    }
}
