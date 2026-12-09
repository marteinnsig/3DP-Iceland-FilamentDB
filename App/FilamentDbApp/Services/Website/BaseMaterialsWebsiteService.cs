using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using FilamentDbApp.Models;

namespace FilamentDbApp.Services.Website;

/// <summary>Read-only public catalog allowlist; never exports local profile paths or owner notes.</summary>
public static class BaseMaterialsWebsiteService
{
    public const string Start = "<!-- 3DP-BASE-MATERIALS-START -->";
    public const string End = "<!-- 3DP-BASE-MATERIALS-END -->";
    public static string Apply(string html, IEnumerable<BaseMaterialCatalogRecord> catalog)
    {
        var block = BuildPage(catalog);
        var start = html.IndexOf(Start, StringComparison.Ordinal);
        if (start >= 0)
        {
            var end = html.IndexOf(End, start, StringComparison.Ordinal);
            if (end < 0 || html.IndexOf(Start, start + Start.Length, StringComparison.Ordinal) >= 0)
                throw new InvalidOperationException("Ambiguous Base materials page.");
            html = html.Remove(start, end + End.Length - start).Insert(start, block);
        }
        else
        {
            // The calculator has its own nested main fragment: insert at the owned portal boundary.
            var mainEnd = html.IndexOf("<!-- 3DP-NATIVE-PORTAL-END -->", StringComparison.Ordinal);
            if (mainEnd < 0) throw new InvalidOperationException("Base materials requires the native portal main element.");
            html = html.Insert(mainEnd, block);
        }
        const string nav = "<button type=\"button\" class=\"portal-tab\" data-portal-target=\"base-materials\" aria-controls=\"portalPageBaseMaterials\" aria-selected=\"false\">Base materials</button>";
        // Reposition an existing tab too, so reused generated templates follow the owner's order.
        html = Regex.Replace(html, @"<button\b[^>]*data-portal-target=[""']base-materials[""'][^>]*>[\s\S]*?</button>", string.Empty);
        var manufacturerTab = Regex.Match(html, @"<button\b[^>]*data-portal-target=[""']manufacturers[""'][^>]*>");
        if (!manufacturerTab.Success) throw new InvalidOperationException("Manufacturers navigation is required.");
        html = html.Insert(manufacturerTab.Index, nav);
        if (!html.Contains("'base-materials'", StringComparison.Ordinal))
        {
            const string routes = "const valid=['database',";
            if (!html.Contains(routes, StringComparison.Ordinal)) throw new InvalidOperationException("Native route contract changed.");
            html = html.Replace(routes, "const valid=['database','base-materials',", StringComparison.Ordinal);
        }
        return html;
    }

    public static string BuildPage(IEnumerable<BaseMaterialCatalogRecord> catalog)
    {
        static string E(string? value) => WebUtility.HtmlEncode(value ?? "");
        static string V(string? value) => string.IsNullOrWhiteSpace(value) ? "Not recorded" : E(value);
        var rows = catalog.Where(r => !string.IsNullOrWhiteSpace(r.BaseMaterial)).ToArray();
        var html = new StringBuilder(Start);
        html.Append("<section id=\"portalPageBaseMaterials\" class=\"portal-page\" data-portal-page=\"base-materials\" hidden><div class=\"bm-page\"><header class=\"bm-hero\"><p class=\"portal-eyebrow\">Material reference</p><h1>Base materials</h1><p>Explore the saved material catalog, practical care guidance and measured performance across tested filaments.</p><p>Measurements use the same public snapshot as Filament Database: each available filament result has equal weight, as in Average by material type. Range is the minimum–maximum of filament means, not individual specimens, a confidence interval or a design allowable. Each test and print orientation has its own population; missing results are excluded and measured zero is retained. Main-page filters do not restrict this reference.</p></header>");
        html.Append("<div class=\"bm-controls\"><label for=\"baseMaterialSelect\">Base material</label><select id=\"baseMaterialSelect\"><option value=\"\">All base materials</option>");
        foreach (var row in rows) html.Append("<option value=\"").Append(E(row.BaseMaterial)).Append("\">").Append(E(row.BaseMaterial)).Append("</option>");
        html.Append("</select></div><aside class=\"bm-care\"><h2>Drying &amp; storage</h2><p>Saved drying settings below are the app’s catalog guidance. Check the exact filament and spool manufacturer’s instructions before heating; blends and reinforced grades can differ. Store filament in a sealed bag or container with dry desiccant. Moisture-sensitive nylon and PC benefit especially from dry storage. Use a temperature-controlled filament dryer; a domestic oven can overshoot and deform filament or its spool.</p><p><a href=\"https://help.prusa3d.com/article/drying-filament_332086\" target=\"_blank\" rel=\"noopener noreferrer\">Prusa: drying and storage guidance</a> · Sources reviewed 9 December 2026. General guidance is separate from measured results.</p></aside><div class=\"bm-directory\">");
        foreach (var row in rows)
        {
            html.Append("<article class=\"bm-card\" data-base-material=\"").Append(E(row.BaseMaterial)).Append("\"><header><p class=\"portal-eyebrow\">").Append(V(row.Category)).Append("</p><h2>").Append(E(row.BaseMaterial)).Append("</h2>");
            var fullName = BaseMaterialReferenceContent.FullName(row.BaseMaterial);
            if (fullName.Length > 0) html.Append("<p class=\"bm-full-name\">").Append(E(fullName)).Append("</p>");
            html.Append("</header>");
            html.Append(BaseMaterialReferenceContent.Render(row.BaseMaterial));
            html.Append("<h3>Saved app guidance</h3><div class=\"bm-table-scroll\"><table><caption>Printing settings from Base materials</caption><thead><tr><th>Setting</th><th>Minimum</th><th>Recommended</th><th>Maximum</th></tr></thead><tbody>");
            void Setting(string name, string min, string recommended, string max) => html.Append("<tr><th scope=\"row\">").Append(name).Append("</th><td>").Append(V(min)).Append("</td><td>").Append(V(recommended)).Append("</td><td>").Append(V(max)).Append("</td></tr>");
            Setting("Nozzle (°C)", row.NozzleTemperatureMinC, row.NozzleTemperatureRecommendedC, row.NozzleTemperatureMaxC);
            Setting("Bed (°C)", row.BedTemperatureMinC, row.BedTemperatureRecommendedC, row.BedTemperatureMaxC);
            Setting("Print speed (mm/s)", row.PrintSpeedMinMmPerS, row.PrintSpeedRecommendedMmPerS, row.PrintSpeedMaxMmPerS);
            Setting("Cooling (%)", row.CoolingMinPercent, row.CoolingRecommendedPercent, row.CoolingMaxPercent);
            html.Append("</tbody></table></div><dl class=\"bm-facts\"><div><dt>Drying temperature (°C)</dt><dd>").Append(V(row.DryingTemperatureC)).Append("</dd></div><div><dt>Drying time (hours)</dt><dd>").Append(V(row.DryingTimeHours)).Append("</dd></div><div><dt>Cooling guidance</dt><dd>").Append(V(row.CoolingGuidance)).Append("</dd></div><div><dt>Enclosure</dt><dd>").Append(V(row.EnclosureRequirement)).Append("</dd></div></dl><h3>Measured performance</h3><div class=\"bm-measurements\"><p>Loading the public measurement summary…</p></div></article>");
        }
        if (rows.Length == 0) html.Append("<p>No base materials are saved in the catalog.</p>");
        html.Append("</div></div></section>");
        using var stream = typeof(BaseMaterialsWebsiteService).Assembly.GetManifestResourceStream("FilamentDbApp.Assets.Website.BaseMaterialsWebsite.js") ?? throw new InvalidOperationException("Missing Base materials presentation.");
        using var reader = new System.IO.StreamReader(stream);
        html.Append("<script id=\"baseMaterialsScript\">").Append(reader.ReadToEnd()).Append("</script>");
        html.Append(Styles).Append(End);
        return html.ToString();
    }

    public static bool VerifyContract()
    {
        const string source = "<html><head></head><body><main><nav><div class=\"portal-navigation-inner\"><button data-portal-target=\"manufacturers\">Manufacturers</button></div></nav><section hidden><main>calculator</main></section><!-- 3DP-NATIVE-PORTAL-END --></main><script>const valid=['database','methodology'];</script></body></html>";
        var row = new BaseMaterialCatalogRecord { BaseMaterial = "PLA<test>", Category = "Standard", DryingTemperatureC = "50", DryingTimeHours = "5", PrinterProfileReference = "PRIVATE-LOCAL-PATH", SlicerProfileReference = "PRIVATE-LOCAL-PATH" };
        var first = Apply(source, [row]);
        var refreshed = Apply(first, [new BaseMaterialCatalogRecord { BaseMaterial = "PETG", DryingTemperatureC = "65" }]);
        return Apply(first, [row]) == first && first.Contains("PLA&lt;test&gt;", StringComparison.Ordinal) &&
            first.Contains("'database','base-materials'", StringComparison.Ordinal) &&
            !first.Contains("PRIVATE-LOCAL-PATH", StringComparison.Ordinal) &&
            !refreshed.Contains("PLA&lt;test&gt;", StringComparison.Ordinal) &&
            refreshed.Contains("data-base-material=\"PETG\"", StringComparison.Ordinal) &&
            first.IndexOf("data-portal-target=\"base-materials\"", StringComparison.Ordinal) < first.IndexOf("data-portal-target=\"manufacturers\"", StringComparison.Ordinal) &&
            first.IndexOf(Start, StringComparison.Ordinal) > first.IndexOf("calculator</main></section>", StringComparison.Ordinal) &&
            Regex.Matches(refreshed, "id=\"portalPageBaseMaterials\"").Count == 1 &&
            Regex.Matches(refreshed, "data-portal-target=\"base-materials\"").Count == 1;
    }

    private const string Styles = """
<style id="baseMaterialsStyles">
.bm-page{max-width:1400px;margin:28px auto;padding:0 20px 36px;color:#e2e8f0}.bm-hero,.bm-care,.bm-card{padding:26px;border:1px solid #334155;border-radius:20px;background:#182235;margin-bottom:20px}.bm-hero{background:linear-gradient(130deg,#182235,#1e3050)}.bm-hero h1{font-size:clamp(32px,5vw,52px);margin:6px 0 16px}.bm-page p{line-height:1.7;color:#b9c7d9}.bm-page a{color:#93c5fd}.bm-controls{display:flex;align-items:center;gap:16px;margin:22px 0}.bm-controls select{font:inherit;padding:12px;border-radius:10px;background:#0f172a;color:#fff;border:1px solid #64748b;min-width:220px}.bm-page :focus-visible{outline:2px solid #60a5fa;outline-offset:3px}.bm-card>header{padding:0;margin:0;display:block;text-align:left;background:none;box-shadow:none;border:0}.bm-card h2{font-size:32px;margin:5px 0 4px}.bm-card .bm-full-name{margin:0 0 16px;color:#94a3b8;font-size:16px;overflow-wrap:anywhere}.bm-card h3{color:#93c5fd;margin:24px 0 12px}.bm-table-scroll{overflow-x:auto}.bm-page table{border-collapse:collapse;width:100%;font-size:14px}.bm-page th,.bm-page td{padding:12px;text-align:left;border-bottom:1px solid #334155;white-space:nowrap}.bm-page th{color:#c7d8ed}.bm-page caption{text-align:left;color:#94a3b8;margin:0 0 10px}.bm-facts{display:grid;grid-template-columns:repeat(2,minmax(0,1fr));gap:12px}.bm-facts>div{padding:14px;background:#0f172a;border-radius:12px}.bm-facts dt{font-size:13px;color:#94a3b8}.bm-facts dd{margin:5px 0 0;white-space:pre-wrap;overflow-wrap:anywhere}.bm-range{display:block;width:140px;height:14px;margin-top:5px}.bm-range-band{fill:#3b82f6}.bm-range-mean{stroke:#fbbf24;stroke-width:3}.bm-range-note{font-size:12px;color:#94a3b8}.bm-card[hidden]{display:none!important}.bm-empty{color:#94a3b8}@media(max-width:700px){.bm-page{padding:0 12px 24px}.bm-hero,.bm-care,.bm-card{padding:18px}.bm-facts{grid-template-columns:1fr}.bm-controls{align-items:flex-start;flex-direction:column;gap:8px}.bm-controls select{width:100%}}
</style>
""";
}
