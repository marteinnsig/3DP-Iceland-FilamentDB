using FilamentDbApp.Models;
using FilamentDbApp.Services;

namespace FilamentDbApp;

public partial class MainWindow
{
    private void VerifyAuthorizedFlexuralSettings(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        string SavedBusinessState() => System.Text.Json.JsonSerializer.Serialize(_database.LoadNativeSettingsRows()
            .Select(row => new { row.Section, row.Parameter, row.Value, row.Unit, row.UsedBy, row.Notes }));
        var savedBefore = SavedBusinessState();
        var seriesBefore = System.Text.Json.JsonSerializer.Serialize(_database.LoadFlexuralSeries());
        var original = _nativeSettingsRows.Where(row => row.Section == FlexuralSettingsService.Section)
            .ToDictionary(row => row.Parameter, row => row.Value, StringComparer.Ordinal);
        var columns = BuildFastNativeSettingsColumns();
        var rows = BuildFastNativeSettingsRows(columns);
        var index = columns.FindIndex(column => column.PropertyName == nameof(NativeSettingRow.Value));
        MaterialsPrototypeChange Change(string parameter, string value)
        {
            var row = rows.Single(row => row.Source is NativeSettingRow setting && setting.Section == FlexuralSettingsService.Section && setting.Parameter == parameter);
            return new MaterialsPrototypeChange(row, columns[index], index, row.Cells[index], value);
        }
        try
        {
            if (ApplyFastNativeSettingsChanges([Change("D1", "NaN")]) || original.Any(item => _nativeSettingsRows.Single(row => row.Section == FlexuralSettingsService.Section && row.Parameter == item.Key).Value != item.Value))
                throw new InvalidOperationException("Invalid Flexural Settings changed canonical state.");
            var baseline = CurrentFlexuralMethod();
            if (original.Count != 4 || !ApplyFastNativeSettingsChanges([Change("D1", "0,6"), Change("D2", "1.7"),
                Change("Reference D", "6.00"), Change("End D", "21")]) || CurrentFlexuralMethod() != baseline)
                throw new InvalidOperationException("Pending Flexural Settings escaped the explicit Save Settings boundary.");
            SaveCanonicalNativeSettings();
            var sample = NewFlexuralSeries(materialId).Specimens[0];
            if (sample.D1 != 0.6 || sample.D2 != 1.7 || sample.RefD != 6 || sample.StopD != 21 ||
                sample.StopF is not null || sample.PositionAcceptance?.Stop?.State != FlexuralPositionAcceptanceState.Unperformed ||
                CurrentFlexuralMethod().FinalTargetStrainPercent != 3.5 ||
                CurrentFlexuralMethod().ExtendedAnalysisVersion != 1 || CurrentFlexuralMethod().MaxExtendedDisplacementMm != 20 ||
                CurrentFlexuralMethod().EndpointToleranceMm != 0.10 || string.IsNullOrWhiteSpace(CurrentFlexuralMethod().FixtureVersion) ||
                seriesBefore != System.Text.Json.JsonSerializer.Serialize(_database.LoadFlexuralSeries()))
                throw new InvalidOperationException("Saved shared positions failed new-series-only snapshot ownership.");
        }
        finally
        {
            foreach (var row in _nativeSettingsRows.Where(row => row.Section == FlexuralSettingsService.Section)) row.Value = original[row.Parameter];
            SaveCanonicalNativeSettings();
        }
        if (savedBefore != SavedBusinessState())
            throw new InvalidOperationException("Flexural Settings disposable roundtrip did not restore exact saved settings.");
    }

    private static List<NativeSettingRow> GetFlexuralDefaultSettingRows() => FlexuralSettingsService.CreateDefaultRows()
        .Select(row => new NativeSettingRow { Section = row.Section, Parameter = row.Parameter, Value = row.Value,
            Unit = row.Unit, UsedBy = row.UsedBy, Notes = row.Notes }).ToList();

    private void EnsureFlexuralDefaultSettings()
    {
        var added = false;
        var flexural = _nativeSettingsRows.Where(row => string.Equals(row.Section.Trim(), FlexuralSettingsService.Section,
            StringComparison.OrdinalIgnoreCase)).ToArray();
        // The old End D was the reference default. Preserve its exact saved value under
        // its unambiguous name before introducing the separate final-stop default.
        if (!flexural.Any(row => string.Equals(row.Parameter.Trim(), "Reference D", StringComparison.OrdinalIgnoreCase)))
        {
            var oldReference = flexural.SingleOrDefault(row => string.Equals(row.Parameter.Trim(), "End D", StringComparison.OrdinalIgnoreCase));
            if (oldReference is not null)
            {
                oldReference.Parameter = "Reference D";
                oldReference.UsedBy = "New flexural test series";
                oldReference.Notes = "Nominal reference displacement for new series only; distinct from the final loading point.";
                added = true;
            }
        }
        foreach (var row in GetFlexuralDefaultSettingRows())
        {
            var managed = _nativeSettingsRows.FirstOrDefault(existing => string.Equals(existing.Section.Trim(), row.Section, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing.Parameter.Trim(), row.Parameter, StringComparison.OrdinalIgnoreCase));
            if (managed is not null && managed.Notes is
                "Nominal reference displacement for new series only; distinct from the final nonfracture endpoint." or
                "Nominal nonfracture endpoint for new series only; entering End F accepts this position. Not an equipment safety limit.")
            {
                managed.Notes = row.Notes; added = true;
            }
            if (_nativeSettingsRows.Any(existing => string.Equals(existing.Section.Trim(), row.Section, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(existing.Parameter.Trim(), row.Parameter, StringComparison.OrdinalIgnoreCase))) continue;
            _nativeSettingsRows.Add(new NativeSettingRow { Section = row.Section, Parameter = row.Parameter, Value = row.Value,
                Unit = row.Unit, UsedBy = row.UsedBy, Notes = row.Notes });
            added = true;
        }
        if (added) SaveCanonicalNativeSettings();
    }

    // Read the saved canonical settings, never the Settings Manager's pending edits.
    private FlexuralMethod CurrentFlexuralMethod() => FlexuralSettingsService.CreateMethod(_database.LoadNativeSettingsRows());

    private bool TryValidateFlexuralSettings(out string error) => FlexuralSettingsService.TryCreateMethod(
        _nativeSettingsRows.Select(row => new NativeSettingRecord { Section = row.Section, Parameter = row.Parameter,
            Value = row.Value, Unit = row.Unit, UsedBy = row.UsedBy, Notes = row.Notes }), out _, out error);

    private bool TryValidateFlexuralSettings(IReadOnlyList<MaterialsPrototypeChange> changes, out string error)
    {
        var proposed = _nativeSettingsRows.Select(row =>
        {
            string Value(string property, string current) => changes.LastOrDefault(change => ReferenceEquals(change.Row.Source, row) && change.Column.PropertyName == property)?.NewValue ?? current;
            return new NativeSettingRecord { Section = Value(nameof(NativeSettingRow.Section), row.Section),
                Parameter = Value(nameof(NativeSettingRow.Parameter), row.Parameter), Value = Value(nameof(NativeSettingRow.Value), row.Value),
                Unit = Value(nameof(NativeSettingRow.Unit), row.Unit), UsedBy = row.UsedBy, Notes = row.Notes };
        });
        return FlexuralSettingsService.TryCreateMethod(proposed, out _, out error);
    }
}
