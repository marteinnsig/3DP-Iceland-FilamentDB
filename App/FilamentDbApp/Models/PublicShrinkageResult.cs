namespace FilamentDbApp.Models;

/// <summary>Public aggregate allowlist; never contains notes, dates, paths or individual readings.</summary>
public sealed record PublicShrinkageResult(double MeanPercent, double? SampleStandardDeviationPercent,
    double? CvPercent, int Samples, int? Confidence, double RadarScore);
