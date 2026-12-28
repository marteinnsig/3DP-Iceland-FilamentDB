using FilamentDbApp.Services.Calculations;
using System.Text.Json;
using FilamentDbApp.Services.Reporting;
using FilamentDbApp.Models;
using System.Text.Json.Serialization;

namespace FilamentDbApp.Services.Website;

public sealed class WebsiteChartGeneratorService
{
    public string BuildDataJson(IEnumerable<WebsiteChartMaterialInput> materials)
    {
        var payload = BuildPayload(materials);
        var options = new JsonSerializerOptions
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.Never,
            WriteIndented = false
        };
        return JsonSerializer.Serialize(payload, options);
    }

    public WebsiteChartPayload BuildPayload(IEnumerable<WebsiteChartMaterialInput> materials)
    {
        var source = materials.ToList();
        var izodRows = new List<Dictionary<string, object?>>();
        var charpyRows = new List<Dictionary<string, object?>>();
        var tensileRows = new List<Dictionary<string, object?>>();
        var impactRows = new List<Dictionary<string, object?>>();
        var stiffnessRows = new List<Dictionary<string, object?>>();
        var thermalRows = new List<Dictionary<string, object?>>();
        var torsionRows = new List<Dictionary<string, object?>>();
        var shrinkageRows = new List<Dictionary<string, object?>>();

        foreach (var material in source)
        {
            var common = new Dictionary<string, object?>(material.CommonFields);
            var summary = material.Summary;
            common["testedStatus"] = summary.TestedStatus;
            common["isFullyTested"] = summary.IsCompleteEngineeringSummary;
            var profile = new EngineeringScoringService().BuildProfile(summary with
            {
                FlexuralModulusMpa = FlexuralWebsiteExportService.PublishedModulus(material.Flexural)
            }, FiniteCommonNumber(common, "thermalResultTemperatureC"));
            common["izodMeanKjM2"] = summary.Izod?.MeanKjM2;
            common["charpyMeanKjM2"] = summary.Charpy?.MeanKjM2;
            common["izodScore"] = profile.IzodScore;
            common["charpyScore"] = profile.CharpyScore;
            common["tensileScore"] = profile.TensileScore;
            common["impactScore"] = profile.ImpactScore;
            common["legacyImpactRadarPercent"] = profile.LegacyImpactRadarPercent;
            common["legacyImpactRadarSource"] = profile.LegacyImpactRadarSource;
            common["impactFamilyScore"] = profile.ImpactFamilyScore;
            common["flexuralModulusScore"] = profile.FlexuralModulusScore;
            common["stiffnessScore"] = profile.StiffnessScore;
            common["consistencyScore"] = profile.ConsistencyScore;
            common["layerAdhesionScore"] = profile.LayerAdhesionScore;
            common["overallScore"] = profile.OverallScore;
            common["measuredWeightPercent"] = profile.MeasuredWeightPercent;
            common["scoreCoverage"] = profile.CoverageSummary;
            common["isOverallComparable"] = profile.IsOverallComparable;
            common["scorePolicyVersion"] = profile.ScorePolicyVersion;
            common["torsionScore"] = summary.Torsion?.Score;
            common["shrinkageScore"] = summary.Shrinkage?.Score;
            common["shrinkageReferenceMaximumMm"] = ShrinkageStatistics.RadarMaximumShrinkageMm;
            common["shrinkageReferenceMaximumPercent"] = ShrinkageStatistics.RadarMaximumShrinkagePercent;
            common["shrinkageReferencePolicyVersion"] = ShrinkageStatistics.RadarPolicyVersion;
            common["shrinkageMeanPercent"] = summary.Shrinkage?.MeanShrinkagePercent;
            common["torsionMeanNm"] = summary.Torsion?.MeanTorqueNm;
            common["torsionNominalShearMpa"] = summary.Torsion?.MeanNominalShearStressMpa;
            common["torsionDiameterMm"] = summary.Torsion?.DiameterMm;
            common["torsionReferenceMaximumNm"] = TorsionProjectionService.ReferenceMaximumNm;
            common["torsionReferencePolicyVersion"] = TorsionProjectionService.ReferencePolicyVersion;
            common["flexural"] = material.Flexural;
            izodRows.Add(BuildPendulumRow(common, summary.Izod, profile.IzodScore, material.PendulumResults, "Izod"));
            charpyRows.Add(BuildPendulumRow(common, summary.Charpy, profile.CharpyScore, material.PendulumResults, "Charpy"));
            torsionRows.Add(BuildTorsionRow(common, summary.Torsion, material.PublishTorsionRawDetails));
            shrinkageRows.Add(BuildShrinkageRow(common, summary.Shrinkage));

            tensileRows.Add(new Dictionary<string, object?>(common)
            {
                // Filament Selector compares one orientation at a time. Overall uses their mean.
                ["tensileReferenceMpa"] = EngineeringScoringService.TensileReferenceMpa,
                ["upright"] = NumberValue(summary.Tensile?.Upright.Average),
                ["flat"] = NumberValue(summary.Tensile?.Flat.Average),
                ["uprightErr"] = NumberValue(summary.Tensile?.Upright.StandardDeviation),
                ["flatErr"] = NumberValue(summary.Tensile?.Flat.StandardDeviation),
                ["uprightCv"] = NumberValue(summary.Tensile?.Upright.CoefficientOfVariation),
                ["flatCv"] = NumberValue(summary.Tensile?.Flat.CoefficientOfVariation),
                ["uprightSamples"] = NumberValue(summary.Tensile?.Upright.SampleCount),
                ["flatSamples"] = NumberValue(summary.Tensile?.Flat.SampleCount),
                ["uprightConfidence"] = NumberValue(summary.Tensile?.Upright.Confidence),
                ["flatConfidence"] = NumberValue(summary.Tensile?.Flat.Confidence)
            });

            impactRows.Add(new Dictionary<string, object?>(common)
            {
                ["upright"] = NumberValue(summary.Impact?.Upright.Average),
                ["flat"] = NumberValue(summary.Impact?.Flat.Average),
                ["uprightErr"] = NumberValue(summary.Impact?.Upright.StandardDeviation),
                ["flatErr"] = NumberValue(summary.Impact?.Flat.StandardDeviation),
                ["uprightCv"] = NumberValue(summary.Impact?.Upright.CoefficientOfVariation),
                ["flatCv"] = NumberValue(summary.Impact?.Flat.CoefficientOfVariation),
                ["uprightSamples"] = NumberValue(summary.Impact?.Upright.SampleCount),
                ["flatSamples"] = NumberValue(summary.Impact?.Flat.SampleCount),
                ["uprightConfidence"] = NumberValue(summary.Impact?.Upright.Confidence),
                ["flatConfidence"] = NumberValue(summary.Impact?.Flat.Confidence)
            });

            stiffnessRows.Add(new Dictionary<string, object?>(common)
            {
                ["value"] = NumberValue(summary.Stiffness?.ModulusMpa)
            });

            thermalRows.Add(new Dictionary<string, object?>(common)
            {
                ["value"] = FiniteCommonNumber(common, "thermalResultTemperatureC")
            });
        }

        return new WebsiteChartPayload(tensileRows, impactRows, stiffnessRows, thermalRows) { Izod = izodRows, Charpy = charpyRows, Torsion = torsionRows, Shrinkage = shrinkageRows };
    }

    // Aggregate numerical allowlist only; notes and individual owner readings stay private.
    private static Dictionary<string, object?> BuildShrinkageRow(Dictionary<string, object?> common, ShrinkageResults? result) => new(common)
    {
        ["value"] = NumberValue(result?.MeanShrinkagePercent),
        ["standardDeviation"] = NumberValue(result?.StandardDeviationSample),
        ["cvPercent"] = NumberValue(result?.CvPercent),
        ["samples"] = result?.SampleCount ?? 0,
        ["confidence"] = result?.Confidence,
        ["score"] = result?.Score,
        ["modelLengthMm"] = 80
    };

    // Explicit numerical/date allowlist: source notes, paths and record serialization never enter public DATA.
    private static Dictionary<string, object?> BuildTorsionRow(Dictionary<string, object?> common, TorsionMaterialResults? result, bool publishRawDetails)
    {
        var row = new Dictionary<string, object?>(common)
        {
            ["measuredDate"] = result?.MeasuredDate,
            ["score"] = result?.Score,
            ["referenceMaximumNm"] = TorsionProjectionService.ReferenceMaximumNm,
            ["referencePolicyVersion"] = TorsionProjectionService.ReferencePolicyVersion,
            ["rawDetailsPublished"] = publishRawDetails
            ,["diameterMm"] = result?.DiameterMm
        };
        foreach (var (key, orientation) in new[] { ("upright", result?.Upright), ("flat", result?.Flat) })
        {
            row[key] = NumberValue(orientation?.MeanTorqueNm);
            row[key + "Err"] = NumberValue(orientation?.SampleStdDevNm);
            row[key + "NominalShearMpa"] = NumberValue(orientation?.MeanNominalShearStressMpa);
            row[key + "NominalShearSdMpa"] = NumberValue(orientation?.SampleStdDevMpa);
            row[key + "CvPercent"] = NumberValue(orientation?.CvPercent);
            row[key + "Samples"] = orientation?.SampleCount ?? 0;
            row[key + "Confidence"] = orientation?.Confidence;
            row[key + "Readings"] = publishRawDetails ? orientation?.RawSamples.Select(raw =>
                TorsionStatistics.TryParse(raw, out var number) ? (double?)number : null).ToArray() ?? new double?[5] : null;
        }
        return row;
    }

    private static Dictionary<string, object?> BuildPendulumRow(Dictionary<string, object?> common,
        PendulumMethodResults? result, double? score, IReadOnlyList<PublicPendulumImpactGroup> groups, string method) => new(common)
    {
        ["measurementEvidence"] = PendulumImpactReportService.RenderText(groups.Where(g => g.Method == method + " Impact Strength").ToArray()),
        ["value"] = result?.MeanKjM2,
        ["standardDeviation"] = result?.Statistics.SampleStdDev,
        ["coefficientOfVariation"] = result?.Statistics.CoefficientOfVariation,
        ["samples"] = result?.Statistics.ValidCount ?? 0,
        ["confidence"] = result?.Statistics.Confidence,
        ["measuredDate"] = result?.Date,
        ["score"] = score,
        ["referenceMaximumKjM2"] = result?.ReferenceMaximumKjM2,
        ["referencePolicyVersion"] = result?.ReferencePolicyVersion,
        ["scoreStatus"] = result?.ScoreStatus ?? "Not measured"
    };

    private static double? FiniteCommonNumber(IReadOnlyDictionary<string, object?> fields, string key)
    {
        if (!fields.TryGetValue(key, out var raw) || raw is null) return null;
        var value = raw switch
        {
            double number => number,
            float number => number,
            decimal number => (double)number,
            int number => number,
            long number => number,
            _ => double.NaN
        };
        return double.IsFinite(value) ? value : null;
    }

    private static double? NumberValue(double? value) => value.HasValue && double.IsFinite(value.Value) ? value.Value : null;

    private static double? NumberValue(int? value) => value.HasValue ? value.Value : null;
}

public sealed record WebsiteChartMaterialInput(
    IReadOnlyDictionary<string, object?> CommonFields,
    MaterialResults Summary)
{
    public IReadOnlyList<PublicPendulumImpactGroup> PendulumResults { get; init; } = Array.Empty<PublicPendulumImpactGroup>();
    public bool PublishTorsionRawDetails { get; init; }
    public IReadOnlyDictionary<string, object?>? Flexural { get; init; }
}

public sealed record WebsiteChartPayload(
    [property: JsonPropertyName("tensile")] IReadOnlyList<Dictionary<string, object?>> Tensile,
    [property: JsonPropertyName("impact")] IReadOnlyList<Dictionary<string, object?>> Impact,
    [property: JsonPropertyName("stiffness")] IReadOnlyList<Dictionary<string, object?>> Stiffness,
    [property: JsonPropertyName("thermal")] IReadOnlyList<Dictionary<string, object?>> Thermal)
{
    [JsonPropertyName("izod")] public IReadOnlyList<Dictionary<string, object?>> Izod { get; init; } = Array.Empty<Dictionary<string, object?>>();
    [JsonPropertyName("charpy")] public IReadOnlyList<Dictionary<string, object?>> Charpy { get; init; } = Array.Empty<Dictionary<string, object?>>();
    [JsonPropertyName("torsion")] public IReadOnlyList<Dictionary<string, object?>> Torsion { get; init; } = Array.Empty<Dictionary<string, object?>>();
    [JsonPropertyName("shrinkage")] public IReadOnlyList<Dictionary<string, object?>> Shrinkage { get; init; } = Array.Empty<Dictionary<string, object?>>();
}
