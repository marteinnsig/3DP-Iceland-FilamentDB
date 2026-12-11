namespace FilamentDbApp.Services.Website;

/// <summary>Hide missing results per chart without removing materials from the public roster.</summary>
public static class MeasuredChartRowsPresentationService
{
    private const string Marker = "<!-- 3DP-MEASURED-CHART-ROWS-v71.0.4 -->";

    public static bool VerifyContract()
    {
        const string source = "function drawHorizontalMetrics(target,rows,series,limit){" +
            "function renderHorizontalBar(targetId,countId,rows,valueKey,opts={}){" +
            "const rows=aggregateGrouped(apply(rawRows)).sort" +
            "const rows=aggregateSingle(apply(rawRows)).sort rows.length,rawRows.length,";
        var result = Apply(source);
        try { Apply("unsupported template"); return false; }
        catch (InvalidOperationException) { }
        return Apply(result) == result && result.Contains("aggregateGrouped(apply(measuredRows))", StringComparison.Ordinal) &&
            result.Contains("aggregateSingle(apply(measuredRows))", StringComparison.Ordinal);
    }

    public static string Apply(string html)
    {
        if (html.Contains(Marker, StringComparison.Ordinal)) return html;
        var replacements = new (string Old, string New)[]
        {
            ("const rows=aggregateGrouped(apply(rawRows)).sort", "const measuredRows=rawRows.filter(r=>[r.upright,r.flat].some(v=>typeof v==='number'&&Number.isFinite(v)));\n const rows=aggregateGrouped(apply(measuredRows)).sort"),
            ("const rows=aggregateSingle(apply(rawRows)).sort", "const measuredRows=rawRows.filter(r=>typeof r.value==='number'&&Number.isFinite(r.value));\n const rows=aggregateSingle(apply(measuredRows)).sort"),
            ("rows.length,rawRows.length,", "rows.length,measuredRows.length,"),
            ("function drawHorizontalMetrics(target,rows,series,limit){", "function drawHorizontalMetrics(target,rows,series,limit){\n rows=rows.filter(r=>series.some(s=>typeof r[s.key]==='number'&&Number.isFinite(r[s.key])));"),
            ("function renderHorizontalBar(targetId,countId,rows,valueKey,opts={}){", "function renderHorizontalBar(targetId,countId,rows,valueKey,opts={}){\n rows=rows.filter(r=>typeof r[valueKey]==='number'&&Number.isFinite(r[valueKey]));"),
        };
        foreach (var (oldValue, newValue) in replacements)
        {
            if (!html.Contains(oldValue, StringComparison.Ordinal))
                throw new InvalidOperationException("The website template lacks the measured-chart boundary: " + oldValue);
            html = html.Replace(oldValue, newValue, StringComparison.Ordinal);
        }
        return Marker + "\n" + html;
    }
}
