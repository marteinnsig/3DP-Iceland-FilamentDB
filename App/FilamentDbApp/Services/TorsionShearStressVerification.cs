using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp.Services;

public static class TorsionShearStressVerification
{
    public static bool Verify()
    {
        bool Near(double? actual, double expected) => actual.HasValue && Math.Abs(actual.Value - expected) < 1e-9;
        var raw = new TorsionMeasurementRecord { FlatSamples = ["1", "2", "3", "", ""], UprightSamples = ["0", "", "", "", ""] };
        var six = TorsionProjectionService.Build(raw, 6);
        var twelve = TorsionProjectionService.Build(raw, 12);
        if (!Near(TorsionShearStressService.Convert(1.5, 6), 35.3677651315323) ||
            !Near(six.Flat.MeanNominalShearStressMpa, 47.1570201753764) ||
            !Near(six.Flat.SampleStdDevMpa, 23.5785100876882) ||
            !Near(twelve.Flat.MeanNominalShearStressMpa, six.Flat.MeanNominalShearStressMpa!.Value / 8) ||
            twelve.Score != six.Score || twelve.Flat.CvPercent != six.Flat.CvPercent ||
            six.Upright.MeanNominalShearStressMpa != 0 || six.Upright.SampleStdDevMpa is not null ||
            TorsionProjectionService.Build(null).Flat.MeanNominalShearStressMpa is not null || raw.FlatSamples[0] != "1") return false;
        var row = TorsionGeometrySettingsService.DefaultRow();
        if (TorsionGeometrySettingsService.Read([]) != 6 || TorsionGeometrySettingsService.Read([row]) != 6) return false;
        row.Value = "8,0";
        if (TorsionGeometrySettingsService.Read([row]) != 8) return false;
        foreach (var invalid in new[] { "0", "-1", "NaN", "Infinity", "1e-300", "1e300", "", "six" })
        {
            row.Value = invalid;
            if (TorsionGeometrySettingsService.TryRead([row], out _, out _)) return false;
        }
        row.Value = "6";
        if (TorsionGeometrySettingsService.TryRead([row, row], out _, out _)) return false;
        row.Unit = "m";
        return !TorsionGeometrySettingsService.TryRead([row], out _, out _) &&
            Reporting.PublicReportSourceFingerprintService.VerifyTorsionGeometryFreshness();
    }
}
