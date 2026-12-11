using FilamentDbApp.Models;
using FilamentDbApp.Services;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;

namespace FilamentDbApp;

public partial class MainWindow
{
    // Native mouse input is confined to the authorized fixture, foreground window and hit HWND.
    private void VerifyAuthorizedFlexuralClickAndTab(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var original = _database.LoadFlexuralSeries().Single(series => series.MaterialID == materialId);
        if (original.SeriesID != FlexuralAutomationSeriesId(materialId) || original.Notes != FlexuralAutomationNotes)
            throw new InvalidOperationException("Physical click acceptance requires its exact disposable fixture.");
        var before = JsonSerializer.Serialize(original);
        var restore = JsonSerializer.Deserialize<FlexuralTestSeries>(before)!;
        var view = _flexuralView ?? throw new InvalidOperationException("Flexural view missing.");
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var editorField = typeof(MaterialsRenderingPrototypeView).GetField("_activeEditor", flags)!;
        var columns = (List<MaterialsPrototypeColumn>)typeof(MaterialsRenderingPrototypeView).GetField("_columns", flags)!.GetValue(view)!;
        var rows = (List<MaterialsPrototypeRow>)typeof(MaterialsRenderingPrototypeView).GetField("_rows", flags)!.GetValue(view)!;
        var surface = (MaterialsRenderingSurface)typeof(MaterialsRenderingPrototypeView).GetField("_surface", flags)!.GetValue(view)!;
        var rowIndex = rows.FindIndex(row => row.MaterialId == materialId);
        var previousTab = WorkspaceTabs.SelectedItem;
        var handle = new WindowInteropHelper(this).Handle;
        var clicks = 0; var downs = 0; var ups = 0;
        TextBox Editor(string property)
        {
            if (editorField.GetValue(view) is not TextBox editor || !editor.IsKeyboardFocused ||
                editor.Tag is not MaterialsPrototypeCellEventArgs cell || columns[cell.ColumnIndex].PropertyName != property)
                throw new InvalidOperationException("Physical click/Tab did not leave a writable focused editor: " + property);
            return editor;
        }
        void Type(string property, string text, string expected)
        {
            var editor = Editor(property);
            TextCompositionManager.StartComposition(new TextComposition(InputManager.Current, editor, text));
            if (editor.Text != expected) throw new InvalidOperationException($"Click/Tab text was lost or selected late: {property}, expected {expected}, actual {editor.Text}.");
        }
        void Tab(string property, string destination)
        {
            var editor = Editor(property);
            editor.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(editor)!, Environment.TickCount, Key.Tab)
                { RoutedEvent = Keyboard.PreviewKeyDownEvent });
            Editor(destination); // Same key event, before another dispatcher input.
        }
        void ClickTypeTab(string property, string digit, string nextProperty, string firstDigit, string secondDigit)
        {
            var columnIndex = columns.FindIndex(column => column.PropertyName == property);
            var bounds = surface.GetCellDisplayBounds(rowIndex, columnIndex);
            var point = surface.PointToScreen(new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2));
            var screen = new FlexuralClickPoint { X = (int)Math.Round(point.X), Y = (int)Math.Round(point.Y) };
            var viewport = new Rect(view.PointToScreen(new Point()), new Size(view.ActualWidth, view.ActualHeight));
            if (!viewport.Contains(point)) throw new InvalidOperationException("Physical click target is outside its owned viewport.");
            var frame = new DispatcherFrame();
            Exception? failure = null;
            var downBefore = downs; var upBefore = ups;
            MouseButtonEventHandler down = (_, e) => { if (e.ChangedButton == MouseButton.Left) downs++; };
            MouseButtonEventHandler up = (_, e) =>
            {
                if (e.ChangedButton != MouseButton.Left) return;
                ups++;
                Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
                {
                    try
                    {
                        Type(property, digit, digit);
                        Tab(property, nextProperty);
                        Type(nextProperty, firstDigit, firstDigit);
                        Dispatcher.BeginInvoke(DispatcherPriority.Input, () =>
                        {
                            try { Type(nextProperty, secondDigit, firstDigit + secondDigit); }
                            catch (Exception ex) { failure = ex; }
                            finally { frame.Continue = false; }
                        });
                    }
                    catch (Exception ex) { failure = ex; frame.Continue = false; }
                });
            };
            var timeout = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromSeconds(5) };
            timeout.Tick += (_, _) => { failure = new TimeoutException("Owned physical mouse click did not complete its input turn."); frame.Continue = false; };
            if (!FlexuralClickGetCursorPos(out var previousCursor))
                throw new InvalidOperationException("Owned cursor position could not be captured safely.");
            view.AddHandler(Mouse.PreviewMouseDownEvent, down, true);
            view.AddHandler(Mouse.PreviewMouseUpEvent, up, true);
            try
            {
                if (Mouse.LeftButton == MouseButtonState.Pressed || Mouse.RightButton == MouseButtonState.Pressed ||
                    Mouse.MiddleButton == MouseButtonState.Pressed || Mouse.XButton1 == MouseButtonState.Pressed || Mouse.XButton2 == MouseButtonState.Pressed ||
                    Keyboard.Modifiers != ModifierKeys.None)
                    throw new InvalidOperationException("Physical click refused while user mouse buttons or modifiers are held.");
                uint foregroundPid, hitPid;
                FlexuralClickGetWindowThreadProcessId(FlexuralClickGetForegroundWindow(), out foregroundPid);
                var hit = FlexuralClickWindowFromPoint(screen);
                FlexuralClickGetWindowThreadProcessId(hit, out hitPid);
                if (foregroundPid != (uint)Environment.ProcessId || hitPid != (uint)Environment.ProcessId ||
                    FlexuralClickGetAncestor(hit, 2) != handle || FlexuralClickGetForegroundWindow() != handle)
                    throw new InvalidOperationException("Physical mouse input refused: foreground or hit target is not the owned main window.");
                if (!FlexuralClickSetCursorPos(screen.X, screen.Y)) throw new InvalidOperationException("Owned cursor positioning failed.");
                timeout.Start();
                var input = new[] { FlexuralMouseInput(0x0002), FlexuralMouseInput(0x0004) };
                var sent = FlexuralClickSendInput(2, input, Marshal.SizeOf<FlexuralClickInput>());
                if (sent != 2)
                {
                    if (sent == 1 && FlexuralClickGetForegroundWindow() == handle &&
                        FlexuralClickGetAncestor(FlexuralClickWindowFromPoint(screen), 2) == handle)
                        FlexuralClickSendInput(1, [FlexuralMouseInput(0x0004)], Marshal.SizeOf<FlexuralClickInput>());
                    throw new InvalidOperationException("Native click injection failed.");
                }
                Dispatcher.PushFrame(frame);
                if (failure is not null) throw failure;
                if (downs - downBefore != 1 || ups - upBefore != 1)
                    throw new InvalidOperationException("Acceptance did not observe exactly one real mouse-down/up pair.");
                clicks++;
            }
            finally
            {
                timeout.Stop();
                view.RemoveHandler(Mouse.PreviewMouseDownEvent, down);
                view.RemoveHandler(Mouse.PreviewMouseUpEvent, up);
                if (FlexuralClickGetCursorPos(out var cursor) && cursor.X == screen.X && cursor.Y == screen.Y)
                    FlexuralClickSetCursorPos(previousCursor.X, previousCursor.Y);
            }
        }
        try
        {
            WorkspaceTabs.SelectedItem = WorkspaceTabs.Items.OfType<TabItem>().Single(tab =>
                System.Windows.Automation.AutomationProperties.GetAutomationId(tab) == "FlexuralMeasurementsTab");
            Activate(); view.UpdateLayout();
            Dispatcher.Invoke(DispatcherPriority.Render, new Action(() => { }));
            if (!view.NavigateToProperty(materialId, "S1_F1", focusEditor: false) || editorField.GetValue(view) is not null)
                throw new InvalidOperationException("Click acceptance must start with no programmatically opened editor.");
            ClickTypeTab("S1_F1", "7", "S1_F2", "2", "3");
            // Click back while the Tab-created editor is still open; the mouse owns its commit.
            ClickTypeTab("S1_F1", "9", "S1_F2", "3", "1");
            if (!view.TryCommitActiveEditor() || !view.NavigateToProperty(materialId, "S5_F1", focusEditor: false))
                throw new InvalidOperationException("Horizontal-scroll click setup failed.");
            ClickTypeTab("S5_F1", "5", "S5_F2", "1", "9");
            if (!view.TryCommitActiveEditor()) throw new InvalidOperationException("Final clicked value failed to save.");
            var saved = _database.LoadFlexuralSeries().Single(series => series.SeriesID == original.SeriesID);
            var first = saved.Specimens.Single(sample => sample.SpecimenNumber == 1);
            var fifth = saved.Specimens.Single(sample => sample.SpecimenNumber == 5);
            if (first.F1 != 9 || first.F2 != 31 || fifth.F1 != 5 || fifth.F2 != 19)
                throw new InvalidOperationException("Physical click and Tab values were not saved to SQLite.");
        }
        finally
        {
            view.TryCommitActiveEditor(); SaveFlexuralCandidates([restore]); RefreshFlexuralMeasurements();
            if (JsonSerializer.Serialize(_database.LoadFlexuralSeries().Single(series => series.SeriesID == restore.SeriesID)) != before)
                throw new InvalidOperationException("Physical click acceptance failed exact raw-data restoration.");
            WorkspaceTabs.SelectedItem = previousTab;
        }
        IOFile.WriteAllText(IOPath.Combine(AutomationRuntimeProfile.Current!.EvidenceFolder, "flexural-click-tab.json"),
            JsonSerializer.Serialize(new { Status = "PASS", MaterialID = materialId, NativeClicks = clicks, MouseDownEvents = downs,
                MouseUpEvents = ups, ClickWhileTabEditorOpen = true, HorizontalScrollReentry = true, ImmediateTyping = true,
                TabReadySameEvent = true, QueuedTwoCharacterTypingPreserved = true, SqliteVerified = true, ExactRawRecovery = true },
                new JsonSerializerOptions { WriteIndented = true }));
    }

    private static FlexuralClickInput FlexuralMouseInput(uint flags) => new()
        { Type = 0, Payload = new FlexuralClickPayload { Mouse = new FlexuralClickMouse
            { X = 0, Y = 0, MouseData = 0, Flags = flags, Time = 0, ExtraInfo = UIntPtr.Zero } } };
    [StructLayout(LayoutKind.Sequential)] private struct FlexuralClickPoint { public int X, Y; }
    [StructLayout(LayoutKind.Sequential)] private struct FlexuralClickInput { public uint Type; public FlexuralClickPayload Payload; }
    [StructLayout(LayoutKind.Explicit)] private struct FlexuralClickPayload { [FieldOffset(0)] public FlexuralClickMouse Mouse; }
    [StructLayout(LayoutKind.Sequential)] private struct FlexuralClickMouse
        { public int X, Y; public uint MouseData, Flags, Time; public UIntPtr ExtraInfo; }
    [DllImport("user32.dll", EntryPoint = "GetForegroundWindow")] private static extern nint FlexuralClickGetForegroundWindow();
    [DllImport("user32.dll", EntryPoint = "WindowFromPoint")] private static extern nint FlexuralClickWindowFromPoint(FlexuralClickPoint point);
    [DllImport("user32.dll", EntryPoint = "GetAncestor")] private static extern nint FlexuralClickGetAncestor(nint window, uint flags);
    [DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")] private static extern uint FlexuralClickGetWindowThreadProcessId(nint window, out uint processId);
    [DllImport("user32.dll", EntryPoint = "GetCursorPos")] private static extern bool FlexuralClickGetCursorPos(out FlexuralClickPoint point);
    [DllImport("user32.dll", EntryPoint = "SetCursorPos")] private static extern bool FlexuralClickSetCursorPos(int x, int y);
    [DllImport("user32.dll", EntryPoint = "SendInput", SetLastError = true)] private static extern uint FlexuralClickSendInput(uint count, [In] FlexuralClickInput[] inputs, int size);
}
