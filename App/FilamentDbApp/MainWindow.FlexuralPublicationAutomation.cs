using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using FilamentDbApp.Models;
using FilamentDbApp.Services;
using FilamentDbApp.Services.Calculations;
using FilamentDbApp.Services.Website;

namespace FilamentDbApp;

public partial class MainWindow
{
    private string _flexuralPublicationPipelineFailure = string.Empty;

    // Verification-only, in-memory render of the native pipeline. No Generate/Publish action, file write or database mutation.
    private bool VerifyFlexuralWebsiteSnapshotPipeline()
    {
        _flexuralPublicationPipelineFailure = string.Empty;
        try
        {
            var rows = GetCanonicalActiveMaterialRows();
            if (rows.Count == 0) return true;
            var id = GetCell(rows[0], "Material ID", "MaterialID").Trim();
            if (string.IsNullOrWhiteSpace(id)) throw new InvalidOperationException("Canonical website identity missing.");
            var activeIds = rows.Select(row => GetCell(row, "Material ID", "MaterialID").Trim()).ToArray();
            var storedBefore = JsonSerializer.Serialize(_database.LoadFlexuralSeries());
            string Flags() => JsonSerializer.Serialize(_nativeMaterialRows.Select(material => new
            {
                material.MaterialID, material.PublishPublicReports, material.PublishPublicTestDetails
            }).ToArray());
            var flagsBefore = Flags();
            var method = FlexuralSettingsService.CreateMethod(FlexuralSettingsService.CreateDefaultRows());
            var equipment = FlexuralSettingsService.CreateEquipment(method);
            var specimen = new FlexuralSpecimen
            {
                SpecimenID = "WEBSITE-SNAPSHOT-PIPELINE-S1", SpecimenNumber = 1,
                D1 = .5, F1 = 10, D2 = 1.5, F2 = 30, RefD = 5.97, RefF = 95,
                MaxD = 11, MaxF = 104, StopD = 20, StopF = 85, PeakConfirmed = true,
                PositionAcceptance = FlexuralPositionAcceptanceService.CreateNew()
            };
            foreach (var field in new[] { "D1", "F1", "D2", "F2", "RefD", "RefF", "MaxD", "MaxF", "StopD", "StopF" })
                FlexuralPositionAcceptanceService.ApplyCommittedEdit(specimen, method, field, equipment);
            FlexuralObservationService.ApplyCommittedReadings(specimen, equipment, method);
            var source = new FlexuralTestSeries
            {
                SeriesID = "WEBSITE-SNAPSHOT-PIPELINE", MaterialID = id, Method = method, Equipment = equipment,
                Specimens = [specimen], PublicationApproved = false, IsSelectedForPublication = false,
                Notes = "PRIVATE-SNAPSHOT-PIPELINE-NOTE", Operator = "PRIVATE-SNAPSHOT-PIPELINE-OPERATOR"
            };
            var syntheticBefore = JsonSerializer.Serialize(source);
            var snapshot = FlexuralWebsitePublicationSnapshot.Capture([source], activeIds);
            var preview = BuildWebsitePreviewHtml(rows, rows, DateTime.UnixEpoch, null, isProduction: false,
                flexuralSnapshot: snapshot, publicFlexuralOutput: false);
            if (preview.Contains("id=\"flexuralLocalPreviewBanner\"", StringComparison.Ordinal))
                throw new InvalidOperationException("Native Preview must match the public presentation without a warning banner.");
            RequireProjection(preview, id, approved: false);
            var rejected = false;
            try
            {
                _ = BuildWebsitePreviewHtml(rows, rows, DateTime.UnixEpoch, null, isProduction: true,
                    flexuralSnapshot: snapshot, publicFlexuralOutput: true);
            }
            catch (InvalidOperationException) { rejected = true; }
            if (!rejected) throw new InvalidOperationException("Native public render accepted an unapproved snapshot.");
            snapshot.ApproveForPublicOutput();
            var production = BuildWebsitePreviewHtml(rows, rows, DateTime.UnixEpoch, null, isProduction: true,
                flexuralSnapshot: snapshot, publicFlexuralOutput: true);
            if (production.Contains("id=\"flexuralLocalPreviewBanner\"", StringComparison.Ordinal))
                throw new InvalidOperationException("Approved public snapshot was still rendered as a local draft.");
            RequireProjection(production, id, approved: true);
            if (preview.Contains("PRIVATE-SNAPSHOT-PIPELINE", StringComparison.Ordinal) ||
                production.Contains("PRIVATE-SNAPSHOT-PIPELINE", StringComparison.Ordinal))
                throw new InvalidOperationException("Private source metadata leaked into the native website pipeline.");
            if (syntheticBefore != JsonSerializer.Serialize(source) || storedBefore != JsonSerializer.Serialize(_database.LoadFlexuralSeries()) ||
                flagsBefore != Flags())
                throw new InvalidOperationException("Snapshot rendering mutated measurements or publication preferences.");
            return true;
        }
        catch (Exception ex)
        {
            _flexuralPublicationPipelineFailure = ex.Message;
            return false;
        }
    }

    private static void RequireProjection(string html, string materialId, bool approved)
    {
        var match = Regex.Match(html, @"\bconst\s+DATA\s*=");
        if (!match.Success) throw new InvalidOperationException("Native website DATA missing.");
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(html[(match.Index + match.Length)..].TrimStart()));
        using var document = JsonDocument.ParseValue(ref reader);
        var row = document.RootElement.GetProperty("tensile").EnumerateArray()
            .Single(item => item.GetProperty("materialId").GetString() == materialId);
        var flexural = row.GetProperty("flexural");
        if (!flexural.GetProperty("hasNumericResults").GetBoolean() ||
            flexural.GetProperty("publicationApproved").GetBoolean() != approved ||
            flexural.GetProperty("localPreview").GetBoolean() == approved ||
            flexural.GetProperty("estimatedFlexuralModulusMPa").GetProperty("validSpecimenCount").GetInt32() != 1)
            throw new InvalidOperationException("Native snapshot result/provenance differs from the approved generation scope.");
        var behavior = flexural.GetProperty("behavior");
        if (!behavior.GetProperty("specimenDetailsPublished").GetBoolean() ||
            behavior.GetProperty("specimens").GetArrayLength() != 1 ||
            behavior.GetProperty("specimens")[0].GetProperty("points").GetArrayLength() != 5)
            throw new InvalidOperationException("Native snapshot pipeline omitted the explicitly reviewed numeric specimen points.");
    }
}
