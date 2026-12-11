using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp.Services.Website;
using System.Text.Json;

namespace FilamentDbApp.Services;

/// <summary>Pure coverage examples: measured zero is evidence; notes, pending attempts and development work are not.</summary>
public static class MaterialTestCoverageVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool valid, string name) { if (!valid) failures.Add("Material test coverage: " + name); }
        var rating = new RatingResult(1, "Fixture", "Fixture");
        var measured = new MeasurementSetResult(0, null, null, 1, 1, rating);
        var pendulum = new PendulumMethodResults(new(1, 5, 1, 0, 0, 0, 0, null, null, 0, 0), 80, "");
        var six = new MaterialResults("A", new(measured, measured, 1, DateTime.UnixEpoch),
            new(measured, measured, 1, 1, 1, DateTime.UnixEpoch), new(0, 0, rating, DateTime.UnixEpoch), DateTime.UnixEpoch)
            { Izod = pendulum, Charpy = pendulum, HeatTemperatureC = 0 };
        var torsion = TorsionProjectionService.Build(new TorsionMeasurementRecord { MaterialID = "A", UprightSamples = ["0", "", "", "", ""] });
        var seven = six with { Torsion = torsion };
        var eight = seven with { HasFlexuralResults = true };
        var shrinkage = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord { MaterialID = "A", Lengths = ["80", "", "", "", ""] });
        var nine = eight with { Shrinkage = shrinkage };
        Check(MaterialResults.RequiredModuleCount == 8 && six.ResultModuleCount == 6 && six.RequiredResultModuleCount == 5 && !six.IsCompleteEngineeringSummary && six.SummaryStatus == "Partial",
            "original evidence remains six modules but only five of eight required tests");
        Check(seven.ResultModuleCount == 7 && seven.RequiredResultModuleCount == 6 && seven.HasTorsionResults && torsion.MeanTorqueNm == 0 && !seven.IsCompleteEngineeringSummary,
            "valid zero torque contributes the seventh module");
        Check(eight.ResultModuleCount == 8 && eight.RequiredResultModuleCount == 7 && !eight.IsCompleteEngineeringSummary && eight.SummaryStatus == "Partial" &&
            nine.RequiredResultModuleCount == 8 && nine.ResultModuleCount == 9 && nine.IsCompleteEngineeringSummary && nine.SummaryStatus == "Complete" &&
            shrinkage.HasResults && shrinkage.MeanShrinkagePercent == 0 && shrinkage.Score == 100 &&
            !(nine with { Torsion = null }).IsCompleteEngineeringSummary && !(nine with { HasFlexuralResults = false }).IsCompleteEngineeringSummary && !(nine with { Shrinkage = null }).IsCompleteEngineeringSummary,
            "valid 80 mm measured zero shrinkage completes eight required tests independently of optional Impact");
        var requiredOnly = nine with { Impact = null };
        for (var rigid = 0; rigid < 256; rigid++)
            for (var flexible = 0; flexible < 8; flexible++)
            {
                var shore = (flexible & 1) != 0;
                var compression = (flexible & 2) != 0;
                var hasShrinkage = (flexible & 4) != 0;
                var expected = flexible == 7 ? "Fully tested" : flexible == 0 ? "Not tested" : "Partially tested";
                Check(MaterialResults.BuildTestedStatus(System.Numerics.BitOperations.PopCount((uint)rigid), true, shore, compression, hasShrinkage) == expected,
                    "Flexible requires Shore, compression and Shrinkage independently of other rigid tests: " + rigid + "/" + flexible);
                var flexibleSummary = requiredOnly with { IsFlexibleMaterial = true, HasShoreResults = shore, HasCompressionResults = compression, Shrinkage = hasShrinkage ? shrinkage : null };
                Check(flexibleSummary.TestedStatus == expected && flexibleSummary.IsCompleteEngineeringSummary == (flexible == 7),
                    "shared summary follows Flexible completion: " + flexible);
                if (rigid == 0)
                {
                    var exported = new WebsiteChartGeneratorService().BuildPayload([new WebsiteChartMaterialInput(
                        new Dictionary<string, object?> { ["materialId"] = "A" }, flexibleSummary)]).Tensile.Single();
                    Check(Equals(exported["testedStatus"], expected) && Equals(exported["isFullyTested"], flexible == 7),
                        "website export uses shared Flexible completion: " + flexible);
                }
            }
        var session = new FlexibleTestSessionRecord { FlexibleTestSessionId = "F", MaterialID = "A" };
        var specimen = new FlexibleTestSpecimenRecord { SpecimenId = "F1", FlexibleTestSessionId = "F" };
        var force = new CompressionPointRecord { SpecimenId = "F1", TargetStrainPercent = "20", HoldTimeSeconds = "30", ForceN = "0" };
        var shoreReading = new ShoreHardnessReadingRecord { SpecimenId = "F1", ShoreScale = "A", HardnessValue = "0" };
        FlexibleMaterialEvidenceSnapshot Evidence() => FlexibleMaterialEvidenceService.Build("A", [session], [specimen], [force], [], [], [shoreReading]);
        Check(Evidence() is { HasCompressionResults: true, HasShoreResults: true }, "valid zero compression and Shore count");
        foreach (var invalid in new[] { "", "NB", "-1", "NaN" })
        {
            force.ForceN = invalid;
            Check(!Evidence().HasCompressionResults && Evidence().HasShoreResults, "invalid compression excluded: " + invalid);
        }
        force.ForceN = "10";
        force.TargetReached = false;
        Check(!Evidence().HasCompressionResults, "unreached compression target excluded");
        force.TargetReached = true;
        foreach (var invalid in new[] { "", "NB", "-1", "101", "NaN" })
        {
            shoreReading.HardnessValue = invalid;
            Check(!Evidence().HasShoreResults && Evidence().HasCompressionResults, "invalid Shore excluded: " + invalid);
        }
        shoreReading.HardnessValue = "80";
        shoreReading.ShoreScale = "D";
        Check(Evidence().HasShoreResults, "Shore D also qualifies");
        session.IsActive = false;
        Check(Evidence() is { HasShoreResults: false, HasCompressionResults: false }, "inactive sessions excluded from completion");
        Check(requiredOnly.IsCompleteEngineeringSummary && requiredOnly.RequiredResultModuleCount == 8 && requiredOnly.ResultModuleCount == 8,
            "all eight required results are complete without any Impact measurement");
        var requiredNames = new[] { "Tensile", "Stiffness", "Heat", "Izod", "Charpy", "Torsion", "Flexural", "Shrinkage" };
        for (var mask = 0; mask < 256; mask++)
        {
            var subset = requiredOnly with
            {
                Tensile = (mask & 1) != 0 ? requiredOnly.Tensile : null,
                Stiffness = (mask & 2) != 0 ? requiredOnly.Stiffness : null,
                HeatTemperatureC = (mask & 4) != 0 ? 0 : null,
                Izod = (mask & 8) != 0 ? pendulum : null,
                Charpy = (mask & 16) != 0 ? pendulum : null,
                Torsion = (mask & 32) != 0 ? torsion : null,
                HasFlexuralResults = (mask & 64) != 0,
                Shrinkage = (mask & 128) != 0 ? shrinkage : null
            };
            Check(subset.IsCompleteEngineeringSummary == (mask == 255) &&
                (subset with { Impact = eight.Impact }).IsCompleteEngineeringSummary == (mask == 255) &&
                subset.RequiredResultModuleCount == requiredNames.Where((_, index) => (mask & (1 << index)) != 0).Count(),
                "every required-test subset remains independent of optional Impact: " + mask);
        }
        var empty = new MaterialResults("A", null, null, null, DateTime.UnixEpoch);
        var impactOnly = empty with { Impact = eight.Impact };
        Check(impactOnly.HasAnyResults && impactOnly.HasImpactResults && impactOnly.ResultModuleCount == 1 &&
            impactOnly.RequiredResultModuleCount == 0 && !impactOnly.IsCompleteEngineeringSummary,
            "Impact-only historical evidence remains available without contributing required coverage");
        Check(!empty.HasAnyResults && empty.ResultModuleCount == 0 &&
            (empty with { Torsion = torsion }) is { HasAnyResults: true, ResultModuleCount: 1, IsCompleteEngineeringSummary: false } &&
            (empty with { HasFlexuralResults = true }) is { HasAnyResults: true, ResultModuleCount: 1, IsCompleteEngineeringSummary: false } &&
            (empty with { Shrinkage = shrinkage }) is { HasAnyResults: true, ResultModuleCount: 1, IsCompleteEngineeringSummary: false } &&
            !(empty with { Torsion = TorsionProjectionService.Build(new TorsionMeasurementRecord { TestNotes = "Notes only" }) }).HasAnyResults &&
            !(empty with { Shrinkage = ShrinkageStatistics.Build(new ShrinkageMeasurementRecord { TestNotes = "Notes only" }) }).HasAnyResults,
            "single new modules are partial and notes alone are not results");

        FlexuralTestSeries Series(string id, string material, bool performed = true) => new()
        {
            SeriesID = id, MaterialID = material, Method = FlexuralMethod.Extended,
            Specimens = [new FlexuralSpecimen { SpecimenNumber = 1, EndD = null, RefD = null, MaxF = performed ? 0 : null,
                Outcome = performed ? FlexuralOutcome.StoppedBeforePeak : FlexuralOutcome.NotTested,
                PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew() }]
        };
        var history = Series("A-old", "A");
        var selectedEmpty = Series("A-selected-empty", "a", false); selectedEmpty.IsSelectedForPublication = true;
        var duplicate = Series("A-other", "a");
        var development = Series("B-dev", "B"); development.IsDevelopment = true;
        var notes = Series("C-notes", "C", false); notes.Notes = "Notes without measurements";
        var pending = Series("D-pending", "D"); pending.Specimens[0].Outcome = FlexuralOutcome.NotTested;
        var validPair = Series("G-pair", "G", false);
        validPair.Specimens[0].F1 = 10; validPair.Specimens[0].F2 = 32;
        foreach (var property in new[] { "F1", "F2" })
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(validPair.Specimens[0], validPair.Method, property, validPair.Equipment);
        var legacyPending = Series("H-legacy-pending", "H", false);
        legacyPending.Method = FlexuralMethod.Default;
        legacyPending.Specimens[0].F1 = 10; legacyPending.Specimens[0].F2 = 32;
        legacyPending.Specimens[0].PositionsConfirmed = true; legacyPending.Specimens[0].PositionAcceptance = null;
        var outside = Series("Outside", "Outside");
        var excluded = Series("E-excluded", "E"); excluded.Specimens[0].IsExcluded = true;
        var missing = Series("F-missing", "F"); missing.Specimens[0].MaxF = null;
        var all = new[] { history, selectedEmpty, duplicate, development, notes, pending, outside, excluded, missing, validPair, legacyPending };
        var snapshot = JsonSerializer.Serialize(all);
        var scope = new[] { "a", "B", "C", "D", "E", "F", "G", "H" };
        var ids = FlexuralStatisticsService.MeasuredMaterialIds(all, scope);
        var summary = FlexuralStatisticsService.Summarize(history);
        Check(FlexuralStatisticsService.HasResults(summary) && summary.MaxForce.Count == 1 && summary.MaxForce.Mean == 0,
            "valid measured zero maximum force counts without inventing displacement");
        Check(ids.Count == 3 && ids.Contains("A") && ids.Contains("D") && ids.Contains("G") && !ids.Contains("H") &&
            validPair.Specimens[0].Outcome == FlexuralOutcome.NotTested &&
            FlexuralStatisticsService.Summarize(validPair).Modulus.Count == 1 &&
            FlexuralStatisticsService.CountMeasuredMaterials(all, scope) == ids.Count &&
            FlexuralStatisticsService.MeasuredMaterialIds(all, scope, FlexuralStatisticsService.Summarize).SetEquals(ids) &&
            JsonSerializer.Serialize(all) == snapshot,
            "all nondevelopment history counts once; extended readings and valid pairs count without manual outcome, while legacy pending/notes/excluded/missing/outside do not count or mutate");
        return failures;
    }
}
