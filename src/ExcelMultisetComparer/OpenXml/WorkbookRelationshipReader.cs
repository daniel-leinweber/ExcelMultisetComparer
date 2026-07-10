using System.Xml.Linq;
using ExcelMultisetComparer.Models;

namespace ExcelMultisetComparer.OpenXml;

internal sealed class WorkbookRelationshipReader(
    OpenXmlPartXmlReader xmlReader,
    OpenXmlPackagePathResolver packagePathResolver
)
{
    private const string WORKBOOK_PATH = "xl/workbook.xml";
    private const string WORKBOOK_RELATIONSHIPS_PATH = "xl/_rels/workbook.xml.rels";

    private static readonly XNamespace OfficeDocumentRelationshipsNamespace =
        "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    private readonly OpenXmlPartXmlReader _xmlReader = xmlReader;
    private readonly OpenXmlPackagePathResolver _packagePathResolver = packagePathResolver;

    public List<OpenXmlWorksheet> ReadWorksheets()
    {
        var workbook = _xmlReader.Read(WORKBOOK_PATH);
        var relationships = _xmlReader.Read(WORKBOOK_RELATIONSHIPS_PATH);
        var workbookDirectory = _packagePathResolver.GetPackageDirectory(WORKBOOK_PATH);
        var relationshipTargets = relationships
            .Descendants()
            .Where(x => x.Name.LocalName == "Relationship")
            .Where(x => OpenXmlAttributeReader.ReadString(x, "TargetMode") != "External")
            .ToDictionary(
                x => OpenXmlAttributeReader.ReadString(x, "Id"),
                x =>
                    _packagePathResolver.Resolve(
                        workbookDirectory,
                        OpenXmlAttributeReader.ReadString(x, "Target") ?? string.Empty
                    )
            );

        var worksheets = new List<OpenXmlWorksheet>();

        foreach (var sheet in workbook.Descendants().Where(x => x.Name.LocalName == "sheet"))
        {
            var name = OpenXmlAttributeReader.ReadString(sheet, "name");
            var relationshipId = sheet
                .Attribute(OfficeDocumentRelationshipsNamespace + "id")
                ?.Value;

            if (
                string.IsNullOrWhiteSpace(name)
                || string.IsNullOrWhiteSpace(relationshipId)
                || relationshipTargets.TryGetValue(relationshipId, out var worksheetPath) == false
            )
            {
                continue;
            }

            worksheets.Add(new OpenXmlWorksheet(name, worksheetPath));
        }

        return worksheets;
    }
}
