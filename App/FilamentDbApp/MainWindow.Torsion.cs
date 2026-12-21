using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using System.Globalization;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace FilamentDbApp;

public partial class MainWindow
{
    private sealed record TorsionRow(NativeMaterialRow Material);
    private readonly Dictionary<string, TorsionMeasurementRecord> _torsionMeasurements = new(StringComparer.Ordinal);
    private readonly Dictionary<string, TorsionRow> _torsionRows = new(StringComparer.Ordinal);
    private MaterialsRenderingPrototypeView? _torsionView;
    private readonly TextBlock _torsionStatus = new() { Margin = new Thickness(4), TextWrapping = TextWrapping.Wrap };
    private bool _switchingTorsionTab;

    private void InitializeTorsionMeasurements()
    {
        foreach (var row in _database.LoadTorsionMeasurements()) _torsionMeasurements[row.MaterialID] = row;
        var root = new DockPanel();
        var description = new TextBlock { Margin = new Thickness(4), TextWrapping = TextWrapping.Wrap,
            Text = "Torsion Measurements — peak torque (N·m) and nominal shear stress (MPa). Five Upright and five Flat printed specimens per material. Valid committed edits save automatically to SQLite. MPa uses the current saved solid diameter in Settings Manager > General Settings > Torsion; default 6 mm. Statistics remain separate for each orientation." };
        DockPanel.SetDock(description, Dock.Top); root.Children.Add(description);
        var reset = new Button { Content = "Reset Columns", HorizontalAlignment = HorizontalAlignment.Right, Padding = new Thickness(10, 4, 10, 4), Margin = new Thickness(4) };
        AutomationProperties.SetAutomationId(reset, "ResetTorsionColumns");
        reset.Click += (_, _) =>
        {
            if (!(_torsionView?.TryCommitActiveEditor() ?? true)) return;
            if (MessageBox.Show(this, "Reset Torsion column widths and order to defaults?", "Reset Torsion Columns", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            _workflowPreferencesService.SetFastGridLayout("Torsion", Array.Empty<Services.WorkflowColumnLayout>());
            _torsionView?.ResetLayout(BuildTorsionColumns());
        };
        DockPanel.SetDock(reset, Dock.Top); root.Children.Add(reset);
        DockPanel.SetDock(_torsionStatus, Dock.Top); root.Children.Add(_torsionStatus);
        var columns = ApplyFastMaterialsLayout(BuildTorsionColumns(), _workflowPreferencesService.GetFastGridLayout("Torsion"));
        _torsionView = new MaterialsRenderingPrototypeView(columns, BuildTorsionRows(columns), ApplyTorsionChanges,
            layout => _workflowPreferencesService.SetFastGridLayout("Torsion", layout), BuildTorsionRows, _ => { },
            directCanonicalEditing: true, reloadAfterApply: false, flexibleNavigation: true,
            cellText: (source, property) => TorsionCellText((TorsionRow)source, property));
        AutomationProperties.SetAutomationId(_torsionView, "TorsionMeasurementsGrid");
        root.Children.Add(_torsionView); TorsionViewHost.Content = root;
        RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: false, refreshDetails: false);
        WorkspaceTabs.SelectionChanged += (_, args) =>
        {
            if (_switchingTorsionTab || !ReferenceEquals(args.Source, WorkspaceTabs)) return;
            if (!_torsionView.TryCommitActiveEditor())
            {
                _switchingTorsionTab = true;
                try { if (args.RemovedItems.Count > 0) WorkspaceTabs.SelectedItem = args.RemovedItems[0]; }
                finally { _switchingTorsionTab = false; }
                return;
            }
            RefreshTorsionMeasurements();
            FlushTorsionConsumerRefresh();
        };
    }

    private static List<MaterialsPrototypeColumn> BuildTorsionColumns()
    {
        var columns = BuildFastMeasurementIdentityColumns();
        foreach (var orientation in new[] { "Upright", "Flat" })
        {
            columns.Add(FastMeasurementColumn("", 30, null, true, FastGridCellKind.Spacer));
            for (var i = 1; i <= 5; i++) columns.Add(FastMeasurementColumn($"{orientation} {i} (N·m)", 115, $"{orientation}{i}", false));
        }
        columns.Add(FastMeasurementColumn("Test Notes", 220, "TestNotes", false));
        columns.Add(FastMeasurementColumn("Measured date", 110, "MeasuredDateText", false));
        foreach (var orientation in new[] { "Upright", "Flat" })
            foreach (var (label, property) in new[] { ("Mean (N·m)", "Mean"), ("Std Dev (N·m)", "StdDev"), ("Nominal shear (MPa)", "ShearMpa"), ("Shear SD (MPa)", "ShearSdMpa"), ("CV %", "Cv"), ("Samples / 5", "Count"), ("Confidence / 10", "Confidence") })
                columns.Add(FastMeasurementColumn($"{label} - {orientation}", 155, orientation + property, true, FastGridCellKind.Computed));
        columns.Add(FastMeasurementColumn("Assumed diameter (mm)", 170, "DiameterMm", true, FastGridCellKind.Computed));
        return AssignStablePrototypeLayoutKeys(columns);
    }

    private List<MaterialsPrototypeRow> BuildTorsionRows(IReadOnlyList<MaterialsPrototypeColumn> columns)
    {
        var visible = GetVisibleNativeMaterialIdsFromCurrentFilters();
        return _nativeMaterialRows.Where(material => visible.Contains(material.MaterialID)).OrderBy(material => material.MaterialID, CanonicalMaterialIdComparer)
            .Select(material =>
            {
                if (!_torsionRows.TryGetValue(material.MaterialID, out var row) || !ReferenceEquals(row.Material, material))
                    _torsionRows[material.MaterialID] = row = new TorsionRow(material);
                var cells = columns.Select(column => TorsionCellText(row, column.PropertyName)).ToArray();
                return new MaterialsPrototypeRow(row, material.MaterialID, cells, cells.ToArray(), () => true);
            }).ToList();
    }

    private string TorsionCellText(TorsionRow row, string? property)
    {
        if (property is null) return "";
        if (property == "DiameterMm") return PendulumNumber(_torsionDiameterMm);
        _torsionMeasurements.TryGetValue(row.Material.MaterialID, out var saved);
        if (property == "TestNotes") return saved?.TestNotes ?? "";
        if (property == "MeasuredDateText") return DateTime.TryParseExact(saved?.MeasuredDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date.ToString("d", CultureInfo.CurrentCulture) : "";
        foreach (var orientation in new[] { "Upright", "Flat" })
        {
            if (!property.StartsWith(orientation, StringComparison.Ordinal)) continue;
            var samples = (orientation == "Upright" ? saved?.UprightSamples : saved?.FlatSamples) ?? new string[5];
            var suffix = property[orientation.Length..];
            if (int.TryParse(suffix, out var index) && index is >= 1 and <= 5) return samples[index - 1] ?? "";
            var summary = TorsionStatistics.Summarize(samples.Select(value => value ?? ""));
            return suffix switch
            {
                "Mean" => PendulumNumber(summary.Average), "StdDev" => PendulumNumber(summary.StandardDeviationSample),
                "ShearMpa" => PendulumNumber(TorsionShearStressService.Convert(summary.Average, _torsionDiameterMm)),
                "ShearSdMpa" => PendulumNumber(TorsionShearStressService.Convert(summary.StandardDeviationSample, _torsionDiameterMm)),
                "Cv" => PendulumNumber(summary.CoefficientOfVariation), "Count" => summary.SampleCount.ToString(),
                "Confidence" => summary.Confidence?.ToString() ?? "", _ => ""
            };
        }
        return PrototypeCellText(row.Material, property);
    }

    private bool ApplyTorsionChanges(IReadOnlyList<MaterialsPrototypeChange> changes)
    {
        var candidates = new Dictionary<string, TorsionMeasurementRecord>(StringComparer.Ordinal);
        foreach (var change in changes)
        {
            if (change.Column.IsReadOnly || change.Row.Source is not TorsionRow row) return false;
            var id = row.Material.MaterialID;
            if (!candidates.TryGetValue(id, out var candidate))
            {
                candidate = _torsionMeasurements.TryGetValue(id, out var saved)
                    ? JsonSerializer.Deserialize<TorsionMeasurementRecord>(JsonSerializer.Serialize(saved))!
                    : new TorsionMeasurementRecord { MaterialID = id };
                candidates.Add(id, candidate);
            }
            var property = change.Column.PropertyName ?? "";
            var raw = change.NewValue.Trim();
            if (property == "TestNotes") candidate.TestNotes = change.NewValue;
            else if (property == "MeasuredDateText")
            {
                if (raw.Length > 0 && !DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out _))
                { _torsionStatus.Text = "Enter a valid measured date or leave it blank. Correct the input or press Escape."; return false; }
                candidate.MeasuredDate = raw.Length == 0 ? "" : DateTime.Parse(raw, CultureInfo.CurrentCulture).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            else
            {
                var upright = property.StartsWith("Upright", StringComparison.Ordinal);
                var prefix = upright ? "Upright" : "Flat";
                if (!property.StartsWith(prefix, StringComparison.Ordinal) || !int.TryParse(property[prefix.Length..], out var index) || index is < 1 or > 5) return false;
                if (raw.Length > 0 && !IsValidTorqueInput(raw))
                { _torsionStatus.Text = "Enter a peak torque from 0 to 10 N·m inclusive, or clear the cell. Correct the input or press Escape."; return false; }
                (upright ? candidate.UprightSamples : candidate.FlatSamples)[index - 1] = raw;
                if (raw.Length > 0 && string.IsNullOrEmpty(candidate.MeasuredDate)) candidate.MeasuredDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
        }
        try
        {
            _database.SaveTorsionMeasurements(candidates.Values.ToArray());
            foreach (var item in candidates) _torsionMeasurements[item.Key] = item.Value;
            RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: true, refreshDetails: false);
            RefreshMeasurementFooterCounts();
            QueueTorsionConsumerRefresh();
            _torsionStatus.Text = "Saved to SQLite. Confidence uses the Tensile sample-count scale (maximum 10); a complete orientation has 5 samples.";
            return true;
        }
        catch (Exception ex) { _torsionStatus.Text = "Save failed; original data retained: " + ex.Message; return false; }
    }

    private void RefreshTorsionMeasurements() => _torsionView?.SynchronizeFromCanonical(
        "material filters", preserveActiveEditor: true, preserveViewport: true);

    private static bool IsValidTorqueInput(string raw) =>
        TorsionStatistics.TryParse(raw, out var torque) && torque <= 10;

    private bool VerifyTorsionInputContract()
    {
        var columns = BuildTorsionColumns();
        return columns.Count == 38 && columns.Select(PrototypeColumnKey).Distinct(StringComparer.Ordinal).Count() == 38 &&
            columns.Count(column => !column.IsReadOnly && column.PropertyName is not ("TestNotes" or "MeasuredDateText")) == 10 &&
            columns.Count(column => column.CellKind == FastGridCellKind.Computed && column.IsReadOnly) == 15 &&
            _torsionView is not null && AutomationProperties.GetAutomationId(_torsionView) == "TorsionMeasurementsGrid" &&
            MaterialsRenderingPrototypeView.RunEditorFocusContractVerification() &&
            MaterialsRenderingPrototypeView.RunFlexibleNavigationContractVerification() && TorsionStatistics.Verify() &&
            IsValidTorqueInput("10") && !IsValidTorqueInput("10,01") &&
            Services.TorsionShearStressVerification.Verify();
    }
}
