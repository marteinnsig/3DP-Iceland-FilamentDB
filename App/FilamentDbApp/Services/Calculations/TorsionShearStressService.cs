namespace FilamentDbApp.Services.Calculations;

/// <summary>Nominal elastic outer-surface stress for a solid circular section, not true failure stress.</summary>
public static class TorsionShearStressService
{
    public const double DefaultDiameterMm = 6;

    public static double Factor(double diameterMm)
    {
        var factor = 16000d / Math.PI / diameterMm / diameterMm / diameterMm;
        if (!double.IsFinite(diameterMm) || diameterMm <= 0 || !double.IsFinite(factor) || factor <= 0)
            throw new ArgumentOutOfRangeException(nameof(diameterMm), "Diameter must be finite and positive with a finite MPa conversion.");
        return factor;
    }

    public static double? Convert(double? torqueNm, double diameterMm)
    {
        var factor = Factor(diameterMm);
        if (torqueNm is not double torque || !double.IsFinite(torque) || torque < 0) return null;
        var result = torque * factor;
        return double.IsFinite(result) ? result : null;
    }
}
