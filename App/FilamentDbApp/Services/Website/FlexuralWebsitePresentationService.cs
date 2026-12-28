using System.IO;

namespace FilamentDbApp.Services.Website;

/// <summary>Adds public Flexural charts to the existing filtered website without recalculating engineering results.</summary>
public static class FlexuralWebsitePresentationService
{
    public const string Marker = "/* 3DP-FLEXURAL-WEBSITE-v1 */";

    public static string Apply(string html)
    {
        const string styleTag = "<style id=\"flexuralWebsiteStyle\">";
        const string render = "function renderAll(){";
        const string renderHook = render + "renderFlexuralWebsite();";
        if (!html.Contains(render, StringComparison.Ordinal) ||
            !html.Contains("</head>", StringComparison.Ordinal) ||
            !html.Contains("tensileChart", StringComparison.Ordinal))
            throw new InvalidOperationException("The website template does not support Flexural chart placement and rendering.");
        var script = Marker + "\n" + Resource("FlexuralWebsite.js") + "\n";
        var css = Resource("FlexuralWebsite.css");
        var styleStart = html.IndexOf(styleTag, StringComparison.Ordinal);
        var scriptStart = html.IndexOf(Marker, StringComparison.Ordinal);
        if (styleStart < 0 && scriptStart < 0)
            return html.Replace("</head>", styleTag + css + "</style></head>", StringComparison.Ordinal)
                .Replace(render, script + renderHook, StringComparison.Ordinal);

        // A saved export may already contain the separate integration script just before renderAll.
        // Refresh only the owned style and presentation script, keeping both render hooks intact.
        var styleEnd = styleStart < 0 ? -1 : html.IndexOf("</style>", styleStart + styleTag.Length, StringComparison.Ordinal);
        var renderStart = html.IndexOf(renderHook, StringComparison.Ordinal);
        var integrationStart = html.IndexOf(FlexuralWebsiteIntegrationService.Marker, StringComparison.Ordinal);
        var scriptEnd = integrationStart >= 0 ? integrationStart : renderStart;
        if (styleEnd < 0 || scriptStart <= styleEnd || scriptEnd <= scriptStart || renderStart < scriptEnd ||
            html.LastIndexOf(styleTag, StringComparison.Ordinal) != styleStart ||
            html.LastIndexOf(Marker, StringComparison.Ordinal) != scriptStart ||
            html.LastIndexOf(FlexuralWebsiteIntegrationService.Marker, StringComparison.Ordinal) != integrationStart)
            throw new InvalidOperationException("The owned Flexural presentation region is missing or ambiguous.");
        return html[..(styleStart + styleTag.Length)] + css + html[styleEnd..scriptStart] + script + html[scriptEnd..];
    }

    private static string Resource(string fileName)
    {
        var assembly = typeof(FlexuralWebsitePresentationService).Assembly;
        var name = assembly.GetManifestResourceNames().SingleOrDefault(n => n.EndsWith("." + fileName, StringComparison.Ordinal))
            ?? throw new InvalidOperationException("Missing Flexural website presentation resource: " + fileName);
        using var stream = assembly.GetManifestResourceStream(name)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
