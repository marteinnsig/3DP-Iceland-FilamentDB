using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp.Services.Website;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Pure approved-presentation export contracts; no database or production writes.</summary>
public static class FlexuralPostPeakExportVerification
{
    public static bool Verify() => Failures().Count == 0;
    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Flexural post-peak export: " + name); }
        bool Near(JsonElement value, double expected) => value.ValueKind == JsonValueKind.Number && Math.Abs(value.GetDouble() - expected) < 1e-7;
        var method = FlexuralSettingsService.CreateMethod(FlexuralSettingsService.CreateDefaultRows());
        var equipment = FlexuralSettingsService.CreateEquipment(method) with { GaugeSerialNumber = "PRIVATE-SERIAL" };
        var sample = new FlexuralSpecimen { SpecimenID = "EXPORT-SPEC-1", SpecimenNumber = 1, EndD = null,
            D1 = .5, F1 = 10, D2 = 1.51, F2 = 30.5, RefD = 5.97, RefF = 95.5, MaxD = 11.6, MaxF = 104.5,
            StopD = 20, StopF = 85.5, PeakConfirmed = true, PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew(),
            Operator = "PRIVATE-OPERATOR", Notes = "PRIVATE-NOTES", QualityFlags = "PRIVATE-FLAGS" };
        foreach (var field in new[] { "D1", "F1", "D2", "F2", "RefD", "RefF", "MaxD", "StopD", "StopF" })
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, field, equipment);
        var series = new FlexuralTestSeries { MaterialID = "PUBLIC-POST-PEAK", Method = method, Equipment = equipment,
            PublicationApproved = true, IsSelectedForPublication = true, Notes = "PRIVATE-SERIES", Operator = "PRIVATE-SERIES-OPERATOR",
            PrintingConditions = "PRIVATE-CONDITIONS", Specimens = [sample] };
        FlexuralTestSeries Copy() => JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(series))!;
        JsonDocument Export(FlexuralTestSeries source, bool details) => JsonDocument.Parse(JsonSerializer.Serialize(
            FlexuralWebsiteExportService.Build(source.MaterialID, [source], details)));
        using var compact = Export(series, false);
        var compactRoot = compact.RootElement;
        var compactBehavior = compactRoot.GetProperty("behavior");
        Check(compactRoot.GetProperty("exportSchemaVersion").GetInt32() == 2 &&
            compactBehavior.GetProperty("specimens").ValueKind == JsonValueKind.Null &&
            compactRoot.GetProperty("specimens").ValueKind == JsonValueKind.Null, "raw specimen details are opt-in under schema2");
        var statistics = compactBehavior.GetProperty("statistics");
        foreach (var (key, expected) in new[] { ("finalForceAtLimitN", 85.5), ("loadRetentionPercent", 85.5 / 104.5 * 100),
            ("loadRetentionAtLimitPercent", 85.5 / 104.5 * 100), ("postPeakLoadReductionPercent", (104.5 - 85.5) / 104.5 * 100),
            ("postPeakLoadReductionAtLimitPercent", (104.5 - 85.5) / 104.5 * 100), ("postPeakDisplacementMm", 8.4),
            ("postReferenceStressIncreasePercent", (104.5 - 95.5) / 95.5 * 100) })
        {
            var metric = statistics.GetProperty(key);
            Check(Near(metric.GetProperty("mean"), expected) && metric.GetProperty("validSpecimenCount").GetInt32() == 1 &&
                metric.GetProperty("excludedSpecimenCount").ValueKind == JsonValueKind.Number, "central paired statistic/count: " + key);
        }
        var survival = compactBehavior.GetProperty("survival");
        Check(Near(survival.GetProperty("ratePercent"), 100) && survival.GetProperty("successfulCount").GetInt32() == 1 &&
            survival.GetProperty("determinateCount").GetInt32() == 1 && survival.GetProperty("testedCount").GetInt32() == 1 &&
            survival.GetProperty("fracturedAtOrBeforeLimitCount").GetInt32() == 0 && survival.GetProperty("indeterminateCount").GetInt32() == 0 &&
            survival.GetProperty("excludedCount").GetInt32() == 0 && survival.GetProperty("plannedCount").GetInt32() == 5,
            "survival carries explicit numerator/evaluated/indeterminate/excluded/planned populations");
        using var detailed = Export(series, true);
        var detailedText = detailed.RootElement.GetRawText();
        var body = detailed.RootElement.GetProperty("behavior");
        var exportedSample = body.GetProperty("specimens")[0];
        var points = exportedSample.GetProperty("points").EnumerateArray().ToArray();
        Check(points.Length == 5 && points.Select(point => point.GetProperty("role").GetString()).SequenceEqual(
            new[] { "Modulus1", "Modulus2", "Reference", "Maximum", "Final" }) &&
            points.All(point => point.GetProperty("acquisitionTimestamp").ValueKind == JsonValueKind.Null),
            "only five recorded role points; no synthetic origin, fracture or acquisition times");
        var final = points.Single(point => point.GetProperty("role").GetString() == "Final");
        Check(Near(final.GetProperty("displacementMm"), 20) && Near(final.GetProperty("recordedDisplacementMm"), 20) &&
            Near(final.GetProperty("forceN"), 85.5) && Near(final.GetProperty("nominalStressMPa"), 51.3) &&
            Near(final.GetProperty("nominalStrainPercent"), 11.71875) && final.GetProperty("positionAccepted").GetBoolean() &&
            final.GetProperty("positionOrigin").GetString() == "ManualOverride" && Near(final.GetProperty("nominalDisplacementMm"), 20),
            "Final accepted/manual raw position, nominal target and central engineering values remain distinct");
        Check(exportedSample.GetProperty("materialId").GetString() == series.MaterialID &&
            exportedSample.GetProperty("specimenIdentifier").GetString() == sample.SpecimenID &&
            Near(exportedSample.GetProperty("widthMm"), 10) && Near(exportedSample.GetProperty("thicknessMm"), 4) &&
            Near(exportedSample.GetProperty("supportSpanMm"), 64) && exportedSample.GetProperty("dimensionsAreNominal").GetBoolean() &&
            exportedSample.GetProperty("quality").GetProperty("errors").ValueKind == JsonValueKind.Array &&
            exportedSample.GetProperty("quality").GetProperty("warnings").ValueKind == JsonValueKind.Array &&
            exportedSample.GetProperty("terminationOutcome").ValueKind == JsonValueKind.String &&
            exportedSample.GetProperty("terminationReason").ValueKind == JsonValueKind.String &&
            exportedSample.GetProperty("comparisonKey").ValueKind == JsonValueKind.String &&
            exportedSample.GetProperty("derived").GetProperty("loadRetentionPercent").ValueKind == JsonValueKind.Number &&
            !detailedText.Contains("PRIVATE-", StringComparison.Ordinal) &&
            body.GetProperty("connectionPolicy").GetString()!.Contains("No synthetic origin", StringComparison.Ordinal),
            "identity/geometry/generated quality/derived evidence retained without private notes, operators or gauge serial");
        var excluded = Copy(); excluded.Specimens[0].IsExcluded = true; excluded.Specimens[0].ExclusionReason = "PRIVATE-EXCLUSION";
        using var excludedExport = Export(excluded, true);
        Check(excludedExport.RootElement.GetProperty("behavior").GetProperty("specimens").GetArrayLength() == 0,
            "excluded specimen omitted from raw behavior export");
        var unapproved = Copy(); unapproved.PublicationApproved = false;
        var unselected = Copy(); unselected.IsSelectedForPublication = false;
        var development = Copy(); development.IsDevelopment = true;
        Check(new[] { unapproved, unselected, development }.All(source => FlexuralWebsiteExportService.Build(source.MaterialID, [source], true) is null),
            "approval/selection/non-development guards stay fail-closed");
        var same = Copy(); same.Method = same.Method with { MethodID = "DIFFERENT-IDENTITY" }; same.SeriesID = "DIFFERENT-SERIES";
        Check(FlexuralBehaviorExportService.ComparisonKey(series) == FlexuralBehaviorExportService.ComparisonKey(same), "identity alone does not split equivalent numeric configurations");
        var limit = Copy(); limit.Method = limit.Method with { MaxExtendedDisplacementMm = 19 };
        var radius = Copy(); radius.Equipment = radius.Equipment with { LoadingNoseRadiusMm = 6 };
        var supportRadius = Copy(); supportRadius.Equipment = supportRadius.Equipment with { SupportRollerRadiusMm = 3 };
        var span = Copy(); span.Method = span.Method with { SupportSpanMm = 60 };
        var orientation = Copy(); orientation.PrintOrientation = "Upright";
        Check(new[] { limit, radius, supportRadius, span, orientation }.All(source => FlexuralBehaviorExportService.ComparisonKey(series) != FlexuralBehaviorExportService.ComparisonKey(source)),
            "limit, radius, span and orientation changes split comparison configuration");
        var blank = Copy(); blank.Specimens = [new FlexuralSpecimen { SpecimenNumber = 1, D1 = .5, D2 = 1.5,
            RefD = FlexuralCalculationService.NominalReferencePosition(method), StopD = 20, EndD = null,
            PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() }];
        using var blankExport = Export(blank, true);
        Check(blankExport.RootElement.GetProperty("behavior").GetProperty("specimens")[0].GetProperty("points").GetArrayLength() == 0,
            "unperformed nominal positions never fabricate measurement points");
        var breakOnly = Copy(); breakOnly.Specimens[0].BreakD = 22;
        FlexuralObservationService.ApplyCommittedReadings(breakOnly.Specimens[0], equipment, method);
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(breakOnly.Specimens[0], method, "BreakD", equipment);
        using var breakOnlyExport = Export(breakOnly, true);
        var marker = breakOnlyExport.RootElement.GetProperty("behavior").GetProperty("specimens")[0].GetProperty("points")
            .EnumerateArray().Single(point => point.GetProperty("role").GetString() == "Fracture");
        Check(Near(marker.GetProperty("displacementMm"), 22) && marker.GetProperty("forceN").ValueKind == JsonValueKind.Null &&
            marker.GetProperty("nominalStressMPa").ValueKind == JsonValueKind.Null, "D-only fracture marker preserves missing force instead of zero");
        var unknownBreak = Copy(); unknownBreak.Specimens[0].BreakF = 80;
        FlexuralObservationService.ApplyCommittedReadings(unknownBreak.Specimens[0], equipment, method);
        using var unknownExport = Export(unknownBreak, true);
        var unknownMarker = unknownExport.RootElement.GetProperty("behavior").GetProperty("specimens")[0].GetProperty("points")
            .EnumerateArray().Single(point => point.GetProperty("role").GetString() == "Fracture");
        Check(unknownMarker.GetProperty("displacementMm").ValueKind == JsonValueKind.Null && Near(unknownMarker.GetProperty("forceN"), 80),
            "force-only fracture retains unknown displacement without substitution");
        return failures;
    }
}
