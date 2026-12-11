using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;

namespace FilamentDbApp;

public partial class MainWindow
{
    private sealed record FlexuralComparisonEvidence(FlexuralSeriesSummary? Summary, string Source);

    // Compare follows the same active non-development series as the Flexural entry table.
    // Histories, methods and print orientations are never pooled into one material statistic.
    private FlexuralComparisonEvidence BuildFlexuralComparisonEvidence(string materialId)
    {
        _flexuralActiveSeries.TryGetValue(materialId, out var activeId);
        var series = SelectComparisonFlexuralSeries(_flexuralSeries.Values, materialId, activeId);
        return series is null ? new(null, "Not measured") :
            new(FlexuralSummary(series), $"{series.SeriesID} | {series.Method.MethodCode} v{series.Method.MethodVersion} | {series.PrintOrientation} | planned {series.SpecimenCountPlanned}");
    }

    private static FlexuralTestSeries? SelectComparisonFlexuralSeries(IEnumerable<FlexuralTestSeries> source, string materialId, string? activeId)
    {
        var eligible = source.Where(series => !series.IsDevelopment &&
            string.Equals(series.MaterialID, materialId, StringComparison.OrdinalIgnoreCase)).ToArray();
        return eligible.FirstOrDefault(series => series.SeriesID == activeId) ?? eligible
            .OrderByDescending(series => series.CreatedUtc, StringComparer.Ordinal)
            .ThenByDescending(series => series.SeriesID, StringComparer.Ordinal).FirstOrDefault();
    }

    private static readonly (string Label, string Unit, Func<FlexuralSeriesSummary, FlexuralMetricStatistics> Read)[] ComparisonFlexuralMetrics =
    [
        ("Flexural modulus", "MPa", s => s.Modulus),
        ("Flexural reference stress", "MPa", s => s.ReferenceStress),
        ("Flexural stress at approximately 3.5%", "MPa", s => s.EndpointStress),
        ("Flexural maximum measured stress", "MPa", s => s.MaximumStress),
        ("Flexural extended peak stress", "MPa", s => s.ExtendedPeakStress),
        ("Flexural confirmed strength", "MPa", s => s.ConfirmedStrength),
        ("Flexural stress at break", "MPa", s => s.BreakStress),
        ("Flexural strain at break", "%", s => s.BreakStrain),
        ("Flexural deflection at break", "mm", s => s.BreakDeflection),
        ("Flexural maximum force", "N", s => s.MaxForce),
        ("Flexural deflection at maximum force", "mm", s => s.MaximumDeflection),
        ("Flexural strain at maximum force", "%", s => s.MaximumStrain),
        ("Flexural end stress", "MPa", s => s.StopStress),
        ("Flexural end strain", "%", s => s.StopStrain),
        ("Flexural end deflection", "mm", s => s.StopDeflection)
    ];

    private static void AppendLatestMeasurementComparisonRows(List<ComparisonDisplayRow> rows, IReadOnlyList<ComparisonSnapshot?> snapshots)
    {
        foreach (var upright in new[] { false, true })
        {
            var orientation = upright ? "Upright" : "Flat";
            TorsionOrientationResults? Set(ComparisonSnapshot? snapshot) => upright ? snapshot?.Torsion?.Upright : snapshot?.Torsion?.Flat;
            void Number(string label, Func<TorsionOrientationResults, double?> read, bool rank = false)
            {
                double? Value(ComparisonSnapshot? snapshot) => Set(snapshot) is { } result ? read(result) : null;
                rows.Add(BuildComparisonRow($"Torsion {orientation} {label}", snapshots,
                    snapshot => PendulumNumber(Value(snapshot)), Value, rank: rank, appendDelta: false));
            }
            Number("mean torque (N·m)", set => set.MeanTorqueNm, rank: true);
            Number("sample SD (N·m)", set => set.SampleStdDevNm);
            Number("nominal shear (MPa)", set => set.MeanNominalShearStressMpa, rank: true);
            Number("shear sample SD (MPa)", set => set.SampleStdDevMpa);
            Number("CV (%)", set => set.CvPercent);
            Number("samples / 5", set => set.SampleCount);
            Number("confidence / 10", set => set.Confidence);
        }
        rows.Add(BuildComparisonTextRow("Flexural series / method / print orientation", snapshots, s => s?.FlexuralSource));
        rows.Add(BuildComparisonTextRow("Flexural quality", snapshots, s => s?.Flexural?.QualityStatus));
        foreach (var definition in ComparisonFlexuralMetrics)
        {
            var captured = definition;
            // A per-metric n prevents inventing a common specimen count or pooled SD.
            // Method and orientation are explicit above; no winner is inferred across different fixtures.
            rows.Add(BuildComparisonRow($"{captured.Label} ({captured.Unit})", snapshots,
                snapshot => FlexuralComparisonMetricText(snapshot?.Flexural is { } result ? captured.Read(result) : null, captured.Unit),
                snapshot => snapshot?.Flexural is { } result ? captured.Read(result).Mean : null,
                rank: false, appendDelta: false));
        }
        rows.Add(BuildComparisonRow("Flexural observed fracture rate (%)", snapshots,
            s => PendulumNumber(s?.Flexural?.FractureRatePercent), s => s?.Flexural?.FractureRatePercent, rank: false, appendDelta: false));
        rows.Add(BuildComparisonRow("Flexural confirmed peak rate (%)", snapshots,
            s => PendulumNumber(s?.Flexural?.ConfirmedPeakRatePercent), s => s?.Flexural?.ConfirmedPeakRatePercent, rank: false, appendDelta: false));
        rows.Add(BuildComparisonRow("Flexural reference completion rate (%)", snapshots,
            s => PendulumNumber(s?.Flexural?.ReferencePositionCompletionRatePercent), s => s?.Flexural?.ReferencePositionCompletionRatePercent, rank: false, appendDelta: false));
    }

    private static string FlexuralComparisonMetricText(FlexuralMetricStatistics? metric, string unit) => metric is not { Count: > 0, Mean: not null }
        ? "—" : $"{PendulumNumber(metric.Mean)} {unit} | SD {PendulumNumber(metric.StandardDeviation)} {unit} | CV {PendulumNumber(metric.CvPercent)}% | n={metric.Count}";

    private static ComparisonDisplayRow BuildComparisonTextRow(string label, IReadOnlyList<ComparisonSnapshot?> snapshots,
        Func<ComparisonSnapshot?, string?> display)
    {
        ComparisonCell Cell(int index) => new() { Display = display(snapshots.ElementAtOrDefault(index)) is { Length: > 0 } value ? value : "—" };
        return new ComparisonDisplayRow { Metric = label, A = Cell(0), B = Cell(1), C = Cell(2), D = Cell(3), Best = "—" };
    }

    private static bool VerifyLatestMeasurementComparisonRows()
    {
        var torque = TorsionProjectionService.Build(new TorsionMeasurementRecord { MaterialID = "A", FlatSamples = ["0", "1", "", "", ""] });
        var zero = TorsionProjectionService.Build(new TorsionMeasurementRecord { MaterialID = "B", FlatSamples = ["0", "", "", "", ""] });
        var flexural = new FlexuralSeriesSummary { Modulus = FlexuralStatisticsService.Metric([0, 10]),
            ReferenceStress = FlexuralStatisticsService.Metric([0]), QualityStatus = "In progress" };
        var rows = new List<ComparisonDisplayRow>();
        AppendLatestMeasurementComparisonRows(rows,
        [new() { Label = "A", Torsion = torque, Flexural = flexural, FlexuralSource = "A-series | fixture v1.1 | Flat" },
         new() { Label = "B", Torsion = zero }, null]);
        var mean = rows.Single(row => row.Metric == "Torsion Flat mean torque (N·m)");
        var cv = rows.Single(row => row.Metric == "Torsion Flat CV (%)");
        var modulus = rows.Single(row => row.Metric == "Flexural modulus (MPa)");
        var reference = rows.Single(row => row.Metric == "Flexural reference stress (MPa)");
        var series = new[]
        {
            new FlexuralTestSeries { SeriesID = "Old", MaterialID = "A", CreatedUtc = "2026-01-01" },
            new FlexuralTestSeries { SeriesID = "New", MaterialID = "A", CreatedUtc = "2026-02-01" },
            new FlexuralTestSeries { SeriesID = "Dev", MaterialID = "A", CreatedUtc = "2026-03-01", IsDevelopment = true },
            new FlexuralTestSeries { SeriesID = "Outside", MaterialID = "B", CreatedUtc = "2026-04-01" }
        };
        return rows.Count == 34 && mean.A.Display == PendulumNumber(0.5) && mean.A.IsWinner &&
            mean.B.Display == PendulumNumber(0) && mean.C.Display == "—" && cv.B.Display == "—" &&
            modulus.A.Display.Contains("n=2", StringComparison.Ordinal) && modulus.A.Display.Contains("SD ", StringComparison.Ordinal) &&
            modulus.A.Display.Contains("CV ", StringComparison.Ordinal) && !modulus.A.IsWinner && modulus.B.Display == "—" &&
            reference.A.Display.StartsWith(PendulumNumber(0) + " MPa", StringComparison.Ordinal) && reference.A.Display.Contains("n=1", StringComparison.Ordinal) &&
            SelectComparisonFlexuralSeries(series, "a", "Old")?.SeriesID == "Old" &&
            SelectComparisonFlexuralSeries(series, "A", "Dev")?.SeriesID == "New" &&
            SelectComparisonFlexuralSeries(series, "Missing", null) is null;
    }
}
