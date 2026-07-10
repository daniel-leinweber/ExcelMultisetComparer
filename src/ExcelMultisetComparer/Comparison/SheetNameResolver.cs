using ExcelMultisetComparer.Models;
using ExcelMultisetComparer.OpenXml;

namespace ExcelMultisetComparer.Comparison;

internal sealed class SheetNameResolver
{
    public List<string> Resolve(
        OpenXmlWorkbook leftWorkbook,
        OpenXmlWorkbook rightWorkbook,
        CommandLineOptions options
    )
    {
        if (string.IsNullOrWhiteSpace(options.SheetName) == false)
        {
            return [options.SheetName];
        }

        var sheetNames = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var worksheet in leftWorkbook.Worksheets)
        {
            if (seen.Add(worksheet.Name))
            {
                sheetNames.Add(worksheet.Name);
            }
        }

        foreach (var worksheet in rightWorkbook.Worksheets)
        {
            if (seen.Add(worksheet.Name))
            {
                sheetNames.Add(worksheet.Name);
            }
        }

        return sheetNames;
    }
}
