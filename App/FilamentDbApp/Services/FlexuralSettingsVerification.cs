using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Pure settings and historical-result examples; never opens a database or changes preferences.</summary>
public static class FlexuralSettingsVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool valid, string name) { if (!valid) failures.Add("Flexural settings: " + name); }
        bool Near(double? actual, double expected) => actual is double value && double.IsFinite(value) && Math.Abs(value - expected) < 1e-8;
        List<NativeSettingRecord> Rows() => FlexuralSettingsService.CreateDefaultRows().ToList();
        void Set(List<NativeSettingRecord> rows, string parameter, string value) => rows.Single(row => row.Parameter == parameter).Value = value;
        var defaults = Rows();
        var baseline = FlexuralMethod.Extended;
        var target = FlexuralCalculationService.TargetDisplacement(baseline);
        Check(FlexuralSettingsService.TryCreateMethod(defaults, out var defaultMethod, out _) &&
            defaults.Count == 4 && defaultMethod.MethodID != baseline.MethodID && defaultMethod.NominalStopDisplacementMm == 20 &&
            baseline.NominalStopDisplacementMm is null &&
            defaultMethod.FinalTargetStrainPercent == 3.5 && defaultMethod.NominalReferenceDisplacementMm is null &&
            FlexuralCalculationService.NominalReferencePosition(defaultMethod) == target &&
            defaults.Single(row => row.Parameter == "Reference D").Value == target.ToString("G17", CultureInfo.InvariantCulture) &&
            defaults.Single(row => row.Parameter == "End D").Value == "20" &&
            target != Math.Round(target, 2), "four defaults preserve full-precision reference and give new immutable snapshot a distinct 20 mm stop");

        var oldSeries = new FlexuralTestSeries { Method = baseline, Specimens = [new FlexuralSpecimen { RefD = target }] };
        var oldSnapshot = JsonSerializer.Serialize(oldSeries);
        var custom = Rows(); Set(custom, "D1", "0,6"); Set(custom, "D2", "1,7"); Set(custom, "Reference D", "6,0"); Set(custom, "End D", "19,0");
        Check(FlexuralSettingsService.TryCreateMethod(custom, out var method, out _) &&
            method.ModulusTargetD1Mm == .6 && method.ModulusTargetD2Mm == 1.7 &&
            method.NominalReferenceDisplacementMm == 6 && method.NominalStopDisplacementMm == 19 && method.FinalTargetStrainPercent == 3.5 &&
            method.MethodID != baseline.MethodID && method.MethodVersion == baseline.MethodVersion &&
            FlexuralCalculationService.NominalReferencePosition(method) == 6 &&
            FlexuralCalculationService.TargetDisplacement(method) == target,
            "decimal-comma positions create a separate snapshot without redefining 3.5% strain");
        Check(JsonSerializer.Serialize(oldSeries) == oldSnapshot && oldSeries.Method == baseline && oldSeries.Specimens[0].RefD == target,
            "new settings leave saved method snapshots and raw readings unchanged");
        const double preciseReference = 6.123456789012345;
        var preciseRows = Rows(); Set(preciseRows, "Reference D", preciseReference.ToString("G17", CultureInfo.InvariantCulture));
        var preciseMethod = FlexuralSettingsService.CreateMethod(preciseRows);
        var restoredMethod = JsonSerializer.Deserialize<FlexuralMethod>(JsonSerializer.Serialize(preciseMethod))!;
        Check(FlexuralCalculationService.NominalReferencePosition(preciseMethod) == preciseReference &&
            restoredMethod.NominalReferenceDisplacementMm == preciseReference && restoredMethod == preciseMethod,
            "custom position retains all raw precision through the method snapshot roundtrip");
        var sample = new FlexuralSpecimen { EndD = null, D1 = .6, D2 = 1.7, F1 = 10, F2 = 32,
            RefD = FlexuralCalculationService.NominalReferencePosition(method), RefF = 113,
            Outcome = FlexuralOutcome.CompletedAtReference, PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
        foreach (var property in new[] { "F1", "F2", "RefF" })
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, property);
        var result = FlexuralCalculationService.Calculate(sample, method);
        Check(sample.RefD == 6 && Near(result.ReferenceStrainPercent, 3.515625) && Near(result.ReferenceStressMPa, 67.8) &&
            Near(result.StressAtApprox35PercentMPa, 67.8) && Near(result.EstimatedModulusMPa, 102.4 * 22 / 1.1),
            "custom nominal 6.00 mm uses actual engineering strain and existing approximate-3.5% tolerance");
        var outside = Rows(); Set(outside, "Reference D", "7");
        var outsideMethod = FlexuralSettingsService.CreateMethod(outside);
        sample.RefD = FlexuralCalculationService.NominalReferencePosition(outsideMethod);
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, outsideMethod, "RefF");
        var outsideResult = FlexuralCalculationService.Calculate(sample, outsideMethod);
        Check(Near(outsideResult.ReferenceStrainPercent, 4.1015625) && outsideResult.StressAtApprox35PercentMPa is null,
            "arbitrary reference position outside tolerance is not labeled stress at approximate 3.5%");

        void Reject(Action<List<NativeSettingRecord>> change, string name)
        {
            var rows = Rows(); change(rows);
            Check(!FlexuralSettingsService.TryCreateMethod(rows, out _, out var error) && !string.IsNullOrWhiteSpace(error), name);
        }
        Reject(rows => rows.Add(rows[0]), "duplicate parameter rejected");
        Reject(rows => rows.RemoveAt(0), "missing parameter rejected");
        Reject(rows => rows[0].Parameter = "Unknown", "unknown parameter rejected");
        foreach (var value in new[] { "NaN", "Infinity", "-Infinity", "abc", "" })
            Reject(rows => Set(rows, "D1", value), "nonfinite or invalid value rejected: " + value);
        Reject(rows => Set(rows, "D1", "-0.1"), "negative position rejected");
        Reject(rows => Set(rows, "D2", "0.5"), "equal modulus positions rejected");
        Reject(rows => Set(rows, "D1", "2"), "reversed modulus positions rejected");
        Reject(rows => Set(rows, "Reference D", "1.5"), "reference must follow D2");
        Reject(rows => Set(rows, "End D", "1.5"), "stop must follow D2");
        Reject(rows => Set(rows, "End D", "1e308"), "stop causing arithmetic overflow rejected");
        Reject(rows => Set(rows, "Reference D", "1e308"), "reference causing arithmetic overflow rejected");
        Reject(rows => rows[0].Unit = "cm", "wrong unit rejected");
        Reject(rows => rows[0].Unit = "", "missing unit rejected");

        var nominalStop = new FlexuralSpecimen { EndD = null, StopD = defaultMethod.NominalStopDisplacementMm,
            PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
        Check(FlexuralObservationService.InferOutcome(nominalStop) == FlexuralOutcome.NotTested &&
            !FlexuralPositionAcceptanceService.IsPositionAccepted(nominalStop, "StopD", defaultMethod) &&
            FlexuralStatisticsService.Summarize(new FlexuralTestSeries { Method = defaultMethod, Specimens = [nominalStop] }).QualityStatus == "Not started",
            "unperformed nominal stop default alone does not create a performed attempt");
        var earlyBreak = JsonSerializer.Deserialize<FlexuralSpecimen>(JsonSerializer.Serialize(nominalStop))!;
        earlyBreak.BreakD = 10;
        FlexuralObservationService.ApplyCommittedReadings(earlyBreak);
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(earlyBreak, defaultMethod, "BreakD");
        Check(!FlexuralCalculationService.Calculate(earlyBreak, defaultMethod).Warnings.Any(text => text.Contains("coexist", StringComparison.Ordinal)),
            "unperformed endpoint default does not conflict with a recorded fracture");
        nominalStop.StopF = 10;
        FlexuralObservationService.ApplyCommittedReadings(nominalStop);
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(nominalStop, defaultMethod, "StopF");
        Check(nominalStop.Outcome == FlexuralOutcome.CompletedAtStop &&
            FlexuralPositionAcceptanceService.IsPositionAccepted(nominalStop, "StopD", defaultMethod) &&
            nominalStop.PositionAcceptance?.Stop?.Origin == FlexuralPositionOrigin.NominalDefault &&
            Near(FlexuralCalculationService.Calculate(nominalStop, defaultMethod).TerminalStrainPercent, 11.71875),
            "force-only endpoint commit accepts the snapshotted 20 mm nominal stop");
        nominalStop.StopF = 0;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(nominalStop, defaultMethod, "StopF");
        Check(FlexuralCalculationService.Calculate(nominalStop, defaultMethod).TerminalStressMPa == 0,
            "zero stop force remains a measured nominal endpoint");
        nominalStop.StopF = null;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(nominalStop, defaultMethod, "StopF");
        FlexuralObservationService.ApplyCommittedReadings(nominalStop);
        Check(nominalStop.StopD == 20 && nominalStop.Outcome == FlexuralOutcome.NotTested &&
            !FlexuralPositionAcceptanceService.IsPositionAccepted(nominalStop, "StopD", defaultMethod),
            "clearing force unperforms nominal stop while retaining its default");
        var historicalStop = new FlexuralSpecimen { StopF = 10, PositionsConfirmed = true };
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(historicalStop, baseline, "StopF");
        Check(historicalStop.StopD is null && !FlexuralPositionAcceptanceService.IsPositionAccepted(historicalStop, "StopD", baseline),
            "legacy force and global confirmation never invent a stop position");
        nominalStop.StopD = 18;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(nominalStop, defaultMethod, "StopD");
        nominalStop.StopF = 10;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(nominalStop, defaultMethod, "StopF");
        Check(nominalStop.StopD == 18 && nominalStop.PositionAcceptance?.Stop?.Origin == FlexuralPositionOrigin.ManualOverride &&
            FlexuralPositionAcceptanceService.IsPositionAccepted(nominalStop, "StopD", defaultMethod),
            "operator-entered 18 mm stop survives nominal 20 mm force commits");
        var shortStop = Rows(); Set(shortStop, "End D", "3");
        Check(FlexuralSettingsService.TryCreateMethod(shortStop, out var shortMethod, out _) && shortMethod.NominalStopDisplacementMm == 3,
            "a stop before the reference is allowed when it still follows D2");

        var first = new FlexuralSpecimen { SpecimenNumber = 1, D1 = .5, F1 = 5, D2 = 1.5, F2 = 15, EndD = target, EndF = 18,
            MaxF = 20, PositionsConfirmed = true, Outcome = FlexuralOutcome.CompletedAtTarget };
        var second = new FlexuralSpecimen { SpecimenNumber = 2, D1 = .5, F1 = 4.8, D2 = 1.5, F2 = 14, EndD = target, EndF = 17,
            MaxF = 21, PositionsConfirmed = true, Outcome = FlexuralOutcome.NotTested };
        var historical = new FlexuralTestSeries { Method = FlexuralMethod.Default, Specimens = [first, second] };
        var historicalSnapshot = JsonSerializer.Serialize(historical);
        var before = FlexuralStatisticsService.Summarize(historical);
        Check(before.Modulus.Count == 1 && Near(before.Modulus.Mean, 1024) && before.Modulus.StandardDeviation is null &&
            before.Modulus.CvPercent is null && before.Strength.Count == 0 &&
            JsonSerializer.Serialize(historical) == historicalSnapshot,
            "two populated historical samples give n=1 when second outcome is NotTested; no invented peak strength");
        var completed = JsonSerializer.Deserialize<FlexuralTestSeries>(historicalSnapshot)!;
        completed.Specimens[1].Outcome = FlexuralOutcome.CompletedAtTarget;
        var after = FlexuralStatisticsService.Summarize(completed);
        var expectedSd = 81.92 / Math.Sqrt(2);
        Check(after.Modulus.Count == 2 && Near(after.Modulus.Mean, 983.04) && Near(after.Modulus.StandardDeviation, expectedSd) &&
            Near(after.Modulus.CvPercent, expectedSd / 983.04 * 100) && after.Strength.Count == 0 &&
            JsonSerializer.Serialize(historical) == historicalSnapshot,
            "explicit completion on a clone gives n=2 with sample SD/CV while original data and missing peak remain unchanged");
        return failures;
    }
}
