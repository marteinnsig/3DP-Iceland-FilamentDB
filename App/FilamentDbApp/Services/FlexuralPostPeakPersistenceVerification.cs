using FilamentDbApp.Data;
using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Reflection;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Isolated normalized SQLite and governed XLSX recovery; never seed or owner data.</summary>
public static class FlexuralPostPeakPersistenceVerification
{
    public static bool Verify() => Failures().Count == 0;
    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Post-peak persistence: " + name); }
        FlexuralTestSeries Current(string material)
        {
            var method = FlexuralSettingsService.CreateMethod(FlexuralSettingsService.CreateDefaultRows());
            var equipment = FlexuralSettingsService.CreateEquipment(method);
            var sample = new FlexuralSpecimen { SpecimenID = "POST-PEAK-SPEC", SpecimenNumber = 1, EndD = null,
                D1 = .5, F1 = 10, D2 = 1.51, F2 = 30.5, RefD = 5.97, RefF = 95.5, MaxD = 11.6, MaxF = 104.5,
                StopD = 20, StopF = 85.5, PeakConfirmed = true, TerminationReason = FlexuralTerminationReason.SupportLossRisk,
                PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
            foreach (var field in new[] { "D1", "F1", "D2", "F2", "RefD", "RefF", "MaxD", "StopD", "StopF" })
                FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, field, equipment);
            FlexuralObservationService.ApplyCommittedReadings(sample, equipment, method);
            return new FlexuralTestSeries { MaterialID = material, SeriesID = "POST-PEAK-SERIES", Method = method,
                Equipment = equipment, Specimens = [sample] };
        }
        FlexuralTestSeries Historical(string material) => new() { MaterialID = material, SeriesID = "HISTORICAL-SERIES",
            Method = FlexuralMethod.Default, Specimens = [new FlexuralSpecimen { SpecimenID = "HISTORICAL-SPEC", SpecimenNumber = 1,
                D1 = .5, F1 = 10, D2 = 1.5, F2 = 32, EndD = 5.97, EndF = 95.5, MaxF = 104.5,
                Outcome = FlexuralOutcome.PeakObserved, PositionsConfirmed = true }] };
        using (var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True"))
        {
            connection.Open();
            using (var material = connection.CreateCommand())
            { material.CommandText = "CREATE TABLE NativeMaterialManagerRows(MaterialID TEXT PRIMARY KEY); INSERT INTO NativeMaterialManagerRows VALUES('POST-PEAK'),('HISTORICAL');"; material.ExecuteNonQuery(); }
            LocalDatabase.EnsureFlexuralSchema(connection);
            var historical = Historical("HISTORICAL");
            LocalDatabase.WriteFlexuralSeries(connection, [historical]);
            string MethodJson()
            {
                using var command = connection.CreateCommand(); command.CommandText = "SELECT ConfigurationJson FROM FlexuralTestMethods WHERE MethodID=$id;";
                command.Parameters.AddWithValue("$id", historical.Method.MethodID); return (string)command.ExecuteScalar()!;
            }
            var oldMethodJson = MethodJson();
            var oldBefore = JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection).Single());
            var current = Current("POST-PEAK");
            LocalDatabase.WriteFlexuralSeries(connection, [current]);
            LocalDatabase.EnsureFlexuralSchema(connection);
            var read = LocalDatabase.ReadFlexuralSeries(connection);
            var restored = read.Single(series => series.SeriesID == current.SeriesID);
            Check(restored.Method.MaxExtendedDisplacementMm == 20 && restored.Method.EndpointToleranceMm == .10 &&
                restored.Method.ExtendedAnalysisVersion == 1 && restored.Method.FixtureVersion == current.Method.FixtureVersion &&
                restored.Equipment == current.Equipment && restored.Specimens.Single().TerminationReason == FlexuralTerminationReason.SupportLossRisk &&
                restored.Specimens.Single().StopD == 20 && restored.Specimens.Single().StopF == 85.5,
                "factory configuration, equipment, actual final pair and termination metadata survive normalized SQLite");
            using (var normalized = connection.CreateCommand())
            {
                normalized.CommandText = "SELECT Outcome,MetadataJson FROM FlexuralTestSpecimens WHERE SpecimenID=$id;";
                normalized.Parameters.AddWithValue("$id", current.Specimens.Single().SpecimenID);
                using var row = normalized.ExecuteReader();
                Check(row.Read() && row.GetInt32(0) == (int)current.Specimens.Single().Outcome &&
                    JsonSerializer.Deserialize<FlexuralSpecimen>(row.GetString(1))!.TerminationReason == FlexuralTerminationReason.SupportLossRisk,
                    "normalized outcome and termination metadata reflect committed derived status");
            }
            Check(MethodJson() == oldMethodJson && JsonSerializer.Serialize(read.Single(series => series.SeriesID == historical.SeriesID)) == oldBefore &&
                read.Single(series => series.SeriesID == historical.SeriesID).Specimens.Single().Outcome == FlexuralOutcome.PeakObserved &&
                (int)FlexuralOutcome.PeakObserved == 3 && read.Single(series => series.SeriesID == historical.SeriesID).Method.ExtendedAnalysisVersion is null,
                "old method JSON, original outcome3 and historical raw snapshot remain unchanged by new defaults/schema ensure");
            var snapshot = JsonSerializer.Serialize(read);
            void Reject(Action<FlexuralTestSeries> change, string name)
            {
                var invalid = JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(current))!; change(invalid);
                var rejected = false;
                try { LocalDatabase.WriteFlexuralSeries(connection, [invalid]); }
                catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or SqliteException) { rejected = true; }
                Check(rejected && JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection)) == snapshot, name);
            }
            Reject(series => series.Specimens[0].TerminationReason = (FlexuralTerminationReason)999, "unknown termination enum rejected without mutation");
            Reject(series => series.Specimens[0].Outcome = (FlexuralOutcome)999, "unknown outcome enum rejected without mutation");
            Reject(series => { series.Specimens[0].IsExcluded = true; series.Specimens[0].ExclusionReason = ""; }, "exclusion without reason rejected without mutation");
        }

        var root = IOPath.GetFullPath(IOPath.Combine(IOPath.GetTempPath(), "3DPIceland-FlexuralPostPeakRecovery-" + Guid.NewGuid().ToString("N")));
        IODirectory.CreateDirectory(root);
        try
        {
            var constructor = typeof(LocalDatabase).GetConstructor(BindingFlags.Instance | BindingFlags.NonPublic,
                binder: null, [typeof(string)], modifiers: null) ?? throw new InvalidOperationException("Isolated database constructor missing.");
            var database = (LocalDatabase)constructor.Invoke([IOPath.Combine(root, "recovery.sqlite")]);
            using (var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = database.DatabasePath, ForeignKeys = true }.ToString()))
            {
                connection.Open(); using var material = connection.CreateCommand();
                material.CommandText = "INSERT INTO NativeMaterialManagerRows(MaterialID,UpdatedAtUtc) VALUES('POST-PEAK','2026-12-07T00:00:00Z'),('HISTORICAL','2026-12-07T00:00:00Z');";
                material.ExecuteNonQuery();
                var current = Current("POST-PEAK");
                var continuing = JsonSerializer.Deserialize<FlexuralSpecimen>(JsonSerializer.Serialize(current.Specimens[0]))!;
                continuing.SpecimenID = "POST-PEAK-CONTINUING-SPEC";
                continuing.SpecimenNumber = 2;
                continuing.TerminationReason = FlexuralTerminationReason.None;
                FlexuralObservationService.ApplyCommittedReadings(continuing, current.Equipment, current.Method);
                current.Specimens.Add(continuing);
                LocalDatabase.WriteFlexuralSeries(connection, [current, Historical("HISTORICAL")]);
            }
            var before = JsonSerializer.Serialize(database.LoadFlexuralSeries());
            var beforeSummary = FlexuralStatisticsService.Summarize(database.LoadFlexuralSeries().Single(series => series.MaterialID == "POST-PEAK"));
            Check(beforeSummary.LoadRetention.Mean > 0 && beforeSummary.PostPeakDisplacement.Mean > 0, "XLSX fixture contains actual nonzero post-peak results");
            var recovery = new ExcelDisasterRecoveryService();
            var path = IOPath.Combine(root, "post-peak.xlsx");
            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            { recovery.AddRecoveryPackage(workbook, database.CreateExcelRecoverySnapshot()); workbook.SaveAs(path); }
            database.RestoreExcelRecoverySnapshot(recovery.LoadAndVerify(path));
            Check(JsonSerializer.Serialize(database.LoadFlexuralSeries()) == before, "governed XLSX roundtrip preserves exact new and historical JSON, method, reason, equipment, raw values and provenance");
        }
        catch (Exception ex) { failures.Add("Post-peak XLSX recovery: " + ex.GetBaseException().Message); }
        finally
        {
            SqliteConnection.ClearAllPools();
            if (IOPath.GetDirectoryName(root) == IOPath.GetFullPath(IOPath.GetTempPath()).TrimEnd(IOPath.DirectorySeparatorChar) &&
                IOPath.GetFileName(root).StartsWith("3DPIceland-FlexuralPostPeakRecovery-", StringComparison.Ordinal))
            {
                foreach (var file in IODirectory.EnumerateFiles(root)) IOFile.Delete(file);
                IODirectory.Delete(root);
            }
        }
        return failures;
    }
}
