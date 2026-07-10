using System.IO.Compression;
using System.Xml.Linq;

namespace ExcelMultisetComparer.OpenXml;

internal sealed class OpenXmlPartXmlReader(ZipArchive archive)
{
    private readonly ZipArchive _archive = archive;

    public XDocument Read(string path)
    {
        var entry = _archive.GetEntry(path);

        return entry is null
            ? throw new InvalidDataException($"Open XML entry '{path}' was not found.")
            : Read(entry);
    }

    public bool TryRead(string path, out XDocument document)
    {
        var entry = _archive.GetEntry(path);

        if (entry is null)
        {
            document = null;
            return false;
        }

        document = Read(entry);
        return true;
    }

    public XDocument Read(ZipArchiveEntry entry)
    {
        using var stream = entry.Open();
        return XDocument.Load(stream, LoadOptions.PreserveWhitespace);
    }
}
