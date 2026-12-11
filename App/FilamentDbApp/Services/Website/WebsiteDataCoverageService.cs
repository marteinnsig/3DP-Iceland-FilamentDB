using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;

namespace FilamentDbApp.Services.Website;

/// <summary>Reject stale embedded measurements even when the imported template already contains a portal.</summary>
public static class WebsiteDataCoverageService
{
    public static void RequireMatches(string html, string currentDataJson, string currentFlexiblePage)
    {
        var matches = Regex.Matches(html, @"\bconst\s+DATA\s*=");
        if (matches.Count != 1) throw new InvalidOperationException("Website export requires exactly one main DATA payload.");
        var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(html[(matches[0].Index + matches[0].Length)..].TrimStart()));
        using var actual = JsonDocument.ParseValue(ref reader);
        if (!JsonNode.DeepEquals(JsonNode.Parse(currentDataJson), JsonNode.Parse(actual.RootElement.GetRawText())))
            throw new InvalidOperationException("Website measurement data does not match the current export source. Regenerate the website.");
        if (WebsitePortalSectionRefreshService.RefreshFlexible(html, currentFlexiblePage) != html)
            throw new InvalidOperationException("Website Flexible data does not match the current export source. Regenerate the website.");
    }

    public static bool VerifyContract()
    {
        const string flexible = "<section id=\"portalPageFlexible\"><section>NEW-MATERIAL</section></section>" +
            "<style id=\"flexibleTestingStyles\">style</style><script id=\"flexibleTestingScript\">const rows=['NEW-MATERIAL'];</script>";
        const string data = "{\"tensile\":[{\"materialId\":\"NEW-MATERIAL\",\"flat\":0}]}";
        var html = "<script>const DATA=" + data + ";</script>" + flexible;
        RequireMatches(html, data, flexible);
        bool Rejects(string page)
        {
            try { RequireMatches(page, data, flexible); return false; }
            catch (InvalidOperationException) { return true; }
        }
        return Rejects(html.Replace("\"flat\":0", "\"flat\":null", StringComparison.Ordinal)) &&
            Rejects(html.Replace("const rows=['NEW-MATERIAL']", "const rows=[]", StringComparison.Ordinal)) &&
            Rejects(html.Replace("const DATA=", "const OLD=", StringComparison.Ordinal));
    }
}
