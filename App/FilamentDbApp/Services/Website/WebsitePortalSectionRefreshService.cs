using System.Text.RegularExpressions;

namespace FilamentDbApp.Services.Website;

/// <summary>Refreshes owned fragments in a reused generated portal.</summary>
public static class WebsitePortalSectionRefreshService
{
    private readonly record struct Fragment(int Start, int Length);

    public static string RefreshMethodology(string html, string freshMethodology)
    {
        foreach (var id in new[] { "methodology-torsion", "methodology-flexural", "methodology-impact" })
        {
            var old = Element(html, "article", id);
            var next = Element(freshMethodology, "article", id);
            html = html.Remove(old.Start, old.Length).Insert(old.Start, freshMethodology.Substring(next.Start, next.Length));
        }
        var current = Section(html, "methodology-statistics");
        var statistics = Section(freshMethodology, "methodology-statistics");
        return html.Remove(current.Start, current.Length).Insert(current.Start,
            freshMethodology.Substring(statistics.Start, statistics.Length));
    }

    public static string RefreshManufacturer(string html, string freshManufacturerPage)
    {
        var current = Section(html, "portalPageManufacturers");
        var fresh = Section(freshManufacturerPage, "portalPageManufacturers");
        return html.Remove(current.Start, current.Length).Insert(current.Start,
            freshManufacturerPage.Substring(fresh.Start, fresh.Length));
    }

    public static string RefreshFlexible(string html, string freshFlexiblePage)
    {
        var current = FlexibleFragments(html);
        var fresh = FlexibleFragments(freshFlexiblePage);
        foreach (var index in Enumerable.Range(0, current.Length).OrderByDescending(index => current[index].Start))
        {
            var old = current[index];
            var next = fresh[index];
            html = html.Remove(old.Start, old.Length).Insert(old.Start, freshFlexiblePage.Substring(next.Start, next.Length));
        }
        return html;
    }

    private static Fragment[] FlexibleFragments(string html) =>
        [Section(html, "portalPageFlexible"), Element(html, "style", "flexibleTestingStyles"),
            Element(html, "script", "flexibleTestingScript")];

    private static bool HasId(string attributes, string id) => Regex.IsMatch(attributes,
        @"(?:^|\s)id\s*=\s*([""'])" + Regex.Escape(id) + @"\1(?=\s|/?>|$)", RegexOptions.IgnoreCase);

    private static Fragment Element(string html, string tag, string id)
    {
        var matches = Regex.Matches(html, @"<" + tag + @"\b(?<attributes>[^>]*)>[\s\S]*?</" + tag + @"\s*>",
            RegexOptions.IgnoreCase).Where(match => HasId(match.Groups["attributes"].Value, id)).ToArray();
        if (matches.Length != 1) throw new InvalidOperationException("The website requires exactly one " + tag + " with ID " + id + ".");
        return new(matches[0].Index, matches[0].Length);
    }

    private static Fragment Section(string html, string id)
    {
        // Ignore comments and raw-text elements: tag-looking text inside script/style bodies is not HTML structure.
        var tags = Regex.Matches(html,
            @"<!--[\s\S]*?-->|<script\b[^>]*>[\s\S]*?</script\s*>|<style\b[^>]*>[\s\S]*?</style\s*>|</?section\b[^>]*>",
            RegexOptions.IgnoreCase).Where(match => Regex.IsMatch(match.Value, @"^</?section\b", RegexOptions.IgnoreCase)).ToArray();
        var starts = tags.Select((tag, index) => (tag, index)).Where(item =>
            !item.tag.Value.StartsWith("</", StringComparison.Ordinal) && HasId(item.tag.Value[8..], id)).ToArray();
        if (starts.Length != 1) throw new InvalidOperationException("The website requires exactly one section with ID " + id + ".");
        var start = starts[0];
        var depth = 0;
        foreach (var tag in tags.Skip(start.index))
        {
            if (tag.Value.StartsWith("</", StringComparison.Ordinal))
            {
                if (--depth == 0) return new(start.tag.Index, tag.Index + tag.Length - start.tag.Index);
            }
            else depth++;
        }
        throw new InvalidOperationException("The website section with ID " + id + " is unbalanced.");
    }

    public static bool VerifyContract()
    {
        const string old = "<section id=\"portalPageFlexible\"><section>OLD-MATERIAL</section></section>" +
            "<style id=\"flexibleTestingStyles\">old-style</style><script id=\"flexibleTestingScript\">old-data</script>";
        const string fresh = "<section id=\"portalPageFlexible\"><section><section>NEW-MATERIAL</section></section></section>" +
            "<style id=\"flexibleTestingStyles\">new-style</style><script id=\"flexibleTestingScript\">const data=['NEW-MATERIAL'];const text='<section>'; </script>";
        const string before = "<section id=\"unrelated\"><section>KEEP</section></section><!-- keep before -->";
        const string after = "<!-- keep after --><section id=\"methodology\">KEEP METHOD</section>";
        var result = RefreshFlexible(before + old + after, fresh);
        bool Rejects(string value)
        {
            try { RefreshFlexible(value, fresh); return false; }
            catch (InvalidOperationException) { return true; }
        }
        const string manufacturer = "<section id=\"portalPageManufacturers\"><section>OLD COUNT</section></section>";
        const string currentManufacturer = "<section id=\"portalPageManufacturers\"><section>NEW COUNT</section></section>";
        var renewed = RefreshManufacturer(before + manufacturer + after, currentManufacturer);
        const string oldMethod = "<article id=\"methodology-flexural\">OLD-SAMPLES</article>" +
            "<article id=\"methodology-impact\">OLD-AXIS</article>" +
            "<section id=\"methodology-statistics\">OLD-OVERALL</section>" +
            "<article id=\"methodology-torsion\">OLD-NO-MPA</article>";
        const string newMethod = "<article id=\"methodology-flexural\">NEW-MEANS</article>" +
            "<article id=\"methodology-impact\">HISTORY</article>" +
            "<section id=\"methodology-statistics\">NEW-OVERALL</section>" +
            "<article id=\"methodology-torsion\">NEW-NOMINAL-MPA</article>";
        var method = RefreshMethodology(before + oldMethod + after, newMethod);
        return method == before + newMethod + after && RefreshMethodology(method, newMethod) == method &&
            renewed == before + currentManufacturer + after && RefreshManufacturer(renewed, currentManufacturer) == renewed &&
            result == before + fresh + after && RefreshFlexible(result, fresh) == result &&
            Rejects(before + after) && Rejects(old + old) &&
            Rejects(old.Replace("</section></section>", "</section>", StringComparison.Ordinal));
    }
}
