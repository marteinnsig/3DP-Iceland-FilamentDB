using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp.Services.Reporting;

namespace FilamentDbApp.Services.Website;

public static class PendulumPresentationVerification
{
    public static bool VerifyContract()
    {
        PendulumMethodResults Result(double mean) => new(
            new PendulumImpactSummary(2, 10, 2, 0, 0, 0, mean, 0, 0, mean, mean), 50, "2026-09-21") { ReferencePolicyVersion = "verification-only-50" };
        WebsiteChartMaterialInput Input(string id, PendulumMethodResults? result) => new(
            new Dictionary<string, object?> { ["materialId"] = id },
            new MaterialResults(id, null, null, null, DateTime.UnixEpoch) { Izod = result });
        var payload = new WebsiteChartGeneratorService().BuildPayload(new[]
        {
            Input("LOW", Result(25)), Input("HIGH", Result(50)), Input("MISSING", null), Input("ZERO", Result(0))
        });
        var scopeAndMissing = Equals(payload.Izod[0]["score"], 50d) && Equals(payload.Izod[1]["score"], 100d) &&
            payload.Izod[2]["value"] is null && payload.Izod[2]["score"] is null &&
            Equals(payload.Izod[3]["value"], 0d) && Equals(payload.Izod[3]["score"], 0d) &&
            payload.Charpy.All(x => x["value"] is null && x["score"] is null) &&
            payload.Izod.Where(x => x["value"] is not null).All(x => Equals(x["referenceMaximumKjM2"], 50d));
        var alone = new WebsiteChartGeneratorService().BuildPayload(new[] { Input("LOW", Result(25)) });
        var pending = new WebsiteChartGeneratorService().BuildPayload(new[]
        { Input("PENDING", Result(25) with { ReferencePolicyVersion = "", ReferenceMaximumKjM2 = null }) });
        scopeAndMissing &= Equals(alone.Izod[0]["score"], payload.Izod[0]["score"]) &&
            Equals(payload.Izod[0]["measuredWeightPercent"], 21) &&
            Equals(payload.Izod[2]["measuredWeightPercent"], 0) && payload.Izod[2]["overallScore"] is null &&
            Equals(payload.Izod[2]["isOverallComparable"], false) &&
            // The pending method score is excluded, its measured CV still supports Consistency.
            pending.Izod[0]["score"] is null && Equals(pending.Izod[0]["overallScore"], 88d) &&
            Equals(pending.Izod[0]["measuredWeightPercent"], 14) &&
            Equals(pending.Izod[0]["value"], 25d) && Equals(pending.Izod[0]["isOverallComparable"], true) &&
            pending.Izod[0]["scoreCoverage"] is string && payload.Impact.All(x => x["impactScore"] is null);
        MeasurementSetResult Set(double mean) => new(mean, 1, 0.5, 10, 10, new RatingResult(5, "fixture", "fixture"));
        var historicalInput = Input("LEGACY", Result(25));
        var historical = new WebsiteChartGeneratorService().BuildPayload(new[]
        {
            historicalInput with { Summary = historicalInput.Summary with
            { Impact = new ImpactResults(Set(20), Set(40), 105.411, 0.0000481603, 100, DateTime.UnixEpoch) } }
        });
        scopeAndMissing &= Equals(historical.Izod[0]["legacyImpactRadarPercent"], 30d) &&
            historical.Izod[0]["impactScore"] is null &&
            Equals(historical.Izod[0]["overallScore"], alone.Izod[0]["overallScore"]) &&
            Equals(historical.Izod[0]["consistencyScore"], alone.Izod[0]["consistencyScore"]) &&
            Equals(historical.Izod[0]["isOverallComparable"], alone.Izod[0]["isOverallComparable"]) &&
            Equals(historical.Izod[0]["scoreCoverage"], alone.Izod[0]["scoreCoverage"]);
        var model = new PublicMaterialEngineeringReportModel
        {
            MaterialId = "PENDULUM-PUBLIC-PROBE", IzodScore = "50/100", CharpyScore = "n/a",
            LegacyImpactRadarPercent = 30,
            VerifiedMeasurements = new PublicVerifiedMeasurementsModel
            {
                Izod = new PublicMeasurementSetModel { Average = 25, SampleCount = 2, StandardDeviation = 0, Confidence = 2 }
            }
        };
        var service = new PublicReportPublishingService();
        var publication = service.Build(model, DateTime.UnixEpoch, "verification", "verification");
        var scores = new EngineeringScoringService();
        var baseline = new MaterialResults("SCORE", null, null, null, DateTime.UnixEpoch);
        var independent = scores.BuildProfile(baseline with { Izod = Result(150) with { ReferenceMaximumKjM2 = 150 } });
        var metricProfile = scores.BuildProfile(null, new[]
        {
            new TestSummaryMetric { TestType = "Izod", MetricName = "Score", MetricValue = "25", SourceSheet = "Izod", SourceColumn = "Score" },
            new TestSummaryMetric { TestType = "Charpy", MetricName = "Score", MetricValue = "NaN", SourceSheet = "Charpy", SourceColumn = "Score" }
        });
        return scopeAndMissing && independent.IzodScore == 100 && independent.CharpyScore is null &&
            independent.OverallScore == 92 && independent.MeasuredWeightPercent == 21 &&
            scores.BuildProfile(baseline).OverallScore is null &&
            metricProfile.IzodScore is null && metricProfile.CharpyScore is null &&
            metricProfile.OverallScore is null && VerifyScoringContract() && VerifyTooltipEvidenceContract() &&
            VerifyWebsiteHistory() &&
            service.Verify(model, publication).Passed &&
            publication.Html.Contains(">Izod</text>", StringComparison.Ordinal) &&
            publication.Html.Contains(">Charpy</text>", StringComparison.Ordinal) &&
            publication.Html.Contains(">Legacy Impact %</text>", StringComparison.Ordinal) &&
            publication.Html.Contains("30 % of legacy rig capacity", StringComparison.Ordinal) &&
            !publication.Html.Contains("<polygon class=\"radar-poly-selected\"", StringComparison.Ordinal) &&
            System.Text.RegularExpressions.Regex.Matches(publication.Html, "<circle class=\"radar-poly-selected\"").Count == 2 &&
            publication.Html.Contains("versioned method references", StringComparison.Ordinal) &&
            publication.MetadataJson.Contains("\"CharpyScore\": \"n/a\"", StringComparison.Ordinal);
    }

    private static bool VerifyWebsiteHistory()
    {
        const string history = "<section class=\"card\"><h2>Legacy Impact — historical comparison</h2>" +
            "<div id=\"impactChart\"></div></section>";
        const string colors = "<section class=\"card\"><div id=\"colorCompareChart\"></div></section>";
        const string boundary = "</section><section id=\"portalPagePricing\">";
        const string old = """
            /* 3DP-DIRECT-PENDULUM-v70.0.1 */
            const anchor=$('impactChart')?.closest('section')||$('stiffnessChart')?.closest('section');
            const metrics=[['Legacy Impact %',metricValue(row.legacyImpactRadarPercent)],['Izod',metricValue(row.izodScore)]];
            const tip=`${fmt(m[1])}${m[0]==='Legacy Impact %'?'% of legacy rig capacity':' / 100'}`;
            function canonicalScoreRows(){
            const scoreKeys=['layerAdhesionScore','legacyImpactRadarPercent','torsionScore','shrinkageScore','shrinkageMeanPercent'];
            const source=apply(DATA.tensile||[]);
            return source.every(r=>r.isOverallComparable)?source:[];
            }
            function renderPendulumCharts(){}
            """;
        var updated = PendulumWebsitePresentationService.Apply(history + colors + boundary + old);
        var strict = updated.Replace("const scored=items.filter(r=>r.overall!==null);", "const scored=items.every(r=>r.isOverallComparable);", StringComparison.Ordinal)
            + "Overall requires all eight score families";
        var refreshed = PendulumWebsitePresentationService.Apply(strict);
        return updated.StartsWith(colors + "\n" + history + boundary, StringComparison.Ordinal) &&
            updated.Contains("measuredWeightPercent:scored.length", StringComparison.Ordinal) &&
            !updated.Contains("source.every(", StringComparison.Ordinal) &&
            refreshed == updated + "Overall uses the available scores and their measured weight" &&
            updated.Contains("const anchor=$('stiffnessChart')?.closest('section');", StringComparison.Ordinal) &&
            updated.Contains("['Izod',metricValue(row.izodScore)]", StringComparison.Ordinal) &&
            updated.Contains("['layerAdhesionScore','torsionScore','shrinkageScore','shrinkageMeanPercent']", StringComparison.Ordinal) &&
            !updated.Contains("legacyImpactRadarPercent", StringComparison.Ordinal) &&
            !updated.Contains("Legacy Impact %", StringComparison.Ordinal) &&
            PendulumWebsitePresentationService.Apply(updated) == updated;
    }

    private static bool VerifyTooltipEvidenceContract()
    {
        var runs = new[]
        {
            new PendulumImpactRunRecord { RunId = "i", MaterialID = "A", Method = "Izod", Date = "2026-11-05", InputMode = "DirectStrength", Notes = "PRIVATE-NOTES" },
            new PendulumImpactRunRecord { RunId = "c", MaterialID = "A", Method = "Charpy", InputMode = "DirectStrength" },
            new PendulumImpactRunRecord { RunId = "other", MaterialID = "B", Method = "Izod", InputMode = "DirectStrength" }
        };
        var specimens = new[] { "i", "c", "other" }.Select(id => new PendulumImpactSpecimenRecord
            { RunId = id, StrengthKjM2Raw = id == "c" ? "80" : "40" }).ToArray();
        var summary = new MaterialResults("A", null, null, null, DateTime.UnixEpoch);
        var payload = new WebsiteChartGeneratorService().BuildPayload([
            new WebsiteChartMaterialInput(new Dictionary<string, object?> { ["materialId"] = "A" }, summary)
            { PendulumResults = PendulumImpactReportService.Build("A", runs, specimens) }]);
        var izod = (string)payload.Izod.Single()["measurementEvidence"]!;
        var charpy = (string)payload.Charpy.Single()["measurementEvidence"]!;
        return izod.Contains("Izod Impact Strength · 2026-11-05", StringComparison.Ordinal) &&
            izod.Contains("Mean 40 kJ/m²", StringComparison.Ordinal) &&
            izod.Contains("Samples 1; Confidence 1", StringComparison.Ordinal) &&
            izod.Contains("standard conformity unverified", StringComparison.Ordinal) &&
            !izod.Contains("Charpy", StringComparison.Ordinal) && !izod.Contains("PRIVATE", StringComparison.Ordinal) &&
            charpy.Contains("Mean 80 kJ/m²", StringComparison.Ordinal) && !charpy.Contains("Izod", StringComparison.Ordinal);
    }

    private static bool VerifyScoringContract()
    {
        var scoring = new EngineeringScoringService();
        var empty = new MaterialResults("PENDULUM-SCORING", null, null, null, DateTime.UnixEpoch);
        var method = new PendulumMethodResults(
            new PendulumImpactSummary(10, 10, 10, 0, 0, 0, 25, 0.125, 0.5, 24, 26), 50, "2026-09-21") { ReferencePolicyVersion = "verification-only-50" };
        var measured = empty with { Izod = method };
        var profile = scoring.BuildProfile(measured);
        TestSummaryMetric Metric(string test, string name, string value) => new()
        { TestType = test, MetricName = name, MetricValue = value, SourceSheet = test, SourceColumn = name };
        var metrics = scoring.BuildProfile(null, new[]
        {
            Metric("Izod", "Mean kJ/m²", "25"), Metric("Izod", "Score reference", "50"),
            Metric("Izod", "Score policy", "verification-only-50"), Metric("Izod", "CV", "0.5"), Metric("Izod", "Samples", "10"),
            Metric("Charpy", "Score", "NaN"), Metric("Charpy", "CV", "75"), Metric("Charpy", "Samples", "0")
        });
        var zero = scoring.BuildProfile(empty with { Izod = method with
        { Statistics = method.Statistics with { Mean = 0, CvPercent = null } } });
        var both = scoring.BuildProfile(measured with { Charpy = method with
        { Statistics = method.Statistics with { Mean = 50, CvPercent = 1.5 } } });
        var repeatability = new EngineeringConsistencyService().Analyze(measured);
        return profile.IzodScore == 50 && profile.ConsistencyScore == 99.5 && profile.OverallScore == 83 &&
            profile.MeasuredWeightPercent == 21 && metrics.MeasuredWeightPercent == 21 &&
            metrics.IzodScore == profile.IzodScore && metrics.ConsistencyScore == profile.ConsistencyScore && metrics.OverallScore == profile.OverallScore &&
            zero.IzodScore == 0 && zero.ConsistencyScore is null && zero.OverallScore == 0 &&
            zero.MeasuredWeightPercent == 7 && zero.IsOverallComparable &&
            both.ConsistencyScore == 99 && both.OverallScore == 87 && both.ImpactFamilyScore == 75 &&
            both.MeasuredWeightPercent == 28 &&
            scoring.BuildProfile(measured, 150).OverallScore == profile.OverallScore &&
            repeatability.MeasurementSetCount == 1 && repeatability.AverageCvPercent == 0.5 &&
            repeatability.ConsistencyScore == 99.5;
    }
}
