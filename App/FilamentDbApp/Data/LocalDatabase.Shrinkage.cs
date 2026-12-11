using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Text.Json;

namespace FilamentDbApp.Data;

public sealed partial class LocalDatabase
{
    private static void EnsureShrinkageSchema(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
CREATE TABLE IF NOT EXISTS NativeShrinkageMeasurements (
 MaterialID TEXT PRIMARY KEY NOT NULL,
 RecordJson TEXT NOT NULL,
 UpdatedAtUtc TEXT NOT NULL,
 FOREIGN KEY(MaterialID) REFERENCES NativeMaterialManagerRows(MaterialID) ON DELETE RESTRICT ON UPDATE RESTRICT
);
CREATE TRIGGER IF NOT EXISTS TR_Shrinkage_RequireMaterial BEFORE INSERT ON NativeShrinkageMeasurements
WHEN NOT EXISTS(SELECT 1 FROM NativeMaterialManagerRows WHERE MaterialID=NEW.MaterialID)
BEGIN SELECT RAISE(ABORT, 'Shrinkage measurements require an existing MaterialID.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Shrinkage_RequireMaterialUpdate BEFORE UPDATE OF MaterialID ON NativeShrinkageMeasurements
WHEN NOT EXISTS(SELECT 1 FROM NativeMaterialManagerRows WHERE MaterialID=NEW.MaterialID)
BEGIN SELECT RAISE(ABORT, 'Shrinkage measurements require an existing MaterialID.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Shrinkage_PreserveMaterialDelete BEFORE DELETE ON NativeMaterialManagerRows
WHEN EXISTS(SELECT 1 FROM NativeShrinkageMeasurements WHERE MaterialID=OLD.MaterialID)
BEGIN SELECT RAISE(ABORT, 'Material has saved shrinkage measurements; preserve or archive it.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Shrinkage_PreserveMaterialIdentity BEFORE UPDATE OF MaterialID ON NativeMaterialManagerRows
WHEN OLD.MaterialID<>NEW.MaterialID AND EXISTS(SELECT 1 FROM NativeShrinkageMeasurements WHERE MaterialID=OLD.MaterialID)
BEGIN SELECT RAISE(ABORT, 'MaterialID with saved shrinkage measurements cannot be changed.'); END;
""";
        command.ExecuteNonQuery();
    }

    public List<ShrinkageMeasurementRecord> LoadShrinkageMeasurements()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return ReadShrinkageMeasurements(connection);
    }

    private static List<ShrinkageMeasurementRecord> ReadShrinkageMeasurements(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT MaterialID,RecordJson FROM NativeShrinkageMeasurements ORDER BY MaterialID;";
        using var reader = command.ExecuteReader();
        var rows = new List<ShrinkageMeasurementRecord>();
        while (reader.Read())
        {
            var row = JsonSerializer.Deserialize<ShrinkageMeasurementRecord>(reader.GetString(1))
                ?? throw new InvalidOperationException("Invalid shrinkage payload.");
            if (row.MaterialID != reader.GetString(0)) throw new InvalidOperationException("Shrinkage payload identity does not match its SQLite key.");
            ValidateShrinkageRecord(row);
            rows.Add(row);
        }
        return rows;
    }

    /// <summary>Atomic upsert of supplied rows; filters never remove hidden measurements.</summary>
    public void SaveShrinkageMeasurements(IReadOnlyCollection<ShrinkageMeasurementRecord> rows)
    {
        CreateThrottledAutomaticBackupBeforeWrite();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        WriteShrinkageMeasurements(connection, rows);
    }

    private static void WriteShrinkageMeasurements(SqliteConnection connection, IReadOnlyCollection<ShrinkageMeasurementRecord> rows)
    {
        if (rows.Select(row => row.MaterialID).Distinct(StringComparer.Ordinal).Count() != rows.Count)
            throw new InvalidOperationException("Duplicate shrinkage MaterialID.");
        foreach (var row in rows) ValidateShrinkageRecord(row);
        using var transaction = connection.BeginTransaction();
        foreach (var row in rows)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = """
INSERT INTO NativeShrinkageMeasurements(MaterialID,RecordJson,UpdatedAtUtc) VALUES($id,$json,$updated)
ON CONFLICT(MaterialID) DO UPDATE SET RecordJson=excluded.RecordJson,UpdatedAtUtc=excluded.UpdatedAtUtc
WHERE NativeShrinkageMeasurements.RecordJson<>excluded.RecordJson;
""";
            command.Parameters.AddWithValue("$id", row.MaterialID);
            command.Parameters.AddWithValue("$json", JsonSerializer.Serialize(row));
            command.Parameters.AddWithValue("$updated", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture));
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public static void ValidateShrinkageRecord(ShrinkageMeasurementRecord row)
    {
        if (string.IsNullOrWhiteSpace(row.MaterialID) || row.MaterialID != row.MaterialID.Trim()) throw new InvalidOperationException("Shrinkage requires a canonical MaterialID.");
        if (row.Lengths is null || row.Lengths.Length != 5) throw new InvalidOperationException("Shrinkage requires exactly five length cells.");
        foreach (var raw in row.Lengths)
        {
            if (raw is null) throw new InvalidOperationException("Missing shrinkage lengths must use empty text.");
            if (!string.IsNullOrWhiteSpace(raw) && !ShrinkageStatistics.TryParse(raw, out _))
                throw new InvalidOperationException("Enter a finite positive measured length in mm, or leave the cell blank.");
        }
        if (row.TestNotes is null || row.MeasuredDate is null) throw new InvalidOperationException("Shrinkage metadata cannot be null.");
        if (row.MeasuredDate.Length > 0 && !DateTime.TryParseExact(row.MeasuredDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new InvalidOperationException("Shrinkage date must be yyyy-MM-dd or empty.");
    }

    public static bool RunShrinkagePersistenceVerification()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using (var setup = connection.CreateCommand())
        {
            setup.CommandText = "CREATE TABLE NativeMaterialManagerRows(MaterialID TEXT PRIMARY KEY); INSERT INTO NativeMaterialManagerRows VALUES('A'),('B');";
            setup.ExecuteNonQuery();
        }
        EnsureShrinkageSchema(connection);
        EnsureShrinkageSchema(connection);
        var first = new ShrinkageMeasurementRecord { MaterialID = "A", Lengths = ["79,00", "80", "81", "", "78.5"], TestNotes = "Hrá lengd — mm", MeasuredDate = "2026-12-11" };
        var second = new ShrinkageMeasurementRecord { MaterialID = "B", Lengths = ["79", "", "", "", ""] };
        WriteShrinkageMeasurements(connection, [first, second]);
        if (JsonSerializer.Serialize(ReadShrinkageMeasurements(connection).Single(row => row.MaterialID == "A")) != JsonSerializer.Serialize(first)) return false;
        first.TestNotes = "Saved separately";
        WriteShrinkageMeasurements(connection, [first]);
        if (JsonSerializer.Serialize(ReadShrinkageMeasurements(connection).Single(row => row.MaterialID == "B")) != JsonSerializer.Serialize(second)) return false;
        var before = JsonSerializer.Serialize(ReadShrinkageMeasurements(connection));
        bool Reject(Action action) { try { action(); return false; } catch (InvalidOperationException) { return true; } catch (SqliteException) { return true; } }
        foreach (var value in new[] { "0", "-1", "NaN", "Infinity" })
            if (!Reject(() => WriteShrinkageMeasurements(connection, [new ShrinkageMeasurementRecord { MaterialID = "A", Lengths = [value, "", "", "", ""] }]))) return false;
        if (!Reject(() => WriteShrinkageMeasurements(connection, [new ShrinkageMeasurementRecord { MaterialID = "A", TestNotes = "must roll back" }, new ShrinkageMeasurementRecord { MaterialID = "MISSING" }]))) return false;
        foreach (var sql in new[] { "DELETE FROM NativeMaterialManagerRows WHERE MaterialID='A';", "UPDATE NativeMaterialManagerRows SET MaterialID='RENAMED' WHERE MaterialID='A';" })
            if (!Reject(() => { using var command = connection.CreateCommand(); command.CommandText = sql; command.ExecuteNonQuery(); })) return false;
        if (before != JsonSerializer.Serialize(ReadShrinkageMeasurements(connection))) return false;
        using var backup = new SqliteConnection("Data Source=:memory:");
        backup.Open();
        connection.BackupDatabase(backup);
        return before == JsonSerializer.Serialize(ReadShrinkageMeasurements(backup)) && ShrinkageStatistics.Verify();
    }
}
