using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Reflection;
using System.Text.Json;

namespace FilamentDbApp;

public partial class MainWindow
{
    private const string TorsionAutomationNotes = "Disposable CRUD torsion fixture; not owner measurements.";

    private void CreateAuthorizedAutomationTorsion(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        if (_torsionMeasurements.ContainsKey(materialId) || _database.LoadTorsionMeasurements().Any(row => row.MaterialID == materialId))
            throw new InvalidOperationException("Torsion CRUD refuses existing measurements for the disposable MaterialID.");
        ApplyAuthorizedTorsionFields(materialId,
            ("Upright1", "1"), ("Upright2", "2"), ("Upright3", "3"), ("Upright4", "4"), ("Upright5", "5"),
            ("Flat1", "10"), ("Flat2", "20"), ("Flat3", "30"), ("Flat4", "40"), ("Flat5", "50"),
            ("MeasuredDateText", new DateTime(2026, 12, 5).ToString("d", System.Globalization.CultureInfo.CurrentCulture)),
            ("TestNotes", TorsionAutomationNotes));
        VerifyAuthorizedTorsionRestartState(materialId, edited: false);
        VerifyAuthorizedTorsionGeometryRoundtrip(materialId);
    }

    private void EditAuthorizedAutomationTorsion(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        VerifyAuthorizedTorsionRestartState(materialId, edited: false);
        ApplyAuthorizedTorsionFields(materialId,
            ("Upright1", "0"), ("Upright2", "0"), ("Upright3", ""), ("Upright4", ""), ("Upright5", ""),
            ("Flat1", "2,5"), ("Flat2", ""), ("Flat3", ""), ("Flat4", ""), ("Flat5", ""));
        VerifyAuthorizedTorsionRestartState(materialId, edited: true);
    }

    private void DeleteAuthorizedAutomationTorsion(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        VerifyAuthorizedTorsionRestartState(materialId, edited: true);
        var before = _database.LoadTorsionMeasurements();
        var fixture = before.Single(row => row.MaterialID == materialId);
        if (fixture.TestNotes != TorsionAutomationNotes)
            throw new InvalidOperationException("Torsion cleanup refuses unexpected fixture ownership.");
        var unrelated = JsonSerializer.Serialize(before.Where(row => row.MaterialID != materialId));
        using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = _database.DatabasePath, ForeignKeys = true }.ToString()))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM NativeTorsionMeasurements WHERE MaterialID=$material AND RecordJson=$expected;";
            command.Parameters.AddWithValue("$material", materialId);
            command.Parameters.AddWithValue("$expected", JsonSerializer.Serialize(fixture));
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Torsion fixture cleanup ownership mismatch.");
        }
        var after = _database.LoadTorsionMeasurements();
        if (after.Any(row => row.MaterialID == materialId) || JsonSerializer.Serialize(after) != unrelated)
            throw new InvalidOperationException("Torsion cleanup failed exact unrelated-measurement recovery.");
        _torsionMeasurements.Remove(materialId);
        RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: true, refreshDetails: false);
        RefreshTorsionMeasurements();
    }

    private void ApplyAuthorizedTorsionFields(string materialId, params (string Property, string Value)[] fields)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        RefreshTorsionMeasurements();
        var view = _torsionView ?? throw new InvalidOperationException("Torsion measurement view missing.");
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var rows = (List<MaterialsPrototypeRow>)typeof(MaterialsRenderingPrototypeView).GetField("_rows", flags)!.GetValue(view)!;
        var columns = (List<MaterialsPrototypeColumn>)typeof(MaterialsRenderingPrototypeView).GetField("_columns", flags)!.GetValue(view)!;
        var row = rows.Single(item => item.Source is TorsionRow torsion && torsion.Material.MaterialID == materialId);
        MaterialsPrototypeChange Change(string property, string value)
        {
            var index = columns.FindIndex(column => column.PropertyName == property);
            if (index < 0 || columns[index].IsReadOnly)
                throw new InvalidOperationException("Requested torsion automation field is not editable.");
            return new MaterialsPrototypeChange(row, columns[index], index, row.Cells[index], value);
        }
        var commit = (Func<IReadOnlyList<MaterialsPrototypeChange>, bool>)typeof(MaterialsRenderingPrototypeView)
            .GetField("_applyChanges", flags)!.GetValue(view)!;
        if (!commit(fields.Select(field => Change(field.Property, field.Value)).ToArray()))
            throw new InvalidOperationException("Torsion grid commit rejected: " + _torsionStatus.Text);
        var persistedBefore = JsonSerializer.Serialize(_database.LoadTorsionMeasurements());
        var canonicalBefore = JsonSerializer.Serialize(_torsionMeasurements.OrderBy(item => item.Key, StringComparer.Ordinal));
        foreach (var invalid in new[] { "-1", "NaN", "Infinity", "abc" })
        {
            if (commit([Change("Upright1", invalid)]) ||
                persistedBefore != JsonSerializer.Serialize(_database.LoadTorsionMeasurements()) ||
                canonicalBefore != JsonSerializer.Serialize(_torsionMeasurements.OrderBy(item => item.Key, StringComparer.Ordinal)))
                throw new InvalidOperationException("Rejected torsion input mutated canonical or persisted values.");
        }
        _torsionStatus.Text = "Saved to SQLite";
        view.SynchronizeFromCanonical("authorized torsion CRUD commit");
    }

    private void VerifyAuthorizedTorsionRestartState(string materialId, bool edited)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var saved = _database.LoadTorsionMeasurements().Single(row => row.MaterialID == materialId);
        if (!_torsionMeasurements.TryGetValue(materialId, out var canonical) || JsonSerializer.Serialize(saved) != JsonSerializer.Serialize(canonical) ||
            saved.TestNotes != TorsionAutomationNotes || saved.MeasuredDate != "2026-12-05" ||
            !saved.UprightSamples.SequenceEqual(edited ? ["0", "0", "", "", ""] : ["1", "2", "3", "4", "5"]) ||
            !saved.FlatSamples.SequenceEqual(edited ? ["2,5", "", "", "", ""] : ["10", "20", "30", "40", "50"]))
            throw new InvalidOperationException("Torsion raw values, orientation, date or notes failed SQLite/restart recovery.");
        var upright = TorsionStatistics.Summarize(saved.UprightSamples);
        var flat = TorsionStatistics.Summarize(saved.FlatSamples);
        var projection = GetTorsionProjection(materialId);
        var profile = _scoringService.BuildProfile(null, GetCanonicalTestSummaryMetrics(materialId));
        RenderTorsionDetails(materialId);
        if (profile.TorsionScore != projection.Score || !projection.HasResults ||
            projection.DiameterMm != _torsionDiameterMm ||
            projection.Flat.MeanNominalShearStressMpa != TorsionShearStressService.Convert(flat.Average, _torsionDiameterMm) ||
            !TorsionDetailSummaryText.Text.Contains("MPa", StringComparison.Ordinal) ||
            !TorsionDetailSummaryText.Text.Contains("N·m", StringComparison.Ordinal) ||
            !TorsionDetailSummaryText.Text.Contains(saved.MeasuredDate, StringComparison.Ordinal))
            throw new InvalidOperationException("Torsion detail/radar consumers failed saved/restart projection parity.");
        bool Near(double? actual, double expected) => actual.HasValue && Math.Abs(actual.Value - expected) < 1e-9;
        if (edited)
        {
            if (upright.SampleCount != 2 || upright.Average != 0 || upright.StandardDeviationSample != 0 || upright.CoefficientOfVariation is not null ||
                flat.SampleCount != 1 || flat.Average != 2.5 || flat.StandardDeviationSample is not null || flat.CoefficientOfVariation is not null)
                throw new InvalidOperationException("Torsion zero, blank and singleton statistics failed after reload.");
        }
        else if (upright.SampleCount != 5 || flat.SampleCount != 5 || upright.Average != 3 || flat.Average != 30 ||
            !Near(upright.StandardDeviationSample, Math.Sqrt(2.5)) || !Near(flat.StandardDeviationSample, Math.Sqrt(250)) ||
            !Near(upright.CoefficientOfVariation, Math.Sqrt(2.5) / 3 * 100) || !Near(flat.CoefficientOfVariation, Math.Sqrt(250) / 30 * 100))
            throw new InvalidOperationException("Torsion per-orientation sample statistics failed after reload.");
    }
}
