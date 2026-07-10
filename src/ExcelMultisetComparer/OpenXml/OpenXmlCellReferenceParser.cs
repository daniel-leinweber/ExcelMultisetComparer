namespace ExcelMultisetComparer.OpenXml;

internal sealed class OpenXmlCellReferenceParser
{
    public int ParseColumnIndex(string cellReference)
    {
        var columnIndex = 0;

        foreach (var character in cellReference)
        {
            if (char.IsLetter(character) == false)
            {
                break;
            }

            columnIndex *= 26;
            columnIndex += char.ToUpperInvariant(character) - 'A' + 1;
        }

        return columnIndex;
    }
}
