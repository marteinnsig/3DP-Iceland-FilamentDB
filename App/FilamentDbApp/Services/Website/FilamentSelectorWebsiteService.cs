namespace FilamentDbApp.Services.Website;

/// <summary>Install or refresh the selector without copying any material data into the template.</summary>
public static class FilamentSelectorWebsiteService
{
    private const string Start = "<!-- 3DP-FILAMENT-SELECTOR-START -->";
    private const string End = "<!-- 3DP-FILAMENT-SELECTOR-END -->";
    private const string PortalEnd = "<!-- 3DP-NATIVE-PORTAL-END -->";
    private const string PricingTab = "<button type=\"button\" class=\"portal-tab\" data-portal-target=\"pricing\"";
    private const string Tab = "<button type=\"button\" class=\"portal-tab\" data-portal-target=\"filament-selector\" aria-controls=\"portalPageFilamentSelector\" aria-selected=\"false\">Filament Selector</button>";
    private const string Navigation = "<script id=\"nativePortalNavigationScript\">";
    private const string Route = "'filament-selector',";
    private const string Routes = "const valid=['database',";

    public static string Apply(string html)
    {
        using var stream = typeof(FilamentSelectorWebsiteService).Assembly
            .GetManifestResourceStream("FilamentDbApp.Assets.Website.FilamentSelectorPortal.html")
            ?? throw new InvalidOperationException("Missing Filament Selector presentation.");
        using var reader = new System.IO.StreamReader(stream);
        var block = Start + reader.ReadToEnd() + End;
        var start = html.IndexOf(Start, StringComparison.Ordinal);
        var end = html.IndexOf(End, StringComparison.Ordinal);
        if (start < 0 && end < 0)
        {
            html = html.Insert(UniqueIndex(html, PortalEnd), block);
        }
        else
        {
            if (UniqueIndex(html, Start) >= UniqueIndex(html, End) || end >= UniqueIndex(html, PortalEnd))
                throw new InvalidOperationException("Invalid Filament Selector boundaries.");
            html = html.Remove(start, end + End.Length - start).Insert(start, block);
        }

        if (!html.Contains(Tab, StringComparison.Ordinal))
            html = html.Insert(UniqueIndex(html, PricingTab), Tab);
        UniqueIndex(html, "data-portal-target=\"filament-selector\"");
        UniqueIndex(html, "id=\"portalPageFilamentSelector\"");

        var script = UniqueIndex(html, Navigation);
        var close = html.IndexOf("</script>", script, StringComparison.Ordinal);
        var routes = html.IndexOf(Routes, script, StringComparison.Ordinal);
        if (routes < 0 || routes >= close)
            throw new InvalidOperationException("Missing native website routes for Filament Selector.");
        var insertion = routes + Routes.Length;
        return html.AsSpan(insertion, close - insertion).Contains(Route, StringComparison.Ordinal)
            ? html : html.Insert(insertion, Route);
    }

    private static int UniqueIndex(string html, string marker)
    {
        var index = html.IndexOf(marker, StringComparison.Ordinal);
        if (index < 0 || html.IndexOf(marker, index + marker.Length, StringComparison.Ordinal) >= 0)
            throw new InvalidOperationException("Missing or duplicate Filament Selector portal element: " + marker);
        return index;
    }

    public static bool VerifyContract()
    {
        const string source = PricingTab + "></button>" + PortalEnd + Navigation + Routes + "'base-materials','pricing'];</script>";
        var result = Apply(source);
        var stale = result.Replace("id=\"filamentSelectorScript\"", "id=\"oldSelectorScript\"", StringComparison.Ordinal);
        return result.Contains(Tab + PricingTab, StringComparison.Ordinal) &&
               result.Contains(Routes + Route + "'base-materials','pricing'", StringComparison.Ordinal) &&
               result.Contains("id=\"filamentSelectorScript\"", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorManufacturer\"", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorBaseMaterial\"", StringComparison.Ordinal) &&
               result.Contains("<option value=\"\">All materials</option>", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorResults\" hidden", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorScoring\" hidden", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorEqual\" aria-pressed=\"true\"", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorCustom\" aria-pressed=\"false\"", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorWeightGuide\" hidden", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorLockTemplate\"", StringComparison.Ordinal) &&
               result.Contains("id=\"selectorLockStatus\" role=\"status\"", StringComparison.Ordinal) &&
               result.Contains("class=\"fs-lock\" aria-pressed=\"false\"", StringComparison.Ordinal) &&
               result.Contains("Combined score", StringComparison.Ordinal) &&
               Apply(result) == result && Apply(stale) == result;
    }
}
