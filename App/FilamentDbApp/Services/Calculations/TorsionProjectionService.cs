using FilamentDbApp.Models;

namespace FilamentDbApp.Services.Calculations;

/// <summary>Saved peak-torque evidence for one print orientation; raw slots are copied and immutable.</summary>
public sealed class TorsionOrientationResults
{
    internal TorsionOrientationResults(IEnumerable<string> samples, string measuredDate, double diameterMm)
    {
        var raw = samples.ToArray();
        if (raw.Length != 5 || raw.Any(value => value is null ||
                (!string.IsNullOrWhiteSpace(value) && !TorsionStatistics.TryParse(value, out _))))
            throw new ArgumentException("A torsion orientation requires five blank or finite non-negative torque slots.", nameof(samples));
        RawSamples = Array.AsReadOnly(raw);
        MeasuredDate = measuredDate;
        var statistics = TorsionStatistics.Summarize(raw);
        SampleCount = statistics.SampleCount;
        MeanTorqueNm = Finite(statistics.Average);
        SampleStdDevNm = Finite(statistics.StandardDeviationSample);
        CvPercent = Finite(statistics.CoefficientOfVariation);
        Confidence = statistics.Confidence;
        DiameterMm = diameterMm;
        MeanNominalShearStressMpa = TorsionShearStressService.Convert(MeanTorqueNm, diameterMm);
        SampleStdDevMpa = TorsionShearStressService.Convert(SampleStdDevNm, diameterMm);
    }

    public IReadOnlyList<string> RawSamples { get; }
    public string MeasuredDate { get; }
    public double? MeanTorqueNm { get; }
    public double? SampleStdDevNm { get; }
    public double DiameterMm { get; }
    public double? MeanNominalShearStressMpa { get; }
    public double? SampleStdDevMpa { get; }
    public double? CvPercent { get; }
    public int SampleCount { get; }
    public int? Confidence { get; }
    public bool HasResults => SampleCount > 0 && MeanTorqueNm.HasValue;

    private static double? Finite(double? value) => value is double number && double.IsFinite(number) ? number : null;
}

/// <summary>Per-material evidence, without private notes or a cohort-dependent reference.</summary>
public sealed class TorsionMaterialResults
{
    internal TorsionMaterialResults(string materialId, TorsionOrientationResults upright,
        TorsionOrientationResults flat, string measuredDate)
    {
        MaterialId = materialId;
        Upright = upright;
        Flat = flat;
        MeasuredDate = measuredDate;
        var means = new[] { upright.MeanTorqueNm, flat.MeanTorqueNm }
            .Where(value => value.HasValue).Select(value => value!.Value).ToArray();
        // Halve before addition for the two-orientation mean to avoid overflow.
        MeanTorqueNm = means.Length switch { 0 => null, 1 => means[0], _ => means[0] / 2 + means[1] / 2 };
    }

    public string MaterialId { get; }
    public TorsionOrientationResults Upright { get; }
    public TorsionOrientationResults Flat { get; }
    public string MeasuredDate { get; }
    public double? MeanTorqueNm { get; }
    public double DiameterMm => Flat.DiameterMm;
    public double? MeanNominalShearStressMpa => TorsionShearStressService.Convert(MeanTorqueNm, DiameterMm);
    public bool HasResults => Upright.HasResults || Flat.HasResults;
    public double ReferenceMaximumNm => TorsionProjectionService.ReferenceMaximumNm;
    public string ReferencePolicyVersion => TorsionProjectionService.ReferencePolicyVersion;
    public double? Score => MeanTorqueNm is double mean
        ? Math.Clamp(mean / ReferenceMaximumNm * 100d, 0d, 100d) : null;
}

/// <summary>
/// The owner-selected reference is fixed and versioned. A future reference change must
/// explicitly change both constants; new cohort measurements never alter this policy.
/// Peak torque contributes 14% to Overall. Consistency and raw readings are independent.
/// </summary>
public static class TorsionProjectionService
{
    public const double ReferenceMaximumNm = 2d;
    public const string ReferencePolicyVersion = "torsion-peak-torque-fixed2nm-v1";

    public static TorsionMaterialResults Build(TorsionMeasurementRecord? row, double diameterMm = TorsionShearStressService.DefaultDiameterMm)
    {
        _ = TorsionShearStressService.Factor(diameterMm);
        var date = row?.MeasuredDate ?? "";
        return new TorsionMaterialResults(row?.MaterialID ?? "",
            new TorsionOrientationResults(row?.UprightSamples ?? ["", "", "", "", ""], date, diameterMm),
            new TorsionOrientationResults(row?.FlatSamples ?? ["", "", "", "", ""], date, diameterMm), date);
    }

    public static bool Verify()
    {
        bool Near(double? actual, double expected) => actual.HasValue && Math.Abs(actual.Value - expected) < 1e-10;
        var empty = Build(null);
        var raw = new TorsionMeasurementRecord
        {
            MaterialID = "TORSION-PROJECTION", MeasuredDate = "2026-12-05",
            UprightSamples = ["0,5", "1.5", "", "", ""],
            FlatSamples = ["2", "2", "2", "2", "2"], TestNotes = "Private notes are not projected."
        };
        var original = Build(raw);
        raw.UprightSamples[0] = "100";
        var zero = Build(new TorsionMeasurementRecord { UprightSamples = ["0", "0", "", "", ""] });
        var oneOrientation = Build(new TorsionMeasurementRecord { FlatSamples = ["1", "", "", "", ""] });
        var capped = Build(new TorsionMeasurementRecord { UprightSamples = ["3", "", "", "", ""] });
        var sameMaterial = Build(new TorsionMeasurementRecord
        {
            UprightSamples = ["0,5", "1.5", "", "", ""], FlatSamples = ["2", "2", "2", "2", "2"]
        });
        // A second, unrelated material cannot change the first material's reference or score.
        _ = Build(new TorsionMeasurementRecord { FlatSamples = ["1000", "", "", "", ""] });
        var rejected = false;
        try { _ = Build(new TorsionMeasurementRecord { FlatSamples = ["NaN", "", "", "", ""] }); }
        catch (ArgumentException) { rejected = true; }
        return !empty.HasResults && empty.Score is null && empty.MeanTorqueNm is null &&
            empty.Upright.SampleCount == 0 && empty.Flat.SampleCount == 0 &&
            original.MaterialId == "TORSION-PROJECTION" && original.MeasuredDate == "2026-12-05" &&
            original.Upright.MeasuredDate == original.MeasuredDate && original.Flat.MeasuredDate == original.MeasuredDate &&
            original.Upright.RawSamples.SequenceEqual(["0,5", "1.5", "", "", ""]) &&
            Near(original.Upright.MeanTorqueNm, 1) && Near(original.Flat.MeanTorqueNm, 2) &&
            Near(original.Upright.SampleStdDevNm, Math.Sqrt(0.5)) &&
            Near(original.Upright.CvPercent, Math.Sqrt(0.5) * 100) &&
            original.Upright.SampleCount == 2 && original.Flat.SampleCount == 5 &&
            original.Upright.Confidence == 2 && original.Flat.Confidence == 5 &&
            Near(original.MeanTorqueNm, 1.5) && Near(original.Score, 75) &&
            zero.HasResults && zero.Score == 0 && zero.Upright.MeanTorqueNm == 0 &&
            zero.Upright.SampleStdDevNm == 0 && zero.Upright.CvPercent is null &&
            oneOrientation.Score == 50 && oneOrientation.Upright.MeanTorqueNm is null &&
            oneOrientation.Flat.SampleStdDevNm is null && oneOrientation.Flat.CvPercent is null &&
            capped.Score == 100 && capped.Upright.MeanTorqueNm == 3 &&
            sameMaterial.Score == original.Score && sameMaterial.ReferenceMaximumNm == 2 &&
            sameMaterial.ReferencePolicyVersion == ReferencePolicyVersion && rejected && VerifyScoring(original);
    }

    private static bool VerifyScoring(TorsionMaterialResults torsion)
    {
        var service = new EngineeringScoringService();
        var rating = new RatingResult(1, "Fixture", "Fixture");
        MeasurementSetResult Set(double mean) => new(mean, mean * .1, .1, 10, 10, rating);
        PendulumMethodResults Method(double mean) => new(new(10, 10, 10, 0, 0, 0, mean, mean * .1, 10, mean, mean),
            80, "2026-12-05") { ReferencePolicyVersion = "torsion-parity-fixture" };
        var baseline = new MaterialResults("TORSION-PARITY", new(Set(20), Set(40), 1, DateTime.UnixEpoch),
            null, new(1, 1500, rating, DateTime.UnixEpoch), DateTime.UnixEpoch)
        {
            Izod = Method(40), Charpy = Method(20),
            HasFlexuralResults = true, FlexuralModulusMpa = 2000,
            Shrinkage = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord
            {
                MaterialID = "TORSION-PARITY", Lengths = ["79", "", "", "", ""]
            })
        };
        var before = service.BuildProfile(baseline);
        var typed = service.BuildProfile(baseline with { Torsion = torsion });
        if (before.OverallScore is not double partial || !before.IsOverallComparable || before.ScoredComponentCount != 7 ||
            before.MeasuredWeightPercent != 86 || Math.Abs(partial - (5420d - 14 * 75) / 86) > 1e-9 ||
            before.TorsionScore is not null || typed.TorsionScore != 75 || typed.TorsionMeanTorqueNm != 1.5 ||
            !typed.IsOverallComparable || typed.MeasuredWeightPercent != 100 ||
            typed.OverallScore is not double overall || Math.Abs(overall - 54.2) > 1e-9 ||
            typed.ConsistencyScore != before.ConsistencyScore || typed.ScoredComponentCount != 8 ||
            typed.ScorePolicyVersion != before.ScorePolicyVersion) return false;

        TestSummaryMetric Metric(string test, string name, string value, string? unit = null) => new()
        { TestType = test, MetricName = name, MetricValue = value, Unit = unit, SourceSheet = "Fixture", SourceColumn = name };
        var tensile = new TensileTestResult { UprightMpa = "20", FlatMpa = "40", CvUpright = "10%", CvFlat = "10%", SamplesUpright = "10", SamplesFlat = "10" };
        var baselineMetrics = new List<TestSummaryMetric>
        {
            Metric("Stiffness", "Modulus", "1500"), Metric("Flexural", "Estimated flexural modulus", "2000", "MPa"),
            Metric("Shrinkage", "Mean shrinkage", "1.25", "%")
        };
        foreach (var (method, mean) in new[] { ("Izod", "40"), ("Charpy", "20") })
            baselineMetrics.AddRange([Metric(method, "Mean kJ/m²", mean), Metric(method, "Samples", "10"), Metric(method, "CV", "10"),
                Metric(method, "Score reference", "80"), Metric(method, "Score policy", "torsion-parity-fixture")]);
        var torsionMetrics = new[] { Metric("Torsion", "Mean N·m", "1,5"), Metric("Torsion", "Samples", "7"),
            Metric("Torsion", "Score reference", "2"), Metric("Torsion", "Score policy", ReferencePolicyVersion) };
        var metric = service.BuildProfile(tensile, baselineMetrics.Concat(torsionMetrics).ToArray());
        if (metric.TorsionScore != typed.TorsionScore || metric.TorsionMeanTorqueNm != typed.TorsionMeanTorqueNm ||
            metric.OverallScore != typed.OverallScore || metric.MeasuredWeightPercent != 100 ||
            metric.ConsistencyScore != typed.ConsistencyScore ||
            metric.TorsionReferenceMaximumNm != 2 || metric.TorsionReferencePolicyVersion != ReferencePolicyVersion) return false;

        foreach (var (name, badValue) in new[] { ("Score policy", "old-policy"), ("Score reference", "3"),
            ("Samples", "0"), ("Samples", "1.5"), ("Samples", "11"), ("Mean N·m", "NaN"), ("Mean N·m", "-1") })
        {
            var rejected = service.BuildProfile(tensile, baselineMetrics.Concat(torsionMetrics.Select(row =>
                row.MetricName == name ? Metric("Torsion", name, badValue) : row)).ToArray());
            if (rejected.TorsionScore is not null || rejected.MeasuredWeightPercent != 86 || rejected.OverallScore != before.OverallScore ||
                rejected.ConsistencyScore != before.ConsistencyScore) return false;
        }
        foreach (var missing in torsionMetrics)
            if (service.BuildProfile(tensile, baselineMetrics.Concat(torsionMetrics.Where(row => row != missing)).ToArray()).TorsionScore is not null) return false;
        if (service.BuildProfile(tensile, baselineMetrics.Concat(torsionMetrics).Append(torsionMetrics[0]).ToArray()).TorsionScore is not null) return false;
        var zero = service.BuildProfile(tensile, baselineMetrics.Concat(torsionMetrics.Select(row =>
            row.MetricName == "Mean N·m" ? Metric("Torsion", "Mean N·m", "0") : row)).ToArray());
        return zero.TorsionScore == 0 && zero.IsOverallComparable && zero.MeasuredWeightPercent == 100 &&
            zero.OverallScore is double zeroOverall &&
            Math.Abs(overall - zeroOverall - .14 * 75) < 1e-9 && zero.ConsistencyScore == before.ConsistencyScore;
    }
}
