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
    private sealed record ShrinkageRow(NativeMaterialRow Material);
    private readonly Dictionary<string, ShrinkageMeasurementRecord> _shrinkageMeasurements = new(StringComparer.Ordinal);
    private readonly Dictionary<string, ShrinkageRow> _shrinkageRows = new(StringComparer.Ordinal);
    private MaterialsRenderingPrototypeView? _shrinkageView;
    private readonly TextBlock _shrinkageStatus = new() { Margin = new Thickness(4), TextWrapping = TextWrapping.Wrap };
    private bool _switchingShrinkageTab;
    private bool _shrinkageConsumersPending;

    private ShrinkageResults BuildShrinkageProjection(string materialId) => ShrinkageStatistics.Build(_shrinkageMeasurements.GetValueOrDefault(materialId));

    private void InitializeShrinkageMeasurements()
    {
        foreach (var row in _database.LoadShrinkageMeasurements()) _shrinkageMeasurements[row.MaterialID] = row;
        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var heading = new StackPanel { Margin = new Thickness(0, 0, 0, 10) };
        heading.Children.Add(new TextBlock { Text = "Shrinkage Measurements", FontSize = 22, FontWeight = FontWeights.SemiBold,
            Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 23, 42)), Margin = new Thickness(0, 0, 0, 4) });
        root.Children.Add(heading);
        var description = new TextBlock { Margin = new Thickness(4), TextWrapping = TextWrapping.Wrap,
            Text = "Shrinkage Measurements — enter five printed specimen lengths in mm for the fixed 80 mm model. Shrinkage = (80 − length) / 80 × 100%. Lengths above 80 mm represent expansion (negative shrinkage). Valid committed edits save automatically to SQLite. Sample SD and CV describe shrinkage percentages; CV is undefined at zero mean. Confidence uses the Tensile sample-count scale (maximum 10). Radar: 0 mm shortening = 100, 2 mm shortening (2.5%) = 0; clamped to 0–100." };
        description.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(100, 116, 139));
        heading.Children.Add(description);
        var reset = new Button { Content = "Reset Columns", HorizontalAlignment = HorizontalAlignment.Right, Padding = new Thickness(10, 4, 10, 4), Margin = new Thickness(4) };
        AutomationProperties.SetAutomationId(reset, "ResetShrinkageColumns");
        reset.Click += (_, _) =>
        {
            if (!(_shrinkageView?.TryCommitActiveEditor() ?? true)) return;
            if (MessageBox.Show(this, "Reset Shrinkage column widths and order to defaults?", "Reset Shrinkage Columns", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
            _workflowPreferencesService.SetFastGridLayout("Shrinkage", Array.Empty<Services.WorkflowColumnLayout>());
            _shrinkageView?.ResetLayout(BuildShrinkageColumns());
        };
        var summaryBar = new DockPanel();
        DockPanel.SetDock(reset, Dock.Right); summaryBar.Children.Add(reset);
        var summaryBorder = new Border { Margin = new Thickness(0, 0, 0, 10), Padding = new Thickness(8),
            Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(248, 250, 252)),
            BorderBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(226, 232, 240)), BorderThickness = new Thickness(1), Child = summaryBar };
        Grid.SetRow(summaryBorder, 1); root.Children.Add(summaryBorder);
        AutomationProperties.SetAutomationId(_shrinkageStatus, "ShrinkageSaveStatus");
        _shrinkageStatus.VerticalAlignment = VerticalAlignment.Center;
        summaryBar.Children.Add(_shrinkageStatus);
        RefreshShrinkageSummary();
        var columns = ApplyFastMaterialsLayout(BuildShrinkageColumns(), _workflowPreferencesService.GetFastGridLayout("Shrinkage"));
        // Reuse Tensile's FAST editor and the accepted Torsion focus-preserving commit path.
        // This custom surface has no DataGrid BeginningEdit/PreparingCellForEdit/CellEditEnding handlers.
        _shrinkageView = new MaterialsRenderingPrototypeView(columns, BuildShrinkageRows(columns), ApplyShrinkageChanges,
            layout => _workflowPreferencesService.SetFastGridLayout("Shrinkage", layout), BuildShrinkageRows, _ => { },
            directCanonicalEditing: true, reloadAfterApply: false, flexibleNavigation: true,
            cellText: (source, property) => ShrinkageCellText((ShrinkageRow)source, property));
        AutomationProperties.SetAutomationId(_shrinkageView, "ShrinkageMeasurementsGrid");
        _shrinkageView.Margin = new Thickness(8);
        var measurements = new GroupBox { Header = "Native Shrinkage Measurements - editable raw lengths with computed shrinkage outputs", Content = _shrinkageView };
        Grid.SetRow(measurements, 2); root.Children.Add(measurements); ShrinkageViewHost.Content = root;
        RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: false, refreshDetails: false);
        WorkspaceTabs.SelectionChanged += (_, args) =>
        {
            if (_switchingShrinkageTab || !ReferenceEquals(args.Source, WorkspaceTabs)) return;
            if (!_shrinkageView.TryCommitActiveEditor())
            {
                _switchingShrinkageTab = true;
                try { if (args.RemovedItems.Count > 0) WorkspaceTabs.SelectedItem = args.RemovedItems[0]; }
                finally { _switchingShrinkageTab = false; }
                return;
            }
            RefreshShrinkageMeasurements();
            RefreshShrinkageSummary();
            FlushShrinkageConsumerRefresh();
        };
    }

    private static List<MaterialsPrototypeColumn> BuildShrinkageColumns()
    {
        var columns = BuildFastMeasurementIdentityColumns();
        columns.Add(FastMeasurementColumn("", 30, null, true, FastGridCellKind.Spacer));
        for (var index = 1; index <= 5; index++) columns.Add(FastMeasurementColumn($"Length {index} (mm)", 115, $"Length{index}", false));
        columns.Add(FastMeasurementColumn("Test Notes", 220, "TestNotes", false));
        columns.Add(FastMeasurementColumn("Measured date", 110, "MeasuredDateText", false));
        foreach (var (label, property) in new[] { ("Mean length (mm)", "MeanLength"), ("Shrinkage (%)", "MeanShrinkage"), ("Std Dev (%)", "StdDev"), ("CV %", "Cv"), ("Samples / 5", "Count"), ("Confidence / 10", "Confidence"), ("Radar score / 100", "Score") })
            columns.Add(FastMeasurementColumn(label, 145, property, true, FastGridCellKind.Computed));
        return AssignStablePrototypeLayoutKeys(columns);
    }

    private List<MaterialsPrototypeRow> BuildShrinkageRows(IReadOnlyList<MaterialsPrototypeColumn> columns)
    {
        var visible = GetVisibleNativeMaterialIdsFromCurrentFilters();
        return _nativeMaterialRows.Where(material => visible.Contains(material.MaterialID)).OrderBy(material => material.MaterialID, CanonicalMaterialIdComparer)
            .Select(material =>
            {
                if (!_shrinkageRows.TryGetValue(material.MaterialID, out var row) || !ReferenceEquals(row.Material, material))
                    _shrinkageRows[material.MaterialID] = row = new ShrinkageRow(material);
                var cells = columns.Select(column => ShrinkageCellText(row, column.PropertyName)).ToArray();
                return new MaterialsPrototypeRow(row, material.MaterialID, cells, cells.ToArray(), () => true);
            }).ToList();
    }

    private string ShrinkageCellText(ShrinkageRow row, string? property)
    {
        if (property is null) return "";
        _shrinkageMeasurements.TryGetValue(row.Material.MaterialID, out var saved);
        if (property == "TestNotes") return saved?.TestNotes ?? "";
        if (property == "MeasuredDateText") return DateTime.TryParseExact(saved?.MeasuredDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date.ToString("d", CultureInfo.CurrentCulture) : "";
        if (property.StartsWith("Length", StringComparison.Ordinal) && int.TryParse(property[6..], out var index) && index is >= 1 and <= 5) return saved?.Lengths[index - 1] ?? "";
        var result = ShrinkageStatistics.Build(saved);
        return property switch
        {
            "MeanLength" => PendulumNumber(result.MeanLengthMm), "MeanShrinkage" => PendulumNumber(result.MeanShrinkagePercent),
            "StdDev" => PendulumNumber(result.StandardDeviationSample), "Cv" => PendulumNumber(result.CvPercent),
            "Count" => result.SampleCount.ToString(), "Confidence" => result.Confidence?.ToString() ?? "", "Score" => PendulumNumber(result.Score),
            _ => PrototypeCellText(row.Material, property)
        };
    }

    private bool ApplyShrinkageChanges(IReadOnlyList<MaterialsPrototypeChange> changes)
    {
        var candidates = new Dictionary<string, ShrinkageMeasurementRecord>(StringComparer.Ordinal);
        foreach (var change in changes)
        {
            if (change.Column.IsReadOnly || change.Row.Source is not ShrinkageRow row) return false;
            var id = row.Material.MaterialID;
            if (!candidates.TryGetValue(id, out var candidate))
            {
                candidate = _shrinkageMeasurements.TryGetValue(id, out var saved)
                    ? JsonSerializer.Deserialize<ShrinkageMeasurementRecord>(JsonSerializer.Serialize(saved))!
                    : new ShrinkageMeasurementRecord { MaterialID = id };
                candidates.Add(id, candidate);
            }
            var property = change.Column.PropertyName ?? "";
            var raw = change.NewValue.Trim();
            if (property == "TestNotes") candidate.TestNotes = change.NewValue;
            else if (property == "MeasuredDateText")
            {
                if (raw.Length > 0 && !DateTime.TryParse(raw, CultureInfo.CurrentCulture, DateTimeStyles.None, out _))
                { _shrinkageStatus.Text = "Enter a valid measured date or leave it blank. Correct the input or press Escape."; return false; }
                candidate.MeasuredDate = raw.Length == 0 ? "" : DateTime.Parse(raw, CultureInfo.CurrentCulture).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
            else
            {
                if (!property.StartsWith("Length", StringComparison.Ordinal) || !int.TryParse(property[6..], out var index) || index is < 1 or > 5) return false;
                if (raw.Length > 0 && !ShrinkageStatistics.TryParse(raw, out _))
                { _shrinkageStatus.Text = "Enter a finite positive measured length in mm, or clear the cell. Correct the input or press Escape."; return false; }
                candidate.Lengths[index - 1] = raw;
                if (raw.Length > 0 && string.IsNullOrEmpty(candidate.MeasuredDate)) candidate.MeasuredDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            }
        }
        try
        {
            _database.SaveShrinkageMeasurements(candidates.Values.ToArray());
            foreach (var item in candidates) _shrinkageMeasurements[item.Key] = item.Value;
            RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: true, refreshDetails: false);
            RefreshMeasurementFooterCounts();
            QueueShrinkageConsumerRefresh();
            RefreshShrinkageSummary();
            return true;
        }
        catch (Exception ex) { _shrinkageStatus.Text = "Save failed; original data retained: " + ex.Message; return false; }
    }

    private void RefreshShrinkageMeasurements() => _shrinkageView?.SynchronizeFromCanonical(
        "material filters", preserveActiveEditor: true, preserveViewport: true);

    private void RefreshShrinkageSummary()
    {
        var results = _nativeMaterialRows.Where(row => !row.IsArchived).Select(row => BuildShrinkageProjection(row.MaterialID)).ToArray();
        _shrinkageStatus.Text = $"Measured materials: {results.Count(result => result.HasResults)} | Samples: {results.Sum(result => result.SampleCount)} | Valid committed edits save automatically to SQLite. Confidence: five readings = 5/10; CV undefined at zero mean.";
    }

    private void QueueShrinkageConsumerRefresh()
    {
        _shrinkageConsumersPending = true;
        Dispatcher.BeginInvoke(new Action(FlushShrinkageConsumerRefresh), System.Windows.Threading.DispatcherPriority.Background);
    }

    private void FlushShrinkageConsumerRefresh()
    {
        if (!_shrinkageConsumersPending || WorkspaceTabs.SelectedItem is TabItem tab && tab.Header?.ToString() == "Shrinkage Measurements") return;
        _shrinkageConsumersPending = false;
        RefreshSelectedNativeMaterialDetails();
        QueueNativeMaterialDependentIntelligenceRefresh();
    }

    private bool VerifyShrinkageInputContract()
    {
        var columns = BuildShrinkageColumns();
        return columns.Select(PrototypeColumnKey).Distinct(StringComparer.Ordinal).Count() == columns.Count &&
            columns.Count(column => !column.IsReadOnly && column.PropertyName?.StartsWith("Length", StringComparison.Ordinal) == true) == 5 &&
            columns.Count(column => column.IsReadOnly && column.CellKind == FastGridCellKind.Computed) == 7 &&
            _shrinkageView is not null && AutomationProperties.GetAutomationId(_shrinkageView) == "ShrinkageMeasurementsGrid" &&
            MaterialsRenderingPrototypeView.RunEditorFocusContractVerification() && MaterialsRenderingPrototypeView.RunFlexibleNavigationContractVerification() &&
            ShrinkageStatistics.Verify() && Data.LocalDatabase.RunShrinkagePersistenceVerification();
    }
}
