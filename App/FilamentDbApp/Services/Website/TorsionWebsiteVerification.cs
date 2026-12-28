using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Text.Json;

namespace FilamentDbApp.Services.Website;

public static class TorsionWebsiteVerification
{
    public static bool Verify()
    {
        WebsiteChartMaterialInput Input(string id, string upright, string flat) => new(
            new Dictionary<string, object?> { ["materialId"] = id, ["label"] = id, ["baseMaterial"] = "PLA", ["type"] = "PLA", ["reinforcement"] = "", ["thermalResultTemperatureC"] = null, ["thermalScore"] = null, ["thermalMethodVersion"] = "", ["thermalLimitation"] = "" },
            new MaterialResults(id, null, null, null, DateTime.UnixEpoch)
            {
                Torsion = TorsionProjectionService.Build(new TorsionMeasurementRecord
                {
                    MaterialID = id, UprightSamples = [upright, "", "", "", ""], FlatSamples = [flat, "", "", "", ""],
                    MeasuredDate = "2026-12-05", TestNotes = "PRIVATE-NOTES-NEVER-PUBLISH"
                })
            }) { PublishTorsionRawDetails = id == "HALF" };
        var inputs = new[] { Input("ZERO", "0", ""), Input("HALF", "0,5", "1.5"), Input("HIGH", "3", "3"), Input("EMPTY", "", "") };
        var service = new WebsiteChartGeneratorService();
        var payload = service.BuildPayload(inputs);
        var zero = payload.Torsion[0]; var half = payload.Torsion[1]; var high = payload.Torsion[2]; var empty = payload.Torsion[3];
        var json = service.BuildDataJson(inputs);
        var alone = service.BuildPayload([inputs[1]]).Torsion.Single();
        var publicPayloadReady = Equals(zero["upright"], 0d) && zero["flat"] is null && Equals(zero["score"], 0d) &&
            Equals(half["diameterMm"], 6d) && half["flatNominalShearMpa"] is double mpa && Math.Abs(mpa - 35.3677651315323) < 1e-9 &&
            Equals(zero["uprightNominalShearMpa"], 0d) && empty["flatNominalShearMpa"] is null &&
            Equals(half["score"], 50d) && Equals(alone["score"], half["score"]) && Equals(high["score"], 100d) &&
            empty["upright"] is null && empty["flat"] is null && empty["score"] is null &&
            Equals(half["referenceMaximumNm"], 2d) && Equals(half["referencePolicyVersion"], TorsionProjectionService.ReferencePolicyVersion) &&
            Equals(half["measuredDate"], "2026-12-05") && half["uprightReadings"] is double?[] readings && readings.Length == 5 && readings[0] == 0.5 && readings[1] is null &&
            half["uprightErr"] is null && half["uprightCvPercent"] is null &&
            zero["uprightReadings"] is null && Equals(zero["rawDetailsPublished"], false) &&
            !json.Contains("PRIVATE", StringComparison.Ordinal) && !json.Contains("TestNotes", StringComparison.Ordinal) &&
            payload.Tensile.Take(3).All(row => Equals(row["overallScore"], row["torsionScore"]) &&
                Equals(row["measuredWeightPercent"], 14) && Equals(row["isOverallComparable"], true)) &&
            payload.Tensile[3]["overallScore"] is null && Equals(payload.Tensile[3]["measuredWeightPercent"], 0) &&
            new WebsiteRadarGeneratorService().VerifyRadarPayload(payload).Passed;

        const string template = "</head>function renderAll(){renderPendulumCharts();}" +
            "const scoreKeys=['layerAdhesionScore'];" +
            "izodMean:izodMap.get(label)?.value??null," +
            "||r.charpyMean!=null);" +
            "   thermalScore:avg(group.map(x=>x.thermalScore))," +
            "   ['Thermal',metricValue(row.thermalScore)],\n   ['Consistency',metricValue(row.consistencyScore)],\n   ['Layer adhesion',metricValue(row.layerAdhesionScore)]" +
            " attachTips('performanceProfileChart');";
        var transformed = TorsionWebsitePresentationService.Apply(template);
        var combined = ShrinkageWebsitePresentationService.Apply(transformed + " const w=560,h=580,cx=280,cy=315;");
        combined = FlexuralWebsiteIntegrationService.Apply(FlexuralWebsitePresentationService.Apply(combined));
        var reused = ShrinkageWebsitePresentationService.Apply(TorsionWebsitePresentationService.Apply(combined));
        if (!reused.Contains("function renderAll(){renderFlexuralWebsite();renderFlexuralIntegrations();renderShrinkageChart();renderTorsionChart();", StringComparison.Ordinal) ||
            !reused.Contains(FlexuralWebsiteIntegrationService.Marker, StringComparison.Ordinal) ||
            FlexuralWebsitePresentationService.Apply(reused) != reused) return false;
        var rejected = false;
        try { TorsionWebsitePresentationService.Apply(template.Replace("function renderAll(){", "function unknown(){", StringComparison.Ordinal)); }
        catch (InvalidOperationException) { rejected = true; }
        return publicPayloadReady && rejected && TorsionWebsitePresentationService.Apply(transformed) == transformed &&
            TorsionShearStressVerification.Verify() && transformed.Contains("torsionShearChart", StringComparison.Ordinal) &&
            transformed.Contains("NominalShearMpa", StringComparison.Ordinal) &&
            transformed.Contains("['Torsion',metricValue(row.torsionScore)]", StringComparison.Ordinal) &&
            transformed.Contains("no pooled specimen SD, CV or sample count", StringComparison.Ordinal) &&
            transformed.Contains("torsionMeasurementTip", StringComparison.Ordinal);
    }
}
