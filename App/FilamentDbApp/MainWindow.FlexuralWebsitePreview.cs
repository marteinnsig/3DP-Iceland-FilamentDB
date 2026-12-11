using FilamentDbApp.Services;
using FilamentDbApp.Services.Website;

namespace FilamentDbApp;

public partial class MainWindow
{
    // Offline reviewer harness only: no UI publishing action calls this route. No approval flags are changed.
    private string BuildFlexuralWebsiteReviewPreviewHtml()
    {
        if (!AutomationRuntimeProfile.IsActive || AutomationRuntimeProfile.Current?.ProductionAndFtpsBlocked != true)
            throw new InvalidOperationException("Flexural draft review requires a guarded disposable profile.");
        var rows = GetCanonicalActiveMaterialRows();
        return BuildWebsitePreviewHtml(rows, rows, DateTime.Now, null, isProduction: false, localFlexuralReview: true);
    }

    private string BuildFlexuralPublicationReviewText(FlexuralWebsitePublicationSnapshot snapshot)
    {
        var names = snapshot.MaterialIds.Select(id => _nativeMaterialRows.FirstOrDefault(row => row.MaterialID == id))
            .Where(row => row is not null).Select(row => string.IsNullOrWhiteSpace(row!.WebsiteDisplayName)
                ? string.Join(" ", new[] { row.Manufacturer, row.ProductLine, row.BaseMaterial, row.Color }.Where(value => !string.IsNullOrWhiteSpace(value)))
                : row.WebsiteDisplayName).Take(10);
        return $"Flexural: {snapshot.Count} measured material(s), {snapshot.SampleCount} recorded specimen(s).\n" + string.Join("\n", names) +
            "\nYour confirmation approves the current calculated Flexural summaries and recorded numeric specimen points for this generated website snapshot only. Development data, private notes and operators are excluded. No stored approval flags or other tests' public-detail settings are changed. New or edited readings are captured and reviewed again the next time you generate the website.";
    }
}
