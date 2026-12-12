using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Current numeric maximum entry and untouched historical evidence remain distinct.</summary>
public static class FlexuralCompletedMaximumVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool pass, string name) { if (!pass) failures.Add("Flexural completed maximum: " + name); }
        var method = FlexuralMethod.Extended;
        var equipment = new FlexuralEquipment { MaximumForceN = 200 };
        FlexuralSpecimen New() => new() { SpecimenNumber = 1, EndD = null, EndF = null,
            PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
        void Commit(FlexuralSpecimen specimen, string field, double? value, FlexuralMethod? version = null)
        {
            var currentMethod = version ?? method;
            typeof(FlexuralSpecimen).GetProperty(field)!.SetValue(specimen, value);
            if (currentMethod.MethodVersion == "1.1")
                FlexuralObservationService.ApplyCommittedReadings(specimen, equipment, currentMethod);
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(specimen, currentMethod, field, equipment);
            FlexuralMaximumEntryService.ApplyCommittedEdit(specimen, currentMethod, field, equipment);
            if (currentMethod.MethodVersion == "1.1")
                FlexuralObservationService.ApplyCommittedReadings(specimen, equipment, currentMethod);
        }
        bool Established(FlexuralSpecimen specimen) => FlexuralMaximumEntryService.IsMaximumEstablished(specimen, method, equipment);
        FlexuralSpecimenResult Calc(FlexuralSpecimen specimen) => FlexuralCalculationService.Calculate(specimen, method, equipment);
        bool Near(double? actual, double expected) => actual is double value && Math.Abs(value - expected) < 1e-8;

        var maximum = New();
        Commit(maximum, "MaxD", 8);
        Check(maximum.CompletedMaximumEntryVersion == 1 && !Established(maximum) && Calc(maximum).FlexuralStrengthMPa is null,
            "position alone is incomplete and marks current entry without checkbox evidence");
        Commit(maximum, "MaxF", 50);
        Check(Established(maximum) && !maximum.PeakConfirmed && maximum.Outcome == FlexuralOutcome.PeakObserved &&
            FlexuralObservationService.DisplayStatus(maximum, equipment, method) == "Completed" &&
            Near(Calc(maximum).FlexuralStrengthMPa, 30) && Near(Calc(maximum).ExtendedFlexuralPeakStressMPa, 30),
            "accepted completed maximum pair produces strength immediately without the retired checkbox");
        var serialized = JsonSerializer.Serialize(maximum);
        var restarted = JsonSerializer.Deserialize<FlexuralSpecimen>(serialized)!;
        Check(restarted.CompletedMaximumEntryVersion == 1 && !restarted.PeakConfirmed && Established(restarted) &&
            Near(Calc(restarted).FlexuralStrengthMPa, 30) && JsonSerializer.Serialize(maximum) == serialized,
            "marker and numeric qualification roundtrip while calculation leaves source unchanged");
        Commit(restarted, "BreakD", 8); Commit(restarted, "BreakF", 50);
        Check(restarted.Outcome == FlexuralOutcome.Fractured && Established(restarted) &&
            Near(Calc(restarted).FlexuralStrengthMPa, 30) && Near(Calc(restarted).StressAtBreakMPa, 30),
            "maximum at fracture permits matching force and displacement without a checkbox");
        var firstFracture = New(); Commit(firstFracture, "BreakD", 8);
        Check(firstFracture.Outcome == FlexuralOutcome.Fractured &&
            FlexuralPositionAcceptanceService.IsPositionAccepted(firstFracture, "BreakD", method) &&
            Near(Calc(firstFracture).StrainAtBreakPercent, 4.6875) && firstFracture.BreakF is null &&
            Calc(firstFracture).FlexuralStrengthMPa is null && firstFracture.CompletedMaximumEntryVersion is null,
            "first fracture position gets accepted strain without a force or completed maximum");

        var cleared = JsonSerializer.Deserialize<FlexuralSpecimen>(serialized)!;
        cleared.PeakConfirmed = true; // Retained history cannot revive a pair cleared by the current editor.
        Commit(cleared, "MaxD", null);
        Check(cleared.CompletedMaximumEntryVersion == 1 && !Established(cleared) && cleared.MaxF == 50 &&
            Calc(cleared).FlexuralStrengthMPa is null && Near(Calc(cleared).MaximumMeasuredStressMPa, 30),
            "clearing maximum position removes strength but retains force and suppresses historical fallback");
        Commit(cleared, "MaxD", 8); Commit(cleared, "MaxF", null);
        var clearedRestart = JsonSerializer.Deserialize<FlexuralSpecimen>(JsonSerializer.Serialize(cleared))!;
        Check(clearedRestart.CompletedMaximumEntryVersion == 1 && clearedRestart.MaxD == 8 && !Established(clearedRestart) &&
            Calc(clearedRestart).FlexuralStrengthMPa is null,
            "clearing maximum force stays incomplete after restart despite an old true confirmation");

        var historical = new FlexuralSpecimen { EndD = null, EndF = null, MaxD = 8, MaxF = 50,
            PositionsConfirmed = true, Outcome = FlexuralOutcome.CompletedAtReference };
        var historicalJson = JsonSerializer.Serialize(historical);
        Check(!Established(historical) && Calc(historical).FlexuralStrengthMPa is null &&
            JsonSerializer.Serialize(historical) == historicalJson && !historicalJson.Contains("CompletedMaximumEntryVersion", StringComparison.Ordinal),
            "untouched old false confirmation is not promoted from saved maximum numbers");
        historical.PeakConfirmed = true;
        Check(Established(historical) && Near(Calc(historical).FlexuralStrengthMPa, 30),
            "untouched supported historical true confirmation retains its qualified result");
        historical.CompletedMaximumEntryVersion = 2;
        Check(!Established(historical) && Calc(historical).FlexuralStrengthMPa is null,
            "unknown entry policy fails closed instead of using the legacy checkbox");

        var stopped = New(); stopped.Outcome = FlexuralOutcome.StoppedBeforePeak;
        Commit(stopped, "MaxD", 8);
        Check(stopped.Outcome == FlexuralOutcome.StoppedBeforePeak && !Established(stopped), "partial edit preserves an old stop");
        Commit(stopped, "MaxF", 50);
        Check(stopped.Outcome == FlexuralOutcome.PeakObserved && Established(stopped),
            "explicitly completed new maximum pair supersedes an old stopped-before-maximum declaration");
        var inconsistent = JsonSerializer.Deserialize<FlexuralSpecimen>(serialized)!;
        Commit(inconsistent, "BreakF", 60);
        Check(!Established(inconsistent) && Calc(inconsistent).FlexuralStrengthMPa is null &&
            Near(Calc(inconsistent).MaximumMeasuredStressMPa, 36),
            "a larger valid fracture observation blocks inconsistent declared maximum strength");
        var chronological = JsonSerializer.Deserialize<FlexuralSpecimen>(serialized)!;
        Commit(chronological, "BreakD", 7);
        Check(!Established(chronological) && Calc(chronological).FlexuralStrengthMPa is null,
            "maximum displacement after known fracture cannot establish strength");
        foreach (var invalid in new[] { -1d, double.NaN, double.PositiveInfinity, 201d })
        {
            var specimen = New(); Commit(specimen, "MaxD", 8); Commit(specimen, "MaxF", invalid);
            Check(!Established(specimen), "invalid or over-capacity force cannot establish maximum: " + invalid);
        }
        var zero = New(); Commit(zero, "MaxD", 8); Commit(zero, "MaxF", 0);
        Check(Established(zero) && Near(Calc(zero).FlexuralStrengthMPa, 0), "measured zero maximum remains a numeric result");
        var oldMethod = New(); Commit(oldMethod, "MaxD", 8, FlexuralMethod.Default); Commit(oldMethod, "MaxF", 50, FlexuralMethod.Default);
        Check(oldMethod.CompletedMaximumEntryVersion is null, "historical v1.0 entry does not acquire the current v1.1 policy marker");
        return failures;
    }
}
