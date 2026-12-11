using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;

namespace FilamentDbApp.Services;

/// <summary>Saved new-series defaults. Existing series retain their immutable method snapshots.</summary>
public static class FlexuralSettingsService
{
    public const double ProvisionalExtendedLimitMm = 20;
    public const double ProvisionalEndpointToleranceMm = 0.10;
    public const string ProvisionalFixtureVersion = "3DPI-FLEX-FIXTURE-PROVISIONAL-1";
    public const string Section = "Flexural";
    public static IReadOnlyList<string> Parameters { get; } = Array.AsReadOnly(new[] { "D1", "D2", "Reference D", "End D" });

    public static IReadOnlyList<NativeSettingRecord> CreateDefaultRows()
    {
        var method = FlexuralMethod.Extended;
        return new[] { ("D1", method.ModulusTargetD1Mm), ("D2", method.ModulusTargetD2Mm), ("Reference D", FlexuralCalculationService.TargetDisplacement(method)), ("End D", 20d) }
            .Select(value => new NativeSettingRecord
            {
                Section = Section, Parameter = value.Item1, Value = value.Item2.ToString("G17", CultureInfo.InvariantCulture), Unit = "mm",
                UsedBy = "New flexural test series",
                Notes = value.Item1 switch { "Reference D" => "Nominal reference displacement for new series only; distinct from the final loading point.",
                    "End D" => "Nominal final loading position for new series only; entering End F accepts this position. Actual overrides remain in Details. Distinct from the provisional method limit; not a hardware safety guarantee.",
                    _ => "Nominal modulus position for new series only; saved series retain their method snapshot." }
            }).ToArray();
    }

    public static bool TryCreateMethod(IEnumerable<NativeSettingRecord> settings, out FlexuralMethod method, out string error)
    {
        method = FlexuralMethod.Extended;
        error = "";
        var rows = settings.Where(row => string.Equals(row.Section.Trim(), Section, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (rows.Any(row => !Parameters.Contains(row.Parameter.Trim(), StringComparer.OrdinalIgnoreCase)))
        { error = "Flexural settings contain an unknown parameter. Use only D1, D2, Reference D and End D."; return false; }
        var values = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var parameter in Parameters)
        {
            var matches = rows.Where(row => string.Equals(row.Parameter.Trim(), parameter, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (matches.Length != 1)
            { error = $"Flexural settings require exactly one {parameter} row."; return false; }
            var text = matches[0].Value.Trim();
            if (!double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) || !double.IsFinite(value))
            { error = $"Flexural {parameter} must be a finite number in mm (decimal point or comma)."; return false; }
            if (!string.Equals(matches[0].Unit.Trim(), "mm", StringComparison.OrdinalIgnoreCase))
            { error = $"Flexural {parameter} must use mm."; return false; }
            values.Add(parameter, value);
        }
        var d1 = values["D1"]; var d2 = values["D2"]; var reference = values["Reference D"]; var end = values["End D"];
        if (!(0 <= d1 && d1 < d2 && d2 < reference && d2 < end))
        { error = "Flexural positions require 0 ≤ D1 < D2, with Reference D and End D both greater than D2 (mm)."; return false; }
        var baseline = FlexuralMethod.Extended;
        if (new[] { reference, end }.Any(position => !double.IsFinite(6 * baseline.DefaultThicknessMm * position / (baseline.SupportSpanMm * baseline.SupportSpanMm) * 100)))
        { error = "Flexural End D is too large for a finite strain calculation."; return false; }
        string Raw(double number) => number.ToString("G17", CultureInfo.InvariantCulture);
        method = baseline with
        {
            MethodID = baseline.MethodID + ":positions:" + Raw(d1) + ":" + Raw(d2) + ":" + Raw(reference) + ":stop:" + Raw(end) + ":post-peak:1:limit:20:tol:0.1",
            ModulusTargetD1Mm = d1, ModulusTargetD2Mm = d2,
            NominalReferenceDisplacementMm = reference == FlexuralCalculationService.TargetDisplacement(baseline) ? null : reference,
            NominalStopDisplacementMm = end,
            ExtendedAnalysisVersion = 1,
            MaxExtendedDisplacementMm = ProvisionalExtendedLimitMm,
            EndpointToleranceMm = ProvisionalEndpointToleranceMm,
            FixtureVersion = ProvisionalFixtureVersion,
            MethodologyText = "Internal ISO 178-inspired manual discrete test, not ISO 178 compliant. Provisional 20 mm fixture support limit and 0.10 mm comparison tolerance; final CNC fixture and repeatability validation pending. Stop earlier for support loss risk, equipment limits or fixture deformation. Nominal beam-theory stress/strain at large displacement; no continuous-curve or toughness claim."
        };
        return true;
    }

    public static FlexuralMethod CreateMethod(IEnumerable<NativeSettingRecord> settings) =>
        TryCreateMethod(settings, out var method, out var error) ? method : throw new InvalidOperationException(error);

    public static FlexuralEquipment CreateEquipment(FlexuralMethod method) => method.ExtendedAnalysisVersion >= 1
        ? new FlexuralEquipment
        {
            EquipmentID = "SAUTER-KERN-TVL:provisional-flexural-fixture:1",
            Version = "provisional-1", FixtureIdentifier = method.FixtureVersion,
            LoadingNoseRadiusMm = 5, SupportRollerRadiusMm = 2
        }
        : new FlexuralEquipment();
}
