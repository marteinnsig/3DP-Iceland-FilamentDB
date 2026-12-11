using FilamentDbApp.Models;
using System.Globalization;

namespace FilamentDbApp.Services.Calculations;

public sealed record ShrinkageResults(int SampleCount, double? MeanLengthMm, double? MeanShrinkagePercent,
    double? StandardDeviationSample, double? CvPercent, int? Confidence, double? Score,
    IReadOnlyList<string> RawLengths, string TestNotes, string MeasuredDate)
{
    public bool HasResults => SampleCount > 0;
    public double? SampleStdDevPercent => StandardDeviationSample;
    public IReadOnlyList<string> RawSamples => RawLengths;
    public StatisticsResult Statistics => new(SampleCount, MeanShrinkagePercent, StandardDeviationSample, CvPercent, Confidence);
}

public static class ShrinkageStatistics
{
    public const double ModelLengthMm = 80;
    public const double RadarMaximumShrinkageMm = 2;
    public const double RadarMaximumShrinkagePercent = RadarMaximumShrinkageMm / ModelLengthMm * 100;
    public const string RadarPolicyVersion = "shrinkage-80mm-fixed2mm-v2";
    public static double? ScoreFromPercent(double? percent) => percent is double value && double.IsFinite(value)
        ? Math.Clamp(100 - value * (100 / RadarMaximumShrinkagePercent), 0, 100) : null;
    public static ShrinkageResults Build(ShrinkageMeasurementRecord? record) => Summarize(record);
    public static bool TryParse(string? raw, out double value) =>
        double.TryParse(raw?.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
        && double.IsFinite(value) && value > 0;

    public static ShrinkageResults Summarize(ShrinkageMeasurementRecord? record)
    {
        var raw = record?.Lengths ?? ["", "", "", "", ""];
        var lengths = raw.Select(value => TryParse(value, out var length) ? (double?)length : null).ToArray();
        var samples = lengths.Select(length => length is null ? null : (ModelLengthMm - length) / ModelLengthMm * 100).ToArray();
        var statistics = new StatisticsService();
        var count = statistics.CountNumeric(samples);
        var mean = statistics.Average(samples);
        var sd = statistics.StandardDeviationSample(samples);
        var cv = mean is null or 0 || sd is null ? null : sd / Math.Abs(mean.Value) * 100;
        return new ShrinkageResults(count, statistics.Average(lengths), mean, sd, cv,
            statistics.ConfidenceFromSampleCount(count), ScoreFromPercent(mean),
            raw.ToArray(), record?.TestNotes ?? "", record?.MeasuredDate ?? "");
    }

    public static bool Verify()
    {
        ShrinkageResults Set(params string[] values) => Summarize(new ShrinkageMeasurementRecord { Lengths = values });
        var a = Set("79", "79", "79", "79", "79");
        var zero = Set("80", "80", "80", "80", "80");
        var varied = Set("76", "77", "78", "79", "80");
        var expansion = Set("81", "81", "81", "81", "81");
        return RadarMaximumShrinkagePercent == 2.5 && ScoreFromPercent(1.25) == 50 &&
            ScoreFromPercent(2.5) == 0 && ScoreFromPercent(5) == 0 && ScoreFromPercent(null) is null && ScoreFromPercent(double.NaN) is null &&
            a.SampleCount == 5 && a.MeanShrinkagePercent == 1.25 && a.Score == 50 && a.StandardDeviationSample == 0 && a.CvPercent == 0 && a.Confidence == 5 &&
            zero.Score == 100 && zero.MeanShrinkagePercent == 0 && zero.StandardDeviationSample == 0 && zero.CvPercent is null &&
            varied.MeanShrinkagePercent == 2.5 && Math.Abs(varied.StandardDeviationSample!.Value - Math.Sqrt(3.90625)) < 1e-10 &&
            Set("78").Score == 0 && Set("77").Score == 0 && expansion.Score == 100 && expansion.MeanShrinkagePercent == -1.25 &&
            expansion.CvPercent == 0 && Set("79").StandardDeviationSample is null && Summarize(null).Score is null &&
            !TryParse("0", out _) && !TryParse("-1", out _) && !TryParse("NaN", out _) && !TryParse("Infinity", out _) && TryParse("79,5", out _);
    }
}
