using FilamentDbApp.Models;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp;

public partial class MainWindow
{
    private double _torsionDiameterMm = TorsionShearStressService.DefaultDiameterMm;

    private void EnsureTorsionGeometrySettings()
    {
        if (!_nativeSettingsRows.Any(row => string.Equals(row.Section.Trim(), TorsionGeometrySettingsService.Section, StringComparison.OrdinalIgnoreCase)))
        {
            var row = TorsionGeometrySettingsService.DefaultRow();
            _nativeSettingsRows.Add(new NativeSettingRow { Section = row.Section, Parameter = row.Parameter,
                Value = row.Value, Unit = row.Unit, UsedBy = row.UsedBy, Notes = row.Notes });
            SaveCanonicalNativeSettings();
        }
        _torsionDiameterMm = TorsionGeometrySettingsService.Read(_database.LoadNativeSettingsRows());
    }

    private bool TryValidateTorsionGeometry(IReadOnlyList<MaterialsPrototypeChange>? changes, out string error) =>
        TorsionGeometrySettingsService.TryRead(_nativeSettingsRows.Select(row =>
        {
            string Value(string property, string current) => changes?.LastOrDefault(change => ReferenceEquals(change.Row.Source, row) && change.Column.PropertyName == property)?.NewValue ?? current;
            return new NativeSettingRecord { Section = Value(nameof(NativeSettingRow.Section), row.Section),
                Parameter = Value(nameof(NativeSettingRow.Parameter), row.Parameter), Value = Value(nameof(NativeSettingRow.Value), row.Value),
                Unit = Value(nameof(NativeSettingRow.Unit), row.Unit) };
        }), out _, out error);

    private void RefreshSavedTorsionGeometry()
    {
        var next = TorsionGeometrySettingsService.Read(_database.LoadNativeSettingsRows());
        if (_torsionDiameterMm == next) return;
        _torsionDiameterMm = next;
        RefreshTorsionMeasurements();
        QueueTorsionConsumerRefresh();
    }

    private void VerifyAuthorizedTorsionGeometryRoundtrip(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var setting = _nativeSettingsRows.Single(row => row.Section == TorsionGeometrySettingsService.Section && row.Parameter == TorsionGeometrySettingsService.Parameter);
        var original = setting.Value;
        string SavedSettings() => System.Text.Json.JsonSerializer.Serialize(_database.LoadNativeSettingsRows().Select(row =>
            new { row.Section, row.Parameter, row.Value, row.Unit, row.UsedBy, row.Notes }));
        var baseline = SavedSettings();
        var raw = System.Text.Json.JsonSerializer.Serialize(_database.LoadTorsionMeasurements());
        var diameter = _torsionDiameterMm;
        var score = GetTorsionProjection(materialId).Score;
        var columns = BuildFastNativeSettingsColumns();
        var row = BuildFastNativeSettingsRows(columns).Single(row => ReferenceEquals(row.Source, setting));
        var index = columns.FindIndex(column => column.PropertyName == nameof(NativeSettingRow.Value));
        MaterialsPrototypeChange Change(string value) => new(row, columns[index], index, setting.Value, value);
        try
        {
            if (ApplyFastNativeSettingsChanges([Change("0")]) || setting.Value != original)
                throw new InvalidOperationException("Invalid Torsion geometry changed Settings.");
            if (!ApplyFastNativeSettingsChanges([Change("8,0")]) || _torsionDiameterMm != diameter ||
                TorsionGeometrySettingsService.Read(_database.LoadNativeSettingsRows()) != diameter)
                throw new InvalidOperationException("Pending Torsion geometry escaped Save Settings.");
            SaveCanonicalNativeSettings();
            var updated = GetTorsionProjection(materialId);
            if (updated.DiameterMm != 8 || TorsionGeometrySettingsService.Read(_database.LoadNativeSettingsRows()) != 8 ||
                updated.Score != score || updated.Flat.MeanNominalShearStressMpa != TorsionShearStressService.Convert(updated.Flat.MeanTorqueNm, 8) ||
                raw != System.Text.Json.JsonSerializer.Serialize(_database.LoadTorsionMeasurements()))
                throw new InvalidOperationException("Saved Torsion geometry failed derived-only parity.");
        }
        finally { setting.Value = original; SaveCanonicalNativeSettings(); }
        if (_torsionDiameterMm != diameter || baseline != SavedSettings())
            throw new InvalidOperationException("Torsion settings did not recover exact baseline.");
    }
}
