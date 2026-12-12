using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Pure current-series transitions and read-only/historical boundaries.</summary>
public static class FlexuralAutomaticOutcomeVerification
{
    public static bool Verify() => Failures().Count == 0;
    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool pass, string name) { if (!pass) failures.Add("Flexural automatic outcome: " + name); }
        var method = FlexuralMethod.Extended;
        var equipment = new FlexuralEquipment { MaximumForceN = 200 };
        FlexuralSpecimen New(int number = 1) => new() { SpecimenNumber = number, D1 = .5, D2 = 1.5,
            RefD = FlexuralCalculationService.NominalReferencePosition(method), PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
        void Commit(FlexuralSpecimen sample, string field, double? value)
        {
            typeof(FlexuralSpecimen).GetProperty(field)!.SetValue(sample, value);
            FlexuralObservationService.ApplyCommittedReadings(sample, equipment, method);
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, field, equipment);
            FlexuralMaximumEntryService.ApplyCommittedEdit(sample, method, field, equipment);
            FlexuralObservationService.ApplyCommittedReadings(sample, equipment, method);
        }
        var sample = New();
        Check(FlexuralObservationService.DisplayStatus(sample, equipment) == "Not tested" && (int)FlexuralOutcome.InProgress == 11, "empty attempt and stable appended enum");
        Commit(sample, "F1", 10);
        Check(sample.Outcome == FlexuralOutcome.InProgress && FlexuralCalculationService.Calculate(sample, method, equipment).EstimatedModulusMPa is null, "one reading is partial without invented modulus");
        Commit(sample, "F2", 32);
        var pair = FlexuralCalculationService.Calculate(sample, method, equipment);
        Check(sample.Outcome == FlexuralOutcome.InProgress && pair.EstimatedModulusMPa is double modulus && Math.Abs(modulus - 2252.8) < 1e-8 && !sample.PeakConfirmed, "accepted pair gives immediate modulus without reference or peak");
        Commit(sample, "RefF", 113);
        Check(FlexuralObservationService.DisplayStatus(sample, equipment) == "Tested" && !sample.PeakConfirmed, "three forces complete reference without genuine peak");
        Commit(sample, "BreakD", 8);
        Check(sample.Outcome == FlexuralOutcome.Fractured && sample.BreakF is null && !sample.PeakConfirmed &&
            FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "BreakD", method) &&
            FlexuralCalculationService.Calculate(sample, method, equipment).StrainAtBreakPercent is double breakStrain &&
            Math.Abs(breakStrain - 4.6875) < 1e-8,
            "fracture position entered first is accepted with strain and never invents force or maximum");
        Commit(sample, "BreakD", null);
        Check(sample.Outcome == FlexuralOutcome.CompletedAtReference, "clearing fracture restores tested status");
        Commit(sample, "BreakF", 0);
        Check(sample.Outcome == FlexuralOutcome.Fractured && sample.BreakD is null && !sample.PeakConfirmed, "measured zero fracture force is valid without invented displacement");
        Commit(sample, "BreakF", null); Commit(sample, "RefF", null);
        Check(sample.Outcome == FlexuralOutcome.InProgress, "clearing reference returns to partial");
        var second = New(2); Commit(second, "F1", 10); Commit(second, "F2", 30);
        var series = new FlexuralTestSeries { Method = method, Equipment = equipment, Specimens = [sample, second] };
        var before = JsonSerializer.Serialize(series);
        var summary = FlexuralStatisticsService.Summarize(series);
        Check(summary.Modulus.Count == 2 && summary.Modulus.StandardDeviation > 0 && summary.Modulus.CvPercent > 0 &&
            summary.ValidOutcomeCount == 0 && summary.ReferenceStress.Count == 0 && summary.MaximumStress.Count == 2 &&
            series.Specimens.All(s => s.Outcome == FlexuralOutcome.InProgress), "two pending pairs give sample SD/CV independently of terminal status");
        Check(JsonSerializer.Serialize(series) == before, "summary and calculation reads leave serialized state unchanged");
        Commit(second, "MaxF", 40);
        var unpeaked = FlexuralCalculationService.Calculate(second, method, equipment);
        Check(unpeaked.EstimatedModulusMPa.HasValue && unpeaked.MaximumMeasuredStressMPa == 24 &&
            unpeaked.ConfirmedPeakStressMPa is null && !second.PeakConfirmed && second.MaxD is null,
            "maximum force requires neither peak checkbox nor fabricated maximum position for independent stress/modulus");
        var zero = New(); Commit(zero, "F1", 0); Commit(zero, "F2", 0);
        Check(zero.Outcome == FlexuralOutcome.InProgress && zero.F1 == 0 && zero.F2 == 0 && FlexuralCalculationService.Calculate(zero, method, equipment).EstimatedModulusMPa is null,
            "measured zero readings are retained but equal force cannot invent a valid modulus interval");
        Commit(zero, "F2", 10);
        Check(FlexuralCalculationService.Calculate(zero, method, equipment).EstimatedModulusMPa == 1024, "zero first force with a positive delta gives valid modulus");
        foreach (var invalid in new[] { double.NaN, double.PositiveInfinity, -1d, 201d })
        {
            var invalidSample = New(); Commit(invalidSample, "BreakF", invalid);
            Check(invalidSample.Outcome == FlexuralOutcome.NotTested && !invalidSample.PeakConfirmed, "invalid/capacity fracture force cannot establish status: " + invalid);
        }
        var excluded = New(); excluded.IsExcluded = true; excluded.ExclusionReason = "Fixture";
        Commit(excluded, "BreakD", 2);
        Check(excluded.Outcome == FlexuralOutcome.NotTested && FlexuralCalculationService.Calculate(excluded, method, equipment).EstimatedModulusMPa is null, "exclusion stays authoritative");
        foreach (var outcome in new[] { FlexuralOutcome.NotMeasurable, FlexuralOutcome.Aborted, FlexuralOutcome.Invalid })
        { var rejected = New(); rejected.Outcome = outcome; Commit(rejected, "BreakD", 2); Check(rejected.Outcome == outcome, "explicit rejection preserved: " + outcome); }
        foreach (var outcome in new[] { FlexuralOutcome.StoppedBeforePeak, FlexuralOutcome.EquipmentLimit, FlexuralOutcome.FixtureLimit })
        { var stopped = New(); stopped.Outcome = outcome; Commit(stopped, "F1", 10); Check(stopped.Outcome == outcome, "explicit stop preserved: " + outcome); }
        var historical = new FlexuralTestSeries { Method = FlexuralMethod.Default, Specimens = [new FlexuralSpecimen {
            D1 = .5, D2 = 1.5, F1 = 10, F2 = 32, PositionsConfirmed = true, Outcome = FlexuralOutcome.NotTested }] };
        var historicalBefore = JsonSerializer.Serialize(historical);
        Check(FlexuralStatisticsService.Summarize(historical).Modulus.Count == 0 && JsonSerializer.Serialize(historical) == historicalBefore,
            "historical NotTested remains unmeasured and unchanged");
        failures.AddRange(FlexuralCompletedMaximumVerification.Failures());
        return failures;
    }
}
