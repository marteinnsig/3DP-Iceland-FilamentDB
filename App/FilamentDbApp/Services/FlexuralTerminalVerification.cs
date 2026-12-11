using FilamentDbApp.Data;
using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using Microsoft.Data.Sqlite;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FilamentDbApp.Services;

/// <summary>Independent stop/observed-maximum examples and disposable in-memory persistence checks.</summary>
public static class FlexuralTerminalVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool passed, string name) { if (!passed) failures.Add("Flexural terminal: " + name); }
        bool Near(double? actual, double expected) => actual is double value && double.IsFinite(value) && Math.Abs(value - expected) < 1e-8;
        var method = FlexuralMethod.Extended;
        FlexuralSpecimen New() => new() { SpecimenID = "STOP-SPEC", SpecimenNumber = 1, EndD = null,
            PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() };
        void Commit(FlexuralSpecimen sample, string property, double? value)
        {
            typeof(FlexuralSpecimen).GetProperty(property)!.SetValue(sample, value);
            FlexuralObservationService.ApplyCommittedReadings(sample);
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, property);
        }
        var sample = New();
        Commit(sample, "F1", 5); Commit(sample, "F2", 15);
        Commit(sample, "StopD", 20);
        Check(sample.Outcome == FlexuralOutcome.InProgress, "stop position alone is partial");
        Commit(sample, "StopF", 10);
        var result = FlexuralCalculationService.Calculate(sample, method);
        Check(sample.Outcome == FlexuralOutcome.CompletedAtStop && FlexuralObservationService.DisplayStatus(sample) == "Completed" &&
            Near(result.TerminalStressMPa, 6) && Near(result.TerminalStrainPercent, 11.71875) && Near(result.TerminalDeflectionMm, 20) &&
            Near(result.EstimatedModulusMPa, 1024) && !sample.PeakConfirmed && result.FlexuralStrengthMPa is null && result.ExtendedFlexuralPeakStressMPa is null,
            "20 mm nonfracture endpoint has independent engineering results and no inferred peak");
        Commit(sample, "StopF", 0);
        Check(sample.Outcome == FlexuralOutcome.CompletedAtStop && FlexuralCalculationService.Calculate(sample, method).TerminalStressMPa == 0,
            "measured zero endpoint force remains a valid completed reading");
        var capacity = new FlexuralEquipment { MaximumForceN = 9 };
        sample.StopF = 10;
        Check(FlexuralObservationService.InferOutcome(sample, capacity) != FlexuralOutcome.CompletedAtStop &&
            FlexuralCalculationService.Calculate(sample, method, capacity).TerminalStressMPa is null,
            "over-capacity endpoint force cannot complete the stop or produce stress");
        var noPosition = New(); Commit(noPosition, "StopF", 10);
        var missing = FlexuralCalculationService.Calculate(noPosition, method);
        Check(noPosition.StopD is null && noPosition.Outcome == FlexuralOutcome.InProgress && Near(missing.TerminalStressMPa, 6) &&
            missing.TerminalStrainPercent is null && missing.TerminalDeflectionMm is null,
            "force-only endpoint never fabricates displacement or strain");
        var legacyDefault = new FlexuralSpecimen { EndF = 10, PositionsConfirmed = true };
        Check(legacyDefault.StopD is null && legacyDefault.StopF is null &&
            FlexuralObservationService.InferOutcome(legacyDefault) == FlexuralOutcome.NotTested &&
            FlexuralCalculationService.Calculate(legacyDefault, method).TerminalStressMPa is null,
            "historical End default and force are never reinterpreted as a stop");
        Commit(sample, "StopF", 10); Commit(sample, "BreakD", 21); Commit(sample, "BreakF", 8);
        var conflict = FlexuralCalculationService.Calculate(sample, method);
        Check(sample.Outcome == FlexuralOutcome.Fractured && conflict.TerminalStressMPa is null &&
            conflict.TerminalStrainPercent is null && Near(conflict.EstimatedModulusMPa, 1024) &&
            conflict.Warnings.Any(text => text.Contains("coexist", StringComparison.Ordinal)),
            "fracture overrides conflicting nonfracture endpoint without suppressing independent modulus");
        var chronology = New(); Commit(chronology, "F1", 5); Commit(chronology, "F2", 15);
        Commit(chronology, "MaxD", 9.2); Commit(chronology, "MaxF", 20);
        Commit(chronology, "StopD", 8); Commit(chronology, "StopF", 10);
        var outOfOrder = FlexuralCalculationService.Calculate(chronology, method);
        Check(outOfOrder.TerminalDeflectionMm is null && outOfOrder.TerminalStrainPercent is null &&
            Near(outOfOrder.EstimatedModulusMPa, 1024) && outOfOrder.Warnings.Any(text => text.Contains("precedes", StringComparison.Ordinal)),
            "stop before maximum position exposes chronology warning while retaining modulus");
        var observed = New(); Commit(observed, "MaxD", 9.2); Commit(observed, "MaxF", 20);
        observed.PeakConfirmed = true; Commit(observed, "BreakD", 12); Commit(observed, "BreakF", 25);
        var observedSnapshot = JsonSerializer.Serialize(observed);
        var highest = FlexuralCalculationService.Calculate(observed, method);
        Check(Near(highest.MaximumForceN, 25) && Near(highest.MaximumMeasuredStressMPa, 15) &&
            highest.DeflectionAtMaximumForceMm is null && highest.StrainAtMaximumForcePercent is null &&
            highest.ConfirmedPeakStressMPa is null && highest.FlexuralStrengthMPa is null && highest.ExtendedFlexuralPeakStressMPa is null &&
            highest.Errors.Any(text => text.Contains("below", StringComparison.Ordinal)) && JsonSerializer.Serialize(observed) == observedSnapshot,
            "higher observed fracture force supplies maximum stress but cannot legitimize inconsistent maximum position or peak");
        var stopSeries = new FlexuralTestSeries { Method = method, Specimens = [chronology] };
        var seriesSnapshot = JsonSerializer.Serialize(stopSeries);
        var summary = FlexuralStatisticsService.Summarize(stopSeries);
        Check(summary.StopStress.Count == 1 && summary.StopStrain.Count == 0 && summary.FractureCount == 0 &&
            summary.ValidOutcomeCount == 1 && JsonSerializer.Serialize(stopSeries) == seriesSnapshot,
            "terminal statistics use metric-specific availability without read-side mutation");

        using var connection = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        connection.Open();
        using (var seed = connection.CreateCommand())
        {
            seed.CommandText = "CREATE TABLE NativeMaterialManagerRows(MaterialID TEXT PRIMARY KEY); INSERT INTO NativeMaterialManagerRows VALUES('STOP'),('OLD-END');";
            seed.ExecuteNonQuery();
        }
        LocalDatabase.EnsureFlexuralSchema(connection);
        var persisted = New(); Commit(persisted, "StopD", 20); Commit(persisted, "StopF", 10);
        var savedSeries = new FlexuralTestSeries { SeriesID = "STOP-SERIES", MaterialID = "STOP", Method = method, Specimens = [persisted] };
        var oldSeries = new FlexuralTestSeries { SeriesID = "OLD-END-SERIES", MaterialID = "OLD-END", Method = FlexuralMethod.Default,
            Specimens = [new FlexuralSpecimen { SpecimenID = "OLD-END-SPEC", SpecimenNumber = 1, EndF = 17, PositionsConfirmed = true,
                Outcome = FlexuralOutcome.CompletedAtTarget }] };
        LocalDatabase.WriteFlexuralSeries(connection, [savedSeries, oldSeries]);
        var restored = LocalDatabase.ReadFlexuralSeries(connection).Single(row => row.MaterialID == "STOP");
        Check(JsonSerializer.Serialize(restored) == JsonSerializer.Serialize(savedSeries), "stop raw fields and provenance roundtrip exactly");
        using (var corruptMetadata = connection.CreateCommand())
        {
            var metadata = JsonNode.Parse(JsonSerializer.Serialize(persisted))!;
            metadata["StopD"] = 999; metadata["StopF"] = 999;
            corruptMetadata.CommandText = "UPDATE FlexuralTestSpecimens SET MetadataJson=$json WHERE SpecimenID='STOP-SPEC'";
            corruptMetadata.Parameters.AddWithValue("$json", metadata.ToJsonString()); corruptMetadata.ExecuteNonQuery();
        }
        var normalized = LocalDatabase.ReadFlexuralSeries(connection).Single(row => row.MaterialID == "STOP").Specimens.Single();
        Check(normalized.StopD == 20 && normalized.StopF == 10 && FlexuralPositionAcceptanceService.IsPositionAccepted(normalized, "StopD", method),
            "normalized stop columns override conflicting metadata values");
        var oldBeforeMigration = JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection).Single(row => row.MaterialID == "OLD-END"));
        // Model an actual pre-stop database: it cannot contain accepted stop
        // evidence or a CompletedAtStop outcome after its stop columns disappear.
        using (var legacyMetadata = connection.CreateCommand())
        {
            var metadata = JsonNode.Parse(JsonSerializer.Serialize(persisted))!.AsObject();
            metadata.Remove("StopD"); metadata.Remove("StopF");
            metadata["PositionAcceptance"]?.AsObject().Remove("Stop");
            metadata["Outcome"] = (int)FlexuralOutcome.NotTested;
            legacyMetadata.CommandText = "UPDATE FlexuralTestSpecimens SET MetadataJson=$json,Outcome=0 WHERE SpecimenID='STOP-SPEC'";
            legacyMetadata.Parameters.AddWithValue("$json", metadata.ToJsonString());
            legacyMetadata.ExecuteNonQuery();
        }
        using (var legacyShape = connection.CreateCommand())
        {
            legacyShape.CommandText = "ALTER TABLE FlexuralTestSpecimens DROP COLUMN StopDisplacementMm; ALTER TABLE FlexuralTestSpecimens DROP COLUMN StopForceN;";
            legacyShape.ExecuteNonQuery();
        }
        // ReadFlexuralSeries requires normalized stop columns, so restore them before reading historical rows.
        LocalDatabase.EnsureFlexuralSchema(connection);
        var historicalAfter = LocalDatabase.ReadFlexuralSeries(connection).Single(row => row.MaterialID == "OLD-END");
        var afterFirstMigration = JsonSerializer.Serialize(historicalAfter);
        LocalDatabase.EnsureFlexuralSchema(connection);
        Check(historicalAfter.Specimens.Single().StopD is null && historicalAfter.Specimens.Single().StopF is null &&
            historicalAfter.Specimens.Single().EndF == 17 && historicalAfter.Specimens.Single().EndD == oldSeries.Specimens.Single().EndD &&
            afterFirstMigration == oldBeforeMigration &&
            JsonSerializer.Serialize(LocalDatabase.ReadFlexuralSeries(connection).Single(row => row.MaterialID == "OLD-END")) == afterFirstMigration,
            "additive stop-column migration is idempotent and never maps legacy End readings");
        return failures;
    }
}
