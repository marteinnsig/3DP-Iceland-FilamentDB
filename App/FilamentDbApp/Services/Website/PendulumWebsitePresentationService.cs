using System.Text.RegularExpressions;

namespace FilamentDbApp.Services.Website;

/// <summary>Extends the governed template with direct-method scores while retaining its source data.</summary>
public static class PendulumWebsitePresentationService
{
    private const string Marker = "/* 3DP-DIRECT-PENDULUM-v70.0.1 */";

    // Older generated templates already include Torsion, Shrinkage and Flexural
    // in the same functions. Upgrade the historical axis and Overall without
    // overwriting those independent chart transforms.
    private static string RefreshGeneratedTemplate(string html)
    {
        if (html.Contains("['Legacy Impact %',metricValue(row.legacyImpactRadarPercent)]", StringComparison.Ordinal))
        {
            html = html.Replace("['Legacy Impact %',metricValue(row.legacyImpactRadarPercent)],", "", StringComparison.Ordinal)
                .Replace("${m[0]==='Legacy Impact %'?'% of legacy rig capacity':' / 100'}", " / 100", StringComparison.Ordinal)
                .Replace(" Legacy Impact % is the mean corrected Flat/Upright result divided by the matching rig capacity; visual historical reference only, not a modern score. Legacy Impact and thermal remain outside Overall.", " Thermal remains outside Overall.", StringComparison.Ordinal)
                .Replace("legacyImpactRadarPercent:canonicalScores.get(label)?.legacyImpactRadarPercent??null,", "", StringComparison.Ordinal)
                .Replace("||r.legacyImpactRadarPercent!=null", "", StringComparison.Ordinal)
                .Replace("impactScore:avg(group.map(x=>x.impactScore)),", "", StringComparison.Ordinal)
                .Replace("legacyImpactRadarPercent:avg(group.map(x=>x.legacyImpactRadarPercent)),", "", StringComparison.Ordinal)
                .Replace(",'legacyImpactRadarPercent'", "", StringComparison.Ordinal);
        }
        html = html.Replace("'consistencyScore','layerAdhesionScore'", "'consistencyScore','flexuralModulusScore','layerAdhesionScore'", StringComparison.Ordinal)
            .Replace("Izod and Charpy form one equally weighted impact family. Overall requires all five families and both methods.",
                "Izod and Charpy each carry 7% of the full weight. Either method can contribute independently.", StringComparison.Ordinal)
            .Replace("Izod and Charpy each contribute 7% to Overall. All eight score families and both impact methods are required.",
                "Izod and Charpy each carry 7% of the full weight. Either method can contribute independently.", StringComparison.Ordinal);
        // Keep the score keys installed by Torsion and Shrinkage. Refresh only the
        // calculation of group averages and coverage in earlier generated templates.
        const string canonical = "function canonicalScoreRows(){";
        const string source = "const source=apply(DATA.tensile";
        const string next = "function renderPendulumCharts(){";
        var function = html.IndexOf(canonical, StringComparison.Ordinal);
        if (function >= 0)
        {
            var start = html.IndexOf(source, function, StringComparison.Ordinal);
            var end = html.IndexOf(next, function, StringComparison.Ordinal);
            if (start < 0 || start >= end || function != html.LastIndexOf(canonical, StringComparison.Ordinal))
                throw new InvalidOperationException("The website template has an invalid Overall grouping boundary.");
            html = html[..start] + Script[Script.IndexOf(source, StringComparison.Ordinal)..Script.IndexOf(next, StringComparison.Ordinal)] + html[end..];
        }
        return MoveHistoryToEnd(html.Replace("$('impactChart')?.closest('section')||$('stiffnessChart')?.closest('section')",
            "$('stiffnessChart')?.closest('section')", StringComparison.Ordinal));
    }

    // The color comparison is the final database card in the base template,
    // before portal navigation splits off Pricing and the other pages.
    private static string MoveHistoryToEnd(string html)
    {
        const string endTag = "</section>";
        var chart = html.IndexOf("id=\"impactChart\"", StringComparison.Ordinal);
        var colors = html.IndexOf("id=\"colorCompareChart\"", StringComparison.Ordinal);
        if (chart < 0 || colors < 0)
            throw new InvalidOperationException("Missing historical impact or color comparison chart.");
        if (chart > colors) return html;
        var start = html.LastIndexOf("<section ", chart, StringComparison.Ordinal);
        var end = html.IndexOf(endTag, chart, StringComparison.Ordinal);
        var destination = html.IndexOf(endTag, colors, StringComparison.Ordinal);
        if (start < 0 || end < 0 || end >= colors || destination < 0)
            throw new InvalidOperationException("Invalid historical impact or color comparison card boundary.");
        end += endTag.Length;
        destination += endTag.Length;
        return $"{html.AsSpan(0, start)}{html.AsSpan(end, destination - end)}\n{html.AsSpan(start, end - start)}{html.AsSpan(destination)}";
    }

    public static string Apply(string html)
    {
        // Both the original template and saved exports can describe superseded formulas.
        const string requirement = "Overall uses the available scores and their measured weight";
        const string weights = "Full weights are 14% each for tensile, stiffness, consistency, layer adhesion, torsion and flexural modulus, 7% each for Izod and Charpy, and 2% for shrinkage. The weighted sum is divided by the measured weight. Missing scores are omitted. Zero scores count. Legacy Impact is excluded.";
        html = html.Replace("Combined rating from tensile strength and impact resistance", requirement, StringComparison.Ordinal)
            .Replace("Overall requires complete scores for all five categories", requirement, StringComparison.Ordinal)
            .Replace("Overall requires all eight score families", requirement, StringComparison.Ordinal)
            .Replace("Combines Upright + Flat from tensile and impact", weights, StringComparison.Ordinal)
            .Replace("Tensile, stiffness, consistency, layer adhesion, torsion and flexural modulus each contribute 14%. Izod and Charpy each contribute 7%. Shrinkage contributes 2%. Legacy Impact is excluded.",
                weights, StringComparison.Ordinal)
            .Replace("Tensile, stiffness, consistency and layer adhesion each count for 20%. Izod and Charpy each count for 10%. Legacy Impact is excluded.",
                weights, StringComparison.Ordinal)
            // A missing score must stay out of Value Index even when MSRP is available.
            .Replace("Number(r.overallScore)>=0", "Number.isFinite(r.overallScore)&&r.overallScore>=0", StringComparison.Ordinal)
            .Replace("Based on available CV% values from tensile and impact measurements",
                "Based on available CV% values from tensile Flat/Upright, Izod and Charpy", StringComparison.Ordinal);
        // The material-type and color selectors formerly mixed raw MPa with legacy
        // kJ/m². Both selectors receive the full material record under row.tensile.
        const string mixedInputs = "const vals=[row.tensile?.upright,row.tensile?.flat,row.impact?.upright,row.impact?.flat].filter(v=>v!=null&&isFinite(v));";
        if (html.Contains(mixedInputs, StringComparison.Ordinal))
        {
            const string mixedMean = "return vals.length?vals.reduce((a,b)=>a+b,0)/vals.length:null;";
            const string score = "return row.tensile?.isOverallComparable===true&&Number.isFinite(row.tensile.overallScore)?row.tensile.overallScore:null;";
            html = Regex.Replace(html, Regex.Escape(mixedInputs) + @"\s*" + Regex.Escape(mixedMean), score);
            if (html.Contains(mixedInputs, StringComparison.Ordinal))
                throw new InvalidOperationException("The website template uses an unsupported comparison score.");
        }
        html = html.Replace("if(metric==='overall')return 'mixed score';", "if(metric==='overall')return '/ 100';", StringComparison.Ordinal);
        if (html.Contains(Marker, StringComparison.Ordinal)) return RefreshGeneratedTemplate(html);
        var replacements = new (string Old, string New)[]
        {
            ("...combMap.keys(),...cMap.keys()", "...combMap.keys(),...cMap.keys(),...izodMap.keys(),...charpyMap.keys()"),
            ("const ref=t||i||st||co||c||{};", "const ref=t||i||st||co||c||izodMap.get(label)||charpyMap.get(label)||{};"),
            (" const cvs=cvPartsFromRows(r.tensile,r.impact);", " const cvs=cvPartsFromRows(r.tensile,null);\n [r.izod,r.charpy].forEach(m=>{if(m?.samples>0&&m.coefficientOfVariation!=null&&isFinite(m.coefficientOfVariation)&&m.coefficientOfVariation>=0)cvs.push(m.coefficientOfVariation*100);});"),
            ("const samples=samplePartsFromRows(r.tensile,r.impact);", "const samples=samplePartsFromRows(r.tensile,null).filter(v=>v>0);\n [r.izod,r.charpy].forEach(m=>{if(m?.samples>0&&isFinite(m.samples))samples.push(m.samples);});"),
            ("apply(DATA.impact).forEach(r=>{ensure(r).impact=r;});", "apply(DATA.impact).forEach(r=>{ensure(r).impact=r;});\n apply(DATA.izod).forEach(r=>{ensure(r).izod=r;});\n apply(DATA.charpy).forEach(r=>{ensure(r).charpy=r;});"),
            (" const sRows=aggregateSingle(apply(DATA.stiffness));", " const sRows=aggregateSingle(apply(DATA.stiffness));\n const canonicalScores=new Map(canonicalScoreRows().map(r=>[r.label,r]));\n const izodMap=new Map(aggregateSingle(apply(DATA.izod)).map(r=>[r.label,r]));\n const charpyMap=new Map(aggregateSingle(apply(DATA.charpy)).map(r=>[r.label,r]));"),
            ("marketingName:ref.marketingName,", "marketingName:ref.marketingName,izodMean:izodMap.get(label)?.value??null,charpyMean:charpyMap.get(label)?.value??null,"),
            ("||r.thermalScore!=null);", "||r.thermalScore!=null||r.izodMean!=null||r.charpyMean!=null);"),
            ("   impactScore:avg(group.map(x=>x.impactScore)),", "   izodScore:avg(group.map(x=>x.izodScore)),\n   charpyScore:avg(group.map(x=>x.charpyScore)),"),
            ("   ['Impact',metricValue(row.impactScore)],", "   ['Izod',metricValue(row.izodScore)],\n   ['Charpy',metricValue(row.charpyScore)],"),
            ("function renderAll(){", "function renderAll(){renderPendulumCharts();"),
            (" attachTips('performanceProfileChart');", " target.insertAdjacentHTML('beforeend',`<div class=\"value-note\"><strong>Izod:</strong> ${selected.izodMean==null?'N/A':fmt(selected.izodMean)+' kJ/m² · '+fmt(selected.izodScore)+' / 100'}<br><strong>Charpy:</strong> ${selected.charpyMean==null?'N/A':fmt(selected.charpyMean)+' kJ/m² · '+fmt(selected.charpyScore)+' / 100'}<br>${esc(selected.scoreCoverage||'Score coverage unavailable')}<br>Policy: ${esc(selected.scorePolicyVersion||'unavailable')}. Fixed method references; unconfigured references leave scores N/A. Izod and Charpy each carry 7% of the full weight. Either method can contribute independently. Thermal remains outside Overall.</div>`);\n attachTips('performanceProfileChart');"),
            ("stiffness:avg(items.map(x=>x.stiffnessScore)),thermal:", "izod:avg(items.map(x=>x.izodScore)),charpy:avg(items.map(x=>x.charpyScore)),stiffness:avg(items.map(x=>x.stiffnessScore)),thermal:"),
            ("<th>Impact</th><th>Stiffness</th>", "<th>Impact</th><th>Izod</th><th>Charpy</th><th>Stiffness</th>"),
            ("['overall','tensile','impact','stiffness','thermal','layer','consistency']", "['overall','tensile','impact','izod','charpy','stiffness','thermal','layer','consistency']"),
            ("const metricValue=v=>(v==null||!isFinite(v))?0:", "const metricValue=v=>(v==null||!isFinite(v))?null:"),
            ("const rr=rMax*(val/100);", "if(val==null)return null; const rr=rMax*(val/100);"),
            ("const path='M '+pathPts.map(p=>p.join(' ')).join(' L ')+' Z';", "const completePath=pathPts.every(p=>p!==null);\n const path=completePath?'M '+pathPts.map(p=>p.join(' ')).join(' L ')+' Z':pathPts.map((p,i)=>{const next=pathPts[(i+1)%pathPts.length];return p&&next?'M '+p.join(' ')+' L '+next.join(' '):'';}).filter(Boolean).join(' ');"),
            ("<path d=\"${path}\" fill=\"var(--combined)\"", "<path d=\"${path}\" fill=\"${completePath?'var(--combined)':'none'}\""),
            ("const circles=metrics.map((m,i)=>{const [px,py]=point(i,m[1]);", "const circles=metrics.map((m,i)=>{if(m[1]==null)return '';const [px,py]=point(i,m[1]);"),
            ("if(metric==='stiffness')return row.stiffness?.value??null;", "if(metric==='izod')return row.izod?.value??null;\n if(metric==='charpy')return row.charpy?.value??null;\n if(metric==='stiffness')return row.stiffness?.value??null;"),
            ("if(metric.startsWith('impact'))return 'kJ/m²';", "if(metric==='izod'||metric==='charpy'||metric.startsWith('impact'))return 'kJ/m²';"),
            ("impactFlat:'Impact flat',impactUpright:'Impact upright',", "impactFlat:'Impact flat',impactUpright:'Impact upright',izod:'Izod',charpy:'Charpy',"),
            ("<option value=\"impactFlat\">Impact flat, kJ/m²</option>", "<option value=\"impactFlat\">Impact flat, kJ/m²</option><option value=\"izod\">Izod, kJ/m²</option><option value=\"charpy\">Charpy, kJ/m²</option>"),
            ("function reinforcementMetricValue(row,metric){", "function reinforcementMetricValue(row,metric){if(metric==='izod')return row.izodMean;if(metric==='charpy')return row.charpyMean;"),
            ("metric.startsWith('impact')?' kJ/m²'", "(metric==='izod'||metric==='charpy'||metric.startsWith('impact'))?' kJ/m²'"),
            ("   impactFlat:{key:'impactFlat',", "   izod:{key:'izodMean',label:'Izod',unit:' kJ/m²',shortLabel:'Izod',color:'var(--single)'},\n   charpy:{key:'charpyMean',label:'Charpy',unit:' kJ/m²',shortLabel:'Charpy',color:'var(--single)'},\n   impactFlat:{key:'impactFlat',")
        };
        foreach (var (oldValue, newValue) in replacements)
        {
            if (!html.Contains(oldValue, StringComparison.Ordinal))
                throw new InvalidOperationException("The active website template does not support the direct Izod / Charpy presentation contract: " + oldValue);
            html = html.Replace(oldValue, newValue, StringComparison.Ordinal);
        }

        // Scores come from the canonical profile, never a new browser-side cohort calibration.
        const string normalization = " const maxT=Math.max(1,...base.map(r=>r.tensileMean||0)),maxI=Math.max(1,...base.map(r=>r.impactMean||0)),maxS=Math.max(1,...base.map(r=>r.stiffness||0)),maxL=Math.max(1,...base.map(r=>Math.min(r.layerAdhesion||0,100)));";
        const string scoreReturn = " return base.map(r=>({...r,tensileScore:scaleScore(r.tensileMean,maxT),impactScore:scaleScore(r.impactMean,maxI),stiffnessScore:scaleScore(r.stiffness,maxS),layerAdhesionScore:scaleScore(Math.min(r.layerAdhesion||0,100),maxL)}));";
        if (!html.Contains(normalization, StringComparison.Ordinal) || !html.Contains(scoreReturn, StringComparison.Ordinal))
            throw new InvalidOperationException("The website template lacks the canonical score projection boundary.");
        html = html.Replace(normalization, string.Empty, StringComparison.Ordinal)
            .Replace(scoreReturn, " return base.map(r=>({...r,...canonicalScores.get(r.label)}));", StringComparison.Ordinal);
        const string combinedPattern = @"function combinedRows\(\)\{[\s\S]*?(?=function renderCombined\()";
        if (Regex.Matches(html, combinedPattern).Count != 1)
            throw new InvalidOperationException("The website template lacks the canonical Overall chart boundary.");
        html = Regex.Replace(html, combinedPattern,
            "function combinedRows(){return canonicalScoreRows().filter(r=>r.isOverallComparable&&r.overall!=null).map(r=>({...r,value:r.overall})).sort((a,b)=>b.value-a.value);}\n");
        html = html.Replace("<h2>Impact resistance</h2>", "<h2>Legacy Impact — historical comparison</h2>", StringComparison.Ordinal);

        html = html.Replace("</head>", "<style>.tooltip:has(.pendulum-measurement-details){max-height:70vh;overflow-y:auto;box-sizing:border-box}.tooltip.locked:has(.pendulum-measurement-details){pointer-events:auto}</style></head>", StringComparison.Ordinal);
        return MoveHistoryToEnd(html.Replace("function renderAll(){", Marker + "\n" + Script + "\nfunction renderAll(){", StringComparison.Ordinal));
    }

    private const string Script = """
function canonicalScoreRows(){
 const scoreKeys=['tensileScore','izodScore','charpyScore','impactFamilyScore','stiffnessScore','consistencyScore','flexuralModulusScore','layerAdhesionScore'];
 const source=apply(DATA.tensile||[]).map(r=>({...r,impactScore:null,overall:r.isOverallComparable===true&&Number.isFinite(r.overallScore)?r.overallScore:null}));
 const mode=$('chartMode')?.value||'samples';
 if(mode==='samples')return source;
 const groups=new Map();source.forEach(r=>{const key=r[mode]||'(blank)';if(!groups.has(key))groups.set(key,[]);groups.get(key).push(r);});
 return [...groups.entries()].map(([label,items])=>{
   const scored=items.filter(r=>r.overall!==null);
   const result={label:label+' average',impactScore:null,sampleCount:items.length,isOverallComparable:scored.length>0,
     overall:scored.length?safeAvg(scored.map(r=>r.overall)):null,
     measuredWeightPercent:scored.length?safeAvg(scored.map(r=>r.measuredWeightPercent)):0,
     scoreCoverage:scored.length+'/'+items.length+' filaments scored. Each scored filament counts equally.',
     scorePolicyVersion:[...new Set(items.map(r=>r.scorePolicyVersion||'unavailable'))].join(', ')};
   scoreKeys.forEach(key=>{result[key]=safeAvg(items.map(r=>r[key]));});return result;
 });
}
function renderPendulumCharts(){
 if(typeof lockedTooltipElement!=='undefined'&&lockedTooltipElement?.closest('#izodChart,#charpyChart'))unlockTooltip();
 const anchor=$('stiffnessChart')?.closest('section');
 if(!anchor)return;
 ['izod','charpy'].forEach(method=>{
   const title=method==='izod'?'Izod':'Charpy',id=method+'Chart';
   if(!$(id)){
     const section=document.createElement('section');section.className='card';
     section.innerHTML=`<h2>${title} impact strength</h2><div class="meta"><span id="${method}Count"></span><span>Direct instrument kJ/m²; scores use versioned method references. Unconfigured references and missing results remain N/A.</span></div><div class="scroll"><div id="${id}"></div></div>`;
     anchor.before(section);
   }
   const source=apply(DATA[method]||[]).filter(r=>r.value!=null&&isFinite(r.value));
   const rows=aggregateSingle(source).sort((a,b)=>b.value-a.value);
   $(method+'Count').textContent=rows.length+' measured materials / groups';
   drawHorizontalMetrics(id,rows,[{key:'value',unit:'kJ/m²',color:'var(--single)',tip:(r,v)=>pendulumMeasurementTip(r,v,title,source)}]);
 });
}
function pendulumMeasurementTip(row,value,title,source){
 const mode=$('chartMode')?.value||'samples';
 const members=mode==='samples'?[row]:source.filter(r=>(r[mode]||'(blank)')+' average'===row.label);
 const heading=`${esc(row.label)}<br>${title}: ${fmt(value)} kJ/m²`;
 const details=members.map(r=>{
   const evidence=r.measurementEvidence||'Saved measurement details unavailable. Comparative measurements; standard conformity unverified.';
   return `${esc(r.label)}${r.materialId?' · '+esc(r.materialId):''}<br>${esc(evidence).replace(/\r?\n/g,'<br>')}`;
 }).join('<br><br>');
 return `<div class="pendulum-measurement-details">${heading}${mode==='samples'?'':'<br>Mean of material means; constituent results below are separate, not pooled specimen statistics.'}<br><br>${details}</div>`;
}
""";
}
