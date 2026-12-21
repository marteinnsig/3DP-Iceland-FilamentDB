using System.Diagnostics;
using System.Globalization;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using FilamentDbApp.Services;

namespace FilamentDbApp;

public partial class MainWindow
{
    // Version 5 upgrades v4 layouts saved before Shrinkage was added.
    private const int FastMaterialsLayoutContractVersion = 5;
    private static readonly IComparer<string> CanonicalMaterialIdComparer =
        Comparer<string>.Create(CompareCanonicalMaterialIds);

    private static int CompareCanonicalMaterialIds(string? left, string? right)
    {
        var leftText = left?.Trim() ?? string.Empty;
        var rightText = right?.Trim() ?? string.Empty;
        var leftMatch = System.Text.RegularExpressions.Regex.Match(
            leftText,
            @"^(?<prefix>.*?)(?<number>\d+)$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        var rightMatch = System.Text.RegularExpressions.Regex.Match(
            rightText,
            @"^(?<prefix>.*?)(?<number>\d+)$",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
        if (!leftMatch.Success || !rightMatch.Success)
            return StringComparer.OrdinalIgnoreCase.Compare(leftText, rightText);

        var prefixComparison = StringComparer.OrdinalIgnoreCase.Compare(
            leftMatch.Groups["prefix"].Value,
            rightMatch.Groups["prefix"].Value);
        if (prefixComparison != 0) return prefixComparison;

        var leftNumber = leftMatch.Groups["number"].Value.TrimStart('0');
        var rightNumber = rightMatch.Groups["number"].Value.TrimStart('0');
        if (leftNumber.Length == 0) leftNumber = "0";
        if (rightNumber.Length == 0) rightNumber = "0";
        var lengthComparison = leftNumber.Length.CompareTo(rightNumber.Length);
        if (lengthComparison != 0) return lengthComparison;
        var numberComparison = StringComparer.Ordinal.Compare(leftNumber, rightNumber);
        return numberComparison != 0
            ? numberComparison
            : StringComparer.OrdinalIgnoreCase.Compare(leftText, rightText);
    }

    private static List<MaterialsPrototypeColumn> BuildFastMeasurementIdentityColumns() =>
    [
        FastMeasurementColumn("Material ID", 90, "MaterialID", true),
        FastMeasurementColumn("Manufacturer", 130, "Manufacturer", true),
        FastMeasurementColumn("Product Line", 130, "ProductLine", true),
        FastMeasurementColumn("Marketing Name", 140, "MarketingName", true),
        FastMeasurementColumn("Base Material", 110, "BaseMaterial", true),
        FastMeasurementColumn("Category", 110, "MaterialCategory", true),
        FastMeasurementColumn("Variant / Finish", 120, "VariantFinish", true),
        FastMeasurementColumn("Reinforcement", 110, "Reinforcement", true),
        FastMeasurementColumn("Color", 90, "Color", true)
    ];

    private static MaterialsPrototypeColumn FastMeasurementColumn(
        string header,
        double width,
        string? propertyName,
        bool isReadOnly,
        FastGridCellKind cellKind = FastGridCellKind.Standard) =>
        new(
            header,
            width,
            propertyName,
            isReadOnly,
            MaterialsPrototypeEditorKind.Text,
            Array.Empty<string>(),
            cellKind);

    private MaterialsRenderingPrototypeView? _embeddedMaterialsPrototypeView;
    private readonly ObservableCollection<string> _fastManufacturerChoices = new();
    private readonly ObservableCollection<string> _fastBaseMaterialChoices = new();
    private bool _fastMaterialsCloseGuardAttached;

    private void ActivateDefaultFastMaterialsView()
    {
        ActivateFastMaterialsView();
    }

    private void ActivateFastMaterialsView()
    {
        if (_embeddedMaterialsPrototypeView is not null) return;
        _embeddedMaterialsPrototypeView = CreateMaterialsRenderingPrototypeView(directCanonicalEditing: true);
        FastMaterialsViewHost.Content = _embeddedMaterialsPrototypeView;
        FastMaterialsViewHost.Visibility = Visibility.Visible;
        if (_lastSelectedNativeMaterial is not null)
        {
            var savedSelection = _lastSelectedNativeMaterial;
            var savedSelectionApplied = false;
            _embeddedMaterialsPrototypeView.Loaded += (_, _) =>
            {
                if (savedSelectionApplied) return;
                savedSelectionApplied = true;
                _embeddedMaterialsPrototypeView.Dispatcher.BeginInvoke(
                    System.Windows.Threading.DispatcherPriority.Loaded,
                    () =>
                    {
                        _embeddedMaterialsPrototypeView.SelectCanonicalSource(
                            savedSelection,
                            ensureVisible: false);
                        _embeddedMaterialsPrototypeView.Dispatcher.BeginInvoke(
                            System.Windows.Threading.DispatcherPriority.ApplicationIdle,
                            _embeddedMaterialsPrototypeView.ResetViewportToOrigin);
                    });
            };
        }
        if (!_fastMaterialsCloseGuardAttached)
        {
            Closing += MainWindow_FastMaterialsViewClosing;
            _fastMaterialsCloseGuardAttached = true;
        }
    }

    private void ResetFastMaterialsColumns_Click(object sender, RoutedEventArgs e)
    {
        var prompt = BuildResetMaterialsColumnsPrompt();
        var confirmed = ShowSafeDeleteConfirmation(
            prompt.Caption,
            prompt.Message);
        if (!confirmed) return;

        _workflowPreferencesService.ClearFastMaterialsGridLayout();
        _embeddedMaterialsPrototypeView?.ResetLayout(BuildFastMaterialsColumns());
        ShowTransientStatus("Materials columns reset to defaults.");
    }

    private void MainWindow_FastMaterialsViewClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (_embeddedMaterialsPrototypeView is not null &&
            !_embeddedMaterialsPrototypeView.ConfirmCanClose())
        {
            e.Cancel = true;
        }
    }

    private MaterialsRenderingPrototypeView CreateMaterialsRenderingPrototypeView(bool directCanonicalEditing)
    {
        var columns = BuildFastMaterialsColumns();
        var savedLayout = _workflowPreferencesService.GetFastMaterialsGridLayout();
        var savedVersion = _workflowPreferencesService.GetFastMaterialsLayoutContractVersion();
        var migrationRequired = RequiresFastMaterialsLayoutMigration(savedLayout, savedVersion);
        var migratedLayout = migrationRequired
            ? savedVersion < 4
                ? MigrateFastMaterialsCoverageColumnLayout(columns, savedLayout)
                : MigrateFastMaterialsShrinkageColumnLayout(columns, savedLayout)
            : savedLayout;
        if (migrationRequired)
        {
            _workflowPreferencesService.SetFastMaterialsGridLayout(migratedLayout);
            _workflowPreferencesService.SetFastMaterialsLayoutContractVersion(FastMaterialsLayoutContractVersion);
        }
        columns = ApplyFastMaterialsLayout(columns, migratedLayout);

        var rows = BuildMaterialsPrototypeRows(columns);

        return new MaterialsRenderingPrototypeView(
            columns,
            rows,
            ApplyMaterialsPrototypeChanges,
            layout => _workflowPreferencesService.SetFastMaterialsGridLayout(layout),
            BuildMaterialsPrototypeRows,
            SelectMaterialsPrototypeRow,
            directCanonicalEditing);
    }

    private List<MaterialsPrototypeColumn> BuildFastMaterialsColumns()
    {
        RefreshFastManufacturerChoices();
        RefreshFastBaseMaterialChoices();
        return
        AssignStablePrototypeLayoutKeys(
        [
            FastMaterialsColumn("Material ID", 90, "MaterialID", true),
            FastMaterialsColumn("Manufacturer", 170, "Manufacturer", false,
                MaterialsPrototypeEditorKind.ComboBox, _fastManufacturerChoices),
            FastMaterialsColumn("Product Line", 140, "ProductLine", false),
            FastMaterialsColumn("Marketing Name", 160, "MarketingName", false),
            FastMaterialsColumn("Base Material", 130, "BaseMaterial", false,
                MaterialsPrototypeEditorKind.ComboBox, _fastBaseMaterialChoices),
            FastMaterialsColumn("Category", 120, "MaterialCategory", true),
            FastMaterialsColumn("Variant / Finish", 130, "VariantFinish", false),
            FastMaterialsColumn("Reinforcement", 120, "Reinforcement", false),
            FastMaterialsColumn("Color", 100, "Color", false),
            FastMaterialsColumn("Tested Status", 120, "TestedStatus", true),
            FastMaterialsColumn("In Tensile", 90, "InTensile", true),
            FastMaterialsColumn("In Impact", 90, "InImpact", true),
            FastMaterialsColumn("In Stiffness", 95, "InStiffness", true),
            FastMaterialsColumn("In Heat", 85, "InHeat", true),
            FastMaterialsColumn("In Flexible", 90, "InFlexible", true),
            FastMaterialsColumn("In Izod", 85, "InIzod", true),
            FastMaterialsColumn("In Charpy", 90, "InCharpy", true),
            FastMaterialsColumn("In Torsion", 95, "InTorsion", true),
            FastMaterialsColumn("In Flexural", 95, "InFlexural", true),
            FastMaterialsColumn("In Shrinkage", 100, "InShrinkage", true),
            FastMaterialsColumn("Notes", 220, "Notes", false),
            FastMaterialsColumn("Website Display Name", 240, "WebsiteDisplayName", true),
            FastMaterialsColumn("Manufacturer Website", 260, "ManufacturerWebsite", false),
            FastMaterialsColumn("YouTube Review URL", 260, "YouTubeReviewUrl", false),
            FastMaterialsColumn("Video", 80, "Video", true),
            FastMaterialsColumn("Spool Weight g / spool", 110, "SpoolWeightG", false),
            FastMaterialsColumn("Purchase Price", 110, "PurchasePriceAmount", false),
            FastMaterialsColumn("Currency", 90, "PurchaseCurrency", false, MaterialsPrototypeEditorKind.ComboBox,
                ["ISK", "USD", "EUR", "GBP", "DKK", "SEK", "NOK"]),
            FastMaterialsColumn("MSRP Amount", 105, "MsrpAmount", false),
            FastMaterialsColumn("MSRP Currency", 105, "MsrpCurrency", false, MaterialsPrototypeEditorKind.ComboBox,
                ["USD", "ISK", "EUR", "GBP"]),
            FastMaterialsColumn("MSRP USD", 95, "MsrpUsd", true),
            FastMaterialsColumn("MSRP USD/kg", 105, "MsrpUsdPerKg", true),
            FastMaterialsColumn("Landed Cost", 105, "LandedCostAmount", false),
            FastMaterialsColumn("Landed Currency", 115, "LandedCostCurrency", false, MaterialsPrototypeEditorKind.ComboBox,
                ["USD", "ISK", "EUR", "GBP"]),
            FastMaterialsColumn("Landed USD", 95, "LandedCostUsd", true),
            FastMaterialsColumn("Landed USD/kg", 115, "LandedCostUsdPerKg", true),
            FastMaterialsColumn("Inventory ID", 120, "InventoryId", false),
            FastMaterialsColumn("Inventory Status", 120, "InventoryStatus", false, MaterialsPrototypeEditorKind.ComboBox,
                ["Unopened", "Opened", "Empty"]),
            FastMaterialsColumn("Inventory Qty", 90, "Quantity", true),
            FastMaterialsColumn("Remaining Weight g / spool", 130, "RemainingWeightG", false),
            FastMaterialsColumn("Storage Location", 140, "StorageLocation", false),
            FastMaterialsColumn("Purchase ID", 120, "PurchaseId", false),
            FastMaterialsColumn("Purchased From", 150, "PurchasedFrom", false),
            FastMaterialsColumn("Supplier URL", 190, "SupplierUrl", false),
            FastMaterialsColumn("Manufacturer SKU", 140, "ManufacturerSku", false),
            FastMaterialsColumn("Batch Number", 120, "BatchNumber", false),
            FastMaterialsColumn("Purchase Date", 110, "PurchaseDate", false),
            FastMaterialsColumn("Order Number", 130, "OrderNumber", false),
            FastMaterialsColumn("Shipping", 100, "ShippingAmount", false),
            FastMaterialsColumn("VAT", 90, "VatAmount", false),
            FastMaterialsColumn("Price Checked", 110, "PriceCheckedDate", false),
            FastMaterialsColumn("Public reports", 95, "PublishPublicReports", false, MaterialsPrototypeEditorKind.CheckBox),
            FastMaterialsColumn("Public test details", 115, "PublishPublicTestDetails", false, MaterialsPrototypeEditorKind.CheckBox),
            FastMaterialsColumn("Archived / exclude from website export", 190, "IsArchived", false,
                MaterialsPrototypeEditorKind.CheckBox),
            FastMaterialsColumn("Thumbnail Filename", 170, "ThumbnailFilename", false),
            FastMaterialsColumn("Sort Order", 90, "SortOrder", true),
            FastMaterialsColumn("Source Priority", 130, "SourcePriority", true),
            FastMaterialsColumn("Material Key", 260, "MaterialKey", true),
            FastMaterialsColumn("Validation", 180, "ValidationSummary", true)
        ]);
    }

    private void RefreshFastManufacturerChoices()
    {
        var choices = _database.LoadManufacturers()
            .Where(row => row.IsActive)
            .Select(row => row.Name.Trim())
            .Concat(_nativeMaterialRows.Select(row => row.Manufacturer?.Trim() ?? string.Empty))
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        _fastManufacturerChoices.Clear();
        foreach (var choice in choices) _fastManufacturerChoices.Add(choice);
    }

    private void BindMaterialToSelectedManufacturer(NativeMaterialRow material, string selectedName)
    {
        var matches = _database.LoadManufacturers()
            .Where(row =>
                row.IsActive &&
                string.Equals(row.Name.Trim(), selectedName.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();
        material.ManufacturerId = matches.Count == 1 ? matches[0].ManufacturerId : null;
        material.Manufacturer = matches.Count == 1 ? matches[0].Name : selectedName;
    }

    private void RefreshFastBaseMaterialChoices()
    {
        var choices = _nativeBaseMaterialRows
            .Select(row => row.BaseMaterial.Trim())
            .Concat(_nativeMaterialRows.Select(row => row.BaseMaterial?.Trim() ?? string.Empty))
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
        _fastBaseMaterialChoices.Clear();
        foreach (var choice in choices) _fastBaseMaterialChoices.Add(choice);
    }

    private void PrepareBaseMaterialChoicesForNewMaterial()
    {
        // The long-lived owner-drawn Materials view holds this ObservableCollection.
        // Refresh it before the new row receives focus so catalog additions are
        // available to its editor without restarting the application.
        RefreshFastBaseMaterialChoices();
    }

    private void BindMaterialToSelectedBaseMaterial(NativeMaterialRow material, string selectedName)
    {
        var matches = _nativeBaseMaterialRows.Where(row =>
                string.Equals(
                    row.BaseMaterial.Trim(),
                    selectedName.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            .ToList();
        material.BaseMaterialId = matches.Count == 1 ? matches[0].BaseMaterialId : null;
        material.BaseMaterial = matches.Count == 1 ? matches[0].BaseMaterial : selectedName;
    }

    private static MaterialsPrototypeColumn FastMaterialsColumn(
        string header,
        double width,
        string propertyName,
        bool isReadOnly,
        MaterialsPrototypeEditorKind editorKind = MaterialsPrototypeEditorKind.Text,
        IReadOnlyList<string>? choices = null) =>
        new(
            header,
            width,
            propertyName,
            isReadOnly,
            editorKind,
            choices ?? Array.Empty<string>());

    private static bool RequiresExplicitSameValueCommit(MaterialsPrototypeColumn column) =>
        column.EditorKind == MaterialsPrototypeEditorKind.ComboBox &&
        (string.Equals(
             column.PropertyName,
             nameof(NativeMaterialRow.Manufacturer),
             StringComparison.Ordinal) ||
         string.Equals(
             column.PropertyName,
             nameof(NativeMaterialRow.BaseMaterial),
             StringComparison.Ordinal));

    private void SelectMaterialsPrototypeRow(object source)
    {
        if (source is not NativeMaterialRow row) return;
        foreach (var materialRow in _nativeMaterialRows)
        {
            materialRow.IsCurrentSelection = ReferenceEquals(materialRow, row);
        }
        _lastSelectedNativeMaterial = row;
        _workflowPreferencesService.SetLastSelectedMaterialId(row.MaterialID);
        NativeMaterialSelectionText.Text = $"Selected MaterialID: {row.MaterialID}";
        ShowNativeMaterialDetails(row);
    }

    private List<MaterialsPrototypeRow> BuildMaterialsPrototypeRows(
        IReadOnlyList<MaterialsPrototypeColumn> columns)
    {
        var visibleMaterialIds = GetVisibleNativeMaterialIdsFromCurrentFilters();
        return _nativeMaterialRows
            .Where(row => visibleMaterialIds.Contains(row.MaterialID))
            .OrderBy(row => row.MaterialID, CanonicalMaterialIdComparer)
            .Select(row =>
            {
                var cells = columns.Select(column => PrototypeCellText(row, column.PropertyName)).ToArray();
                return new MaterialsPrototypeRow(row, row.MaterialID, cells, cells.ToArray(), () => row.IsRowValid);
            })
            .ToList();
    }

    private static List<MaterialsPrototypeColumn> ApplyFastMaterialsLayout(
        List<MaterialsPrototypeColumn> columns,
        IReadOnlyList<WorkflowColumnLayout> savedLayout)
    {
        if (savedLayout.Count == 0) return columns;
        var legacyDuplicateKeyPresent = columns
            .Where(column => column.LayoutKey?.Contains('#', StringComparison.Ordinal) == true)
            .Select(PrototypeColumnBaseKey)
            .Distinct(StringComparer.Ordinal)
            .Any(baseKey => savedLayout.Any(item => string.Equals(item.Key, baseKey, StringComparison.Ordinal)));
        if (legacyDuplicateKeyPresent)
        {
            // Layouts written before duplicate columns received stable identities
            // cannot place individual spacer columns safely. Fall back once to the
            // canonical order; the next layout write uses the new unique keys.
            return columns;
        }
        var savedByKey = savedLayout
            .Where(item => item.DisplayIndex < columns.Count)
            .ToDictionary(item => item.Key, StringComparer.Ordinal);

        var resized = columns
            .Select((column, originalIndex) =>
            {
                var key = PrototypeColumnKey(column);
                return savedByKey.TryGetValue(key, out var saved)
                    ? (Column: column with { Width = saved.Width }, OriginalIndex: originalIndex, SavedIndex: saved.DisplayIndex)
                    : (Column: column, OriginalIndex: originalIndex, SavedIndex: int.MaxValue);
            })
            .OrderBy(item => item.SavedIndex)
            .ThenBy(item => item.OriginalIndex)
            .Select(item => item.Column)
            .ToList();
        return resized.Count == columns.Count ? resized : columns;
    }

    private static IReadOnlyList<WorkflowColumnLayout> MigrateFastMaterialsCoverageColumnLayout(
        IReadOnlyList<MaterialsPrototypeColumn> columns,
        IReadOnlyList<WorkflowColumnLayout> savedLayout)
    {
        const string stiffnessKey = "binding:InStiffness";
        const string heatKey = "binding:InHeat";
        const string flexibleKey = "binding:InFlexible";
        if (savedLayout.Count == 0) return savedLayout;

        var stiffness = savedLayout.FirstOrDefault(item =>
            string.Equals(item.Key, stiffnessKey, StringComparison.Ordinal));
        var heatColumn = columns.FirstOrDefault(column =>
            string.Equals(PrototypeColumnKey(column), heatKey, StringComparison.Ordinal));
        if (stiffness is null || heatColumn is null)
            return InsertFastMaterialsTorsionFlexuralCoverage(columns, savedLayout);

        var heatWidth = savedLayout.FirstOrDefault(item =>
            string.Equals(item.Key, heatKey, StringComparison.Ordinal))?.Width ?? heatColumn.Width;
        var orderedWithoutCoverage = savedLayout
            .Where(item =>
                !string.Equals(item.Key, heatKey, StringComparison.Ordinal) &&
                !string.Equals(item.Key, flexibleKey, StringComparison.Ordinal))
            .OrderBy(item => item.DisplayIndex)
            .ToList();
        var stiffnessIndex = orderedWithoutCoverage.FindIndex(item =>
            string.Equals(item.Key, stiffnessKey, StringComparison.Ordinal));
        if (stiffnessIndex < 0) return InsertFastMaterialsTorsionFlexuralCoverage(columns, savedLayout);

        orderedWithoutCoverage.Insert(stiffnessIndex + 1,
            new WorkflowColumnLayout(heatKey, heatWidth, stiffnessIndex + 1));
        var flexibleColumn = columns.FirstOrDefault(column =>
            string.Equals(PrototypeColumnKey(column), flexibleKey, StringComparison.Ordinal));
        if (flexibleColumn is not null)
        {
            var flexibleWidth = savedLayout.FirstOrDefault(item =>
                string.Equals(item.Key, flexibleKey, StringComparison.Ordinal))?.Width ?? flexibleColumn.Width;
            orderedWithoutCoverage.Insert(stiffnessIndex + 2,
                new WorkflowColumnLayout(flexibleKey, flexibleWidth, stiffnessIndex + 2));
        }
        foreach (var key in new[] { "binding:InCharpy", "binding:InIzod" })
        {
            var column = columns.FirstOrDefault(item => PrototypeColumnKey(item) == key);
            if (column is null) continue;
            var width = savedLayout.FirstOrDefault(item => item.Key == key)?.Width ?? column.Width;
            orderedWithoutCoverage.RemoveAll(item => item.Key == key);
            var flexibleIndex = orderedWithoutCoverage.FindIndex(item => item.Key == flexibleKey);
            orderedWithoutCoverage.Insert(Math.Max(0, flexibleIndex + 1), new WorkflowColumnLayout(key, width, 0));
        }
        return InsertFastMaterialsTorsionFlexuralCoverage(columns,
            orderedWithoutCoverage.Select((item, index) => item with { DisplayIndex = index }).ToList());
    }

    private static bool RequiresFastMaterialsLayoutMigration(
        IReadOnlyList<WorkflowColumnLayout> savedLayout, int savedVersion) =>
        savedVersion < FastMaterialsLayoutContractVersion ||
        (savedLayout.Count > 0 && !savedLayout.Any(item => item.Key == "binding:InShrinkage"));

    private static IReadOnlyList<WorkflowColumnLayout> MigrateFastMaterialsShrinkageColumnLayout(
        IReadOnlyList<MaterialsPrototypeColumn> columns,
        IReadOnlyList<WorkflowColumnLayout> savedLayout)
    {
        const string key = "binding:InShrinkage";
        if (savedLayout.Count == 0) return savedLayout;
        var column = columns.First(item => PrototypeColumnKey(item) == key);
        var width = savedLayout.FirstOrDefault(item => item.Key == key)?.Width ?? column.Width;
        var ordered = savedLayout.Where(item => item.Key != key).OrderBy(item => item.DisplayIndex).ToList();
        var anchorIndex = ordered.FindIndex(item => item.Key == "binding:InFlexural");
        if (anchorIndex < 0) anchorIndex = ordered.FindIndex(item => item.Key == "binding:InTorsion");
        if (anchorIndex < 0) anchorIndex = ordered.FindIndex(item => item.Key == "binding:InCharpy");
        var notesIndex = ordered.FindIndex(item => item.Key == "binding:Notes");
        var insertionIndex = anchorIndex >= 0 ? anchorIndex + 1 : notesIndex >= 0 ? notesIndex : ordered.Count;
        ordered.Insert(insertionIndex, new WorkflowColumnLayout(key, width, insertionIndex));
        return ordered.Select((item, index) => item with { DisplayIndex = index }).ToList();
    }

    private static IReadOnlyList<WorkflowColumnLayout> InsertFastMaterialsTorsionFlexuralCoverage(
        IReadOnlyList<MaterialsPrototypeColumn> columns,
        IReadOnlyList<WorkflowColumnLayout> savedLayout)
    {
        var ordered = savedLayout.OrderBy(item => item.DisplayIndex).ToList();
        var anchor = "binding:InCharpy";
        foreach (var key in new[] { "binding:InTorsion", "binding:InFlexural", "binding:InShrinkage" })
        {
            var column = columns.FirstOrDefault(item => PrototypeColumnKey(item) == key);
            if (column is null) continue;
            var width = ordered.FirstOrDefault(item => item.Key == key)?.Width ?? column.Width;
            ordered.RemoveAll(item => item.Key == key);
            var anchorIndex = ordered.FindIndex(item => item.Key == anchor);
            var notesIndex = ordered.FindIndex(item => item.Key == "binding:Notes");
            var insertionIndex = anchorIndex >= 0 ? anchorIndex + 1 : notesIndex >= 0 ? notesIndex : ordered.Count;
            ordered.Insert(insertionIndex,
                new WorkflowColumnLayout(key, width, 0));
            anchor = key;
        }
        return ordered
            .Select((item, index) => item with { DisplayIndex = index })
            .ToList();
    }

    private static string PrototypeColumnKey(MaterialsPrototypeColumn column) =>
        column.LayoutKey ?? PrototypeColumnBaseKey(column);

    private static string PrototypeColumnBaseKey(MaterialsPrototypeColumn column) =>
        !string.IsNullOrWhiteSpace(column.PropertyName)
            ? $"binding:{column.PropertyName}"
            : $"header:{column.Header}";

    private static List<MaterialsPrototypeColumn> AssignStablePrototypeLayoutKeys(
        List<MaterialsPrototypeColumn> columns)
    {
        var totals = columns
            .GroupBy(PrototypeColumnBaseKey, StringComparer.Ordinal)
            .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
        var occurrences = new Dictionary<string, int>(StringComparer.Ordinal);

        return columns.Select(column =>
        {
            var baseKey = PrototypeColumnBaseKey(column);
            occurrences.TryGetValue(baseKey, out var occurrence);
            occurrence++;
            occurrences[baseKey] = occurrence;
            return column with
            {
                LayoutKey = totals[baseKey] > 1
                    ? $"{baseKey}#{occurrence}"
                    : baseKey
            };
        }).ToList();
    }

    private bool ApplyMaterialsPrototypeChanges(IReadOnlyList<MaterialsPrototypeChange> changes)
    {
        if (changes.Count == 0) return true;
        var canonicalDateChanges = new Dictionary<MaterialsPrototypeChange, string>();
        foreach (var change in changes.Where(change => IsFastMaterialsDateProperty(change.Column.PropertyName)))
        {
            if (ApplicationDateCodec.TryCanonicalizeUserInput(
                    change.NewValue,
                    CultureInfo.CurrentCulture,
                    out var canonicalDate))
            {
                canonicalDateChanges[change] = canonicalDate;
                continue;
            }

            ShowTransientStatus(
                $"{change.Column.Header} was not saved. Enter {CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern} or yyyy-MM-dd.");
            return false;
        }

        foreach (var change in changes)
        {
            var changedValue = canonicalDateChanges.GetValueOrDefault(change, change.NewValue);
            object value = change.Column.EditorKind == MaterialsPrototypeEditorKind.CheckBox
                ? changedValue == "✓"
                : changedValue;
            SetPropertyValue(change.Row.Source, change.Column.PropertyName!, value);
            if (change.Row.Source is NativeMaterialRow material &&
                string.Equals(
                    change.Column.PropertyName,
                    nameof(NativeMaterialRow.Manufacturer),
                    StringComparison.Ordinal))
            {
                BindMaterialToSelectedManufacturer(material, change.NewValue);
            }
            if (change.Row.Source is NativeMaterialRow baseMaterialSource &&
                string.Equals(
                    change.Column.PropertyName,
                    nameof(NativeMaterialRow.BaseMaterial),
                    StringComparison.Ordinal))
            {
                BindMaterialToSelectedBaseMaterial(baseMaterialSource, change.NewValue);
            }
        }

        RefreshMaterialPricingDerivedSnapshotCells(changes);

        MarkNativeMaterialsDirty();
        QueueNativeMaterialEditRefresh();
        return true;
    }

    private void RefreshMaterialPricingDerivedSnapshotCells(
        IReadOnlyList<MaterialsPrototypeChange> changes)
    {
        var pricingRows = changes
            .Where(change => IsMaterialPricingDependencyProperty(change.Column.PropertyName))
            .Select(change => change.Row)
            .Where(row => row.Source is NativeMaterialRow)
            .Distinct()
            .ToList();
        if (pricingRows.Count == 0) return;

        foreach (var prototypeRow in pricingRows)
        {
            var material = (NativeMaterialRow)prototypeRow.Source;
            ApplyMaterialPricingCalculations(material);
        }
    }

    private static bool IsMaterialPricingDependencyProperty(string? propertyName) =>
        propertyName is nameof(NativeMaterialRow.MsrpAmount) or
            nameof(NativeMaterialRow.MsrpCurrency) or
            nameof(NativeMaterialRow.LandedCostAmount) or
            nameof(NativeMaterialRow.LandedCostCurrency) or
            nameof(NativeMaterialRow.SpoolWeightG);

    private static void RefreshPrototypeRowFromSource(
        MaterialsPrototypeRow row,
        IReadOnlyList<MaterialsPrototypeColumn> columns)
    {
        for (var columnIndex = 0; columnIndex < columns.Count; columnIndex++)
        {
            row.Cells[columnIndex] = PrototypeCellText(
                row.Source,
                columns[columnIndex].PropertyName);
        }
    }

    private bool RunMaterialPricingImmediateRefreshContractVerification()
    {
        var columns = new List<MaterialsPrototypeColumn>
        {
            FastMaterialsColumn("Spool Weight", 100, nameof(NativeMaterialRow.SpoolWeightG), false),
            FastMaterialsColumn("MSRP Amount", 100, nameof(NativeMaterialRow.MsrpAmount), false),
            FastMaterialsColumn("MSRP Currency", 100, nameof(NativeMaterialRow.MsrpCurrency), false),
            FastMaterialsColumn("MSRP USD", 100, nameof(NativeMaterialRow.MsrpUsd), true),
            FastMaterialsColumn("MSRP USD/kg", 100, nameof(NativeMaterialRow.MsrpUsdPerKg), true),
            FastMaterialsColumn("Landed Cost", 100, nameof(NativeMaterialRow.LandedCostAmount), false),
            FastMaterialsColumn("Landed Currency", 100, nameof(NativeMaterialRow.LandedCostCurrency), false),
            FastMaterialsColumn("Landed USD", 100, nameof(NativeMaterialRow.LandedCostUsd), true),
            FastMaterialsColumn("Landed USD/kg", 100, nameof(NativeMaterialRow.LandedCostUsdPerKg), true)
        };
        var material = new NativeMaterialRow
        {
            MaterialID = "VERIFY-V62-PRICING",
            SpoolWeightG = "1000",
            MsrpAmount = "30",
            MsrpCurrency = "usd",
            LandedCostAmount = "25",
            LandedCostCurrency = "usd",
            Notes = "UNCHANGED-PRICING-PROBE"
        };
        var cells = columns.Select(column => PrototypeCellText(material, column.PropertyName)).ToArray();
        var row = new MaterialsPrototypeRow(
            material,
            material.MaterialID,
            cells,
            cells.ToArray(),
            () => true);

        material.LandedCostAmount = "50";
        var landedChange = new MaterialsPrototypeChange(
            row,
            columns[5],
            5,
            "25",
            "50");
        RefreshMaterialPricingDerivedSnapshotCells([landedChange]);
        RefreshPrototypeRowFromSource(row, columns);
        var landedCommitReady =
            material.LandedCostUsd == "50.00" &&
            material.LandedCostUsdPerKg == "50.00" &&
            row.Cells[7] == "50.00" &&
            row.Cells[8] == "50.00";

        material.SpoolWeightG = "500";
        var weightChange = new MaterialsPrototypeChange(
            row,
            columns[0],
            0,
            "1000",
            "500");
        RefreshMaterialPricingDerivedSnapshotCells([weightChange]);
        RefreshPrototypeRowFromSource(row, columns);
        return landedCommitReady &&
               material.MsrpCurrency == "USD" &&
               material.LandedCostCurrency == "USD" &&
               material.MsrpUsd == "30.00" &&
               material.MsrpUsdPerKg == "60.00" &&
               material.LandedCostUsd == "50.00" &&
               material.LandedCostUsdPerKg == "100.00" &&
               row.Cells[3] == "30.00" &&
               row.Cells[4] == "60.00" &&
               row.Cells[7] == "50.00" &&
               row.Cells[8] == "100.00" &&
               material.MaterialID == "VERIFY-V62-PRICING" &&
               material.Notes == "UNCHANGED-PRICING-PROBE";
    }

    private static string PrototypeCellText(object row, string? propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName)) return string.Empty;
        var value = GetPropertyValue(row, propertyName);
        if (IsFastMaterialsDateProperty(propertyName))
            return ApplicationDateCodec.FormatForDisplay(value?.ToString());
        return value switch
        {
            null => string.Empty,
            bool boolean => boolean ? "✓" : "□",
            _ => value.ToString() ?? string.Empty
        };
    }

    private static bool IsFastMaterialsDateProperty(string? propertyName) =>
        propertyName is nameof(NativeMaterialRow.PurchaseDate) or
            nameof(NativeMaterialRow.PriceCheckedDate) or
            nameof(NativeMaterialRow.PrintingSettingsCheckedDate);

    private enum MaterialsPrototypeEditorKind
    {
        Text,
        ComboBox,
        CheckBox
    }

    private enum FastGridCellKind
    {
        Standard,
        TensileSample,
        ImpactSample,
        Computed,
        Spacer
    }

    private sealed record MaterialsPrototypeColumn(
        string Header,
        double Width,
        string? PropertyName,
        bool IsReadOnly,
        MaterialsPrototypeEditorKind EditorKind,
        IReadOnlyList<string> Choices,
        FastGridCellKind CellKind = FastGridCellKind.Standard,
        string? LayoutKey = null,
        string? ToolTipText = null);

    private sealed record MaterialsPrototypeRow(
        object Source,
        string MaterialId,
        string[] Cells,
        string[] OriginalCells,
        Func<bool> IsValid);

    private sealed record MaterialsPrototypeChange(
        MaterialsPrototypeRow Row,
        MaterialsPrototypeColumn Column,
        int ColumnIndex,
        string OldValue,
        string NewValue);

    private bool VerifyWorkspaceScrolling()
    {
        // The setup tabs are created on first use. Exercise the same factories when still unopened.
        MaterialsRenderingPrototypeView?[] views =
        [
            _embeddedFastTensileView, _embeddedFastImpactView, _embeddedFastStiffnessView,
            _embeddedFastThermalDeflectionView, _torsionView, _shrinkageView, _flexuralView,
            _embeddedFastNativeSettingsView ?? CreateFastNativeSettingsView(),
            _embeddedFastBaseMaterialsView ?? CreateFastBaseMaterialsView()
        ];
        DataGrid[] standardGrids =
        [
            MaterialExperimentsGrid, ExperimentalRunsGrid, ExperimentalTensileGrid, ExperimentalImpactGrid,
            ExperimentalStiffnessGrid, ExperimentalResultsGrid, FlexibleComparisonGrid, ManufacturersGrid,
            PurchaseOrdersGrid, PurchaseOrderLinesGrid, InventorySpoolGrid, InventorySummaryGrid, UsageLedgerGrid
        ];
        return views.All(view => view?.UsesLiveScrolling == true) &&
            _pendulumWorkspaces.Count == 2 &&
            _pendulumWorkspaces.All(workspace => workspace.View?.UsesLiveScrolling == true) &&
            FlexibleEditableGridNames.All(name => FindName(name) is DataGrid grid &&
                _fastFlexibleViews.TryGetValue(grid, out var view) && view.UsesLiveScrolling) &&
            standardGrids.All(grid => !ScrollViewer.GetIsDeferredScrollingEnabled(grid) &&
                grid.EnableRowVirtualization && grid.EnableColumnVirtualization &&
                VirtualizingPanel.GetIsVirtualizing(grid) &&
                VirtualizingPanel.GetVirtualizationMode(grid) == VirtualizationMode.Recycling &&
                VirtualizingPanel.GetCacheLengthUnit(grid) == VirtualizationCacheLengthUnit.Item &&
                VirtualizingPanel.GetCacheLength(grid) == new VirtualizationCacheLength(4) &&
                VirtualizingPanel.GetScrollUnit(grid) == ScrollUnit.Pixel && ScrollViewer.GetCanContentScroll(grid));
    }

    private sealed class MaterialsRenderingPrototypeView : UserControl
    {
        private readonly ScrollViewer _scrollViewer;
        private readonly MaterialsRenderingSurface _surface;
        private readonly Canvas _editorLayer;
        private readonly List<MaterialsPrototypeColumn> _columns;
        private readonly List<MaterialsPrototypeRow> _rows;
        private readonly Func<IReadOnlyList<MaterialsPrototypeChange>, bool> _applyChanges;
        private readonly Action<IReadOnlyList<WorkflowColumnLayout>> _saveLayout;
        private readonly Func<IReadOnlyList<MaterialsPrototypeColumn>, List<MaterialsPrototypeRow>> _reloadRows;
        private readonly Action<object> _selectRow;
        private readonly bool _directCanonicalEditing;
        private readonly bool _reloadAfterApply;
        private readonly bool _flexibleNavigation;
        private readonly Func<object, string?, string>? _cellText;
        private readonly Func<object, string?, string>? _editText;
        private sealed class RawEditorState(string initialText)
        {
            public string InitialText { get; } = initialText;
            public bool Modified { get; set; }
        }
        private readonly Dictionary<Control, RawEditorState> _rawEditorStates = [];
        private readonly TextBlock _status;
        private readonly Button _applyButton;
        private readonly Button _reloadButton;
        private readonly HashSet<(int RowIndex, int ColumnIndex)> _explicitSameValueCommits = [];
        private long _scrollStarted;
        private Control? _activeEditor;
        private string? _rejectedScrollValue;
        private Action? _pendingRefresh;

        public MaterialsRenderingPrototypeView(
            IReadOnlyList<MaterialsPrototypeColumn> columns,
            IReadOnlyList<MaterialsPrototypeRow> rows,
            Func<IReadOnlyList<MaterialsPrototypeChange>, bool> applyChanges,
            Action<IReadOnlyList<WorkflowColumnLayout>> saveLayout,
            Func<IReadOnlyList<MaterialsPrototypeColumn>, List<MaterialsPrototypeRow>> reloadRows,
            Action<object> selectRow,
            bool directCanonicalEditing,
            bool reloadAfterApply = false,
            bool showReloadButton = true,
            bool flexibleNavigation = false,
            Func<object, string?, string>? cellText = null,
            bool showStatus = true,
            Func<object, string?, bool>? canEditCell = null,
            Func<object, string?, string>? editText = null,
            int frozenColumnCount = 0,
            Func<object, string?, bool>? canNavigateToCell = null,
            Func<object, string?, string>? sortText = null,
            Func<object, string?, string?>? cellToolTip = null,
            bool headerOnlyToolTips = false)
        {
            _columns = columns as List<MaterialsPrototypeColumn> ?? columns.ToList();
            _rows = rows as List<MaterialsPrototypeRow> ?? rows.ToList();
            _applyChanges = applyChanges;
            _saveLayout = saveLayout;
            _reloadRows = reloadRows;
            _selectRow = selectRow;
            _directCanonicalEditing = directCanonicalEditing;
            _reloadAfterApply = reloadAfterApply;
            _flexibleNavigation = flexibleNavigation;
            _cellText = cellText;
            _editText = editText;
            var root = new DockPanel { Background = Brushes.White };
            var explanation = new TextBlock
            {
                Text = directCanonicalEditing
                    ? "Fast Materials view. Edits enter the normal canonical validation and SQLite auto-save workflow; layout preferences remain separate from the fallback grid."
                    : "Snapshot-only interaction prototype. Changes remain local until explicit Apply; layout preferences remain separate from the fallback grid.",
                TextWrapping = TextWrapping.Wrap,
                Padding = new Thickness(10, 8, 10, 8),
                Background = new SolidColorBrush(Color.FromRgb(239, 246, 255)),
                Foreground = new SolidColorBrush(Color.FromRgb(30, 64, 175))
            };
            if (!directCanonicalEditing)
            {
                DockPanel.SetDock(explanation, Dock.Top);
                root.Children.Add(explanation);
            }

            var footer = new DockPanel
            {
                Background = new SolidColorBrush(Color.FromRgb(248, 250, 252))
            };
            _applyButton = new Button
            {
                Content = "Apply snapshot changes to Materials...",
                IsEnabled = false,
                Visibility = directCanonicalEditing ? Visibility.Collapsed : Visibility.Visible,
                Margin = new Thickness(8, 4, 8, 4),
                Padding = new Thickness(10, 4, 10, 4)
            };
            _applyButton.Click += ApplyButton_Click;
            DockPanel.SetDock(_applyButton, Dock.Right);
            footer.Children.Add(_applyButton);
            _reloadButton = new Button
            {
                Content = "Reload current Materials filters/data",
                Visibility = showReloadButton ? Visibility.Visible : Visibility.Collapsed,
                Margin = new Thickness(8, 4, 0, 4),
                Padding = new Thickness(10, 4, 10, 4)
            };
            _reloadButton.Click += ReloadButton_Click;
            DockPanel.SetDock(_reloadButton, Dock.Right);
            footer.Children.Add(_reloadButton);
            _status = new TextBlock
            {
                Text = $"{rows.Count:N0} rows × {columns.Count:N0} columns; no scroll measured yet.",
                Padding = new Thickness(10, 6, 10, 6),
                Foreground = new SolidColorBrush(Color.FromRgb(51, 65, 85))
            };
            footer.Children.Add(_status);
            DockPanel.SetDock(footer, Dock.Bottom);
            if (showStatus) root.Children.Add(footer);

            _surface = new MaterialsRenderingSurface(_columns, _rows, flexibleNavigation, canEditCell, frozenColumnCount, canNavigateToCell, sortText, cellToolTip, headerOnlyToolTips);
            if (flexibleNavigation) _surface.CanInteract = () => CloseEditor(commit: true);
            _surface.FrameRendered += Surface_FrameRendered;
            _surface.CellActivated += Surface_CellActivated;
            _surface.SelectedRowChanged += Surface_SelectedRowChanged;
            _surface.SnapshotChanged += (_, _) => HandleSnapshotChanged();
            _surface.LayoutChanged += (_, _) => _saveLayout(_surface.CaptureLayout());
            _surface.EnsureCellVisible += Surface_EnsureCellVisible;
            _editorLayer = new Canvas();
            _scrollViewer = new ScrollViewer
            {
                Content = _surface,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalContentAlignment = HorizontalAlignment.Left,
                VerticalContentAlignment = VerticalAlignment.Top,
                CanContentScroll = false,
                IsDeferredScrollingEnabled = false
            };
            _scrollViewer.ScrollChanged += ScrollViewer_ScrollChanged;
            _scrollViewer.SizeChanged += (_, _) => _surface.SetViewport(
                _scrollViewer.HorizontalOffset,
                _scrollViewer.VerticalOffset,
                _scrollViewer.ViewportWidth,
                _scrollViewer.ViewportHeight);
            var viewportHost = new Grid();
            viewportHost.Children.Add(_scrollViewer);
            Panel.SetZIndex(_editorLayer, 10);
            viewportHost.Children.Add(_editorLayer);
            root.Children.Add(viewportHost);
            Content = root;

            Loaded += (_, _) =>
            {
                Dispatcher.BeginInvoke(
                    System.Windows.Threading.DispatcherPriority.Render,
                    RefreshViewport);
            };
            IsVisibleChanged += (_, args) =>
            {
                if (args.NewValue is not true) return;
                Dispatcher.BeginInvoke(
                    System.Windows.Threading.DispatcherPriority.Render,
                    RefreshViewport);
            };
        }

        private void RefreshViewport()
        {
            _surface.SetViewport(
                _scrollViewer.HorizontalOffset,
                _scrollViewer.VerticalOffset,
                _scrollViewer.ViewportWidth,
                _scrollViewer.ViewportHeight);
        }

        public bool ConfirmCanClose()
        {
            if (!CloseEditor(commit: true)) return false;
            var changes = GetChanges();
            if (changes.Count == 0)
            {
                _saveLayout(_surface.CaptureLayout());
                return true;
            }

            var result = MessageBox.Show(
                Window.GetWindow(this),
                $"{changes.Count:N0} unapplied snapshot change(s) remain.\n\n" +
                "Yes = apply the changes to canonical Materials and close.\n" +
                "No = discard the snapshot changes and close.\n" +
                "Cancel = keep this window open.",
                "Unapplied Materials Prototype Changes",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Warning,
                MessageBoxResult.Cancel);
            if (result == MessageBoxResult.Cancel)
            {
                return false;
            }
            if (result == MessageBoxResult.Yes)
            {
                if (!_applyChanges(changes))
                {
                    return false;
                }
                foreach (var row in _rows)
                {
                    Array.Copy(row.Cells, row.OriginalCells, row.Cells.Length);
                }
            }
            _saveLayout(_surface.CaptureLayout());
            return true;
        }

        public bool HasActiveEditor => _activeEditor is not null;
        public bool UsesLiveScrolling => !_scrollViewer.IsDeferredScrollingEnabled;

        // Detached rows exercise the Materials editor path without changing focus or data in the owner's grid.
        public static bool RunMaterialsScrollVerification()
        {
            var columns = new[]
            {
                FastMaterialsColumn("Material ID", 90, "MaterialID", true),
                FastMaterialsColumn("Product Line", 140, "ProductLine", false),
                FastMaterialsColumn("Manufacturer", 170, "Manufacturer", false, MaterialsPrototypeEditorKind.ComboBox, ["A"])
            };
            var sources = Enumerable.Range(1, 20).Select(i =>
                new NativeMaterialRow { MaterialID = i.ToString(CultureInfo.InvariantCulture), ProductLine = "Before", Manufacturer = "A" }).ToList();
            List<MaterialsPrototypeRow> Rows(IReadOnlyList<MaterialsPrototypeColumn> layout) => sources.Select(source =>
            {
                var cells = layout.Select(c => PrototypeCellText(source, c.PropertyName)).ToArray();
                return new MaterialsPrototypeRow(source, source.MaterialID, cells, cells.ToArray(), () => true);
            }).ToList();
            var applied = new List<MaterialsPrototypeChange>();
            var view = new MaterialsRenderingPrototypeView(columns, Rows(columns), changes =>
            {
                applied.AddRange(changes);
                foreach (var change in changes)
                    if (change.Column.PropertyName == "ProductLine")
                        ((NativeMaterialRow)change.Row.Source).ProductLine = change.NewValue;
                return true;
            }, _ => { }, Rows, _ => { }, directCanonicalEditing: true);
            var revealCount = 0;
            view._surface.EnsureCellVisible += _ => revealCount++;
            view.SelectCanonicalSource(sources[0], ensureVisible: false);
            view._activeEditor = new TextBox
            {
                Text = "After",
                Tag = new MaterialsPrototypeCellEventArgs(0, 1, view._surface.GetCellDisplayBounds(0, 1), false)
            };
            view.ScrollViewer_ScrollChanged(view._scrollViewer, ScrollEvent(new(), new(), new(10, 10)));
            if (!view.HasActiveEditor || applied.Count != 0) return false;
            view.ScrollViewer_ScrollChanged(view._scrollViewer, ScrollEvent(new(0, 200), new(0, 200), new()));
            view.ScrollViewer_ScrollChanged(view._scrollViewer, ScrollEvent(new(100, 300), new(100, 100), new()));
            if (view.HasActiveEditor || applied.Count != 1 || sources[0].ProductLine != "After" ||
                !view.SynchronizeFromCanonical("background", sources[0], preserveActiveEditor: true, preserveViewport: true) ||
                revealCount != 0 || !ReferenceEquals(view._surface.SelectedSource, sources[0])) return false;
            view.SelectCanonicalSource(sources[0]);
            if (revealCount != 1) return false;

            // A stable value in a catalog selector can still be an explicit ID binding.
            view._rows.Reverse();
            view._rows[0].Cells[0] = "read-only";
            view._activeEditor = new ComboBox
            {
                ItemsSource = columns[2].Choices, SelectedItem = "A",
                Tag = new MaterialsPrototypeCellEventArgs(0, 2, view._surface.GetCellDisplayBounds(0, 2), false)
            };
            if (!view.TryCommitActiveEditor() || applied.Count != 2 || applied[1].ColumnIndex != 2 ||
                !ReferenceEquals(applied[1].Row.Source, sources[^1]) || applied[1].NewValue != "A") return false;
            // A debounced filter arriving during typing waits through Tab re-entry,
            // then applies even when the final editor is cancelled without changes.
            view._activeEditor = new TextBox();
            sources.Clear();
            if (!view.SynchronizeFromCanonical("empty filter", preserveActiveEditor: true) ||
                !view.HasActiveEditor || view._rows.Count == 0 || !view.CloseEditor(commit: false)) return false;
            view._activeEditor = new TextBox();
            view.ApplyPendingRefresh();
            if (!view.HasActiveEditor || view._rows.Count == 0 || !view.CloseEditor(commit: false)) return false;
            view.ApplyPendingRefresh();
            return view._pendingRefresh is null && view._rows.Count == 0 &&
                view._surface.SelectedSource is null && applied.Count == 2;
        }

        private static ScrollChangedEventArgs ScrollEvent(Vector offset, Vector change, Vector extentChange) =>
            (ScrollChangedEventArgs)Activator.CreateInstance(typeof(ScrollChangedEventArgs),
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, [offset, change, new Size(100, 100), extentChange, new Size(100, 100), new Vector()], null)!;

        public static bool RunFlexibleNavigationContractVerification() =>
            MaterialsRenderingSurface.RunFlexibleNavigationContractVerification() &&
            RunFlexibleCommitRejectionVerification();

        private static bool RunFlexibleCommitRejectionVerification()
        {
            var source = new object();
            var columns = new List<MaterialsPrototypeColumn>
            {
                new("Value", 100, "Value", false, MaterialsPrototypeEditorKind.Text, [])
            };
            var rows = new List<MaterialsPrototypeRow> { new(source, "1", ["1"], ["1"], () => true) };
            var accepted = false;
            var attempts = 0;
            var view = new MaterialsRenderingPrototypeView(columns, rows, _ => { attempts++; return accepted; }, _ => { },
                _ => rows, _ => { }, directCanonicalEditing: true, flexibleNavigation: true,
                cellText: (_, _) => "1", showStatus: false);
            var editor = new TextBox
            {
                Text = "invalid",
                Tag = new MaterialsPrototypeCellEventArgs(0, 0, new Rect(0, 32, 100, 25), false)
            };
            view._activeEditor = editor;
            view._editorLayer.Children.Add(editor);
            view.ScrollViewer_ScrollChanged(view._scrollViewer, ScrollEvent(new(20, 40), new(20, 40), new()));
            view.ScrollViewer_ScrollChanged(view._scrollViewer, ScrollEvent(new(35, 60), new(15, 20), new()));
            view.ScrollViewer_ScrollChanged(view._scrollViewer, ScrollEvent(new(), new(-35, -60), new()));
            if (attempts != 1 || !ReferenceEquals(view._activeEditor, editor) ||
                view._surface.ViewportOffset != new Vector() || rows[0].Cells[0] != "1") return false;
            if (view.TryCommitActiveEditor() || !ReferenceEquals(view._activeEditor, editor) ||
                editor.Text != "invalid" || rows[0].Cells[0] != "1" ||
                view.SynchronizeFromCanonical("rejection test")) return false;
            accepted = true;
            editor.Text = "2";
            var beforeCorrection = attempts;
            view.ScrollViewer_ScrollChanged(view._scrollViewer, ScrollEvent(new(0, 10), new(0, 10), new()));
            if (view.HasActiveEditor || attempts != beforeCorrection + 1) return false;
            view.SelectCanonicalSource(source);
            var activation = new MaterialsPrototypeCellEventArgs(0, 0, new Rect(0, 32, 100, 25), false);
            view.Surface_CellActivated(null, activation);
            var active = view._activeEditor;
            // Opening an editor changes layout/extent without the user scrolling. It must stay open.
            view.ScrollViewer_ScrollChanged(view._scrollViewer,
                ScrollEvent(new Vector(), new Vector(), new Vector(10, 10)));
            if (active is not TextBox || !ReferenceEquals(active, view._activeEditor)) return false;
            view.ScrollViewer_ScrollChanged(view._scrollViewer,
                ScrollEvent(new Vector(0, 10), new Vector(0, 10), new Vector()));
            return !view.HasActiveEditor;
        }

        public void CommitActiveEditor()
        {
            CloseEditor(commit: true);
        }

        public bool TryCommitActiveEditor() => CloseEditor(commit: true);

        public sealed record ViewState(string? MaterialId, string? ColumnKey, double HorizontalOffset,
            double VerticalOffset, string? SortColumnKey, bool SortAscending);

        public ViewState CaptureViewState() => new(_surface.SelectedMaterialId, _surface.SelectedColumnKey,
            _scrollViewer.HorizontalOffset, _scrollViewer.VerticalOffset, _surface.SortColumnKey, _surface.SortAscending);

        public void RestoreViewState(ViewState state)
        {
            if (!CloseEditor(commit: true)) return;
            _surface.RestoreSelection(state.MaterialId, state.ColumnKey);
            _scrollViewer.ScrollToHorizontalOffset(state.HorizontalOffset);
            _scrollViewer.ScrollToVerticalOffset(state.VerticalOffset);
            _surface.SetViewport(state.HorizontalOffset, state.VerticalOffset,
                _scrollViewer.ViewportWidth, _scrollViewer.ViewportHeight);
        }

        /// <summary>Reformats the existing in-memory rows; never invokes a database reload or changes row ordering.</summary>
        public bool ReplaceColumnsPreservingState(IReadOnlyList<MaterialsPrototypeColumn> columns)
        {
            if (!CloseEditor(commit: true)) return false;
            if (GetChanges().Count > 0) return false; // A snapshot-only consumer must not lose unapplied changes.
            var state = CaptureViewState();
            var replacement = columns.ToArray();
            var rows = _rows.Select(row =>
            {
                var values = replacement.Select(column => _cellText is null
                    ? PrototypeCellText(row.Source, column.PropertyName) : _cellText(row.Source, column.PropertyName)).ToArray();
                return new MaterialsPrototypeRow(row.Source, row.MaterialId, values, values.ToArray(), row.IsValid);
            }).ToArray();
            _columns.Clear(); _columns.AddRange(replacement);
            _rows.Clear(); _rows.AddRange(rows);
            _explicitSameValueCommits.Clear();
            _surface.ReplaceColumns(state.SortColumnKey, state.SortAscending);
            _scrollViewer.UpdateLayout();
            RestoreViewState(state);
            return true;
        }

        public bool NavigateToProperty(string materialId, string property, bool focusEditor = true)
        {
            if (!CloseEditor(commit: true)) return false;
            if (!_surface.SelectCell(materialId, property)) return false;
            _selectRow(_surface.SelectedSource!);
            Surface_EnsureCellVisible(_surface.SelectedLogicalBounds);
            _scrollViewer.UpdateLayout();
            RefreshViewport();
            if (focusEditor)
                _surface.ActivateSelectedCell();
            return true;
        }

        public static bool RunConditionalReadOnlyContractVerification() =>
            MaterialsRenderingSurface.RunConditionalReadOnlyContractVerification();

        public static bool RunFrozenWorkflowContractVerification()
        {
            if (!MaterialsRenderingSurface.RunFrozenViewportContractVerification()) return false;
            var source = new object();
            var exact = "5.973333333333333";
            var commits = 0;
            var columns = new List<MaterialsPrototypeColumn>
            {
                new("Identity", 100, "Identity", true, MaterialsPrototypeEditorKind.Text, []),
                new("Displacement", 80, "D", false, MaterialsPrototypeEditorKind.Text, []),
                new("Result", 80, "Result", true, MaterialsPrototypeEditorKind.Text, [], FastGridCellKind.Computed)
            };
            var rows = new List<MaterialsPrototypeRow> { new(source, "A", ["A", "5.97", "1"], ["A", "5.97", "1"], () => true) };
            var view = new MaterialsRenderingPrototypeView(columns, rows, changes =>
            {
                commits++;
                exact = changes.Single().NewValue;
                return true;
            }, _ => { }, _ => throw new InvalidOperationException("Column visibility must not reload data"), _ => { },
                directCanonicalEditing: true, flexibleNavigation: true,
                cellText: (_, property) => property == "D" ? (exact == "6.00" ? "6.00" : "5.97") : property == "Identity" ? "A" : "1",
                showStatus: false, editText: (_, _) => exact, frozenColumnCount: 1);
            view._surface.SelectSource(source, ensureVisible: false);
            view.Surface_CellActivated(null, new MaterialsPrototypeCellEventArgs(0, 1, new Rect(100, 32, 80, 25), false));
            if (view._activeEditor is not TextBox raw || raw.Text != exact || !view.TryCommitActiveEditor() || commits != 0 || exact != "5.973333333333333") return false;
            view.Surface_CellActivated(null, new MaterialsPrototypeCellEventArgs(0, 1, new Rect(100, 32, 80, 25), false));
            ((TextBox)view._activeEditor!).Text = "6.00";
            if (!view.TryCommitActiveEditor() || commits != 1 || exact != "6.00") return false;
            if (!view.ReplaceColumnsPreservingState(columns.Take(2).ToArray()) || commits != 1 || view._rows.Count != 1 ||
                view._surface.SelectedMaterialId != "A" || view._columns.Count != 2 || view._rows[0].Cells[1] != "6.00") return false;
            return view.NavigateToProperty("A", "D", focusEditor: false) && view._surface.SelectedColumnKey == "binding:D" && commits == 1;
        }

        public void ResetViewportToOrigin()
        {
            _scrollViewer.ScrollToHorizontalOffset(0);
            _scrollViewer.ScrollToVerticalOffset(0);
            _surface.SetViewport(
                0,
                0,
                _scrollViewer.ViewportWidth,
                _scrollViewer.ViewportHeight);
        }

        public void ResetLayout(IReadOnlyList<MaterialsPrototypeColumn> defaultColumns)
        {
            if (!CloseEditor(commit: true)) return;
            _surface.ResetLayout(defaultColumns);
            _saveLayout(_surface.CaptureLayout());
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            var moved = Math.Abs(e.HorizontalChange) > 0.01 || Math.Abs(e.VerticalChange) > 0.01;
            if (moved && _scrollStarted == 0) _scrollStarted = Stopwatch.GetTimestamp();
            if (moved && _activeEditor is { } editor)
            {
                // The editor is on a stationary overlay. Keep a rejected value over its own
                // cell and avoid submitting it again on every thumb or rollback event.
                if (_rejectedScrollValue == EditorValue(editor) || !CloseEditor(commit: true))
                {
                    var offset = _surface.ViewportOffset;
                    if (Math.Abs(e.HorizontalOffset - offset.X) > 0.01)
                        _scrollViewer.ScrollToHorizontalOffset(offset.X);
                    if (Math.Abs(e.VerticalOffset - offset.Y) > 0.01)
                        _scrollViewer.ScrollToVerticalOffset(offset.Y);
                    _scrollStarted = 0;
                    return;
                }
            }

            _surface.SetViewport(
                e.HorizontalOffset,
                e.VerticalOffset,
                e.ViewportWidth,
                e.ViewportHeight);
        }

        private void Surface_FrameRendered(object? sender, MaterialsPrototypeRenderEventArgs e)
        {
            var elapsed = _scrollStarted == 0
                ? TimeSpan.Zero
                : Stopwatch.GetElapsedTime(_scrollStarted);
            _status.Text =
                $"{e.VisibleRows:N0} visible rows × {e.VisibleColumns:N0} visible columns = {e.DrawnCells:N0} drawn cells; " +
                $"offset {e.HorizontalOffset:0}/{Math.Max(0, _scrollViewer.ScrollableWidth):0}; " +
                $"render {e.RenderMilliseconds:0.0} ms" +
                (_scrollStarted == 0 ? "." : $"; scroll-to-render {elapsed.TotalMilliseconds:0.0} ms.");
            _scrollStarted = 0;
        }

        private void Surface_CellActivated(object? sender, MaterialsPrototypeCellEventArgs e)
        {
            if (!CloseEditor(commit: true)) return;
            if (_flexibleNavigation && (e.RowIndex < 0 || e.RowIndex >= _rows.Count ||
                !ReferenceEquals(_surface.SelectedSource, _rows[e.RowIndex].Source))) return;
            var column = _columns[e.ColumnIndex];
            if (!_surface.IsCellEditable(e.RowIndex, e.ColumnIndex))
            {
                FocusSurfaceAfterMouseClick();
                return;
            }

            if (_surface.FrozenWidth > 0)
            {
                // A partially visible measurement cell must not place its editor over the frozen identity prefix.
                _surface.SelectCell(_rows[e.RowIndex].MaterialId, column.PropertyName!);
                Surface_EnsureCellVisible(_surface.SelectedLogicalBounds);
                _scrollViewer.UpdateLayout();
                RefreshViewport();
                e = e with { CellBounds = _surface.GetCellDisplayBounds(e.RowIndex, e.ColumnIndex) };
            }
            else if (_flexibleNavigation)
            {
                // Complete navigation scrolling before installing its editor; a later
                // ScrollChanged must not commit the editor that was just entered.
                _scrollViewer.UpdateLayout();
                RefreshViewport();
            }

            if (column.EditorKind == MaterialsPrototypeEditorKind.CheckBox)
            {
                if (e.CheckBoxHit)
                {
                    var current = _rows[e.RowIndex].Cells[e.ColumnIndex];
                    _rows[e.RowIndex].Cells[e.ColumnIndex] = current == "✓" ? "□" : "✓";
                    _surface.InvalidateVisual();
                    HandleSnapshotChanged();
                }
                FocusSurfaceAfterMouseClick();
                return;
            }

            Control editor;
            var governedCurrencyEditor =
                UsesGovernedCurrencyChoiceEditor(_rows[e.RowIndex], column);
            if (column.EditorKind == MaterialsPrototypeEditorKind.ComboBox ||
                governedCurrencyEditor)
            {
                var comboBox = new ComboBox
                {
                    ItemsSource = governedCurrencyEditor
                        ? GovernedPurchasingCurrencyChoices
                        : column.Choices,
                    SelectedItem = _rows[e.RowIndex].Cells[e.ColumnIndex],
                    Padding = new Thickness(4, 0, 4, 0)
                };
                comboBox.DropDownClosed += (sender, _) =>
                    CloseEditorFromEvent(sender, commit: true);
                editor = comboBox;
            }
            else
            {
                var textBox = new TextBox
                {
                    Text = _editText is null ? _rows[e.RowIndex].Cells[e.ColumnIndex]
                        : _editText(_rows[e.RowIndex].Source, column.PropertyName),
                    Padding = new Thickness(4, 0, 4, 0),
                    VerticalContentAlignment = VerticalAlignment.Center
                };
                textBox.SelectAll();
                if (_editText is not null)
                {
                    var state = new RawEditorState(textBox.Text);
                    _rawEditorStates[textBox] = state;
                    textBox.TextChanged += (_, _) => state.Modified = true;
                }
                editor = textBox;
            }

            editor.Tag = e;
            editor.Width = Math.Max(30, e.CellBounds.Width);
            editor.Height = Math.Max(22, e.CellBounds.Height);
            if (editor is TextBox)
            {
                editor.LostKeyboardFocus += (sender, _) =>
                    CloseEditorFromEvent(sender, commit: true);
            }
            editor.PreviewKeyDown += Editor_PreviewKeyDown;
            var editorPosition = _surface.TranslatePoint(
                new Point(e.CellBounds.X, e.CellBounds.Y),
                _editorLayer);
            if (_surface.FrozenWidth > 0 && !_surface.SelectedColumnIsFrozen && _scrollViewer.ViewportWidth > 1)
            {
                editorPosition.X = Math.Max(_surface.FrozenWidth, editorPosition.X);
                editor.Width = Math.Max(30, Math.Min(editor.Width, _scrollViewer.ViewportWidth - editorPosition.X));
            }
            Canvas.SetLeft(editor, editorPosition.X);
            Canvas.SetTop(editor, editorPosition.Y);
            Panel.SetZIndex(editor, 10);
            if (!_editorLayer.Children.Contains(editor)) _editorLayer.Children.Add(editor);
            editor.Visibility = Visibility.Visible;
            _activeEditor = editor;
            void FocusOwnedEditor()
            {
                if (!ReferenceEquals(_activeEditor, editor)) return;
                if (_flexibleNavigation && editor.IsKeyboardFocusWithin) return;
                editor.Focus();
                Keyboard.Focus(editor);
                if (editor is TextBox textBox)
                {
                    textBox.SelectAll();
                }
                else if (editor is ComboBox comboBox)
                {
                    comboBox.IsDropDownOpen = true;
                }
            }
            // Keyboard navigation must own its destination before the next input event.
            // Mouse activation retains canonical deferred focus until its routed click ends.
            if (_flexibleNavigation && e.KeyboardActivation) FocusOwnedEditor();
            _ = Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, FocusOwnedEditor);
        }

        private void Surface_SelectedRowChanged(int rowIndex)
        {
            if (_flexibleNavigation && !CloseEditor(commit: true))
            {
                if (_activeEditor?.Tag is MaterialsPrototypeCellEventArgs previous)
                    _surface.SelectSource(_rows[previous.RowIndex].Source, ensureVisible: false);
                return;
            }
            if (rowIndex >= 0 && rowIndex < _rows.Count)
            {
                _selectRow(_rows[rowIndex].Source);
            }
        }

        private void FocusSurfaceAfterMouseClick()
        {
            _ = Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, () =>
            {
                if (_activeEditor is not null) return;
                _surface.Focus();
                Keyboard.Focus(_surface);
            });
        }

        private void Surface_EnsureCellVisible(Rect cellBounds)
        {
            var horizontalOffset = _scrollViewer.HorizontalOffset;
            var verticalOffset = _scrollViewer.VerticalOffset;
            if (!_surface.SelectedColumnIsFrozen)
            {
                if (cellBounds.Left < horizontalOffset + _surface.FrozenWidth)
                    horizontalOffset = cellBounds.Left - _surface.FrozenWidth;
                else if (cellBounds.Right > horizontalOffset + _scrollViewer.ViewportWidth)
                    horizontalOffset = cellBounds.Right - _scrollViewer.ViewportWidth;
            }

            if (cellBounds.Top < verticalOffset + 32)
                verticalOffset = Math.Max(0, cellBounds.Top - 32);
            else if (cellBounds.Bottom > verticalOffset + _scrollViewer.ViewportHeight)
                verticalOffset = cellBounds.Bottom - _scrollViewer.ViewportHeight;

            _scrollViewer.ScrollToHorizontalOffset(Math.Max(0, horizontalOffset));
            _scrollViewer.ScrollToVerticalOffset(Math.Max(0, verticalOffset));
        }

        private void Editor_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (sender is TextBox && _activeEditor?.Tag is MaterialsPrototypeCellEventArgs cell)
            {
                var movement = e.Key switch
                {
                    Key.Left => (Row: 0, Column: -1),
                    Key.Right => (Row: 0, Column: 1),
                    Key.Up => (Row: -1, Column: 0),
                    Key.Down => (Row: 1, Column: 0),
                    _ => (Row: 0, Column: 0)
                };
                if (movement.Row != 0 || movement.Column != 0)
                {
                    e.Handled = true;
                    if (!CloseEditor(commit: true)) return;
                    _surface.MoveFromEditor(cell.RowIndex, cell.ColumnIndex, movement.Row, movement.Column);
                    return;
                }
            }
            if (e.Key == Key.Enter || e.Key == Key.Tab)
            {
                e.Handled = true;
                var currentCell = _activeEditor?.Tag as MaterialsPrototypeCellEventArgs;
                if (!CloseEditor(commit: true)) return;
                if (e.Key == Key.Tab && currentCell is not null)
                {
                    var direction = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? -1 : 1;
                    if (_flexibleNavigation)
                        _surface.MoveFromEditor(currentCell.RowIndex, currentCell.ColumnIndex, 0, direction);
                    else
                        _ = Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ContextIdle, () =>
                            _surface.MoveFromEditor(currentCell.RowIndex, currentCell.ColumnIndex, 0, direction));
                }
            }
            else if (e.Key == Key.Escape)
            {
                e.Handled = true;
                CloseEditor(commit: false);
            }
        }

        private static string EditorValue(Control editor) => editor switch
        {
            TextBox textBox => textBox.Text,
            ComboBox comboBox => comboBox.SelectedItem?.ToString() ?? comboBox.Text,
            _ => string.Empty
        };

        private bool CloseEditor(bool commit)
        {
            if (_activeEditor is null) return true;
            var editor = _activeEditor;
            _activeEditor = null;
            _rejectedScrollValue = null;
            if (commit && editor.Tag is MaterialsPrototypeCellEventArgs cell)
            {
                var untouchedRawEditor = editor is TextBox rawText && _rawEditorStates.TryGetValue(editor, out var rawState) &&
                    !rawState.Modified && string.Equals(rawText.Text, rawState.InitialText, StringComparison.Ordinal);
                if (!untouchedRawEditor && editor is TextBox or ComboBox)
                    _rows[cell.RowIndex].Cells[cell.ColumnIndex] = EditorValue(editor);
                if (editor is TextBox && _rawEditorStates.TryGetValue(editor, out var changedRawState) && changedRawState.Modified)
                    _explicitSameValueCommits.Add((cell.RowIndex, cell.ColumnIndex));
                if (editor is ComboBox &&
                    RequiresExplicitSameValueCommit(_columns[cell.ColumnIndex]))
                {
                    _explicitSameValueCommits.Add((cell.RowIndex, cell.ColumnIndex));
                }
            }

            _editorLayer.Children.Remove(editor);
            _surface.InvalidateVisual();
            _surface.Focus();
            var applied = HandleSnapshotChanged();
            if (!applied && commit && _flexibleNavigation)
            {
                // Keep the rejected input available for correction; never navigate to a different owner.
                _activeEditor = editor;
                _rejectedScrollValue = EditorValue(editor);
                if (!_editorLayer.Children.Contains(editor)) _editorLayer.Children.Add(editor);
                editor.Visibility = Visibility.Visible;
                editor.Focus();
                Keyboard.Focus(editor);
                _ = Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, () =>
                {
                    if (!ReferenceEquals(_activeEditor, editor)) return;
                    editor.Focus();
                    Keyboard.Focus(editor);
                });
                return false;
            }
            _rawEditorStates.Remove(editor);
            // Tab opens its destination at ContextIdle. Wait until after that callback.
            if (_pendingRefresh is not null)
                Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ApplicationIdle, ApplyPendingRefresh);
            return true;
        }

        private void ApplyPendingRefresh()
        {
            if (_activeEditor is null) _pendingRefresh?.Invoke();
        }

        private void CloseEditorFromEvent(object? eventSource, bool commit)
        {
            if (!ShouldCloseEditorForEvent(_activeEditor, eventSource)) return;
            CloseEditor(commit);
        }

        private static bool ShouldCloseEditorForEvent(
            Control? activeEditor,
            object? eventSource) =>
            activeEditor is not null &&
            ReferenceEquals(activeEditor, eventSource);

        private static bool ShouldDeferCanonicalSynchronization(
            bool preserveActiveEditor,
            Control? activeEditor) =>
            preserveActiveEditor && activeEditor is not null;

        public static bool RunEditorFocusContractVerification()
        {
            var previousEditor = new TextBox();
            var activeEditor = new TextBox();
            return
                !ShouldCloseEditorForEvent(activeEditor, previousEditor) &&
                ShouldCloseEditorForEvent(activeEditor, activeEditor) &&
                !ShouldCloseEditorForEvent(null, activeEditor) &&
                ShouldDeferCanonicalSynchronization(
                    preserveActiveEditor: true,
                    activeEditor) &&
                !ShouldDeferCanonicalSynchronization(
                    preserveActiveEditor: false,
                    activeEditor) &&
                !ShouldDeferCanonicalSynchronization(
                    preserveActiveEditor: true,
                    activeEditor: null);
        }

        public static string RoutedNavigationInputContractEvidence { get; private set; } = "Not run";

        // Run only in the disposable STA/WPF harness: this briefly owns real keyboard
        // focus in its own transparent window. It is not an owner-database Verification gate.
        public static bool RunRoutedNavigationInputContractVerification()
        {
            var columns = new List<MaterialsPrototypeColumn>
            {
                new("ID", 100, "ID", true, MaterialsPrototypeEditorKind.Text, []),
                new("First", 100, "A", false, MaterialsPrototypeEditorKind.Text, []),
                new("Calculated", 100, "Calculated", true, MaterialsPrototypeEditorKind.Text, []),
                new("Disabled", 100, "Disabled", false, MaterialsPrototypeEditorKind.Text, []),
                new("Second", 100, "B", false, MaterialsPrototypeEditorKind.Text, []),
                new("Third", 100, "C", false, MaterialsPrototypeEditorKind.Text, [])
            };
            var source = new Dictionary<string, string> { ["ID"] = "M1", ["A"] = "1", ["B"] = "2", ["C"] = "3" };
            string Read(object value, string? property) => property is not null && ((Dictionary<string, string>)value).TryGetValue(property, out var text) ? text : "";
            var values = columns.Select(column => Read(source, column.PropertyName)).ToArray();
            var rows = new List<MaterialsPrototypeRow> { new(source, "M1", values, values.ToArray(), () => true) };
            var view = new MaterialsRenderingPrototypeView(columns, rows, changes =>
            {
                if (changes.Any(change => change.NewValue == "bad")) return false;
                foreach (var change in changes) source[change.Column.PropertyName!] = change.NewValue;
                return true;
            }, _ => { }, _ => throw new InvalidOperationException("Routed navigation reloaded its source."), _ => { },
                directCanonicalEditing: true, flexibleNavigation: true, cellText: Read, editText: Read,
                canEditCell: (_, property) => property != "Disabled", frozenColumnCount: 1, showStatus: false);
            var application = Application.Current;
            var previousMainWindow = application?.MainWindow;
            var previousShutdownMode = application?.ShutdownMode ?? ShutdownMode.OnExplicitShutdown;
            if (application is not null) application.ShutdownMode = ShutdownMode.OnExplicitShutdown;
            var host = new Window { Width = 420, Height = 240, ShowInTaskbar = false,
                WindowStyle = WindowStyle.None, Opacity = 0, Content = view };
            var dispatcher = view.Dispatcher;
            var frame = new System.Windows.Threading.DispatcherFrame();
            Exception? failure = null;
            var idleReached = false;
            var renderCallbacks = 0;
            var typedEvents = 0;
            var keyTimes = new List<double>();
            void Require(bool condition, string message)
            {
                if (!condition) throw new InvalidOperationException(message);
            }
            void QueueInput(Action action) => dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, () =>
            {
                try { action(); }
                catch (Exception ex) { failure = ex; frame.Continue = false; }
            });
            TextBox Editor(string property)
            {
                Require(view._activeEditor is TextBox, "Destination has no active TextBox before the next input event.");
                var editor = (TextBox)view._activeEditor!;
                Require(editor.Tag is MaterialsPrototypeCellEventArgs cell && columns[cell.ColumnIndex].PropertyName == property,
                    "Navigation entered a wrong, calculated or disabled cell.");
                Require(editor.IsKeyboardFocused && ReferenceEquals(Keyboard.FocusedElement, editor), "Keyboard focus remained on the blue surface outline.");
                return editor;
            }
            void Key(TextBox editor, Key key)
            {
                var timer = Stopwatch.StartNew();
                editor.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, PresentationSource.FromVisual(editor)!, Environment.TickCount, key)
                    { RoutedEvent = Keyboard.PreviewKeyDownEvent });
                keyTimes.Add(timer.Elapsed.TotalMilliseconds);
            }
            void Type(string property, string text, string? expected = null)
            {
                Require(!idleReached, "Immediate typing waited for ContextIdle.");
                var editor = Editor(property);
                TextCompositionManager.StartComposition(new TextComposition(InputManager.Current, editor, text));
                Require(editor.Text == (expected ?? text), "The real TextInput composition was lost or a late focus callback selected earlier typing.");
                typedEvents++;
            }
            void MouseActivate(string property)
            {
                // Exercise the exact physical-mouse activation callback and its later
                // bubbling surface focus without moving the owner's native mouse cursor.
                Require(view._surface.SelectCell("M1", property), "Mouse activation target is missing.");
                var column = columns.FindIndex(item => item.PropertyName == property);
                view.Surface_CellActivated(view._surface, new MaterialsPrototypeCellEventArgs(
                    0, column, view._surface.GetCellDisplayBounds(0, column), false, KeyboardActivation: false));
                Keyboard.Focus(view._surface);
            }
            try
            {
                host.Show(); host.Activate(); host.UpdateLayout();
                MouseActivate("A");
                for (var i = 0; i < 24; i++)
                    dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Render, () => renderCallbacks++);
                QueueInput(() =>
                {
                    Require(renderCallbacks == 24, "Queued Render load was not exercised.");
                    Type("A", "11");
                    // A delayed read-only/mouse surface-focus callback must not steal the next editor.
                    view.FocusSurfaceAfterMouseClick();
                    Key(Editor("A"), System.Windows.Input.Key.Tab);
                    Editor("B");
                    Type("B", "7"); // Already ready before any queued focus callback can run.
                    QueueInput(() =>
                    {
                        Type("B", "1", "71"); // Pending callbacks must not select/overwrite the first character.
                        Key(Editor("B"), System.Windows.Input.Key.Right);
                        Editor("C");
                        QueueInput(() =>
                        {
                            Type("C", "8");
                            Key(Editor("C"), System.Windows.Input.Key.Left);
                            Editor("B");
                            QueueInput(() =>
                            {
                                Type("B", "9");
                                var rejected = Editor("B");
                                rejected.Text = "bad";
                                Key(rejected, System.Windows.Input.Key.Tab);
                                Require(ReferenceEquals(rejected, Editor("B")) && rejected.Text == "bad", "Rejected commit moved or lost its editor.");
                                rejected.SelectAll();
                                QueueInput(() =>
                                {
                                    Type("B", "6");
                                    Key(Editor("B"), System.Windows.Input.Key.Tab);
                                    Editor("C");
                                    Require(source["B"] == "6" && source["C"] == "8", "Routed navigation failed canonical commits.");
                                    MouseActivate("A");
                                    QueueInput(() =>
                                    {
                                        Type("A", "12");
                                        var beforeScroll = view._scrollViewer.HorizontalOffset;
                                        view._scrollViewer.ScrollToHorizontalOffset(beforeScroll + 25);
                                        view._scrollViewer.UpdateLayout();
                                        Require(view._scrollViewer.HorizontalOffset > beforeScroll && !view.HasActiveEditor && source["A"] == "12",
                                            "Actual boundary scrolling did not commit the mouse-opened editor.");
                                        MouseActivate("B");
                                        QueueInput(() =>
                                        {
                                            Editor("B");
                                            Require(view.TryCommitActiveEditor() && source["A"] == "12" && source["B"] == "6" && source["C"] == "8",
                                                "Mouse re-entry after scrolling lost its editor or saved values.");
                                        });
                                    });
                                });
                            });
                        });
                    });
                });
                dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.ContextIdle, () =>
                {
                    idleReached = true;
                    frame.Continue = false;
                });
                System.Windows.Threading.Dispatcher.PushFrame(frame);
                Require(failure is null, failure?.Message ?? "Routed navigation failed.");
                Require(typedEvents == 7 && idleReached, "The routed immediate-input sequence did not complete.");
                RoutedNavigationInputContractEvidence = "PASS: physical-mouse activation callback with late bubbling surface focus, then routed Tab/Right/Left/rejection and back-click/actual scroll/re-entry; " +
                    "24 queued Render callbacks; 7 real TextInput compositions before ContextIdle; immediate two-character typing retained across queued focus callbacks; native mouse input still requires owned-process runtime proof; routed-key ms=" +
                    string.Join(",", keyTimes.Select(value => value.ToString("0.###", CultureInfo.InvariantCulture)));
                return true;
            }
            catch (Exception ex)
            {
                RoutedNavigationInputContractEvidence = "FAIL: " + ex.Message;
                return false;
            }
            finally
            {
                host.Close();
                if (application is not null)
                {
                    application.MainWindow = previousMainWindow!;
                    application.ShutdownMode = previousShutdownMode;
                }
            }
        }

        private bool HandleSnapshotChanged()
        {
            if (!_directCanonicalEditing)
            {
                UpdateApplyState();
                return true;
            }

            var changes = GetChanges();
            if (changes.Count == 0) return true;
            if (!_applyChanges(changes))
            {
                foreach (var change in changes)
                {
                    change.Row.Cells[change.ColumnIndex] = change.OldValue;
                }
                _surface.InvalidateVisual();
                _status.Text = "Invalid value was not applied; the cell was restored.";
                _explicitSameValueCommits.Clear();
                return false;
            }
            RefreshChangedRowsFromSources(changes);
            if (_reloadAfterApply)
            {
                RefreshCurrentRowsFromSources();
                _explicitSameValueCommits.Clear();
                UpdateApplyState();
                _status.Text = $"Saved {changes.Count:N0} changed field(s) through the canonical auto-save workflow.";
                return true;
            }
            foreach (var row in _rows)
            {
                Array.Copy(row.Cells, row.OriginalCells, row.Cells.Length);
            }
            _explicitSameValueCommits.Clear();
            UpdateApplyState();
            _status.Text = $"Saved {changes.Count:N0} changed field(s) through the canonical Materials auto-save workflow.";
            return true;
        }

        private void RefreshChangedRowsFromSources(
            IReadOnlyList<MaterialsPrototypeChange> changes)
        {
            foreach (var row in changes.Select(change => change.Row).Distinct())
            {
                if (_cellText is null) RefreshPrototypeRowFromSource(row, _columns);
                else RefreshFormattedRow(row);
            }
            _surface.InvalidateVisual();
        }

        private void RefreshFormattedRow(MaterialsPrototypeRow row)
        {
            for (var columnIndex = 0; columnIndex < _columns.Count; columnIndex++)
            {
                var property = _columns[columnIndex].PropertyName;
                var value = _cellText is null ? PrototypeCellText(row.Source, property) : _cellText(row.Source, property);
                row.Cells[columnIndex] = value;
                row.OriginalCells[columnIndex] = value;
            }
        }

        private void RefreshCurrentRowsFromSources()
        {
            foreach (var row in _rows) RefreshFormattedRow(row);
            _surface.InvalidateVisual();
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            CloseEditor(commit: true);
            var changes = GetChanges();
            if (changes.Count == 0) return;
            var materialCount = changes.Select(change => change.Row.MaterialId).Distinct(StringComparer.OrdinalIgnoreCase).Count();
            var confirmation = MessageBox.Show(
                Window.GetWindow(this),
                $"Apply {changes.Count:N0} changed field(s) across {materialCount:N0} MaterialID(s) to canonical Materials?\n\n" +
                "This will enter the normal validation and SQLite auto-save workflow. No application files are changed.",
                "Apply Materials Prototype Changes",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning,
                MessageBoxResult.No);
            if (confirmation != MessageBoxResult.Yes) return;

            if (!_applyChanges(changes)) return;
            foreach (var row in _rows)
            {
                Array.Copy(row.Cells, row.OriginalCells, row.Cells.Length);
            }
            UpdateApplyState();
            _status.Text = $"Applied {changes.Count:N0} changed field(s) to canonical Materials; normal validation/auto-save queued.";
        }

        private void ReloadButton_Click(object sender, RoutedEventArgs e)
        {
            ReloadFromCanonical("current Materials filters/data");
        }

        public bool ReloadFromCanonical(string reason)
        {
            return SynchronizeFromCanonical(reason, preferredSelection: null, resetVerticalOffset: true);
        }

        public void SelectCanonicalSource(object source, bool ensureVisible = true)
        {
            // Parent transitions commit explicitly; a background refresh must preserve the current editor.
            if (_flexibleNavigation && _activeEditor is not null) return;
            _surface.SelectSource(source, ensureVisible);
        }

        public bool SynchronizeFromCanonical(
            string reason,
            object? preferredSelection = null,
            bool resetVerticalOffset = false,
            bool preserveActiveEditor = false,
            bool preserveViewport = false)
        {
            if (ShouldDeferCanonicalSynchronization(
                    preserveActiveEditor,
                    _activeEditor))
            {
                // Read the latest rows and selection at execution time, never an old edit snapshot.
                _pendingRefresh = () => SynchronizeFromCanonical(reason, resetVerticalOffset: resetVerticalOffset,
                    preserveActiveEditor: true, preserveViewport: true);
                _status.Text = "Refresh queued while the active editor retains focus.";
                return true;
            }

            _pendingRefresh = null;
            if (!CloseEditor(commit: true)) return false;
            var changes = GetChanges();
            if (changes.Count > 0)
            {
                var result = MessageBox.Show(
                    Window.GetWindow(this),
                    $"{changes.Count:N0} unapplied snapshot change(s) remain.\n\n" +
                    "Yes = apply before reload.\n" +
                    "No = discard and reload.\n" +
                    "Cancel = keep the current snapshot.",
                    "Reload Materials Prototype",
                    MessageBoxButton.YesNoCancel,
                    MessageBoxImage.Warning,
                    MessageBoxResult.Cancel);
                if (result == MessageBoxResult.Cancel) return false;
                if (result == MessageBoxResult.Yes && !_applyChanges(changes)) return false;
            }

            var selectedSource = preferredSelection ?? _surface.SelectedSource;
            var reloaded = _reloadRows(_columns);
            var reloadedBySource = reloaded.ToDictionary(row => row.Source);
            var existingSources = _rows.Select(row => row.Source).ToList();
            if (existingSources.Count == reloaded.Count &&
                existingSources.All(reloadedBySource.ContainsKey))
            {
                RefreshCurrentRowsFromSources();
                _surface.SelectSource(selectedSource, ensureVisible: !preserveViewport);
                UpdateApplyState();
                _status.Text = $"Refreshed {_rows.Count:N0} row(s) from {reason}.";
                return true;
            }

            _rows.Clear();
            _rows.AddRange(reloaded);
            _surface.ApplyCurrentSortOrDefault(selectedSource);
            var horizontalOffset = _scrollViewer.HorizontalOffset;
            var verticalOffset = resetVerticalOffset ? 0 : _scrollViewer.VerticalOffset;
            _scrollViewer.ScrollToVerticalOffset(verticalOffset);
            _surface.SetViewport(
                horizontalOffset,
                verticalOffset,
                _scrollViewer.ViewportWidth,
                _scrollViewer.ViewportHeight);
            UpdateApplyState();
            _status.Text = $"Reloaded {_rows.Count:N0} row(s) from {reason}.";
            return true;
        }

        private List<MaterialsPrototypeChange> GetChanges()
        {
            var changes = new List<MaterialsPrototypeChange>();
            for (var rowIndex = 0; rowIndex < _rows.Count; rowIndex++)
            {
                var row = _rows[rowIndex];
                for (var columnIndex = 0; columnIndex < _columns.Count; columnIndex++)
                {
                    var column = _columns[columnIndex];
                    if (column.IsReadOnly || string.IsNullOrWhiteSpace(column.PropertyName) ||
                        (string.Equals(row.Cells[columnIndex], row.OriginalCells[columnIndex], StringComparison.Ordinal) &&
                         !_explicitSameValueCommits.Contains((rowIndex, columnIndex))))
                    {
                        continue;
                    }
                    changes.Add(new MaterialsPrototypeChange(
                        row,
                        column,
                        columnIndex,
                        row.OriginalCells[columnIndex],
                        row.Cells[columnIndex]));
                }
            }
            return changes;
        }

        private void UpdateApplyState()
        {
            var changes = GetChanges();
            _applyButton.IsEnabled = changes.Count > 0;
            _applyButton.Content = changes.Count == 0
                ? "Apply snapshot changes to Materials..."
                : $"Apply {changes.Count:N0} snapshot change(s) to Materials...";
        }
    }

    private sealed class MaterialsRenderingSurface : FrameworkElement
    {
        private const double HeaderHeight = 32;
        private const double RowHeight = 25;
        private readonly bool _flexibleNavigation;
        private readonly Func<object, string?, bool>? _canEditCell;
        private readonly Func<object, string?, bool>? _canNavigateToCell;
        private readonly Func<object, string?, string>? _sortText;
        private readonly Func<object, string?, string?>? _cellToolTip;
        private readonly bool _headerOnlyToolTips;
        private readonly System.Windows.Threading.DispatcherTimer? _headerToolTipTimer;
        private ToolTip? _headerToolTip;
        private int _headerToolTipColumn = -1;
        private readonly int _frozenColumnCount;
        private const double CellPadding = 5;
        private const int TextCacheCapacity = 2048;
        private readonly record struct TextKey(string Text, double Width, double Height, double Dpi,
            Typeface Typeface, Color Color, CultureInfo Culture);
        private readonly Dictionary<TextKey, DrawingGroup> _textDrawings = new();
        private readonly Queue<TextKey> _textOrder = new();
        private static readonly Typeface BodyTypeface = new("Segoe UI");
        private static readonly Typeface HeaderTypeface = new(new FontFamily("Segoe UI"), FontStyles.Normal,
            FontWeights.SemiBold, FontStretches.Normal);
        private readonly TensileSampleValueBrushConverter _tensileBrushConverter = new();
        private readonly ImpactSampleValueBrushConverter _impactBrushConverter = new();
        private readonly List<MaterialsPrototypeColumn> _columns;
        private readonly List<MaterialsPrototypeRow> _rows;
        private double[] _columnOffsets;
        private double[] _columnWidths;
        private double _horizontalOffset;
        private double _verticalOffset;
        private double _viewportWidth = 1;
        private double _viewportHeight = 1;
        private double _contentHeight;
        private int _selectedRow = -1;
        private int _selectedColumn = -1;
        private int _resizingColumn = -1;
        private int _draggingColumn = -1;
        private double _resizeStartX;
        private double _resizeStartWidth;
        private double _columnDragStartX;
        private bool _columnDragMoved;
        private int _sortColumn = -1;
        private bool _sortAscending = true;
        private string? _retainedSortKey;
        private string? _retainedSortProperty;

        public event EventHandler<MaterialsPrototypeRenderEventArgs>? FrameRendered;
        public event EventHandler<MaterialsPrototypeCellEventArgs>? CellActivated;
        public event EventHandler? SnapshotChanged;
        public event EventHandler? LayoutChanged;
        public event Action<Rect>? EnsureCellVisible;
        public event Action<int>? SelectedRowChanged;
        public Func<bool>? CanInteract { get; set; }

        public MaterialsRenderingSurface(
            IReadOnlyList<MaterialsPrototypeColumn> columns,
            IReadOnlyList<MaterialsPrototypeRow> rows,
            bool flexibleNavigation = false,
            Func<object, string?, bool>? canEditCell = null,
            int frozenColumnCount = 0,
            Func<object, string?, bool>? canNavigateToCell = null,
            Func<object, string?, string>? sortText = null,
            Func<object, string?, string?>? cellToolTip = null,
            bool headerOnlyToolTips = false)
        {
            // Inactive tabs keep their row models, but do not need to retain glyph drawings.
            Unloaded += (_, _) =>
            {
                _textDrawings.Clear();
                _textOrder.Clear();
            };
            _flexibleNavigation = flexibleNavigation;
            _canEditCell = canEditCell;
            _canNavigateToCell = canNavigateToCell;
            _sortText = sortText;
            _cellToolTip = cellToolTip;
            _headerOnlyToolTips = headerOnlyToolTips;
            _frozenColumnCount = Math.Clamp(frozenColumnCount, 0, columns.Count);
            _columns = columns as List<MaterialsPrototypeColumn> ?? columns.ToList();
            _rows = rows as List<MaterialsPrototypeRow> ?? rows.ToList();
            _columnOffsets = new double[columns.Count + 1];
            _columnWidths = columns.Select(column => column.Width).ToArray();
            RebuildColumnOffsets();
            Width = Math.Max(1, _columnOffsets[^1]);
            _contentHeight = Math.Max(HeaderHeight + RowHeight, HeaderHeight + rows.Count * RowHeight);
            Height = _contentHeight;
            ClipToBounds = true;
            Focusable = true;
            HorizontalAlignment = HorizontalAlignment.Left;
            VerticalAlignment = VerticalAlignment.Top;
            if (_headerOnlyToolTips)
            {
                // This is one painted element, not one WPF element per header. ToolTipService
                // caches the hovered element, so changing its ToolTip after entering a body
                // cell does not reliably start a new hover. Own the header hover explicitly.
                _headerToolTipTimer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(500)
                };
                _headerToolTipTimer.Tick += (_, _) => OpenHeaderToolTip();
                Unloaded += (_, _) => CloseHeaderToolTip();
                IsVisibleChanged += (_, _) => { if (!IsVisible) CloseHeaderToolTip(); };
            }
        }

        public bool IsCellEditable(int rowIndex, int columnIndex) =>
            rowIndex >= 0 && rowIndex < _rows.Count && columnIndex >= 0 && columnIndex < _columns.Count &&
            !_columns[columnIndex].IsReadOnly && !string.IsNullOrWhiteSpace(_columns[columnIndex].PropertyName) &&
            (_canEditCell?.Invoke(_rows[rowIndex].Source, _columns[columnIndex].PropertyName) ?? true);

        public double FrozenWidth => _columnOffsets[Math.Min(_frozenColumnCount, _columns.Count)];
        public bool SelectedColumnIsFrozen => _selectedColumn >= 0 && _selectedColumn < _frozenColumnCount;
        public string? SelectedMaterialId => _selectedRow >= 0 && _selectedRow < _rows.Count ? _rows[_selectedRow].MaterialId : null;
        public string? SelectedColumnKey => _selectedColumn >= 0 && _selectedColumn < _columns.Count ? PrototypeColumnKey(_columns[_selectedColumn]) : null;
        public string? SortColumnKey => _retainedSortKey ?? (_sortColumn >= 0 && _sortColumn < _columns.Count ? PrototypeColumnKey(_columns[_sortColumn]) : null);
        public bool SortAscending => _sortAscending;
        public Rect SelectedLogicalBounds => _selectedRow < 0 || _selectedColumn < 0 ? Rect.Empty : new Rect(
            _columnOffsets[_selectedColumn], HeaderHeight + _selectedRow * RowHeight, _columnWidths[_selectedColumn], RowHeight);
        public Rect GetCellDisplayBounds(int row, int column) => new(ColumnDisplayX(column),
            HeaderHeight + row * RowHeight, _columnWidths[column], RowHeight);

        public void ReplaceColumns(string? sortKey, bool ascending)
        {
            _columnWidths = _columns.Select(column => column.Width).ToArray();
            _columnOffsets = new double[_columns.Count + 1];
            RebuildColumnOffsets();
            _retainedSortKey = sortKey;
            _sortColumn = _columns.FindIndex(column => PrototypeColumnKey(column) == sortKey);
            if (_sortColumn >= 0) _retainedSortProperty = _columns[_sortColumn].PropertyName;
            _sortAscending = ascending;
            _selectedColumn = -1;
            _resizingColumn = _draggingColumn = -1;
            Width = Math.Max(1, _columnOffsets[^1]);
            InvalidateMeasure(); InvalidateVisual();
        }

        public void RestoreSelection(string? materialId, string? columnKey)
        {
            _selectedRow = materialId is null ? -1 : _rows.FindIndex(row => string.Equals(row.MaterialId, materialId, StringComparison.OrdinalIgnoreCase));
            _selectedColumn = _selectedRow < 0 ? -1 : _columns.FindIndex(column => PrototypeColumnKey(column) == columnKey);
            if (_selectedRow >= 0 && _selectedColumn < 0) _selectedColumn = Math.Min(_frozenColumnCount, _columns.Count - 1);
            InvalidateVisual();
        }

        public bool SelectCell(string materialId, string property)
        {
            var row = _rows.FindIndex(item => string.Equals(item.MaterialId, materialId, StringComparison.OrdinalIgnoreCase));
            var column = _columns.FindIndex(item => string.Equals(item.PropertyName, property, StringComparison.Ordinal));
            if (row < 0 || column < 0) return false;
            var rowChanged = _selectedRow != row;
            _selectedRow = row; _selectedColumn = column;
            if (rowChanged) SelectedRowChanged?.Invoke(row);
            InvalidateVisual();
            return true;
        }

        public void ActivateSelectedCell()
        {
            if (_selectedRow < 0 || _selectedColumn < 0) return;
            if (IsCellEditable(_selectedRow, _selectedColumn) && _columns[_selectedColumn].EditorKind != MaterialsPrototypeEditorKind.CheckBox)
                ActivateCurrentCell(checkBoxHit: false);
            else { Focus(); Keyboard.Focus(this); }
        }

        private double ColumnDisplayX(int column) => _columnOffsets[column] + (column < _frozenColumnCount ? _horizontalOffset : 0);

        private void RebuildColumnOffsets()
        {
            _columnOffsets[0] = 0;
            for (var index = 0; index < _columns.Count; index++)
            {
                _columnOffsets[index + 1] = _columnOffsets[index] + _columnWidths[index];
            }
        }

        public Vector ViewportOffset => new(_horizontalOffset, _verticalOffset);

        public void SetViewport(double horizontalOffset, double verticalOffset, double viewportWidth, double viewportHeight)
        {
            if (horizontalOffset != _horizontalOffset || verticalOffset != _verticalOffset)
                CloseHeaderToolTip();
            if (double.IsFinite(viewportWidth) && viewportWidth > 1)
            {
                _viewportWidth = viewportWidth;
            }
            if (double.IsFinite(viewportHeight) && viewportHeight > 1)
            {
                _viewportHeight = viewportHeight;
            }
            Height = Math.Max(_contentHeight, _viewportHeight);
            _horizontalOffset = Math.Clamp(
                double.IsFinite(horizontalOffset) ? horizontalOffset : 0,
                0,
                Math.Max(0, Width - _viewportWidth));
            _verticalOffset = Math.Clamp(
                double.IsFinite(verticalOffset) ? verticalOffset : 0,
                0,
                Math.Max(0, _contentHeight - _viewportHeight));
            InvalidateVisual();
        }

        public void MoveFromEditor(int rowIndex, int columnIndex, int rowDelta, int columnDelta)
        {
            if (_flexibleNavigation)
            {
                if (_rows.Count == 0 || _columns.Count == 0) return;
                var destination = FindFlexibleDestination(rowIndex, columnIndex, rowDelta, columnDelta);
                _selectedRow = destination.Row;
                _selectedColumn = destination.Column;
                if (_selectedRow != rowIndex) SelectedRowChanged?.Invoke(_selectedRow);
            }
            else
            {
                _selectedRow = Math.Clamp(rowIndex + rowDelta, 0, Math.Max(0, _rows.Count - 1));
                _selectedColumn = Math.Clamp(columnIndex + columnDelta, 0, Math.Max(0, _columns.Count - 1));
            }
            if (_flexibleNavigation && (_selectedRow < 0 || _selectedRow >= _rows.Count ||
                _selectedColumn < 0 || _selectedColumn >= _columns.Count)) return;
            var navigationSource = SelectedSource;
            var navigationColumn = _selectedColumn;
            var bounds = CurrentCellBounds();
            EnsureCellVisible?.Invoke(bounds);
            InvalidateVisual();
            void ActivateDestination()
            {
                if (_flexibleNavigation && (!ReferenceEquals(navigationSource, SelectedSource) ||
                    navigationColumn != _selectedColumn || _selectedColumn < 0 || _selectedColumn >= _columns.Count)) return;
                var column = _columns[_selectedColumn];
                if (IsCellEditable(_selectedRow, _selectedColumn) &&
                    column.EditorKind != MaterialsPrototypeEditorKind.CheckBox)
                {
                    ActivateCurrentCell(checkBoxHit: false);
                }
                else
                {
                    Focus();
                    Keyboard.Focus(this);
                }
            }
            if (_flexibleNavigation) ActivateDestination();
            else _ = Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, ActivateDestination);
        }

        private (int Row, int Column) FindFlexibleDestination(int row, int column, int rowDelta, int columnDelta)
        {
            var original = (Row: row, Column: column);
            if (rowDelta == 0 && columnDelta == 0) return original;
            for (var attempt = 0; attempt < _rows.Count * _columns.Count; attempt++)
            {
                row += Math.Sign(rowDelta);
                column += Math.Sign(columnDelta);
                if (column >= _columns.Count) { column = 0; row++; }
                else if (column < 0) { column = _columns.Count - 1; row--; }
                if (row < 0 || row >= _rows.Count) return original;
                var candidate = _columns[column];
                if (IsCellEditable(row, column) && (_canNavigateToCell?.Invoke(_rows[row].Source, candidate.PropertyName) ?? true) &&
                    candidate.CellKind is not (FastGridCellKind.Computed or FastGridCellKind.Spacer))
                    return (row, column);
            }
            return original;
        }

        public static bool RunFlexibleNavigationContractVerification()
        {
            var columns = new List<MaterialsPrototypeColumn>
            {
                new("Session", 120, "SessionLabel", false, MaterialsPrototypeEditorKind.Text, []),
                new("Computed", 80, "Computed", true, MaterialsPrototypeEditorKind.Text, [], FastGridCellKind.Computed),
                new("Notes", 120, "Notes", false, MaterialsPrototypeEditorKind.Text, [])
            };
            var rows = new List<MaterialsPrototypeRow>
            {
                new(new object(), "B", ["Test Session 10", "", ""], ["Test Session 10", "", ""], () => true),
                new(new object(), "A", ["Test Session 2", "", ""], ["Test Session 2", "", ""], () => true)
            };
            var surface = new MaterialsRenderingSurface(columns, rows, flexibleNavigation: true);
            if (surface.FindFlexibleDestination(0, 0, 0, 1) != (0, 2) ||
                surface.FindFlexibleDestination(0, 2, 0, 1) != (1, 0) ||
                surface.FindFlexibleDestination(1, 0, 0, -1) != (0, 2) ||
                surface.FindFlexibleDestination(0, 0, 1, 0) != (1, 0)) return false;
            surface.ApplyCurrentSortOrDefault();
            if (rows[0].MaterialId != "B") return false;
            surface.SortRowsCore(0, ascending: true);
            if (rows[0].Cells[0] != "Test Session 2") return false;
            surface.SelectSource(rows[0].Source, ensureVisible: false);
            surface.SelectSource(null);
            return surface.SelectedSource is null;
        }

        public static bool RunConditionalReadOnlyContractVerification()
        {
            var allowed = new object();
            var columns = new List<MaterialsPrototypeColumn>
            {
                new("Before", 80, "Before", false, MaterialsPrototypeEditorKind.Text, []),
                new("Conditional", 80, "Conditional", false, MaterialsPrototypeEditorKind.CheckBox, []),
                new("After", 80, "After", false, MaterialsPrototypeEditorKind.Text, [])
            };
            var rows = new List<MaterialsPrototypeRow>
            {
                new(new object(), "A", ["", "□", ""], ["", "□", ""], () => true),
                new(allowed, "B", ["", "□", ""], ["", "□", ""], () => true)
            };
            var surface = new MaterialsRenderingSurface(columns, rows, flexibleNavigation: true,
                canEditCell: (source, property) => property != "Conditional" || ReferenceEquals(source, allowed));
            if (surface.IsCellEditable(0, 1) || !surface.IsCellEditable(1, 1) ||
                surface.FindFlexibleDestination(0, 0, 0, 1) != (0, 2) ||
                surface.FindFlexibleDestination(1, 2, 0, -1) != (1, 1)) return false;
            surface._selectedRow = 0; surface._selectedColumn = 1;
            surface.ToggleCurrentCheckBox();
            surface.PasteCurrentCell(); // Disabled-cell path returns before consulting the owner's clipboard.
            if (rows[0].Cells[1] != "□") return false;
            surface._selectedRow = 1;
            surface.ToggleCurrentCheckBox();
            return rows[1].Cells[1] == "✓";
        }

        public static bool RunFrozenViewportContractVerification()
        {
            var columns = Enumerable.Range(0, 33).Select(i => new MaterialsPrototypeColumn(
                "Column " + i, 100, "P" + i, i < 3, MaterialsPrototypeEditorKind.Text, [])).ToList();
            var rows = Enumerable.Range(0, 50).Select(i => new MaterialsPrototypeRow(new object(), "M" + i,
                new string[33], new string[33], () => true)).ToList();
            var surface = new MaterialsRenderingSurface(columns, rows, flexibleNavigation: true, frozenColumnCount: 3,
                canNavigateToCell: (_, property) => property != "P4");
            surface.SetViewport(1500, 250, 600, 200);
            if (surface.FrozenWidth != 300 || surface._verticalOffset != 250 || surface.ColumnDisplayX(0) != 1500 ||
                surface.ColumnDisplayX(2) != 1700 || surface.FindColumnAt(1505) != 0 || surface.FindColumnAt(1705) != 2 ||
                surface.FindColumnAt(1805) != 18 || surface.FindHeaderSeparator(1600) != 0 || surface.FindHeaderSeparator(1900) != 18) return false;
            if (!surface.SelectCell("M12", "P1") || surface.CurrentCellBounds().Left != 1600 ||
                surface.CurrentCellBounds().Top != 332 || surface.SelectedLogicalBounds.Left != 100) return false;
            surface.MoveColumn(3, 0); surface.MoveColumn(1, 5);
            if (columns[0].PropertyName != "P0" || columns[1].PropertyName != "P1" || columns[3].PropertyName != "P3") return false;
            if (surface.FindFlexibleDestination(12, 3, 0, 1) != (12, 5) || !surface.SelectCell("M12", "P4")) return false;
            surface.SetViewport(2200, 250, 600, 200);
            return surface.SelectedMaterialId == "M12" && surface.ColumnDisplayX(1) == 2300 &&
                surface.FindColumnAt(2305) == 1 && surface._verticalOffset == 250 && surface.SelectedLogicalBounds.Left == 400 &&
                RunRawPrecisionSortVerification() && RunCellToolTipContractVerification();
        }

        private static bool RunCellToolTipContractVerification()
        {
            var columns = new List<MaterialsPrototypeColumn>
            {
                new("Read-only", 100, "Value", true, MaterialsPrototypeEditorKind.Text, [], ToolTipText: "Static help")
            };
            var first = new object(); var second = new object();
            var rows = new List<MaterialsPrototypeRow>
            {
                new(first, "A", ["1"], ["1"], () => true),
                new(second, "B", ["2"], ["2"], () => true)
            };
            var calls = 0;
            var surface = new MaterialsRenderingSurface(columns, rows, cellToolTip: (source, property) =>
            {
                calls++;
                return ReferenceEquals(source, second) && property == "Value" ? "Row B reason" : "";
            });
            surface.SetViewport(0, 0, 100, 100);
            if (surface.ResolveCellToolTip(new Point(5, 5)) != "Static help" || calls != 0) return false;
            if (surface.ResolveCellToolTip(new Point(5, HeaderHeight + 1)) != "Static help" || calls != 1) return false;
            if (surface.ResolveCellToolTip(new Point(5, HeaderHeight + RowHeight + 1)) != "Row B reason" || calls != 2) return false;
            var legacy = new MaterialsRenderingSurface(columns, rows);
            legacy.SetViewport(0, 0, 100, 100);
            return legacy.ResolveCellToolTip(new Point(5, HeaderHeight + RowHeight + 1)) == "Static help" &&
                RunHeaderOnlyToolTipContractVerification();
        }

        private static bool RunHeaderOnlyToolTipContractVerification()
        {
            var columns = Enumerable.Range(0, 16).Select(index => new MaterialsPrototypeColumn(
                "Column " + index, 100, "P" + index, index % 2 == 0, MaterialsPrototypeEditorKind.Text, [],
                ToolTipText: "Header " + index)).ToList();
            var rows = Enumerable.Range(0, 20).Select(index => new MaterialsPrototypeRow(new object(), "M" + index,
                new string[16], new string[16], () => true)).ToList();
            var calls = 0;
            var surface = new MaterialsRenderingSurface(columns, rows, frozenColumnCount: 1,
                canEditCell: (_, property) => property != "P11", cellToolTip: (_, _) =>
                {
                    calls++;
                    return "Unexpected body callback";
                }, headerOnlyToolTips: true);
            surface.SetViewport(1000, 100, 350, 200);
            if (surface.ResolveCellToolTip(new Point(1005, 105)) != "Header 0" ||
                surface.ResolveCellToolTip(new Point(1110, 105)) != "Header 11") return false;
            foreach (var y in new[] { 135d, 160d, 185d })
                if (surface.ResolveCellToolTip(new Point(1005, y)) is not null ||
                    surface.ResolveCellToolTip(new Point(1110, y)) is not null) return false;
            surface.SetViewport(1200, 150, 350, 200);
            if (!(surface.ResolveCellToolTip(new Point(1205, 155)) == "Header 0" &&
                surface.ResolveCellToolTip(new Point(1310, 155)) == "Header 13" &&
                surface.ResolveCellToolTip(new Point(1205, 185)) is null &&
                surface.ResolveCellToolTip(new Point(1310, 210)) is null && calls == 0)) return false;
            // Verify the hover lifecycle as well as text lookup: entering the body first
            // must not prevent the next header from scheduling its own popup.
            surface.UpdateHeaderToolTip(new Point(1205, 185));
            surface.UpdateHeaderToolTip(new Point(1205, 155));
            var pending = surface._headerToolTip;
            if (pending?.Content as string != "Header 0" || pending.IsOpen ||
                surface._headerToolTipTimer?.IsEnabled != true) return false;
            surface.UpdateHeaderToolTip(new Point(1206, 155));
            if (!ReferenceEquals(pending, surface._headerToolTip)) return false;
            surface.UpdateHeaderToolTip(new Point(1205, 185));
            if (surface._headerToolTip is not null || surface._headerToolTipTimer.IsEnabled) return false;
            surface.UpdateHeaderToolTip(new Point(1310, 155));
            surface.SetViewport(1200, 175, 350, 200);
            if (surface._headerToolTip is not null || surface._headerToolTipTimer.IsEnabled) return false;
            surface.UpdateHeaderToolTip(new Point(1205, 180));
            surface.OnMouseLeave(new MouseEventArgs(Mouse.PrimaryDevice, Environment.TickCount));
            return surface._headerToolTip is null && !surface._headerToolTipTimer.IsEnabled && calls == 0;
        }

        private static bool RunRawPrecisionSortVerification()
        {
            var columns = new List<MaterialsPrototypeColumn> { new("Rounded", 80, "Number", true, MaterialsPrototypeEditorKind.Text, []) };
            var rows = new List<MaterialsPrototypeRow>
            {
                new(1.234d, "A", ["1.23"], ["1.23"], () => true),
                new(1.231d, "B", ["1.23"], ["1.23"], () => true)
            };
            var surface = new MaterialsRenderingSurface(columns, rows, sortText: (source, _) => ((double)source).ToString("G17", CultureInfo.InvariantCulture));
            surface.SortRowsCore(0, ascending: true);
            return rows[0].MaterialId == "B" && rows[1].MaterialId == "A";
        }

        public IReadOnlyList<WorkflowColumnLayout> CaptureLayout() =>
            _columns
                .Select((column, index) => new WorkflowColumnLayout(
                    PrototypeColumnKey(column),
                    _columnWidths[index],
                    index))
                .ToList();

        public void ResetLayout(IReadOnlyList<MaterialsPrototypeColumn> defaultColumns)
        {
            if (defaultColumns.Count != _columns.Count) return;

            for (var targetIndex = 0; targetIndex < defaultColumns.Count; targetIndex++)
            {
                var targetKey = PrototypeColumnKey(defaultColumns[targetIndex]);
                var sourceIndex = -1;
                for (var index = targetIndex; index < _columns.Count; index++)
                {
                    if (!string.Equals(PrototypeColumnKey(_columns[index]), targetKey, StringComparison.Ordinal)) continue;
                    sourceIndex = index;
                    break;
                }
                if (sourceIndex < 0) return;
                if (sourceIndex != targetIndex)
                {
                    MoveColumn(sourceIndex, targetIndex);
                }
                _columnWidths[targetIndex] = Math.Clamp(defaultColumns[targetIndex].Width, 50, 500);
            }

            RebuildColumnOffsets();
            Width = Math.Max(1, _columnOffsets[^1]);
            InvalidateMeasure();
            InvalidateVisual();
            LayoutChanged?.Invoke(this, EventArgs.Empty);
        }

        public object? SelectedSource =>
            _selectedRow >= 0 && _selectedRow < _rows.Count
                ? _rows[_selectedRow].Source
                : null;

        public void SelectSource(object? source, bool ensureVisible = true)
        {
            if (source is null)
            {
                if (_flexibleNavigation)
                {
                    _selectedRow = -1;
                    _selectedColumn = -1;
                    InvalidateVisual();
                }
                return;
            }
            var rowIndex = _rows.FindIndex(row => ReferenceEquals(row.Source, source));
            if (rowIndex < 0) return;
            _selectedRow = rowIndex;
            _selectedColumn = Math.Max(0, _selectedColumn);
            if (ensureVisible)
            {
                EnsureCellVisible?.Invoke(CurrentCellBounds());
            }
            InvalidateVisual();
        }

        public void ReplaceRows(object? selectedSource = null)
        {
            _selectedRow = selectedSource is null
                ? -1
                : _rows.FindIndex(row => ReferenceEquals(row.Source, selectedSource));
            if (_selectedRow < 0) _selectedColumn = -1;
            _contentHeight = Math.Max(HeaderHeight + RowHeight, HeaderHeight + _rows.Count * RowHeight);
            Height = Math.Max(_contentHeight, _viewportHeight);
            InvalidateMeasure();
            InvalidateVisual();
        }

        public void ApplyCurrentSortOrDefault(object? selectedSource = null)
        {
            if (_sortColumn >= 0)
            {
                SortRowsCore(_sortColumn, _sortAscending);
            }
            else if (_sortText is not null && _retainedSortProperty is not null)
            {
                SortRowsByRawProperty(_retainedSortProperty, _sortAscending);
            }
            else if (!_flexibleNavigation)
            {
                _rows.Sort((left, right) =>
                    CompareCanonicalMaterialIds(left.MaterialId, right.MaterialId));
            }
            ReplaceRows(selectedSource);
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            CloseHeaderToolTip();
            base.OnMouseLeftButtonDown(e);
            if (_flexibleNavigation && CanInteract?.Invoke() == false)
            {
                e.Handled = true;
                return;
            }
            Focus();
            var position = e.GetPosition(this);
            if (position.Y >= _verticalOffset && position.Y < _verticalOffset + HeaderHeight)
            {
                var separator = FindHeaderSeparator(position.X);
                if (separator >= 0)
                {
                    _resizingColumn = separator;
                    _resizeStartX = position.X;
                    _resizeStartWidth = _columnWidths[separator];
                    CaptureMouse();
                    e.Handled = true;
                }
                else
                {
                    _draggingColumn = FindColumnAt(position.X);
                    _columnDragStartX = position.X;
                    _columnDragMoved = false;
                    if (_draggingColumn >= 0)
                    {
                        CaptureMouse();
                        e.Handled = true;
                    }
                }
                return;
            }
            var rowIndex = (int)Math.Floor((position.Y - HeaderHeight) / RowHeight);
            if (rowIndex >= 0 && rowIndex < _rows.Count)
            {
                var selectedRowChanged = _selectedRow != rowIndex;
                _selectedRow = rowIndex;
                _selectedColumn = FindColumnAt(position.X);
                InvalidateVisual();
                if (selectedRowChanged)
                {
                    SelectedRowChanged?.Invoke(_selectedRow);
                }
                var columnIndex = _selectedColumn;
                if (columnIndex >= 0)
                {
                    var cellBounds = new Rect(
                        ColumnDisplayX(columnIndex),
                        HeaderHeight + rowIndex * RowHeight,
                        _columnWidths[columnIndex],
                        RowHeight);
                    var checkBoxBounds = new Rect(
                        cellBounds.X + Math.Max(3, (cellBounds.Width - 14) / 2),
                        cellBounds.Y + Math.Max(3, (cellBounds.Height - 14) / 2),
                        14,
                        14);
                    CellActivated?.Invoke(this, new MaterialsPrototypeCellEventArgs(
                        rowIndex,
                        columnIndex,
                        cellBounds,
                        checkBoxBounds.Contains(position)));
                }
            }
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);
            if (_flexibleNavigation && CanInteract?.Invoke() == false)
            {
                e.Handled = true;
                return;
            }
            if (_rows.Count == 0 || _columns.Count == 0) return;
            if (_selectedRow < 0) _selectedRow = 0;
            if (_selectedColumn < 0) _selectedColumn = 0;

            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0 && e.Key == Key.C)
            {
                Clipboard.SetText(_rows[_selectedRow].Cells[_selectedColumn] ?? string.Empty);
                e.Handled = true;
                return;
            }
            if ((Keyboard.Modifiers & ModifierKeys.Control) != 0 && e.Key == Key.V)
            {
                PasteCurrentCell();
                e.Handled = true;
                return;
            }

            if (_flexibleNavigation)
            {
                var movement = e.Key switch
                {
                    Key.Left => (Row: 0, Column: -1),
                    Key.Right => (Row: 0, Column: 1),
                    Key.Up => (Row: -1, Column: 0),
                    Key.Down => (Row: 1, Column: 0),
                    Key.Tab => (Row: 0, Column: Keyboard.Modifiers.HasFlag(ModifierKeys.Shift) ? -1 : 1),
                    _ => (Row: 0, Column: 0)
                };
                if (movement.Row != 0 || movement.Column != 0)
                {
                    MoveFromEditor(_selectedRow, _selectedColumn, movement.Row, movement.Column);
                    e.Handled = true;
                    return;
                }
            }

            var previousRow = _selectedRow;
            var moved = true;
            switch (e.Key)
            {
                case Key.Left:
                    _selectedColumn = Math.Max(0, _selectedColumn - 1);
                    break;
                case Key.Right:
                    _selectedColumn = Math.Min(_columns.Count - 1, _selectedColumn + 1);
                    break;
                case Key.Up:
                    _selectedRow = Math.Max(0, _selectedRow - 1);
                    break;
                case Key.Down:
                    _selectedRow = Math.Min(_rows.Count - 1, _selectedRow + 1);
                    break;
                case Key.Tab:
                    _selectedColumn = Keyboard.Modifiers.HasFlag(ModifierKeys.Shift)
                        ? Math.Max(0, _selectedColumn - 1)
                        : Math.Min(_columns.Count - 1, _selectedColumn + 1);
                    break;
                case Key.Enter:
                case Key.F2:
                    ActivateCurrentCell(checkBoxHit: false);
                    e.Handled = true;
                    return;
                case Key.Space when _columns[_selectedColumn].EditorKind == MaterialsPrototypeEditorKind.CheckBox:
                    ToggleCurrentCheckBox();
                    e.Handled = true;
                    return;
                default:
                    moved = false;
                    break;
            }

            if (!moved) return;
            if (_selectedRow != previousRow)
            {
                SelectedRowChanged?.Invoke(_selectedRow);
            }
            EnsureCellVisible?.Invoke(CurrentCellBounds());
            InvalidateVisual();
            ActivateSelectedEditableAfterNavigation();
            e.Handled = true;
        }

        private void ActivateSelectedEditableAfterNavigation()
        {
            var column = _columns[_selectedColumn];
            if (!IsCellEditable(_selectedRow, _selectedColumn) ||
                column.EditorKind == MaterialsPrototypeEditorKind.CheckBox)
            {
                return;
            }

            _ = Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Input, () =>
                ActivateCurrentCell(checkBoxHit: false));
        }

        private void PasteCurrentCell()
        {
            var column = _columns[_selectedColumn];
            if (!IsCellEditable(_selectedRow, _selectedColumn) || !Clipboard.ContainsText()) return;
            var text = Clipboard.GetText();
            if (column.EditorKind == MaterialsPrototypeEditorKind.CheckBox)
            {
                var normalized = text.Trim();
                if (normalized.Equals("true", StringComparison.OrdinalIgnoreCase) ||
                    normalized.Equals("yes", StringComparison.OrdinalIgnoreCase) ||
                    normalized == "1" ||
                    normalized == "✓")
                    _rows[_selectedRow].Cells[_selectedColumn] = "✓";
                else if (normalized.Equals("false", StringComparison.OrdinalIgnoreCase) ||
                         normalized.Equals("no", StringComparison.OrdinalIgnoreCase) ||
                         normalized == "0" ||
                         normalized == "□")
                    _rows[_selectedRow].Cells[_selectedColumn] = "□";
                else
                    return;
            }
            else if (column.EditorKind == MaterialsPrototypeEditorKind.ComboBox)
            {
                var choice = column.Choices.FirstOrDefault(value =>
                    string.Equals(value, text.Trim(), StringComparison.OrdinalIgnoreCase));
                if (choice is null) return;
                _rows[_selectedRow].Cells[_selectedColumn] = choice;
            }
            else
            {
                _rows[_selectedRow].Cells[_selectedColumn] = text;
            }
            SnapshotChanged?.Invoke(this, EventArgs.Empty);
            InvalidateVisual();
        }

        private void ToggleCurrentCheckBox()
        {
            var column = _columns[_selectedColumn];
            if (!IsCellEditable(_selectedRow, _selectedColumn) || column.EditorKind != MaterialsPrototypeEditorKind.CheckBox) return;
            _rows[_selectedRow].Cells[_selectedColumn] =
                _rows[_selectedRow].Cells[_selectedColumn] == "✓" ? "□" : "✓";
            SnapshotChanged?.Invoke(this, EventArgs.Empty);
            InvalidateVisual();
        }

        private void ActivateCurrentCell(bool checkBoxHit)
        {
            var bounds = CurrentCellBounds();
            CellActivated?.Invoke(this, new MaterialsPrototypeCellEventArgs(
                _selectedRow,
                _selectedColumn,
                bounds,
                checkBoxHit,
                KeyboardActivation: true));
        }

        private Rect CurrentCellBounds() => new(
            ColumnDisplayX(_selectedColumn),
            HeaderHeight + _selectedRow * RowHeight,
            _columnWidths[_selectedColumn],
            RowHeight);

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var position = e.GetPosition(this);
            if (_resizingColumn >= 0 && e.LeftButton == MouseButtonState.Pressed)
            {
                _columnWidths[_resizingColumn] = Math.Clamp(
                    _resizeStartWidth + position.X - _resizeStartX,
                    50,
                    500);
                RebuildColumnOffsets();
                Width = Math.Max(1, _columnOffsets[^1]);
                Cursor = Cursors.SizeWE;
                InvalidateMeasure();
                InvalidateVisual();
                e.Handled = true;
                return;
            }
            if (_draggingColumn >= 0 && e.LeftButton == MouseButtonState.Pressed)
            {
                if (_draggingColumn < _frozenColumnCount)
                {
                    if (Math.Abs(position.X - _columnDragStartX) >= 8) _columnDragMoved = true;
                    e.Handled = true;
                    return;
                }
                if (Math.Abs(position.X - _columnDragStartX) >= 8)
                {
                    _columnDragMoved = true;
                    var targetColumn = FindColumnAt(position.X);
                    if (targetColumn >= _frozenColumnCount && targetColumn != _draggingColumn)
                    {
                        MoveColumn(_draggingColumn, targetColumn);
                        _draggingColumn = targetColumn;
                        _columnDragStartX = position.X;
                    }
                }
                Cursor = Cursors.SizeAll;
                e.Handled = true;
                return;
            }

            Cursor = position.Y >= _verticalOffset &&
                     position.Y < _verticalOffset + HeaderHeight &&
                     FindHeaderSeparator(position.X) >= 0
                ? Cursors.SizeWE
                : Cursors.Arrow;
            if (_headerOnlyToolTips)
                UpdateHeaderToolTip(position);
            else
                ToolTip = ResolveCellToolTip(position);
        }

        protected override void OnMouseLeave(MouseEventArgs e)
        {
            CloseHeaderToolTip();
            base.OnMouseLeave(e);
        }

        private void UpdateHeaderToolTip(Point position)
        {
            var text = ResolveCellToolTip(position);
            var column = string.IsNullOrWhiteSpace(text) ? -1 : FindColumnAt(position.X);
            if (column == _headerToolTipColumn) return;
            CloseHeaderToolTip();
            if (column < 0 || Mouse.LeftButton != MouseButtonState.Released ||
                Mouse.RightButton != MouseButtonState.Released) return;
            _headerToolTipColumn = column;
            _headerToolTip = new ToolTip
            {
                Content = text,
                PlacementTarget = this,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Mouse,
                Focusable = false,
                StaysOpen = true
            };
            _headerToolTipTimer?.Start();
        }

        private void OpenHeaderToolTip()
        {
            _headerToolTipTimer?.Stop();
            if (_headerToolTip is null || !IsMouseOver || !IsVisible ||
                Window.GetWindow(this)?.IsActive != true ||
                ResolveCellToolTip(Mouse.GetPosition(this)) != _headerToolTip.Content as string)
            {
                CloseHeaderToolTip();
                return;
            }
            _headerToolTip.IsOpen = true;
        }

        private void CloseHeaderToolTip()
        {
            _headerToolTipTimer?.Stop();
            if (_headerToolTip is not null) _headerToolTip.IsOpen = false;
            _headerToolTip = null;
            _headerToolTipColumn = -1;
        }

        private string? ResolveCellToolTip(Point position)
        {
            var columnIndex = FindColumnAt(position.X);
            if (columnIndex < 0 || columnIndex >= _columns.Count) return null;
            var column = _columns[columnIndex];
            if (_headerOnlyToolTips && (position.Y < _verticalOffset || position.Y >= _verticalOffset + HeaderHeight)) return null;
            if (_cellToolTip is not null && position.Y >= _verticalOffset + HeaderHeight)
            {
                var rowIndex = (int)Math.Floor((position.Y - HeaderHeight) / RowHeight);
                if (rowIndex >= 0 && rowIndex < _rows.Count)
                {
                    var contextual = _cellToolTip(_rows[rowIndex].Source, column.PropertyName);
                    if (!string.IsNullOrWhiteSpace(contextual)) return contextual;
                }
            }
            return column.ToolTipText;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);
            if (_resizingColumn < 0 && _draggingColumn < 0) return;
            var sortColumn = _resizingColumn < 0 && _draggingColumn >= 0 && !_columnDragMoved
                ? _draggingColumn
                : -1;
            _resizingColumn = -1;
            _draggingColumn = -1;
            ReleaseMouseCapture();
            Cursor = Cursors.Arrow;
            if (sortColumn >= 0)
            {
                SortRows(sortColumn);
            }
            else
            {
                LayoutChanged?.Invoke(this, EventArgs.Empty);
            }
            e.Handled = true;
        }

        private void SortRows(int columnIndex)
        {
            var selected = _selectedRow >= 0 && _selectedRow < _rows.Count
                ? _rows[_selectedRow].Source
                : null;
            if (_sortColumn == columnIndex)
                _sortAscending = !_sortAscending;
            else
            {
                _sortColumn = columnIndex;
                _sortAscending = true;
            }
            _retainedSortKey = PrototypeColumnKey(_columns[columnIndex]);
            _retainedSortProperty = _columns[columnIndex].PropertyName;

            SortRowsCore(columnIndex, _sortAscending);
            ReplaceRows(selected);
        }

        private void SortRowsCore(int columnIndex, bool ascending)
        {
            if (_sortText is not null && _columns[columnIndex].PropertyName is string property)
            {
                SortRowsByRawProperty(property, ascending);
                return;
            }
            _rows.Sort((left, right) =>
            {
                var comparison = !_flexibleNavigation && string.Equals(
                    _columns[columnIndex].PropertyName,
                    "MaterialID",
                    StringComparison.Ordinal)
                    ? CompareCanonicalMaterialIds(left.MaterialId, right.MaterialId)
                    : _flexibleNavigation && _columns[columnIndex].PropertyName is "SessionLabel" or "SpecimenLabel"
                        ? FlexibleSpecimenLabelComparer.Ascending.Compare(left.Cells[columnIndex], right.Cells[columnIndex])
                        : CompareCellValues(left.Cells[columnIndex], right.Cells[columnIndex]);
                if (comparison == 0)
                    comparison = CompareCanonicalMaterialIds(left.MaterialId, right.MaterialId);
                return ascending ? comparison : -comparison;
            });
        }

        private void SortRowsByRawProperty(string property, bool ascending)
        {
            _rows.Sort((left, right) =>
            {
                var a = _sortText!(left.Source, property);
                var b = _sortText!(right.Source, property);
                var comparison = property == "MaterialID" ? CompareCanonicalMaterialIds(left.MaterialId, right.MaterialId)
                    : double.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out var av) && double.IsFinite(av) &&
                      double.TryParse(b, NumberStyles.Float, CultureInfo.InvariantCulture, out var bv) && double.IsFinite(bv)
                        ? av.CompareTo(bv) : StringComparer.CurrentCultureIgnoreCase.Compare(a, b);
                if (comparison == 0) comparison = CompareCanonicalMaterialIds(left.MaterialId, right.MaterialId);
                return ascending ? comparison : -comparison;
            });
        }

        private static int CompareCellValues(string left, string right)
        {
            if (decimal.TryParse(left, NumberStyles.Number, CultureInfo.CurrentCulture, out var leftNumber) &&
                decimal.TryParse(right, NumberStyles.Number, CultureInfo.CurrentCulture, out var rightNumber))
            {
                return leftNumber.CompareTo(rightNumber);
            }
            return StringComparer.CurrentCultureIgnoreCase.Compare(left ?? string.Empty, right ?? string.Empty);
        }

        private void MoveColumn(int fromIndex, int toIndex)
        {
            // The opt-in frozen prefix is owned by material identity; no drag can exchange its members with measurements.
            if (_frozenColumnCount > 0 && (fromIndex < _frozenColumnCount || toIndex < _frozenColumnCount)) return;
            var column = _columns[fromIndex];
            _columns.RemoveAt(fromIndex);
            _columns.Insert(toIndex, column);

            var width = _columnWidths[fromIndex];
            MoveArrayItem(_columnWidths, fromIndex, toIndex, width);
            foreach (var row in _rows)
            {
                var cell = row.Cells[fromIndex];
                MoveArrayItem(row.Cells, fromIndex, toIndex, cell);
                var originalCell = row.OriginalCells[fromIndex];
                MoveArrayItem(row.OriginalCells, fromIndex, toIndex, originalCell);
            }
            if (_selectedColumn == fromIndex)
                _selectedColumn = toIndex;
            else if (fromIndex < toIndex && _selectedColumn > fromIndex && _selectedColumn <= toIndex)
                _selectedColumn--;
            else if (fromIndex > toIndex && _selectedColumn >= toIndex && _selectedColumn < fromIndex)
                _selectedColumn++;
            if (_sortColumn == fromIndex)
                _sortColumn = toIndex;
            else if (fromIndex < toIndex && _sortColumn > fromIndex && _sortColumn <= toIndex)
                _sortColumn--;
            else if (fromIndex > toIndex && _sortColumn >= toIndex && _sortColumn < fromIndex)
                _sortColumn++;

            RebuildColumnOffsets();
            Width = Math.Max(1, _columnOffsets[^1]);
            InvalidateMeasure();
            InvalidateVisual();
        }

        private static void MoveArrayItem<T>(T[] values, int fromIndex, int toIndex, T value)
        {
            if (fromIndex < toIndex)
            {
                Array.Copy(values, fromIndex + 1, values, fromIndex, toIndex - fromIndex);
            }
            else
            {
                Array.Copy(values, toIndex, values, toIndex + 1, fromIndex - toIndex);
            }
            values[toIndex] = value;
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            var started = Stopwatch.GetTimestamp();
            base.OnRender(drawingContext);
            var firstColumn = Math.Max(_frozenColumnCount, FindFirstVisibleColumn(_horizontalOffset + FrozenWidth));
            var lastColumn = FindLastVisibleColumn(_horizontalOffset + _viewportWidth);
            var firstRow = Math.Clamp((int)Math.Floor(Math.Max(0, _verticalOffset - HeaderHeight) / RowHeight), 0, Math.Max(0, _rows.Count - 1));
            var lastRow = Math.Clamp((int)Math.Ceiling(Math.Max(0, _verticalOffset + _viewportHeight - HeaderHeight) / RowHeight), 0, _rows.Count);
            var dpi = VisualTreeHelper.GetDpi(this).PixelsPerDip;
            var gridPen = new Pen(new SolidColorBrush(Color.FromRgb(209, 213, 219)), 1);
            var headerBrush = new LinearGradientBrush(new GradientStopCollection
                { new(Color.FromRgb(255, 255, 255), 0), new(Color.FromRgb(248, 248, 248), 0.55), new(Color.FromRgb(229, 231, 235), 1) }, new Point(0, 0), new Point(0, 1));
            var selectedBrush = new SolidColorBrush(Color.FromRgb(219, 234, 254));
            var invalidBrush = new SolidColorBrush(Color.FromRgb(254, 242, 242));
            var textBrush = new SolidColorBrush(Color.FromRgb(15, 23, 42));
            var drawnCells = 0;
            void DrawPass(int first, int last, Rect clip)
            {
                if (clip.Width <= 0 || first > last) return;
                drawingContext.PushClip(new RectangleGeometry(clip));
                for (var rowIndex = firstRow; rowIndex < lastRow; rowIndex++)
                {
                    var y = HeaderHeight + rowIndex * RowHeight;
                    var selected = rowIndex == _selectedRow;
                    var invalid = !selected && !_rows[rowIndex].IsValid();
                    var rowBrush = selected ? selectedBrush : invalid ? invalidBrush
                        : rowIndex % 2 == 0 ? Brushes.White : new SolidColorBrush(Color.FromRgb(248, 250, 252));
                    for (var columnIndex = first; columnIndex <= last && columnIndex < _columns.Count; columnIndex++)
                    {
                        var x = ColumnDisplayX(columnIndex);
                        var width = _columnWidths[columnIndex];
                        var cellBrush = selected || invalid ? rowBrush
                            : _columns[columnIndex].CellKind switch
                            {
                                FastGridCellKind.TensileSample => (Brush)_tensileBrushConverter.Convert(_rows[rowIndex].Cells[columnIndex], typeof(Brush), null!, CultureInfo.CurrentCulture),
                                FastGridCellKind.ImpactSample => (Brush)_impactBrushConverter.Convert(_rows[rowIndex].Cells[columnIndex], typeof(Brush), null!, CultureInfo.CurrentCulture),
                                FastGridCellKind.Computed => new SolidColorBrush(Color.FromRgb(241, 245, 249)),
                                FastGridCellKind.Spacer => new SolidColorBrush(Color.FromRgb(203, 213, 225)),
                                _ => rowBrush
                            };
                        var conditionallyReadOnly = _canEditCell is not null && !_columns[columnIndex].IsReadOnly && !IsCellEditable(rowIndex, columnIndex);
                        if (conditionallyReadOnly) cellBrush = Brushes.Gainsboro;
                        drawingContext.DrawRectangle(cellBrush, gridPen, new Rect(x, y, width, RowHeight));
                        if (_columns[columnIndex].EditorKind == MaterialsPrototypeEditorKind.CheckBox)
                            DrawCheckBox(drawingContext, _rows[rowIndex].Cells[columnIndex] == "✓", x, y, width, RowHeight, conditionallyReadOnly ? Brushes.DimGray : textBrush);
                        else DrawText(drawingContext, _rows[rowIndex].Cells[columnIndex], x, y, width, RowHeight, BodyTypeface, conditionallyReadOnly ? Brushes.DimGray : textBrush, dpi);
                        if (rowIndex == _selectedRow && columnIndex == _selectedColumn)
                            drawingContext.DrawRectangle(null, new Pen(new SolidColorBrush(Color.FromRgb(37, 99, 235)), 2), new Rect(x + 1, y + 1, Math.Max(1, width - 2), RowHeight - 2));
                        drawnCells++;
                    }
                }
                // Header follows the same frozen/world coordinate transform as cells and hit testing.
                for (var columnIndex = first; columnIndex <= last && columnIndex < _columns.Count; columnIndex++)
                {
                    var x = ColumnDisplayX(columnIndex); var width = _columnWidths[columnIndex];
                    drawingContext.DrawRectangle(headerBrush, gridPen, new Rect(x, _verticalOffset, width, HeaderHeight));
                    var header = _columns[columnIndex].Header + (columnIndex == _sortColumn ? (_sortAscending ? " ▲" : " ▼") : string.Empty);
                    DrawText(drawingContext, header, x, _verticalOffset, width, HeaderHeight, HeaderTypeface, textBrush, dpi);
                }
                drawingContext.Pop();
            }
            DrawPass(firstColumn, lastColumn, new Rect(_horizontalOffset + FrozenWidth, _verticalOffset,
                Math.Max(0, _viewportWidth - FrozenWidth), _viewportHeight));
            if (_frozenColumnCount > 0)
                DrawPass(0, Math.Min(_frozenColumnCount, _columns.Count) - 1, new Rect(_horizontalOffset, _verticalOffset, Math.Min(FrozenWidth, _viewportWidth), _viewportHeight));
            FrameRendered?.Invoke(this, new MaterialsPrototypeRenderEventArgs(Math.Max(0, lastRow - firstRow),
                Math.Max(0, lastColumn - firstColumn + 1) + Math.Min(_frozenColumnCount, _columns.Count), drawnCells,
                _horizontalOffset, Stopwatch.GetElapsedTime(started).TotalMilliseconds));
        }

        private int FindFirstVisibleColumn(double offset)
        {
            for (var index = 0; index < _columns.Count; index++)
            {
                if (_columnOffsets[index + 1] >= offset) return index;
            }
            return Math.Max(0, _columns.Count - 1);
        }

        private int FindColumnAt(double x)
        {
            var frozenHit = _frozenColumnCount > 0 && x >= _horizontalOffset && x < _horizontalOffset + FrozenWidth;
            var logicalX = frozenHit ? x - _horizontalOffset : x;
            var start = frozenHit ? 0 : _frozenColumnCount;
            var end = frozenHit ? Math.Min(_frozenColumnCount, _columns.Count) : _columns.Count;
            for (var index = start; index < end; index++)
            {
                if (logicalX >= _columnOffsets[index] && logicalX < _columnOffsets[index + 1]) return index;
            }
            return -1;
        }

        private int FindHeaderSeparator(double x)
        {
            for (var index = 0; index < _columns.Count; index++)
            {
                var edge = ColumnDisplayX(index) + _columnWidths[index];
                if (index >= _frozenColumnCount && edge < _horizontalOffset + FrozenWidth) continue;
                if (Math.Abs(x - edge) <= 5) return index;
            }
            return -1;
        }

        private int FindLastVisibleColumn(double offset)
        {
            for (var index = FindFirstVisibleColumn(_horizontalOffset); index < _columns.Count; index++)
            {
                if (_columnOffsets[index] > offset) return Math.Max(0, index - 1);
            }
            return Math.Max(0, _columns.Count - 1);
        }

        private void DrawText(
            DrawingContext drawingContext,
            string value,
            double x,
            double y,
            double width,
            double height,
            Typeface typeface,
            SolidColorBrush brush,
            double pixelsPerDip)
        {
            if (string.IsNullOrEmpty(value)) return;
            var safePixelsPerDip = double.IsFinite(pixelsPerDip) && pixelsPerDip > 0
                ? pixelsPerDip
                : 1d;
            var safeWidth = double.IsFinite(width) && width > 0 ? width : 1d;
            var safeHeight = double.IsFinite(height) && height > 0 ? height : RowHeight;
            var safeX = double.IsFinite(x) ? x : 0;
            var safeY = double.IsFinite(y) ? y : 0;
            // Store text only, at a local origin. Selection, validation, focus and borders are drawn live.
            // Avoid retaining long notes and evict incrementally during long one-way drags.
            if (value.Length <= 256)
            {
                var key = new TextKey(value, safeWidth, safeHeight, safePixelsPerDip, typeface, brush.Color, CultureInfo.CurrentCulture);
                if (!_textDrawings.TryGetValue(key, out var drawing))
                {
                    drawing = new DrawingGroup();
                    using (var context = drawing.Open())
                        DrawFormattedText(context, 0, 0);
                    drawing.Freeze();
                    if (_textDrawings.Count == TextCacheCapacity)
                        _textDrawings.Remove(_textOrder.Dequeue());
                    _textDrawings.Add(key, drawing);
                    _textOrder.Enqueue(key);
                }
                drawingContext.PushTransform(new TranslateTransform(safeX, safeY));
                drawingContext.DrawDrawing(drawing);
                drawingContext.Pop();
                return;
            }
            DrawFormattedText(drawingContext, safeX, safeY);

            void DrawFormattedText(DrawingContext context, double left, double top)
            {
                var text = new FormattedText(
                    value,
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    typeface,
                    12,
                    brush,
                    safePixelsPerDip)
                {
                    MaxTextWidth = Math.Max(1, safeWidth - CellPadding * 2),
                    MaxTextHeight = Math.Max(1, safeHeight - 4),
                    Trimming = TextTrimming.CharacterEllipsis
                };
                context.DrawText(text, new Point(left + CellPadding, top + Math.Max(2, (safeHeight - text.Height) / 2)));
            }
        }

        private static void DrawCheckBox(
            DrawingContext drawingContext,
            bool isChecked,
            double x,
            double y,
            double width,
            double height,
            Brush foreground)
        {
            var bounds = new Rect(
                x + Math.Max(3, (width - 14) / 2),
                y + Math.Max(3, (height - 14) / 2),
                14,
                14);
            drawingContext.DrawRectangle(Brushes.White, new Pen(new SolidColorBrush(Color.FromRgb(100, 116, 139)), 1), bounds);
            if (!isChecked) return;

            var geometry = new StreamGeometry();
            using (var context = geometry.Open())
            {
                context.BeginFigure(new Point(bounds.X + 3, bounds.Y + 7), false, false);
                context.LineTo(new Point(bounds.X + 6, bounds.Y + 10), true, false);
                context.LineTo(new Point(bounds.X + 11, bounds.Y + 4), true, false);
            }
            geometry.Freeze();
            drawingContext.DrawGeometry(null, new Pen(foreground, 1.7), geometry);
        }
    }

    private sealed record MaterialsPrototypeRenderEventArgs(
        int VisibleRows,
        int VisibleColumns,
        int DrawnCells,
        double HorizontalOffset,
        double RenderMilliseconds);

    private sealed record MaterialsPrototypeCellEventArgs(
        int RowIndex,
        int ColumnIndex,
        Rect CellBounds,
        bool CheckBoxHit,
        bool KeyboardActivation = false);
}
