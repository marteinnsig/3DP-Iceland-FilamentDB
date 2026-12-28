namespace FilamentDbApp.Services.Website;

/// <summary>Additive integration of approved Flexural results into existing website comparisons.</summary>
public static class FlexuralWebsiteIntegrationService
{
    public const string Marker = "/* 3DP-FLEXURAL-INTEGRATION-v1 */";

    public static string Apply(string html)
    {
        const string renderAnchor = "function renderAll(){renderFlexuralWebsite();";
        const string radarAnchor = " const w=560,h=580,cx=280,cy=315";
        var start = html.IndexOf(Marker, StringComparison.Ordinal);
        if (start >= 0)
        {
            // Older exports calculated the radar score in the browser and described
            // the five-family Overall. Refresh this block without duplicating hooks.
            var end = html.IndexOf(renderAnchor, start, StringComparison.Ordinal);
            if (end < 0 || html.LastIndexOf(Marker, StringComparison.Ordinal) != start ||
                !html.AsSpan(end + renderAnchor.Length).StartsWith("renderFlexuralIntegrations();", StringComparison.Ordinal))
                throw new InvalidOperationException("The Flexural integration boundary is missing or ambiguous.");
            return html[..start] + Marker + "\n" + Script + "\n" + html[end..];
        }
        if (!html.Contains(renderAnchor, StringComparison.Ordinal) || !html.Contains(radarAnchor, StringComparison.Ordinal))
            throw new InvalidOperationException("The active website template does not support the Flexural comparison integration contract.");
        html = html.Replace(radarAnchor,
            " metrics.push(['Flexural modulus',metricValue(flexuralIntegrationProfileSelectionUnique()?row.flexuralModulusScore:null)]);\n" + radarAnchor,
            StringComparison.Ordinal);
        html = html.Replace("<div class=\"value-ranking-row\">", "<div class=\"value-ranking-row\" data-flexural-key=\"${esc(r.materialId||r.label)}\">", StringComparison.Ordinal);
        return html.Replace(renderAnchor, Marker + "\n" + Script + "\n" + renderAnchor + "renderFlexuralIntegrations();", StringComparison.Ordinal);
    }

    private const string Script = """
// Only display existing application-derived engineering values. No specimen calculations here.
const flexuralIntegrationMetrics={
 flexuralModulus:{key:'estimatedFlexuralModulusMPa',label:'Estimated Flexural Modulus',unit:'MPa'},
 flexuralStress35:{key:'stressAtApprox35PercentMPa',label:'Stress @3.5%',unit:'MPa'},
 flexuralStrength:{key:'flexuralStrengthMPa',label:'Flexural Strength',unit:'MPa'},
 flexuralMaximumStress:{key:'maximumMeasuredFlexuralStressMPa',label:'Maximum Stress',unit:'MPa'},
 flexuralExtendedPeak:{key:'extendedFlexuralPeakStressMPa',label:'Extended Peak Stress',unit:'MPa'},
 flexuralBreakStrain:{key:'strainAtBreakPercent',label:'Strain at Break',unit:'%'},
 flexuralBreakStress:{key:'stressAtBreakMPa',label:'Break Stress',unit:'MPa'},
 flexuralMaxDeflection:{key:'deflectionAtMaximumForceMm',label:'Max Deflection',unit:'mm'},
 flexuralRetention:{key:'loadRetentionAtLimitPercent',label:'Load Retention at configured limit',unit:'%',endpoint:true,behavior:true},
 flexuralFinalForce:{key:'finalForceAtLimitN',label:'Final Force at configured limit',unit:'N',endpoint:true,behavior:true}
};
function flexuralIntegrationNumber(v){return typeof v==='number'&&Number.isFinite(v)?v:null;}
function flexuralIntegrationEligible(r){
 const f=r?.flexural,b=f?.behavior;
 return !!f&&f.hasNumericResults===true&&(f.localPreview===true||(b?.publicationApproved===true&&b?.development===false));
}
function flexuralIntegrationSource(filtered=true){
 const source=DATA.tensile||[];
 return (filtered?apply(source):source).filter(flexuralIntegrationEligible);
}
function flexuralIntegrationStatistic(row,id){
 const f=row?.flexural,cfg=flexuralIntegrationMetrics[id];
 if(!cfg||!flexuralIntegrationEligible(row))return null;
 return cfg.behavior?f.behavior?.statistics?.[cfg.key]??null:f[cfg.key]??null;
}
function flexuralIntegrationValue(row,id){
 const m=flexuralIntegrationStatistic(row,id);
 return Number.isInteger(m?.validSpecimenCount)&&m.validSpecimenCount>0?flexuralIntegrationNumber(m.mean):null;
}
function flexuralIntegrationEndpointRows(rows){
 const known=rows.filter(r=>r.flexural?.behavior?.fixtureMetadataKnown===true&&r.flexural.behavior.comparisonKey);
 const keys=new Set(known.map(r=>r.flexural.behavior.comparisonKey));
 return keys.size===1?known:[];
}
function flexuralIntegrationIndex(source){
 const byId=new Map(),byLabel=new Map(),ambiguous=new Set();
 const labelCounts=new Map();(DATA.tensile||[]).forEach(r=>labelCounts.set(r.label,(labelCounts.get(r.label)||0)+1));
 source.forEach(r=>{
   if(r.materialId){if(byId.has(r.materialId))ambiguous.add(r.materialId);else byId.set(r.materialId,r);}
   if(labelCounts.get(r.label)===1)byLabel.set(r.label,r);
 });
 ambiguous.forEach(id=>byId.delete(id));
 return row=>row?.materialId?byId.get(row.materialId):byLabel.get(row?.label);
}
function flexuralIntegrationProfileSelectionUnique(){
 const label=$('performanceSample')?.value;
 return (DATA.tensile||[]).filter(r=>r.label===label).length===1;
}
function flexuralIntegrationValues(raw){
 const result={materialId:raw.materialId,flexural:raw.flexural};
 Object.keys(flexuralIntegrationMetrics).forEach(id=>{result[id]=flexuralIntegrationValue(raw,id);});
 result.flexuralModulusScore=result.flexuralModulus==null?null:flexuralIntegrationNumber(raw.flexuralModulusScore);
 return result;
}
const flexuralBaseAdvancedRows=advancedRows;
advancedRows=function(){
 const rows=flexuralBaseAdvancedRows();
 if(($('chartMode')?.value||'samples')!=='samples')return rows;
 const raw=flexuralIntegrationSource(),lookup=flexuralIntegrationIndex(raw);
 const output=rows.map(r=>{const source=lookup(r);return source?{...r,...flexuralIntegrationValues(source)}:r;});
 const present=new Set(output.map(r=>r.materialId||r.label));
 raw.forEach(r=>{if(!present.has(r.materialId||r.label))output.push({...r,...flexuralIntegrationValues(r),overall:r.isOverallComparable===true?r.overallScore??null:null});});
 return output;
};
const flexuralBaseProfileAverageRow=profileAverageRow;
profileAverageRow=function(selected,samples){
 const result=flexuralBaseProfileAverageRow(selected,samples);
 const group=samples.filter(r=>r.type===selected?.type&&profileReinforcementKey(r.reinforcement)===profileReinforcementKey(selected?.reinforcement));
 const measured=group.map(r=>flexuralIntegrationNumber(r.flexuralModulusScore)).filter(v=>v!==null);
 result.flexuralModulusScore=measured.length?measured.reduce((sum,v)=>sum+v,0)/measured.length:null;
 result.flexuralModulusMaterialCount=measured.length;
 return result;
};
const flexuralBasePerformanceMetricConfig=performanceMetricConfig;
performanceMetricConfig=function(id){
 const cfg=flexuralIntegrationMetrics[id];
 return cfg?{metric:id,key:id,label:cfg.label,shortLabel:cfg.label,unit:' '+cfg.unit,color:'var(--single)'}:flexuralBasePerformanceMetricConfig(id);
};
const flexuralBasePerformancePriceRows=performancePriceRows;
performancePriceRows=function(){
 const source=flexuralIntegrationSource(),lookup=flexuralIntegrationIndex(source);
 const compatible=new Set(flexuralIntegrationEndpointRows(source).map(r=>r.materialId));
 return flexuralBasePerformancePriceRows().map(r=>{
   const raw=lookup(r);if(!raw)return r;
   const values=flexuralIntegrationValues(raw);
   if(!compatible.has(raw.materialId)){values.flexuralRetention=null;values.flexuralFinalForce=null;}
   return {...r,...values};
 });
};
function flexuralIntegrationStatText(raw,id){
 const cfg=flexuralIntegrationMetrics[id],m=flexuralIntegrationStatistic(raw,id);
 return `${cfg.label}: ${m?.mean==null?'N/A':fmt(m.mean)+' '+cfg.unit} · Samples: ${m?.validSpecimenCount??0} · sample SD ${m?.sampleStandardDeviation==null?'N/A':fmt(m.sampleStandardDeviation)+' '+cfg.unit} · CV ${m?.cvPercent==null?'N/A':fmt(m.cvPercent)+'%'}`;
}
function flexuralIntegrationConfigurationText(raw){
 const b=raw?.flexural?.behavior;
 return `Support span ${b?.supportSpanMm??raw?.flexural?.supportSpanMm??'N/A'} mm; test endpoint ${b?.configuredDisplacementLimitMm??'N/A'} mm.`;
}
function flexuralIntegrationKeyLookup(key){
 const rows=flexuralIntegrationSource(),byId=rows.filter(r=>r.materialId===key);
 if(byId.length===1)return byId[0];
 if(byId.length>1)return null;
 return flexuralIntegrationIndex(rows)({label:key})??null;
}
const flexuralBaseRenderPricePerformance=renderPricePerformance;
renderPricePerformance=function(){
 flexuralBaseRenderPricePerformance();
 const id=$('performancePriceMetric')?.value;if(!flexuralIntegrationMetrics[id])return;
 $('pricePerformanceChart')?.querySelectorAll('circle.bar[data-key]').forEach(circle=>{
   const raw=flexuralIntegrationKeyLookup(circle.dataset.key);if(!raw)return;
   circle.dataset.tip+='<br>'+esc(flexuralIntegrationStatText(raw,id))+'<br>'+esc(flexuralIntegrationConfigurationText(raw));
   circle.setAttribute('tabindex','0');circle.setAttribute('role','img');circle.setAttribute('aria-label',raw.label+'. '+flexuralIntegrationStatText(raw,id)+'. '+flexuralIntegrationConfigurationText(raw));
 });
};
const flexuralBaseRenderValueRankings=renderValueRankings;
renderValueRankings=function(){
 flexuralBaseRenderValueRankings();
 const id=$('valueMetric')?.value;if(!flexuralIntegrationMetrics[id])return;
 $('valueRankingList')?.querySelectorAll('.value-ranking-row[data-flexural-key]').forEach(element=>{
   const raw=flexuralIntegrationKeyLookup(element.dataset.flexuralKey);if(!raw)return;
   const note=document.createElement('div');note.className='value-ranking-sub';note.textContent=flexuralIntegrationStatText(raw,id)+' · '+flexuralIntegrationConfigurationText(raw);
   element.querySelector('.value-ranking-name')?.parentElement.append(note);
 });
};
function flexuralIntegrationOpen(materialId){
 if(window.FlexuralWebsite?.openMaterial)window.FlexuralWebsite.openMaterial(materialId);
}
const flexuralBaseRenderPerformanceProfile=renderPerformanceProfile;
renderPerformanceProfile=function(){
 flexuralBaseRenderPerformanceProfile();
 const target=$('performanceProfileChart');if(!target)return;
 const label=$('performanceSample')?.value;
 const raw=flexuralIntegrationProfileSelectionUnique()?flexuralIntegrationIndex(flexuralIntegrationSource(false))({label}):null;
 const box=document.createElement('div');box.className='value-note';box.id='flexuralProfileDetails';
 if(!raw){box.textContent='Flexural: N/A — no approved measurements for this material. Missing values are not zero.';target.append(box);return;}
 const heading=document.createElement('strong');heading.textContent='Flexural Measurements';box.append(heading);
 const list=document.createElement('ul');
 ['flexuralModulus','flexuralStress35','flexuralStrength','flexuralMaximumStress','flexuralExtendedPeak','flexuralBreakStrain','flexuralRetention','flexuralFinalForce'].forEach(id=>{
   const li=document.createElement('li');li.textContent=flexuralIntegrationStatText(raw,id);list.append(li);
 });box.append(list);
 const note=document.createElement('p');note.textContent='Estimated flexural modulus carries 14% of the full Overall weight. A modulus of 5,000 MPa or more earns 100 points. The radar averages available scores from matching filaments. Other flexural measurements are shown separately.';box.append(note);
 const method=document.createElement('p');method.textContent=flexuralIntegrationConfigurationText(raw)+' '+(raw.flexural.limitation||'');box.append(method);
 const button=document.createElement('button');button.type='button';button.textContent='Open Flexural details and measured points';button.addEventListener('click',()=>flexuralIntegrationOpen(raw.materialId));box.append(button);target.append(box);
};
function flexuralIntegrationAppendOptions(id){
 const select=$(id);if(!select)return;
 Object.entries(flexuralIntegrationMetrics).forEach(([key,cfg])=>{
   if(select.querySelector(`option[value="${key}"]`))return;
   const option=document.createElement('option');option.value=key;option.textContent=cfg.label+', '+cfg.unit;select.append(option);
 });
}
function flexuralEngineeringRows(){
 // Build from individual material rows, independent of the dashboard aggregate display mode.
 const advanced=flexuralIntegrationIndex(sampleAdvancedRows());
 return apply(DATA.tensile||[]).map(raw=>({...raw,...(advanced(raw)||{}),...flexuralIntegrationValues(raw),
   engineeringOverall:raw.isOverallComparable===true?flexuralIntegrationNumber(raw.overallScore):null,
   engineeringPrice:flexuralIntegrationNumber(raw.msrpUsdPerKg),engineeringTensile:advanced(raw)?.tensileFlat??null,
   engineeringIzod:flexuralIntegrationNumber(raw.izodMeanKjM2),engineeringCharpy:flexuralIntegrationNumber(raw.charpyMeanKjM2),
   engineeringThermal:flexuralIntegrationNumber(raw.thermalResultTemperatureC)}));
}
const flexuralEngineeringExisting={
 engineeringOverall:{label:'Overall combined strength rating',unit:'/100'},
 engineeringPrice:{label:'MSRP',unit:'USD/kg'},engineeringTensile:{label:'Tensile flat',unit:'MPa'},
 engineeringIzod:{label:'Izod',unit:'kJ/m²'},engineeringCharpy:{label:'Charpy',unit:'kJ/m²'},
 engineeringThermal:{label:'Fixture thermal temperature',unit:'°C'}
};
function flexuralEngineeringConfig(id){return flexuralIntegrationMetrics[id]||flexuralEngineeringExisting[id];}
function renderFlexuralEngineering(){
 const x=$('flexuralEngineeringX')?.value||'flexuralModulus',y=$('flexuralEngineeringY')?.value||'flexuralStrength';
 const xc=flexuralEngineeringConfig(x),yc=flexuralEngineeringConfig(y);if(!xc||!yc)return;
 let rows=flexuralEngineeringRows().filter(r=>flexuralIntegrationNumber(r[x])!==null&&flexuralIntegrationNumber(r[y])!==null);
 const needsConfiguration=xc.endpoint||yc.endpoint;
 if(needsConfiguration)rows=flexuralIntegrationEndpointRows(rows);
 const n=rows.length;
 $('flexuralEngineeringNote').textContent=needsConfiguration?'Only results with matching test settings are compared. If settings differ, narrow the material filters. Missing results are omitted.':'Each point is one material mean. Sample counts and available test measurements appear in the tooltips. No regression or correlation is inferred.';
 if(!n){$('flexuralEngineeringChart').textContent='No materials have both selected measurements'+(needsConfiguration?' with matching test settings. Narrow the material filters if necessary.':'.');$('flexuralEngineeringCount').textContent='0 qualifying materials';return;}
 const samples=(r,id)=>flexuralIntegrationMetrics[id]?'<br>'+esc(flexuralIntegrationStatText(r,id)):'';
 scatterChart('flexuralEngineeringChart','flexuralEngineeringCount',rows,x,y,{xLabel:xc.label+' ('+xc.unit+')',yLabel:yc.label+' ('+yc.unit+')',xSuffix:' '+xc.unit,ySuffix:' '+yc.unit,countText:n+' materials with both measurements',tipExtra:r=>samples(r,x)+samples(r,y)+'<br>'+esc(r.flexural?.limitation||'')});
 const circles=$('flexuralEngineeringChart').querySelectorAll('circle.bar');
 circles.forEach((circle,index)=>{
   const raw=rows[index],hasDetails=!!raw.flexural;
   circle.setAttribute('tabindex','0');circle.setAttribute('role',hasDetails?'button':'img');circle.setAttribute('aria-label',raw.label+'; '+xc.label+' '+fmt(raw[x])+' '+xc.unit+'; '+yc.label+' '+fmt(raw[y])+' '+yc.unit+'. '+[x,y].filter(id=>flexuralIntegrationMetrics[id]).map(id=>flexuralIntegrationStatText(raw,id)).join('. ')+(hasDetails?'. Open Flexural details.':''));
   circle.addEventListener('focus',()=>{const rect=circle.getBoundingClientRect();tip.innerHTML=circle.dataset.tip;tip.style.display='block';positionTooltip({clientX:rect.left+rect.width/2,clientY:rect.top+rect.height/2});});
   circle.addEventListener('blur',()=>{if(!lockedTooltipElement)tip.style.display='none';});
   const open=()=>{if(hasDetails){unlockTooltip();flexuralIntegrationOpen(raw.materialId);}};circle.addEventListener('click',open);circle.addEventListener('keydown',e=>{if(e.key==='Escape')unlockTooltip();if(e.key==='Enter'||e.key===' '){e.preventDefault();open();}});
 });
}
function renderFlexuralIntegrations(){
 ['performancePriceMetric','valueMetric'].forEach(flexuralIntegrationAppendOptions);
 if(!$('flexuralEngineeringCard')){
   const anchor=$('combinedCount')?.closest('section');if(!anchor)return;
   const card=document.createElement('section');card.id='flexuralEngineeringCard';card.className='card';
   card.innerHTML='<h2>Engineering Comparison</h2><p>Choose any available X and Y measurement. Click a material point to inspect its Flexural details.</p><div class="profile-controls"><div><label for="flexuralEngineeringX">X-axis</label><select id="flexuralEngineeringX"></select></div><div><label for="flexuralEngineeringY">Y-axis</label><select id="flexuralEngineeringY"></select></div></div><div class="meta" id="flexuralEngineeringCount"></div><div class="scroll"><div id="flexuralEngineeringChart"></div></div><p class="note" id="flexuralEngineeringNote"></p>';
   anchor.after(card);
   ['flexuralEngineeringX','flexuralEngineeringY'].forEach(id=>{
     Object.entries({...flexuralIntegrationMetrics,...flexuralEngineeringExisting}).forEach(([key,cfg])=>{const option=document.createElement('option');option.value=key;option.textContent=cfg.label+' ('+cfg.unit+')';$(id).append(option);});$(id).addEventListener('change',renderFlexuralEngineering);
   });$('flexuralEngineeringX').value='flexuralModulus';$('flexuralEngineeringY').value='flexuralStrength';
 }
 renderFlexuralEngineering();
}
window.FlexuralWebsiteIntegration={metrics:flexuralIntegrationMetrics,value:flexuralIntegrationValue,statistic:flexuralIntegrationStatistic,values:flexuralIntegrationValues,eligible:flexuralIntegrationEligible,endpointRows:flexuralIntegrationEndpointRows,render:renderFlexuralIntegrations};
""";
}
