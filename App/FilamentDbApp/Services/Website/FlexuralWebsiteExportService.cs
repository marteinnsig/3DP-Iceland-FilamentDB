using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp.Services.Website;

/// <summary>Explicit public numeric allowlist. Only one selected, approved non-development series can supply results.</summary>
public static class FlexuralWebsiteExportService
{
    public static IReadOnlyDictionary<string, object?>? Build(string materialId, IEnumerable<FlexuralTestSeries> source,
        bool publishSpecimenDetails = false)
    {
        var selected = source.Where(s => string.Equals(s.MaterialID, materialId, StringComparison.OrdinalIgnoreCase) &&
            s.IsSelectedForPublication && s.PublicationApproved && !s.IsDevelopment).ToArray();
        if (selected.Length > 1) throw new InvalidOperationException("Multiple selected approved flexural series for one material.");
        if (selected.Length == 0) return null;
        return BuildSeries(selected[0], publishSpecimenDetails, localPreview: false);
    }

    /// <summary>Explicit offline review only. Does not approve, select, or write source measurements.</summary>
    public static IReadOnlyDictionary<string, object?>? BuildForLocalPreview(string materialId,
        IEnumerable<FlexuralTestSeries> source, bool includeSpecimenDetails = true)
    {
        var series = source.Where(s => string.Equals(s.MaterialID, materialId, StringComparison.OrdinalIgnoreCase) && !s.IsDevelopment)
            .OrderByDescending(s => s.CreatedUtc, StringComparer.Ordinal).ThenByDescending(s => s.SeriesID, StringComparer.Ordinal).FirstOrDefault();
        return series is null ? null : BuildSeries(series, includeSpecimenDetails, localPreview: true);
    }

    private static IReadOnlyDictionary<string, object?> BuildSeries(FlexuralTestSeries series, bool publishSpecimenDetails, bool localPreview)
    {
        var summary = FlexuralStatisticsService.Summarize(series);
        return new Dictionary<string, object?>
        {
            ["exportSchemaVersion"] = 2,
            ["localPreview"] = localPreview,
            ["publicationApproved"] = series.PublicationApproved,
            ["behavior"] = FlexuralBehaviorExportService.Build(series, summary, publishSpecimenDetails, localPreview),
            ["methodCode"] = series.Method.MethodCode, ["methodVersion"] = series.Method.MethodVersion,
            ["methodStatus"] = series.Method.MethodStatus, ["printOrientation"] = series.PrintOrientation,
            ["specimenCountPlanned"] = series.SpecimenCountPlanned, ["qualityStatus"] = summary.QualityStatus,
            ["hasNumericResults"] = FlexuralStatisticsService.HasResults(summary),
            ["estimatedFlexuralModulusMPa"] = Metric(summary.Modulus),
            ["referenceFlexuralStressMPa"] = Metric(summary.ReferenceStress),
            ["stressAtApprox35PercentMPa"] = Metric(summary.EndpointStress),
            ["maximumMeasuredFlexuralStressMPa"] = Metric(summary.MaximumStress),
            ["confirmedPeakStressMPa"] = Metric(summary.ConfirmedPeakStress),
            ["extendedFlexuralPeakStressMPa"] = Metric(summary.ExtendedPeakStress),
            ["deflectionAtMaximumForceMm"] = Metric(summary.MaximumDeflection),
            ["strainAtMaximumForcePercent"] = Metric(summary.MaximumStrain),
            ["flexuralStrengthMPa"] = Metric(summary.ConfirmedStrength),
            ["stressAtBreakMPa"] = Metric(summary.BreakStress), ["strainAtBreakPercent"] = Metric(summary.BreakStrain),
            ["endStressMPa"] = Metric(summary.StopStress), ["endStrainPercent"] = Metric(summary.StopStrain),
            ["endDeflectionMm"] = Metric(summary.StopDeflection),
            ["maximumForceN"] = Metric(summary.MaxForce), ["deflectionAtBreakMm"] = Metric(summary.BreakDeflection),
            ["validOutcomeCount"] = summary.ValidOutcomeCount, ["fractureRatePercent"] = summary.FractureRatePercent,
            ["confirmedPeakCount"] = summary.ConfirmedPeakCount, ["referenceCompletionCount"] = summary.ReferenceCompletionCount,
            ["confirmedPeakRatePercent"] = summary.ConfirmedPeakRatePercent,
            ["referencePositionCompletionRatePercent"] = summary.ReferencePositionCompletionRatePercent,
            ["maximumPermittedExtendedDisplacementMm"] = series.Method.MaxExtendedDisplacementMm,
            ["nominalWidthMm"] = series.Method.DefaultWidthMm, ["nominalThicknessMm"] = series.Method.DefaultThicknessMm,
            ["supportSpanMm"] = series.Method.SupportSpanMm, ["specimenDetailsPublished"] = publishSpecimenDetails,
            ["specimens"] = publishSpecimenDetails ? series.Specimens.OrderBy(s => s.SpecimenNumber).Select(s => Specimen(s, series)).ToArray() : null,
            ["limitation"] = "Provisional comparative method. Extended stress/strain are nominal engineering beam-theory values; physical validation pending. No unverified large-deflection or compliance correction."
        };
    }

    // Use only the same approved (or local preview) figure that the chart can
    // show. A private series must never leak through a derived public score.
    internal static double? PublishedModulus(IReadOnlyDictionary<string, object?>? projection) =>
        projection is not null &&
        (projection.GetValueOrDefault("localPreview") is true || projection.GetValueOrDefault("publicationApproved") is true) &&
        projection.GetValueOrDefault("estimatedFlexuralModulusMPa") is PublishedMetric { validSpecimenCount: > 0 } modulus
            ? modulus.mean : null;

    private sealed record PublishedMetric(double? mean, double? minimum, double? maximum, double? median,
        double? sampleStandardDeviation, double? cvPercent, int validSpecimenCount, int excludedSpecimenCount);

    private static PublishedMetric Metric(FlexuralMetricStatistics metric) => new(metric.Mean, metric.Min,
        metric.Max, metric.Median, metric.StandardDeviation, metric.CvPercent, metric.Count, metric.ExcludedCount);

    private static object Specimen(FlexuralSpecimen specimen, FlexuralTestSeries series)
    {
        var result = FlexuralCalculationService.Calculate(specimen, series.Method, series.Equipment);
        // Derived public evidence is authoritative; excluded/unavailable values remain null.
        return new
        {
            specimenNumber = specimen.SpecimenNumber, outcome = series.Method.MethodVersion == "1.1" ? FlexuralObservationService.DisplayStatus(specimen, series.Equipment, series.Method) : specimen.Outcome.ToString(), excluded = specimen.IsExcluded,
            peakConfirmed = series.Method.MethodVersion == "1.1" && result.ConfirmedPeakStressMPa.HasValue,
            estimatedModulusMPa = result.EstimatedModulusMPa, referenceStressMPa = result.ReferenceStressMPa,
            referenceStrainPercent = result.ReferenceStrainPercent, maximumMeasuredStressMPa = result.MaximumMeasuredStressMPa,
            deflectionAtMaximumForceMm = result.DeflectionAtMaximumForceMm, strainAtMaximumForcePercent = result.StrainAtMaximumForcePercent,
            confirmedPeakStressMPa = result.ConfirmedPeakStressMPa, extendedPeakStressMPa = result.ExtendedFlexuralPeakStressMPa,
            flexuralStrengthMPa = series.Method.MethodVersion == "1.1" ? result.FlexuralStrengthMPa : null,
            stressAtBreakMPa = result.StressAtBreakMPa, strainAtBreakPercent = result.StrainAtBreakPercent,
            deflectionAtBreakMm = result.DeflectionAtBreakMm, maximumForceN = result.MaximumForceN,
            endStressMPa = result.TerminalStressMPa, endStrainPercent = result.TerminalStrainPercent, endDeflectionMm = result.TerminalDeflectionMm,
            requiresReview = result.Errors.Count > 0 || result.Warnings.Count > 0
        };
    }
}
