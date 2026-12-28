namespace FilamentDbApp.Services.Website;

/// <summary>Governed additive transform over the selected SQLite template, after the existing radar/chart transforms.</summary>
public static class TorsionWebsitePresentationService
{
    public const string Marker = "/* 3DP-TORSION-PRESENTATION-v71.0.1 */";

    public static string Apply(string html)
    {
        const string script = """
function torsionChartRows(source){
 const mode=$('chartMode')?.value||'samples';
 if(mode==='samples')return source;
 const groups=new Map();source.forEach(r=>{const key=r[mode]||'(blank)';if(!groups.has(key))groups.set(key,[]);groups.get(key).push(r);});
 return [...groups.entries()].map(([label,items])=>({label:label+' average',upright:safeAvg(items.map(r=>r.upright)),flat:safeAvg(items.map(r=>r.flat)),uprightErr:null,flatErr:null}));
}
function torsionMeasurementTip(row,value,key,source){
 const mode=$('chartMode')?.value||'samples';
 const members=mode==='samples'?[row]:source.filter(r=>(r[mode]||'(blank)')+' average'===row.label);
 const number=(v,unit='')=>v==null?'N/A':fmt(v)+unit;
 const details=members.map(r=>{
   const orientations=['upright','flat'].map(orientation=>{
     const title=orientation==='upright'?'Upright':'Flat';
     const readings=r.rawDetailsPublished===true?(r[orientation+'Readings']||[null,null,null,null,null]).map((reading,i)=>`${i+1}: ${reading==null?'not measured':fmt(reading)+' N·m'}`).join('; '):'Individual readings are not approved for public detail publication.';
     return `${title} printed specimens — mean ${number(r[orientation],' N·m')}; sample SD ${number(r[orientation+'Err'],' N·m')}; CV ${number(r[orientation+'CvPercent'],'%')}; samples ${r[orientation+'Samples']??0} / 5; count-based confidence ${number(r[orientation+'Confidence'])} / 10<br>Nominal shear stress: ${number(r[orientation+'NominalShearMpa'],' MPa')}; sample SD ${number(r[orientation+'NominalShearSdMpa'],' MPa')}; assumed solid diameter ${number(r.diameterMm,' mm')} (global setting frozen at export)<br>${readings}`;
   }).join('<br><br>');
   return `${esc(r.label)}${r.materialId?' · '+esc(r.materialId):''}<br>Measured date: ${esc(r.measuredDate||'not recorded')}<br>${orientations}<br>Radar score: ${number(r.score,' / 100')} · fixed reference ${number(r.referenceMaximumNm,' N·m')} = 100 points<br>Reference policy: ${esc(r.referencePolicyVersion||'unavailable')}`;
 }).join('<br><br>');
 return `<div class="torsion-measurement-details">${esc(row.label)}<br>${key==='upright'?'Upright':'Flat'} peak torque: ${fmt(value)} N·m${mode==='samples'?'':'<br>Mean of material means. Individual material statistics below are separate; no pooled specimen SD, CV or sample count is inferred.'}<br><br>${details}<br><br>Comparative test; specimen geometry, fixture and loading conditions affect peak torque. Not standardized torsional strength or certification.</div>`;
}
function renderTorsionChart(){
 if(typeof lockedTooltipElement!=='undefined'&&lockedTooltipElement?.closest('#torsionChart'))unlockTooltip();
 const anchor=$('tensileChart')?.closest('section');if(!anchor)return;
 if(!$('torsionChart')){
   const section=document.createElement('section');section.className='card';section.id='torsionMeasurementsCard';
   section.innerHTML=`<h2>Torsion — peak torque</h2><div class="meta"><span id="torsionCount"></span><span>Five Flat and five Upright printed specimens per material; mean ± sample SD in N·m. Click a bar for saved measurement details.</span><a class="method-link" href="#methodology" data-methodology-scroll="methodology-torsion">Torsion methodology</a><a class="method-link" href="3DPIceland_Labs_Mechanical_Testing_Methodology_v1.0.pdf" target="_blank" rel="noopener noreferrer">Methodology PDF</a></div><div class="legend"><span><i class="key upright"></i>Upright</span><span><i class="key flat"></i>Flat</span></div><div class="scroll"><div id="torsionChart"></div></div>`;
   anchor.after(section);
   section.querySelector('[data-methodology-scroll]').addEventListener('click',event=>{
     event.preventDefault();event.stopImmediatePropagation();
     const tab=document.querySelector('[data-portal-target="methodology"]');
     if(tab)tab.click();else location.hash='methodology';
     requestAnimationFrame(()=>document.getElementById('methodology-torsion')?.scrollIntoView({behavior:'smooth',block:'start'}));
   });
 }
 const source=apply(DATA.torsion||[]).filter(r=>[r.upright,r.flat].some(v=>v!=null&&isFinite(v)));
 const rows=torsionChartRows(source).sort((a,b)=>sortValue(b)-sortValue(a));
 $('torsionCount').textContent=rows.length+' measured materials / groups';
 drawHorizontalMetrics('torsionChart',rows,[['upright','var(--upright)'],['flat','var(--flat)']].map(([key,color])=>({key,err:key+'Err',unit:'N·m',color,tip:(r,v)=>torsionMeasurementTip(r,v,key,source)})));
 renderTorsionShearChart(source);
}
function torsionStressTip(row,value,key,source){
 const torqueRow=($('chartMode')?.value||'samples')==='samples'
   ?source.find(r=>r.materialId===row.materialId):torsionChartRows(source).find(r=>r.label===row.label);
 return `<div class="torsion-measurement-details">Nominal shear stress: ${fmt(value)} MPa<br>τnom = 16 × 1000 × T / (π × d³); T in N·m, d in mm. Solid circular section; nominal elastic-model result, not true failure stress.<br>${torsionMeasurementTip(torqueRow||row,torqueRow?.[key],key,source)}</div>`;
}
function renderTorsionShearChart(source){
 if(typeof lockedTooltipElement!=='undefined'&&lockedTooltipElement?.closest('#torsionShearChart'))unlockTooltip();
 if(!$('torsionShearChart')){
   const anchor=$('torsionChart')?.closest('section');if(!anchor)return;
   const section=document.createElement('section');section.className='card';section.id='torsionNominalShearCard';
   section.innerHTML=`<h2>Torsion — nominal shear stress (MPa)</h2><div class="meta"><span id="torsionShearCount"></span><span>Mean ± sample SD; Flat and Upright separate. Solid circular section, τnom = 16 × 1000 × T / (π × d³). Diameter is the saved global setting at generation, shown in click details. Nominal comparison, not true failure stress.</span></div><div class="legend"><span><i class="key upright"></i>Upright</span><span><i class="key flat"></i>Flat</span></div><div class="scroll"><div id="torsionShearChart"></div></div>`;
   anchor.after(section);
 }
 const converted=source.map(r=>({...r,upright:r.uprightNominalShearMpa??null,flat:r.flatNominalShearMpa??null,uprightErr:r.uprightNominalShearSdMpa??null,flatErr:r.flatNominalShearSdMpa??null})).filter(r=>[r.upright,r.flat].some(v=>typeof v==='number'&&Number.isFinite(v)));
 const rows=torsionChartRows(converted).sort((a,b)=>sortValue(b)-sortValue(a));
 $('torsionShearCount').textContent=rows.length+' measured materials / groups';
 drawHorizontalMetrics('torsionShearChart',rows,[['upright','var(--upright)'],['flat','var(--flat)']].map(([key,color])=>({key,err:key+'Err',unit:'MPa',color,tip:(r,v)=>torsionStressTip(r,v,key,source)})));
}
""";
        // The owned script is a contiguous region in supported generated templates.
        // Refresh it rather than keeping stale logic when the app reuses an old export.
        if (html.Contains(Marker, StringComparison.Ordinal))
        {
            var start = html.IndexOf(Marker, StringComparison.Ordinal);
            var end = html.IndexOf("\nfunction renderAll(){", start, StringComparison.Ordinal);
            if (end < 0 || html.IndexOf(Marker, start + Marker.Length, StringComparison.Ordinal) >= 0)
                throw new InvalidOperationException("The owned Torsion presentation region is missing or ambiguous.");
            // Later renders insert the Flexural presentation and integration before renderAll.
            var flexural = html.IndexOf("\n" + FlexuralWebsitePresentationService.Marker, start, StringComparison.Ordinal);
            if (flexural >= 0 && flexural < end) end = flexural;
            html = html[..start] + Marker + "\n" + script + html[end..];
            return UpgradeNominalDetail(EnsureTooltipLayer(html))
                .Replace("Torsion is a radar axis and remains outside Overall.",
                    "Torsion carries 14% of the full Overall weight.", StringComparison.Ordinal)
                .Replace("Torsion contributes 14% to Overall.",
                    "Torsion carries 14% of the full Overall weight.", StringComparison.Ordinal);
        }
        var replacements = new (string Old, string New)[]
        {
            ("function renderAll(){", "function renderAll(){renderTorsionChart();"),
            ("'layerAdhesionScore'];", "'layerAdhesionScore','torsionScore'];"),
            ("izodMean:izodMap.get(label)?.value??null,", "torsionMean:ref.torsionMeanNm??null,izodMean:izodMap.get(label)?.value??null,"),
            ("||r.charpyMean!=null);", "||r.charpyMean!=null||r.torsionMean!=null);"),
            ("   thermalScore:avg(group.map(x=>x.thermalScore)),", "   thermalScore:avg(group.map(x=>x.thermalScore)),\n   torsionScore:avg(group.map(x=>x.torsionScore)),"),
            ("   ['Consistency',metricValue(row.consistencyScore)],\n   ['Layer adhesion',metricValue(row.layerAdhesionScore)]", "   ['Layer adhesion',metricValue(row.layerAdhesionScore)],\n   ['Consistency',metricValue(row.consistencyScore)],\n   ['Torsion',metricValue(row.torsionScore)]"),
            (" attachTips('performanceProfileChart');", " target.insertAdjacentHTML('beforeend',`<div class=\"value-note\"><strong>Torsion:</strong> ${selected.torsionMeanNm==null?'N/A':fmt(selected.torsionMeanNm)+' N·m · '+fmt(selected.torsionScore)+' / 100'}<br>Fixed reference: 2 N·m = 100 points, capped at 100. Mean of the available Flat/Upright means; missing orientations are omitted. Comparative peak torque, not geometry-normalized strength. Torsion carries 14% of the full Overall weight. Reference: ${esc(selected.torsionReferencePolicyVersion||'torsion-peak-torque-fixed2nm-v1')}.</div>`);\n attachTips('performanceProfileChart');")
        };
        foreach (var (oldValue, newValue) in replacements)
        {
            if (!html.Contains(oldValue, StringComparison.Ordinal))
                throw new InvalidOperationException("The active website template does not support the Torsion presentation contract: " + oldValue);
            html = html.Replace(oldValue, newValue, StringComparison.Ordinal);
        }

        html = html.Replace("</head>", "<style id=\"torsionTooltipLayer\">#tooltip:has(.torsion-measurement-details){z-index:2000;max-height:70vh;max-width:min(420px,calc(100vw - 24px));overflow-y:auto;box-sizing:border-box}.tooltip.locked:has(.torsion-measurement-details){pointer-events:auto}</style></head>", StringComparison.Ordinal);
        return UpgradeNominalDetail(html.Replace("function renderAll(){", Marker + "\n" + script + "\nfunction renderAll(){", StringComparison.Ordinal));
    }
    private static string UpgradeNominalDetail(string html) => html.Replace(
        "Comparative peak torque, not geometry-normalized strength.",
        "Peak torque remains the radar basis. Nominal shear stress: ${selected.torsionNominalShearMpa==null?'N/A':fmt(selected.torsionNominalShearMpa)+' MPa'}; solid diameter ${selected.torsionDiameterMm==null?'not recorded':fmt(selected.torsionDiameterMm)+' mm'} (saved global setting at export). Elastic-model comparison, not true failure stress.", StringComparison.Ordinal);

    private static string EnsureTooltipLayer(string html) => html.Contains("id=\"torsionTooltipLayer\"", StringComparison.Ordinal)
        ? html : html.Replace("</head>", "<style id=\"torsionTooltipLayer\">#tooltip:has(.torsion-measurement-details){z-index:2000;max-height:70vh;max-width:min(420px,calc(100vw - 24px));overflow-y:auto;box-sizing:border-box}.tooltip.locked:has(.torsion-measurement-details){pointer-events:auto}</style></head>", StringComparison.Ordinal);
}
