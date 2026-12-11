using System.Text.Json;
using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp.Services.Website;

/// <summary>Pure generation-scoped approval and immutable publication checks; no owner/database access.</summary>
public static class FlexuralWebsitePublicationVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        void Check(bool ok, string name) { if (!ok) failures.Add("Flexural publication: " + name); }
        var method = FlexuralSettingsService.CreateMethod(FlexuralSettingsService.CreateDefaultRows());
        var equipment = FlexuralSettingsService.CreateEquipment(method);
        var sample = new FlexuralSpecimen
        {
            SpecimenID = "PUBLICATION-S1", SpecimenNumber = 1, EndD = null,
            D1 = .5, F1 = 10, D2 = 1.5, F2 = 30, RefD = 5.97, RefF = 95,
            MaxD = 11, MaxF = 104, StopD = 20, StopF = 85, PeakConfirmed = true,
            Notes = "PRIVATE-SPECIMEN", Operator = "PRIVATE-OPERATOR",
            PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew()
        };
        foreach (var field in new[] { "D1", "F1", "D2", "F2", "RefD", "RefF", "MaxD", "StopD", "StopF" })
            FlexuralPositionAcceptanceService.ApplyCommittedEdit(sample, method, field, equipment);
        var current = new FlexuralTestSeries
        {
            SeriesID = "CURRENT", MaterialID = "A", CreatedUtc = "2026-12-07T01:00:00Z",
            Method = method, Equipment = equipment, Specimens = [sample], Notes = "PRIVATE-SERIES",
            PublicationApproved = false, IsSelectedForPublication = false
        };
        FlexuralTestSeries Copy(FlexuralTestSeries value) => JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(value))!;
        var older = Copy(current); older.SeriesID = "OLDER"; older.CreatedUtc = "2026-12-06T01:00:00Z";
        older.PublicationApproved = older.IsSelectedForPublication = true; older.Specimens[0].F2 = 25;
        var development = Copy(current); development.SeriesID = "DEVELOPMENT"; development.CreatedUtc = "2026-12-08T01:00:00Z"; development.IsDevelopment = true;
        var inactive = Copy(current); inactive.SeriesID = "INACTIVE"; inactive.MaterialID = "INACTIVE";
        var source = new[] { older, development, current, inactive };
        var before = JsonSerializer.Serialize(source);
        var snapshot = FlexuralWebsitePublicationSnapshot.Capture(source, ["A", "B"]);
        Check(snapshot.Count == 1 && snapshot.SampleCount == 1 && snapshot.MaterialIds.SequenceEqual(new[] { "A" }),
            "latest nondevelopment numeric record, active-only material and actual sample populations");
        var rejected = false;
        try { snapshot.Build("A", publicOutput: true); }
        catch (InvalidOperationException) { rejected = true; }
        Check(rejected, "public output requires explicit approval of this captured generation");
        using (var preview = JsonDocument.Parse(JsonSerializer.Serialize(snapshot.Build("A", publicOutput: false))))
        {
            var root = preview.RootElement;
            Check(root.GetProperty("localPreview").GetBoolean() && !root.GetProperty("publicationApproved").GetBoolean() &&
                  root.GetProperty("behavior").GetProperty("seriesId").GetString() == "CURRENT",
                "preview shows current draft, never the older selected history");
            Check(root.GetProperty("behavior").GetProperty("specimens").GetArrayLength() == 1 &&
                  !root.GetRawText().Contains("PRIVATE-", StringComparison.Ordinal), "preview points retain numeric privacy allowlist");
        }
        snapshot.ApproveForPublicOutput();
        var publicOne = snapshot.Build("A", publicOutput: true)!;
        using (var published = JsonDocument.Parse(JsonSerializer.Serialize(publicOne)))
        {
            var root = published.RootElement;
            Check(root.GetProperty("publicationApproved").GetBoolean() && !root.GetProperty("localPreview").GetBoolean() &&
                  root.GetProperty("publicationApprovalScope").GetString() == "generatedSnapshot" &&
                  root.GetProperty("behavior").GetProperty("specimens").GetArrayLength() == 1,
                "confirmed generation includes numeric specimen points without a generic public-detail flag");
            Check(!root.GetRawText().Contains("PRIVATE-", StringComparison.Ordinal), "public snapshot omits notes/operators");
            Check(root.GetProperty("estimatedFlexuralModulusMPa").GetProperty("validSpecimenCount").GetInt32() == 1 &&
                  root.GetProperty("estimatedFlexuralModulusMPa").GetProperty("sampleStandardDeviation").ValueKind == JsonValueKind.Null,
                "partial valid populations remain independent and do not invent singleton SD");
        }
        Check(before == JsonSerializer.Serialize(source), "approval and projections never mutate stored source flags or readings");
        ((Dictionary<string, object?>)publicOne)["publicationApproved"] = false;
        Check(snapshot.Build("A", true)!["publicationApproved"] is true, "returned projection mutation cannot alter captured approval/data");
        snapshot.RequireUnchanged(source.Reverse(), ["B", "A"]);
        var changed = source.Select(Copy).ToArray(); changed.Single(row => row.SeriesID == "CURRENT").Specimens[0].F2 = 31;
        var drift = false;
        try { snapshot.RequireUnchanged(changed, ["A", "B"]); } catch (InvalidOperationException) { drift = true; }
        Check(drift, "changed readings reject the approved generation rather than substitute newer data");
        changed = source.Select(Copy).ToArray(); changed.Single(row => row.IsDevelopment).Notes += "-changed";
        drift = false;
        try { snapshot.RequireUnchanged(changed, ["A", "B"]); } catch (InvalidOperationException) { drift = true; }
        Check(drift, "development metadata changes remain part of source-drift protection");
        drift = false;
        try { snapshot.RequireUnchanged(source, ["A"]); } catch (InvalidOperationException) { drift = true; }
        Check(drift, "active material scope changes require fresh review");
        var emptyNewest = Copy(current); emptyNewest.SeriesID = "EMPTY-NEWEST"; emptyNewest.CreatedUtc = "2026-12-09T01:00:00Z"; emptyNewest.Specimens = [];
        var emptySnapshot = FlexuralWebsitePublicationSnapshot.Capture(source.Append(emptyNewest), ["A"]);
        Check(emptySnapshot.Count == 0 && emptySnapshot.Build("A", false) is null, "latest empty record cannot resurrect approved older measurements");
        Check(FlexuralWebsitePublicationSnapshot.Capture([development], ["A"]).Count == 0, "development-only readings never enter public rankings");
        var anotherOperation = FlexuralWebsitePublicationSnapshot.Capture(source, ["A", "B"]);
        Check(!anotherOperation.IsApprovedForPublicOutput, "approval never leaks to a later website generation");
        return failures;
    }
}
