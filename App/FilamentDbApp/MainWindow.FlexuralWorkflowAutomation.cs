using FilamentDbApp.Services;
using System.Reflection;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows;

namespace FilamentDbApp;

public partial class MainWindow
{
    // Exact-MaterialID disposable CRUD ownership. No physical-input usability claim.
    private void VerifyAuthorizedFlexuralViewWorkflow(string materialId, bool afterRestart)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var view = _flexuralView ?? throw new InvalidOperationException("Flexural grid missing.");
        if (FlexuralViewHost.Content is not DockPanel host || host.Children.Count != 2 ||
            !ReferenceEquals(host.Children[0], _flexuralStatus) || !ReferenceEquals(host.Children[1], view) ||
            _flexuralStatus.Visibility != System.Windows.Visibility.Collapsed ||
            view.Content is not DockPanel gridRoot || gridRoot.Children.Count != 1 || gridRoot.Children[0] is not Grid)
            throw new InvalidOperationException("Flexural must contain only the table viewport and an initially hidden validation error; no auxiliary chrome or technical footer.");
        var databaseBefore = JsonSerializer.Serialize(_database.LoadFlexuralSeries());
        var canonicalBefore = JsonSerializer.Serialize(_flexuralSeries.OrderBy(item => item.Key, StringComparer.Ordinal));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var rowsField = typeof(MaterialsRenderingPrototypeView).GetField("_rows", flags)!;
        var columnsField = typeof(MaterialsRenderingPrototypeView).GetField("_columns", flags)!;
        var editorField = typeof(MaterialsRenderingPrototypeView).GetField("_activeEditor", flags)!;
        var rows = (List<MaterialsPrototypeRow>)rowsField.GetValue(view)!;
        var columns = (List<MaterialsPrototypeColumn>)columnsField.GetValue(view)!;
        var row = rows.Single(item => item.MaterialId == materialId);
        var tooltipPreviousTab = WorkspaceTabs.SelectedItem;
        try
        {
            WorkspaceTabs.SelectedItem = WorkspaceTabs.Items.OfType<TabItem>().Single(tab =>
                System.Windows.Automation.AutomationProperties.GetAutomationId(tab) == "FlexuralMeasurementsTab");
            view.UpdateLayout();
            Dispatcher.Invoke(System.Windows.Threading.DispatcherPriority.Render, new Action(() => { }));
            var surface = (MaterialsRenderingSurface)typeof(MaterialsRenderingPrototypeView).GetField("_surface", flags)!.GetValue(view)!;
            var resolveTooltip = typeof(MaterialsRenderingSurface).GetMethod("ResolveCellToolTip", flags)!;
            foreach (var property in new[] { "S1_F1", "Modulus" })
            {
                if (!view.NavigateToProperty(materialId, property, focusEditor: false))
                    throw new InvalidOperationException("Header tooltip verification could not locate its owned column.");
                var offset = (double)typeof(MaterialsRenderingSurface).GetField("_verticalOffset", flags)!.GetValue(surface)!;
                var index = columns.FindIndex(column => column.PropertyName == property);
                var x = surface.GetCellDisplayBounds(rows.IndexOf(row), index).Left + 5;
                var headerHelp = resolveTooltip.Invoke(surface, [new Point(x, offset + 5)]) as string;
                if (string.IsNullOrWhiteSpace(headerHelp) || Enumerable.Range(0, 3).Any(number =>
                    resolveTooltip.Invoke(surface, [new Point(x, offset + 33 + number * 25)]) is not null))
                    throw new InvalidOperationException("Flexural tooltips must show column help only in the sticky header, never input/result body rows.");
            }
            IOFile.WriteAllText(IOPath.Combine(AutomationRuntimeProfile.Current!.EvidenceFolder, "flexural-header-tooltips.json"),
                JsonSerializer.Serialize(new { Status = "PASS", MaterialID = materialId, HeaderHelpPresent = true,
                    ColumnsChecked = 2, BodyRowsChecked = 3, BodyTooltipsAbsent = true }));
        }
        finally { WorkspaceTabs.SelectedItem = tooltipPreviousTab; }
        var source = row.Source;
        var cells = row.Cells;
        if (columns.Count != 80 || columns.Count(column => !column.IsReadOnly) != 40 ||
            Enumerable.Range(1, 5).Any(number => columns.Count(column => !column.IsReadOnly &&
                TryFlexuralSpecimenProperty(column.PropertyName, out var sample, out _) && sample == number) != 8) ||
            !columns.Skip(54).Take(21).All(column => column.IsReadOnly) ||
            !columns.TakeLast(5).Select(column => column.PropertyName).SequenceEqual(Enumerable.Range(1, 5).Select(number => $"S{number}_Outcome")))
            throw new InvalidOperationException("Bare Flexural grid lost its five specimen groups or fixed read-only summary/status layout.");
        if (!view.NavigateToProperty(materialId, "S1_F2", focusEditor: true) ||
            editorField.GetValue(view) is not TextBox { IsEnabled: true, Focusable: true })
            throw new InvalidOperationException("The shared force editor is not available for immediate entry.");
        var beforeCommit = view.CaptureViewState();
        if (!view.TryCommitActiveEditor() || beforeCommit != view.CaptureViewState())
            throw new InvalidOperationException("An unchanged shared editor lost selected cell or scroll state.");
        if (!view.NavigateToProperty(materialId, "S5_F2", focusEditor: true) ||
            editorField.GetValue(view) is not TextBox || !view.TryCommitActiveEditor())
            throw new InvalidOperationException("The fifth specimen must use the same shared no-op commit path.");
        if (!view.NavigateToProperty(materialId, "Modulus", focusEditor: true) || view.HasActiveEditor ||
            view.CaptureViewState().MaterialId != materialId)
            throw new InvalidOperationException("The same-row summary must remain read-only without changing the selected material.");
        if (!view.NavigateToProperty(materialId, "S1_F1", focusEditor: true) ||
            editorField.GetValue(view) is not TextBox { IsEnabled: true, Focusable: true } || !view.TryCommitActiveEditor())
            throw new InvalidOperationException("Returning from the read-only summary lost the shared numeric editor.");
        if (!ReferenceEquals(view, _flexuralView) || !ReferenceEquals(rows, rowsField.GetValue(view)) ||
            !ReferenceEquals(row, rows.Single(item => item.MaterialId == materialId)) ||
            !ReferenceEquals(source, row.Source) || !ReferenceEquals(cells, row.Cells) ||
            databaseBefore != JsonSerializer.Serialize(_database.LoadFlexuralSeries()) ||
            canonicalBefore != JsonSerializer.Serialize(_flexuralSeries.OrderBy(item => item.Key, StringComparer.Ordinal)))
            throw new InvalidOperationException("Bare-grid inspection/no-op commits changed measurements, provenance, approval or grid ownership.");
    }
}
