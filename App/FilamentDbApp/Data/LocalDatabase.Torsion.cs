using FilamentDbApp.Models;
using FilamentDbApp.Services;
using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Text.Json;

namespace FilamentDbApp.Data;

public sealed partial class LocalDatabase
{
    private static void EnsureTorsionSchema(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
CREATE TABLE IF NOT EXISTS NativeTorsionMeasurements (
 MaterialID TEXT PRIMARY KEY NOT NULL,
 RecordJson TEXT NOT NULL,
 UpdatedAtUtc TEXT NOT NULL,
 FOREIGN KEY(MaterialID) REFERENCES NativeMaterialManagerRows(MaterialID) ON DELETE RESTRICT ON UPDATE RESTRICT
);
CREATE TRIGGER IF NOT EXISTS TR_Torsion_RequireMaterial
BEFORE INSERT ON NativeTorsionMeasurements
WHEN NOT EXISTS(SELECT 1 FROM NativeMaterialManagerRows WHERE MaterialID=NEW.MaterialID)
BEGIN SELECT RAISE(ABORT, 'Torsion measurements require an existing MaterialID.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Torsion_RequireMaterialUpdate
BEFORE UPDATE OF MaterialID ON NativeTorsionMeasurements
WHEN NOT EXISTS(SELECT 1 FROM NativeMaterialManagerRows WHERE MaterialID=NEW.MaterialID)
BEGIN SELECT RAISE(ABORT, 'Torsion measurements require an existing MaterialID.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Torsion_PreserveMaterialDelete
BEFORE DELETE ON NativeMaterialManagerRows
WHEN EXISTS(SELECT 1 FROM NativeTorsionMeasurements WHERE MaterialID=OLD.MaterialID)
BEGIN SELECT RAISE(ABORT, 'Material has saved torsion measurements; preserve or archive it.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Torsion_PreserveMaterialIdentity
BEFORE UPDATE OF MaterialID ON NativeMaterialManagerRows
WHEN OLD.MaterialID<>NEW.MaterialID AND EXISTS(SELECT 1 FROM NativeTorsionMeasurements WHERE MaterialID=OLD.MaterialID)
BEGIN SELECT RAISE(ABORT, 'MaterialID with saved torsion measurements cannot be changed.'); END;
""";
        command.ExecuteNonQuery();
    }

    public List<TorsionMeasurementRecord> LoadTorsionMeasurements()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return ReadTorsionMeasurements(connection);
    }

    private static List<TorsionMeasurementRecord> ReadTorsionMeasurements(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT MaterialID,RecordJson FROM NativeTorsionMeasurements ORDER BY MaterialID;";
        using var reader = command.ExecuteReader();
        var rows = new List<TorsionMeasurementRecord>();
        while (reader.Read())
        {
            var row = JsonSerializer.Deserialize<TorsionMeasurementRecord>(reader.GetString(1))
                ?? throw new InvalidOperationException("Invalid torsion measurement payload.");
            if (row.MaterialID != reader.GetString(0))
                throw new InvalidOperationException("Torsion payload identity does not match its SQLite key.");
            ValidateTorsionRecord(row);
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Atomically saves supplied material rows; rows hidden by filters are never deleted.</summary>
    public void SaveTorsionMeasurements(IReadOnlyCollection<TorsionMeasurementRecord> rows)
    {
        CreateThrottledAutomaticBackupBeforeWrite();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        WriteTorsionMeasurements(connection, rows);
    }

    private static void WriteTorsionMeasurements(SqliteConnection connection, IReadOnlyCollection<TorsionMeasurementRecord> rows)
    {
        if (rows.Select(row => row.MaterialID).Distinct(StringComparer.Ordinal).Count() != rows.Count)
            throw new InvalidOperationException("Duplicate torsion MaterialID.");
        foreach (var row in rows) ValidateTorsionRecord(row);
        using var transaction = connection.BeginTransaction();
        foreach (var row in rows)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
INSERT INTO NativeTorsionMeasurements(MaterialID,RecordJson,UpdatedAtUtc)
VALUES($id,$json,$updated)
ON CONFLICT(MaterialID) DO UPDATE SET RecordJson=excluded.RecordJson,UpdatedAtUtc=excluded.UpdatedAtUtc
WHERE NativeTorsionMeasurements.RecordJson<>excluded.RecordJson;
""";
            command.Parameters.AddWithValue("$id", row.MaterialID);
            command.Parameters.AddWithValue("$json", JsonSerializer.Serialize(row));
            command.Parameters.AddWithValue("$updated", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public static void ValidateTorsionRecord(TorsionMeasurementRecord row)
    {
        if (string.IsNullOrWhiteSpace(row.MaterialID) || row.MaterialID != row.MaterialID.Trim())
            throw new InvalidOperationException("Torsion measurements require a canonical MaterialID.");
        if (row.UprightSamples is null || row.FlatSamples is null || row.UprightSamples.Length != 5 || row.FlatSamples.Length != 5)
            throw new InvalidOperationException("Torsion measurements require five samples per orientation.");
        foreach (var raw in row.UprightSamples.Concat(row.FlatSamples))
        {
            if (raw is null) throw new InvalidOperationException("Torsion samples must use empty text for missing readings.");
            if (string.IsNullOrWhiteSpace(raw)) continue;
            if (!TryParseTorsionTorque(raw, out _))
                throw new InvalidOperationException("Enter a finite non-negative peak torque in N·m or leave the sample blank.");
        }
        if (row.TestNotes is null || row.MeasuredDate is null)
            throw new InvalidOperationException("Torsion metadata cannot be null.");
        if (row.MeasuredDate.Length > 0 && !DateTime.TryParseExact(row.MeasuredDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new InvalidOperationException("Torsion measured date must be yyyy-MM-dd or empty.");
    }

    public static bool TryParseTorsionTorque(string? raw, out double value) =>
        double.TryParse(raw?.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
        double.IsFinite(value) && value >= 0;

    public static bool RunTorsionPersistenceVerification()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using (var setup = connection.CreateCommand())
        {
            setup.CommandText = "CREATE TABLE NativeMaterialManagerRows(MaterialID TEXT PRIMARY KEY); INSERT INTO NativeMaterialManagerRows VALUES('A'),('B');";
            setup.ExecuteNonQuery();
        }
        EnsureTorsionSchema(connection);
        EnsureTorsionSchema(connection); // Idempotent initialization also preserves existing rows.
        var first = new TorsionMeasurementRecord { MaterialID = "A", UprightSamples = ["1,25", "0", "", "3.5", "5"], FlatSamples = ["2", "4", "6", "8", "10"], TestNotes = "Óbreytt hrá gildi", MeasuredDate = "2026-12-05" };
        var other = new TorsionMeasurementRecord { MaterialID = "B", FlatSamples = ["7", "", "", "", ""] };
        WriteTorsionMeasurements(connection, [first, other]);
        if (JsonSerializer.Serialize(ReadTorsionMeasurements(connection).Single(row => row.MaterialID == "A")) != JsonSerializer.Serialize(first)) return false;
        first.TestNotes = "Saved separately";
        WriteTorsionMeasurements(connection, [first]);
        if (JsonSerializer.Serialize(ReadTorsionMeasurements(connection).Single(row => row.MaterialID == "B")) != JsonSerializer.Serialize(other)) return false;
        var before = JsonSerializer.Serialize(ReadTorsionMeasurements(connection));
        bool Reject(Action action) { try { action(); return false; } catch (InvalidOperationException) { return true; } catch (SqliteException) { return true; } }
        if (!Reject(() => WriteTorsionMeasurements(connection, [new TorsionMeasurementRecord { MaterialID = "A", UprightSamples = ["-1", "", "", "", ""] }]))) return false;
        if (!Reject(() => WriteTorsionMeasurements(connection, [new TorsionMeasurementRecord { MaterialID = "A", UprightSamples = ["NaN", "", "", "", ""] }]))) return false;
        var changedBeforeFailure = JsonSerializer.Deserialize<TorsionMeasurementRecord>(JsonSerializer.Serialize(first))!;
        changedBeforeFailure.TestNotes = "Must roll back when the later row fails";
        if (!Reject(() => WriteTorsionMeasurements(connection, [changedBeforeFailure, new TorsionMeasurementRecord { MaterialID = "MISSING" }]))) return false;
        foreach (var sql in new[] { "DELETE FROM NativeMaterialManagerRows WHERE MaterialID='A';", "UPDATE NativeMaterialManagerRows SET MaterialID='RENAMED' WHERE MaterialID='A';" })
        {
            if (!Reject(() => { using var command = connection.CreateCommand(); command.CommandText = sql; command.ExecuteNonQuery(); })) return false;
        }
        if (JsonSerializer.Serialize(ReadTorsionMeasurements(connection)) != before) return false;
        using var backup = new SqliteConnection("Data Source=:memory:");
        backup.Open();
        connection.BackupDatabase(backup);
        return JsonSerializer.Serialize(ReadTorsionMeasurements(backup)) == before && RunTorsionExcelRecoveryVerification();
    }

    private static bool RunTorsionExcelRecoveryVerification()
    {
        var root = IOPath.GetFullPath(IOPath.Combine(IOPath.GetTempPath(), "3DPIceland-TorsionRecovery-" + Guid.NewGuid().ToString("N")));
        IODirectory.CreateDirectory(root);
        try
        {
            var database = new LocalDatabase(IOPath.Combine(root, "recovery.sqlite"));
            using (var connection = new SqliteConnection(database.ConnectionString))
            {
                connection.Open();
                using var seed = connection.CreateCommand();
                seed.CommandText = "INSERT INTO NativeMaterialManagerRows(MaterialID,UpdatedAtUtc) VALUES('TORSION-RECOVERY','2026-12-05T00:00:00Z');";
                seed.ExecuteNonQuery();
                WriteTorsionMeasurements(connection, [new TorsionMeasurementRecord
                {
                    MaterialID = "TORSION-RECOVERY", UprightSamples = ["1,25", "0", "", "3.500", "5"],
                    FlatSamples = ["2.50", "4", "6", "8", "10"], TestNotes = "Óbreytt snúningsprófun — raw torque N·m",
                    MeasuredDate = "2026-12-05"
                }]);
            }
            var originalRecords = JsonSerializer.Serialize(database.LoadTorsionMeasurements());
            var current = database.CreateExcelRecoverySnapshot();
            string BusinessState(ExcelRecoverySnapshot snapshot) => JsonSerializer.Serialize(snapshot.Tables.Select(table => new { table.TableName, table.Columns, table.Rows }));
            var originalBusinessState = BusinessState(current);
            var workbookPath = IOPath.Combine(root, "recovery.xlsx");
            var service = new ExcelDisasterRecoveryService();
            using (var workbook = new ClosedXML.Excel.XLWorkbook())
            {
                service.AddRecoveryPackage(workbook, current);
                workbook.SaveAs(workbookPath);
            }
            var decoded = service.LoadAndVerify(workbookPath);
            database.RestoreExcelRecoverySnapshot(decoded);
            if (JsonSerializer.Serialize(database.LoadTorsionMeasurements()) != originalRecords ||
                BusinessState(database.CreateExcelRecoverySnapshot()) != originalBusinessState) return false;

            // A correctly encoded/hash-verified workbook must still fail on an invalid domain payload.
            foreach (var invalid in new[]
            {
                new TorsionMeasurementRecord { MaterialID = "TORSION-RECOVERY", UprightSamples = ["-1", "", "", "", ""] },
                new TorsionMeasurementRecord { MaterialID = "WRONG-KEY" },
                new TorsionMeasurementRecord { MaterialID = "TORSION-RECOVERY", FlatSamples = ["1"] }
            })
            {
                var corrupted = database.CreateExcelRecoverySnapshot();
                var table = corrupted.Tables.Single(item => item.TableName == "NativeTorsionMeasurements");
                table.Rows.Single()[table.Columns.IndexOf("RecordJson")] = JsonSerializer.Serialize(invalid);
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    service.AddRecoveryPackage(workbook, corrupted);
                    workbook.SaveAs(workbookPath);
                }
                var rejected = false;
                try { database.RestoreExcelRecoverySnapshot(service.LoadAndVerify(workbookPath)); }
                catch (InvalidOperationException) { rejected = true; }
                if (!rejected || JsonSerializer.Serialize(database.LoadTorsionMeasurements()) != originalRecords ||
                    BusinessState(database.CreateExcelRecoverySnapshot()) != originalBusinessState) return false;
            }

            var legacy = new ExcelRecoverySnapshot
            {
                SourceSchemaVersion = 45, ExportedAtUtc = current.ExportedAtUtc,
                Tables = current.Tables.Where(table => table.TableName is not ("NativeShrinkageMeasurements" or "NativeTorsionMeasurements" or "FlexuralTestMethods" or "FlexuralEquipment" or "FlexuralTestSeries" or "FlexuralTestSpecimens" or "FlexuralMeasurementPoints")).ToList()
            };
            database.RestoreExcelRecoverySnapshot(legacy);
            if (database.LoadTorsionMeasurements().Count != 0 ||
                database.LoadNativeMaterialManagerRows().Single().MaterialID != "TORSION-RECOVERY") return false;
            database.RestoreExcelRecoverySnapshot(decoded);
            return JsonSerializer.Serialize(database.LoadTorsionMeasurements()) == originalRecords &&
                BusinessState(database.CreateExcelRecoverySnapshot()) == originalBusinessState;
        }
        catch { return false; }
        finally
        {
            SqliteConnection.ClearAllPools();
            // Only files in this exact generated fixture directory are eligible; no recursive removal.
            if (IOPath.GetDirectoryName(root) == IOPath.GetFullPath(IOPath.GetTempPath()).TrimEnd(IOPath.DirectorySeparatorChar) &&
                IOPath.GetFileName(root).StartsWith("3DPIceland-TorsionRecovery-", StringComparison.Ordinal))
            {
                foreach (var file in IODirectory.EnumerateFiles(root)) IOFile.Delete(file);
                IODirectory.Delete(root);
            }
        }
    }
}
