using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp.Services.Website;
using System.Text.Json;

namespace FilamentDbApp.Services;

public static class FlexuralExtendedIntegrationVerification
{
    public static bool VerifyExport()
    {
        var specimen = new FlexuralSpecimen { SpecimenNumber = 1, D1 = .5, F1 = 10, D2 = 1.5, F2 = 32,
            RefD = 5.973333, RefF = 113, MaxD = 9.2, MaxF = 138, PeakConfirmed = true,
            BreakD = 11.5, BreakF = 125, Outcome = FlexuralOutcome.Fractured, PositionsConfirmed = true,
            Notes = "PRIVATE-SPECIMEN", Operator = "PRIVATE-OPERATOR" };
        var series = new FlexuralTestSeries { MaterialID = "PUBLIC-FLEX", Method = FlexuralMethod.Extended,
            Notes = "PRIVATE-SERIES", PrintingConditions = "PRIVATE-PRINTING", Specimens = [specimen] };
        if (FlexuralWebsiteExportService.Build("PUBLIC-FLEX", [series]) is not null) return false;
        series.IsSelectedForPublication = series.PublicationApproved = true;
        var payload = FlexuralWebsiteExportService.Build("PUBLIC-FLEX", [series], true);
        using var doc = JsonDocument.Parse(JsonSerializer.Serialize(payload));
        var root = doc.RootElement;
        bool Mean(string key, double expected) => Math.Abs(root.GetProperty(key).GetProperty("mean").GetDouble() - expected) < 1e-7 &&
            root.GetProperty(key).GetProperty("validSpecimenCount").GetInt32() == 1;
        if (!Mean("estimatedFlexuralModulusMPa", 2252.8) || !Mean("referenceFlexuralStressMPa", 67.8) ||
            !Mean("maximumMeasuredFlexuralStressMPa", 82.8) || !Mean("extendedFlexuralPeakStressMPa", 82.8) ||
            !Mean("deflectionAtMaximumForceMm", 9.2) || !Mean("strainAtMaximumForcePercent", 5.390625) ||
            !Mean("stressAtBreakMPa", 75) || !Mean("flexuralStrengthMPa", 82.8) ||
            JsonSerializer.Serialize(payload).Contains("PRIVATE-", StringComparison.Ordinal)) return false;
        using var noDetails = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.Build("PUBLIC-FLEX", [series])));
        if (noDetails.RootElement.GetProperty("specimens").ValueKind != JsonValueKind.Null) return false;
        specimen.PeakConfirmed = false;
        using var unconfirmed = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.Build("PUBLIC-FLEX", [series])));
        if (unconfirmed.RootElement.GetProperty("extendedFlexuralPeakStressMPa").GetProperty("mean").ValueKind != JsonValueKind.Null ||
            unconfirmed.RootElement.GetProperty("flexuralStrengthMPa").GetProperty("mean").ValueKind != JsonValueKind.Null) return false;
        FlexuralMaximumEntryService.ApplyCommittedEdit(specimen, series.Method, "MaxF", series.Equipment);
        using var completed = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.Build("PUBLIC-FLEX", [series], true)));
        if (specimen.PeakConfirmed || Math.Abs(completed.RootElement.GetProperty("flexuralStrengthMPa").GetProperty("mean").GetDouble() - 82.8) > 1e-7 ||
            !completed.RootElement.GetProperty("specimens")[0].GetProperty("peakConfirmed").GetBoolean()) return false;
        specimen.MaxD = null;
        using var cleared = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.Build("PUBLIC-FLEX", [series], true)));
        if (cleared.RootElement.GetProperty("flexuralStrengthMPa").GetProperty("mean").ValueKind != JsonValueKind.Null ||
            cleared.RootElement.GetProperty("specimens")[0].GetProperty("peakConfirmed").GetBoolean()) return false;
        series.IsDevelopment = true;
        return FlexuralWebsiteExportService.Build("PUBLIC-FLEX", [series]) is null;
    }

    public static bool VerifyMethodology()
    {
        var section = new DocumentationEngineService().BuildDocument(new DateTime(2026, 12, 6)).Sections
            .SingleOrDefault(s => s.Id == "flexural-extended");
        if (section is null || !section.VisibleInWhitepaper) return false;
        var text = string.Join("\n", section.Details);
        using var stream = typeof(FlexuralExtendedIntegrationVerification).Assembly
            .GetManifestResourceStream("FilamentDbApp.Assets.Website.MethodologyPortal.html");
        if (stream is null) return false;
        using var reader = new System.IO.StreamReader(stream);
        var html = reader.ReadToEnd();
        return new[] { "2252.8", "82.8", "6.73828125", "no checkbox", "nominal engineering", "Provisional", "Version 1.0", "Version 1.1",
                "regardless of the 3.5% reference strain" }
            .All(marker => text.Contains(marker, StringComparison.Ordinal)) &&
            new[] { "methodology-flexural", "Extended Flexural Testing", "not measured data", "Max D/F", "Break D/F", "physical validation pending",
                "regardless of the 3.5% reference strain" }
            .All(marker => html.Contains(marker, StringComparison.OrdinalIgnoreCase));
    }
}
