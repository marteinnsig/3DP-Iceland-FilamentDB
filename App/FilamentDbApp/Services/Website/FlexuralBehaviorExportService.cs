using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FilamentDbApp.Services.Website;

/// <summary>Versioned public presentation data. Engineering values come exclusively from the calculation service.</summary>
public static class FlexuralBehaviorExportService
{
    public static object Build(FlexuralTestSeries series, FlexuralSeriesSummary summary, bool includeSpecimens, bool localPreview = false)
    {
        var eligible = series.PublicationApproved && series.IsSelectedForPublication && !series.IsDevelopment;
        if (!eligible && !localPreview) throw new InvalidOperationException("Behavior export requires a selected approved nondevelopment series.");
        if (series.IsDevelopment) throw new InvalidOperationException("Development measurements are not website sources, including local review.");
        var configurations = series.Specimens.Where(sample => !sample.IsExcluded)
            .Select(sample => ComparisonKey(series, sample)).Distinct(StringComparer.Ordinal).ToArray();
        var uniformConfiguration = configurations.Length <= 1;
        var comparisonSample = uniformConfiguration ? series.Specimens.FirstOrDefault(sample => !sample.IsExcluded) : null;
        var comparisonEquipment = comparisonSample?.EquipmentOverride ?? series.Equipment;
        var fixturesKnown = series.Specimens.Where(sample => !sample.IsExcluded)
            .All(sample => !string.IsNullOrWhiteSpace((sample.EquipmentOverride ?? series.Equipment).FixtureIdentifier));
        var pairs = new List<ProfilePair>();
        var specimens = includeSpecimens ? series.Specimens.Where(s => !s.IsExcluded)
            .OrderBy(s => s.SpecimenNumber).Select(s => Specimen(series, s, pairs)).ToArray() : null;
        return new
        {
            schemaVersion = 1, materialId = series.MaterialID, seriesId = series.SeriesID,
            publicationApproved = series.PublicationApproved, localPreview, development = series.IsDevelopment, methodCode = series.Method.MethodCode,
            methodConfigurationId = series.Method.MethodID,
            methodVersion = series.Method.MethodVersion, analysisVersion = series.Method.ExtendedAnalysisVersion,
            fixtureVersion = series.Method.FixtureVersion, fixtureIdentifier = comparisonEquipment.FixtureIdentifier,
            fixtureEquipmentVersion = comparisonEquipment.Version, methodStatus = series.Method.MethodStatus,
            configuredDisplacementLimitMm = series.Method.MaxExtendedDisplacementMm,
            endpointToleranceMm = series.Method.EndpointToleranceMm,
            nominalEndDisplacementMm = series.Method.NominalStopDisplacementMm,
            referenceStrainPercent = series.Method.FinalTargetStrainPercent,
            nominalD1Mm = series.Method.ModulusTargetD1Mm, nominalD2Mm = series.Method.ModulusTargetD2Mm,
            nominalReferenceDisplacementMm = FlexuralCalculationService.NominalReferencePosition(series.Method),
            nominalWidthMm = series.Method.DefaultWidthMm, nominalThicknessMm = series.Method.DefaultThicknessMm,
            supportSpanMm = comparisonSample?.ActualSupportSpanMm ?? series.Method.SupportSpanMm, specimenLengthMm = series.Method.SpecimenLengthMm,
            targetSpeedMmPerMin = series.Method.TargetSpeedMmPerMin,
            modulusDisplacementToleranceMm = series.Method.ModulusDisplacementToleranceMm,
            referenceStrainTolerancePercent = series.Method.FinalStrainTolerancePercent,
            supportRadiusMm = comparisonEquipment.SupportRollerRadiusMm, loadingNoseRadiusMm = comparisonEquipment.LoadingNoseRadiusMm,
            testDate = series.TestDate, printOrientation = series.PrintOrientation,
            comparisonKeyVersion = 2, configurationUniform = uniformConfiguration,
            comparisonKey = configurations.Length == 1 ? configurations[0] : ComparisonKey(series),
            fixtureMetadataKnown = uniformConfiguration && fixturesKnown && !string.IsNullOrWhiteSpace(series.Method.FixtureVersion) && !string.IsNullOrWhiteSpace(comparisonEquipment.FixtureIdentifier),
            quality = summary.QualityStatus,
            statistics = new
            {
                finalForceAtLimitN = Metric(summary.FinalForceAtLimit),
                loadRetentionPercent = Metric(summary.LoadRetention), loadRetentionAtLimitPercent = Metric(summary.LoadRetentionAtLimit),
                postPeakLoadReductionPercent = Metric(summary.PostPeakLoadReduction),
                postPeakLoadReductionAtLimitPercent = Metric(summary.PostPeakLoadReductionAtLimit),
                postPeakDisplacementMm = Metric(summary.PostPeakDisplacement),
                postReferenceStressIncreasePercent = Metric(summary.PostReferenceStressIncrease)
            },
            survival = new
            {
                ratePercent = summary.SurvivalRatePercent, testedCount = summary.SurvivalTestedCount,
                successfulCount = summary.SurvivalSuccessCount, fracturedAtOrBeforeLimitCount = summary.SurvivalFractureCount,
                indeterminateCount = summary.SurvivalIndeterminateCount, determinateCount = summary.SurvivalDeterminateCount,
                excludedCount = summary.SurvivalExcludedCount, plannedCount = summary.PlannedCount,
                configuredDisplacementLimitMm = series.Method.MaxExtendedDisplacementMm,
                endpointToleranceMm = series.Method.EndpointToleranceMm
            },
            fracture = new { ratePercent = summary.FractureRatePercent, fracturedCount = summary.FractureCount, applicableOutcomeCount = summary.ValidOutcomeCount },
            specimenDetailsPublished = includeSpecimens,
            specimens,
            meanPoints = includeSpecimens ? MeanPoints(pairs) : null,
            connectionPolicy = "Straight visual guides between adjacent role means require paired readings in a common specimen. No synthetic origin, smoothing, interpolated measurement values, toughness or absorbed-energy calculation.",
            generalEndpointMetricsAreDescriptive = true,
            standardizedEndpointMetricPolicy = "Use finalForceAtLimitN, loadRetentionAtLimitPercent and survival only within matching comparisonKey groups. General retention/reduction/displacement describe the actual recorded endpoint, which may differ between specimens.",
            chronologyPolicy = "Point roles are retained. Acquisition timestamps were not recorded; role order is not a claim of temporal order, especially for equal or missing displacement.",
            limitations = "Internal ISO 178-inspired, modified manual method; not ISO 178 compliant. Provisional fixture and repeatability validation pending. Large-deflection stress/strain are nominal beam-theory approximations. A comparison tolerance is not instrument accuracy or permission to exceed the fixture limit."
        };
    }

    public static string ComparisonKey(FlexuralTestSeries series, FlexuralSpecimen? sample = null)
    {
        var method = series.Method; var equipment = sample?.EquipmentOverride ?? series.Equipment;
        // Unique method/series IDs and dates do not split otherwise identical configurations.
        var configuration = JsonSerializer.Serialize(new
        {
            comparisonKeyVersion = 2,
            method.MethodCode, method.MethodVersion, method.ExtendedAnalysisVersion, method.FixtureVersion,
            equipment.FixtureIdentifier, equipment.Version, equipment.LoadingNoseRadiusMm, equipment.SupportRollerRadiusMm,
            widthMm = sample?.ActualWidthMm ?? method.DefaultWidthMm,
            thicknessMm = sample?.ActualThicknessMm ?? method.DefaultThicknessMm,
            supportSpanMm = sample?.ActualSupportSpanMm ?? method.SupportSpanMm,
            method.SpecimenLengthMm, method.TargetSpeedMmPerMin, method.ModulusTargetD1Mm, method.ModulusTargetD2Mm,
            method.NominalReferenceDisplacementMm, method.FinalTargetStrainPercent, method.FinalStrainTolerancePercent,
            method.MaxExtendedDisplacementMm, method.EndpointToleranceMm, series.PrintOrientation
        });
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(configuration)));
    }

    private static object Metric(FlexuralMetricStatistics metric) => new
    {
        mean = metric.Mean, minimum = metric.Min, maximum = metric.Max, median = metric.Median,
        sampleStandardDeviation = metric.StandardDeviation, cvPercent = metric.CvPercent,
        validSpecimenCount = metric.Count, excludedSpecimenCount = metric.ExcludedCount
    };

    private sealed record ProfilePair(string Role, double DisplacementMm, double ForceN, double? StrainPercent, double? StressMPa);

    // A force without its position (or vice versa) must not shift either coordinate.
    // Average nominal coordinates after each specimen's geometry has been applied.
    private static object[] MeanPoints(IEnumerable<ProfilePair> pairs) =>
        pairs.GroupBy(p => p.Role).Select(group =>
        {
            var nominal = group.Where(p => p.StrainPercent.HasValue && p.StressMPa.HasValue).ToArray();
            return new
            {
                role = group.Key,
                validSpecimenCount = group.Count(),
                displacementMm = FlexuralStatisticsService.Metric(group.Select(p => (double?)p.DisplacementMm)).Mean,
                forceN = FlexuralStatisticsService.Metric(group.Select(p => (double?)p.ForceN)).Mean,
                nominalSpecimenCount = nominal.Length,
                nominalStrainPercent = FlexuralStatisticsService.Metric(nominal.Select(p => p.StrainPercent)).Mean,
                nominalStressMPa = FlexuralStatisticsService.Metric(nominal.Select(p => p.StressMPa)).Mean
            };
        }).ToArray();

    private static object Specimen(FlexuralTestSeries series, FlexuralSpecimen raw, List<ProfilePair> pairs)
    {
        var specimen = series.Method.MethodVersion == "1.1"
            ? FlexuralObservationService.ForCalculation(raw, series.Equipment, series.Method) : raw;
        var result = FlexuralCalculationService.Calculate(raw, series.Method, series.Equipment);
        var width = specimen.ActualWidthMm ?? series.Method.DefaultWidthMm;
        var thickness = specimen.ActualThicknessMm ?? series.Method.DefaultThicknessMm;
        var span = specimen.ActualSupportSpanMm ?? series.Method.SupportSpanMm;
        var equipment = specimen.EquipmentOverride ?? series.Equipment;
        var usableSpecimen = specimen.Outcome is not (FlexuralOutcome.NotMeasurable or FlexuralOutcome.Aborted or FlexuralOutcome.Invalid) &&
            width > 0 && thickness > 0 && span > 0 && double.IsFinite(width) && double.IsFinite(thickness) && double.IsFinite(span);
        var points = new List<object>();
        void Point(string role, int roleOrder, string positionProperty, double? displacement, double? force, double? nominal = null)
        {
            var accepted = FlexuralPositionAcceptanceService.IsPositionAccepted(specimen, positionProperty, series.Method);
            var evidence = positionProperty switch
            {
                "D1" => specimen.PositionAcceptance?.D1, "D2" => specimen.PositionAcceptance?.D2,
                "RefD" => specimen.PositionAcceptance?.Reference, "MaxD" => specimen.PositionAcceptance?.Maximum,
                "StopD" => specimen.PositionAcceptance?.Stop, "BreakD" => specimen.PositionAcceptance?.Break,
                "EndD" => specimen.PositionAcceptance?.End, _ => null
            };
            var recordedPosition = accepted || evidence?.Origin == FlexuralPositionOrigin.ManualOverride ||
                evidence is null && displacement.HasValue && (positionProperty is "MaxD" or "BreakD" or "StopD");
            if (!force.HasValue && !recordedPosition) return;
            var finiteForce = force is double value && double.IsFinite(value) && value >= 0;
            var validForce = finiteForce && (equipment.MaximumForceN is not double capacity || force <= capacity);
            var actual = accepted && displacement is double d && double.IsFinite(d) ? displacement : null;
            var applicable = usableSpecimen && (role switch
            {
                "Maximum" => result.DeflectionAtMaximumForceMm.HasValue,
                "Final" => result.TerminalDeflectionMm.HasValue,
                "Fracture" => result.DeflectionAtBreakMm.HasValue,
                _ => true
            });
            var valid = applicable && validForce && actual.HasValue;
            var stress = FlexuralCalculationService.NominalStressMPa(applicable && validForce ? force : null, width, thickness, span);
            var strain = FlexuralCalculationService.NominalStrainPercent(applicable ? actual : null, thickness, span);
            if (valid) pairs.Add(new(role, actual!.Value, force!.Value, strain, stress));
            points.Add(new
            {
                role, roleOrder, displacementMm = actual,
                recordedDisplacementMm = recordedPosition && displacement is double rd && double.IsFinite(rd) ? displacement : null,
                nominalDisplacementMm = nominal, forceN = finiteForce ? force : null,
                nominalStressMPa = stress, nominalStrainPercent = strain,
                positionAccepted = accepted, forceValid = validForce, validForProfile = valid,
                validForDisplacementMarker = applicable && actual.HasValue,
                positionOrigin = evidence?.Origin.ToString() ?? "HistoricalUnknown",
                peakConfirmed = role == "Maximum" && result.ConfirmedPeakStressMPa.HasValue,
                applicableConfirmedPeak = role == "Maximum" && result.FlexuralStrengthMPa.HasValue,
                acquisitionTimestamp = (string?)null
            });
        }
        Point("Modulus1", 1, "D1", specimen.D1, specimen.F1, series.Method.ModulusTargetD1Mm);
        Point("Modulus2", 2, "D2", specimen.D2, specimen.F2, series.Method.ModulusTargetD2Mm);
        if (series.Method.MethodVersion == "1.0")
        {
            var role = specimen.Outcome == FlexuralOutcome.Fractured ? "Fracture" : specimen.Outcome == FlexuralOutcome.CompletedAtTarget ? "Reference" : "LegacyEnd";
            Point(role, 3, "EndD", specimen.EndD, specimen.EndF);
            Point("Maximum", 4, "MaxD", specimen.MaxD, specimen.MaxF);
        }
        else
        {
            Point("Reference", 3, "RefD", specimen.RefD, specimen.RefF, FlexuralCalculationService.NominalReferencePosition(series.Method, thickness, span));
            Point("Maximum", 4, "MaxD", specimen.MaxD, specimen.MaxF);
            Point("Final", 5, "StopD", specimen.StopD, specimen.StopF, series.Method.NominalStopDisplacementMm);
            Point("Fracture", 6, "BreakD", specimen.BreakD, specimen.BreakF);
        }
        return new
        {
            materialId = series.MaterialID, specimenIdentifier = specimen.SpecimenID, specimenNumber = specimen.SpecimenNumber,
            publicationApproved = series.PublicationApproved, methodVersion = series.Method.MethodVersion, fixtureVersion = series.Method.FixtureVersion,
            comparisonKey = ComparisonKey(series, specimen), widthMm = width, thicknessMm = thickness, supportSpanMm = span,
            dimensionsAreNominal = specimen.DimensionsAreNominal, peakConfirmed = result.ConfirmedPeakStressMPa.HasValue,
            terminationOutcome = specimen.Outcome.ToString(), terminationReason = specimen.TerminationReason.ToString(),
            points, quality = new { errors = result.Errors.ToArray(), warnings = result.Warnings.ToArray() },
            derived = new
            {
                modulusMPa = result.EstimatedModulusMPa, flexuralStrengthMPa = result.FlexuralStrengthMPa,
                maximumStressMPa = result.MaximumMeasuredStressMPa, stressAt35PercentMPa = result.StressAtApprox35PercentMPa,
                finalForceN = result.FinalForceN, finalStressMPa = result.TerminalStressMPa, finalStrainPercent = result.TerminalStrainPercent,
                loadRetentionPercent = result.LoadRetentionPercent, loadRetentionAtLimitPercent = result.LoadRetentionAtLimitPercent,
                postPeakReductionPercent = result.PostPeakLoadReductionPercent, postPeakDisplacementMm = result.PostPeakDisplacementMm,
                postReferenceStressIncreasePercent = result.PostReferenceStressIncreasePercent,
                survivedLimit = result.SurvivalAtLimit, survivalAssessment = result.SurvivalAssessment
            }
        };
    }
}
