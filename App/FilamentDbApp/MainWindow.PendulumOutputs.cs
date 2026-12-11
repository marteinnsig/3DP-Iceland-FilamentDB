using FilamentDbApp.Models;
using FilamentDbApp.Services.Reporting;
using System.Data;
using FilamentDbApp.Services.Website;
using System.Text;

namespace FilamentDbApp;

public partial class MainWindow
{
    private PublicShrinkageResult? GetShrinkageReportResult(string materialId) =>
        ShrinkageReportEvidenceService.Build(FilamentDbApp.Services.Calculations.ShrinkageStatistics.Build(
            _database.LoadShrinkageMeasurements().SingleOrDefault(row => string.Equals(row.MaterialID, materialId.Trim(), StringComparison.OrdinalIgnoreCase))));

    private IReadOnlyList<PublicPendulumImpactGroup> GetPendulumReportResults(string materialId)
    {
        // Read persisted SQLite inputs; pending editors are never report sources.
        var graph = _database.LoadPendulumImpactGraph();
        return PendulumImpactReportService.Build(materialId, graph.Runs, graph.Specimens);
    }

    private string BuildPendulumReportHtml(IReadOnlyList<DataRow> rows)
    {
        var content = new StringBuilder();
        foreach (var row in rows.GroupBy(r => GetCell(r, "Material ID", "MaterialID").Trim(), StringComparer.OrdinalIgnoreCase).Select(g => g.First()))
        {
            var groups = GetPendulumReportResults(GetCell(row, "Material ID", "MaterialID"));
            if (groups.Count > 0) content.Append("<h3>").Append(Html(_detailService.BuildTitle(row))).Append("</h3>")
                .Append(PendulumImpactReportService.RenderHtml(groups));
            if (GetShrinkageReportResult(GetCell(row, "Material ID", "MaterialID")) is { } shrinkage)
            {
                if (groups.Count == 0) content.Append("<h3>").Append(Html(_detailService.BuildTitle(row))).Append("</h3>");
                content.Append(ShrinkageReportEvidenceService.RenderHtml(shrinkage));
            }
        }
        return content.ToString();
    }

    private void AppendPendulumReportText(StringBuilder text, IReadOnlyList<DataRow> rows)
    {
        foreach (var row in rows.GroupBy(r => GetCell(r, "Material ID", "MaterialID").Trim(), StringComparer.OrdinalIgnoreCase).Select(g => g.First()))
        {
            var groups = GetPendulumReportResults(GetCell(row, "Material ID", "MaterialID"));
            if (groups.Count > 0) text.AppendLine().AppendLine(_detailService.BuildTitle(row)).AppendLine(PendulumImpactReportService.RenderText(groups));
            if (GetShrinkageReportResult(GetCell(row, "Material ID", "MaterialID")) is { } shrinkage)
                text.AppendLine().AppendLine(_detailService.BuildTitle(row)).AppendLine(ShrinkageReportEvidenceService.RenderText(shrinkage));
        }
    }

    private MaterialDetailGroup BuildPendulumMaterialDetailGroup(string materialId) => new("Izod / Charpy Impact Strength",
        [new MaterialDetailField("Separate saved measurement summaries", GetPendulumReportResults(materialId) is { Count: > 0 } groups
            ? PendulumImpactReportService.RenderText(groups) : "No saved Izod or Charpy results.")]);

    private IReadOnlyList<WebsiteChartMaterialInput> BuildPendulumWebsiteChartInputs(
        IReadOnlyList<NativeMaterialRow> rows, IReadOnlyDictionary<string, FilamentDbApp.Services.Calculations.MaterialResults> summaries,
        FlexuralWebsitePublicationSnapshot? flexuralSnapshot = null, bool publicFlexuralOutput = false)
    {
        var graph = _database.LoadPendulumImpactGraph();
        var flexural = _database.LoadFlexuralSeries();
        return rows.Where(row => summaries.ContainsKey(row.MaterialID.Trim()))
            .Select(row => new WebsiteChartMaterialInput(BuildWebsiteTemplateCommonFields(row), summaries[row.MaterialID.Trim()])
            {
                PublishTorsionRawDetails = row.PublishPublicTestDetails,
                Flexural = flexuralSnapshot is null
                    ? FlexuralWebsiteExportService.Build(row.MaterialID, flexural, row.PublishPublicTestDetails)
                    : flexuralSnapshot.Build(row.MaterialID, publicFlexuralOutput),
                PendulumResults = PendulumImpactReportService.Build(row.MaterialID, graph.Runs, graph.Specimens)
            }).ToArray();
    }
}
