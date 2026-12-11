using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;

namespace FilamentDbApp.Services;

public static class FlexuralEntryPresentationService
{
    public static string ForceHeader(FlexuralMethod method, string field)
    {
        if (field == "StopF") return method.NominalStopDisplacementMm is double stop
            ? "End F N " + stop.ToString("0.##", CultureInfo.GetCultureInfo("is-IS")) + "mm" : "End F N";
        var position = field switch { "F1" => method.ModulusTargetD1Mm, "F2" => method.ModulusTargetD2Mm,
            "RefF" => FlexuralCalculationService.NominalReferencePosition(method), _ => throw new ArgumentOutOfRangeException(nameof(field)) };
        return "N " + position.ToString("0.##", CultureInfo.GetCultureInfo("is-IS")) + (field == "RefF" ? "" : "mm");
    }

    public static string Mean(FlexuralMetricStatistics metric, string format = "0.00") =>
        metric.Count > 0 ? metric.Mean?.ToString(format, CultureInfo.CurrentCulture) ?? "—" : "—";

    public static string Spread(FlexuralMetricStatistics metric, bool cv)
    {
        if (metric.Count == 0) return "—";
        if (metric.Count < 2) return "Needs 2 samples";
        return (cv ? metric.CvPercent : metric.StandardDeviation)?.ToString(cv ? "0.00" : "0.0", CultureInfo.CurrentCulture)
            ?? (cv ? "Undefined" : "—");
    }

}
