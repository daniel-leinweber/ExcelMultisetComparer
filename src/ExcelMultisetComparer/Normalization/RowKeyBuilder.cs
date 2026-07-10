using System.Text;

namespace ExcelMultisetComparer.Normalization;

internal sealed class RowKeyBuilder
{
    public string Build(IReadOnlyList<string> values)
    {
        var key = new StringBuilder();

        foreach (var value in values)
        {
            key.Append(value.Length);
            key.Append(':');
            key.Append(value);
            key.Append(';');
        }

        return key.ToString();
    }
}
