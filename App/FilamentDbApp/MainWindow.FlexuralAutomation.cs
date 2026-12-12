using FilamentDbApp.Models;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Reflection;
using System.Text.Json;

namespace FilamentDbApp;

public partial class MainWindow
{
    private const string FlexuralAutomationNotes = "Disposable CRUD flexural fixture; not owner measurements.";
    private static string FlexuralAutomationSeriesId(string materialId) => "FLEX-AUTOMATION-" + materialId;

    private void CreateAuthorizedAutomationFlexural(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        if (_flexuralSeries.Values.Any(row => row.MaterialID == materialId) ||
            _database.LoadFlexuralSeries().Any(row => row.MaterialID == materialId))
            throw new InvalidOperationException("Flexural CRUD refuses existing measurements for the authorized disposable MaterialID.");
        var fixture = NewFlexuralSeries(materialId);
        if (fixture.Method.MethodVersion != "1.1")
            throw new InvalidOperationException("New disposable flexural series must use the extended method version.");
        fixture.SeriesID = FlexuralAutomationSeriesId(materialId);
        fixture.Notes = FlexuralAutomationNotes;
        fixture.TestDate = "2026-12-06";
        foreach (var sample in fixture.Specimens)
            sample.SpecimenID = fixture.SeriesID + "-SPEC-" + sample.SpecimenNumber;
        _flexuralSeries.Add(fixture.SeriesID, fixture);
        _flexuralActiveSeries[materialId] = fixture.SeriesID;
        var fields = new List<(string Property, string Value)>();
        for (var number = 1; number <= 5; number++)
        {
            fields.AddRange([
                ($"S{number}_F1", "0"),
                ($"S{number}_F2", (number * 10).ToString(System.Globalization.CultureInfo.InvariantCulture)),
                ($"S{number}_RefF", (number * 20).ToString(System.Globalization.CultureInfo.InvariantCulture))
            ]);
        }
        ApplyAuthorizedFlexuralFields(materialId, fields.ToArray());
        VerifyAuthorizedFlexuralRestartState(materialId, edited: false);
        VerifyAuthorizedFlexuralSettings(materialId);
        VerifyAuthorizedFlexuralLiveSummary(materialId);
        VerifyAuthorizedFlexuralViewWorkflow(materialId, afterRestart: false);
        VerifyAuthorizedFlexuralImmediateTab(materialId);
        VerifyAuthorizedFlexuralClickAndTab(materialId);
    }

    private void EditAuthorizedAutomationFlexural(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        VerifyAuthorizedFlexuralRestartState(materialId, edited: false);
        VerifyAuthorizedFlexuralViewWorkflow(materialId, afterRestart: true);
        var fields = new List<(string Property, string Value)>
        {
            ("S1_F1", "10,0"), ("S1_F2", "32"), ("S1_RefF", "113"),
            ("S1_MaxD", "9.2"), ("S1_MaxF", "138"),
            ("S1_BreakD", "11.5"), ("S1_BreakF", "125"),
            ("S2_RefF", "0"),
            ("S3_RefF", ""),
            ("S3_MaxD", "0.9"), ("S3_MaxF", "9"), ("S3_BreakD", "1.2"), ("S3_BreakF", "8"),
            ("S4_RefF", ""),
            ("S5_RefF", ""),
            ("S5_MaxD", "8"), ("S5_MaxF", "50"), ("S5_StopF", "10")
        };
        for (var number = 2; number <= 5; number++)
        {
            fields.Add(($"S{number}_F1", "")); fields.Add(($"S{number}_F2", ""));
        }
        ApplyAuthorizedFlexuralFields(materialId, fields.ToArray());
        VerifyAuthorizedFlexuralRestartState(materialId, edited: true);
    }

    private void ApplyAuthorizedFlexuralFields(string materialId, params (string Property, string Value)[] fields)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        RefreshFlexuralMeasurements();
        var view = _flexuralView ?? throw new InvalidOperationException("Flexural measurement view missing.");
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var rows = (List<MaterialsPrototypeRow>)typeof(MaterialsRenderingPrototypeView).GetField("_rows", flags)!.GetValue(view)!;
        var columns = (List<MaterialsPrototypeColumn>)typeof(MaterialsRenderingPrototypeView).GetField("_columns", flags)!.GetValue(view)!;
        var row = rows.Single(item => item.Source is FlexuralRow flexural && flexural.Material.MaterialID == materialId);
        MaterialsPrototypeChange Change(string property, string value)
        {
            var index = columns.FindIndex(column => column.PropertyName == property);
            if (index < 0 || columns[index].IsReadOnly)
                throw new InvalidOperationException("Requested flexural automation field is not editable.");
            return new MaterialsPrototypeChange(row, columns[index], index, row.Cells[index], value);
        }
        var commit = (Func<IReadOnlyList<MaterialsPrototypeChange>, bool>)typeof(MaterialsRenderingPrototypeView)
            .GetField("_applyChanges", flags)!.GetValue(view)!;
        if (!commit(fields.Select(field => Change(field.Property, field.Value)).ToArray()))
            throw new InvalidOperationException("Flexural grid commit rejected: " + _flexuralStatus.Text);
        var persistedBefore = JsonSerializer.Serialize(_database.LoadFlexuralSeries());
        var canonicalBefore = JsonSerializer.Serialize(_flexuralSeries.OrderBy(item => item.Key, StringComparer.Ordinal));
        foreach (var invalid in new[] { "-1", "NaN", "Infinity", "abc" })
        {
            if (commit([Change("S1_F1", invalid)]) || persistedBefore != JsonSerializer.Serialize(_database.LoadFlexuralSeries()) ||
                canonicalBefore != JsonSerializer.Serialize(_flexuralSeries.OrderBy(item => item.Key, StringComparer.Ordinal)))
                throw new InvalidOperationException("Rejected flexural input mutated canonical or persisted values.");
        }
        // First fracture entry and automatic status are exercised through real editors by the live-summary assertion.
        _flexuralStatus.Text = "Saved to SQLite";
        view.SynchronizeFromCanonical("authorized flexural CRUD commit");
    }

    private void VerifyAuthorizedFlexuralRestartState(string materialId, bool edited)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        var saved = _database.LoadFlexuralSeries().Single(row => row.MaterialID == materialId);
        VerifyAuthorizedMaterialMeasurementCoverage(materialId);
        if (saved.SeriesID != FlexuralAutomationSeriesId(materialId) || saved.Notes != FlexuralAutomationNotes ||
            saved.TestDate != "2026-12-06" || saved.IsDevelopment || saved.PublicationApproved || saved.IsSelectedForPublication ||
            saved.Method.MethodVersion != "1.1" || saved.Specimens.Count != 5 || !_flexuralSeries.TryGetValue(saved.SeriesID, out var canonical) ||
            JsonSerializer.Serialize(saved) != JsonSerializer.Serialize(canonical) ||
            saved.Specimens.Any(sample => sample.SpecimenID != saved.SeriesID + "-SPEC-" + sample.SpecimenNumber || sample.PositionsConfirmed ||
                sample.PositionAcceptance is not { Version: 1 } ||
                sample.EndD is not null || sample.EndF is not null))
            throw new InvalidOperationException("Flexural fixture ownership, raw readings or SQLite/restart parity failed.");
        bool Near(double? actual, double expected) => actual is double value && Math.Abs(value - expected) < 1e-8;
        var summary = FlexuralStatisticsService.Summarize(saved);
        var expectedCount = FlexuralStatisticsService.CountMeasuredMaterials(_flexuralSeries.Values,
            _nativeMaterialRows.Where(row => !row.IsArchived).Select(row => row.MaterialID));
        if (!NativeCountStatusText.Text.Contains($" | Flexural: {expectedCount} |", StringComparison.Ordinal))
            throw new InvalidOperationException("Flexural footer count did not follow saved/restarted measurement evidence.");
        if (edited)
        {
            var first = saved.Specimens.Single(sample => sample.SpecimenNumber == 1);
            var second = saved.Specimens.Single(sample => sample.SpecimenNumber == 2);
            var third = saved.Specimens.Single(sample => sample.SpecimenNumber == 3);
            var fifth = saved.Specimens.Single(sample => sample.SpecimenNumber == 5);
            var individual = FlexuralCalculationService.Calculate(first, saved.Method, saved.Equipment);
            if (!Near(individual.MaximumMeasuredStressMPa, 82.8) || !Near(individual.StrainAtMaximumForcePercent, 5.390625) ||
                !Near(individual.ExtendedFlexuralPeakStressMPa, 82.8) || !Near(individual.ReferenceStrainPercent, 3.5))
                throw new InvalidOperationException("Central specimen maximum, strain, peak or reference result did not match saved/restarted raw evidence.");
            if (first.F1 != 10 || first.F2 != 32 || first.RefF != 113 || first.MaxD != 9.2 || first.MaxF != 138 ||
                first.CompletedMaximumEntryVersion != 1 || first.PeakConfirmed ||
                !FlexuralMaximumEntryService.IsMaximumEstablished(first, saved.Method, saved.Equipment) ||
                first.BreakD != 11.5 || first.BreakF != 125 || first.Outcome != FlexuralOutcome.Fractured ||
                second.F1 is not null || second.F2 is not null || second.RefF != 0 ||
                second.MaxD is not null || second.MaxF is not null || second.BreakD is not null || second.BreakF is not null || second.PeakConfirmed ||
                FlexuralPositionAcceptanceService.IsPositionAccepted(second, "D1", saved.Method) ||
                FlexuralPositionAcceptanceService.IsPositionAccepted(second, "D2", saved.Method) ||
                !FlexuralPositionAcceptanceService.IsPositionAccepted(second, "RefD", saved.Method) ||
                third.Outcome != FlexuralOutcome.Fractured || third.RefF is not null ||
                FlexuralPositionAcceptanceService.IsPositionAccepted(third, "RefD", saved.Method) ||
                second.Outcome != FlexuralOutcome.InProgress ||
                saved.Specimens.Single(sample => sample.SpecimenNumber == 4).Outcome != FlexuralOutcome.NotTested ||
                fifth.Outcome != FlexuralOutcome.DisplacementLimitReached || fifth.PeakConfirmed || fifth.CompletedMaximumEntryVersion != 1 ||
                !FlexuralMaximumEntryService.IsMaximumEstablished(fifth, saved.Method, saved.Equipment) || fifth.StopD != 20 || fifth.StopF != 10 ||
                !FlexuralPositionAcceptanceService.IsPositionAccepted(fifth, "StopD", saved.Method) ||
                summary.StopStress.Count != 1 || !Near(summary.StopStress.Mean, 6) ||
                summary.StopStrain.Count != 1 || !Near(summary.StopStrain.Mean, 11.71875) ||
                summary.StopDeflection.Count != 1 || !Near(summary.StopDeflection.Mean, 20) ||
                summary.FinalForceAtLimit.Count != 1 || !Near(summary.FinalForceAtLimit.Mean, 10) ||
                summary.SurvivalTestedCount != 4 || summary.SurvivalDeterminateCount != 3 || summary.SurvivalSuccessCount != 1 ||
                summary.SurvivalFractureCount != 2 || summary.SurvivalIndeterminateCount != 1 || summary.SurvivalExcludedCount != 0 ||
                !Near(summary.SurvivalRatePercent, 100d / 3) || summary.LoadRetention.Count != 1 || !Near(summary.LoadRetention.Mean, 20) ||
                summary.PostReferenceStressIncrease.Count != 1 || !Near(summary.PostReferenceStressIncrease.Mean, (138d - 113) / 113 * 100) ||
                fifth.PositionAcceptance?.Stop?.Origin != FlexuralPositionOrigin.NominalDefault ||
                summary.Modulus.Count != 1 || !Near(summary.Modulus.Mean, 2252.8) ||
                summary.Modulus.StandardDeviation is not null || summary.Modulus.CvPercent is not null ||
                summary.ReferenceStress.Count != 2 || !Near(summary.ReferenceStress.Mean, 33.9) || summary.ConfirmedStrength.Count != 3 || !Near(summary.ConfirmedStrength.Mean, 39.4) ||
                summary.MaximumStress.Count != 4 || !Near(summary.MaximumStress.Mean, 29.55) ||
                summary.ExtendedPeakStress.Count != 2 || !Near(summary.ExtendedPeakStress.Mean, 56.4) ||
                summary.BreakStress.Count != 2 || !Near(summary.BreakStress.Mean, 39.9) ||
                summary.ValidOutcomeCount != 3 || !Near(summary.FractureRatePercent, 200d / 3) || !Near(summary.ConfirmedPeakRatePercent, 100) ||
                !Near(summary.ReferencePositionCompletionRatePercent, 100d / 3) ||
                !Near(individual.ReferenceStressMPa, 67.8) || !Near(individual.MaximumMeasuredStressMPa, 82.8) ||
                !Near(individual.DeflectionAtMaximumForceMm, 9.2) || !Near(individual.StrainAtMaximumForcePercent, 5.390625) ||
                !Near(individual.StressAtBreakMPa, 75) || !Near(individual.StrainAtBreakPercent, 6.73828125))
                throw new InvalidOperationException("Extended flexural raw/ref/max/break, completed-maximum entry, zero, singleton or metric-specific statistics failed after reload.");
        }
        else
        {
            var nominalReference = FlexuralCalculationService.TargetDisplacement(saved.Method);
            if (summary.StopStress.Count != 0 || summary.StopStrain.Count != 0 || summary.StopDeflection.Count != 0 ||
                summary.Modulus.Count != 5 || !Near(summary.Modulus.Mean, 3072) ||
                !Near(summary.Modulus.StandardDeviation, 1024 * Math.Sqrt(2.5)) || summary.Strength.Count != 0 ||
                summary.ReferenceStress.Count != 5 || !Near(summary.ReferenceStress.Mean, 36) || summary.EndpointStress.Count != 5 ||
                saved.Specimens.Any(sample => sample.F1 != 0 || sample.F2 != sample.SpecimenNumber * 10 ||
                    sample.MaxF is not null || sample.MaxD is not null || sample.PeakConfirmed || sample.RefD != nominalReference ||
                    sample.StopD != 20 || sample.StopF is not null ||
                    sample.PositionAcceptance?.Stop is not { Origin: FlexuralPositionOrigin.NominalDefault, State: FlexuralPositionAcceptanceState.Unperformed } ||
                    FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "StopD", saved.Method) ||
                    sample.D1 != 0.5 || sample.D2 != 1.5 ||
                    sample.PositionAcceptance?.D1?.Origin != FlexuralPositionOrigin.NominalDefault ||
                    sample.PositionAcceptance?.D2?.Origin != FlexuralPositionOrigin.NominalDefault ||
                    sample.PositionAcceptance?.Reference?.Origin != FlexuralPositionOrigin.NominalDefault ||
                    !FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D1", saved.Method) ||
                    !FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "D2", saved.Method) ||
                    !FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "RefD", saved.Method) ||
                    FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "MaxD", saved.Method) ||
                    FlexuralPositionAcceptanceService.IsPositionAccepted(sample, "BreakD", saved.Method) ||
                    sample.BreakD is not null || sample.BreakF is not null || sample.Outcome != FlexuralOutcome.CompletedAtReference))
                throw new InvalidOperationException("Flexural five-specimen raw data and independent statistics failed after reload.");
        }
    }

    private void DeleteAuthorizedAutomationFlexural(string materialId)
    {
        AutomationRuntimeProfile.DemandMaterialCrudAuthorized(materialId);
        VerifyAuthorizedFlexuralRestartState(materialId, edited: true);
        var before = _database.LoadFlexuralSeries();
        var fixture = before.Single(row => row.MaterialID == materialId);
        var unrelated = JsonSerializer.Serialize(before.Where(row => row.MaterialID != materialId));
        if (fixture.SeriesID != FlexuralAutomationSeriesId(materialId) || fixture.Notes != FlexuralAutomationNotes ||
            fixture.Specimens.Any(sample => sample.SpecimenID != fixture.SeriesID + "-SPEC-" + sample.SpecimenNumber || sample.DevelopmentPoints.Count != 0))
            throw new InvalidOperationException("Flexural cleanup refuses unexpected fixture ownership.");
        // A new immutable settings snapshot may have been introduced by this exact fixture.
        // Consult the runner's pre-scenario snapshot; never remove a pre-existing method.
        var baselinePath = IOPath.Combine(AutomationRuntimeProfile.Current!.EvidenceFolder, "database-before.sqlite");
        if (!IOFile.Exists(baselinePath)) throw new InvalidOperationException("Flexural cleanup requires the owned runner baseline.");
        bool methodWasPresent;
        bool equipmentWasPresent;
        using (var baseline = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = baselinePath, Mode = SqliteOpenMode.ReadOnly }.ToString()))
        {
            baseline.Open(); using var method = baseline.CreateCommand();
            method.CommandText = "SELECT count(*) FROM FlexuralTestMethods WHERE MethodID=$method;";
            method.Parameters.AddWithValue("$method", fixture.Method.MethodID);
            methodWasPresent = Convert.ToInt64(method.ExecuteScalar()) != 0;
            using var equipment = baseline.CreateCommand();
            equipment.CommandText = "SELECT count(*) FROM FlexuralEquipment WHERE EquipmentID=$equipment;";
            equipment.Parameters.AddWithValue("$equipment", fixture.Equipment.EquipmentID);
            equipmentWasPresent = Convert.ToInt64(equipment.ExecuteScalar()) != 0;
        }
        using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = _database.DatabasePath, ForeignKeys = true }.ToString()))
        {
            connection.Open(); using var transaction = connection.BeginTransaction();
            foreach (var sample in fixture.Specimens)
            {
                using var points = connection.CreateCommand(); points.Transaction = transaction;
                points.CommandText = "DELETE FROM FlexuralMeasurementPoints WHERE SpecimenID=$specimen;";
                points.Parameters.AddWithValue("$specimen", sample.SpecimenID);
                if (points.ExecuteNonQuery() != 0) throw new InvalidOperationException("Unexpected flexural development points during fixture cleanup.");
                using var specimen = connection.CreateCommand(); specimen.Transaction = transaction;
                specimen.CommandText = "DELETE FROM FlexuralTestSpecimens WHERE SpecimenID=$specimen AND SeriesID=$series AND SpecimenNumber=$number;";
                specimen.Parameters.AddWithValue("$specimen", sample.SpecimenID); specimen.Parameters.AddWithValue("$series", fixture.SeriesID);
                specimen.Parameters.AddWithValue("$number", sample.SpecimenNumber);
                if (specimen.ExecuteNonQuery() != 1) throw new InvalidOperationException("Flexural specimen cleanup ownership mismatch.");
            }
            using var series = connection.CreateCommand(); series.Transaction = transaction;
            series.CommandText = "DELETE FROM FlexuralTestSeries WHERE SeriesID=$series AND MaterialID=$material;";
            series.Parameters.AddWithValue("$series", fixture.SeriesID); series.Parameters.AddWithValue("$material", materialId);
            if (series.ExecuteNonQuery() != 1) throw new InvalidOperationException("Flexural series cleanup ownership mismatch.");
            if (!methodWasPresent)
            {
                using var method = connection.CreateCommand(); method.Transaction = transaction;
                method.CommandText = "DELETE FROM FlexuralTestMethods WHERE MethodID=$method AND ConfigurationJson=$json AND NOT EXISTS(SELECT 1 FROM FlexuralTestSeries WHERE MethodID=$method);";
                method.Parameters.AddWithValue("$method", fixture.Method.MethodID);
                method.Parameters.AddWithValue("$json", JsonSerializer.Serialize(fixture.Method));
                if (method.ExecuteNonQuery() != 1) throw new InvalidOperationException("Flexural fixture method cleanup ownership mismatch.");
            }
            if (!equipmentWasPresent)
            {
                using var equipment = connection.CreateCommand(); equipment.Transaction = transaction;
                equipment.CommandText = "DELETE FROM FlexuralEquipment WHERE EquipmentID=$equipment AND ConfigurationJson=$json AND NOT EXISTS(SELECT 1 FROM FlexuralTestSeries WHERE EquipmentID=$equipment) AND NOT EXISTS(SELECT 1 FROM FlexuralTestSpecimens WHERE json_extract(MetadataJson,'$.EquipmentOverride.EquipmentID')=$equipment);";
                equipment.Parameters.AddWithValue("$equipment", fixture.Equipment.EquipmentID);
                equipment.Parameters.AddWithValue("$json", JsonSerializer.Serialize(fixture.Equipment));
                if (equipment.ExecuteNonQuery() != 1) throw new InvalidOperationException("Flexural fixture equipment cleanup ownership mismatch.");
            }
            transaction.Commit();
        }
        var after = _database.LoadFlexuralSeries();
        if (after.Any(row => row.MaterialID == materialId) || JsonSerializer.Serialize(after) != unrelated)
            throw new InvalidOperationException("Flexural cleanup failed exact unrelated-series recovery.");
        _flexuralSeries.Remove(fixture.SeriesID); _flexuralActiveSeries.Remove(materialId);
        RefreshNativeMaterialTestStatusFromNativeInputTabs(markDirty: true, refreshDetails: false);
        VerifyAuthorizedMaterialMeasurementCoverage(materialId);
        RefreshMeasurementFooterCounts();
        RefreshFlexuralMeasurements();
    }
}
