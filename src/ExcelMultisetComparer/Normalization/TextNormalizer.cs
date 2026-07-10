using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.Normalization;

internal sealed class TextNormalizer
{
    public string Normalize(string value, CommandLineOptions options)
    {
        var normalized = options.TrimValues ? value.Trim() : value;

        return options.IgnoreCase ? normalized.ToUpperInvariant() : normalized;
    }
}
