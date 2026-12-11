using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Globalization;
using System.Text.Json;

namespace FilamentDbApp.Data;

public sealed partial class LocalDatabase
{
    internal static void EnsureFlexuralSchema(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
CREATE TABLE IF NOT EXISTS FlexuralTestMethods(MethodID TEXT PRIMARY KEY NOT NULL, ConfigurationJson TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS FlexuralEquipment(EquipmentID TEXT PRIMARY KEY NOT NULL, ConfigurationJson TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS FlexuralTestSeries(
 SeriesID TEXT PRIMARY KEY NOT NULL, MaterialID TEXT NOT NULL, MethodID TEXT NOT NULL, EquipmentID TEXT NOT NULL,
 MetadataJson TEXT NOT NULL, IsSelectedForPublication INTEGER NOT NULL DEFAULT 0, PublicationApproved INTEGER NOT NULL DEFAULT 0,
 UpdatedUtc TEXT NOT NULL,
 FOREIGN KEY(MaterialID) REFERENCES NativeMaterialManagerRows(MaterialID) ON DELETE RESTRICT ON UPDATE RESTRICT,
 FOREIGN KEY(MethodID) REFERENCES FlexuralTestMethods(MethodID) ON DELETE RESTRICT ON UPDATE RESTRICT,
 FOREIGN KEY(EquipmentID) REFERENCES FlexuralEquipment(EquipmentID) ON DELETE RESTRICT ON UPDATE RESTRICT);
CREATE UNIQUE INDEX IF NOT EXISTS UX_Flexural_Selected ON FlexuralTestSeries(MaterialID) WHERE IsSelectedForPublication=1;
CREATE TABLE IF NOT EXISTS FlexuralTestSpecimens(
 SpecimenID TEXT PRIMARY KEY NOT NULL, SeriesID TEXT NOT NULL, SpecimenNumber INTEGER NOT NULL CHECK(SpecimenNumber>0),
 ActualWidthMm REAL, ActualThicknessMm REAL, ActualSupportSpanMm REAL,
 D1 REAL, F1 REAL, D2 REAL, F2 REAL, EndD REAL, EndF REAL, MaxF REAL, Outcome INTEGER NOT NULL,
 MetadataJson TEXT NOT NULL, UNIQUE(SeriesID,SpecimenNumber),
 FOREIGN KEY(SeriesID) REFERENCES FlexuralTestSeries(SeriesID) ON DELETE RESTRICT ON UPDATE RESTRICT);
CREATE TABLE IF NOT EXISTS FlexuralMeasurementPoints(
 SpecimenID TEXT NOT NULL, PointNumber INTEGER NOT NULL CHECK(PointNumber>0), TargetDisplacementMm REAL,
 ActualDisplacementMm REAL, ForceN REAL, IsExcluded INTEGER NOT NULL, ExclusionReason TEXT NOT NULL,
 PRIMARY KEY(SpecimenID,PointNumber), FOREIGN KEY(SpecimenID) REFERENCES FlexuralTestSpecimens(SpecimenID) ON DELETE RESTRICT ON UPDATE RESTRICT);
CREATE TRIGGER IF NOT EXISTS TR_Flexural_MaterialInsert BEFORE INSERT ON FlexuralTestSeries
WHEN NOT EXISTS(SELECT 1 FROM NativeMaterialManagerRows WHERE MaterialID=NEW.MaterialID)
BEGIN SELECT RAISE(ABORT,'Flexural series requires an existing MaterialID.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Flexural_PreserveMaterialDelete BEFORE DELETE ON NativeMaterialManagerRows
WHEN EXISTS(SELECT 1 FROM FlexuralTestSeries WHERE MaterialID=OLD.MaterialID)
BEGIN SELECT RAISE(ABORT,'Material has saved flexural series; preserve or archive it.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Flexural_PreserveMaterialIdentity BEFORE UPDATE OF MaterialID ON NativeMaterialManagerRows
WHEN OLD.MaterialID<>NEW.MaterialID AND EXISTS(SELECT 1 FROM FlexuralTestSeries WHERE MaterialID=OLD.MaterialID)
BEGIN SELECT RAISE(ABORT,'Material identity has saved flexural series.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Flexural_ImmutableMethod BEFORE UPDATE ON FlexuralTestMethods
WHEN OLD.ConfigurationJson<>NEW.ConfigurationJson AND EXISTS(SELECT 1 FROM FlexuralTestSeries WHERE MethodID=OLD.MethodID)
BEGIN SELECT RAISE(ABORT,'Used flexural method versions are immutable.'); END;
CREATE TRIGGER IF NOT EXISTS TR_Flexural_ImmutableEquipment BEFORE UPDATE ON FlexuralEquipment
WHEN OLD.ConfigurationJson<>NEW.ConfigurationJson AND EXISTS(SELECT 1 FROM FlexuralTestSeries WHERE EquipmentID=OLD.EquipmentID)
BEGIN SELECT RAISE(ABORT,'Used flexural equipment versions are immutable.'); END;
""";
        command.ExecuteNonQuery();
        var addedExtendedColumns = EnsureFlexuralExtendedColumns(connection);
        if (addedExtendedColumns) EnsureFlexuralExtendedCompatibility(connection);
        EnsureFlexuralStopColumns(connection);
        EnsureFlexuralDefaultMethod(connection);
    }

    private static void EnsureFlexuralStopColumns(SqliteConnection connection)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var inspect = connection.CreateCommand())
        {
            inspect.CommandText = "PRAGMA table_info(FlexuralTestSpecimens);";
            using var reader = inspect.ExecuteReader();
            while (reader.Read()) names.Add(reader.GetString(1));
        }
        foreach (var name in new[] { "StopDisplacementMm", "StopForceN" })
        {
            if (names.Contains(name)) continue;
            using var add = connection.CreateCommand();
            add.CommandText = $"ALTER TABLE FlexuralTestSpecimens ADD COLUMN {name} REAL;";
            add.ExecuteNonQuery();
        }
        // No legacy End mapping: these are independent, unperformed stop observations.
    }
    private static bool EnsureFlexuralExtendedColumns(SqliteConnection connection)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using (var inspect = connection.CreateCommand())
        {
            inspect.CommandText = "PRAGMA table_info(FlexuralTestSpecimens);";
            using var reader = inspect.ExecuteReader();
            while (reader.Read()) names.Add(reader.GetString(1));
        }
        var added = false;
        foreach (var (name, type) in new[] {
            ("ReferenceDisplacementMm", "REAL"), ("ReferenceForceN", "REAL"),
            ("MaximumForceDisplacementMm", "REAL"), ("PeakConfirmed", "INTEGER NOT NULL DEFAULT 0"),
            ("BreakDisplacementMm", "REAL"), ("BreakForceN", "REAL"),
            ("LegacyMigrationReview", "TEXT NOT NULL DEFAULT ''") })
        {
            if (names.Contains(name)) continue;
            using var add = connection.CreateCommand();
            add.CommandText = $"ALTER TABLE FlexuralTestSpecimens ADD COLUMN {name} {type};";
            add.ExecuteNonQuery(); added = true;
        }
        return added;
    }

    /// <summary>Maps only unambiguous v1.0 raw fields; invoke on schema47 migration or older Excel restore, never ordinary editing.</summary>
    internal static void EnsureFlexuralExtendedCompatibility(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        var legacyMethods = new List<string>();
        using (var methods = connection.CreateCommand())
        {
            methods.Transaction = transaction;
            methods.CommandText = "SELECT MethodID,ConfigurationJson FROM FlexuralTestMethods;";
            using var reader = methods.ExecuteReader();
            while (reader.Read())
                if (JsonSerializer.Deserialize<FlexuralMethod>(reader.GetString(1))?.MethodVersion == "1.0") legacyMethods.Add(reader.GetString(0));
        }
        foreach (var method in legacyMethods)
        {
            using var migrate = connection.CreateCommand();
            migrate.Transaction = transaction;
            migrate.CommandText = """
UPDATE FlexuralTestSpecimens
SET ReferenceDisplacementMm=CASE WHEN Outcome=1 THEN COALESCE(ReferenceDisplacementMm,EndD) ELSE ReferenceDisplacementMm END,
    ReferenceForceN=CASE WHEN Outcome=1 THEN COALESCE(ReferenceForceN,EndF) ELSE ReferenceForceN END,
    BreakDisplacementMm=CASE WHEN Outcome=2 THEN COALESCE(BreakDisplacementMm,EndD) ELSE BreakDisplacementMm END,
    BreakForceN=CASE WHEN Outcome=2 THEN COALESCE(BreakForceN,EndF) ELSE BreakForceN END,
    LegacyMigrationReview=CASE WHEN Outcome NOT IN (0,1,2) AND (EndF IS NOT NULL OR Outcome<>5 AND EndD IS NOT NULL)
        AND LegacyMigrationReview='' THEN 'Historical v1.0 End reading retained without assigning it to reference or fracture; review original outcome and notes.'
        ELSE LegacyMigrationReview END
WHERE SeriesID IN (SELECT SeriesID FROM FlexuralTestSeries WHERE MethodID=$method);
""";
            migrate.Parameters.AddWithValue("$method", method);
            migrate.ExecuteNonQuery();
        }
    }

    internal static void EnsureFlexuralDefaultMethod(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "INSERT OR IGNORE INTO FlexuralTestMethods VALUES($method,$json); INSERT OR IGNORE INTO FlexuralTestMethods VALUES($extended,$extendedJson); INSERT OR IGNORE INTO FlexuralEquipment VALUES($equipment,$equipmentJson);";
        command.Parameters.AddWithValue("$method", FlexuralMethod.Default.MethodID);
        command.Parameters.AddWithValue("$json", JsonSerializer.Serialize(FlexuralMethod.Default));
        command.Parameters.AddWithValue("$extended", FlexuralMethod.Extended.MethodID);
        command.Parameters.AddWithValue("$extendedJson", JsonSerializer.Serialize(FlexuralMethod.Extended));
        command.Parameters.AddWithValue("$equipment", new FlexuralEquipment().EquipmentID);
        command.Parameters.AddWithValue("$equipmentJson", JsonSerializer.Serialize(new FlexuralEquipment()));
        command.ExecuteNonQuery();
    }

    public List<FlexuralTestSeries> LoadFlexuralSeries()
    {
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        return ReadFlexuralSeries(connection);
    }

    internal static List<FlexuralTestSeries> ReadFlexuralSeries(SqliteConnection connection, SqliteTransaction? transaction = null)
    {
        var result = new List<FlexuralTestSeries>();
        using (var integrity = connection.CreateCommand())
        {
            integrity.Transaction = transaction;
            integrity.CommandText = "SELECT (SELECT count(*) FROM FlexuralTestSeries s LEFT JOIN NativeMaterialManagerRows m ON m.MaterialID=s.MaterialID LEFT JOIN FlexuralTestMethods f ON f.MethodID=s.MethodID LEFT JOIN FlexuralEquipment e ON e.EquipmentID=s.EquipmentID WHERE m.MaterialID IS NULL OR f.MethodID IS NULL OR e.EquipmentID IS NULL) + (SELECT count(*) FROM FlexuralTestSpecimens p LEFT JOIN FlexuralTestSeries s ON s.SeriesID=p.SeriesID WHERE s.SeriesID IS NULL) + (SELECT count(*) FROM FlexuralMeasurementPoints p LEFT JOIN FlexuralTestSpecimens s ON s.SpecimenID=p.SpecimenID WHERE s.SpecimenID IS NULL);";
            if (Convert.ToInt64(integrity.ExecuteScalar(), CultureInfo.InvariantCulture) != 0) throw new InvalidOperationException("Orphaned flexural data; preserve and repair relationships before use.");
        }
        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;
            command.CommandText = "SELECT s.SeriesID,s.MaterialID,s.MethodID,s.EquipmentID,s.MetadataJson,s.IsSelectedForPublication,s.PublicationApproved,m.ConfigurationJson,e.ConfigurationJson FROM FlexuralTestSeries s JOIN FlexuralTestMethods m ON m.MethodID=s.MethodID JOIN FlexuralEquipment e ON e.EquipmentID=s.EquipmentID ORDER BY s.MaterialID,s.SeriesID;";
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                var row = JsonSerializer.Deserialize<FlexuralTestSeries>(reader.GetString(4)) ?? throw new InvalidOperationException("Invalid flexural series metadata.");
                if (row.SeriesID != reader.GetString(0) || row.MaterialID != reader.GetString(1)) throw new InvalidOperationException("Flexural metadata identity differs from SQLite identity.");
                row.Method = JsonSerializer.Deserialize<FlexuralMethod>(reader.GetString(7)) ?? throw new InvalidOperationException("Invalid flexural method.");
                row.Equipment = JsonSerializer.Deserialize<FlexuralEquipment>(reader.GetString(8)) ?? throw new InvalidOperationException("Invalid flexural equipment.");
                if (row.Method.MethodID != reader.GetString(2) || row.Equipment.EquipmentID != reader.GetString(3)) throw new InvalidOperationException("Flexural configuration identity mismatch.");
                row.IsSelectedForPublication = reader.GetInt32(5) != 0;
                row.PublicationApproved = reader.GetInt32(6) != 0;
                row.Specimens = [];
                result.Add(row);
            }
        }
        foreach (var row in result)
        {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "SELECT SpecimenID,SpecimenNumber,ActualWidthMm,ActualThicknessMm,ActualSupportSpanMm,D1,F1,D2,F2,EndD,EndF,MaxF,Outcome,MetadataJson,ReferenceDisplacementMm,ReferenceForceN,MaximumForceDisplacementMm,PeakConfirmed,BreakDisplacementMm,BreakForceN,LegacyMigrationReview,StopDisplacementMm,StopForceN FROM FlexuralTestSpecimens WHERE SeriesID=$id ORDER BY SpecimenNumber;";
            command.Parameters.AddWithValue("$id", row.SeriesID);
            using (var reader = command.ExecuteReader())
            while (reader.Read())
            {
                var sample = JsonSerializer.Deserialize<FlexuralSpecimen>(reader.GetString(13)) ?? throw new InvalidOperationException("Invalid flexural specimen metadata.");
                if (sample.SpecimenID != reader.GetString(0) || sample.SpecimenNumber != reader.GetInt32(1)) throw new InvalidOperationException("Flexural specimen identity mismatch.");
                double? Number(int i) => reader.IsDBNull(i) ? null : reader.GetDouble(i);
                sample.ActualWidthMm = Number(2); sample.ActualThicknessMm = Number(3); sample.ActualSupportSpanMm = Number(4);
                sample.D1 = Number(5); sample.F1 = Number(6); sample.D2 = Number(7); sample.F2 = Number(8);
                sample.EndD = Number(9); sample.EndF = Number(10); sample.MaxF = Number(11); sample.Outcome = (FlexuralOutcome)reader.GetInt32(12);
                sample.RefD = Number(14); sample.RefF = Number(15); sample.MaxD = Number(16); sample.PeakConfirmed = reader.GetInt32(17) != 0;
                sample.BreakD = Number(18); sample.BreakF = Number(19); sample.LegacyMigrationReview = reader.GetString(20);
                sample.StopD = Number(21); sample.StopF = Number(22);
                sample.DevelopmentPoints = [];
                row.Specimens.Add(sample);
            }
            foreach (var sample in row.Specimens)
            {
                using var points = connection.CreateCommand();
                points.Transaction = transaction;
                points.CommandText = "SELECT PointNumber,TargetDisplacementMm,ActualDisplacementMm,ForceN,IsExcluded,ExclusionReason FROM FlexuralMeasurementPoints WHERE SpecimenID=$id ORDER BY PointNumber;";
                points.Parameters.AddWithValue("$id", sample.SpecimenID);
                using var reader = points.ExecuteReader();
                while (reader.Read()) sample.DevelopmentPoints.Add(new()
                {
                    PointNumber = reader.GetInt32(0), TargetDisplacementMm = reader.IsDBNull(1) ? null : reader.GetDouble(1),
                    ActualDisplacementMm = reader.IsDBNull(2) ? null : reader.GetDouble(2), ForceN = reader.IsDBNull(3) ? null : reader.GetDouble(3),
                    IsExcluded = reader.GetInt32(4) != 0, ExclusionReason = reader.GetString(5)
                });
            }
            ValidateFlexuralSeries(row);
        }
        return result;
    }

    public void SaveFlexuralSeries(IReadOnlyCollection<FlexuralTestSeries> rows)
    {
        foreach (var row in rows) ValidateFlexuralSeries(row);
        CreateThrottledAutomaticBackupBeforeWrite();
        using var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        WriteFlexuralSeries(connection, rows);
    }

    internal static void WriteFlexuralSeries(SqliteConnection connection, IReadOnlyCollection<FlexuralTestSeries> rows)
    {
        if (rows.Select(r => r.SeriesID).Distinct(StringComparer.Ordinal).Count() != rows.Count) throw new InvalidOperationException("Duplicate flexural series identity.");
        foreach (var row in rows) ValidateFlexuralSeries(row);
        using var transaction = connection.BeginTransaction();
        void Execute(string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = connection.CreateCommand(); command.Transaction = transaction; command.CommandText = sql;
            foreach (var (name, value) in parameters) command.Parameters.AddWithValue(name, value ?? DBNull.Value);
            command.ExecuteNonQuery();
        }
        // Clear only explicitly supplied selections before assigning a different selected series.
        foreach (var row in rows) Execute("UPDATE FlexuralTestSeries SET IsSelectedForPublication=0 WHERE SeriesID=$id AND MaterialID=$material;", ("$id", row.SeriesID), ("$material", row.MaterialID));
        foreach (var row in rows)
        {
            Execute("INSERT INTO FlexuralTestMethods VALUES($id,$json) ON CONFLICT(MethodID) DO UPDATE SET ConfigurationJson=excluded.ConfigurationJson;", ("$id", row.Method.MethodID), ("$json", JsonSerializer.Serialize(row.Method)));
            Execute("INSERT INTO FlexuralEquipment VALUES($id,$json) ON CONFLICT(EquipmentID) DO UPDATE SET ConfigurationJson=excluded.ConfigurationJson;", ("$id", row.Equipment.EquipmentID), ("$json", JsonSerializer.Serialize(row.Equipment)));
            using (var identity = connection.CreateCommand())
            {
                identity.Transaction = transaction;
                identity.CommandText = "SELECT MaterialID,MethodID FROM FlexuralTestSeries WHERE SeriesID=$id;";
                identity.Parameters.AddWithValue("$id", row.SeriesID);
                using var existing = identity.ExecuteReader();
                if (existing.Read())
                {
                    if (existing.GetString(0) != row.MaterialID) throw new InvalidOperationException("A historical flexural series cannot change MaterialID.");
                    if (existing.GetString(1) != row.Method.MethodID) throw new InvalidOperationException("A historical flexural series cannot change method; create a new series for the new method version.");
                }
            }
            var metadata = JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(row))!;
            metadata.Specimens = []; metadata.Method = FlexuralMethod.Default; metadata.Equipment = new();
            Execute("INSERT INTO FlexuralTestSeries VALUES($id,$material,$method,$equipment,$json,$selected,$approved,$updated) ON CONFLICT(SeriesID) DO UPDATE SET MethodID=excluded.MethodID,EquipmentID=excluded.EquipmentID,MetadataJson=excluded.MetadataJson,IsSelectedForPublication=excluded.IsSelectedForPublication,PublicationApproved=excluded.PublicationApproved,UpdatedUtc=excluded.UpdatedUtc;",
                ("$id", row.SeriesID), ("$material", row.MaterialID), ("$method", row.Method.MethodID), ("$equipment", row.Equipment.EquipmentID),
                ("$json", JsonSerializer.Serialize(metadata)), ("$selected", row.IsSelectedForPublication ? 1 : 0), ("$approved", row.PublicationApproved ? 1 : 0), ("$updated", DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)));
            foreach (var sample in row.Specimens)
            {
                using (var ownership = connection.CreateCommand())
                {
                    ownership.Transaction = transaction;
                    ownership.CommandText = "SELECT SeriesID,SpecimenNumber FROM FlexuralTestSpecimens WHERE SpecimenID=$id;";
                    ownership.Parameters.AddWithValue("$id", sample.SpecimenID);
                    using var owner = ownership.ExecuteReader();
                    if (owner.Read() && (owner.GetString(0) != row.SeriesID || owner.GetInt32(1) != sample.SpecimenNumber))
                        throw new InvalidOperationException("Flexural specimen identity belongs to a different series or number.");
                }
                var data = JsonSerializer.Deserialize<FlexuralSpecimen>(JsonSerializer.Serialize(sample))!;
                data.DevelopmentPoints = [];
                // Owned upserts never delete samples omitted by a filtered or partial editor.
                Execute("INSERT INTO FlexuralTestSpecimens(SpecimenID,SeriesID,SpecimenNumber,ActualWidthMm,ActualThicknessMm,ActualSupportSpanMm,D1,F1,D2,F2,EndD,EndF,MaxF,Outcome,MetadataJson,ReferenceDisplacementMm,ReferenceForceN,MaximumForceDisplacementMm,PeakConfirmed,BreakDisplacementMm,BreakForceN,LegacyMigrationReview,StopDisplacementMm,StopForceN) VALUES($id,$series,$number,$b,$h,$l,$d1,$f1,$d2,$f2,$endD,$endF,$max,$outcome,$json,$refD,$refF,$maxD,$peak,$breakD,$breakF,$review,$stopD,$stopF) ON CONFLICT(SpecimenID) DO UPDATE SET ActualWidthMm=excluded.ActualWidthMm,ActualThicknessMm=excluded.ActualThicknessMm,ActualSupportSpanMm=excluded.ActualSupportSpanMm,D1=excluded.D1,F1=excluded.F1,D2=excluded.D2,F2=excluded.F2,EndD=excluded.EndD,EndF=excluded.EndF,MaxF=excluded.MaxF,Outcome=excluded.Outcome,MetadataJson=excluded.MetadataJson,ReferenceDisplacementMm=excluded.ReferenceDisplacementMm,ReferenceForceN=excluded.ReferenceForceN,MaximumForceDisplacementMm=excluded.MaximumForceDisplacementMm,PeakConfirmed=excluded.PeakConfirmed,BreakDisplacementMm=excluded.BreakDisplacementMm,BreakForceN=excluded.BreakForceN,LegacyMigrationReview=excluded.LegacyMigrationReview,StopDisplacementMm=excluded.StopDisplacementMm,StopForceN=excluded.StopForceN WHERE FlexuralTestSpecimens.SeriesID=excluded.SeriesID AND FlexuralTestSpecimens.SpecimenNumber=excluded.SpecimenNumber;",
                    ("$id", sample.SpecimenID), ("$series", row.SeriesID), ("$number", sample.SpecimenNumber), ("$b", sample.ActualWidthMm), ("$h", sample.ActualThicknessMm), ("$l", sample.ActualSupportSpanMm),
                    ("$d1", sample.D1), ("$f1", sample.F1), ("$d2", sample.D2), ("$f2", sample.F2), ("$endD", sample.EndD), ("$endF", sample.EndF), ("$max", sample.MaxF), ("$outcome", (int)sample.Outcome), ("$json", JsonSerializer.Serialize(data)),
                    ("$refD", sample.RefD), ("$refF", sample.RefF), ("$maxD", sample.MaxD), ("$peak", sample.PeakConfirmed ? 1 : 0), ("$breakD", sample.BreakD), ("$breakF", sample.BreakF), ("$review", sample.LegacyMigrationReview), ("$stopD", sample.StopD), ("$stopF", sample.StopF));
                foreach (var point in sample.DevelopmentPoints)
                    Execute("INSERT INTO FlexuralMeasurementPoints VALUES($id,$number,$target,$actual,$force,$excluded,$reason) ON CONFLICT(SpecimenID,PointNumber) DO UPDATE SET TargetDisplacementMm=excluded.TargetDisplacementMm,ActualDisplacementMm=excluded.ActualDisplacementMm,ForceN=excluded.ForceN,IsExcluded=excluded.IsExcluded,ExclusionReason=excluded.ExclusionReason;",
                        ("$id", sample.SpecimenID), ("$number", point.PointNumber), ("$target", point.TargetDisplacementMm), ("$actual", point.ActualDisplacementMm), ("$force", point.ForceN), ("$excluded", point.IsExcluded ? 1 : 0), ("$reason", point.ExclusionReason));
            }
        }
        transaction.Commit();
    }

    public static void ValidateFlexuralSeries(FlexuralTestSeries row)
    {
        if (string.IsNullOrWhiteSpace(row.SeriesID) || string.IsNullOrWhiteSpace(row.MaterialID) || string.IsNullOrWhiteSpace(row.Method.MethodID) || string.IsNullOrWhiteSpace(row.Equipment.EquipmentID)) throw new InvalidOperationException("Flexural identities are required.");
        if (string.IsNullOrWhiteSpace(row.PrintOrientation) || row.SpecimenCountPlanned <= 0) throw new InvalidOperationException("A single orientation and positive planned count are required.");
        if (row.IsDevelopment && (row.PublicationApproved || row.IsSelectedForPublication)) throw new InvalidOperationException("Development series cannot be production publication series.");
        var method = row.Method;
        if (method.MethodVersion is not ("1.0" or "1.1")) throw new InvalidOperationException("Unsupported flexural method version.");
        ValidateNumbers([method.MaxExtendedDisplacementMm], true);
        ValidateNumbers([method.EndpointToleranceMm], true);
        if (method.ExtendedAnalysisVersion is not (null or 1) ||
            method.ExtendedAnalysisVersion == 1 && (method.MethodVersion != "1.1" ||
                method.MaxExtendedDisplacementMm is null || method.EndpointToleranceMm is null ||
                method.EndpointToleranceMm >= method.MaxExtendedDisplacementMm || string.IsNullOrWhiteSpace(method.FixtureVersion)))
            throw new InvalidOperationException("Extended analysis requires its versioned limit, comparison tolerance and fixture version.");
        if (new[] { method.SpecimenLengthMm, method.DefaultWidthMm, method.DefaultThicknessMm, method.SupportSpanMm, method.TargetSpeedMmPerMin, method.FinalTargetStrainPercent, method.LowForceResolutionIncrements, method.GoodCvThresholdPercent, method.HighCvThresholdPercent }.Any(v => !double.IsFinite(v) || v <= 0) ||
            !double.IsFinite(method.ModulusTargetD1Mm) || !double.IsFinite(method.ModulusTargetD2Mm) || method.ModulusTargetD1Mm < 0 || method.ModulusTargetD2Mm <= method.ModulusTargetD1Mm ||
            !double.IsFinite(method.ModulusDisplacementToleranceMm) || method.ModulusDisplacementToleranceMm < 0 || !double.IsFinite(method.FinalStrainTolerancePercent) || method.FinalStrainTolerancePercent < 0 || method.DefaultSpecimenCount <= 0 || method.HighCvThresholdPercent <= method.GoodCvThresholdPercent)
            throw new InvalidOperationException("Invalid flexural method configuration.");
        ValidateEquipment(row.Equipment);
        if (row.Specimens.Select(s => s.SpecimenNumber).Distinct().Count() != row.Specimens.Count || row.Specimens.Select(s => s.SpecimenID).Distinct(StringComparer.Ordinal).Count() != row.Specimens.Count)
            throw new InvalidOperationException("Duplicate flexural specimen identity or number.");
        foreach (var sample in row.Specimens)
        {
            if (string.IsNullOrWhiteSpace(sample.SpecimenID) || sample.SpecimenNumber <= 0 || !Enum.IsDefined(sample.Outcome)) throw new InvalidOperationException("Invalid flexural specimen identity or outcome.");
            if (!Enum.IsDefined(sample.TerminationReason)) throw new InvalidOperationException("Unsupported flexural termination reason.");
            if (method.ExtendedAnalysisVersion != 1 && (sample.TerminationReason != FlexuralTerminationReason.None || (int)sample.Outcome >= 13))
                throw new InvalidOperationException("Post-peak termination metadata requires an explicit versioned analysis method.");
            if (method.MethodVersion == "1.0" && sample.TerminationReason != FlexuralTerminationReason.None)
                throw new InvalidOperationException("Historical v1.0 retains its original termination contract.");
            if (method.MethodVersion == "1.0" && (int)sample.Outcome > 7)
                throw new InvalidOperationException("Extended test outcomes require a new version 1.1 series; historical 1.0 series retain their outcome contract.");
            ValidateNumbers(new[] { sample.ActualWidthMm, sample.ActualThicknessMm, sample.ActualSupportSpanMm }, true);
            ValidateNumbers(new[] { sample.D1, sample.F1, sample.D2, sample.F2, sample.EndD, sample.EndF, sample.MaxF, sample.PeakDisplacementMm }, false);
            ValidateNumbers(new[] { sample.RefD, sample.RefF, sample.MaxF, sample.BreakF, sample.StopF }, false);
            ValidateNumbers(new[] { sample.MaxD, sample.BreakD, sample.StopD }, true);
            FlexuralPositionAcceptanceService.Validate(sample, method);
            if (sample.IsExcluded && string.IsNullOrWhiteSpace(sample.ExclusionReason)) throw new InvalidOperationException("Excluded flexural specimen requires a reason.");
            if (sample.EquipmentOverride is not null) ValidateEquipment(sample.EquipmentOverride);
            if (sample.DevelopmentPoints.Select(p => p.PointNumber).Distinct().Count() != sample.DevelopmentPoints.Count) throw new InvalidOperationException("Duplicate development point number.");
            foreach (var point in sample.DevelopmentPoints)
            {
                if (point.PointNumber <= 0 || point.IsExcluded && string.IsNullOrWhiteSpace(point.ExclusionReason)) throw new InvalidOperationException("Development point requires positive number and exclusion reason where excluded.");
                ValidateNumbers(new[] { point.TargetDisplacementMm, point.ActualDisplacementMm, point.ForceN }, false);
            }
        }
    }

    private static void ValidateNumbers(IEnumerable<double?> values, bool positive)
    {
        if (values.Any(v => v.HasValue && (!double.IsFinite(v.Value) || (positive ? v.Value <= 0 : v.Value < 0))))
            throw new InvalidOperationException(positive ? "Dimensions must be positive finite numbers." : "Measurements must be nonnegative finite numbers or missing.");
    }

    private static void ValidateEquipment(FlexuralEquipment equipment)
    {
        ValidateNumbers(new[] { equipment.MaximumForceN, equipment.ForceResolutionN, equipment.MinimumUsableForceN, equipment.DisplacementResolutionMm, equipment.LoadingNoseRadiusMm, equipment.SupportRollerRadiusMm }, true);
        ValidateNumbers(new[] { equipment.ForceAccuracyN, equipment.DisplacementAccuracyMm }, false);
    }
}
