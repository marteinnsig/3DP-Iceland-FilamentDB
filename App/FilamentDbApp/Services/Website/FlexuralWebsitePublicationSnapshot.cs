using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FilamentDbApp.Models;
using FilamentDbApp.Services.Calculations;

namespace FilamentDbApp.Services.Website;

/// <summary>
/// Immutable measurements reviewed for one website generation. Approval belongs to this
/// generated snapshot, never to the owner database or unrelated public-detail settings.
/// </summary>
public sealed class FlexuralWebsitePublicationSnapshot
{
    private readonly Dictionary<string, string> _selected;
    private bool _approvedForPublicOutput;

    private FlexuralWebsitePublicationSnapshot(Dictionary<string, string> selected, string fingerprint, int sampleCount)
    {
        _selected = selected;
        Fingerprint = fingerprint;
        SampleCount = sampleCount;
        MaterialIds = Array.AsReadOnly(selected.Keys.OrderBy(id => id, StringComparer.OrdinalIgnoreCase)
            .ThenBy(id => id, StringComparer.Ordinal).ToArray());
    }

    public IReadOnlyList<string> MaterialIds { get; }
    public int Count => _selected.Count;
    public int SampleCount { get; }
    public string Fingerprint { get; }
    public bool IsApprovedForPublicOutput => _approvedForPublicOutput;

    public static FlexuralWebsitePublicationSnapshot Capture(IEnumerable<FlexuralTestSeries> source, IEnumerable<string> activeIds)
    {
        var ids = ActiveIds(activeIds);
        var rows = CanonicalRows(source, ids);
        var selected = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var sampleCount = 0;
        // Select first, then check numeric eligibility: an empty new record must not
        // resurrect an older approved result or a historical test orientation.
        foreach (var latest in rows.Where(row => !row.IsDevelopment)
                     .GroupBy(row => row.MaterialID.Trim(), StringComparer.OrdinalIgnoreCase)
                     .Select(group => group.OrderByDescending(row => row.CreatedUtc, StringComparer.Ordinal)
                         .ThenByDescending(row => row.SeriesID, StringComparer.Ordinal).First()))
        {
            if (!FlexuralStatisticsService.HasResults(FlexuralStatisticsService.Summarize(latest))) continue;
            selected.Add(latest.MaterialID.Trim(), JsonSerializer.Serialize(latest));
            sampleCount += latest.Specimens.Count(sample => FlexuralStatisticsService.HasResults(
                FlexuralStatisticsService.Summarize(new FlexuralTestSeries
                {
                    SeriesID = latest.SeriesID, MaterialID = latest.MaterialID,
                    Method = latest.Method, Equipment = latest.Equipment, PrintOrientation = latest.PrintOrientation,
                    SpecimenCountPlanned = 1, Specimens = [sample]
                })));
        }
        return new(selected, FingerprintOf(rows, ids), sampleCount);
    }

    /// <summary>Call only after the generation dialog explicitly approves summaries and numeric specimen points.</summary>
    public void ApproveForPublicOutput() => _approvedForPublicOutput = true;

    public IReadOnlyDictionary<string, object?>? Build(string materialId, bool publicOutput)
    {
        if (publicOutput && !_approvedForPublicOutput)
            throw new InvalidOperationException("Flexural results require explicit approval for this website generation.");
        if (!_selected.TryGetValue(materialId.Trim(), out var json)) return null;
        var series = JsonSerializer.Deserialize<FlexuralTestSeries>(json)
                     ?? throw new InvalidOperationException("Captured Flexural measurements are invalid.");
        IReadOnlyDictionary<string, object?>? projection;
        if (publicOutput)
        {
            // These flags express the user's approval of the captured generation only.
            // No source object, database record or generic public-detail opt-in is altered.
            series.PublicationApproved = true;
            series.IsSelectedForPublication = true;
            projection = FlexuralWebsiteExportService.Build(series.MaterialID, [series], publishSpecimenDetails: true);
        }
        else projection = FlexuralWebsiteExportService.BuildForLocalPreview(series.MaterialID, [series], includeSpecimenDetails: true);
        if (projection is null) return null;
        var result = new Dictionary<string, object?>(projection)
        {
            ["publicationApprovalScope"] = publicOutput ? "generatedSnapshot" : "localPreview",
            ["snapshotFingerprint"] = Fingerprint
        };
        return result;
    }

    public void RequireUnchanged(IEnumerable<FlexuralTestSeries> source, IEnumerable<string> activeIds)
    {
        var ids = ActiveIds(activeIds);
        if (!string.Equals(Fingerprint, FingerprintOf(CanonicalRows(source, ids), ids), StringComparison.Ordinal))
            throw new InvalidOperationException("Flexural measurements or the active material list changed during website generation. Generate and review the website again.");
    }

    private static string[] ActiveIds(IEnumerable<string> activeIds) => activeIds
        .Where(id => !string.IsNullOrWhiteSpace(id)).Select(id => id.Trim())
        .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(id => id, StringComparer.OrdinalIgnoreCase)
        .ThenBy(id => id, StringComparer.Ordinal).ToArray();

    private static FlexuralTestSeries[] CanonicalRows(IEnumerable<FlexuralTestSeries> source, string[] ids)
    {
        var active = ids.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var rows = source.Where(row => active.Contains(row.MaterialID.Trim())).Select(row =>
        {
            var copy = JsonSerializer.Deserialize<FlexuralTestSeries>(JsonSerializer.Serialize(row))
                       ?? throw new InvalidOperationException("Invalid Flexural snapshot source.");
            copy.Specimens = copy.Specimens.OrderBy(sample => sample.SpecimenNumber)
                .ThenBy(sample => sample.SpecimenID, StringComparer.Ordinal).ToList();
            foreach (var sample in copy.Specimens)
                sample.DevelopmentPoints = sample.DevelopmentPoints.OrderBy(point => point.PointNumber).ToList();
            return copy;
        }).OrderBy(row => row.MaterialID, StringComparer.OrdinalIgnoreCase)
            .ThenBy(row => row.MaterialID, StringComparer.Ordinal).ThenBy(row => row.SeriesID, StringComparer.Ordinal).ToArray();
        if (rows.Select(row => row.SeriesID).Distinct(StringComparer.Ordinal).Count() != rows.Length)
            throw new InvalidOperationException("Duplicate Flexural record identity in the website source.");
        return rows;
    }

    private static string FingerprintOf(FlexuralTestSeries[] rows, string[] ids) => Convert.ToHexString(
        SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { activeMaterialIds = ids, measurements = rows }))));
}
