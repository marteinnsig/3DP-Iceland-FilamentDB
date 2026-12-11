using FilamentDbApp.Models;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Windows.Controls;

namespace FilamentDbApp;

public partial class MainWindow
{
    // Disposable CRUD ownership only. Exercises real shared editor commit, not physical input usability.
    private void VerifyAuthorizedFlexuralLiveSummary(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var original = _database.LoadFlexuralSeries().Single(series => series.MaterialID == materialId);
        if (original.SeriesID != FlexuralAutomationSeriesId(materialId) || original.Notes != FlexuralAutomationNotes)
            throw new InvalidOperationException("Live summary assertion requires its owned Flexural fixture.");
        var originalJson = JsonSerializer.Serialize(original);
        var restore = JsonSerializer.Deserialize<FlexuralTestSeries>(originalJson)!;
        try
        {
            ApplyAuthorizedFlexuralFields(materialId, Enumerable.Range(2, 4)
                .SelectMany(number => new[] { ($"S{number}_F2", ""), ($"S{number}_RefF", "") }).ToArray());
            var view = _flexuralView ?? throw new InvalidOperationException("Flexural entry view missing.");
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            var rowsField = typeof(MaterialsRenderingPrototypeView).GetField("_rows", flags)!;
            var columnsField = typeof(MaterialsRenderingPrototypeView).GetField("_columns", flags)!;
            var editorField = typeof(MaterialsRenderingPrototypeView).GetField("_activeEditor", flags)!;
            var rows = (List<MaterialsPrototypeRow>)rowsField.GetValue(view)!;
            var columns = (List<MaterialsPrototypeColumn>)columnsField.GetValue(view)!;
            var row = rows.Single(item => item.MaterialId == materialId);
            var source = row.Source;
            var cells = row.Cells;
            string Cell(string property)
            {
                var index = columns.FindIndex(column => column.PropertyName == property);
                if (index < 0) throw new InvalidOperationException("Live summary requires visible " + property + ".");
                return row.Cells[index];
            }
            var baseline = ActiveFlexuralSeries(materialId)!;
            if (FlexuralSummary(baseline).Modulus.Count != 1 || Cell("ModulusCount") != "1" ||
                Cell("ModulusCv") != "Needs 2 samples")
                throw new InvalidOperationException("One valid specimen must not fabricate CV or valid n.");
            if (!view.NavigateToProperty(materialId, "S2_F2", focusEditor: true) ||
                editorField.GetValue(view) is not TextBox forceEditor)
                throw new InvalidOperationException("Shared second force TextBox editor did not open.");
            var beforeCommit = view.CaptureViewState();
            forceEditor.Text = "20";
            if (!view.TryCommitActiveEditor())
                throw new InvalidOperationException("Shared force commit rejected the live summary fixture.");

            // No canonical synchronization, database reload or view refresh before these assertions.
            var current = ActiveFlexuralSeries(materialId)!;
            var fresh = FlexuralStatisticsService.Summarize(current);
            var expectedCv = fresh.Modulus.CvPercent?.ToString("0.00", CultureInfo.CurrentCulture);
            var afterCommit = view.CaptureViewState();
            if (!ReferenceEquals(view, _flexuralView) || !ReferenceEquals(rows, rowsField.GetValue(view)) ||
                !ReferenceEquals(row, rows.Single(item => item.MaterialId == materialId)) ||
                !ReferenceEquals(source, row.Source) || !ReferenceEquals(cells, row.Cells) ||
                beforeCommit != afterCommit || ReferenceEquals(baseline, current) ||
                fresh.Modulus.Count != 2 || current.Specimens.Single(sample => sample.SpecimenNumber == 2).RefF is not null ||
                Cell("S2_Outcome") != "In progress" || fresh.Modulus.CvPercent is not double cv ||
                Math.Abs(cv - 47.14045207910317) > 0.0000001 || Cell("ModulusCount") != "2" ||
                Cell("ModulusCv") != expectedCv || Cell("Modulus").Contains("n=", StringComparison.Ordinal) ||
                !_flexuralSummaryCache.TryGetValue(current.SeriesID, out var cached) ||
                !ReferenceEquals(cached.Source, current) || cached.Summary.Modulus.CvPercent != fresh.Modulus.CvPercent)
                throw new InvalidOperationException("Live shared editor commit failed in-place numeric CV/selection/cache refresh.");
            var persisted = _database.LoadFlexuralSeries().Single(series => series.SeriesID == current.SeriesID);
            if (persisted.Specimens.Single(sample => sample.SpecimenNumber == 2) is not { F2: 20, Outcome: FlexuralOutcome.InProgress })
                throw new InvalidOperationException("Live force commit did not persist to the disposable database.");

            if (!view.NavigateToProperty(materialId, "S2_F1", focusEditor: true) ||
                editorField.GetValue(view) is not TextBox { IsEnabled: true, Focusable: true })
                throw new InvalidOperationException("The next shared numeric editor is not available for typing.");
            var unchangedJson = JsonSerializer.Serialize(current);
            if (!view.TryCommitActiveEditor() || !ReferenceEquals(current, ActiveFlexuralSeries(materialId)) ||
                unchangedJson != JsonSerializer.Serialize(ActiveFlexuralSeries(materialId)))
                throw new InvalidOperationException("An unchanged raw numeric editor mutated the saved series.");

            void CommitText(string property, string text)
            {
                if (!view.NavigateToProperty(materialId, property, focusEditor: true) ||
                    editorField.GetValue(view) is not TextBox { IsEnabled: true, Focusable: true } editor)
                    throw new InvalidOperationException("Shared numeric editor unavailable for " + property + ".");
                editor.Text = text;
                if (!view.TryCommitActiveEditor()) throw new InvalidOperationException("Shared numeric commit rejected " + property + ".");
            }
            CommitText("S2_RefF", "40");
            if (Cell("S2_Outcome") != "Tested" || !columns.Single(column => column.PropertyName == "S2_Outcome").IsReadOnly ||
                ActiveFlexuralSeries(materialId)!.Specimens.Single(sample => sample.SpecimenNumber == 2).Outcome != FlexuralOutcome.CompletedAtReference)
                throw new InvalidOperationException("Reference force did not automatically update read-only Tested status.");
            // A first fracture position must be accepted without first selecting an outcome or inventing force/peak evidence.
            CommitText("S2_BreakD", "3");
            var fractured = ActiveFlexuralSeries(materialId)!.Specimens.Single(sample => sample.SpecimenNumber == 2);
            if (Cell("S2_Outcome") != "Fractured" || fractured.Outcome != FlexuralOutcome.Fractured ||
                fractured.BreakD != 3 || fractured.BreakF is not null || fractured.PeakConfirmed)
                throw new InvalidOperationException("First fracture reading did not automatically establish fracture independently of peak/force.");
            CommitText("S2_BreakD", "");
            var cleared = ActiveFlexuralSeries(materialId)!.Specimens.Single(sample => sample.SpecimenNumber == 2);
            if (Cell("S2_Outcome") != "Tested" || cleared.Outcome != FlexuralOutcome.CompletedAtReference ||
                cleared.BreakD is not null || cleared.BreakF is not null || cleared.PeakConfirmed || Cell("ModulusCount") != "2")
                throw new InvalidOperationException("Clearing fracture evidence did not restore the force-derived Tested status.");
            if (cleared.StopD != 20 || cleared.StopF is not null ||
                cleared.PositionAcceptance?.Stop is not { Origin: FlexuralPositionOrigin.NominalDefault, State: FlexuralPositionAcceptanceState.Unperformed } ||
                FlexuralPositionAcceptanceService.IsPositionAccepted(cleared, "StopD", ActiveFlexuralSeries(materialId)!.Method) ||
                columns.Any(column => column.PropertyName == "S2_StopD"))
                throw new InvalidOperationException("Untouched shared terminal default must remain unperformed and absent from entry columns.");
            CommitText("S2_StopF", "10");
            var terminalSeries = ActiveFlexuralSeries(materialId)!;
            var terminal = terminalSeries.Specimens.Single(sample => sample.SpecimenNumber == 2);
            var terminalResult = FlexuralCalculationService.Calculate(terminal, terminalSeries.Method, terminalSeries.Equipment);
            var terminalSummary = FlexuralStatisticsService.Summarize(terminalSeries);
            bool Near(double? actual, double expected) => actual is double number && Math.Abs(number - expected) < 1e-8;
            if (Cell("S2_Outcome") != FlexuralObservationService.DisplayStatus(terminal, terminalSeries.Equipment, terminalSeries.Method) || terminal.Outcome != FlexuralOutcome.DisplacementLimitReached ||
                terminal.StopD != 20 || terminal.StopF != 10 || terminal.MaxD is not null || terminal.PeakConfirmed ||
                !Near(terminalResult.MaximumMeasuredStressMPa, 24) || terminalResult.ConfirmedPeakStressMPa is not null ||
                !Near(terminalSummary.StopStress.Mean, 6) || !Near(terminalSummary.StopStrain.Mean, 11.71875) ||
                !Near(terminalSummary.StopDeflection.Mean, 20) ||
                terminal.PositionAcceptance?.Stop?.Origin != FlexuralPositionOrigin.NominalDefault ||
                !FlexuralPositionAcceptanceService.IsPositionAccepted(terminal, "StopD", terminalSeries.Method))
                throw new InvalidOperationException("Terminal editor commits failed independent Completed status/results/provenance.");
            var persistedTerminal = _database.LoadFlexuralSeries().Single(series => series.SeriesID == terminalSeries.SeriesID)
                .Specimens.Single(sample => sample.SpecimenNumber == 2);
            if (persistedTerminal.StopD != 20 || persistedTerminal.StopF != 10 || persistedTerminal.Outcome != FlexuralOutcome.DisplacementLimitReached ||
                !FlexuralPositionAcceptanceService.IsPositionAccepted(persistedTerminal, "StopD", terminalSeries.Method))
                throw new InvalidOperationException("Terminal editor readings or accepted position were not persisted.");
            CommitText("S2_StopF", "");
            var afterTerminalClear = ActiveFlexuralSeries(materialId)!;
            var clearedTerminal = afterTerminalClear.Specimens.Single(sample => sample.SpecimenNumber == 2);
            var clearedTerminalSummary = FlexuralStatisticsService.Summarize(afterTerminalClear);
            if (Cell("S2_Outcome") != "Tested" || clearedTerminal.Outcome != FlexuralOutcome.CompletedAtReference ||
                clearedTerminal.StopD != 20 || clearedTerminal.StopF is not null ||
                clearedTerminal.PositionAcceptance?.Stop is not { Origin: FlexuralPositionOrigin.NominalDefault, State: FlexuralPositionAcceptanceState.Unperformed } ||
                FlexuralPositionAcceptanceService.IsPositionAccepted(clearedTerminal, "StopD", afterTerminalClear.Method) ||
                clearedTerminalSummary.StopStress.Count != 0 || clearedTerminalSummary.StopStrain.Count != 0 ||
                clearedTerminalSummary.StopDeflection.Count != 0 || clearedTerminal.MaxD is not null || clearedTerminal.PeakConfirmed)
                throw new InvalidOperationException("Clearing terminal readings failed to restore Tested without terminal results.");
            CommitText("S2_MaxD", "8");
            CommitText("S2_MaxF", "50");
            var withoutPeak = FlexuralStatisticsService.Summarize(ActiveFlexuralSeries(materialId)!);
            if (withoutPeak.ConfirmedStrength.Count != 0 || withoutPeak.MaximumStress.Count < 2)
                throw new InvalidOperationException("Unconfirmed maxima must not become Flexural Strength.");
            if (!view.NavigateToProperty(materialId, "S2_PeakConfirmed", focusEditor: false))
                throw new InvalidOperationException("Shared peak checkbox is unavailable.");
            var surface = typeof(MaterialsRenderingPrototypeView).GetField("_surface", flags)!.GetValue(view)!;
            var toggle = surface.GetType().GetMethod("ToggleCurrentCheckBox", flags)!;
            toggle.Invoke(surface, null);
            var withPeak = FlexuralStatisticsService.Summarize(ActiveFlexuralSeries(materialId)!);
            if (withPeak.ConfirmedStrength.Count != 1 || !Near(withPeak.ConfirmedStrength.Mean, 30) ||
                !Near(withPeak.ExtendedPeakStress.Mean, 30) || withPeak.OriginalScopeStrength.Count != 0 ||
                Cell("Strength") != FlexuralEntryPresentationService.Mean(withPeak.ConfirmedStrength) ||
                withPeak.Modulus != withoutPeak.Modulus || withPeak.EndpointStress != withoutPeak.EndpointStress ||
                withPeak.MaximumStress != withoutPeak.MaximumStress ||
                Near(withPeak.ConfirmedStrength.Mean, withPeak.MaximumStress.Mean!.Value) ||
                !_database.LoadFlexuralSeries().Single(series => series.SeriesID == original.SeriesID)
                    .Specimens.Single(sample => sample.SpecimenNumber == 2).PeakConfirmed)
                throw new InvalidOperationException("Checkbox confirmation failed immediate beyond-reference Strength with independent populations and persisted evidence.");
            toggle.Invoke(surface, null);
            var peakCleared = FlexuralStatisticsService.Summarize(ActiveFlexuralSeries(materialId)!);
            if (peakCleared.ConfirmedStrength.Count != 0 || Cell("Strength") != "—" ||
                peakCleared.MaximumStress != withPeak.MaximumStress || peakCleared.Modulus != withPeak.Modulus ||
                peakCleared.EndpointStress != withPeak.EndpointStress)
                throw new InvalidOperationException("Clearing peak must clear Strength without changing measured maximum, modulus or reference stress.");
        }
        finally
        {
            if (_flexuralView is { HasActiveEditor: true } cleanupView)
                typeof(MaterialsRenderingPrototypeView).GetMethod("CloseEditor", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .Invoke(cleanupView, [false]);
            SaveFlexuralCandidates([restore]);
            _flexuralView?.SynchronizeFromCanonical("restore authorized live summary fixture");
            var recovered = _database.LoadFlexuralSeries().Single(series => series.SeriesID == restore.SeriesID);
            if (JsonSerializer.Serialize(recovered) != originalJson)
                throw new InvalidOperationException("Live summary fixture recovery did not preserve exact saved raw state.");
        }
    }
}
