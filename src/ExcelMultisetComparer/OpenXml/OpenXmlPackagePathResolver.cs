namespace ExcelMultisetComparer.OpenXml;

internal sealed class OpenXmlPackagePathResolver
{
    public string GetPackageDirectory(string packagePath)
    {
        var index = packagePath.LastIndexOf('/');
        return index < 0 ? string.Empty : packagePath[..index];
    }

    public string Resolve(string baseDirectory, string target)
    {
        target = Uri.UnescapeDataString(target.Replace('\\', '/'));

        if (target.StartsWith('/'))
        {
            target = target[1..];
        }
        else if (string.IsNullOrWhiteSpace(baseDirectory) == false)
        {
            target = $"{baseDirectory}/{target}";
        }

        var parts = new Stack<string>();

        foreach (var part in target.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            if (part == ".")
            {
                continue;
            }

            if (part == "..")
            {
                if (parts.Count > 0)
                {
                    parts.Pop();
                }

                continue;
            }

            parts.Push(part);
        }

        return string.Join("/", parts.Reverse());
    }
}
