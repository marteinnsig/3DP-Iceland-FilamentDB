using System.Globalization;
using FilamentDbApp.Models;

namespace FilamentDbApp.Services.Calculations;

/// <summary>Numeric contracts for fixed method references and Overall by available weight.</summary>
public static class ImpactScorePolicyVerification
{
    internal static MaterialResults WithAdditionalMeasurements(MaterialResults summary) => summary with
    {
        Torsion = TorsionProjectionService.Build(new TorsionMeasurementRecord
        {
            MaterialID = summary.MaterialId, FlatSamples = ["1.5", "", "", "", ""]
        }),
        HasFlexuralResults = true,
        FlexuralModulusMpa = 2000,
        Shrinkage = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord
        {
            MaterialID = summary.MaterialId, Lengths = ["79", "", "", "", ""]
        })
    };

    public static bool RunVerification()
    {
        static bool Near(double? value, double expected) => value is double actual && Math.Abs(actual - expected) < 1e-9;
        var policy = new ImpactScoreReferencePolicy("test-v1", 200, 100);
        PendulumMethodResults Method(double mean, string method) => new(
            new(10, 10, 10, 0, 0, 0, mean, mean * .1, 10, mean, mean), policy.ReferenceFor(method), "2026-09-28")
            { ReferencePolicyVersion = policy.Version };
        var izod = Method(100, "Izod");
        var charpy = Method(25, "Charpy");
        if (!Near(izod.Score, 50) || !Near(charpy.Score, 25) ||
            (izod with { ReferencePolicyVersion = "" }).Score is not null) return false;
        foreach (var invalid in new double?[] { null, 0, -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            var rejected = new ImpactScoreReferencePolicy("test-invalid", invalid, invalid);
            if (rejected.ReferenceFor("Izod") is not null || rejected.ReferenceFor("Charpy") is not null ||
                (izod with { ReferenceMaximumKjM2 = invalid }).Score is not null) return false;
        }
        if (new ImpactScoreReferencePolicy(" ", 200, 100).ReferenceFor("Izod") is not null ||
            policy.ReferenceFor("Unknown") is not null ||
            ImpactScoreReferencePolicy.Current.ReferenceFor("Izod") != 80 ||
            ImpactScoreReferencePolicy.Current.ReferenceFor("Charpy") != 80) return false;
        foreach (var method in new[] { "Izod", "Charpy" })
        foreach (var sample in new[] { (Mean: 0d, Score: 0d), (Mean: 3.218, Score: 4.0225), (Mean: 40d, Score: 50d), (Mean: 80d, Score: 100d), (Mean: 120d, Score: 100d) })
        {
            var current = Method(sample.Mean, method) with
            { ReferenceMaximumKjM2 = ImpactScoreReferencePolicy.Current.ReferenceFor(method), ReferencePolicyVersion = ImpactScoreReferencePolicy.Current.Version };
            if (!Near(current.Score, sample.Score) || current.MeanKjM2 != sample.Mean) return false;
        }
        var unconfigured = izod with { ReferenceMaximumKjM2 = null,
            ReferencePolicyVersion = "test-unconfigured" };
        if (!unconfigured.HasResults || unconfigured.MeanKjM2 != 100 || unconfigured.Score is not null ||
            unconfigured.Statistics.ValidCount != 10) return false;

        var rating = new RatingResult(1, "Fixture", "Fixture");
        MeasurementSetResult Set(double mean, double cv = .1, int count = 10) => new(mean, mean * cv, cv, count, 10, rating);
        var summary = WithAdditionalMeasurements(new MaterialResults("fixture", new(Set(20), Set(40), 1, DateTime.UnixEpoch),
            new(Set(56), Set(56), 105.411, .0000481603, 56.9735, DateTime.UnixEpoch),
            new(1, 1500, rating, DateTime.UnixEpoch), DateTime.UnixEpoch) { Izod = izod, Charpy = charpy });
        var service = new EngineeringScoringService();
        var profile = service.BuildProfile(summary);
        // The two impact scores retain independent 7% weights, even when their family is incomplete.
        const double weightedPoints = 14 * (37.5 + 50 + 90 + 50 + 75 + 40) + 7 * (50 + 25) + 2 * 50;
        const double expected = weightedPoints / 100;
        static bool Ranked(EngineeringScoreProfile p, int weight, int families, double score) =>
            p.ScorePolicyVersion == "engineering-score-v3-available-weight" && p.IsOverallComparable &&
            p.MeasuredWeightPercent == weight && p.ScoredComponentCount == families && Near(p.OverallScore, score);
        static bool Unranked(EngineeringScoreProfile p) =>
            p.OverallScore is null && !p.IsOverallComparable && p.MeasuredWeightPercent == 0 && p.ScoredComponentCount == 0;
        static bool Complete(EngineeringScoreProfile p) =>
            Ranked(p, 100, 8, expected) && p.MeasuredImpactMethodCount == 2 && p.ScoredImpactMethodCount == 2 &&
            p.ImpactScore is null && Near(p.ImpactFamilyScore, 37.5) && Near(p.ConsistencyScore, 90) &&
            Near(p.TorsionScore, 75) && Near(p.FlexuralModulusScore, 40) && Near(p.ShrinkageScore, 50);
        static bool MissingOne(EngineeringScoreProfile p, double omittedScore, int omittedWeight = 14) =>
            Ranked(p, 100 - omittedWeight, 7, (weightedPoints - omittedWeight * omittedScore) / (100 - omittedWeight));
        if (!Complete(profile) || !Complete(service.BuildProfile(summary, 171))) return false;
        var empty = new MaterialResults("empty", null, null, null, DateTime.UnixEpoch);
        if (!Unranked(service.BuildProfile(empty, 171)) || !Unranked(service.BuildProfile(null, [], 171))) return false;
        if (!Ranked(service.BuildProfile(summary with { Torsion = null, Shrinkage = null, FlexuralModulusMpa = null }),
                70, 5, 53)) return false;
        foreach (var legacy in new ImpactResults?[] { null,
            new(Set(0, 0, 1), Set(1000, 9, 100), 10, 1, 1000, DateTime.UnixEpoch),
            new(Set(double.NaN, double.NaN, 0), Set(double.PositiveInfinity, 3, 300), null, null, null, DateTime.UnixEpoch) })
        {
            var changed = service.BuildProfile(summary with { Impact = legacy });
            if (!Complete(changed)) return false;
        }
        var missing = service.BuildProfile(summary with { Charpy = null });
        if (!MissingOne(missing, 25, 7) || missing.ImpactFamilyScore is not null ||
            missing.MeasuredImpactMethodCount != 1 || missing.ScoredImpactMethodCount != 1) return false;
        var noReference = service.BuildProfile(summary with { Izod = unconfigured });
        if (!MissingOne(noReference, 50, 7) || noReference.ImpactFamilyScore is not null ||
            noReference.MeasuredImpactMethodCount != 2 || noReference.ScoredImpactMethodCount != 1) return false;
        var noVariation = summary with
        {
            Tensile = new(Set(20) with { CoefficientOfVariation = null }, Set(40) with { CoefficientOfVariation = null }, 1, DateTime.UnixEpoch),
            Izod = izod with { Statistics = izod.Statistics with { CvPercent = null } },
            Charpy = charpy with { Statistics = charpy.Statistics with { CvPercent = null } }
        };
        // Removing both tensile readings also removes adhesion. With flat zero only adhesion is unavailable.
        if (!Ranked(service.BuildProfile(summary with { Tensile = null }), 72, 6, (weightedPoints - 14 * (37.5 + 50)) / 72) ||
            !MissingOne(service.BuildProfile(noVariation), 90) ||
            !Ranked(service.BuildProfile(summary with { Tensile = new(Set(20), Set(0), 1, DateTime.UnixEpoch) }),
                86, 7, (weightedPoints - 14 * (37.5 - 12.5 + 50)) / 86) ||
            !MissingOne(service.BuildProfile(summary with { Stiffness = null }), 50) ||
            !MissingOne(service.BuildProfile(summary with { Izod = null }), 50, 7) ||
            !MissingOne(service.BuildProfile(summary with { Torsion = null }), 75) ||
            !MissingOne(service.BuildProfile(summary with { Shrinkage = null }), 50, 2) ||
            !MissingOne(service.BuildProfile(summary with { FlexuralModulusMpa = null }), 40)) return false;
        foreach (var invalid in new[] { -1d, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            var rejected = service.BuildProfile(summary with { FlexuralModulusMpa = invalid });
            if (!MissingOne(rejected, 40) || rejected.FlexuralModulusScore is not null) return false;
        }
        // Change only the mean or only the orientation ratio to test their rates independently.
        var stronger = summary with { Tensile = new(Set(40), Set(80), 1, DateTime.UnixEpoch) };
        var isotropic = summary with { Tensile = new(Set(30), Set(30), 1, DateTime.UnixEpoch) };
        var stiffer = summary with { Stiffness = new(1, 3000, rating, DateTime.UnixEpoch) };
        var higherCv = summary with { Izod = izod with { Statistics = izod.Statistics with { CvPercent = 30 } } };
        if (!Near(service.BuildProfile(stronger).OverallScore, expected + .14 * 37.5) ||
            !Near(service.BuildProfile(isotropic).OverallScore, expected + .14 * 50) ||
            !Near(service.BuildProfile(stiffer).OverallScore, expected + .14 * 50) ||
            !Near(service.BuildProfile(higherCv).OverallScore, expected - .14 * 5) ||
            !Near(service.BuildProfile(summary with { Izod = Method(0, "Izod") }).OverallScore, expected - .07 * 50) ||
            !Near(service.BuildProfile(summary with { Charpy = Method(0, "Charpy") }).OverallScore, expected - .07 * 25)) return false;
        var zeros = service.BuildProfile(summary with { Izod = Method(0, "Izod"), Charpy = Method(0, "Charpy") });
        if (!Near(zeros.ImpactFamilyScore, 0) || !Ranked(zeros, 100, 8, expected - .14 * 37.5)) return false;

        var tensile = new TensileTestResult { UprightMpa = "20", FlatMpa = "40", CvUpright = "10%", CvFlat = "10%",
            SamplesUpright = "10", SamplesFlat = "10" };
        TestSummaryMetric Metric(string method, string name, string value, string? unit = null) => new()
            { TestType = method, MetricName = name, MetricValue = value, Unit = unit, SourceSheet = "Fixture", SourceColumn = name };
        TestSummaryMetric Flexural(string modulus, string unit = "MPa") => Metric("Flexural", "Estimated flexural modulus", modulus, unit);
        var metrics = new List<TestSummaryMetric>
        {
            Metric("Stiffness", "Modulus", "1500"),
            Metric("Torsion", "Mean N·m", "1.5"), Metric("Torsion", "Samples", "1"),
            Metric("Torsion", "Score reference", "2"), Metric("Torsion", "Score policy", TorsionProjectionService.ReferencePolicyVersion),
            Flexural("2000"), Metric("Shrinkage", "Mean shrinkage", "1.25", "%")
        };
        foreach (var item in new[] { ("Izod", izod), ("Charpy", charpy) })
        {
            metrics.Add(Metric(item.Item1, "Mean kJ/m²", item.Item2.MeanKjM2!.Value.ToString(CultureInfo.InvariantCulture)));
            metrics.Add(Metric(item.Item1, "Samples", "10"));
            metrics.Add(Metric(item.Item1, "CV", "10"));
            metrics.Add(Metric(item.Item1, "Score reference", item.Item2.ReferenceMaximumKjM2!.Value.ToString(CultureInfo.InvariantCulture)));
            metrics.Add(Metric(item.Item1, "Score policy", policy.Version));
            metrics.Add(Metric(item.Item1, "Score", "99")); // Retired cached score must be ignored.
        }
        if (!Complete(service.BuildProfile(tensile, metrics)) || !Complete(service.BuildProfile(tensile, metrics, 171))) return false;
        var baseMetrics = metrics.Where(x => x.TestType is "Stiffness" or "Izod" or "Charpy").ToArray();
        if (!Ranked(service.BuildProfile(tensile, baseMetrics), 70, 5, 53)) return false;
        foreach (var (method, value, weight) in new[] { ("Flexural", 40, 14), ("Torsion", 75, 14), ("Shrinkage", 50, 2) })
            if (!MissingOne(service.BuildProfile(tensile, metrics.Where(x => x.TestType != method).ToArray()), value, weight)) return false;
        // A direct method without a CV supplies only its own 7%. A real zero still yields a ranked score.
        foreach (var (method, mean, score) in new[] { ("Izod", 100, 50), ("Charpy", 25, 25), ("Charpy", 0, 0) })
        {
            var measurement = Method(mean, method);
            measurement = measurement with { Statistics = measurement.Statistics with { CvPercent = null } };
            var single = method == "Izod" ? empty with { Izod = measurement } : empty with { Charpy = measurement };
            var rows = metrics.Where(x => x.TestType == method && x.MetricName is not ("CV" or "Mean kJ/m²"))
                .Append(Metric(method, "Mean kJ/m²", mean.ToString(CultureInfo.InvariantCulture))).ToArray();
            foreach (var isolated in new[] { service.BuildProfile(single), service.BuildProfile(null, rows) })
                if (!Ranked(isolated, 7, 0, score) || isolated.ImpactFamilyScore is not null ||
                    isolated.ScoredImpactMethodCount != 1 || isolated.ConsistencyScore is not null) return false;
        }
        if (!Ranked(service.BuildProfile(empty with { Izod = izod }), 21, 1, (7 * 50 + 14 * 90) / 21d)) return false;
        var withoutFlexural = metrics.Where(x => x.TestType != "Flexural").ToArray();
        foreach (var invalid in new[] { Flexural("-1"), Flexural("NaN"), Flexural("Infinity"), Flexural("2", "GPa") })
            if (!MissingOne(service.BuildProfile(tensile, withoutFlexural.Append(invalid).ToArray()), 40)) return false;
        if (!MissingOne(service.BuildProfile(tensile, metrics.Append(Flexural("2000")).ToArray()), 40)) return false;
        foreach (var (mpa, score) in new[] { (0, 0), (5000, 100), (6000, 100) })
        {
            var typed = service.BuildProfile(summary with { FlexuralModulusMpa = mpa });
            var metric = service.BuildProfile(tensile, withoutFlexural.Append(Flexural(mpa.ToString(CultureInfo.InvariantCulture))).ToArray());
            var total = expected + .14 * (score - 40);
            if (!Ranked(typed, 100, 8, total) || !Ranked(metric, 100, 8, total) ||
                typed.FlexuralModulusScore != score || metric.FlexuralModulusScore != score) return false;
        }
        foreach (var (length, percent, score) in new[] { ("78", "2.5", 0), ("80", "0", 100) })
        {
            var measured = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord
            {
                MaterialID = summary.MaterialId, Lengths = [length, "", "", "", ""]
            });
            var typed = service.BuildProfile(summary with { Shrinkage = measured });
            var metric = service.BuildProfile(tensile, metrics.Where(x => x.TestType != "Shrinkage")
                .Append(Metric("Shrinkage", "Mean shrinkage", percent, "%")).ToArray());
            var total = expected + .02 * (score - 50);
            if (!Ranked(typed, 100, 8, total) || !Ranked(metric, 100, 8, total) ||
                typed.ShrinkageScore != score || metric.ShrinkageScore != score) return false;
        }
        metrics.AddRange(new[] { Metric("Impact", "Flat", "999999"), Metric("Impact", "Upright", "999999"),
            Metric("Impact", "CV Flat", "999"), Metric("Impact", "Samples Flat", "1") });
        if (!Complete(service.BuildProfile(tensile, metrics))) return false;
        foreach (var key in new[] { "Score reference", "Score policy", "Samples" })
        {
            var incomplete = metrics.Where(x => !(x.TestType == "Charpy" && x.MetricName == key)).ToArray();
            var partial = service.BuildProfile(tensile, incomplete);
            if (!MissingOne(partial, 25, 7) || partial.ImpactFamilyScore is not null) return false;
        }
        return true;
    }
}
