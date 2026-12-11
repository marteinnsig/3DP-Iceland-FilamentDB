using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Versioned synthetic engineering examples; no physical-validation or safety-permission claim.</summary>
public static class FlexuralPostPeakVerification
{
    public static bool Verify() => Failures().Count == 0;
    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Flexural post-peak: " + name); }
        bool Near(double? actual, double expected) => actual is double number && double.IsFinite(number) && Math.Abs(number - expected) < .00001;
        Check(Near(FlexuralCalculationService.NominalStressMPa(5, 10, 4, 64), 3) &&
            Near(FlexuralCalculationService.NominalStrainPercent(.5, 4, 64), .29296875) &&
            FlexuralCalculationService.NominalStressMPa(-1, 10, 4, 64) is null &&
            FlexuralCalculationService.NominalStrainPercent(null, 4, 64) is null &&
            FlexuralCalculationService.NominalStressMPa(1, 0, 4, 64) is null,
            "public point math uses central finite engineering calculations and rejects missing or invalid inputs");
        var method = FlexuralMethod.Extended with { MethodID = "POST-PEAK-EXAMPLE:1", ExtendedAnalysisVersion = 1,
            NominalStopDisplacementMm = 20, MaxExtendedDisplacementMm = 20, EndpointToleranceMm = .10,
            FixtureVersion = "PROVISIONAL-FIXTURE:1" };
        var equipment = new FlexuralEquipment { FixtureIdentifier = "PROVISIONAL-FIXTURE", LoadingNoseRadiusMm = 5, SupportRollerRadiusMm = 2 };
        Check(FlexuralObservationService.IsAtLimit(20.1, method) && FlexuralObservationService.IsAtLimit(19.9, method) &&
            !FlexuralObservationService.IsAtLimit(20.1001, method),
            "configured decimal tolerance includes its endpoints without extending the physical comparison range");
        FlexuralSpecimen Example() => new() { SpecimenNumber = 1, EndD = null, D1 = .5, F1 = 10, D2 = 1.51, F2 = 30.5,
            RefD = 5.97, RefF = 95.5, MaxD = 11.6, MaxF = 104.5,
            StopD = 20, StopF = 85.5, PeakConfirmed = true, PositionsConfirmed = true,
            PositionAcceptance = new() };
        void Accept(FlexuralSpecimen sample)
        {
            foreach (var field in new[] { "F1", "F2", "RefD", "RefF", "MaxD", "StopD" })
                FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, field, equipment);
        }
        FlexuralSpecimenResult Calc(FlexuralSpecimen sample, FlexuralMethod? configuration = null) =>
            FlexuralCalculationService.Calculate(sample, configuration ?? method, equipment);
        FlexuralSpecimen Copy(FlexuralSpecimen sample) => JsonSerializer.Deserialize<FlexuralSpecimen>(JsonSerializer.Serialize(sample))!;
        var sample = Example(); Accept(sample);
        var snapshot = JsonSerializer.Serialize(sample);
        var result = Calc(sample);
        Check(Near(result.EstimatedModulusMPa, 2078.415841584158) && Near(result.ReferenceStressMPa, 57.3) &&
            Near(result.FlexuralStrengthMPa, 62.7) && Near(result.TerminalStressMPa, 51.3) && Near(result.TerminalStrainPercent, 11.71875) &&
            Near(result.LoadRetentionPercent, 81.8181818181818) && Near(result.PostPeakLoadReductionPercent, 18.1818181818182) &&
            Near(result.PostPeakDisplacementMm, 8.4) && Near(result.PostReferenceStressIncreasePercent, 9.4240837696335),
            "ABS paired reference, confirmed peak and final endpoint preserve independent engineering quantities");
        Check(result.SurvivalAtLimit == true && Near(result.FinalForceAtLimitN, 85.5) &&
            FlexuralObservationService.InferOutcome(sample, equipment, method) == FlexuralOutcome.DisplacementLimitReached &&
            JsonSerializer.Serialize(sample) == snapshot, "configured limit pair establishes observed survival without read mutation");
        var summary = FlexuralStatisticsService.Summarize(new FlexuralTestSeries { Method = method, Equipment = equipment, Specimens = [sample] });
        Check(summary.SurvivalSuccessCount == 1 && summary.SurvivalDeterminateCount == 1 && summary.SurvivalTestedCount == 1 &&
            summary.SurvivalRatePercent == 100 && summary.LoadRetentionAtLimit.Count == 1 && summary.LoadRetentionAtLimit.StandardDeviation is null,
            "singleton survival and retention keep their actual denominator and unavailable sample SD");
        var shorter = Copy(sample); shorter.StopD = 18;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(shorter, method, "StopD", equipment);
        var shorterResult = Calc(shorter);
        Check(shorterResult.LoadRetentionPercent.HasValue && shorterResult.FinalForceAtLimitN is null && shorterResult.LoadRetentionAtLimitPercent is null &&
            shorterResult.SurvivalAtLimit is null, "18 mm general endpoint never enters configured 20 mm metrics");
        var laterBreak = Copy(sample); laterBreak.BreakD = 22; laterBreak.BreakF = 80;
        FlexuralObservationService.ApplyCommittedReadings(laterBreak, equipment, method);
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(laterBreak, method, "BreakD", equipment);
        Check(Calc(laterBreak).SurvivalAtLimit == true && Near(Calc(laterBreak).FinalForceN, 85.5),
            "valid earlier final at limit survives a separately recorded later fracture");
        var fractureAtLimit = Copy(laterBreak); fractureAtLimit.StopD = 19.95; fractureAtLimit.BreakD = 20;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(fractureAtLimit, method, "StopD", equipment);
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(fractureAtLimit, method, "BreakD", equipment);
        var atFracture = Calc(fractureAtLimit);
        Check(atFracture.SurvivalAtLimit == false && atFracture.LoadRetentionPercent.HasValue &&
            atFracture.FinalForceAtLimitN is null && atFracture.LoadRetentionAtLimitPercent is null &&
            atFracture.PostPeakLoadReductionAtLimitPercent is null,
            "fracture within endpoint tolerance cannot qualify fixed-limit retention despite valid earlier final observation");
        var early = Copy(sample); early.StopD = null; early.StopF = null; early.PositionAcceptance!.Stop = null;
        early.BreakD = 19; early.BreakF = 80;
        FlexuralObservationService.ApplyCommittedReadings(early, equipment, method);
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(early, method, "BreakD", equipment);
        Check(Calc(early).SurvivalAtLimit == false, "known fracture before limit is a survival failure");
        var failed = Copy(early);
        early.BreakD = null; early.PositionAcceptance.Break = null;
        Check(Calc(early).SurvivalAtLimit is null && Calc(early).SurvivalAssessment == "Indeterminate", "fracture without position is indeterminate");
        foreach (var reason in Enum.GetValues<FlexuralTerminationReason>().Where(reason => reason != FlexuralTerminationReason.None))
        {
            var unsafeSample = Copy(sample); unsafeSample.TerminationReason = reason;
            var unsafeResult = Calc(unsafeSample);
            Check(unsafeResult.SurvivalAtLimit is null && unsafeResult.FinalForceAtLimitN is null && unsafeResult.LoadRetentionAtLimitPercent is null,
                "safety termination is not standardized limit survival: " + reason);
            Check(Near(unsafeResult.PostReferenceStressIncreasePercent, 9.4240837696335),
                "later termination does not erase valid earlier reference-to-confirmed-peak increase: " + reason);
        }
        var missingFinalForce = Copy(sample); missingFinalForce.StopF = null;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(missingFinalForce, method, "StopF", equipment);
        var knownDisplacement = Calc(missingFinalForce);
        Check(Near(knownDisplacement.PostPeakDisplacementMm, 8.4) && knownDisplacement.FinalForceN is null &&
            knownDisplacement.LoadRetentionPercent is null && knownDisplacement.PostPeakLoadReductionPercent is null &&
            knownDisplacement.FinalForceAtLimitN is null && knownDisplacement.LoadRetentionAtLimitPercent is null &&
            knownDisplacement.TerminalStressMPa is null && knownDisplacement.SurvivalAtLimit == true &&
            FlexuralObservationService.InferOutcome(missingFinalForce, equipment, method) == FlexuralOutcome.DisplacementLimitReached,
            "accepted manual position at the limit proves physical survival without inventing a missing final force or ratios");
        var unknownTiming = Copy(missingFinalForce); unknownTiming.BreakF = 80;
        FlexuralObservationService.ApplyCommittedReadings(unknownTiming, equipment, method);
        Check(Calc(unknownTiming).SurvivalAtLimit is null,
            "a fracture with unknown position cannot establish final-before-fracture timing from manual limit position alone");
        var zero = Copy(sample); zero.StopF = 0;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(zero, method, "StopF", equipment);
        Check(Calc(zero).LoadRetentionPercent == 0 && Calc(zero).PostPeakLoadReductionPercent == 100, "measured zero final force is not missing");
        var above = Copy(sample); above.StopF = 105;
        FlexuralPositionAcceptanceService.ApplyCommittedEdit(above, method, "StopF", equipment);
        Check(Calc(above).LoadRetentionPercent is null && Calc(above).FlexuralStrengthMPa is null, "final force above maximum is rejected rather than clamped");
        var noPeak = Copy(sample); noPeak.PeakConfirmed = false;
        Check(Calc(noPeak).LoadRetentionPercent is null && Calc(noPeak).PostReferenceStressIncreasePercent is null, "unconfirmed maximum cannot produce post-peak ratios");
        var wrongSpan = Copy(sample); wrongSpan.ActualSupportSpanMm = 60;
        FlexuralPositionAcceptanceService.InvalidateForGeometryChange(wrongSpan, method);
        Check(Calc(wrongSpan).SurvivalAtLimit is null && Calc(wrongSpan).FinalForceAtLimitN is null, "different support span excludes fixed-limit comparison");
        var unknownFixture = FlexuralCalculationService.Calculate(sample, method, new FlexuralEquipment());
        Check(unknownFixture.SurvivalAtLimit is null && unknownFixture.FinalForceAtLimitN is null && unknownFixture.LoadRetentionPercent.HasValue,
            "unknown fixture metadata excludes standardized metrics without inventing hardware or discarding general paired analysis");
        var excluded = Copy(sample); excluded.IsExcluded = true; excluded.ExclusionReason = "Synthetic exclusion";
        var mixed = FlexuralStatisticsService.Summarize(new FlexuralTestSeries { Method = method, Equipment = equipment,
            Specimens = [sample, failed, early, shorter, excluded] });
        Check(mixed.SurvivalSuccessCount == 1 && mixed.SurvivalFractureCount == 1 && mixed.SurvivalIndeterminateCount == 2 &&
            mixed.SurvivalDeterminateCount == 2 && mixed.SurvivalTestedCount == 4 && mixed.SurvivalExcludedCount == 1 &&
            mixed.SurvivalRatePercent == 50 && mixed.FinalForceAtLimit.ExcludedCount == 1 &&
            mixed.Modulus.ExcludedCount == 1 && mixed.ReferenceStress.ExcludedCount == 1 && mixed.ConfirmedStrength.ExcludedCount == 1 &&
            mixed.MaximumStress.ExcludedCount == 1 && mixed.StopStrain.ExcludedCount == 1,
            "mixed observations keep determinate survival denominator separate from indeterminate and explicit exclusions");
        var old = new FlexuralSpecimen { Outcome = FlexuralOutcome.PeakObserved, PositionsConfirmed = true, D1 = .5, F1 = 5, D2 = 1.5,
            F2 = 15, MaxF = 20, PeakDisplacementMm = 3 };
        var oldSnapshot = JsonSerializer.Serialize(old);
        var oldResult = FlexuralCalculationService.Calculate(old, FlexuralMethod.Default);
        Check(oldResult.FlexuralStrengthMPa == 12 && oldResult.SurvivalAtLimit is null && oldResult.LoadRetentionPercent is null &&
            JsonSerializer.Serialize(old) == oldSnapshot && (int)FlexuralOutcome.PeakObserved == 3,
            "old outcome 3 and historical calculations are not reinterpreted as new analysis");
        return failures;
    }
}
