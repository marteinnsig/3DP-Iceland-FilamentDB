namespace FilamentDbApp.Services.Calculations;

public sealed record MaterialResults(
    string MaterialId,
    TensileResults? Tensile,
    ImpactResults? Impact,
    StiffnessResults? Stiffness,
    DateTime CalculatedAtUtc)
{
    public const int RequiredModuleCount = 8;
    public PendulumMethodResults? Izod { get; init; }
    public PendulumMethodResults? Charpy { get; init; }
    public TorsionMaterialResults? Torsion { get; init; }
    public ShrinkageResults? Shrinkage { get; init; }
    public bool HasShrinkageResults => Shrinkage?.HasResults == true;
    public bool HasTorsionResults => Torsion?.HasResults == true;
    public bool HasFlexuralResults { get; init; }
    // Only the latest non-development series can supply the modulus. Other
    // valid flexural measurements still count as tested without this value.
    public double? FlexuralModulusMpa { get; init; }
    public double? HeatTemperatureC { get; init; }
    public bool HasTensileResults => HasMeasurementSet(Tensile?.Upright) || HasMeasurementSet(Tensile?.Flat);
    public bool HasImpactResults => HasMeasurementSet(Impact?.Upright) || HasMeasurementSet(Impact?.Flat);
    public bool HasStiffnessResults => Stiffness?.ModulusMpa.HasValue == true || Stiffness?.DeflectionMm.HasValue == true;
    public bool HasIzodResults => Izod?.HasResults == true;
    public bool HasCharpyResults => Charpy?.HasResults == true;
    public bool HasHeatResults => HeatTemperatureC is double heat && double.IsFinite(heat);
    public int RequiredResultModuleCount => CountRequiredModules(HasTensileResults, HasStiffnessResults,
        HasHeatResults, HasIzodResults, HasCharpyResults, HasTorsionResults, HasFlexuralResults, HasShrinkageResults);
    // Available evidence still includes historical Impact, independently of the eight required tests.
    public int ResultModuleCount => RequiredResultModuleCount + (HasImpactResults ? 1 : 0);
    public bool IsFlexibleMaterial { get; init; }
    public bool HasFlexibleResults { get; init; }
    public bool HasShoreResults { get; init; }
    public bool HasCompressionResults { get; init; }
    public bool HasAnyResults => ResultModuleCount > 0 || HasFlexibleResults || HasShoreResults || HasCompressionResults;
    public string TestedStatus => BuildTestedStatus(RequiredResultModuleCount, IsFlexibleMaterial, HasShoreResults, HasCompressionResults, HasShrinkageResults);
    public bool IsCompleteEngineeringSummary => TestedStatus == "Fully tested";

    public static string BuildTestedStatus(int rigidTestCount, bool isFlexible, bool hasShore, bool hasCompression, bool hasShrinkage = false)
    {
        var count = isFlexible ? (hasShore ? 1 : 0) + (hasCompression ? 1 : 0) + (hasShrinkage ? 1 : 0) : rigidTestCount;
        return count == (isFlexible ? 3 : RequiredModuleCount) ? "Fully tested" : count == 0 ? "Not tested" : "Partially tested";
    }

    public static int CountRequiredModules(bool tensile, bool stiffness, bool heat, bool izod, bool charpy, bool torsion, bool flexural, bool shrinkage = false) =>
        (tensile ? 1 : 0) + (stiffness ? 1 : 0) + (heat ? 1 : 0) + (izod ? 1 : 0) +
        (charpy ? 1 : 0) + (torsion ? 1 : 0) + (flexural ? 1 : 0) + (shrinkage ? 1 : 0);

    public double? BestTensileMpa => MaxNullable(Tensile?.Upright.Average, Tensile?.Flat.Average);
    public double? BestImpactKjM2 => MaxNullable(Impact?.Upright.Average, Impact?.Flat.Average);
    public double? StiffnessMpa => Stiffness?.ModulusMpa;

    public string SummaryStatus => IsCompleteEngineeringSummary
        ? "Complete"
        : HasAnyResults
            ? "Partial"
            : "No native results";

    private static bool HasMeasurementSet(MeasurementSetResult? result) => result?.SampleCount > 0;

    private static double? MaxNullable(double? first, double? second)
    {
        if (first.HasValue && second.HasValue) return Math.Max(first.Value, second.Value);
        return first ?? second;
    }
}
