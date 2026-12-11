namespace FilamentDbApp.Services;

public static class TorsionMethodologyVerification
{
    public static bool VerifyContract()
    {
        var engine = new DocumentationEngineService();
        var document = engine.BuildDocument(new DateTime(2026, 12, 5));
        var section = document.Sections.SingleOrDefault(item => item.Id == "torsion");
        if (section is null || !section.VisibleInWhitepaper) return false;
        var text = string.Join("\n", section.Details);
        var assembly = typeof(DocumentationEngineService).Assembly;
        using var stream = assembly.GetManifestResourceStream("FilamentDbApp.Assets.Website.MethodologyPortal.html");
        if (stream is null) return false;
        using var reader = new System.IO.StreamReader(stream);
        var html = reader.ReadToEnd();
        var alternate = engine.BuildDocument(new DateTime(2026, 12, 8), 8).Sections.Single(item => item.Id == "torsion");
        var alternateText = string.Join("\n", alternate.Details);
        return text.Contains("five Flat and five Upright", StringComparison.OrdinalIgnoreCase) &&
            text.Contains("(n - 1)", StringComparison.Ordinal) &&
            text.Contains("2 N m = 100 points", StringComparison.Ordinal) &&
            text.Contains("No measured orientation means no score", StringComparison.Ordinal) &&
            text.Contains("does not add Torsion to Overall or Consistency", StringComparison.Ordinal) &&
            text.Contains("physical protocol details are not established", StringComparison.Ordinal) &&
            text.Contains("16 * 1000 * T (N m) / (pi * d (mm)^3)", StringComparison.Ordinal) &&
            text.Contains("1.5 N m and d = 6 mm give 35.368 MPa", StringComparison.Ordinal) &&
            text.Contains("CV, sample count and confidence are unchanged", StringComparison.Ordinal) &&
            text.Contains("not a historical per-specimen geometry snapshot", StringComparison.Ordinal) &&
            text.Contains("linear-elastic circular-shaft model", StringComparison.Ordinal) &&
            text.Contains("not true local failure stress", StringComparison.Ordinal) &&
            alternateText.Contains("configured diameter frozen for this generated document is 8 mm", StringComparison.Ordinal) &&
            html.Contains("id=\"methodology-torsion\"", StringComparison.Ordinal) &&
            html.Contains("data-methodology-scroll=\"methodology-torsion\"", StringComparison.Ordinal) &&
            html.Contains("2 N·m = 100 points", StringComparison.Ordinal) &&
            html.Contains("Sample SD = sqrt", StringComparison.Ordinal) &&
            html.Contains("16 × 1000 × T (N·m)", StringComparison.Ordinal) &&
            html.Contains("1.5 N·m at 6 mm = 35.368 MPa", StringComparison.Ordinal) &&
            html.Contains("not a historical per-specimen geometry record", StringComparison.Ordinal) &&
            html.Contains("linear-elastic solid circular-shaft model", StringComparison.Ordinal) &&
            html.Contains("not true local failure stress", StringComparison.Ordinal) &&
            html.Contains(DocumentationEngineService.WhitepaperFileName, StringComparison.Ordinal);
    }
}
