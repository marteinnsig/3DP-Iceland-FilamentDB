using System.Text;

namespace FilamentDbApp.Services;

/// <summary>Content parity for embedded portal and the whitepaper's rendered source chapter.</summary>
public static class FlexuralPostPeakMethodologyVerification
{
    public static bool Verify() => Failures().Count == 0;

    public static IReadOnlyList<string> Failures()
    {
        var failures = new List<string>();
        var engine = new DocumentationEngineService();
        var document = engine.BuildDocument(new DateTime(2026, 12, 7));
        var chapter = document.Sections.SingleOrDefault(section => section.Id == "flexural-extended");
        if (chapter is null || !chapter.VisibleInWhitepaper)
            return ["Post-peak methodology: visible whitepaper chapter missing."];
        var text = string.Join("\n", chapter.Details);
        using var stream = typeof(FlexuralPostPeakMethodologyVerification).Assembly
            .GetManifestResourceStream("FilamentDbApp.Assets.Website.MethodologyPortal.html");
        if (stream is null) return ["Post-peak methodology: embedded portal missing."];
        using var reader = new System.IO.StreamReader(stream);
        var html = reader.ReadToEnd();
        var markers = new[] { "FixtureVersion", "ExtendedAnalysisVersion1", "provisional 20 mm", "EndpointToleranceMm 0.10 mm",
            "General Final", "last recorded loading point StopD/StopF", "paired", "post-reference increase",
            "numerator", "evaluated denominator", "indeterminate count", "valid prior Final at target",
            "non-continuous observations", "ISO-inspired", "not ISO-compliant certification",
            "regardless of the 3.5% reference strain", "no JavaScript calculation engine",
            "mean of paired readings", "up to five filaments from the main filters" };
        foreach (var marker in markers)
        {
            if (!text.Contains(marker, StringComparison.OrdinalIgnoreCase)) failures.Add("Post-peak whitepaper marker missing: " + marker);
            if (!html.Contains(marker, StringComparison.OrdinalIgnoreCase)) failures.Add("Post-peak portal marker missing: " + marker);
        }
        var pdf = engine.RenderPdf(document);
        if (pdf.Length < 1024 || Encoding.ASCII.GetString(pdf, 0, Math.Min(5, pdf.Length)) != "%PDF-")
            failures.Add("Post-peak methodology: shared whitepaper document did not render a PDF.");
        return failures;
    }
}
