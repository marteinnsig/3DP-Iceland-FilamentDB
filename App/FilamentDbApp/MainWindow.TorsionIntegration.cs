using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;
using System.Windows.Controls;

namespace FilamentDbApp;

public partial class MainWindow
{
    private bool _torsionConsumersPending;

    private TorsionMaterialResults GetTorsionProjection(string materialId) =>
        TorsionProjectionService.Build(_torsionMeasurements.GetValueOrDefault(materialId), _torsionDiameterMm);

    private void AppendTorsionMetrics(string materialId, List<TestSummaryMetric> metrics)
    {
        var result = GetTorsionProjection(materialId);
        if (!result.HasResults) return;
        void Add(string name, double? value, string unit)
        {
            if (value is null) return;
            metrics.Add(new TestSummaryMetric { TestType = "Torsion", MetricName = name,
                MetricValue = value.Value.ToString("G17", CultureInfo.InvariantCulture), Unit = unit,
                SourceSheet = "Canonical SQLite", SourceColumn = name });
        }
        foreach (var (name, set) in new[] { ("Flat", result.Flat), ("Upright", result.Upright) })
        {
            Add(name + " mean N·m", set.MeanTorqueNm, "N·m");
            Add(name + " Std Dev", set.SampleStdDevNm, "N·m");
            Add(name + " nominal shear stress", set.MeanNominalShearStressMpa, "MPa");
            Add(name + " nominal shear SD", set.SampleStdDevMpa, "MPa");
            Add(name + " CV", set.CvPercent, "%");
            Add(name + " Samples", set.SampleCount, "");
        }
        Add("Mean N·m", result.MeanTorqueNm, "N·m");
        Add("Specimen diameter (global assumption)", result.DiameterMm, "mm");
        Add("Samples", result.Flat.SampleCount + result.Upright.SampleCount, "");
        Add("Score reference", TorsionProjectionService.ReferenceMaximumNm, "N·m");
        metrics.Add(new TestSummaryMetric { TestType = "Torsion", MetricName = "Score policy",
            MetricValue = TorsionProjectionService.ReferencePolicyVersion, Unit = "", SourceSheet = "Versioned scoring policy", SourceColumn = "Score policy" });
    }

    private void RenderTorsionDetails(string materialId)
    {
        if (TorsionDetailSummaryText is null) return;
        var result = GetTorsionProjection(materialId);
        string Set(string name, TorsionOrientationResults set) => set.SampleCount > 0
            ? $"{name}: mean {PendulumNumber(set.MeanTorqueNm)} N·m | SD {PendulumNumber(set.SampleStdDevNm)} N·m | nominal shear {PendulumNumber(set.MeanNominalShearStressMpa)} MPa | shear SD {PendulumNumber(set.SampleStdDevMpa)} MPa | CV {PendulumNumber(set.CvPercent)}% | {set.SampleCount}/5 samples | raw [{string.Join("; ", set.RawSamples.Select(raw => string.IsNullOrWhiteSpace(raw) ? "—" : raw))}]"
            : name + ": not measured";
        TorsionDetailSummaryText.Text = $"Torsion — nominal shear stress assumes solid Ø{PendulumNumber(result.DiameterMm)} mm; current saved global setting, not historical specimen geometry.\n" + "Peak torque — " + Set("Flat", result.Flat) + "\n" + Set("Upright", result.Upright) +
            $"\nMeasured date: {(string.IsNullOrEmpty(result.MeasuredDate) ? "—" : result.MeasuredDate)} | Radar {FormatScore(result.Score)} | Fixed 2 N·m = 100; average available orientation means; capped at 100.";
    }

    private MaterialDetailGroup BuildTorsionMaterialDetailGroup(string materialId)
    {
        var result = GetTorsionProjection(materialId);
        var fields = new List<MaterialDetailField>();
        foreach (var (name, set) in new[] { ("Flat", result.Flat), ("Upright", result.Upright) })
        {
            fields.Add(new MaterialDetailField(name + " peak torque (N·m)", set.HasResults
                ? $"Mean {PendulumNumber(set.MeanTorqueNm)}; sample SD {PendulumNumber(set.SampleStdDevNm)}; CV {PendulumNumber(set.CvPercent)}%; n={set.SampleCount}/5"
                : "Not measured"));
            fields.Add(new MaterialDetailField(name + " nominal shear stress (MPa)", set.HasResults ? $"Mean {PendulumNumber(set.MeanNominalShearStressMpa)}; sample SD {PendulumNumber(set.SampleStdDevMpa)}; CV {PendulumNumber(set.CvPercent)}%; solid Ø{PendulumNumber(result.DiameterMm)} mm (current global assumption)" : "Not measured"));
            fields.Add(new MaterialDetailField(name + " raw samples (N·m)", string.Join("; ", set.RawSamples.Select(raw => string.IsNullOrWhiteSpace(raw) ? "—" : raw))));
        }
        fields.Add(new MaterialDetailField("Measured date", string.IsNullOrEmpty(result.MeasuredDate) ? "—" : result.MeasuredDate));
        fields.Add(new MaterialDetailField("Torsion radar score", FormatScore(result.Score) + "; fixed 2 N·m = 100; " + TorsionProjectionService.ReferencePolicyVersion));
        return new MaterialDetailGroup("Torsion — peak torque", fields);
    }

    private void QueueTorsionConsumerRefresh()
    {
        _torsionConsumersPending = true;
        // Never refresh/rebind the active measurement editor after a save.
        Dispatcher.BeginInvoke(new Action(FlushTorsionConsumerRefresh), System.Windows.Threading.DispatcherPriority.Background);
    }

    private void FlushTorsionConsumerRefresh()
    {
        if (!_torsionConsumersPending || WorkspaceTabs.SelectedItem is TabItem tab && tab.Header?.ToString() == "Torsion Measurements") return;
        _torsionConsumersPending = false;
        RefreshSelectedNativeMaterialDetails();
        QueueNativeMaterialDependentIntelligenceRefresh();
    }

    private bool VerifyTorsionIntegration()
    {
        var radar = BuildIntegratedRadarHtml("Torsion fixture", new RankingRow { Torsion = 50 }, null, null);
        var rings = System.Text.RegularExpressions.Regex.Matches(radar, "<polygon class=\"radar-grid\" points=\"([^\"]+)\"");
        var groups = BuildGroupedAnalyticsRows(new[]
        {
            new AnalyticsMaterialScore { Manufacturer = "Torsion fixture", Profile = new EngineeringScoreProfile { TorsionScore = 0 } },
            new AnalyticsMaterialScore { Manufacturer = "Torsion fixture", Profile = new EngineeringScoreProfile { TorsionScore = 100 } },
            new AnalyticsMaterialScore { Manufacturer = "Torsion fixture", Profile = new EngineeringScoreProfile() }
        }, "manufacturer");
        return rings.Count == 5 && rings.All(ring => ring.Groups[1].Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length == IntegratedRadarAxes.Length) &&
            FormatSummaryMetric(new TestSummaryMetric { TestType = "Torsion", MetricName = "CV", MetricValue = "0.5", Unit = "%", SourceSheet = "Verification", SourceColumn = "CV" }) == 0.5.ToString("0.##", CultureInfo.CurrentCulture) + " %" &&
            TorsionProjectionService.Verify() && IntegratedRadarAxes.Length == 10 && IntegratedRadarAxes[^2] == "Torsion" && IntegratedRadarAxes[^1] == "Shrinkage" &&
            IntegratedRadarValues(new RankingRow { Torsion = 0 })[^2] == 0 &&
            IntegratedRadarValues(new RankingRow())[^2] is null && groups.Single().Torsion == 50 &&
            groups.Single().HasRadarScores && groups.Single().Overall is null && TorsionDetailSummaryText is not null;
    }
}
