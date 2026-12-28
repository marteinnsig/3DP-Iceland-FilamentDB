using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp.Services.Website;
using System.Globalization;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Pure integration contracts; no owner database, browser, network or process input.</summary>
public static class ShrinkageIntegrationVerification
{
    public static bool Verify()
    {
        var scorer = new EngineeringScoringService();
        var generator = new WebsiteChartGeneratorService();
        MaterialResults Summary(string id, params string[] lengths) => new(id, null, null, null, DateTime.UnixEpoch)
        {
            Shrinkage = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord
            {
                MaterialID = id, Lengths = lengths, TestNotes = "PRIVATE-SHRINKAGE-NOTES", MeasuredDate = "2026-12-11"
            })
        };
        TestSummaryMetric Metric(double mean) => new()
        {
            TestType = "Shrinkage", MetricName = "Mean shrinkage", MetricValue = mean.ToString("G17", CultureInfo.InvariantCulture),
            Unit = "%", SourceSheet = "Synthetic verification", SourceColumn = "Mean shrinkage"
        };
        var measured = Summary("A", "79", "79", "79", "79", "79");
        var zero = Summary("B", "80", "80", "80", "80", "80");
        var missing = Summary("C", "", "", "", "", "");
        foreach (var summary in new[] { measured, zero, Summary("Boundary", "78"), Summary("Beyond", "77"), Summary("Expansion", "81") })
        {
            var typed = scorer.BuildProfile(summary);
            var metric = scorer.BuildProfile(null, [Metric(summary.Shrinkage!.MeanShrinkagePercent!.Value)]);
            if (typed.ShrinkageScore != metric.ShrinkageScore || typed.ShrinkageMeanPercent != metric.ShrinkageMeanPercent ||
                typed.ScoredComponentCount != 1 || metric.ScoredComponentCount != 1 ||
                !typed.IsOverallComparable || !metric.IsOverallComparable ||
                typed.MeasuredWeightPercent != 2 || metric.MeasuredWeightPercent != 2 ||
                typed.OverallScore != typed.ShrinkageScore || metric.OverallScore != metric.ShrinkageScore ||
                typed.ConsistencyScore is not null || metric.ConsistencyScore is not null) return false;
        }
        var unmeasured = scorer.BuildProfile(missing);
        if (scorer.BuildProfile(measured).ShrinkageScore != 50 || scorer.BuildProfile(zero).ShrinkageScore != 100 ||
            unmeasured.ShrinkageScore is not null || unmeasured.ScoredComponentCount != 0 ||
            unmeasured.MeasuredWeightPercent != 0 || unmeasured.IsOverallComparable || unmeasured.OverallScore is not null ||
            scorer.BuildProfile(null, []).ShrinkageScore is not null ||
            scorer.BuildProfile(null, [Metric(double.NaN)]).ShrinkageScore is not null ||
            scorer.BuildProfile(null, [Metric(1.25), Metric(1.25)]).ShrinkageScore is not null) return false;

        var commonKeys = new[] { "msrpUsd", "landedCostUsd", "msrpUsdPerKg", "landedCostUsdPerKg", "pricingStatus",
            "thermalResultTemperatureC", "thermalScore", "thermalMethodVersion", "thermalLimitation",
            "tpuCompressionForce30N", "tpuCompressionSd30N", "tpuCompressionCv30Percent", "tpuCompressionN30",
            "tpuCompressionForce10N", "tpuCompressionMethodVersion" };
        WebsiteChartMaterialInput Input(MaterialResults summary)
        {
            var common = commonKeys.ToDictionary(key => key, _ => (object?)null);
            common["materialId"] = summary.MaterialId;
            common["label"] = summary.MaterialId;
            common["type"] = common["baseMaterial"] = "Fixture";
            common["reinforcement"] = "None";
            return new WebsiteChartMaterialInput(common, summary);
        }
        var inputs = new[] { Input(measured), Input(zero), Input(missing) };
        var payload = generator.BuildPayload(inputs);
        var json = generator.BuildDataJson(inputs);
        if (json.Contains("PRIVATE-SHRINKAGE-NOTES", StringComparison.Ordinal) || json.Contains("RawLengths", StringComparison.Ordinal) ||
            json.Contains("\"79\"", StringComparison.Ordinal) || payload.Shrinkage.Count != 3 ||
            payload.Shrinkage.Count(row => row["value"] is double) != 2 ||
            !Equals(payload.Shrinkage[0]["value"], 1.25) || !Equals(payload.Shrinkage[1]["value"], 0d) ||
            !Equals(payload.Tensile[0]["overallScore"], 50d) || !Equals(payload.Tensile[1]["overallScore"], 100d) ||
            !payload.Tensile.Take(2).All(row => Equals(row["measuredWeightPercent"], 2) && Equals(row["isOverallComparable"], true)) ||
            !Equals(payload.Tensile[2]["measuredWeightPercent"], 0) || payload.Tensile[2]["overallScore"] is not null ||
            !Equals(payload.Tensile[0]["shrinkageReferenceMaximumMm"], 2d) ||
            !Equals(payload.Tensile[0]["shrinkageReferenceMaximumPercent"], 2.5d) ||
            !Equals(payload.Tensile[0]["shrinkageReferencePolicyVersion"], ShrinkageStatistics.RadarPolicyVersion) ||
            payload.Shrinkage[2]["value"] is not null || payload.Tensile[2]["shrinkageScore"] is not null ||
            !new WebsiteHtmlRendererService().VerifyMainWebsitePayload(payload).Passed ||
            !new WebsiteRadarGeneratorService().VerifyRadarPayload(payload).Passed) return false;
        var mismatched = payload with { Shrinkage = [] };
        if (new WebsiteHtmlRendererService().VerifyMainWebsitePayload(mismatched).Passed) return false;
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("shrinkage").GetArrayLength() == 3 &&
            payload.Tensile.Take(2).Average(row => (double)row["shrinkageScore"]!) == 75 &&
            ShrinkageWebsitePresentationService.VerifyContract();
    }
}
