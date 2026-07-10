namespace ExcelMultisetComparer.OpenXml;

internal sealed class SharedStringTableReader(OpenXmlPartXmlReader xmlReader)
{
    private readonly OpenXmlPartXmlReader _xmlReader = xmlReader;

    public Dictionary<int, string> Read()
    {
        var sharedStrings = new Dictionary<int, string>();

        if (_xmlReader.TryRead("xl/sharedStrings.xml", out var document) == false)
        {
            return sharedStrings;
        }

        var index = 0;

        foreach (
            var sharedStringItem in document.Descendants().Where(x => x.Name.LocalName == "si")
        )
        {
            sharedStrings[index] = string.Concat(
                sharedStringItem
                    .Descendants()
                    .Where(x => x.Name.LocalName == "t")
                    .Select(x => x.Value)
            );
            index++;
        }

        return sharedStrings;
    }
}
