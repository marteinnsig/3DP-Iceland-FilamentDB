using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;

namespace FilamentDbApp.Services;

public static class TorsionGeometrySettingsService
{
    public const string Section = "Torsion";
    public const string Parameter = "Specimen diameter";
    public static NativeSettingRecord DefaultRow() => new()
    {
        Section = Section, Parameter = Parameter, Value = "6", Unit = "mm",
        UsedBy = "Current torsion nominal shear stress",
        Notes = "Solid circular section. Save Settings recalculates all current MPa results; raw N·m and radar remain unchanged. Global assumption, not historical per-specimen geometry."
    };

    public static bool TryRead(IEnumerable<NativeSettingRecord> settings, out double diameterMm, out string error)
    {
        diameterMm = TorsionShearStressService.DefaultDiameterMm;
        error = "";
        var rows = settings.Where(r => string.Equals(r.Section.Trim(), Section, StringComparison.OrdinalIgnoreCase)).ToArray();
        if (rows.Length == 0) return true; // Supported databases predating this derived setting.
        if (rows.Length != 1 || !string.Equals(rows[0].Parameter.Trim(), Parameter, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(rows[0].Unit.Trim(), "mm", StringComparison.OrdinalIgnoreCase) ||
            !double.TryParse(rows[0].Value.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out diameterMm))
        { error = "Torsion requires one Specimen diameter row, a positive finite number in mm (decimal point or comma)."; return false; }
        try { _ = TorsionShearStressService.Factor(diameterMm); return true; }
        catch (ArgumentOutOfRangeException) { error = "Torsion specimen diameter must be positive and finite with a finite MPa conversion."; return false; }
    }

    public static double Read(IEnumerable<NativeSettingRecord> settings) => TryRead(settings, out var value, out var error)
        ? value : throw new InvalidOperationException(error);
}
