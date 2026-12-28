using System.Text.RegularExpressions;

namespace FilamentDbApp.Services.Website;

/// <summary>Owns the public shrinkage chart and fixed-reference radar axis, including reused templates.</summary>
public static class ShrinkageWebsitePresentationService
{
    private const string ScriptId = "shrinkagePresentation";

    public static bool VerifyContract()
    {
        const string template = "<head></head><script>" +
            "'layerAdhesionScore','torsionScore'];torsionMean:ref.torsionMeanNm??null," +
            "||r.torsionMean!=null);   torsionScore:avg(group.map(x=>x.torsionScore))," +
            "['Torsion',metricValue(row.torsionScore)]\nfunction renderAll(){" +
            " attachTips('performanceProfileChart');</script>";
        var rendered = Apply(template);
        var stale = rendered.Replace("Radar: 0 mm shortening = 100 points; 2 mm shortening (2.5%) = 0 points, clamped to 0–100.",
            "Radar: 0% = 100 points; 5% = 0 points, clamped to 0–100.", StringComparison.Ordinal);
        if (Apply(stale) != rendered || Apply(rendered) != rendered || Regex.Matches(rendered, "id=\"shrinkagePresentation\"").Count != 1)
            return false;
        try { Apply("unsupported template"); return false; }
        catch (InvalidOperationException) { }
        return rendered.Contains("['Shrinkage',metricValue(row.shrinkageScore)]", StringComparison.Ordinal) &&
            rendered.Contains("Number.isFinite(r.value)", StringComparison.Ordinal) &&
            rendered.Contains("shrinkageMean:canonicalScores.get(label)?.shrinkageMeanPercent??null,", StringComparison.Ordinal) &&
            !rendered.Contains("shrinkageMean:ref.", StringComparison.Ordinal) &&
            Apply(rendered.Replace("shrinkageMean:canonicalScores.get(label)?.shrinkageMeanPercent??null,",
                "shrinkageMean:ref.shrinkageMeanPercent??null,", StringComparison.Ordinal)) == rendered &&
            Regex.Matches(rendered, "id=\"shrinkageTooltipLayer\"").Count == 1;
    }

    public static string Apply(string html)
    {
        // Upgrade the owned note while previously generated Shrinkage templates remain supported.
        html = html.Replace("Radar: 0% = 100 points; 5% = 0 points, clamped to 0–100.",
            "Radar: 0 mm shortening = 100 points; 2 mm shortening (2.5%) = 0 points, clamped to 0–100.", StringComparison.Ordinal);
        html = html.Replace("clamped to 0–100. Outside Overall and Consistency.",
            "clamped to 0–100. Shrinkage carries 2% of the full Overall weight and does not affect Consistency.", StringComparison.Ordinal);
        html = html.Replace("Shrinkage contributes 2% to Overall and does not affect Consistency.",
            "Shrinkage carries 2% of the full Overall weight and does not affect Consistency.", StringComparison.Ordinal);
        // This separately owned script is outside the Torsion refresh region. Always replace
        // its bytes so a previously generated template cannot retain obsolete presentation.
        html = Regex.Replace(html, "<script id=\"" + ScriptId + "\">[\\s\\S]*?</script>\\s*", "");
        html = Regex.Replace(html, "<style id=\"shrinkageTooltipLayer\">[\\s\\S]*?</style>\\s*", "");
        html = html.Replace("shrinkageMean:ref.shrinkageMeanPercent??null,",
            "shrinkageMean:canonicalScores.get(label)?.shrinkageMeanPercent??null,", StringComparison.Ordinal);
        var replacements = new (string Old, string New)[]
        {
            ("'layerAdhesionScore','torsionScore'];", "'layerAdhesionScore','torsionScore','shrinkageScore','shrinkageMeanPercent'];"),
            ("torsionMean:ref.torsionMeanNm??null,", "torsionMean:ref.torsionMeanNm??null,shrinkageMean:canonicalScores.get(label)?.shrinkageMeanPercent??null,"),
            ("||r.torsionMean!=null);", "||r.torsionMean!=null||r.shrinkageMean!=null);"),
            ("   torsionScore:avg(group.map(x=>x.torsionScore)),", "   torsionScore:avg(group.map(x=>x.torsionScore)),\n   shrinkageScore:avg(group.map(x=>x.shrinkageScore)),\n   shrinkageMeanPercent:avg(group.map(x=>x.shrinkageMeanPercent)),"),
            ("['Torsion',metricValue(row.torsionScore)]", "['Torsion',metricValue(row.torsionScore)],\n   ['Shrinkage',metricValue(row.shrinkageScore)]"),
            ("function renderAll(){", "function renderAll(){renderShrinkageChart();"),
            (" attachTips('performanceProfileChart');", " target.insertAdjacentHTML('beforeend',`<div class=\"value-note\" data-shrinkage-radar-detail><strong>Shrinkage:</strong> ${selected.shrinkageMeanPercent==null?'N/A':fmt(selected.shrinkageMeanPercent)+'% · '+fmt(selected.shrinkageScore)+' / 100'}<br>80 mm model; (80 − measured length) / 80 × 100. Radar: 0 mm shortening = 100 points; 2 mm shortening (2.5%) = 0 points, clamped to 0–100. Shrinkage carries 2% of the full Overall weight and does not affect Consistency.</div>`);\n attachTips('performanceProfileChart');")
        };
        foreach (var (oldValue, newValue) in replacements)
        {
            // A reused template already renders Flexural charts before the Shrinkage chart.
            if (oldValue == "function renderAll(){" && html.Contains("renderShrinkageChart();", StringComparison.Ordinal)) continue;
            if (html.Contains(newValue, StringComparison.Ordinal)) continue;
            if (!html.Contains(oldValue, StringComparison.Ordinal))
                throw new InvalidOperationException("The website template lacks the Shrinkage presentation boundary: " + oldValue);
            html = html.Replace(oldValue, newValue, StringComparison.Ordinal);
        }
        const string script = """
<style id="shrinkageTooltipLayer">#tooltip:has(.shrinkage-measurement-details){z-index:2000;max-height:70vh;max-width:min(420px,calc(100vw - 24px));overflow-y:auto;box-sizing:border-box}.tooltip.locked:has(.shrinkage-measurement-details){pointer-events:auto}</style>
<script id="shrinkagePresentation">
function shrinkageChartRows(source){
 const mode=$('chartMode')?.value||'samples';
 if(mode==='samples')return source;
 const groups=new Map();source.forEach(r=>{const key=r[mode]||'(blank)';if(!groups.has(key))groups.set(key,[]);groups.get(key).push(r);});
 return [...groups.entries()].map(([label,items])=>({label:label+' average',value:safeAvg(items.map(r=>r.value)),standardDeviation:null}));
}
function shrinkageMeasurementTip(row,value,source){
 const mode=$('chartMode')?.value||'samples';
 const members=mode==='samples'?[row]:source.filter(r=>(r[mode]||'(blank)')+' average'===row.label);
 const number=(v,suffix='')=>v==null?'N/A':fmt(v)+suffix;
 const details=members.map(r=>`${esc(r.label)}${r.materialId?' · '+esc(r.materialId):''}<br>Mean shrinkage ${number(r.value,'%')}; sample SD ${number(r.standardDeviation,' percentage points')}; CV ${number(r.cvPercent,'%')}; n=${r.samples??0}/5; count-based confidence ${number(r.confidence)}/10<br>Radar ${number(r.score,' / 100')}`).join('<br><br>');
 return `<div class="shrinkage-measurement-details">${esc(row.label)}<br>Linear shrinkage ${fmt(value)}%${mode==='samples'?'':'<br>Mean of material means; separate constituent statistics below, without pooled specimen SD or CV.'}<br><br>${details}<br><br>80 mm model; (80 − measured length) / 80 × 100. CV is unavailable when mean shrinkage is zero. Radar uses 0 mm shortening = 100 and 2 mm shortening (2.5%) = 0, clamped to 0–100.</div>`;
}
function renderShrinkageChart(){
 if(typeof lockedTooltipElement!=='undefined'&&lockedTooltipElement?.closest('#shrinkageChart'))unlockTooltip();
 const anchor=$('tensileChart')?.closest('section');if(!anchor)return;
 if(!$('shrinkageChart')){
   const section=document.createElement('section');section.className='card';section.id='shrinkageMeasurementsCard';
   section.innerHTML=`<h2>Shrinkage — linear print contraction</h2><div class="meta"><span id="shrinkageCount"></span><span>80 mm model; five printed samples per material. Mean ± sample SD in percentage points. Lower shrinkage is better. Click a bar for statistics.</span></div><div class="scroll"><div id="shrinkageChart"></div></div>`;
   anchor.after(section);
 }
 const source=apply(DATA.shrinkage||[]).filter(r=>typeof r.value==='number'&&Number.isFinite(r.value));
 const rows=shrinkageChartRows(source).sort((a,b)=>a.value-b.value);
 $('shrinkageCount').textContent=source.length+' measured materials'+(($('chartMode')?.value||'samples')==='samples'?'':' / '+rows.length+' groups');
 drawHorizontalMetrics('shrinkageChart',rows,[{key:'value',err:'standardDeviation',unit:'%',color:'var(--single)',tip:(r,v)=>shrinkageMeasurementTip(r,v,source)}]);
}
</script>
""";
        if (!html.Contains("</head>", StringComparison.Ordinal))
            throw new InvalidOperationException("The website template lacks the Shrinkage script boundary.");
        return html.Replace("</head>", script + "\n</head>", StringComparison.Ordinal);
    }
}
