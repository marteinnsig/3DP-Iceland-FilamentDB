using System.IO;

namespace FilamentDbApp.Services.Website;

/// <summary>Adds public Flexural charts to the existing filtered website without recalculating engineering results.</summary>
public static class FlexuralWebsitePresentationService
{
    public const string Marker = "/* 3DP-FLEXURAL-WEBSITE-v1 */";

    public static string Apply(string html)
    {
        if (html.Contains(Marker, StringComparison.Ordinal)) return html;
        if (!html.Contains("function renderAll(){", StringComparison.Ordinal) ||
            !html.Contains("</head>", StringComparison.Ordinal) ||
            !html.Contains("tensileChart", StringComparison.Ordinal))
            throw new InvalidOperationException("The website template does not support Flexural chart placement and rendering.");
        var script = Resource("FlexuralWebsite.js");
        var css = Resource("FlexuralWebsite.css");
        return html.Replace("</head>", "<style id=\"flexuralWebsiteStyle\">" + css + "</style></head>", StringComparison.Ordinal)
            .Replace("function renderAll(){", Marker + "\n" + script + "\nfunction renderAll(){renderFlexuralWebsite();", StringComparison.Ordinal);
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
