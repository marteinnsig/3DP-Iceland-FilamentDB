using System.Globalization;

namespace FilamentDbApp.Services.Calculations;

public static class TorsionStatistics
{
    public static bool TryParse(string raw, out double value) =>
        double.TryParse(raw.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
        && double.IsFinite(value) && value >= 0;

    public static StatisticsResult Summarize(IEnumerable<string> samples)
    {
        var statistics = new StatisticsService();
        var values = samples.Select(raw => TryParse(raw, out var value) ? (double?)value : null).ToArray();
        var mean = statistics.Average(values);
        var sd = statistics.StandardDeviationSample(values);
        var count = statistics.CountNumeric(values);
        return new StatisticsResult(count, mean, sd, statistics.CoefficientOfVariation(sd, mean) * 100,
            statistics.ConfidenceFromSampleCount(count));
    }

    public static bool Verify()
    {
        var set = Summarize(["1", "2", "3", "4", "5"]);
        var empty = Summarize(["", "", "", "", ""]);
        var single = Summarize(["2,5", "", "", "", ""]);
        var zero = Summarize(["0", "0", "", "", ""]);
        return set.SampleCount == 5 && set.Average == 3 &&
            Math.Abs(set.StandardDeviationSample!.Value - Math.Sqrt(2.5)) < 1e-10 &&
            Math.Abs(set.CoefficientOfVariation!.Value - Math.Sqrt(2.5) / 3 * 100) < 1e-10 &&
            set.Confidence == 5 && empty.Average is null && empty.StandardDeviationSample is null &&
            single.Average == 2.5 && single.StandardDeviationSample is null &&
            zero.Average == 0 && zero.StandardDeviationSample == 0 && zero.CoefficientOfVariation is null &&
            !TryParse("NaN", out _) && !TryParse("Infinity", out _) && !TryParse("-1", out _) && !TryParse("12abc", out _);
    }
}
