using FilamentDbApp.Models;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp;

public partial class MainWindow
{
    private bool VerifyMaterialTestFilters()
    {
        var columns = BuildFastMaterialsColumns()
            .Where(column => column.IsReadOnly && column.Header.StartsWith("In ", StringComparison.Ordinal))
            .ToList();
        if (columns.Count != 10 || MaterialTestChoices.Length != 2 + 2 * columns.Count ||
            MaterialTestChoices.Select(choice => choice.Key).Distinct().Count() != MaterialTestChoices.Length) return false;

        // An isolated Yes in any one column must only change that measurement's pair.
        foreach (var column in columns)
        {
            var row = new NativeMaterialRow { TestedStatus = "Partially tested" };
            typeof(NativeMaterialRow).GetProperty(column.PropertyName!)!.SetValue(row, "Yes");
            var keys = MaterialTestStatusKeys(row);
            foreach (var other in columns)
            {
                var key = other.Header[3..].ToLowerInvariant();
                if (keys.Contains(key) != (column == other) || keys.Contains("missing-" + key) == (column == other) ||
                    !MaterialTestChoices.Any(choice => choice.Key == key) ||
                    !MaterialTestChoices.Any(choice => choice.Key == "missing-" + key)) return false;
            }
        }

        static MaterialFilterCandidate Sample(string id, string color, string tensile, string flexural, string status) =>
            BuildMaterialFilterCandidate(new NativeMaterialRow
            {
                MaterialID = id, Color = color, InTensile = tensile, InFlexural = flexural, TestedStatus = status
            }, includeTestStatuses: true);
        var candidates = new[]
        {
            Sample("A", "Red", "No", "Yes", "Partially tested"),
            Sample("B", "Red", "Yes", "No", "Partially tested"),
            Sample("C", "Blue", "No", "No", "Not tested"),
            Sample("D-BOTH", "Red", "Yes", "Yes", "Partially tested")
        };
        var state = new MaterialFilterState();
        IReadOnlyList<string> Visible() =>
            MaterialFilterProjectionService.ProjectMaterialIds(candidates, state, includeArchived: true);
        void Select(params string[] keys) => state.SetSelections(MaterialFilterFacet.TestStatus,
            MaterialTestChoices.Where(choice => keys.Contains(choice.Key)));
        Select("tested");
        if (!Visible().SequenceEqual(["A", "B", "D-BOTH"])) return false;
        Select("not-tested");
        if (!Visible().SequenceEqual(["C"])) return false;
        Select("missing-tensile");
        if (!Visible().SequenceEqual(["A", "C"])) return false;
        Select("missing-tensile", "missing-flexural");
        if (!Visible().SequenceEqual(["A", "B", "C"])) return false;
        state.SetSelections(MaterialFilterFacet.Color, [new("value:red", "Red")]);
        if (!Visible().SequenceEqual(["A", "B"])) return false;
        state.SearchText = "D-BOTH";
        if (Visible().Count != 0) return false;
        state.SearchText = "";
        state.Clear(MaterialFilterFacet.TestStatus);
        if (!Visible().SequenceEqual(["A", "B", "D-BOTH"])) return false;
        var counts = BuildTestStatusOptions(candidates, Visible().ToHashSet(StringComparer.OrdinalIgnoreCase))
            .ToDictionary(option => option.Key, option => option.Count);
        if (counts["missing-tensile"] != 1 || counts["tensile"] != 2 ||
            counts["missing-flexural"] != 1 || counts["not-tested"] != 0) return false;
        Select("tensile", "missing-tensile");
        if (!Visible().SequenceEqual(["A", "B", "D-BOTH"])) return false;
        state.ClearAll();
        return state.TestStatuses.Count == 0 && Visible().Count == 4;
    }

    private bool VerifyMaterialsTorsionFlexuralCoverage()
    {
        var columns = BuildFastMaterialsColumns();
        if (!VerifyMaterialsShrinkageSavedLayout(columns)) return false;
        if (columns.Count != 59 || columns.Count(column => column.IsReadOnly && column.PropertyName is "InTorsion" or "InFlexural" or "InShrinkage") != 3)
            return false;
        var required = new[] { "InTensile", "InStiffness", "InHeat", "InIzod", "InCharpy", "InTorsion", "InFlexural", "InShrinkage" };
        for (var mask = 0; mask < 256; mask++)
            foreach (var impact in new[] { "No", "Yes" })
                foreach (var flexible in new[] { "No", "Yes" })
                {
                    var probe = new NativeMaterialRow { InImpact = impact, InFlexible = flexible };
                    for (var index = 0; index < required.Length; index++)
                        typeof(NativeMaterialRow).GetProperty(required[index])!.SetValue(probe, (mask & (1 << index)) != 0 ? "Yes" : "No");
                    var expected = flexible == "Yes" ? ((mask & 128) == 0 ? "Not tested" : "Partially tested") : mask == 0 ? "Not tested" : mask == 255 ? "Fully tested" : "Partially tested";
                    if (BuildNativeMaterialTestedStatus(probe) != expected) return false;
                }
        var fixture = new NativeMaterialRow { InTensile = "Yes", InImpact = "No", InFlexible = "No", InStiffness = "Yes", InHeat = "Yes", InIzod = "Yes", InCharpy = "Yes" };
        if (BuildNativeMaterialTestedStatus(fixture) != "Partially tested") return false;
        fixture.InTorsion = "Yes";
        if (BuildNativeMaterialTestedStatus(fixture) != "Partially tested") return false;
        fixture.InFlexural = "Yes";
        if (BuildNativeMaterialTestedStatus(fixture) != "Partially tested") return false;
        fixture.InShrinkage = "Yes";
        if (BuildNativeMaterialTestedStatus(fixture) != "Fully tested" ||
            !MaterialTestStatusKeys(fixture).IsSupersetOf(["torsion", "flexural", "shrinkage"])) return false;
        var detail = BuildNativeMaterialDataRow(fixture);
        if (detail["In Torsion"].ToString() != "Yes" || detail["In Flexural"].ToString() != "Yes" || detail["In Shrinkage"].ToString() != "Yes") return false;
        var rows = _nativeMaterialRows.Where(row => !string.IsNullOrWhiteSpace(row.MaterialID)).ToList();
        var summaries = BuildVerifiedMaterialSummaryMap(rows);
        return rows.All(row => summaries.TryGetValue(row.MaterialID, out var summary) &&
            (row.InTorsion == "Yes") == summary.HasTorsionResults && (row.InFlexural == "Yes") == summary.HasFlexuralResults && (row.InShrinkage == "Yes") == summary.HasShrinkageResults &&
            row.TestedStatus == BuildNativeMaterialTestedStatus(row) && row.TestedStatus == summary.TestedStatus);
    }

    private static bool VerifyMaterialsShrinkageSavedLayout(List<MaterialsPrototypeColumn> columns)
    {
        var previous = new List<WorkflowColumnLayout>
        {
            new("binding:MaterialID", 137, 0),
            new("binding:InCharpy", 91, 1),
            new("binding:InTorsion", 103, 2),
            new("binding:InFlexural", 111, 3),
            new("binding:Notes", 333, 4),
            new("binding:Manufacturer", 177, 5)
        };
        foreach (var appended in new[] { false, true })
        {
            var saved = previous.ToList();
            if (appended) saved.Add(new("binding:InShrinkage", 123, 6));
            if (!RequiresFastMaterialsLayoutMigration(saved, 4)) return false;
            var upgraded = MigrateFastMaterialsShrinkageColumnLayout(columns, saved);
            if (RequiresFastMaterialsLayoutMigration(upgraded, FastMaterialsLayoutContractVersion) ||
                !RequiresFastMaterialsLayoutMigration(previous, FastMaterialsLayoutContractVersion)) return false;
            if (!upgraded.Where(item => item.Key != "binding:InShrinkage")
                    .Select(item => (item.Key, item.Width)).SequenceEqual(previous.Select(item => (item.Key, item.Width))) ||
                upgraded.Single(item => item.Key == "binding:InShrinkage").DisplayIndex != 4 ||
                upgraded.Single(item => item.Key == "binding:InShrinkage").Width != (appended ? 123 : 100) ||
                !MigrateFastMaterialsShrinkageColumnLayout(columns, upgraded).SequenceEqual(upgraded)) return false;
            var restarted = System.Text.Json.JsonSerializer.Deserialize<List<WorkflowColumnLayout>>(
                System.Text.Json.JsonSerializer.Serialize(upgraded))!;
            var applied = ApplyFastMaterialsLayout(columns, restarted);
            var names = applied.Select(column => column.PropertyName).ToList();
            if (names.IndexOf("InShrinkage") != names.IndexOf("InFlexural") + 1 ||
                applied.Single(column => column.PropertyName == "Notes").Width != 333 ||
                !applied.Single(column => column.PropertyName == "InShrinkage").IsReadOnly) return false;
        }
        return MigrateFastMaterialsShrinkageColumnLayout(columns, []).Count == 0;
    }

    private void VerifyAuthorizedMaterialMeasurementCoverage(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var row = _nativeMaterialRows.Single(row => row.MaterialID == materialId);
        var summary = BuildVerifiedMaterialSummaryMap([row])[materialId];
        var expectedTorsion = summary.HasTorsionResults ? "Yes" : "No";
        var expectedFlexural = summary.HasFlexuralResults ? "Yes" : "No";
        var expectedShrinkage = summary.HasShrinkageResults ? "Yes" : "No";
        var expectedStatus = summary.TestedStatus;
        var detail = BuildNativeMaterialDataRow(row);
        var keys = MaterialTestStatusKeys(row);
        if (row.InTorsion != expectedTorsion || row.InFlexural != expectedFlexural || row.InShrinkage != expectedShrinkage || row.TestedStatus != expectedStatus ||
            keys.Contains("torsion") != summary.HasTorsionResults || keys.Contains("missing-torsion") == summary.HasTorsionResults ||
            keys.Contains("flexural") != summary.HasFlexuralResults || keys.Contains("missing-flexural") == summary.HasFlexuralResults ||
            keys.Contains("shrinkage") != summary.HasShrinkageResults || keys.Contains("missing-shrinkage") == summary.HasShrinkageResults ||
            detail["In Torsion"].ToString() != expectedTorsion || detail["In Flexural"].ToString() != expectedFlexural || detail["In Shrinkage"].ToString() != expectedShrinkage)
            throw new InvalidOperationException("Materials flags, filters, details or eight-test Tested Status disagree with saved/restarted results.");
    }
}
