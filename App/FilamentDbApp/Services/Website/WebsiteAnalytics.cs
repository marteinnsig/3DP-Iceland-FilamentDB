using System.Text.RegularExpressions;

namespace FilamentDbApp.Services.Website;

/// <summary>Only the main Production document owns the site's Google Tag Manager container.</summary>
internal static class WebsiteAnalytics
{
    private const string Host = "www.googletagmanager.com";
    private const string Container = "GTM-MPB9GPRV";
    private static readonly string Snippet = "\n" + """
        <script async src="https://www.googletagmanager.com/gtm.js?id=GTM-MPB9GPRV"></script>
        <script>
          window.dataLayer = window.dataLayer || [];
          function gtag(){dataLayer.push(arguments);}
          gtag('js', new Date());
        </script>
        """.ReplaceLineEndings("\n");

    internal static bool HasTag(string html) =>
        html.Contains(Host, StringComparison.OrdinalIgnoreCase) || html.Contains(Container, StringComparison.OrdinalIgnoreCase);

    // Remove the exact previous export before template transforms can modify its script bodies.
    internal static string CleanTemplate(string html)
    {
        if (!HasTag(html)) return html;
        var clean = html.Replace(Snippet, "", StringComparison.Ordinal)
            .Replace(Snippet.ReplaceLineEndings("\r\n"), "", StringComparison.Ordinal);
        if (HasTag(clean))
            throw new InvalidOperationException("The website template contains an unrecognized Google Tag Manager installation. Review the template before exporting.");
        return clean;
    }

    internal static string ForProduction(string html)
    {
        if (HasTag(html)) throw new InvalidOperationException("Duplicate Google Tag Manager installation.");
        var head = Regex.Match(html, @"<head\b[^>]*>(?:\s*<meta\s+charset\s*=[^>]+>)?", RegexOptions.IgnoreCase);
        if (!head.Success) throw new InvalidOperationException("The website template needs a head element for Google Tag Manager.");
        return html.Insert(head.Index + head.Length, Snippet);
    }

    internal static bool RequiresGoogleSources(string html, string pagePath)
    {
        if (!HasTag(html)) return false;
        if (pagePath != "/index.html" || !ForProduction(CleanTemplate(html)).Equals(html, StringComparison.Ordinal))
            throw new InvalidOperationException("Only the approved Production Google Tag Manager installation is supported.");
        return true;
    }
}
