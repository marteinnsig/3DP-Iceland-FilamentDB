using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;
using System.Net;
using System.Text.Json;

namespace FilamentDbApp.Services.Reporting;

public static class ShrinkageReportEvidenceService
{
    public static PublicShrinkageResult? Build(ShrinkageResults? result)
    {
        if (result?.HasResults != true || result.MeanShrinkagePercent is not double mean || !double.IsFinite(mean) ||
            result.Score is not double score || !double.IsFinite(score)) return null;
        double? Finite(double? value) => value is double n && double.IsFinite(n) ? n : null;
        return new(mean, Finite(result.StandardDeviationSample), Finite(result.CvPercent), result.SampleCount, result.Confidence, score);
    }

    public static string RenderText(PublicShrinkageResult? result)
    {
        if (result is null) return string.Empty;
        string Number(double? value) => value?.ToString("0.###", CultureInfo.CurrentCulture) ?? "n/a";
        return $"Shrinkage — 80 mm model\nMean linear shrinkage: {Number(result.MeanPercent)}%; sample SD: {Number(result.SampleStandardDeviationPercent)} percentage points; CV: {Number(result.CvPercent)}%; samples: {result.Samples}/5; count-based confidence: {result.Confidence?.ToString() ?? "n/a"}/10; radar: {Number(result.RadarScore)}/100.\n" +
            "(80 − measured length) / 80 × 100%; negative values mean expansion. CV is undefined at zero mean. Radar: 0 mm shortening = 100, 2 mm shortening (2.5%) = 0, clamped. Independent of Overall and Consistency.";
    }

    public static string RenderHtml(PublicShrinkageResult? result) => result is null ? string.Empty :
        "<section class=\"shrinkage-report-evidence\"><h2>Shrinkage — 80 mm model</h2><p>" +
        WebUtility.HtmlEncode(RenderText(result)).Replace("\n", "<br>", StringComparison.Ordinal) + "</p></section>";

    public static bool VerifyContract()
    {
        var source = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord
            { MaterialID = "A", Lengths = ["80", "80", "80", "80", "80"], TestNotes = "PRIVATE-SHRINKAGE-NOTES" });
        var result = Build(source);
        var json = JsonSerializer.Serialize(result);
        var at = DateTime.UnixEpoch;
        var reports = new[]
        {
            new PublicReportPublishingService().Build(new PublicMaterialEngineeringReportModel
                { MaterialId = "A", ShrinkageResults = result }, at, "Fixture", "Fixture").Html,
            new PublicTestSessionReportPublishingService().Build(new PublicTestSessionReportModel
                { MaterialId = "A", PublicDetailsApproved = false, ShrinkageResults = result }, at, "Fixture", "Fixture").Html,
            new PublicComparisonReportPublishingService().Build(new PublicComparisonReportModel
                { PresetSlug = "fixture", Materials = [new PublicComparisonMaterialModel { MaterialId = "A", ShrinkageResults = result },
                    new PublicComparisonMaterialModel { MaterialId = "B" }] }, at, "Fixture", "Fixture").Html,
            new PublicManufacturerReportPublishingService().Build(new PublicManufacturerReportModel
                { ManufacturerSlug = "fixture", Materials = [new PublicManufacturerMaterialModel { MaterialId = "A", ShrinkageResults = result }] }, at, "Fixture", "Fixture").Html,
            new PublicMaterialSummaryReportPublishingService().Build(new PublicMaterialSummaryReportModel
                { Materials = [new PublicMaterialSummaryRowModel { MaterialId = "A", ShrinkageResults = result }] }, at, "Fixture", "Fixture").Html,
            new PublicPrintingRecommendationReportPublishingService().Build(new PublicPrintingRecommendationReportModel
                { MaterialId = "A", ShrinkageResults = result }, at, "Fixture", "Fixture").Html
        };
        var pipeline = new ReportingDataPipelineService().BuildPayload([new ReportingMaterialInput("A", new Dictionary<string, object?>(),
            new MaterialResults("A", null, null, null, at) { Shrinkage = source })]);
        var generated = new ReportGeneratorService().BuildReport(pipeline).MaterialReports.Single();
        return result is { MeanPercent: 0, RadarScore: 100, Samples: 5, CvPercent: null } &&
            Build(ShrinkageStatistics.Build(null)) is null && RenderHtml(null) == "" &&
            !json.Contains("PRIVATE", StringComparison.Ordinal) && !json.Contains("Lengths", StringComparison.Ordinal) &&
            RenderHtml(result).Contains("0%", StringComparison.Ordinal) && RenderText(result).Contains("samples: 5/5", StringComparison.Ordinal) &&
            generated.ShrinkageResults == result && generated.Sections.Any(section => section.Title == "Shrinkage — 80 mm model") &&
            reports.All(html => html.Contains("shrinkage-report-evidence", StringComparison.Ordinal) && !html.Contains("PRIVATE-SHRINKAGE-NOTES", StringComparison.Ordinal));
    }
}
