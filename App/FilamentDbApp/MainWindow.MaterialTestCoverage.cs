using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp;

public partial class MainWindow
{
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
        if (BuildNativeMaterialTestedStatus(fixture) != "Fully tested" || !NativeMaterialMatchesTestedFilter(fixture, "Torsion") ||
            !NativeMaterialMatchesTestedFilter(fixture, "Flexural") || !NativeMaterialMatchesTestedFilter(fixture, "Shrinkage")) return false;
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
        if (row.InTorsion != expectedTorsion || row.InFlexural != expectedFlexural || row.InShrinkage != expectedShrinkage || row.TestedStatus != expectedStatus ||
            NativeMaterialMatchesTestedFilter(row, "Torsion") != summary.HasTorsionResults ||
            NativeMaterialMatchesTestedFilter(row, "Flexural") != summary.HasFlexuralResults ||
            NativeMaterialMatchesTestedFilter(row, "Shrinkage") != summary.HasShrinkageResults ||
            detail["In Torsion"].ToString() != expectedTorsion || detail["In Flexural"].ToString() != expectedFlexural || detail["In Shrinkage"].ToString() != expectedShrinkage)
            throw new InvalidOperationException("Materials flags, filters, details or eight-test Tested Status disagree with saved/restarted results.");
    }
}
