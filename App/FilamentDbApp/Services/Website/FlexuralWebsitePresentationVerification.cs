using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Text.Json;

namespace FilamentDbApp.Services.Website;

/// <summary>Pure public/local-review and website transformation boundaries; no owner database access.</summary>
public static class FlexuralWebsitePresentationVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool ok, string name) { if (!ok) failures.Add("Flexural website: " + name); }
        var method = FlexuralSettingsService.CreateMethod(FlexuralSettingsService.CreateDefaultRows());
        var equipment = FlexuralSettingsService.CreateEquipment(method);
        var sample = new FlexuralSpecimen { SpecimenID = "WEBSITE-S1", SpecimenNumber = 1,
            D1 = .5, F1 = 10, D2 = 1.5, F2 = 30, RefD = 5.97, RefF = 95,
            MaxD = 11, MaxF = 104, StopD = 20, StopF = 85, PeakConfirmed = true,
            PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew(), Notes = "PRIVATE-NOTE" };
        foreach (var field in new[] { "D1", "F1", "D2", "F2", "RefD", "RefF", "MaxD", "StopD", "StopF" })
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, field, equipment);
        var draft = new FlexuralTestSeries { MaterialID = "LOCAL-FLEX", SeriesID = "DRAFT", Method = method,
            Equipment = equipment, PublicationApproved = false, IsSelectedForPublication = false,
            Specimens = [sample], Operator = "PRIVATE-OPERATOR" };
        var before = JsonSerializer.Serialize(draft);
        Check(FlexuralWebsiteExportService.Build(draft.MaterialID, [draft], true) is null, "draft remains excluded from public export");
        var review = FlexuralWebsiteExportService.BuildForLocalPreview(draft.MaterialID, [draft], true);
        using var json = JsonDocument.Parse(JsonSerializer.Serialize(review));
        var root = json.RootElement;
        var behavior = root.GetProperty("behavior");
        Check(root.GetProperty("localPreview").GetBoolean() && !root.GetProperty("publicationApproved").GetBoolean() &&
            behavior.GetProperty("localPreview").GetBoolean() && !behavior.GetProperty("publicationApproved").GetBoolean() &&
            !behavior.GetProperty("development").GetBoolean(), "local review retains truthful draft provenance");
        Check(behavior.GetProperty("specimens").GetArrayLength() == 1 &&
            !json.RootElement.GetRawText().Contains("PRIVATE-", StringComparison.Ordinal), "local point review retains public numeric allowlist");
        Check(before == JsonSerializer.Serialize(draft), "local review does not mutate approval, selection or readings");
        var comparison = JsonSerializer.Deserialize<FlexuralTestSeries>(before)!;
        for (var number = 2; number <= 5; number++)
        {
            var copy = JsonSerializer.Deserialize<FlexuralSpecimen>(JsonSerializer.Serialize(sample))!;
            copy.SpecimenID = "AVERAGE-" + number;
            copy.SpecimenNumber = number;
            copy.IsExcluded = number == 5;
            copy.D1 = number == 2 ? .6 : .8;
            copy.F1 = number switch { 2 => 0, 3 => null, 4 => -1, _ => 70 };
            copy.F2 = null;
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(copy, method, "D1", equipment);
            comparison.Specimens.Add(copy);
        }
        using (var averages = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.BuildForLocalPreview(comparison.MaterialID, [comparison]))))
        {
            var means = averages.RootElement.GetProperty("behavior").GetProperty("meanPoints").EnumerateArray()
                .ToDictionary(point => point.GetProperty("role").GetString()!);
            var first = means["Modulus1"];
            Check(first.GetProperty("validSpecimenCount").GetInt32() == 2 &&
                Math.Abs(first.GetProperty("displacementMm").GetDouble() - .55) < 1e-8 &&
                first.GetProperty("forceN").GetDouble() == 5 &&
                first.GetProperty("nominalSpecimenCount").GetInt32() == 2 &&
                Math.Abs(first.GetProperty("nominalStrainPercent").GetDouble() - .322265625) < 1e-8 &&
                first.GetProperty("nominalStressMPa").GetDouble() == 3,
                "mean coordinates use the same valid pairs including zero, excluding unpaired, invalid and excluded readings");
            Check(means["Modulus2"].GetProperty("validSpecimenCount").GetInt32() == 1 &&
                means["Modulus2"].GetProperty("forceN").GetDouble() == 30 && !means.ContainsKey("Fracture"),
                "each role has its own population and unrecorded stages stay absent");
        }
        using (var compact = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.BuildForLocalPreview(draft.MaterialID, [draft], false))))
            Check(compact.RootElement.GetProperty("behavior").GetProperty("meanPoints").ValueKind == JsonValueKind.Null,
                "summary-only output does not disclose point averages");
        var alternateGeometry = JsonSerializer.Deserialize<FlexuralSpecimen>(JsonSerializer.Serialize(sample))!;
        alternateGeometry.SpecimenID = "OTHER-GEOMETRY";
        alternateGeometry.SpecimenNumber = 2;
        alternateGeometry.ActualWidthMm = 12;
        Check(FlexuralBehaviorExportService.ComparisonKey(draft, sample) != FlexuralBehaviorExportService.ComparisonKey(draft, alternateGeometry),
            "actual specimen geometry splits force/endpoint comparison configurations");
        var mixed = JsonSerializer.Deserialize<FlexuralTestSeries>(before)!;
        mixed.Specimens.Add(alternateGeometry);
        using (var mixedJson = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.BuildForLocalPreview(mixed.MaterialID, [mixed]))))
            Check(!mixedJson.RootElement.GetProperty("behavior").GetProperty("fixtureMetadataKnown").GetBoolean() &&
                  !mixedJson.RootElement.GetProperty("behavior").GetProperty("configurationUniform").GetBoolean(),
                "mixed specimen configurations cannot masquerade as one fixed-endpoint cohort");
        var development = JsonSerializer.Deserialize<FlexuralTestSeries>(before)!; development.IsDevelopment = true;
        var unknownOverride = JsonSerializer.Deserialize<FlexuralTestSeries>(before)!;
        unknownOverride.Specimens[0].EquipmentOverride = equipment with { FixtureIdentifier = "" };
        using (var unknownJson = JsonDocument.Parse(JsonSerializer.Serialize(FlexuralWebsiteExportService.BuildForLocalPreview(unknownOverride.MaterialID, [unknownOverride]))))
            Check(!unknownJson.RootElement.GetProperty("behavior").GetProperty("fixtureMetadataKnown").GetBoolean(),
                "unknown specimen fixture overrides cannot inherit known series fixture eligibility");
        Check(FlexuralWebsiteExportService.BuildForLocalPreview(draft.MaterialID, [development], true) is null,
            "development series cannot silently enter material review rankings");
        var productionRejected = false;
        try
        {
            new WebsiteHtmlRendererService().RenderMainWebsite("<html></html>",
                JsonSerializer.Serialize(new { tensile = new[] { new { flexural = review } } }), DateTime.UnixEpoch, true, "verification");
        }
        catch (InvalidOperationException ex) { productionRejected = ex.Message.Contains("Draft Flexural review data", StringComparison.Ordinal); }
        Check(productionRejected, "Production rejects local-review payload before template generation");
        const string template = "<head></head><body>tensileChart<script>function renderAll(){}\n const w=560,h=580,cx=280,cy=315;</script></body>";
        var transformed = FlexuralWebsitePresentationService.Apply(template);
        Check(transformed.Contains(FlexuralWebsitePresentationService.Marker, StringComparison.Ordinal) &&
            FlexuralWebsitePresentationService.Apply(transformed) == transformed, "presentation transform is owned and idempotent");
        transformed = FlexuralWebsiteIntegrationService.Apply(transformed);
        var stale = transformed.Replace("<style id=\"flexuralWebsiteStyle\">", "<style id=\"flexuralWebsiteStyle\">/* old style */", StringComparison.Ordinal)
            .Replace(FlexuralWebsitePresentationService.Marker, FlexuralWebsitePresentationService.Marker + "\n/* old script */", StringComparison.Ordinal);
        Check(stale != transformed && FlexuralWebsitePresentationService.Apply(stale) == transformed,
            "reused template refreshes Flexural script and styles without changing integration or render hooks");
        Check(FlexuralWebsiteIntegrationService.Apply(transformed) == transformed &&
            !transformed.Contains("flexuralRadarModulus", StringComparison.Ordinal) &&
            transformed.Contains("flexuralIntegrationNumber(raw.flexuralModulusScore)", StringComparison.Ordinal) &&
            !transformed.Contains("/5000*100", StringComparison.Ordinal) &&
            transformed.Contains("metrics.push(['Flexural modulus'", StringComparison.Ordinal),
            "radar always includes the owner-approved modulus axis without a checkbox");
        Check(new[] { "Flexural Performance", "Extended Flexural Analysis", "Flexural Behavior Explorer",
            "sampleStandardDeviation", "validSpecimenCount", "validForProfile", "limitSelection", "fixtureMetadataKnown",
            "flexuralPicker", "meanPoints", "nominalSpecimenCount", "data-flexural-profile=\"role-means\"" }
            .All(marker => transformed.Contains(marker, StringComparison.Ordinal)), "five-stage presentation retains data, point and comparison contracts");
        var driftRejected = false;
        try { FlexuralWebsitePresentationService.Apply("<head></head><body></body>"); }
        catch (InvalidOperationException) { driftRejected = true; }
        Check(driftRejected, "unsupported template fails closed");
        return failures;
    }
}
