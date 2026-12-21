using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp.Services;
using System.Globalization;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;

namespace FilamentDbApp;

public partial class MainWindow
{
    private sealed record FlexuralRow(NativeMaterialRow Material);
    private readonly Dictionary<string, FlexuralTestSeries> _flexuralSeries = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string> _flexuralActiveSeries = new(StringComparer.Ordinal);
    private readonly Dictionary<string, FlexuralRow> _flexuralRows = new(StringComparer.Ordinal);
    private readonly Dictionary<string, (FlexuralTestSeries Source, FlexuralSeriesSummary Summary)> _flexuralSummaryCache = new(StringComparer.Ordinal);
    private MaterialsRenderingPrototypeView? _flexuralView;
    private readonly TextBlock _flexuralStatus = new() { Margin = new Thickness(4), TextWrapping = TextWrapping.Wrap };
    private bool _switchingFlexuralTab;
    private bool _flexuralConsumersPending;
    private const string FlexuralLayoutPreferenceKey = "FlexuralTable-v1-False-False-True";
    private string? _flexuralRenderedHeaderSignature;
    private FlexuralMethod _flexuralEntryMethod = FlexuralMethod.Extended;

    private void InitializeFlexuralMeasurements()
    {
        foreach (var series in _database.LoadFlexuralSeries()) _flexuralSeries.Add(series.SeriesID, series);
        // Owner contract: one fixed table, no auxiliary pages, buttons or visibility options.
        // Retired visibility settings are ignored; the current widths/order retain their stable layout key.

        var root = new DockPanel();
        _flexuralStatus.Visibility = Visibility.Collapsed;
        AutomationProperties.SetAutomationId(_flexuralStatus, "FlexuralSaveStatus");
        DockPanel.SetDock(_flexuralStatus, Dock.Top);
        root.Children.Add(_flexuralStatus);
        var columns = FlexuralVisibleColumns();
        _flexuralRenderedHeaderSignature = string.Join("|", columns.Select(column => column.Header));
        _flexuralView = new MaterialsRenderingPrototypeView(columns, BuildFlexuralRows(columns), ApplyFlexuralChanges,
            layout => _workflowPreferencesService.SetFastGridLayout(FlexuralLayoutPreferenceKey, layout), BuildFlexuralRows,
            _ => { },
            directCanonicalEditing: true, reloadAfterApply: false, showReloadButton: false, flexibleNavigation: true, showStatus: false,
            cellText: (source, property) => FlexuralCellText((FlexuralRow)source, property),
            canEditCell: (source, property) => CanEditFlexuralCell((FlexuralRow)source, property),
            editText: (source, property) => FlexuralEditorText((FlexuralRow)source, property), frozenColumnCount: 3,
            sortText: (source, property) => FlexuralSortText((FlexuralRow)source, property),
            headerOnlyToolTips: true);
        AutomationProperties.SetAutomationId(_flexuralView, "FlexuralMeasurementsGrid");
        root.Children.Add(_flexuralView);
        FlexuralViewHost.Content = root;
        RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: false, refreshDetails: false);
        RefreshMeasurementFooterCounts();
        WorkspaceTabs.SelectionChanged += (_, args) =>
        {
            if (_switchingFlexuralTab || !ReferenceEquals(args.Source, WorkspaceTabs)) return;
            if (!TryCommitFlexuralEditor())
            {
                _switchingFlexuralTab = true;
                try { if (args.RemovedItems.Count > 0) WorkspaceTabs.SelectedItem = args.RemovedItems[0]; }
                finally { _switchingFlexuralTab = false; }
                return;
            }
            RefreshFlexuralMeasurements();
            if (_flexuralConsumersPending && WorkspaceTabs.SelectedItem is TabItem tab && tab.Header?.ToString() != "Flexural Measurements")
            {
                _flexuralConsumersPending = false;
                RefreshSelectedNativeMaterialDetails(); QueueNativeMaterialDependentIntelligenceRefresh();
            }
        };
    }

    private static readonly (string Label, string Property)[] FlexuralCompactSummaryColumns =
    [
        ("Estimated Flexural Modulus (MPa)", "Modulus"), ("Flexural Strength (MPa)", "Strength"),
        ("Stress @3.5% (MPa)", "EndpointStress"), ("Maximum Stress (MPa)", "MaximumStress"),
        ("Extended Peak Stress (MPa)", "ExtendedPeakStress"), ("Max Deflection (mm)", "MaximumDeflection"),
        ("Max Strain (%)", "MaximumStrain"), ("Break Stress (MPa)", "BreakStress"), ("Break Strain (%)", "BreakStrain"),
        ("End Deflection (mm)", "StopDeflection"), ("End Stress (MPa)", "StopStress"), ("End Strain (%)", "StopStrain"),
        ("Final Force @ limit (N)", "FinalForceAtLimit"), ("Load Retention @ limit (%)", "LoadRetentionAtLimit"),
        ("Survival Rate @ limit (%)", "SurvivalRatePercent"),
        ("Modulus CV (%)", "ModulusCv"), ("Valid Modulus Samples", "ModulusCount"),
        ("Fractures", "FractureCount"), ("Fracture Rate (%)", "FractureRate"),
        ("Confirmed Peak Rate (%)", "ConfirmedPeakRate"), ("Quality", "Quality")
    ];

    private static List<MaterialsPrototypeColumn> BuildFlexuralColumns(FlexuralMethod? headerMethod = null)
    {
        headerMethod ??= FlexuralMethod.Extended;
        var columns = BuildFastMeasurementIdentityColumns();
        for (var i = 1; i <= 5; i++)
        {
            columns.Add(FastMeasurementColumn($"Sample {i}", 12, null, true, FastGridCellKind.Spacer));
            foreach (var (name, property) in new[] { (FlexuralEntryPresentationService.ForceHeader(headerMethod, "F1"), "F1"), (FlexuralEntryPresentationService.ForceHeader(headerMethod, "F2"), "F2"), (FlexuralEntryPresentationService.ForceHeader(headerMethod, "RefF"), "RefF"), ("Max D mm", "MaxD"), ("Max F N", "MaxF") })
                columns.Add(FastMeasurementColumn($"S{i} {name}", property is "F1" or "F2" or "RefF" ? 96 : 78, $"S{i}_{property}", false) with { ToolTipText = FlexuralFieldHelp(property) });
            foreach (var (name, property) in new[] { (FlexuralEntryPresentationService.ForceHeader(headerMethod, "StopF"), "StopF"), ("Break D mm", "BreakD"), ("Break F N", "BreakF") })
                columns.Add(FastMeasurementColumn($"S{i} {name}", property == "StopF" ? 135 : 80, $"S{i}_{property}", false) with { ToolTipText = FlexuralFieldHelp(property) });
        }
        foreach (var (name, property) in FlexuralCompactSummaryColumns)
        {
            var label = name;
            if (label.Contains("@ limit", StringComparison.Ordinal) && headerMethod.MaxExtendedDisplacementMm == 20)
                label = label.Replace("@ limit", "@20 mm", StringComparison.Ordinal);
            columns.Add(FastMeasurementColumn(label, property == "Modulus" ? 225 : property is "Strength" or "ExtendedPeakStress" or "ModulusCount" ? 195 : property == "Quality" ? 165 : 150, property, true, FastGridCellKind.Computed)
                with { ToolTipText = FlexuralSummaryFieldHelp(property) });
        }
        for (var i = 1; i <= 5; i++)
            columns.Add(FastMeasurementColumn($"S{i} Status", 120, $"S{i}_Outcome", true)
                with { ToolTipText = FlexuralFieldHelp("Outcome") });
        return AssignStablePrototypeLayoutKeys(columns);
    }

    private List<MaterialsPrototypeColumn> FlexuralVisibleColumns()
    {

        var headerMethod = CurrentFlexuralMethod();
        _flexuralEntryMethod = headerMethod;
        var visibleIds = GetVisibleNativeMaterialIdsFromCurrentFilters();
        if (visibleIds.Select(ActiveFlexuralSeries).Any(series => series?.Method.ExtendedAnalysisVersion == 1 &&
            series.Method.MaxExtendedDisplacementMm != headerMethod.MaxExtendedDisplacementMm))
            headerMethod = headerMethod with { MaxExtendedDisplacementMm = null };
        var defaults = BuildFlexuralColumns(headerMethod);
        var saved = _workflowPreferencesService.GetFastGridLayout(FlexuralLayoutPreferenceKey);
        var arranged = ArrangeFlexuralSampleGroups(defaults, saved);
        var normalized = arranged.Select((column, index) => new WorkflowColumnLayout(PrototypeColumnKey(column), column.Width, index)).ToList();
        if (!saved.SequenceEqual(normalized)) _workflowPreferencesService.SetFastGridLayout(FlexuralLayoutPreferenceKey, normalized);
        return arranged;
    }

    private static List<MaterialsPrototypeColumn> ArrangeFlexuralSampleGroups(
        List<MaterialsPrototypeColumn> defaults, IReadOnlyList<WorkflowColumnLayout> savedLayout)
    {
        var liveKeys = defaults.Select(PrototypeColumnKey).ToHashSet(StringComparer.Ordinal);
        var retainedLayout = savedLayout.Where(item => liveKeys.Contains(item.Key))
            .OrderBy(item => item.DisplayIndex).Select((item, index) => item with { DisplayIndex = index }).ToList();
        var arranged = ApplyFastMaterialsLayout(defaults, retainedLayout);
        // Sample groups are atomic. Old saved layouts could place their spacer columns
        // elsewhere or stretch them; keep each gray boundary attached to its sample.
        var frozen = defaults.Take(3).Select(PrototypeColumnKey).ToHashSet(StringComparer.Ordinal);
        var statuses = defaults.TakeLast(5).Select(PrototypeColumnKey).ToHashSet(StringComparer.Ordinal);
        var result = defaults.Take(3).Select(column => arranged.First(item => PrototypeColumnKey(item) == PrototypeColumnKey(column))).ToList();
        result.AddRange(arranged.Where(column => !frozen.Contains(PrototypeColumnKey(column)) &&
            column.CellKind is not (FastGridCellKind.Computed or FastGridCellKind.Spacer) &&
            !TryFlexuralSpecimenProperty(column.PropertyName, out _, out _)));
        for (var sample = 1; sample <= 5; sample++)
        {
            result.Add(defaults.Single(column => column.CellKind == FastGridCellKind.Spacer && column.Header == $"Sample {sample}"));
            result.AddRange(arranged.Where(column => TryFlexuralSpecimenProperty(column.PropertyName, out var number, out _) &&
                number == sample && !statuses.Contains(PrototypeColumnKey(column))));
        }
        result.AddRange(arranged.Where(column => column.CellKind == FastGridCellKind.Computed));
        result.AddRange(defaults.TakeLast(5).Select(column => arranged.First(item => PrototypeColumnKey(item) == PrototypeColumnKey(column))));
        return result;
    }

    private static string FlexuralFieldHelp(string property) => property switch
    {
        "D1" or "D2" => "Displacement at the modulus force reading in mm. Entering matching force accepts an available unchanged nominal position; a manual displacement override retains its own provenance. Nominal is not independently verified measured displacement.",
        "F1" or "F2" => "Instantaneous force in N at the matching actual displacement; blank means not captured.",
        "RefD" => "Actual displacement at the approximately 3.5% strain reference. Clear Ref D/F if fracture prevented reaching it. This is independent of maximum and fracture positions.",
        "RefF" => "Instantaneous force at Ref D, in N. It is not automatically maximum or fracture force.",
        "MaxD" => "Actual displacement where the highest recorded force occurred. Never substitute reference/end/break displacement without confirming that the maximum occurred there. Missing Max D does not invalidate valid Max F.",
        "MaxF" => "Highest measured force for the completed test, in N. Enter Max F and its actual Max D to include the completed maximum in Strength; no separate Peak checkbox is required. Leave the pair blank for an unfinished test. Untouched historical unconfirmed readings retain their old qualification until a Max field is committed here.",
        "StopD" => "Actual final loading-point displacement, in mm, independent of reference, maximum and fracture positions. Extended analysis can retain a known final point before a later fracture; older snapshots retain their non-fracture endpoint meaning. Status is automatic; no peak is inferred.",
        "StopF" => "Instantaneous force at the final recorded loading point, in N. Extended analysis can retain this point before a later fracture. A force commit accepts the saved nominal End D when available; actual displacement overrides remain in their saved historical record. It never invents a missing position or replaces maximum/fracture readings. Leave blank if not captured.",
        "BreakD" => "Actual fracture displacement in mm. An applicable valid fracture reading automatically determines Fractured status. Keep it even when pre-fracture force could not be captured.",
        "BreakF" => "Force immediately BEFORE fracture, in N. An applicable valid fracture reading automatically determines Fractured status. Leave blank if not captured. Never use residual force after fracture.",
        "Outcome" => "Read-only status from recorded observations: valid F1/F2/reference forces establish Tested; a completed Max F/Max D pair or valid non-fracture End D/F pair establishes completion; applicable valid Break D/F establishes Fractured. Missing readings remain missing. Historical records retain their recorded contract.",
        _ => "Actual measured value; blank means unavailable."
    };

    private FlexuralTestSeries? ActiveFlexuralSeries(string materialId)
    {
        if (_flexuralActiveSeries.TryGetValue(materialId, out var key) && _flexuralSeries.TryGetValue(key, out var active) && active.MaterialID == materialId) return active;
        return _flexuralSeries.Values.Where(series => series.MaterialID == materialId && !series.IsDevelopment)
            .OrderByDescending(series => series.CreatedUtc, StringComparer.Ordinal).FirstOrDefault();
    }

    private FlexuralTestSeries NewFlexuralSeries(string materialId)
    {
        var method = CurrentFlexuralMethod();
        return new FlexuralTestSeries
        {
            MaterialID = materialId, Method = method, Equipment = FlexuralSettingsService.CreateEquipment(method),
            TestDate = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Specimens = Enumerable.Range(1, 5).Select(number => NewFlexuralSpecimen(method, number)).ToList()
        };
    }

    private static FlexuralSpecimen NewFlexuralSpecimen(FlexuralMethod method, int number) => method.MethodVersion == "1.1"
        ? new FlexuralSpecimen { SpecimenNumber = number, D1 = method.ModulusTargetD1Mm, D2 = method.ModulusTargetD2Mm,
            RefD = FlexuralCalculationService.NominalReferencePosition(method), StopD = method.NominalStopDisplacementMm, EndD = null, EndF = null,
            PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() }
        : new FlexuralSpecimen { SpecimenNumber = number, PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };

    private bool CanEditFlexuralCell(FlexuralRow row, string? property)
    {
        if (!TryFlexuralSpecimenProperty(property, out var number, out var field)) return false;
        var series = ActiveFlexuralSeries(row.Material.MaterialID);
        var specimen = series?.Specimens.SingleOrDefault(s => s.SpecimenNumber == number);
        return CanEditFlexuralField(series?.Method ?? FlexuralMethod.Extended, specimen?.Outcome ?? FlexuralOutcome.NotTested, field);
    }

    private static bool TryFlexuralSpecimenProperty(string? property, out int number, out string field)
    {
        number = 0; field = "";
        if (property is null || property.Length < 4 || property[0] != 'S' || property[2] != '_' ||
            !int.TryParse(property.AsSpan(1, 1), out number) || number is < 1 or > 5) return false;
        field = property[3..]; return true;
    }

    private static bool CanEditFlexuralField(FlexuralMethod method, FlexuralOutcome outcome, string field)
    {
        if (field == "Outcome") return false;
        if (field is "F1" or "F2" or "MaxF") return true;
        if (method.MethodVersion != "1.1") return false;
        if (field is "BreakD" or "BreakF") return true;
        return field is "RefF" or "MaxD" or "StopF";
    }

    private List<MaterialsPrototypeRow> BuildFlexuralRows(IReadOnlyList<MaterialsPrototypeColumn> columns)
    {
        var visible = GetVisibleNativeMaterialIdsFromCurrentFilters();
        return _nativeMaterialRows.Where(material => visible.Contains(material.MaterialID)).OrderBy(material => material.MaterialID, CanonicalMaterialIdComparer)
            .Select(material =>
            {
                if (!_flexuralRows.TryGetValue(material.MaterialID, out var row) || !ReferenceEquals(row.Material, material))
                    _flexuralRows[material.MaterialID] = row = new FlexuralRow(material);
                var cells = columns.Select(column => FlexuralCellText(row, column.PropertyName)).ToArray();
                return new MaterialsPrototypeRow(row, material.MaterialID, cells, cells.ToArray(), () => true);
            }).ToList();
    }

    private static string FlexuralNumber(double? value) => value?.ToString("0.00", CultureInfo.CurrentCulture) ?? "";

    private static bool IsFlexuralExtendedAnalysisSummaryProperty(string? property) => property is
        "FinalForceAtLimit" or "LoadRetentionAtLimit" or "SurvivalRatePercent";

    private static object? FlexuralExtendedAnalysisValue(FlexuralSeriesSummary summary, string property) => property switch
    {
        "FinalForceAtLimit" => summary.FinalForceAtLimit.Mean,
        "LoadRetentionAtLimit" => summary.LoadRetentionAtLimit.Mean,
        "SurvivalRatePercent" => summary.SurvivalRatePercent,
        _ => null
    };
    private static string FlexuralSurvivalRateDisplay(FlexuralSeriesSummary summary) =>
        summary.SurvivalRatePercent is double rate
            ? $"{rate.ToString("0.00", CultureInfo.CurrentCulture)} ({summary.SurvivalSuccessCount}/{summary.SurvivalDeterminateCount})" : "—";

    private static object? FlexuralRawValue(FlexuralSpecimen specimen, FlexuralMethod method, string field) =>
        method.MethodVersion == "1.0" && (field is "RefD" or "RefF" or "BreakD" or "BreakF")
            ? field switch
            {
                "RefD" when specimen.Outcome == FlexuralOutcome.CompletedAtTarget => specimen.EndD,
                "RefF" when specimen.Outcome == FlexuralOutcome.CompletedAtTarget => specimen.EndF,
                "BreakD" when specimen.Outcome == FlexuralOutcome.Fractured => specimen.EndD,
                "BreakF" when specimen.Outcome == FlexuralOutcome.Fractured => specimen.EndF,
                _ => null
            }
            : typeof(FlexuralSpecimen).GetProperty(field)?.GetValue(specimen);

    private string FlexuralEditorText(FlexuralRow row, string? property)
    {
        // The shared editor tracks actual user modification. Opening/Enter
        // without typing never submits this rounded display over the full-precision raw value.
        return FlexuralCellText(row, property);
    }
    private string FlexuralSortText(FlexuralRow row, string? property)
    {
        var series = ActiveFlexuralSeries(row.Material.MaterialID);
        object? value = null;
        if (property is not null && TryFlexuralSpecimenProperty(property, out var number, out var field))
        {
            var sample = series?.Specimens.SingleOrDefault(s => s.SpecimenNumber == number);
            if (sample is not null)
                value = FlexuralRawValue(sample, series!.Method, field);
        }
        else if (series is not null)
        {
            var s = FlexuralSummary(series);
            if (IsFlexuralExtendedAnalysisSummaryProperty(property))
                value = series.Method.ExtendedAnalysisVersion == 1 ? FlexuralExtendedAnalysisValue(s, property!) : null;
            else
            value = property switch
            {
                "Modulus" => s.Modulus.Mean, "ModulusCv" => s.Modulus.CvPercent,
                "EndpointStress" => s.EndpointStress.Mean,
                "MaximumStress" => s.MaximumStress.Mean, "ExtendedPeakStress" => s.ExtendedPeakStress.Mean,
                "MaximumDeflection" => s.MaximumDeflection.Mean, "MaximumStrain" => s.MaximumStrain.Mean,
                "Strength" => s.ConfirmedStrength.Mean, "BreakStress" => s.BreakStress.Mean, "BreakStrain" => s.BreakStrain.Mean,
                "StopDeflection" => s.StopDeflection.Mean, "StopStress" => s.StopStress.Mean, "StopStrain" => s.StopStrain.Mean,
                "ModulusCount" => s.Modulus.Count, "FractureCount" => s.FractureCount,
                "FractureRate" => s.FractureRatePercent, "ConfirmedPeakRate" => s.ConfirmedPeakRatePercent,
                _ => null
            };
        }
        return value is double numberValue ? numberValue.ToString("G17", CultureInfo.InvariantCulture) : value is int count ? count.ToString(CultureInfo.InvariantCulture) : FlexuralCellText(row, property);
    }

    private FlexuralSeriesSummary FlexuralSummary(FlexuralTestSeries series)
    {
        if (_flexuralSummaryCache.TryGetValue(series.SeriesID, out var cached) && ReferenceEquals(cached.Source, series)) return cached.Summary;
        var summary = FlexuralStatisticsService.Summarize(series);
        _flexuralSummaryCache[series.SeriesID] = (series, summary);
        return summary;
    }

    private string FlexuralCellText(FlexuralRow row, string? property)
    {
        if (property is null) return "";
        var series = ActiveFlexuralSeries(row.Material.MaterialID);
        if (TryFlexuralSpecimenProperty(property, out var number, out var fieldName))
        {
            var displayMethod = series?.Method ?? _flexuralEntryMethod;
            var specimen = series?.Specimens.SingleOrDefault(item => item.SpecimenNumber == number) ?? NewFlexuralSpecimen(displayMethod, number);
            if (fieldName == "Outcome") return series?.Method.MethodVersion == "1.0"
                ? specimen.Outcome.ToString() : FlexuralObservationService.DisplayStatus(specimen, series?.Equipment, displayMethod);
            var value = FlexuralRawValue(specimen, displayMethod, fieldName);
            return value switch
            {
                double numeric => numeric.ToString(fieldName.EndsWith("F", StringComparison.Ordinal) || fieldName is "F1" or "F2" ? "0.##" : "0.00", CultureInfo.CurrentCulture),
                _ => value?.ToString() ?? ""
            };
        }
        if (series is null) return property is "ModulusCount" or "FractureCount" ? "0" : PrototypeCellText(row.Material, property);
        var summary = FlexuralSummary(series);
        if (IsFlexuralExtendedAnalysisSummaryProperty(property))
        {
            if (series.Method.ExtendedAnalysisVersion != 1) return "N/A";
            if (property == "SurvivalRatePercent") return FlexuralSurvivalRateDisplay(summary);
            return FlexuralExtendedAnalysisValue(summary, property) switch
            {
                int count => count.ToString(CultureInfo.CurrentCulture),
                double value => value.ToString(property == "FinalForceAtLimit" ? "0.##" : "0.00", CultureInfo.CurrentCulture),
                _ => "—"
            };
        }
        return property switch
        {
            "ModulusCount" => summary.Modulus.Count.ToString(), "Modulus" => FlexuralEntryPresentationService.Mean(summary.Modulus, "0.0"),
            "ModulusCv" => FlexuralEntryPresentationService.Spread(summary.Modulus, true),
            "EndpointStress" => FlexuralEntryPresentationService.Mean(summary.EndpointStress),
            "MaximumStress" => FlexuralEntryPresentationService.Mean(summary.MaximumStress), "ExtendedPeakStress" => FlexuralEntryPresentationService.Mean(summary.ExtendedPeakStress),
            "MaximumDeflection" => FlexuralEntryPresentationService.Mean(summary.MaximumDeflection), "MaximumStrain" => FlexuralEntryPresentationService.Mean(summary.MaximumStrain),
            "Strength" => FlexuralEntryPresentationService.Mean(summary.ConfirmedStrength), "BreakStress" => FlexuralEntryPresentationService.Mean(summary.BreakStress),
            "StopDeflection" => FlexuralEntryPresentationService.Mean(summary.StopDeflection), "StopStress" => FlexuralEntryPresentationService.Mean(summary.StopStress), "StopStrain" => FlexuralEntryPresentationService.Mean(summary.StopStrain),
            "BreakStrain" => FlexuralEntryPresentationService.Mean(summary.BreakStrain), "FractureCount" => summary.FractureCount.ToString(),
            "FractureRate" => summary.FractureRatePercent?.ToString("0.0", CultureInfo.CurrentCulture) ?? "", "ConfirmedPeakRate" => summary.ConfirmedPeakRatePercent?.ToString("0.0", CultureInfo.CurrentCulture) ?? "",
            "Quality" => summary.QualityStatus,
            _ => PrototypeCellText(row.Material, property)
        };
    }

    private bool ApplyFlexuralChanges(IReadOnlyList<MaterialsPrototypeChange> changes)
    {
        var candidates = new Dictionary<string, FlexuralTestSeries>(StringComparer.Ordinal);
        try
        {
            foreach (var change in changes)
            {
                if (change.Column.IsReadOnly || change.Row.Source is not FlexuralRow row) return false;
                var id = row.Material.MaterialID;
                if (!candidates.ContainsKey(id))
                {
                    var saved = ActiveFlexuralSeries(id);
                    candidates.Add(id, saved is null ? NewFlexuralSeries(id) : JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(saved))!);
                }
            }
            foreach (var change in changes)
            {
                var row = (FlexuralRow)change.Row.Source;
                var candidate = candidates[row.Material.MaterialID];
                if (!TryFlexuralSpecimenProperty(change.Column.PropertyName, out var number, out var fieldName)) return false;
                var specimen = candidate.Specimens.SingleOrDefault(item => item.SpecimenNumber == number);
                if (specimen is null) { specimen = NewFlexuralSpecimen(candidate.Method, number); candidate.Specimens.Add(specimen); }
                if (!CanEditFlexuralField(candidate.Method, specimen.Outcome, fieldName))
                    throw new InvalidOperationException(fieldName is "BreakD" or "BreakF"
                        ? "Historical fracture readings are retained in their saved historical record; fields outside that recorded method remain read-only."
                        : "Historical v1.0 retains its original fields in their saved historical record; fields outside that recorded method remain read-only.");
                var field = typeof(FlexuralSpecimen).GetProperty(fieldName) ?? throw new InvalidOperationException("Unknown specimen field.");
                var reading = ParseFlexuralOptionalNumber(change.NewValue);
                if (ExceedsDisplacementLimit(fieldName, reading))
                    throw new InvalidOperationException("Max D and Break D cannot exceed 20 mm.");
                field.SetValue(specimen, reading);
                // Fracture-first readings establish applicability before their position
                // provenance is accepted. Maximum entry is qualified only afterwards.
                if (candidate.Method.MethodVersion == "1.1")
                    FlexuralObservationService.ApplyCommittedReadings(specimen, candidate.Equipment, candidate.Method);
                FlexuralPositionAcceptanceService.ApplyCommittedEdit(specimen, candidate.Method, fieldName, candidate.Equipment);
                FlexuralMaximumEntryService.ApplyCommittedEdit(specimen, candidate.Method, fieldName, candidate.Equipment);
                if (candidate.Method.MethodVersion == "1.1")
                    FlexuralObservationService.ApplyCommittedReadings(specimen, candidate.Equipment, candidate.Method);
                candidate.SeriesStatus = "In progress";
                // Editing previously approved data always requires fresh publication review.
                candidate.PublicationApproved = false;
            }
            SaveFlexuralCandidates(candidates.Values.ToArray());
            _flexuralStatus.Text = "";
            _flexuralStatus.Visibility = Visibility.Collapsed;
            return true;
        }
        catch (Exception ex) { _flexuralStatus.Text = "Not saved: " + ex.Message + " Correct the input or press Escape."; _flexuralStatus.Visibility = Visibility.Visible; return false; }
    }

    private static bool ExceedsDisplacementLimit(string field, double? reading) =>
        (field is "MaxD" or "BreakD") && reading > 20;

    private static double? ParseFlexuralOptionalNumber(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;
        // Match the accepted torque/measurement contract: either decimal separator,
        // with no thousands separators or mixed/repeated separator interpretation.
        if (!double.TryParse(raw.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            throw new InvalidOperationException("Enter a number or leave the reading blank.");
        if (!double.IsFinite(value) || value < 0) throw new InvalidOperationException("Readings must be finite and non-negative.");
        return value;
    }

    private void SaveFlexuralCandidates(IReadOnlyCollection<FlexuralTestSeries> candidates)
    {
        var summaries = new Dictionary<string, FlexuralSeriesSummary>(StringComparer.Ordinal);
        foreach (var series in candidates)
        {
            if (series.Method.MethodVersion == "1.1")
                foreach (var specimen in series.Specimens)
                    FlexuralObservationService.ApplyCommittedReadings(specimen, series.Equipment, series.Method);
            var summary = FlexuralStatisticsService.Summarize(series);
            series.SeriesStatus = summary.QualityStatus;
            summaries[series.SeriesID] = summary;
        }
        _database.SaveFlexuralSeries(candidates);
        foreach (var series in candidates)
        {
            _flexuralSeries[series.SeriesID] = series;
            _flexuralActiveSeries[series.MaterialID] = series.SeriesID;
            _flexuralSummaryCache[series.SeriesID] = (series, summaries[series.SeriesID]);
        }
        RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: true, refreshDetails: false);
        RefreshMeasurementFooterCounts();
        _flexuralConsumersPending = true;
    }

    private bool TryCommitFlexuralEditor() => _flexuralView?.TryCommitActiveEditor() ?? true;
    private void RefreshFlexuralMeasurements()
    {
        _flexuralView?.SynchronizeFromCanonical("material filters", preserveActiveEditor: true, preserveViewport: true);
        if (_flexuralView is { HasActiveEditor: false } view)
        {
            var columns = FlexuralVisibleColumns();
            var signature = string.Join("|", columns.Select(column => column.Header));
            if (signature != _flexuralRenderedHeaderSignature && view.ReplaceColumnsPreservingState(columns))
                _flexuralRenderedHeaderSignature = signature;
        }

    }

    private bool VerifyFlexuralInputContract()
    {
        var columns = BuildFlexuralColumns();
        return columns.Count == 80 && columns.Count(column => !column.IsReadOnly) == 40 &&
            columns.Skip(54).Take(21).Select(column => column.PropertyName).SequenceEqual(new[] { "Modulus", "Strength", "EndpointStress", "MaximumStress", "ExtendedPeakStress", "MaximumDeflection", "MaximumStrain", "BreakStress", "BreakStrain", "StopDeflection", "StopStress", "StopStrain", "FinalForceAtLimit", "LoadRetentionAtLimit", "SurvivalRatePercent", "ModulusCv", "ModulusCount", "FractureCount", "FractureRate", "ConfirmedPeakRate", "Quality" }) &&
            columns.Skip(54).All(column => column.IsReadOnly) &&
            !columns.Any(column => column.EditorKind == MaterialsPrototypeEditorKind.CheckBox || column.PropertyName?.EndsWith("_PeakConfirmed", StringComparison.Ordinal) == true) &&
            VerifyFlexuralSampleGroupLayout(columns) &&
            columns.TakeLast(5).Select(column => column.PropertyName).SequenceEqual(Enumerable.Range(1, 5).Select(number => $"S{number}_Outcome")) &&
            columns.Single(column => column.PropertyName == "S1_F1").Header == "S1 N 0,5mm" &&
            columns.Single(column => column.PropertyName == "S1_F2").Header == "S1 N 1,5mm" &&
            columns.Single(column => column.PropertyName == "S1_RefF").Header == "S1 N 5,97" &&
            FlexuralEntryPresentationService.ForceHeader(FlexuralMethod.Extended with { NominalStopDisplacementMm = 20 }, "StopF") == "End F N 20mm" &&
            !columns.Any(column => TryFlexuralSpecimenProperty(column.PropertyName, out _, out var field) && field is "D1" or "D2" or "RefD" or "EndD" or "StopD") &&
            !columns.Any(column => column.PropertyName?.Contains("PositionsConfirmed", StringComparison.Ordinal) == true) &&
            !ExceedsDisplacementLimit("MaxD", 20) && ExceedsDisplacementLimit("MaxD", 20.01) &&
            ExceedsDisplacementLimit("BreakD", 20.01) && !ExceedsDisplacementLimit("MaxF", 100) &&
            ParseFlexuralOptionalNumber("2,5") == 2.5 && ParseFlexuralOptionalNumber("2.5") == 2.5 &&
            columns.Select(PrototypeColumnKey).Distinct(StringComparer.Ordinal).Count() == columns.Count &&
            Enumerable.Range(1, 5).All(i => columns.Any(column => column.PropertyName == $"S{i}_F1") &&
                columns.Any(column => column.PropertyName == $"S{i}_F2")) &&
            CanEditFlexuralField(FlexuralMethod.Extended, FlexuralOutcome.CompletedAtReference, "BreakF") &&
            CanEditFlexuralField(FlexuralMethod.Extended, FlexuralOutcome.Fractured, "BreakF") &&
            !CanEditFlexuralField(FlexuralMethod.Default, FlexuralOutcome.Fractured, "RefF") &&
            NewFlexuralSeries("VERIFY").Method.MethodVersion == "1.1" &&
            _flexuralView is not null && AutomationProperties.GetAutomationId(_flexuralView) == "FlexuralMeasurementsGrid" &&
            MaterialsRenderingPrototypeView.RunEditorFocusContractVerification() && MaterialsRenderingPrototypeView.RunFlexibleNavigationContractVerification() &&
            MaterialsRenderingPrototypeView.RunConditionalReadOnlyContractVerification() && MaterialsRenderingPrototypeView.RunFrozenWorkflowContractVerification();
    }

    private static bool VerifyFlexuralSampleGroupLayout(List<MaterialsPrototypeColumn> columns)
    {
        // Reproduce old layouts with misplaced/resized spacers and retired checkbox keys.
        var saved = columns.Where(column => column.CellKind != FastGridCellKind.Spacer)
            .Select((column, index) => new WorkflowColumnLayout(PrototypeColumnKey(column), column.Width + 7, index)).ToList();
        for (var sample = 1; sample <= 5; sample++)
        {
            saved.Insert(sample, new WorkflowColumnLayout($"binding:S{sample}_PeakConfirmed", 65, sample));
            saved.Add(new WorkflowColumnLayout($"header:Sample {sample}", sample * 100, saved.Count));
        }
        saved = saved.Select((item, index) => item with { DisplayIndex = index }).ToList();
        var arranged = ArrangeFlexuralSampleGroups(columns, saved);
        if (arranged.Count != columns.Count || arranged.Select(PrototypeColumnKey).Distinct().Count() != columns.Count)
            return false;
        for (var sample = 1; sample <= 5; sample++)
        {
            var start = arranged.FindIndex(column => column.Header == $"Sample {sample}");
            if (start < 0 || arranged[start].CellKind != FastGridCellKind.Spacer || arranged[start].Width != 12 ||
                !arranged[start].IsReadOnly || arranged[start].PropertyName is not null) return false;
            var fields = arranged.Skip(start + 1).Take(8).ToList();
            if (fields.Any(column => !TryFlexuralSpecimenProperty(column.PropertyName, out var number, out _) ||
                number != sample || column.IsReadOnly)) return false;
            if (sample < 5 && arranged[start + 9].Header != $"Sample {sample + 1}") return false;
        }
        if (arranged.Where(column => column.CellKind != FastGridCellKind.Spacer).Any(column =>
                column.Width != columns.Single(original => PrototypeColumnKey(original) == PrototypeColumnKey(column)).Width + 7))
            return false;
        var nextLayout = arranged.Select((column, index) => new WorkflowColumnLayout(PrototypeColumnKey(column), column.Width, index)).ToList();
        return ArrangeFlexuralSampleGroups(columns, nextLayout).SequenceEqual(arranged);
    }
}
