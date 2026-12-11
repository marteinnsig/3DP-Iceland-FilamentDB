using FilamentDbApp.Models;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;
using System.Windows.Automation;
using System.Globalization;

namespace FilamentDbApp;
public partial class MainWindow
{
    private void AppendShrinkageMetrics(string materialId, List<TestSummaryMetric> metrics)
    {
        var result = BuildShrinkageProjection(materialId);
        if (!result.HasResults) return;
        void Add(string name, double? value, string unit)
        {
            if (value is null) return;
            metrics.Add(new TestSummaryMetric { TestType = "Shrinkage", MetricName = name,
                MetricValue = value.Value.ToString("G17", CultureInfo.InvariantCulture), Unit = unit,
                SourceSheet = "Canonical SQLite", SourceColumn = name });
        }
        Add("Mean shrinkage", result.MeanShrinkagePercent, "%");
        Add("Mean length", result.MeanLengthMm, "mm");
        Add("Std Dev", result.StandardDeviationSample, "%");
        Add("CV", result.CvPercent, "%");
        Add("Samples", result.SampleCount, "");
        Add("Confidence", result.Confidence, "/10");
        Add("Score", result.Score, "/100");
    }
    private string ShrinkageDetailText(string materialId)
    {
        var r = BuildShrinkageProjection(materialId);
        return !r.HasResults ? "Shrinkage: not measured" :
            $"Shrinkage: {PendulumNumber(r.MeanShrinkagePercent)}% | Mean length {PendulumNumber(r.MeanLengthMm)} mm / 80 mm model | Sample SD {PendulumNumber(r.StandardDeviationSample)}% | CV {PendulumNumber(r.CvPercent)}% | Samples {r.SampleCount}/5 | Confidence {r.Confidence}/10 | Radar {FormatScore(r.Score)}" +
            $"\nLengths (mm): {string.Join("; ", r.RawLengths.Select(raw => string.IsNullOrWhiteSpace(raw) ? "—" : raw))} | Date: {r.MeasuredDate}";
    }
    private void RenderShrinkageDetails(string materialId)
    {
        var result = BuildShrinkageProjection(materialId);
        ShrinkageDetailSummaryText.Text = ShrinkageDetailText(materialId);
        DashboardShrinkageMeanText.Text = result.HasResults ? PendulumNumber(result.MeanShrinkagePercent) + " %" : "—";
        DashboardShrinkageStatisticsText.Text = ShrinkageStatisticsLine(result);
        DashboardShrinkageReadingsText.Text = result.HasResults
            ? "Lengths (mm): " + string.Join("; ", result.RawLengths.Select(raw => string.IsNullOrWhiteSpace(raw) ? "—" : raw)) +
                " | Measured date: " + (string.IsNullOrEmpty(result.MeasuredDate) ? "Not recorded" : result.MeasuredDate)
            : "No saved numeric length readings.";
        ChartShrinkageScoreText.Text = FormatScore(result.Score);
        ChartShrinkageSourceText.Text = (result.HasResults ? "Mean shrinkage " + PendulumNumber(result.MeanShrinkagePercent) + "%. " : "Not measured. ") +
            "0 mm shortening = 100 points; 2 mm shortening (2.5%) = 0 points; linear and clamped. Missing measurements remain unavailable. Independent of Overall and Consistency.";
    }

    private static string ShrinkageStatisticsLine(ShrinkageResults result) => !result.HasResults ? "Not measured" :
        $"Sample SD {PendulumNumber(result.StandardDeviationSample)} percentage points | CV {PendulumNumber(result.CvPercent)}% | Samples {result.SampleCount}/5 | Confidence {result.Confidence}/10 (sample-count scale)";
    private MaterialDetailGroup BuildShrinkageMaterialDetailGroup(string materialId) => BuildShrinkageDetailGroup(BuildShrinkageProjection(materialId));

    private static MaterialDetailGroup BuildShrinkageDetailGroup(ShrinkageResults result) => new("Shrinkage — 80 mm model", new List<MaterialDetailField>
    {
        new("Mean shrinkage", result.HasResults ? PendulumNumber(result.MeanShrinkagePercent) + " %" : "Not measured"),
        new("Sample standard deviation", PendulumNumber(result.StandardDeviationSample) + " percentage points"),
        new("CV", PendulumNumber(result.CvPercent) + " %"),
        new("Samples", result.SampleCount + " / 5"),
        new("Confidence", result.Confidence?.ToString() is string confidence ? confidence + " / 10 (sample-count scale)" : "—"),
        new("Mean measured length", PendulumNumber(result.MeanLengthMm) + " mm"),
        new("Raw lengths (mm)", string.Join("; ", result.RawLengths.Select(raw => string.IsNullOrWhiteSpace(raw) ? "—" : raw))),
        new("Measured date", string.IsNullOrEmpty(result.MeasuredDate) ? "Not recorded" : result.MeasuredDate),
        new("Reference model length", "80 mm"),
        new("Radar score", FormatScore(result.Score) + "; 0 mm shortening = 100; 2 mm shortening (2.5%) = 0; linear and clamped"),
        new("Calculation", "(80 − measured length) / 80 × 100%; positive = shrinkage, negative = expansion. CV = sample SD / |mean| × 100%, undefined at zero mean.")
    });

    private bool VerifyShrinkageDetailPresentation()
    {
        var measured = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord { Lengths = ["79", "79", "79", "79", "79"] });
        var zero = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord { Lengths = ["80", "80", "80", "80", "80"] });
        var missing = ShrinkageStatistics.Build(null);
        string Field(ShrinkageResults value, string key) => BuildShrinkageDetailGroup(value).Fields.Single(field => field.Key == key).Value;
        return Field(measured, "Mean shrinkage") == PendulumNumber(1.25) + " %" &&
            Field(measured, "Samples") == "5 / 5" && Field(zero, "Mean shrinkage") == PendulumNumber(0) + " %" &&
            Field(missing, "Mean shrinkage") == "Not measured" && zero.CvPercent is null &&
            ShrinkageStatisticsLine(measured).Contains("5/5", StringComparison.Ordinal) &&
            ShrinkageStatisticsLine(missing) == "Not measured" &&
            AutomationProperties.GetAutomationId(DashboardShrinkageMeanText) == "DashboardShrinkageMeanText" &&
            AutomationProperties.GetAutomationId(DashboardShrinkageStatisticsText) == "DashboardShrinkageStatisticsText" &&
            AutomationProperties.GetAutomationId(ChartShrinkageScoreText) == "ChartShrinkageScoreText" &&
            AutomationProperties.GetAutomationId(ChartShrinkageSourceText) == "ChartShrinkageSourceText";
    }
}
