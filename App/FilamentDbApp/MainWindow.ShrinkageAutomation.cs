using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace FilamentDbApp;

public partial class MainWindow
{
    private const string ShrinkageAutomationNotes = "Disposable CRUD shrinkage fixture; not owner measurements.";

    private void CreateAuthorizedAutomationShrinkage(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        if (_shrinkageMeasurements.ContainsKey(materialId) || _database.LoadShrinkageMeasurements().Any(row => row.MaterialID == materialId))
            throw new InvalidOperationException("Shrinkage CRUD refuses existing measurements for the disposable MaterialID.");
        ApplyAuthorizedShrinkageFields(materialId, ("Length1", "79"), ("Length2", "78"), ("Length3", "80"),
            ("Length4", "79.5"), ("Length5", "79.25"),
            ("MeasuredDateText", new DateTime(2026, 12, 11).ToString("d", CultureInfo.CurrentCulture)),
            ("TestNotes", ShrinkageAutomationNotes));
        VerifyAuthorizedShrinkageRestartState(materialId, edited: false);
    }

    private void EditAuthorizedAutomationShrinkage(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        VerifyAuthorizedShrinkageRestartState(materialId, edited: false);
        ApplyAuthorizedShrinkageFields(materialId, ("Length1", "80"), ("Length2", "80"), ("Length3", "80"),
            ("Length4", "80"), ("Length5", "80"));
        var zero = ShrinkageStatistics.Build(_database.LoadShrinkageMeasurements().Single(row => row.MaterialID == materialId));
        if (zero.SampleCount != 5 || zero.MeanShrinkagePercent != 0 || zero.StandardDeviationSample != 0 ||
            zero.CvPercent is not null || zero.Score != 100 || zero.Confidence != 5)
            throw new InvalidOperationException("Shrinkage measured-zero projection failed after SQLite reload.");
        ApplyAuthorizedShrinkageFields(materialId, ("Length1", "80"), ("Length2", ""), ("Length3", "79"),
            ("Length4", ""), ("Length5", ""));
        VerifyAuthorizedShrinkageRestartState(materialId, edited: true);
    }

    private void DeleteAuthorizedAutomationShrinkage(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        VerifyAuthorizedShrinkageRestartState(materialId, edited: true);
        var before = _database.LoadShrinkageMeasurements();
        var fixture = before.Single(row => row.MaterialID == materialId);
        if (fixture.TestNotes != ShrinkageAutomationNotes)
            throw new InvalidOperationException("Shrinkage cleanup refuses unexpected fixture ownership.");
        var unrelated = JsonSerializer.Serialize(before.Where(row => row.MaterialID != materialId));
        using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = _database.DatabasePath, ForeignKeys = true }.ToString()))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM NativeShrinkageMeasurements WHERE MaterialID=$material AND RecordJson=$expected;";
            command.Parameters.AddWithValue("$material", materialId);
            command.Parameters.AddWithValue("$expected", JsonSerializer.Serialize(fixture));
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Shrinkage fixture cleanup ownership mismatch.");
        }
        var after = _database.LoadShrinkageMeasurements();
        if (after.Any(row => row.MaterialID == materialId) || JsonSerializer.Serialize(after) != unrelated)
            throw new InvalidOperationException("Shrinkage cleanup failed exact unrelated-measurement recovery.");
        _shrinkageMeasurements.Remove(materialId);
        RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: true, refreshDetails: false);
        RefreshShrinkageMeasurements();
        RefreshMeasurementFooterCounts();
    }

    private void ApplyAuthorizedShrinkageFields(string materialId, params (string Property, string Value)[] fields)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        RefreshShrinkageMeasurements();
        var view = _shrinkageView ?? throw new InvalidOperationException("Shrinkage measurement view missing.");
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var rows = (List<MaterialsPrototypeRow>)typeof(MaterialsRenderingPrototypeView).GetField("_rows", flags)!.GetValue(view)!;
        var columns = (List<MaterialsPrototypeColumn>)typeof(MaterialsRenderingPrototypeView).GetField("_columns", flags)!.GetValue(view)!;
        var row = rows.Single(item => item.Source is ShrinkageRow shrinkage && shrinkage.Material.MaterialID == materialId);
        MaterialsPrototypeChange Change(string property, string value)
        {
            var index = columns.FindIndex(column => column.PropertyName == property);
            if (index < 0 || columns[index].IsReadOnly)
                throw new InvalidOperationException("Requested shrinkage automation field is not editable.");
            return new MaterialsPrototypeChange(row, columns[index], index, row.Cells[index], value);
        }
        var commit = (Func<IReadOnlyList<MaterialsPrototypeChange>, bool>)typeof(MaterialsRenderingPrototypeView)
            .GetField("_applyChanges", flags)!.GetValue(view)!;
        if (!commit(fields.Select(field => Change(field.Property, field.Value)).ToArray()))
            throw new InvalidOperationException("Shrinkage grid commit rejected: " + _shrinkageStatus.Text);
        var persistedBefore = JsonSerializer.Serialize(_database.LoadShrinkageMeasurements());
        var canonicalBefore = JsonSerializer.Serialize(_shrinkageMeasurements.OrderBy(item => item.Key, StringComparer.Ordinal));
        foreach (var invalid in new[] { "0", "-1", "NaN", "Infinity", "abc" })
        {
            // A valid first field followed by an invalid field must reject the whole batch.
            if (commit([Change("Length2", "77"), Change("Length1", invalid)]) ||
                persistedBefore != JsonSerializer.Serialize(_database.LoadShrinkageMeasurements()) ||
                canonicalBefore != JsonSerializer.Serialize(_shrinkageMeasurements.OrderBy(item => item.Key, StringComparer.Ordinal)))
                throw new InvalidOperationException("Rejected shrinkage input mutated canonical or persisted values.");
        }
        _shrinkageStatus.Text = "Saved to SQLite";
        view.SynchronizeFromCanonical("authorized shrinkage CRUD commit");
    }

    private void VerifyAuthorizedShrinkageRestartState(string materialId, bool edited)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var saved = _database.LoadShrinkageMeasurements().Single(row => row.MaterialID == materialId);
        if (!_shrinkageMeasurements.TryGetValue(materialId, out var canonical) || JsonSerializer.Serialize(saved) != JsonSerializer.Serialize(canonical) ||
            saved.TestNotes != ShrinkageAutomationNotes || saved.MeasuredDate != "2026-12-11" ||
            !saved.Lengths.SequenceEqual(edited ? ["80", "", "79", "", ""] : ["79", "78", "80", "79.5", "79.25"]))
            throw new InvalidOperationException("Shrinkage raw values, date or notes failed SQLite/restart recovery.");
        var reloaded = ShrinkageStatistics.Build(saved);
        var projection = BuildShrinkageProjection(materialId);
        var profile = _scoringService.BuildProfile(null, GetCanonicalTestSummaryMetrics(materialId));
        RenderShrinkageDetails(materialId);
        if (JsonSerializer.Serialize(reloaded) != JsonSerializer.Serialize(projection) ||
            profile.ShrinkageScore != projection.Score || profile.ShrinkageMeanPercent != projection.MeanShrinkagePercent ||
            DashboardShrinkageMeanText.Text != PendulumNumber(projection.MeanShrinkagePercent) + " %" ||
            DashboardShrinkageStatisticsText.Text != ShrinkageStatisticsLine(projection) ||
            ChartShrinkageScoreText.Text != FormatScore(projection.Score) ||
            BuildShrinkageMaterialDetailGroup(materialId).Fields.Single(field => field.Key == "Mean shrinkage").Value != DashboardShrinkageMeanText.Text ||
            !projection.HasResults || !ShrinkageDetailSummaryText.Text.Contains("80 mm", StringComparison.Ordinal) ||
            !ShrinkageDetailSummaryText.Text.Contains(saved.MeasuredDate, StringComparison.Ordinal))
            throw new InvalidOperationException("Shrinkage detail/radar consumers failed saved/restart projection parity.");
        bool Near(double? actual, double expected) => actual.HasValue && Math.Abs(actual.Value - expected) < 1e-9;
        if (edited)
        {
            if (projection.SampleCount != 2 || !Near(projection.MeanShrinkagePercent, 0.625) ||
                !Near(projection.StandardDeviationSample, Math.Sqrt(0.78125)) ||
                !Near(projection.CvPercent, Math.Sqrt(0.78125) / 0.625 * 100) || projection.Score != 75 || projection.Confidence != 2)
                throw new InvalidOperationException("Shrinkage zero, blank and mixed statistics failed after reload.");
        }
        else if (projection.SampleCount != 5 || !Near(projection.MeanLengthMm, 79.15) ||
            !Near(projection.MeanShrinkagePercent, 1.0625) || !Near(projection.StandardDeviationSample, Math.Sqrt(0.859375)) ||
            !Near(projection.CvPercent, Math.Sqrt(0.859375) / 1.0625 * 100) || projection.Score != 57.5 || projection.Confidence != 5)
            throw new InvalidOperationException("Shrinkage five-sample statistics failed after reload.");
    }
}
