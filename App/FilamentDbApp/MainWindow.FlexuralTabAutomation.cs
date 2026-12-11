using FilamentDbApp.Models;
using FilamentDbApp.Services;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace FilamentDbApp;

public partial class MainWindow
{
    // Real editor + SQLite commit, confined to the existing exact-MaterialID CRUD fixture.
    private void VerifyAuthorizedFlexuralImmediateTab(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var original = _database.LoadFlexuralSeries().Single(series => series.MaterialID == materialId);
        if (original.SeriesID != FlexuralAutomationSeriesId(materialId) || original.Notes != FlexuralAutomationNotes)
            throw new InvalidOperationException("Immediate Tab verification requires its owned disposable fixture.");
        var before = JsonSerializer.Serialize(original);
        var restore = JsonSerializer.Deserialize<FlexuralTestSeries>(before)!;
        var view = _flexuralView ?? throw new InvalidOperationException("Flexural grid missing.");
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var editorField = typeof(MaterialsRenderingPrototypeView).GetField("_activeEditor", flags)!;
        var columns = (List<MaterialsPrototypeColumn>)typeof(MaterialsRenderingPrototypeView).GetField("_columns", flags)!.GetValue(view)!;
        var previousTab = WorkspaceTabs.SelectedItem;
        double elapsedMs = 0;
        try
        {
            WorkspaceTabs.SelectedItem = WorkspaceTabs.Items.OfType<TabItem>().Single(tab =>
                System.Windows.Automation.AutomationProperties.GetAutomationId(tab) == "FlexuralMeasurementsTab");
            Activate();
            view.UpdateLayout();
            Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
            if (!view.NavigateToProperty(materialId, "S1_F2", focusEditor: true) || editorField.GetValue(view) is not TextBox first)
                throw new InvalidOperationException("First routed Tab editor missing.");
            first.Focus();
            Keyboard.Focus(first);
            var updatedForce = original.Specimens.Single(sample => sample.SpecimenNumber == 1).F2!.Value + 1;
            first.Text = updatedForce.ToString(CultureInfo.InvariantCulture);
            var key = new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(first)!, Environment.TickCount, Key.Tab)
                { RoutedEvent = Keyboard.PreviewKeyDownEvent };
            var timer = Stopwatch.StartNew();
            first.RaiseEvent(key);
            timer.Stop();
            elapsedMs = timer.Elapsed.TotalMilliseconds;
            if (!key.Handled || editorField.GetValue(view) is not TextBox next || !next.IsKeyboardFocused ||
                next.Tag is not MaterialsPrototypeCellEventArgs cell || columns[cell.ColumnIndex].PropertyName != "S1_RefF")
                throw new InvalidOperationException("Tab did not synchronously focus the next real Flexural editor after saving.");
            TextCompositionManager.StartComposition(new TextComposition(InputManager.Current, next, "27"));
            if (next.Text != "27") throw new InvalidOperationException("Immediate Flexural text was lost after Tab.");
            Exception? failure = null;
            var frame = new DispatcherFrame();
            Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
            {
                try
                {
                    if (!ReferenceEquals(editorField.GetValue(view), next) || !next.IsKeyboardFocused)
                        throw new InvalidOperationException("Queued refresh stole the next Flexural editor or its focus.");
                    TextCompositionManager.StartComposition(new TextComposition(InputManager.Current, next, "3"));
                    if (next.Text != "273") throw new InvalidOperationException("A late focus callback selected or overwrote newly typed Flexural text.");
                }
                catch (Exception ex) { failure = ex; }
                finally { frame.Continue = false; }
            });
            Dispatcher.PushFrame(frame);
            if (failure is not null) throw failure;
            if (!view.TryCommitActiveEditor()) throw new InvalidOperationException("Typed destination value did not commit.");
            var saved = _database.LoadFlexuralSeries().Single(series => series.SeriesID == original.SeriesID).Specimens.Single(sample => sample.SpecimenNumber == 1);
            if (saved.F2 != updatedForce || saved.RefF != 273)
                throw new InvalidOperationException("Routed Tab typing did not survive the real SQLite save path.");
        }
        finally
        {
            view.TryCommitActiveEditor();
            SaveFlexuralCandidates([restore]);
            RefreshFlexuralMeasurements();
            if (JsonSerializer.Serialize(_database.LoadFlexuralSeries().Single(series => series.SeriesID == restore.SeriesID)) != before)
                throw new InvalidOperationException("Immediate Tab verification failed exact raw-data recovery.");
            WorkspaceTabs.SelectedItem = previousTab;
        }
        IOFile.WriteAllText(IOPath.Combine(AutomationRuntimeProfile.Current!.EvidenceFolder, "flexural-immediate-tab.json"),
            JsonSerializer.Serialize(new { Status = "PASS", MaterialID = materialId, RealSqliteCommit = true,
                NextEditorFocusedBeforeDispatch = true, ImmediateText = "27", TextAfterQueuedCallbacks = "273",
                TabHandlerMilliseconds = elapsedMs, ExactRawRecovery = true }, new JsonSerializerOptions { WriteIndented = true }));
    }
}
