using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Text.Json;
using System.Globalization;

namespace FilamentDbApp.Services;

/// <summary>Pure header formatting, metric presentation and historical/current strength examples.</summary>
public static class FlexuralEntryPresentationVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Flexural entry presentation: " + name); }
        var customMethod = FlexuralMethod.Extended with { ModulusTargetD1Mm = .6, ModulusTargetD2Mm = 1.7, NominalReferenceDisplacementMm = 6 };
        Check(FlexuralEntryPresentationService.ForceHeader(FlexuralMethod.Extended, "F1") == "N 0,5mm" &&
            FlexuralEntryPresentationService.ForceHeader(FlexuralMethod.Extended, "F2") == "N 1,5mm" &&
            FlexuralEntryPresentationService.ForceHeader(FlexuralMethod.Extended, "RefF") == "N 5,97" &&
            FlexuralEntryPresentationService.ForceHeader(customMethod, "F1") == "N 0,6mm" &&
            FlexuralEntryPresentationService.ForceHeader(customMethod, "F2") == "N 1,7mm" &&
            FlexuralEntryPresentationService.ForceHeader(customMethod, "RefF") == "N 6",
            "force headers show the applicable nominal method positions");
        var emptyMetric = FlexuralStatisticsService.Metric([]);
        var singleton = FlexuralStatisticsService.Metric([2]);
        var pair = FlexuralStatisticsService.Metric([1, 2]);
        var zero = FlexuralStatisticsService.Metric([0, 0]);
        Check(FlexuralEntryPresentationService.Mean(pair) == 1.5.ToString("0.00", CultureInfo.CurrentCulture) &&
            !FlexuralEntryPresentationService.Mean(pair).Contains("n=", StringComparison.Ordinal) &&
            FlexuralEntryPresentationService.Spread(emptyMetric, true) == "—" &&
            FlexuralEntryPresentationService.Spread(singleton, false) == "Needs 2 samples" &&
            FlexuralEntryPresentationService.Spread(pair, true) == (Math.Sqrt(.5) / 1.5 * 100).ToString("0.00", CultureInfo.CurrentCulture) &&
            FlexuralEntryPresentationService.Spread(pair, false) == Math.Sqrt(.5).ToString("0.0", CultureInfo.CurrentCulture) &&
            FlexuralEntryPresentationService.Spread(zero, true) == "Undefined",
            "compact means and spread labels preserve metric-specific count, singleton and zero-mean semantics");
        var historicalOutOfScope = new FlexuralTestSeries { Method = FlexuralMethod.Default,
            Specimens = [new FlexuralSpecimen { SpecimenNumber = 1, EndD = 10, MaxF = 60,
                Outcome = FlexuralOutcome.Fractured, PositionsConfirmed = true }] };
        var historicalSummary = FlexuralStatisticsService.Summarize(historicalOutOfScope);
        Check(historicalSummary.Strength.Count == 1 && historicalSummary.Strength.Mean == 36 &&
            historicalSummary.OriginalScopeStrength.Count == 0 && historicalSummary.HistoricalStrength.Count == 1 &&
            historicalSummary.HistoricalStrength.Mean == 36 && historicalSummary.ConfirmedStrength.Count == 0,
            "historical unqualified strength remains unchanged and is excluded from strict original-scope strength");
        var extendedPeakSeries = new FlexuralTestSeries { Method = FlexuralMethod.Extended, Specimens = [new FlexuralSpecimen { SpecimenNumber = 1, EndD = null, BreakD = 10, MaxF = 60, Outcome = FlexuralOutcome.Fractured, PositionsConfirmed = true }] };
        var scopeSample = extendedPeakSeries.Specimens[0];
        scopeSample.MaxD = 9.2; scopeSample.PeakConfirmed = true;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(scopeSample, extendedPeakSeries.Method, "MaxD", extendedPeakSeries.Equipment);
        var beyondSummary = FlexuralStatisticsService.Summarize(extendedPeakSeries);
        Check(beyondSummary.OriginalScopeStrength.Count == 0 && beyondSummary.HistoricalStrength.Count == 0 &&
            beyondSummary.ExtendedPeakStress.Count == 1 && beyondSummary.ExtendedPeakStress.Mean == 36 &&
            beyondSummary.ConfirmedStrength.Count == 1 && beyondSummary.ConfirmedStrength.Mean == 36,
            "confirmed extended peak contributes current strength while remaining outside original-scope and historical diagnostics");
        scopeSample.MaxD = 3;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(scopeSample, extendedPeakSeries.Method, "MaxD", extendedPeakSeries.Equipment);
        var withinSummary = FlexuralStatisticsService.Summarize(extendedPeakSeries);
        Check(withinSummary.OriginalScopeStrength.Count == 1 && withinSummary.OriginalScopeStrength.Mean == 36 &&
            withinSummary.Strength == withinSummary.OriginalScopeStrength && withinSummary.HistoricalStrength.Count == 0 &&
            withinSummary.ExtendedPeakStress.Count == 0 && withinSummary.ConfirmedStrength.Mean == 36,
            "confirmed within-reference v1.1 peak contributes current strength and original-scope diagnostic");
        var mixed = new FlexuralTestSeries { Method = FlexuralMethod.Extended, Specimens =
        [
            new() { SpecimenNumber = 1, EndD = null, MaxD = 9.2, MaxF = 60, PeakConfirmed = true, PositionsConfirmed = true },
            new() { SpecimenNumber = 2, EndD = null, MaxD = 3, MaxF = 40, PeakConfirmed = true, PositionsConfirmed = true },
            new() { SpecimenNumber = 3, EndD = null, MaxD = 8, MaxF = 80, PeakConfirmed = false, PositionsConfirmed = true }
        ] };
        var mixedSnapshot = JsonSerializer.Serialize(mixed);
        var mixedSummary = FlexuralStatisticsService.Summarize(mixed);
        Check(mixedSummary.ConfirmedStrength.Count == 2 && mixedSummary.ConfirmedStrength.Mean == 30 &&
            mixedSummary.MaximumStress.Count == 3 && mixedSummary.MaximumStress.Mean == 36 &&
            mixedSummary.OriginalScopeStrength.Count == 1 && mixedSummary.OriginalScopeStrength.Mean == 24 &&
            mixedSummary.ExtendedPeakStress.Count == 1 && mixedSummary.ExtendedPeakStress.Mean == 36 &&
            mixedSummary.ReferenceStress.Count == 0 && mixedSummary.HistoricalStrength.Count == 0 &&
            JsonSerializer.Serialize(mixed) == mixedSnapshot,
            "confirmed strength, reference, measured maximum and scope subsets retain separate specimen populations and means");
        return failures;
    }
}
