using FilamentDbApp.Data;
using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FilamentDbApp.Services;

/// <summary>Independent reference examples and disposable SQLite contracts; never accesses owner data.</summary>
public static class FlexuralVerification
{
    public static bool VerifyCalculations() => CalculationFailures().Count == 0;

    public static IReadOnlyList<string> CalculationFailures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add(name); }
        bool Near(double? actual, double expected, double tolerance = 0.000001) =>
            actual is double value && double.IsFinite(value) && Math.Abs(value - expected) <= tolerance;
        var method = FlexuralMethod.Default;
        FlexuralSpecimen Specimen(double d1 = 0.5, double f1 = 10, double d2 = 1.5, double f2 = 30) =>
            new() { SpecimenNumber = 1, D1 = d1, F1 = f1, D2 = d2, F2 = f2,
                PositionsConfirmed = true, Outcome = FlexuralOutcome.CompletedAtTarget };
        FlexuralSpecimenResult Calc(FlexuralSpecimen sample, FlexuralEquipment? equipment = null) =>
            FlexuralCalculationService.Calculate(sample, method, equipment);

        Check(Near(Calc(Specimen(0.51, 6.5, 1.51, 29.5)).EstimatedModulusMPa, 2355.2), "A PLA modulus");
        Check(Near(Calc(Specimen(0.52, 7.8, 1.50, 22.5)).EstimatedModulusMPa, 1536), "B PETG modulus");
        Check(Near(Calc(Specimen(0.50, 15.5, 1.47, 50)).EstimatedModulusMPa, 3642.061855670103), "C PET-CF modulus");
        Check(Near(Calc(Specimen(0.49, 2, 1.50, 6.5)).EstimatedModulusMPa, 456.237623762376), "D PP modulus");

        var endpoint = Specimen(); endpoint.EndF = 113; endpoint.EndD = 5.99;
        var e = Calc(endpoint);
        Check(Near(e.FinalStressMPa, 67.8) && Near(e.ActualFinalStrainPercent, 3.509765625) &&
            Near(e.StressAtApprox35PercentMPa, 67.8) && e.FlexuralStrengthMPa is null,
            "E measured endpoint is approximate strain stress, not strength");

        var fracture = Specimen(); fracture.Outcome = FlexuralOutcome.Fractured;
        fracture.MaxF = 145; fracture.EndF = 140; fracture.EndD = 4.2;
        var f = Calc(fracture);
        Check(Near(f.FlexuralStrengthMPa, 87) && Near(f.StressAtBreakMPa, 84) &&
            Near(f.StrainAtBreakPercent, 2.4609375) && f.StressAtApprox35PercentMPa is null &&
            f.FinalStressMPa is null && Near(f.DeflectionAtBreakMm, 4.2), "F fracture uses separate maximum and pre-break force");

        fracture.EndD = 1.2; fracture.F2 = null;
        var early = Calc(fracture);
        Check(early.EstimatedModulusMPa is null && Near(early.FlexuralStrengthMPa, 87) &&
            Near(early.StressAtBreakMPa, 84), "G early fracture preserves fracture metrics");
        fracture.F2 = 30;
        Check(Calc(fracture).EstimatedModulusMPa is null && Calc(fracture).Errors.Count > 0,
            "G recorded second point after fracture cannot establish modulus");

        var unavailable = Specimen(); unavailable.Outcome = FlexuralOutcome.NotMeasurable;
        unavailable.EndF = 113; unavailable.MaxF = 145;
        var h = Calc(unavailable);
        Check(h.EstimatedModulusMPa is null && h.FlexuralStrengthMPa is null && h.FinalStressMPa is null &&
            h.MaximumMeasuredStressMPa is null, "H not measurable never becomes numeric zero");
        Check(e.MaximumMeasuredStressMPa is null && e.FlexuralStrengthMPa is null,
            "I missing maximum remains missing despite final force");

        var invalid = Specimen(1.5, 10, 0.5, 30); invalid.EndF = 113;
        var j = Calc(invalid);
        Check(j.EstimatedModulusMPa is null && j.Errors.Count > 0 && Near(j.FinalStressMPa, 67.8),
            "J invalid modulus interval does not erase valid endpoint");
        invalid = Specimen(); invalid.F2 = 10;
        Check(Calc(invalid).EstimatedModulusMPa is null && Calc(invalid).Errors.Count > 0,
            "Nonpositive force slope is not modulus");

        var statistics = FlexuralStatisticsService.Metric([2000, 2100, 2200, 2300, 2400]);
        Check(statistics.Count == 5 && Near(statistics.Mean, 2200) &&
            Near(statistics.StandardDeviation, 158.113883008419) && Near(statistics.CvPercent, 7.186994682201),
            "K independent sample SD and CV reference");
        Check(Near(statistics.Min, 2000) && Near(statistics.Max, 2400) && Near(statistics.Median, 2200),
            "Metric range and median");
        var missing = FlexuralStatisticsService.Metric([null, double.NaN]);
        var singleton = FlexuralStatisticsService.Metric([0, null]);
        var zeros = FlexuralStatisticsService.Metric([0, 0]);
        Check(missing.Count == 0 && missing.Mean is null && singleton.Count == 1 && Near(singleton.Mean, 0) &&
            singleton.StandardDeviation is null && singleton.CvPercent is null && Near(zeros.StandardDeviation, 0) && zeros.CvPercent is null,
            "Missing, singleton and genuine zero have different statistical contracts");

        var complete = Specimen(); complete.EndF = 100;
        var broken = Specimen(); broken.Outcome = FlexuralOutcome.Fractured;
        broken.EndD = 1.2; broken.F2 = null; broken.EndF = 80; broken.MaxF = 90;
        var excluded = Specimen(); excluded.IsExcluded = true; excluded.ExclusionReason = "Misaligned fixture";
        var notMeasurable = Specimen(); notMeasurable.Outcome = FlexuralOutcome.NotMeasurable;
        var aborted = Specimen(); aborted.Outcome = FlexuralOutcome.Aborted;
        var series = new FlexuralTestSeries { Specimens = [complete, broken, excluded, notMeasurable, aborted] };
        var summary = FlexuralStatisticsService.Summarize(series);
        Check(summary.Modulus.Count == 1 && summary.FinalStress.Count == 1 && summary.Strength.Count == 1 &&
            summary.BreakStress.Count == 1 && summary.FractureCount == 1 && summary.ValidOutcomeCount == 2 &&
            Near(summary.FractureRatePercent, 50) && summary.ExcludedCount == 1,
            "Per-metric counts and fracture denominator exclude unavailable and excluded specimens");

        var geometry = Specimen(); geometry.EndF = 100; geometry.ActualThicknessMm = 2;
        var l = Calc(geometry);
        Check(Near(l.EstimatedModulusMPa, 16384) && Near(l.FinalStressMPa, 240) &&
            Near(FlexuralCalculationService.TargetDisplacement(method, 2), 11.946666666666667) &&
            Near(FlexuralCalculationService.TargetDisplacement(method), 5.973333333333333),
            "L measured thickness controls cubic modulus, quadratic stress and target displacement");

        endpoint.PositionsConfirmed = false;
        var unconfirmed = Calc(endpoint);
        Check(unconfirmed.EstimatedModulusMPa is null && unconfirmed.StressAtApprox35PercentMPa is null &&
            unconfirmed.Warnings.Count > 0, "Nominal positions require explicit confirmation");
        endpoint.PositionsConfirmed = true; endpoint.EndD = 7;
        Check(Near(Calc(endpoint).FinalStressMPa, 67.8) && Calc(endpoint).StressAtApprox35PercentMPa is null,
            "Off-target endpoint retains actual stress without approximate 3.5% classification");
        endpoint.MaxF = 50;
        Check(Calc(endpoint).MaximumMeasuredStressMPa is null && Calc(endpoint).Errors.Count > 0 &&
            Near(Calc(endpoint).FinalStressMPa, 67.8), "Inconsistent maximum is invalid independently of endpoint");
        endpoint.MaxF = null;
        var limited = Calc(endpoint, new FlexuralEquipment { MaximumForceN = 100 });
        Check(limited.FinalStressMPa is null && Near(limited.EstimatedModulusMPa, 2048),
            "Gauge capacity is metric specific");

        var zero = Specimen(); zero.EndF = 0;
        Check(Near(Calc(zero).FinalStressMPa, 0), "Measured zero remains numeric");
        zero.IsExcluded = true; zero.ExclusionReason = "Fixture slipped";
        Check(Calc(zero).FinalStressMPa is null && Calc(zero).EstimatedModulusMPa is null,
            "Excluded specimen contributes no result");
        var lowForce = Calc(Specimen(0.49, 2, 1.50, 6.5), new FlexuralEquipment { ForceResolutionN = 0.5 });
        Check(Near(lowForce.ForceResolutionRatio, 9) && lowForce.Warnings.Any(text => text.Contains("Low force", StringComparison.Ordinal)),
            "Low-force resolution warning uses confirmed resolution");
        var unknown = Calc(Specimen());
        Check(unknown.ForceResolutionRatio is null && unknown.Warnings.Any(text => text.Contains("unknown", StringComparison.OrdinalIgnoreCase)),
            "Unknown equipment inputs stay unknown");
        var peak = Specimen(); peak.Outcome = FlexuralOutcome.PeakObserved; peak.MaxF = 100; peak.EndF = 80;
        peak.PeakDisplacementMm = 1.2;
        Check(Calc(peak).EstimatedModulusMPa is null && Near(Calc(peak).FlexuralStrengthMPa, 60),
            "Peak before second modulus point preserves strength but suppresses modulus");
        peak.PeakDisplacementMm = 2;
        Check(Near(Calc(peak).EstimatedModulusMPa, 2048), "Modulus points before a confirmed peak remain valid");
        foreach (var badWidth in new[] { 0d, -1d, double.NaN, double.PositiveInfinity })
        {
            var bad = Specimen(); bad.ActualWidthMm = badWidth;
            Check(Calc(bad).EstimatedModulusMPa is null && Calc(bad).Errors.Count > 0, "Invalid geometry " + badWidth);
        }
        FlexuralTestSeries CountSeries(string id, FlexuralSpecimen sample, bool development = false) =>
            new() { MaterialID = id, IsDevelopment = development, Specimens = [sample] };
        var measuredZero = Specimen(); measuredZero.F1 = null; measuredZero.F2 = null; measuredZero.EndF = 0;
        var excludedCountSample = Specimen(); excludedCountSample.IsExcluded = true; excludedCountSample.ExclusionReason = "fixture";
        var countRows = new[] {
            CountSeries("A", measuredZero), CountSeries("A", Specimen()),
            CountSeries("B", excludedCountSample), CountSeries("C", new FlexuralSpecimen()),
            CountSeries("D", Specimen(), true), CountSeries("INACTIVE", Specimen()),
            CountSeries("N/A", new FlexuralSpecimen { Outcome = FlexuralOutcome.NotMeasurable, EndF = 12 }) };
        Check(FlexuralStatisticsService.CountMeasuredMaterials(countRows, ["A", "B", "C", "D", "N/A"]) == 1,
            "Footer counts active measured materials once; zero included, missing/excluded/development/inactive/not measurable omitted");
        Check(FlexuralStatisticsService.CountMeasuredMaterials([CountSeries("a", measuredZero)], ["A"]) == 1,
            "Footer material identity is case insensitive");
        failures.AddRange(ExtendedCalculationFailures());
        failures.AddRange(PositionAcceptanceFailures());
        return failures;
    }

    public static IReadOnlyList<string> PositionAcceptanceFailures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Position provenance: " + name); }
        bool Near(double? actual, double expected) => actual is double value && Math.Abs(value - expected) < 1e-8;
        var method = FlexuralMethod.Extended;
        var nominalReference = FlexuralCalculationService.TargetDisplacement(method);
        FlexuralSpecimen NewSample() => new() { EndD = null, RefD = nominalReference,
            Outcome = FlexuralOutcome.CompletedAtReference, PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
        void Commit(FlexuralSpecimen sample, string property, double? value)
        {
            typeof(FlexuralSpecimen).GetProperty(property)!.SetValue(sample, value);
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, property);
        }
        var sample = NewSample();
        Check(!sample.PositionsConfirmed && !FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D1", method) &&
            !FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "RefD", method), "new defaults are unperformed");
        Commit(sample, "F1", 10);
        Check(FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D1", method) &&
            !FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D2", method) &&
            !sample.PositionsConfirmed && sample.PositionAcceptance!.D1!.Origin == FlexuralPositionOrigin.NominalDefault,
            "F1 commit accepts only current nominal D1, never global history flag");
        Commit(sample, "F2", 32);
        Check(Near(FlexuralCalculationService.Calculate(sample, method).EstimatedModulusMPa, 2252.8) &&
            FlexuralCalculationService.Calculate(sample, method).Warnings.Any(w => w.Contains("not independently", StringComparison.Ordinal)),
            "automatic nominal points preserve modulus with explicit nominal provenance warning");
        Check(FlexuralCalculationService.Calculate(sample, method).ReferenceStrainPercent is null,
            "unperformed reference default does not become a completed reading");
        Commit(sample, "RefF", 113);
        Check(Near(FlexuralCalculationService.Calculate(sample, method).ReferenceStressMPa, 67.8) &&
            Near(FlexuralCalculationService.Calculate(sample, method).ReferenceStrainPercent, 3.5) &&
            sample.RefD == nominalReference && sample.RefD != Math.Round(nominalReference, 2) &&
            sample.PositionAcceptance!.Reference!.Origin == FlexuralPositionOrigin.NominalDefault,
            "Ref force accepts full-precision nominal reference without raw rounding");
        Commit(sample, "RefD", 6.0);
        Check(sample.RefD == 6.0 && Near(FlexuralCalculationService.Calculate(sample, method).ReferenceStrainPercent, 3.515625) &&
            sample.PositionAcceptance!.Reference!.Origin == FlexuralPositionOrigin.ManualOverride,
            "actual 6.00 mm is retained and used rather than theoretical target");
        Commit(sample, "RefF", null);
        Check(!FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "RefD", method) && sample.RefD == 6 &&
            sample.PositionAcceptance!.Reference!.Origin == FlexuralPositionOrigin.ManualOverride &&
            sample.PositionAcceptance.Reference.State == FlexuralPositionAcceptanceState.Unperformed,
            "force clear unperforms only its pair while raw override and origin survive");
        Commit(sample, "RefF", 113);
        Commit(sample, "MaxF", 138);
        Check(sample.MaxD is null && !FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "MaxD", method) &&
            Near(FlexuralCalculationService.Calculate(sample, method).MaximumMeasuredStressMPa, 82.8) &&
            FlexuralCalculationService.Calculate(sample, method).StrainAtMaximumForcePercent is null && !sample.PeakConfirmed,
            "Max force invents neither displacement nor peak confirmation");
        Commit(sample, "MaxD", 9.2);
        Check(Near(FlexuralCalculationService.Calculate(sample, method).StrainAtMaximumForcePercent, 5.390625),
            "explicit Max D is accepted independently");
        sample.Outcome = FlexuralOutcome.Fractured;
        Commit(sample, "BreakF", 125);
        Check(sample.BreakD is null && FlexuralCalculationService.Calculate(sample, method).StrainAtBreakPercent is null &&
            Near(FlexuralCalculationService.Calculate(sample, method).StressAtBreakMPa, 75), "Break force does not invent Break D");
        Commit(sample, "BreakD", 11.5);
        Commit(sample, "BreakF", null);
        Check(Near(FlexuralCalculationService.Calculate(sample, method).StrainAtBreakPercent, 6.73828125) &&
            FlexuralCalculationService.Calculate(sample, method).StressAtBreakMPa is null,
            "independent fracture displacement survives missing pre-fracture force");
        sample.ActualThicknessMm = 3.9;
        Check(!FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D1", method), "raw geometry mutation cannot reuse stale snapshot");
        FlexuralPositionAcceptanceService.InvalidateForGeometryChange(sample, method);
        Check(FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D1", method) &&
            FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "RefD", method) && sample.RefD == 6,
            "explicit geometry correction preserves actual recorded positions and refreshes fixed-point evidence");
        var nominal = NewSample(); Commit(nominal, "RefF", 100); nominal.ActualThicknessMm = 3.9;
        FlexuralPositionAcceptanceService.InvalidateForGeometryChange(nominal, method);
        Check(!FlexuralPositionAcceptanceService.IsPositionAccepted(nominal, "RefD", method) && nominal.RefD == nominalReference,
            "geometry correction invalidates nominal-derived reference without replacing raw value");
        var invalid = NewSample(); Commit(invalid, "F1", -1);
        Check(!FlexuralPositionAcceptanceService.IsPositionAccepted(invalid, "D1", method), "negative force cannot accept nominal point");
        invalid.F1 = 20;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(invalid, method, "F1", new FlexuralEquipment { MaximumForceN = 10 });
        Check(!FlexuralPositionAcceptanceService.IsPositionAccepted(invalid, "D1", method), "capacity-exceeding force cannot accept nominal point");
        invalid = NewSample(); invalid.D1 = null; Commit(invalid, "F1", 10);
        Check(invalid.PositionAcceptance!.D1!.State == FlexuralPositionAcceptanceState.Missing, "force commit preserves missing displacement");
        invalid = NewSample(); invalid.Outcome = FlexuralOutcome.Fractured; Commit(invalid, "BreakD", 1.2); Commit(invalid, "RefF", 100);
        Check(!FlexuralPositionAcceptanceService.IsPositionAccepted(invalid, "RefD", method) &&
            invalid.PositionAcceptance!.Reference!.State == FlexuralPositionAcceptanceState.NotApplicable,
            "reference force does not accept an unreachable post-fracture nominal position");
        var legacy = ExtendedExample(); var legacyBefore = JsonSerializer.Serialize(legacy);
        _ = FlexuralCalculationService.Calculate(legacy, method);
        Check(JsonSerializer.Serialize(legacy) == legacyBefore && legacy.PositionAcceptance is null && legacy.PositionsConfirmed,
            "calculation does not rewrite historical provenance");
        legacy.F1 = 12; FlexuralPositionAcceptanceService.ApplyCommittedEdit(legacy, method, "F1");
        Check(legacy.PositionsConfirmed && legacy.PositionAcceptance!.D2 is null &&
            FlexuralPositionAcceptanceService.IsPositionAccepted(legacy, "D2", method), "one touched historical point leaves other historical confirmations unchanged");
        var missing = NewSample();
        Check(FlexuralPositionAcceptanceService.IsUnchangedNominal(missing, method, "D1") &&
            !FlexuralPositionAcceptanceService.IsUnchangedNominal(ExtendedExample(), method, "D1"), "force-first skip never assumes unknown legacy provenance");
        Commit(missing, "D1", 0.5);
        Check(!FlexuralPositionAcceptanceService.IsUnchangedNominal(missing, method, "D1"), "explicit operator override remains keyboard accessible");
        return failures;
    }

    private static FlexuralSpecimen ExtendedExample() => new()
    {
        SpecimenNumber = 1, D1 = 0.5, F1 = 10, D2 = 1.5, F2 = 32,
        EndD = null, EndF = null, RefD = 5.973333333333333, RefF = 113,
        MaxD = 9.2, MaxF = 138, PeakConfirmed = true,
        BreakD = 11.5, BreakF = 125, Outcome = FlexuralOutcome.Fractured,
        PositionsConfirmed = true
    };

    public static IReadOnlyList<string> ExtendedCalculationFailures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Extended: " + name); }
        bool Near(double? actual, double expected) => actual is double value && double.IsFinite(value) && Math.Abs(value - expected) < 0.000001;
        var method = FlexuralMethod.Extended;
        FlexuralSpecimenResult Calc(FlexuralSpecimen sample, FlexuralEquipment? equipment = null, FlexuralMethod? configuration = null) =>
            FlexuralCalculationService.Calculate(sample, configuration ?? method, equipment);
        var specimen = ExtendedExample();
        var result = Calc(specimen);
        Check(Near(result.EstimatedModulusMPa, 2252.8) && Near(result.ReferenceStressMPa, 67.8) &&
            Near(result.ReferenceStrainPercent, 3.5) && Near(result.StressAtApprox35PercentMPa, 67.8),
            "independent reference and unchanged modulus survive later fracture");
        Check(Near(result.MaximumMeasuredStressMPa, 82.8) && Near(result.ConfirmedPeakStressMPa, 82.8) &&
            Near(result.ExtendedFlexuralPeakStressMPa, 82.8) && Near(result.FlexuralStrengthMPa, 82.8) &&
            Near(result.DeflectionAtMaximumForceMm, 9.2) && Near(result.StrainAtMaximumForcePercent, 5.390625),
            "confirmed synthetic maximum is strength with an informational beyond-reference peak subset");
        Check(Near(result.StressAtBreakMPa, 75) && Near(result.StrainAtBreakPercent, 6.73828125) &&
            Near(result.DeflectionAtBreakMm, 11.5), "synthetic fracture differs from maximum");
        Check(method.MethodVersion == "1.1" && FlexuralMethod.Default.MethodVersion == "1.0" &&
            method.MethodID != FlexuralMethod.Default.MethodID && method.MaxExtendedDisplacementMm is null,
            "new provisional method identity has no invented extended limit");
        Check((int)FlexuralOutcome.CompletedAtTarget == 1 && (int)FlexuralOutcome.Fractured == 2 &&
            (int)FlexuralOutcome.Invalid == 7 && (int)FlexuralOutcome.CompletedAtReference > 7,
            "persisted original outcome numbers do not change");

        specimen = ExtendedExample(); specimen.PeakConfirmed = false;
        result = Calc(specimen);
        Check(Near(result.MaximumMeasuredStressMPa, 82.8) && result.ConfirmedPeakStressMPa is null &&
            result.ExtendedFlexuralPeakStressMPa is null && result.FlexuralStrengthMPa is null,
            "fracture and maximum force do not invent explicit peak confirmation");
        specimen.Outcome = FlexuralOutcome.StoppedBeforePeak; specimen.BreakD = null; specimen.BreakF = null;
        result = Calc(specimen);
        Check(Near(result.MaximumMeasuredStressMPa, 82.8) && result.ConfirmedPeakStressMPa is null &&
            result.StressAtBreakMPa is null, "stopped while increasing retains only measured maximum");
        specimen.PeakConfirmed = true;
        Check(Calc(specimen).ConfirmedPeakStressMPa is null && Calc(specimen).Errors.Count > 0,
            "contradictory stopped-before-peak outcome cannot receive confirmed stress");
        specimen.PeakConfirmed = false; specimen.Outcome = FlexuralOutcome.PeakObserved;
        Check(Calc(specimen).ConfirmedPeakStressMPa is null && Calc(specimen).Warnings.Count > 0,
            "outcome label is not peak evidence");

        specimen = ExtendedExample(); specimen.MaxD = null;
        result = Calc(specimen);
        Check(Near(result.MaximumMeasuredStressMPa, 82.8) && result.DeflectionAtMaximumForceMm is null &&
            result.StrainAtMaximumForcePercent is null && result.ExtendedFlexuralPeakStressMPa is null &&
            result.FlexuralStrengthMPa is null, "missing maximum displacement preserves force stress but not scope classification");
        specimen = ExtendedExample(); specimen.MaxF = null;
        result = Calc(specimen);
        Check(Near(result.MaximumMeasuredStressMPa, 75) && result.ConfirmedPeakStressMPa is null &&
            result.DeflectionAtMaximumForceMm is null && result.StrainAtMaximumForcePercent is null,
            "observed maximum is retained without inventing its location from a missing declared maximum");
        specimen = ExtendedExample(); specimen.BreakF = null;
        result = Calc(specimen);
        Check(result.StressAtBreakMPa is null && Near(result.StrainAtBreakPercent, 6.73828125) &&
            Near(result.ReferenceStressMPa, 67.8) && Near(result.EstimatedModulusMPa, 2252.8),
            "missing pre-fracture force does not erase break position, reference or modulus");
        specimen = ExtendedExample(); specimen.BreakD = null;
        result = Calc(specimen);
        Check(result.StrainAtBreakPercent is null && Near(result.StressAtBreakMPa, 75) &&
            Near(result.ReferenceStressMPa, 67.8) && Near(result.EstimatedModulusMPa, 2252.8),
            "missing fracture position is not invented and does not invalidate earlier metrics");
        specimen = ExtendedExample(); specimen.MaxD = 12;
        result = Calc(specimen);
        Check(Near(result.MaximumMeasuredStressMPa, 82.8) && result.DeflectionAtMaximumForceMm is null &&
            result.ExtendedFlexuralPeakStressMPa is null && Near(result.StressAtBreakMPa, 75) && result.Errors.Count > 0,
            "maximum after fracture invalidates location independently of force and break stress");
        specimen = ExtendedExample(); specimen.MaxF = 100;
        result = Calc(specimen);
        Check(Near(result.MaximumMeasuredStressMPa, 75) && result.ConfirmedPeakStressMPa is null &&
            result.DeflectionAtMaximumForceMm is null && result.Errors.Count > 0 && Near(result.ReferenceStressMPa, 67.8) &&
            Near(result.StressAtBreakMPa, 75), "inconsistent declared maximum preserves observed stress without inventing peak or position");
        specimen = ExtendedExample(); specimen.MaxF = 124.9;
        Check(Near(Calc(specimen, new FlexuralEquipment { ForceAccuracyN = 0.2 }).MaximumMeasuredStressMPa, 75),
            "explicit confirmed force tolerance is applied without changing raw data");
        specimen = ExtendedExample(); specimen.RefD = 6.4;
        result = Calc(specimen);
        Check(Near(result.ReferenceStressMPa, 67.8) && result.StressAtApprox35PercentMPa is null,
            "off-target reference remains actual reference stress only");
        specimen = ExtendedExample(); specimen.BreakD = 1.2; specimen.MaxD = 1;
        result = Calc(specimen);
        Check(result.EstimatedModulusMPa is null && result.ReferenceStressMPa is null &&
            result.ReferenceStrainPercent is null && Near(result.StressAtBreakMPa, 75) && result.Errors.Count > 0,
            "early fracture prevents later modulus/reference without erasing fracture force");
        specimen = ExtendedExample(); specimen.Outcome = FlexuralOutcome.CompletedAtReference;
        result = Calc(specimen);
        Check(Near(result.StressAtBreakMPa, 75) && Near(result.StrainAtBreakPercent, 6.73828125) &&
            Near(result.ReferenceStressMPa, 67.8) && specimen.Outcome == FlexuralOutcome.CompletedAtReference,
            "valid break evidence derives fracture without mutating the stored outcome during calculation");
        specimen = ExtendedExample(); specimen.MaxD = 0; specimen.BreakD = 0;
        result = Calc(specimen);
        Check(result.DeflectionAtMaximumForceMm is null && result.StrainAtBreakPercent is null && result.Errors.Count > 0,
            "maximum and fracture displacement require positive values");
        specimen = ExtendedExample(); specimen.NonLinearBeforeD2 = true;
        Check(Calc(specimen).Warnings.Any(message => message.Contains("nonlinear", StringComparison.OrdinalIgnoreCase)),
            "observed pre-D2 nonlinearity requires review");
        specimen = ExtendedExample();
        result = Calc(specimen, new FlexuralEquipment { MaximumForceN = 130 });
        Check(Near(result.MaximumMeasuredStressMPa, 75) && result.ConfirmedPeakStressMPa is null &&
            Near(result.ReferenceStressMPa, 67.8) && Near(result.StressAtBreakMPa, 75),
            "capacity excludes the invalid declared maximum while valid observed forces remain available");
        result = Calc(specimen, configuration: method with { MaxExtendedDisplacementMm = 10 });
        Check(Near(result.StrainAtBreakPercent, 6.73828125) &&
            result.Warnings.Any(message => message.Contains("method limit", StringComparison.OrdinalIgnoreCase)),
            "confirmed displacement limit warns without truncating observations");
        Check(Calc(specimen).Warnings.Any(message => message.Contains("unknown", StringComparison.OrdinalIgnoreCase)) &&
            Calc(specimen).Warnings.Any(message => message.Contains("nominal engineering", StringComparison.OrdinalIgnoreCase)),
            "unknown limits and large-deflection limitations stay explicit");
        specimen.PositionsConfirmed = false;
        Check(Calc(specimen).StrainAtMaximumForcePercent is null && Calc(specimen).ReferenceStrainPercent is null,
            "default or unconfirmed positions do not become deformation measurements");

        var confirmed = ExtendedExample();
        var unpeaked = ExtendedExample(); unpeaked.PeakConfirmed = false; unpeaked.Outcome = FlexuralOutcome.StoppedBeforePeak;
        unpeaked.BreakD = unpeaked.BreakF = null; unpeaked.MaxF = 120;
        var earlyBreak = ExtendedExample(); earlyBreak.F1 = earlyBreak.F2 = earlyBreak.RefD = earlyBreak.RefF = null;
        earlyBreak.MaxD = null; earlyBreak.MaxF = 9; earlyBreak.PeakConfirmed = false; earlyBreak.BreakD = 1.2; earlyBreak.BreakF = 8;
        var excluded = ExtendedExample(); excluded.IsExcluded = true; excluded.ExclusionReason = "Fixture slip";
        var unavailable = ExtendedExample(); unavailable.Outcome = FlexuralOutcome.NotMeasurable;
        var summary = FlexuralStatisticsService.Summarize(new FlexuralTestSeries
            { Method = method, Specimens = [confirmed, unpeaked, earlyBreak, excluded, unavailable] });
        Check(summary.Modulus.Count == 2 && summary.ReferenceStress.Count == 2 && Near(summary.ReferenceStress.Mean, 67.8) &&
            summary.MaximumStress.Count == 3 && Near(summary.MaximumStress.Mean, 53.4) &&
            summary.ConfirmedPeakStress.Count == 1 && summary.ExtendedPeakStress.Count == 1 &&
            Near(summary.ExtendedPeakStress.Mean, 82.8) && summary.MaximumDeflection.Count == 2 &&
            summary.MaximumStrain.Count == 2 && summary.BreakStress.Count == 2,
            "each property has its own valid population; unconfirmed maxima do not enter confirmed peaks");
        Check(summary.ValidOutcomeCount == 3 && summary.FractureCount == 2 && summary.ConfirmedPeakCount == 1 &&
            summary.ReferenceCompletionCount == 2 && Near(summary.FractureRatePercent, 200d / 3) &&
            Near(summary.ConfirmedPeakRatePercent, 100d / 3) && Near(summary.ReferencePositionCompletionRatePercent, 200d / 3),
            "fracture, confirmed-peak and reference-completion rates use valid attempted outcomes");
        var observationOnly = FlexuralStatisticsService.Summarize(new FlexuralTestSeries
        {
            Method = method, Specimens = [
                new FlexuralSpecimen { EndD = null, Outcome = FlexuralOutcome.Fractured },
                new FlexuralSpecimen { EndD = null, Outcome = FlexuralOutcome.StoppedBeforePeak },
                new FlexuralSpecimen { EndD = null, Outcome = FlexuralOutcome.NotMeasurable },
                new FlexuralSpecimen { EndD = null, Outcome = FlexuralOutcome.Aborted }]
        });
        Check(observationOnly.ValidOutcomeCount == 1 && observationOnly.FractureCount == 0 &&
            Near(observationOnly.FractureRatePercent, 0) && Near(observationOnly.ConfirmedPeakRatePercent, 0) &&
            Near(observationOnly.ReferencePositionCompletionRatePercent, 0) && observationOnly.Modulus.Count == 0 &&
            observationOnly.ReferenceStress.Count == 0 && observationOnly.MaximumStress.Count == 0 && observationOnly.BreakStress.Count == 0,
            "automatic fracture needs valid break evidence; explicit stop remains terminal without invented measurements");
        observationOnly = FlexuralStatisticsService.Summarize(new FlexuralTestSeries { Method = method,
            Specimens = [new FlexuralSpecimen { EndD = null, Outcome = FlexuralOutcome.PeakObserved, PeakConfirmed = true }] });
        Check(observationOnly.ConfirmedPeakCount == 0 && observationOnly.ConfirmedPeakRatePercent is null &&
            observationOnly.ConfirmedPeakStress.Count == 0 && observationOnly.ExtendedPeakStress.Count == 0,
            "a peak checkbox alone does not fabricate a terminal attempt or quantitative peak stress");
        return failures;
    }

    public static bool VerifyPersistence()
    {
        try { return PersistenceFailures().Count == 0; }
        catch { return false; }
    }

    public static IReadOnlyList<string> PersistenceFailures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add(name); }
        using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        connection.Open();
        using (var seed = connection.CreateCommand())
        {
            seed.CommandText = "CREATE TABLE NativeMaterialManagerRows(MaterialID TEXT PRIMARY KEY); INSERT INTO NativeMaterialManagerRows VALUES('FLEX-A'),('FLEX-B');";
            seed.ExecuteNonQuery();
        }
        LocalDatabase.EnsureFlexuralSchema(connection);
        LocalDatabase.EnsureFlexuralSchema(connection);
        var first = new FlexuralTestSeries { MaterialID = "FLEX-A", SeriesID = "SERIES-A", Notes = "Óbreytt hrá gögn", Specimens =
            [new FlexuralSpecimen { SpecimenID = "SPEC-A", SpecimenNumber = 1, F1 = 6.5, D1 = 0.51, F2 = 29.5, D2 = 1.51,
                EndF = 113, EndD = 5.99, PositionsConfirmed = true, Outcome = FlexuralOutcome.CompletedAtTarget }] };
        var second = new FlexuralTestSeries { MaterialID = "FLEX-B", SeriesID = "SERIES-B", Specimens =
            [new FlexuralSpecimen { SpecimenID = "SPEC-B", SpecimenNumber = 1, EndF = 0, Outcome = FlexuralOutcome.NotMeasurable }] };
        LocalDatabase.WriteFlexuralSeries(connection, [first, second]);
        string Snapshot() => JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection));
        var original = Snapshot();
        var loaded = LocalDatabase.ReadFlexuralSeries(connection);
        Check(loaded.Count == 2 && loaded.Single(row => row.SeriesID == "SERIES-A").Notes == first.Notes,
            "Normalized specimen and Unicode series roundtrip");
        var a = loaded.Single(row => row.SeriesID == "SERIES-A").Specimens.Single();
        Check(a.MaxF is null && a.EndF == 113 && a.D1 == 0.51 && a.PositionsConfirmed,
            "Nullable maximum and actual displacement survive persistence");
        Check(loaded.Single(row => row.SeriesID == "SERIES-B").Specimens.Single().EndF == 0,
            "Stored measured zero differs from NULL");

        bool Reject(Action action)
        {
            try { action(); return false; }
            catch (InvalidOperationException) { return true; }
            catch (ArgumentException) { return true; }
            catch (SqliteException) { return true; }
        }
        FlexuralTestSeries Clone(FlexuralTestSeries row) => JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(row))!;
        var invalid = Clone(first); invalid.MaterialID = "MISSING";
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Missing material is rejected without mutation");
        invalid = Clone(first); invalid.Specimens.Add(Clone(first).Specimens.Single());
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Duplicate specimen number/identity rejected without mutation");
        invalid = Clone(first); invalid.Specimens.Single().F1 = -1;
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Negative raw force is rejected without mutation");
        invalid = Clone(first); invalid.Specimens.Single().F1 = double.NaN;
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Nonfinite raw force is rejected without mutation");
        invalid = Clone(first); invalid.Specimens.Single().IsExcluded = true;
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Exclusion requires recorded reason");
        invalid = Clone(first); invalid.Method = first.Method with { DefaultThicknessMm = 3 };
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Used method identity cannot silently change geometry");
        invalid = Clone(first); invalid.Method = first.Method with { MethodID = "3DPI-FLEX-001:2.0", MethodVersion = "2.0" };
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Historical series cannot silently change associated method version");
        invalid = Clone(second); invalid.Specimens.Single().SpecimenID = "SPEC-A";
        invalid.Specimens.Single().DevelopmentPoints.Add(new FlexuralMeasurementPoint
            { PointNumber = 1, ActualDisplacementMm = 1, ForceN = 999 });
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [invalid])) && Snapshot() == original,
            "Specimen identity cannot overwrite another series or its development points");
        var changed = Clone(first); changed.Notes = "Must roll back";
        invalid = Clone(second); invalid.MaterialID = "MISSING";
        Check(Reject(() => LocalDatabase.WriteFlexuralSeries(connection, [changed, invalid])) && Snapshot() == original,
            "Later failed row rolls back whole save");

        foreach (var sql in new[] { "DELETE FROM NativeMaterialManagerRows WHERE MaterialID='FLEX-A';",
            "UPDATE NativeMaterialManagerRows SET MaterialID='RENAMED' WHERE MaterialID='FLEX-A';" })
            Check(Reject(() => { using var cmd = connection.CreateCommand(); cmd.CommandText = sql; cmd.ExecuteNonQuery(); }) && Snapshot() == original,
                "Supported material history protects relationship");
        changed = Clone(first); changed.Notes = "Saved independently";
        LocalDatabase.WriteFlexuralSeries(connection, [changed]);
        Check(LocalDatabase.ReadFlexuralSeries(connection).Single(row => row.SeriesID == "SERIES-B").MaterialID == "FLEX-B",
            "Filtered save preserves other material series");
        var history = Clone(first); history.SeriesID = "SERIES-HISTORY"; history.Specimens.Single().SpecimenID = "SPEC-HISTORY";
        history.PrintOrientation = "Upright";
        LocalDatabase.WriteFlexuralSeries(connection, [history]);
        Check(LocalDatabase.ReadFlexuralSeries(connection).Count(row => row.MaterialID == "FLEX-A") == 2,
            "Historical series and different orientations coexist without pooling");
        LocalDatabase.EnsureFlexuralSchema(connection);
        using var backup = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        backup.Open(); connection.BackupDatabase(backup);
        Check(JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(backup)) == Snapshot(), "Whole database backup retains all normalized flexural records");
        using var integrity = connection.CreateCommand(); integrity.CommandText = "PRAGMA integrity_check;";
        Check(integrity.ExecuteScalar()?.ToString() == "ok", "SQLite integrity");
        using var relationships = connection.CreateCommand(); relationships.CommandText = "PRAGMA foreign_key_check;";
        using var reader = relationships.ExecuteReader(); Check(!reader.Read(), "SQLite relationship integrity");
        failures.AddRange(MigrationFailures());
        failures.AddRange(PositionProvenancePersistenceFailures());
        return failures;
    }

    private static IReadOnlyList<string> PositionProvenancePersistenceFailures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Position persistence: " + name); }
        using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        connection.Open();
        using (var seed = connection.CreateCommand())
        {
            seed.CommandText = "CREATE TABLE NativeMaterialManagerRows(MaterialID TEXT PRIMARY KEY); INSERT INTO NativeMaterialManagerRows VALUES('AUTO-POS'),('LEGACY-POS');";
            seed.ExecuteNonQuery();
        }
        LocalDatabase.EnsureFlexuralSchema(connection);
        var method = FlexuralMethod.Extended;
        var sample = new FlexuralSpecimen { SpecimenID = "AUTO-POS-SPEC", SpecimenNumber = 1, EndD = null,
            D1 = .5, F1 = 10, D2 = 1.5, F2 = 32, RefD = FlexuralCalculationService.TargetDisplacement(method), RefF = 113,
            Outcome = FlexuralOutcome.CompletedAtReference, PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
        foreach (var field in new[] { "F1", "F2", "RefF" }) FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, field);
        var series = new FlexuralTestSeries { SeriesID = "AUTO-POS-SERIES", MaterialID = "AUTO-POS", Method = method,
            PublicationApproved = true, IsSelectedForPublication = true, Specimens = [sample] };
        var legacy = new FlexuralTestSeries { SeriesID = "LEGACY-POS-SERIES", MaterialID = "LEGACY-POS", Method = method,
            Specimens = [ExtendedExample()] };
        legacy.Specimens.Single().SpecimenID = "LEGACY-POS-SPEC";
        LocalDatabase.WriteFlexuralSeries(connection, [series, legacy]);
        string Snapshot() => JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection));
        var original = Snapshot();
        var saved = LocalDatabase.ReadFlexuralSeries(connection).Single(s => s.MaterialID == "AUTO-POS");
        var savedSample = saved.Specimens.Single();
        Check(!savedSample.PositionsConfirmed && savedSample.RefD == sample.RefD &&
            savedSample.RefD != Math.Round(FlexuralCalculationService.TargetDisplacement(method), 2) &&
            JsonSerializer.Serialize(savedSample.PositionAcceptance) == JsonSerializer.Serialize(sample.PositionAcceptance),
            "normalized SQLite roundtrip preserves per-reading evidence and full raw precision");
        Check(saved.PublicationApproved && saved.IsSelectedForPublication && saved.Method.MethodVersion == "1.1",
            "provenance persistence does not alter publication approval or method version");
        LocalDatabase.EnsureFlexuralSchema(connection);
        Check(Snapshot() == original && LocalDatabase.ReadFlexuralSeries(connection).Single(s => s.MaterialID == "LEGACY-POS")
            .Specimens.Single().PositionAcceptance is null, "ordinary schema/startup does not add provenance to historical readings");
        var changed = JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(saved))!;
        changed.Specimens.Single().RefD = 6;
        var rejected = false;
        try { LocalDatabase.WriteFlexuralSeries(connection, [changed]); }
        catch (InvalidOperationException) { rejected = true; }
        Check(rejected && Snapshot() == original, "stale displacement acceptance rejected before SQLite mutation");
        changed = JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(saved))!;
        changed.Specimens.Single().PositionAcceptance!.Reference!.Origin = (FlexuralPositionOrigin)999;
        rejected = false;
        try { LocalDatabase.WriteFlexuralSeries(connection, [changed]); }
        catch (InvalidOperationException) { rejected = true; }
        Check(rejected && Snapshot() == original, "malformed provenance rejected without business-state mutation");
        return failures;
    }

    public static IReadOnlyList<string> MigrationFailures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Migration: " + name); }
        using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        connection.Open();
        using (var schema = connection.CreateCommand())
        {
            // Exact schema47 flexural shape, before any extended columns exist.
            schema.CommandText = """
CREATE TABLE NativeMaterialManagerRows(MaterialID TEXT PRIMARY KEY);
INSERT INTO NativeMaterialManagerRows VALUES('MIGRATION');
CREATE TABLE FlexuralTestMethods(MethodID TEXT PRIMARY KEY NOT NULL,ConfigurationJson TEXT NOT NULL);
CREATE TABLE FlexuralEquipment(EquipmentID TEXT PRIMARY KEY NOT NULL,ConfigurationJson TEXT NOT NULL);
CREATE TABLE FlexuralTestSeries(SeriesID TEXT PRIMARY KEY NOT NULL,MaterialID TEXT NOT NULL,MethodID TEXT NOT NULL,
 EquipmentID TEXT NOT NULL,MetadataJson TEXT NOT NULL,IsSelectedForPublication INTEGER NOT NULL DEFAULT 0,
 PublicationApproved INTEGER NOT NULL DEFAULT 0,UpdatedUtc TEXT NOT NULL,
 FOREIGN KEY(MaterialID) REFERENCES NativeMaterialManagerRows(MaterialID) ON DELETE RESTRICT ON UPDATE RESTRICT,
 FOREIGN KEY(MethodID) REFERENCES FlexuralTestMethods(MethodID) ON DELETE RESTRICT ON UPDATE RESTRICT,
 FOREIGN KEY(EquipmentID) REFERENCES FlexuralEquipment(EquipmentID) ON DELETE RESTRICT ON UPDATE RESTRICT);
CREATE TABLE FlexuralTestSpecimens(SpecimenID TEXT PRIMARY KEY NOT NULL,SeriesID TEXT NOT NULL,SpecimenNumber INTEGER NOT NULL CHECK(SpecimenNumber>0),
 ActualWidthMm REAL,ActualThicknessMm REAL,ActualSupportSpanMm REAL,D1 REAL,F1 REAL,D2 REAL,F2 REAL,
 EndD REAL,EndF REAL,MaxF REAL,Outcome INTEGER NOT NULL,MetadataJson TEXT NOT NULL,UNIQUE(SeriesID,SpecimenNumber),
 FOREIGN KEY(SeriesID) REFERENCES FlexuralTestSeries(SeriesID) ON DELETE RESTRICT ON UPDATE RESTRICT);
CREATE TABLE FlexuralMeasurementPoints(SpecimenID TEXT NOT NULL,PointNumber INTEGER NOT NULL CHECK(PointNumber>0),TargetDisplacementMm REAL,
 ActualDisplacementMm REAL,ForceN REAL,IsExcluded INTEGER NOT NULL,ExclusionReason TEXT NOT NULL,
 PRIMARY KEY(SpecimenID,PointNumber),FOREIGN KEY(SpecimenID) REFERENCES FlexuralTestSpecimens(SpecimenID) ON DELETE RESTRICT ON UPDATE RESTRICT);
""";
            schema.ExecuteNonQuery();
        }
        var methodJson = JsonSerializer.Serialize(FlexuralMethod.Default);
        using (var settings = connection.CreateCommand())
        {
            settings.CommandText = "INSERT INTO FlexuralTestMethods VALUES($method,$json);INSERT INTO FlexuralEquipment VALUES($equipment,$equipmentJson);";
            settings.Parameters.AddWithValue("$method", FlexuralMethod.Default.MethodID);
            settings.Parameters.AddWithValue("$json", methodJson);
            settings.Parameters.AddWithValue("$equipment", new FlexuralEquipment().EquipmentID);
            settings.Parameters.AddWithValue("$equipmentJson", JsonSerializer.Serialize(new FlexuralEquipment()));
            settings.ExecuteNonQuery();
        }
        var legacy = new[]
        {
            new FlexuralSpecimen { SpecimenID = "OLD-REFERENCE", SpecimenNumber = 1, EndD = 5.99, EndF = 113,
                F1 = 10, F2 = 32, MaxF = 138, PositionsConfirmed = true, Outcome = FlexuralOutcome.CompletedAtTarget },
            new FlexuralSpecimen { SpecimenID = "OLD-BREAK", SpecimenNumber = 2, EndD = 4.2, EndF = 140,
                F1 = 10, F2 = 32, MaxF = 145, PositionsConfirmed = true, Outcome = FlexuralOutcome.Fractured },
            new FlexuralSpecimen { SpecimenID = "OLD-AMBIGUOUS", SpecimenNumber = 3, EndD = 7, EndF = 113,
                F1 = 10, F2 = 32, MaxF = 138, PeakObserved = true, PeakDisplacementMm = 9.2,
                PositionsConfirmed = true, Outcome = FlexuralOutcome.PeakObserved }
        };
        var oldSeries = new FlexuralTestSeries { SeriesID = "OLD-SERIES", MaterialID = "MIGRATION", Method = FlexuralMethod.Default };
        using (var series = connection.CreateCommand())
        {
            series.CommandText = "INSERT INTO FlexuralTestSeries VALUES($id,'MIGRATION',$method,$equipment,$json,0,0,'2026-12-06T00:00:00Z');";
            series.Parameters.AddWithValue("$id", oldSeries.SeriesID);
            series.Parameters.AddWithValue("$method", oldSeries.Method.MethodID);
            series.Parameters.AddWithValue("$equipment", oldSeries.Equipment.EquipmentID);
            series.Parameters.AddWithValue("$json", JsonSerializer.Serialize(oldSeries)); series.ExecuteNonQuery();
        }
        foreach (var sample in legacy)
        {
            var originalMetadata = JsonNode.Parse(JsonSerializer.Serialize(sample))!.AsObject();
            foreach (var key in new[] { "RefD", "RefF", "MaxD", "PeakConfirmed", "BreakD", "BreakF", "LegacyMigrationReview", "NonLinearBeforeD2" })
                originalMetadata.Remove(key);
            using var insert = connection.CreateCommand();
            insert.CommandText = "INSERT INTO FlexuralTestSpecimens VALUES($id,'OLD-SERIES',$number,NULL,NULL,NULL,0.5,10,1.5,32,$endD,$endF,$max,$outcome,$json);";
            insert.Parameters.AddWithValue("$id", sample.SpecimenID); insert.Parameters.AddWithValue("$number", sample.SpecimenNumber);
            insert.Parameters.AddWithValue("$endD", sample.EndD); insert.Parameters.AddWithValue("$endF", sample.EndF);
            insert.Parameters.AddWithValue("$max", sample.MaxF); insert.Parameters.AddWithValue("$outcome", (int)sample.Outcome);
            insert.Parameters.AddWithValue("$json", originalMetadata.ToJsonString()); insert.ExecuteNonQuery();
        }
        LocalDatabase.EnsureFlexuralSchema(connection);
        var migrated = LocalDatabase.ReadFlexuralSeries(connection).Single();
        var reference = migrated.Specimens.Single(s => s.SpecimenID == "OLD-REFERENCE");
        var broken = migrated.Specimens.Single(s => s.SpecimenID == "OLD-BREAK");
        var ambiguous = migrated.Specimens.Single(s => s.SpecimenID == "OLD-AMBIGUOUS");
        Check(migrated.Method.MethodID == FlexuralMethod.Default.MethodID && migrated.Method.MethodVersion == "1.0",
            "historical series keeps original method version");
        Check(reference.RefD == 5.99 && reference.RefF == 113 && reference.BreakD is null && reference.BreakF is null,
            "completed reference readings are mapped independently");
        Check(broken.BreakD == 4.2 && broken.BreakF == 140 && broken.RefD is null && broken.RefF is null,
            "fracture readings do not invent a reference measurement");
        Check(migrated.Specimens.All(s => s.MaxD is null && !s.PeakConfirmed) &&
            migrated.Specimens.Select(s => s.MaxF).SequenceEqual(new double?[] { 138, 145, 138 }),
            "historical maximum force preserved without invented displacement or peak confirmation");
        Check(ambiguous.RefD is null && ambiguous.RefF is null && ambiguous.BreakD is null &&
            ambiguous.BreakF is null && !string.IsNullOrWhiteSpace(ambiguous.LegacyMigrationReview) &&
            ambiguous.EndD == 7 && ambiguous.EndF == 113 && ambiguous.PeakDisplacementMm == 9.2,
            "ambiguous historical semantics and original evidence remain reviewable");
        Check(reference.EndD == 5.99 && reference.EndF == 113 && broken.EndD == 4.2 && broken.EndF == 140,
            "original raw End fields remain available for historical recovery");
        using (var originalMethod = connection.CreateCommand())
        {
            originalMethod.CommandText = "SELECT ConfigurationJson FROM FlexuralTestMethods WHERE MethodID=$id;";
            originalMethod.Parameters.AddWithValue("$id", FlexuralMethod.Default.MethodID);
            Check((string?)originalMethod.ExecuteScalar() == methodJson, "original method configuration bytes unchanged");
        }
        var migratedJson = JsonSerializer.Serialize(migrated);
        LocalDatabase.EnsureFlexuralSchema(connection);
        Check(JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection).Single()) == migratedJson,
            "schema migration is idempotent");
        var newSeries = new FlexuralTestSeries { MaterialID = "MIGRATION", SeriesID = "EXTENDED-SERIES",
            Method = FlexuralMethod.Extended, Specimens = [ExtendedExample()] };
        newSeries.Specimens.Single().SpecimenID = "EXTENDED-SPECIMEN";
        LocalDatabase.WriteFlexuralSeries(connection, [newSeries]);
        var restored = LocalDatabase.ReadFlexuralSeries(connection).Single(s => s.SeriesID == newSeries.SeriesID);
        Check(restored.Method.MethodVersion == "1.1" && restored.Specimens.Single().RefF == 113 &&
            restored.Specimens.Single().MaxF == 138 && restored.Specimens.Single().MaxD == 9.2 &&
            restored.Specimens.Single().PeakConfirmed && restored.Specimens.Single().BreakF == 125 &&
            restored.Specimens.Single().BreakD == 11.5, "independent extended raw fields survive normalized SQLite roundtrip");
        var beforeLegacySave = JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection).Single(s => s.SeriesID == "OLD-SERIES"));
        LocalDatabase.WriteFlexuralSeries(connection, [migrated]);
        Check(JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection).Single(s => s.SeriesID == "OLD-SERIES")) == beforeLegacySave,
            "ordinary historical save does not erase mapped migration evidence");
        failures.AddRange(ExcelRecoveryFailures());
        return failures;
    }

    private static IReadOnlyList<string> ExcelRecoveryFailures()
    {
        var failures = new List<string>();
        var root = IOPath.GetFullPath(IOPath.Combine(IOPath.GetTempPath(), "3DPIceland-FlexuralRecovery-" + Guid.NewGuid().ToString("N")));
        IODirectory.CreateDirectory(root);
        try
        {
            var constructor = typeof(LocalDatabase).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null, [typeof(string)], modifiers: null) ?? throw new InvalidOperationException("Isolated database constructor missing.");
            var database = (LocalDatabase)constructor.Invoke([IOPath.Combine(root, "recovery.sqlite")]);
            using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = database.DatabasePath, ForeignKeys = true }.ToString()))
            {
                connection.Open(); using var material = connection.CreateCommand();
                material.CommandText = "INSERT INTO NativeMaterialManagerRows(MaterialID,UpdatedAtUtc) VALUES('FLEXURAL-RECOVERY','2026-12-06T00:00:00Z');";
                material.ExecuteNonQuery();
                var recoverySample = ExtendedExample();
                recoverySample.PositionsConfirmed = false;
                recoverySample.PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew();
                foreach (var field in new[] { "F1", "F2", "RefF", "MaxD", "MaxF", "BreakD", "BreakF" })
                    FlexuralPositionAcceptanceService.ApplyCommittedEdit(recoverySample, FlexuralMethod.Extended, field);
                LocalDatabase.WriteFlexuralSeries(connection, [new FlexuralTestSeries { MaterialID = "FLEXURAL-RECOVERY",
                    SeriesID = "RECOVERY-SERIES", Method = FlexuralMethod.Extended, Specimens = [recoverySample] }]);
            }
            var before = JsonSerializer.Serialize(database.LoadFlexuralSeries());
            var snapshot = database.CreateExcelRecoverySnapshot();
            var service = new ExcelDisasterRecoveryService();
            var workbookPath = IOPath.Combine(root, "recovery.xlsx");
            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            { service.AddRecoveryPackage(workbook, snapshot); workbook.SaveAs(workbookPath); }
            database.RestoreExcelRecoverySnapshot(service.LoadAndVerify(workbookPath));
            if (JsonSerializer.Serialize(database.LoadFlexuralSeries()) != before)
                failures.Add("Recovery: extended raw fields/method changed after governed Excel roundtrip");
            var legacySnapshot = database.CreateExcelRecoverySnapshot();
            var specimens = legacySnapshot.Tables.Single(t => t.TableName == "FlexuralTestSpecimens");
            var remove = new[] { "ReferenceDisplacementMm", "ReferenceForceN", "MaximumForceDisplacementMm", "PeakConfirmed",
                "BreakDisplacementMm", "BreakForceN", "LegacyMigrationReview" };
            foreach (var name in remove)
            {
                var index = specimens.Columns.IndexOf(name);
                specimens.Columns.RemoveAt(index);
                foreach (var row in specimens.Rows) row.RemoveAt(index);
            }
            // A schema47 package owns a v1.0 record, not a relabeled extended record.
            var series = legacySnapshot.Tables.Single(t => t.TableName == "FlexuralTestSeries");
            var metadataIndex = series.Columns.IndexOf("MetadataJson");
            var old = new FlexuralTestSeries { MaterialID = "FLEXURAL-RECOVERY", SeriesID = "RECOVERY-SERIES", Method = FlexuralMethod.Default };
            series.Rows.Single()[series.Columns.IndexOf("MethodID")] = FlexuralMethod.Default.MethodID;
            series.Rows.Single()[metadataIndex] = JsonSerializer.Serialize(old);
            var rowData = specimens.Rows.Single();
            rowData[specimens.Columns.IndexOf("Outcome")] = 1L;
            rowData[specimens.Columns.IndexOf("EndD")] = 5.99;
            rowData[specimens.Columns.IndexOf("EndF")] = 113d;
            var oldSample = ExtendedExample(); oldSample.Outcome = FlexuralOutcome.CompletedAtTarget;
            oldSample.SpecimenID = Convert.ToString(rowData[specimens.Columns.IndexOf("SpecimenID")], System.Globalization.CultureInfo.InvariantCulture)!;
            oldSample.EndD = 5.99; oldSample.EndF = 113;
            rowData[specimens.Columns.IndexOf("MetadataJson")] = JsonSerializer.Serialize(oldSample);
            var oldPackage = new ExcelRecoverySnapshot { SourceSchemaVersion = 47, ExportedAtUtc = legacySnapshot.ExportedAtUtc, Tables = legacySnapshot.Tables };
            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            { service.AddRecoveryPackage(workbook, oldPackage); workbook.SaveAs(workbookPath); }
            database.RestoreExcelRecoverySnapshot(service.LoadAndVerify(workbookPath));
            var recovered = database.LoadFlexuralSeries().Single();
            var sample = recovered.Specimens.Single();
            if (recovered.Method.MethodVersion != "1.0" || sample.RefD != 5.99 || sample.RefF != 113 ||
                sample.MaxD is not null || sample.PeakConfirmed || sample.BreakD is not null || sample.BreakF is not null)
                failures.Add("Recovery: schema47 Excel package did not preserve method and map unambiguous raw reference without invented peak/break");
        }
        catch (Exception ex) { failures.Add("Recovery: " + ex.GetBaseException().Message); }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (IOPath.GetDirectoryName(root) == IOPath.GetFullPath(IOPath.GetTempPath()).TrimEnd(IOPath.DirectorySeparatorChar) &&
                IOPath.GetFileName(root).StartsWith("3DPIceland-FlexuralRecovery-", StringComparison.Ordinal))
            {
                foreach (var file in IODirectory.EnumerateFiles(root)) IOFile.Delete(file);
                IODirectory.Delete(root);
            }
        }
        return failures;
    }
}
