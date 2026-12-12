using FilamentDbApp.Models;

namespace FilamentDbApp.Services.Calculations;

public sealed record FlexuralMetricStatistics(int Count, double? Mean, double? StandardDeviation, double? CvPercent,
    double? Min, double? Max, double? Median)
{
    public int ExcludedCount { get; init; }
}

public sealed class FlexuralSeriesSummary
{
    public FlexuralMetricStatistics Modulus { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics FinalStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics EndpointStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics Strength { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics ConfirmedStrength { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics OriginalScopeStrength { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics HistoricalStrength { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics StopStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics StopStrain { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics StopDeflection { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics FinalForceAtLimit { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics LoadRetention { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics LoadRetentionAtLimit { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics PostPeakLoadReduction { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics PostPeakLoadReductionAtLimit { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics PostPeakDisplacement { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics PostReferenceStressIncrease { get; init; } = FlexuralStatisticsService.Metric([]);
    public int SurvivalTestedCount { get; init; }
    public int SurvivalSuccessCount { get; init; }
    public int SurvivalFractureCount { get; init; }
    public int SurvivalIndeterminateCount { get; init; }
    public int SurvivalDeterminateCount { get; init; }
    public int SurvivalExcludedCount { get; init; }
    public double? SurvivalRatePercent { get; init; }
    public FlexuralMetricStatistics BreakStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics BreakStrain { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics MaxForce { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics BreakDeflection { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics ReferenceStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics MaximumStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics ConfirmedPeakStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics ExtendedPeakStress { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics MaximumDeflection { get; init; } = FlexuralStatisticsService.Metric([]);
    public FlexuralMetricStatistics MaximumStrain { get; init; } = FlexuralStatisticsService.Metric([]);
    public int ConfirmedPeakCount { get; init; }
    public int ReferenceCompletionCount { get; init; }
    public double? ConfirmedPeakRatePercent { get; init; }
    public double? ReferencePositionCompletionRatePercent { get; init; }
    public int FractureCount { get; init; }
    public int ValidOutcomeCount { get; init; }
    public double? FractureRatePercent { get; init; }
    public int ExcludedCount { get; init; }
    public int MissingCount { get; init; }
    public int PlannedCount { get; init; }
    public string QualityStatus { get; init; } = "Not started";
    public IReadOnlyList<FlexuralSpecimenResult> SpecimenResults { get; init; } = [];
}

public static class FlexuralStatisticsService
{
    /// <summary>Loaded active materials, independent of filters and selected history; never counts development series.</summary>
    public static int CountMeasuredMaterials(IEnumerable<FlexuralTestSeries> series, IEnumerable<string> activeMaterialIds,
        Func<FlexuralTestSeries, FlexuralSeriesSummary>? summarize = null) =>
        MeasuredMaterialIds(series, activeMaterialIds, summarize).Count;

    public static bool HasResults(FlexuralSeriesSummary result) =>
        new[] { result.Modulus, result.FinalStress, result.ReferenceStress, result.Strength, result.BreakStress,
            result.BreakStrain, result.MaxForce, result.MaximumDeflection, result.StopStress, result.StopStrain,
            result.StopDeflection }.Any(metric => metric.Count > 0);

    public static IReadOnlySet<string> MeasuredMaterialIds(IEnumerable<FlexuralTestSeries> series, IEnumerable<string> activeMaterialIds,
        Func<FlexuralTestSeries, FlexuralSeriesSummary>? summarize = null)
    {
        var active = activeMaterialIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
        return series.Where(s => !s.IsDevelopment && active.Contains(s.MaterialID))
            .Where(s => HasResults((summarize ?? Summarize)(s)))
            .Select(s => s.MaterialID).ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    public static FlexuralMetricStatistics Metric(IEnumerable<double?> values)
    {
        var numbers = values.Where(v => v.HasValue && double.IsFinite(v.Value)).Select(v => v!.Value).Order().ToArray();
        if (numbers.Length == 0) return new(0, null, null, null, null, null, null);
        var mean = numbers.Sum(x => x / numbers.Length);
        var scale = numbers.Max(x => Math.Abs(x - mean));
        double? sd = numbers.Length > 1 ? scale == 0 ? 0 : scale * Math.Sqrt(numbers.Sum(x => Math.Pow((x - mean) / scale, 2)) / (numbers.Length - 1)) : null;
        if (!double.IsFinite(mean) || sd is double deviation && !double.IsFinite(deviation))
            return new(numbers.Length, null, null, null, numbers[0], numbers[^1], null);
        var middle = numbers.Length / 2;
        var median = numbers.Length % 2 == 0 ? numbers[middle - 1] / 2 + numbers[middle] / 2 : numbers[middle];
        return new(numbers.Length, mean, sd, mean > 0 && sd.HasValue ? sd / mean * 100 : null, numbers[0], numbers[^1], median);
    }

    public static FlexuralSeriesSummary Summarize(FlexuralTestSeries series)
    {
        var results = series.Specimens.Select(s => FlexuralCalculationService.Calculate(s, series.Method, series.Equipment)).ToArray();
        var extended = series.Method.MethodVersion == "1.1";
        var outcomes = series.Specimens.Select(s => extended
            ? FlexuralObservationService.InferOutcome(s, series.Equipment, series.Method) : s.Outcome).ToArray();
        var validOutcomes = series.Specimens.Where((s, index) => !s.IsExcluded &&
            (extended
                ? outcomes[index] is FlexuralOutcome.CompletedAtReference or FlexuralOutcome.CompletedAtTarget or
                    FlexuralOutcome.PeakObserved or FlexuralOutcome.Fractured or FlexuralOutcome.StoppedBeforePeak or
                    FlexuralOutcome.EquipmentLimit or FlexuralOutcome.FixtureLimit or FlexuralOutcome.CompletedAtStop or
                    FlexuralOutcome.DisplacementLimitReached or FlexuralOutcome.SupportLossRisk or FlexuralOutcome.EquipmentLimitReached or
                    FlexuralOutcome.FixtureDeformation or FlexuralOutcome.OperatorAborted
                : FlexuralPositionAcceptanceService.IsPositionAccepted(s, "EndD", series.Method) && (s.Outcome == FlexuralOutcome.Fractured && results[index].StrainAtBreakPercent.HasValue ||
                  (s.Outcome is FlexuralOutcome.CompletedAtTarget or FlexuralOutcome.PeakObserved or FlexuralOutcome.EquipmentLimit) &&
                    results[index].ActualFinalStrainPercent.HasValue))).ToArray();
        var fractures = series.Specimens.Where((s, index) => validOutcomes.Contains(s) && outcomes[index] == FlexuralOutcome.Fractured).Count();
        var explicitExcluded = series.Specimens.Count(sample => sample.IsExcluded);
        FlexuralMetricStatistics LegacyMetric(IEnumerable<double?> values) => Metric(values) with { ExcludedCount = explicitExcluded };
        var modulus = LegacyMetric(results.Select(r => r.EstimatedModulusMPa));
        var strength = LegacyMetric(results.Select(r => r.FlexuralStrengthMPa));
        var warnings = results.Any(r => r.Warnings.Count > 0 || r.Errors.Count > 0);
        var attempted = outcomes.Count(outcome => outcome != FlexuralOutcome.NotTested);
        var completed = extended ? outcomes.Count(outcome => outcome is not FlexuralOutcome.NotTested and not FlexuralOutcome.InProgress) : attempted;
        var hasReadings = series.Specimens.Any(s => s.F1.HasValue || s.F2.HasValue || s.EndF.HasValue || s.MaxF.HasValue ||
            s.RefF.HasValue || s.MaxD.HasValue || s.BreakD.HasValue || s.BreakF.HasValue ||
            FlexuralObservationService.HasObservedStopPosition(s, series.Equipment) || s.StopF.HasValue);
        var eligibleResults = series.Specimens.Select((specimen, index) => (Specimen: specimen, Result: results[index], Outcome: outcomes[index]))
            .Where(item => validOutcomes.Contains(item.Specimen)).ToArray();
        // Completed maxima use the same qualified result as Strength and exports;
        // the retired checkbox cannot independently create current coverage.
        var confirmedPeakCount = extended ? eligibleResults.Count(item => item.Result.ConfirmedPeakStressMPa.HasValue &&
            item.Outcome != FlexuralOutcome.StoppedBeforePeak) : 0;
        var referenceCount = eligibleResults.Count(item => item.Result.ReferenceStrainPercent is double strain &&
            Math.Abs(strain - 3.5) <= series.Method.FinalStrainTolerancePercent);
        var survivalSuccess = results.Count(result => result.SurvivalAtLimit == true);
        var survivalFractures = results.Count(result => result.SurvivalAtLimit == false);
        var survivalIndeterminate = results.Count(result => result.SurvivalAssessment == "Indeterminate");
        var survivalExcluded = results.Count(result => result.SurvivalAssessment == "Excluded");
        FlexuralMetricStatistics AnalysisMetric(Func<FlexuralSpecimenResult, double?> value) => Metric(results.Select(value)) with
        { ExcludedCount = series.Specimens.Count(sample => sample.IsExcluded || sample.TerminationReason != FlexuralTerminationReason.None) };
        var quality = attempted == 0 ? hasReadings ? "In progress" : "Not started" : completed < series.SpecimenCountPlanned ? "In progress" :
            outcomes.All(outcome => outcome == FlexuralOutcome.NotMeasurable) ? "Not measurable" :
            modulus.Count < 2 ? "Insufficient valid specimens" :
            modulus.CvPercent >= series.Method.HighCvThresholdPercent ? "High variability" :
            modulus.CvPercent >= series.Method.GoodCvThresholdPercent ? "Review recommended" :
            warnings ? "Complete with warnings" : modulus.Count > 0 ? "Good repeatability" : "Requires review";
        return new()
        {
            Modulus = modulus, FinalStress = LegacyMetric(results.Select(r => r.FinalStressMPa)),
            EndpointStress = LegacyMetric(results.Select(r => r.StressAtApprox35PercentMPa)),
            Strength = strength,
            ConfirmedStrength = extended ? strength : LegacyMetric([]),
            OriginalScopeStrength = extended ? LegacyMetric(results.Select(r =>
                r.StrainAtMaximumForcePercent is double strain && strain <= series.Method.FinalTargetStrainPercent ? r.FlexuralStrengthMPa : null)) : LegacyMetric([]),
            HistoricalStrength = series.Method.MethodVersion == "1.0" ? strength : LegacyMetric([]),
            StopStress = LegacyMetric(results.Select(r => r.TerminalStressMPa)),
            StopStrain = LegacyMetric(results.Select(r => r.TerminalStrainPercent)),
            StopDeflection = LegacyMetric(results.Select(r => r.TerminalDeflectionMm)),
            FinalForceAtLimit = AnalysisMetric(r => r.FinalForceAtLimitN),
            LoadRetention = AnalysisMetric(r => r.LoadRetentionPercent),
            LoadRetentionAtLimit = AnalysisMetric(r => r.LoadRetentionAtLimitPercent),
            PostPeakLoadReduction = AnalysisMetric(r => r.PostPeakLoadReductionPercent),
            PostPeakLoadReductionAtLimit = AnalysisMetric(r => r.PostPeakLoadReductionAtLimitPercent),
            PostPeakDisplacement = AnalysisMetric(r => r.PostPeakDisplacementMm),
            PostReferenceStressIncrease = Metric(results.Select(r => r.PostReferenceStressIncreasePercent)) with
                { ExcludedCount = series.Specimens.Count(sample => sample.IsExcluded) },
            SurvivalSuccessCount = survivalSuccess, SurvivalFractureCount = survivalFractures,
            SurvivalIndeterminateCount = survivalIndeterminate, SurvivalDeterminateCount = survivalSuccess + survivalFractures,
            SurvivalTestedCount = survivalSuccess + survivalFractures + survivalIndeterminate,
            SurvivalExcludedCount = survivalExcluded,
            SurvivalRatePercent = survivalSuccess + survivalFractures > 0 ? 100d * survivalSuccess / (survivalSuccess + survivalFractures) : null,
            BreakStress = LegacyMetric(results.Select(r => r.StressAtBreakMPa)),
            BreakStrain = LegacyMetric(results.Select(r => r.StrainAtBreakPercent)), MaxForce = LegacyMetric(results.Select(r => r.MaximumForceN)),
            BreakDeflection = LegacyMetric(results.Select(r => r.DeflectionAtBreakMm)), FractureCount = fractures,
            ReferenceStress = LegacyMetric(results.Select(r => r.ReferenceStressMPa)),
            MaximumStress = LegacyMetric(results.Select(r => r.MaximumMeasuredStressMPa)),
            ConfirmedPeakStress = LegacyMetric(results.Select(r => r.ConfirmedPeakStressMPa)),
            ExtendedPeakStress = LegacyMetric(results.Select(r => r.ExtendedFlexuralPeakStressMPa)),
            MaximumDeflection = LegacyMetric(results.Select(r => r.DeflectionAtMaximumForceMm)),
            MaximumStrain = LegacyMetric(results.Select(r => r.StrainAtMaximumForcePercent)),
            ConfirmedPeakCount = confirmedPeakCount, ReferenceCompletionCount = referenceCount,
            ConfirmedPeakRatePercent = validOutcomes.Length > 0 ? 100.0 * confirmedPeakCount / validOutcomes.Length : null,
            ReferencePositionCompletionRatePercent = validOutcomes.Length > 0 ? 100.0 * referenceCount / validOutcomes.Length : null,
            ValidOutcomeCount = validOutcomes.Length, FractureRatePercent = validOutcomes.Length > 0 ? 100.0 * fractures / validOutcomes.Length : null,
            ExcludedCount = series.Specimens.Count(s => s.IsExcluded),
            MissingCount = Math.Max(0, series.SpecimenCountPlanned - attempted), PlannedCount = series.SpecimenCountPlanned,
            QualityStatus = quality, SpecimenResults = results
        };
    }
}
