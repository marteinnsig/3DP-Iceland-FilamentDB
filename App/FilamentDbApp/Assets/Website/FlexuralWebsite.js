// Flexural presentation only. Every engineering result and statistic is exported by the app.
const FX_METRICS = {
 modulus:{label:'Estimated Flexural Modulus',unit:'MPa',path:'estimatedFlexuralModulusMPa',help:'Mean of valid two-point modulus readings. Thickness uncertainty affects this estimate cubically.'},
 stress35:{label:'Stress @ 3.5%',unit:'MPa',path:'stressAtApprox35PercentMPa',help:'Nominal stress measured within the configured reference-strain tolerance. This is separate from maximum stress.'},
 strength:{label:'Flexural Strength',unit:'MPa',path:'flexuralStrengthMPa',help:'Qualified completed maximum nominal bending stress, including maxima beyond 3.5% strain. New app entry uses the completed Max D/F pair; historical qualification is retained.'},
 extendedPeak:{label:'Extended Peak Stress',unit:'MPa',path:'extendedFlexuralPeakStressMPa',help:'Qualified completed maximum beyond the reference strain. Incomplete maxima are excluded.'},
 breakStrain:{label:'Strain at Break',unit:'%',path:'strainAtBreakPercent',help:'Nominal flexural strain at a recorded fracture position. Unbroken specimens do not contribute a fabricated break value.'},
 maximumStress:{label:'Maximum Stress',unit:'MPa',path:'maximumMeasuredFlexuralStressMPa',help:'Highest valid measured nominal bending stress. May include tests stopped before reaching a genuine peak.'},
 retention:{label:'Load Retention',unit:'%',behavior:'loadRetentionAtLimitPercent',endpoint:true,help:'App-calculated final force / maximum force for each valid paired specimen at the configured limit. Compared only within a matching known method/fixture configuration.'},
 finalForce:{label:'Final Force',unit:'N',behavior:'finalForceAtLimitN',endpoint:true,help:'Force at the configured displacement limit, not an arbitrary early stop. Compared only within a matching known configuration.'},
 survival:{label:'Survival',unit:'%',rate:'survival',endpoint:true,help:'App-calculated survivors / determinate outcomes at the configured limit. Indeterminate outcomes are shown separately.'},
 fracture:{label:'Fracture Rate',unit:'%',rate:'fracture',help:'Fractured specimens / applicable recorded outcomes. Missing or untested specimens are not treated as survivors.'},
 cv:{label:'Modulus CV',unit:'%',cv:true,help:'App-calculated sample SD / mean modulus × 100. Requires at least two valid modulus samples and a nonzero mean.'},
 reduction:{label:'Post-Peak Load Reduction',unit:'%',behavior:'postPeakLoadReductionAtLimitPercent',endpoint:true,help:'App-calculated paired post-peak load reduction at the configured endpoint. No ratio of unrelated material averages is used.'},
 postPeakDisplacement:{label:'Post-Peak Displacement',unit:'mm',behavior:'postPeakDisplacementMm',help:'App-calculated displacement between a confirmed peak and actual endpoint. Describes the recorded test endpoint.'},
 postReferenceIncrease:{label:'Post-Reference Stress Increase',unit:'%',behavior:'postReferenceStressIncreasePercent',help:'App-calculated paired stress increase after the reference position.'},
 maximumForce:{label:'Maximum Force',unit:'N',path:'maximumForceN',help:'Mean of valid maximum-force measurements, independent of genuine peak confirmation.'},
 maxDeflection:{label:'Max Deflection',unit:'mm',path:'deflectionAtMaximumForceMm',help:'Recorded displacement at maximum force. Final displacement is not substituted when maximum-force displacement is unknown.'},
 maxStrain:{label:'Max Strain',unit:'%',path:'strainAtMaximumForcePercent',help:'App-calculated nominal flexural strain at the recorded maximum-force position.'},
 breakStress:{label:'Break Stress',unit:'MPa',path:'stressAtBreakMPa',help:'Nominal flexural stress immediately before recorded fracture.'},
 breakDeflection:{label:'Break Deflection',unit:'mm',path:'deflectionAtBreakMm',help:'Recorded fracture displacement; does not require force to have been captured.'},
 endStress:{label:'End Stress',unit:'MPa',path:'endStressMPa',help:'Nominal stress at the actual recorded endpoint, which may differ from the configured endpoint. Descriptive, not a standardized fixed-limit comparison.'},
 endStrain:{label:'End Strain',unit:'%',path:'endStrainPercent',help:'Nominal flexural strain at the actual recorded endpoint.'},
 endDeflection:{label:'End Deflection',unit:'mm',path:'endDeflectionMm',help:'Actual recorded endpoint displacement, not an assumed configured limit.'},
 confirmedPeakRate:{label:'Confirmed Peak Rate',unit:'%',scalarRate:'confirmedPeakRatePercent',help:'Qualified completed maxima / applicable recorded outcomes. New Max D/F entry needs no checkbox; untouched historical qualification is retained.'},
 referenceCompletionRate:{label:'Reference Completion Rate',unit:'%',scalarRate:'referencePositionCompletionRatePercent',help:'Valid reference-position observations / applicable recorded outcomes.'},
 modulusSd:{label:'Modulus Sample SD',unit:'MPa',spread:true,help:'Actual sample standard deviation of valid modulus measurements; requires at least two valid samples.'}
};
const FX_COLORS=['#56d4c8','#f5b85a','#a69cff','#f18baa','#70b9f5'];
const fxState={selected:[],automatic:true,colors:new Map(),options:[],byId:new Map(),search:'',mode:'force',region:'full',detail:null,lastFocus:null};
function fxEsc(value){return String(value??'').replace(/[&<>"']/g,c=>({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[c]));}
function fxFinite(value){return typeof value==='number'&&Number.isFinite(value);}
function fxFmt(value){return fxFinite(value)?value.toLocaleString('en-US',{maximumFractionDigits:2}):'N/A';}
function fxApproved(row){const f=row?.flexural,b=f?.behavior;return !!f&&(f.localPreview===true||b?.localPreview===true||b?.publicationApproved===true&&b?.development===false);}
function fxMetric(row,key){
 const def=FX_METRICS[key],f=row?.flexural;if(!def||!f)return null;
 const b=f.behavior||{},source=def.path?f[def.path]:def.behavior?b.statistics?.[def.behavior]:null;
 if(source){const n=Number.isInteger(source.validSpecimenCount)&&source.validSpecimenCount>=0?source.validSpecimenCount:0;return {...def,mean:fxFinite(source.mean)&&n>0?source.mean:null,sd:n>=2&&fxFinite(source.sampleStandardDeviation)?source.sampleStandardDeviation:null,n,excluded:source.excludedSpecimenCount??0,cv:source.cvPercent??null};}
 if(def.cv){const m=f.estimatedFlexuralModulusMPa;return {...def,mean:m?.validSpecimenCount>=2&&fxFinite(m.cvPercent)?m.cvPercent:null,sd:null,n:m?.validSpecimenCount??0,excluded:m?.excludedSpecimenCount??0};}
 if(def.spread){const m=f.estimatedFlexuralModulusMPa;return {...def,mean:m?.validSpecimenCount>=2&&fxFinite(m.sampleStandardDeviation)?m.sampleStandardDeviation:null,sd:null,n:m?.validSpecimenCount??0,excluded:m?.excludedSpecimenCount??0};}
 if(def.scalarRate)return {...def,mean:fxFinite(f[def.scalarRate])?f[def.scalarRate]:null,sd:null,n:f.validOutcomeCount??0,numerator:def.scalarRate==='confirmedPeakRatePercent'?(f.confirmedPeakCount??null):(f.referenceCompletionCount??null),excluded:0};
 if(def.rate==='survival'){const s=b.survival||{};return {...def,mean:fxFinite(s.ratePercent)?s.ratePercent:null,sd:null,n:s.determinateCount??0,numerator:s.successfulCount??0,indeterminate:s.indeterminateCount??0,tested:s.testedCount??0,excluded:s.excludedCount??0};}
 if(def.rate==='fracture'){const s=b.fracture||{};return {...def,mean:fxFinite(s.ratePercent)?s.ratePercent:null,sd:null,n:s.applicableOutcomeCount??0,numerator:s.fracturedCount??0,excluded:0};}
 return {...def,mean:null,sd:null,n:0,excluded:0};
}
function fxCompatible(rows){return rows.length<=1||rows.every(r=>r.flexural?.behavior?.fixtureMetadataKnown===true&&r.flexural.behavior.comparisonKey&&r.flexural.behavior.comparisonKey===rows[0]?.flexural?.behavior?.comparisonKey);}
function fxLimitSelection(ids){return [...new Set(ids)].slice(0,5);}
const FX_ROLES={Modulus1:'Modulus 1',Modulus2:'Modulus 2',Reference:'Reference',LegacyEnd:'Legacy endpoint',Maximum:'Maximum',Final:'Final',Fracture:'Fracture'};
function fxMeanPoints(row,mode){
 const b=row.flexural?.behavior;
 if(!fxApproved(row)||row.flexural.hasNumericResults!==true||!b?.specimenDetailsPublished)return [];
 return (b.meanPoints||[]).map(p=>mode==='strain'
  ?{role:p.role,x:p.nominalStrainPercent,y:p.nominalStressMPa,n:p.nominalSpecimenCount}
  :{role:p.role,x:p.displacementMm,y:p.forceN,n:p.validSpecimenCount})
  .filter(p=>Object.hasOwn(FX_ROLES,p.role)&&fxFinite(p.x)&&fxFinite(p.y)&&Number.isInteger(p.n)&&p.n>0)
  .sort((a,b)=>a.x-b.x);
}
function fxMeanSegments(row,points,mode){
 const samples=(row.flexural.behavior.specimens||[]).map(sample=>new Set(sample.points.filter(p=>
  p.validForProfile===true&&fxFinite(mode==='strain'?p.nominalStrainPercent:p.displacementMm)&&
  fxFinite(mode==='strain'?p.nominalStressMPa:p.forceN)).map(p=>p.role)));
 const stages=new Map(points.map(p=>[p.role,p])),segments=new Map();
 // Split on missing stages before ordering by the plotted coordinate. Some
 // filaments reach their maximum before the reference position.
 const common=['Modulus1','Modulus2',stages.has('LegacyEnd')?'LegacyEnd':'Reference','Maximum'];
 for(const end of ['Final','Fracture']){
  let group=[];
  for(const role of [...common,end,null]){
   if(stages.has(role)){group.push(stages.get(role));continue;}
   group.sort((a,b)=>a.x-b.x);
   for(let i=1;i<group.length;i++){
    const a=group[i-1],b=group[i];
    if(samples.some(roles=>roles.has(a.role)&&roles.has(b.role)))segments.set(a.role+'-'+b.role,[a,b]);
   }
   group=[];
  }
 }
 return [...segments.values()];
}
function fxFilteredRows(){
 const rows=typeof DATA==='undefined'?[]:DATA.tensile||[];
 return typeof apply==='function'?apply(rows):rows;
}
function fxRows(){return fxFilteredRows().filter(fxApproved).filter(r=>r.flexural.hasNumericResults===true);}
function fxDefaultSelection(rows){
 const groups=new Map();
 for(const row of rows){
  const b=row.flexural.behavior,key=b.fixtureMetadataKnown&&b.comparisonKey||row;
  if(!groups.has(key))groups.set(key,[]);
  groups.get(key).push(fxId(row));
 }
 const largest=[...groups.values()].sort((a,b)=>b.length-a.length)[0]||[];
 return fxLimitSelection(largest);
}
function fxId(row){return String(row.materialId||row.flexural?.behavior?.materialId||row.label||'');}
function fxName(row){return row.label||'Unnamed material';}
function fxSort(a,av,b,bv){const mode=document.getElementById('flexuralSort')?.value||'high';return (mode==='name'?0:mode==='low'?av-bv:bv-av)||fxName(a).localeCompare(fxName(b));}
function fxConfiguration(row){const b=row.flexural?.behavior||{};return `${b.supportSpanMm??row.flexural?.supportSpanMm??'?'} mm span · end point ${b.configuredDisplacementLimitMm??'?'} mm`; }
function fxMetricTip(row,key){const m=fxMetric(row,key);if(!m)return '';const rate=m.numerator!=null?`<br>Outcomes: ${fxEsc(m.numerator)} / ${fxEsc(m.n)}${m.indeterminate!=null?` · indeterminate ${fxEsc(m.indeterminate)}`:''}`:'';const hasSpread=!m.rate&&!m.scalarRate&&m.cv!==true&&!m.spread;const cv=hasSpread?`<br>CV: ${m.n>=2&&fxFinite(m.cv)?fxFmt(m.cv)+'%':'N/A'}`:'';return `<strong>${fxEsc(fxName(row))}</strong><br>${fxEsc(row.manufacturer||'')} · ${fxEsc(row.type||row.baseMaterial||'')} · ${fxEsc(row.color||'')}<br>${fxEsc(m.label)}: ${fxFmt(m.mean)} ${fxEsc(m.unit)}<br>Samples: ${fxEsc(m.n)} · excluded ${fxEsc(m.excluded)}<br>Sample SD: ${!hasSpread?'Not applicable for this summary':m.sd==null?'N/A (requires 2 valid samples)':fxFmt(m.sd)+' '+fxEsc(m.unit)}${cv}${rate}<br>${fxEsc(fxConfiguration(row))}<br>${fxEsc(row.flexural?.qualityStatus||'')}<br><br>${fxEsc(m.help)}<br><br>Click or press Enter for material details and recorded points.`;}
function fxShowTip(html,node,event){const t=document.getElementById('flexuralTooltip');if(!t)return;t.innerHTML=html;t.hidden=false;const rect=node.getBoundingClientRect(),x=event?.clientX??rect.left+rect.width/2,y=event?.clientY??rect.bottom;t.style.left=Math.max(12,Math.min(x+12,innerWidth-t.offsetWidth-12))+'px';t.style.top=Math.max(12,Math.min(y+14,innerHeight-t.offsetHeight-12))+'px';}
function fxHideTip(){const t=document.getElementById('flexuralTooltip');if(t)t.hidden=true;}
function fxBindTips(host){host.querySelectorAll('[data-fx-tip]').forEach(node=>{
 node.addEventListener('pointerenter',e=>fxShowTip(node.dataset.fxTip,node,e));node.addEventListener('pointermove',e=>fxShowTip(node.dataset.fxTip,node,e));node.addEventListener('pointerleave',fxHideTip);
 node.addEventListener('focus',()=>fxShowTip(node.dataset.fxTip,node));node.addEventListener('blur',fxHideTip);
 const activate=e=>{if(node.dataset.fxMaterial){fxHideTip();fxOpenMaterial(node.dataset.fxMaterial);}else fxShowTip(node.dataset.fxTip,node,e);};
 node.addEventListener('keydown',e=>{if(e.key==='Escape')fxHideTip();else if(e.key==='Enter'||e.key===' '){e.preventDefault();activate();}});
 node.addEventListener('click',activate);
});}
function fxEmpty(text){return `<p class="fx-empty">${fxEsc(text)}</p>`;}
function fxDrawPaired(source){
 const host=document.getElementById('flexuralReferencePeakChart');if(!host)return;
 const rows=source.map(row=>({row,values:['stress35','extendedPeak'].map(key=>({key,m:fxMetric(row,key)})).filter(v=>v.m&&fxFinite(v.m.mean))})).filter(r=>r.values.length).sort((a,b)=>fxSort(a.row,Math.max(...a.values.map(v=>v.m.mean)),b.row,Math.max(...b.values.map(v=>v.m.mean))));
 if(!rows.length){host.innerHTML=fxEmpty('No valid reference or extended peak measurements.');return;}
 const showSd=document.getElementById('flexuralShowSd')?.checked!==false,width=760,left=265,right=100,top=25,bottom=40,rh=80,height=top+rows.length*rh+bottom;
 const lo=Math.min(0,...rows.flatMap(r=>r.values.map(v=>v.m.mean-(showSd?(v.m.sd??0):0)))),hi=Math.max(1,...rows.flatMap(r=>r.values.map(v=>v.m.mean+(showSd?(v.m.sd??0):0)))),x=v=>left+(v-lo)/(hi-lo)*(width-left-right),base=x(0);let svg='';
 for(let i=0;i<=4;i++){const tick=lo+(hi-lo)*i/4,xx=x(tick);svg+=`<line x1="${xx}" x2="${xx}" y1="${top}" y2="${height-bottom}" stroke="#283c51"/><text x="${xx}" y="${height-14}" fill="#a6bad1" font-size="12" text-anchor="middle">${fxFmt(tick)}</text>`;}
 rows.forEach(({row,values},i)=>{const label=fxName(row),short=label.length>32?label.slice(0,30)+'…':label;svg+=`<text x="${left-14}" y="${top+i*rh+35}" text-anchor="end" fill="#d9e9fa" font-size="13">${fxEsc(short)}</text>`;values.forEach(({key,m})=>{const y=top+i*rh+(key==='stress35'?8:38),color=key==='stress35'?'#70b9f5':'#f5b85a';svg+=`<rect class="fx-bar" role="button" tabindex="0" aria-label="${fxEsc(label+' '+m.label+' '+fxFmt(m.mean)+' MPa; Samples: '+m.n)}" aria-describedby="flexuralTooltip" data-fx-material="${fxEsc(fxId(row))}" data-fx-tip="${fxEsc(fxMetricTip(row,key))}" x="${Math.min(base,x(m.mean))}" y="${y}" width="${Math.max(3,Math.abs(x(m.mean)-base))}" height="22" rx="3" fill="${color}"/>`;if(showSd&&m.sd!=null){const a=x(m.mean-m.sd),b=x(m.mean+m.sd),ey=y+11;svg+=`<path d="M ${a} ${ey} H ${b} M ${a} ${ey-5} V ${ey+5} M ${b} ${ey-5} V ${ey+5}" stroke="#edf8ff" fill="none" pointer-events="none"/>`;}svg+=`<text x="${x(m.mean+(showSd?(m.sd??0):0))+8}" y="${y+16}" fill="#deefff" font-size="12">${fxFmt(m.mean)}</text>`;});});
 host.innerHTML=`<div class="fx-legend"><span><i style="background:#70b9f5"></i>Stress @3.5%</span><span><i style="background:#f5b85a"></i>Confirmed extended peak · MPa</span></div><svg data-flexural-paired="reference-extended" viewBox="0 0 ${width} ${height}" role="img" aria-label="Reference stress and confirmed extended peak with independent sample counts">${svg}</svg>`;fxBindTips(host);
}
function fxDrawBars(id,source,key){
 const host=document.getElementById(id);if(!host)return;const def=FX_METRICS[key];
 const rows=source.map(row=>({row,m:fxMetric(row,key)})).filter(x=>x.m&&fxFinite(x.m.mean)).sort((a,b)=>fxSort(a.row,a.m.mean,b.row,b.m.mean));
 if(!rows.length){host.innerHTML=fxEmpty('No eligible measurements for this metric in the current filters.');return;}
 const showSd=document.getElementById('flexuralShowSd')?.checked!==false;
 const width=760,left=265,right=105,rowHeight=58,top=28,bottom=44,height=Math.max(150,top+rows.length*rowHeight+bottom);
 const extremes=rows.flatMap(({m})=>[m.mean-(showSd?(m.sd??0):0),m.mean+(showSd?(m.sd??0):0)]),lo=Math.min(0,...extremes),hi=Math.max(1,...extremes);
 const x=v=>left+(v-lo)/(hi-lo)*(width-left-right),base=x(0);let body='';
 for(let i=0;i<=4;i++){const v=lo+(hi-lo)*i/4,xx=x(v);body+=`<line x1="${xx}" x2="${xx}" y1="${top}" y2="${height-bottom}" stroke="#26394f"/><text x="${xx}" y="${height-15}" fill="#a6bad1" text-anchor="middle" font-size="12">${fxFmt(v)}</text>`;}
 rows.forEach(({row,m},i)=>{const y=top+i*rowHeight+12,value=x(m.mean),label=fxName(row),short=label.length>32?label.slice(0,30)+'…':label;
 body+=`<text x="${left-14}" y="${y+14}" text-anchor="end" fill="#d9e9fa" font-size="13">${fxEsc(short)}</text>`;
 body+=`<rect class="fx-bar" tabindex="0" role="button" aria-describedby="flexuralTooltip" aria-label="${fxEsc(label+'; '+m.label+' '+fxFmt(m.mean)+' '+m.unit+'; Samples: '+m.n+'; open details')}" data-fx-material="${fxEsc(fxId(row))}" data-fx-tip="${fxEsc(fxMetricTip(row,key))}" x="${Math.min(base,value)}" y="${y}" width="${Math.max(3,Math.abs(value-base))}" height="24" rx="4" fill="#56d4c8"/>`;
 if(showSd&&m.sd!=null){const a=x(m.mean-m.sd),b=x(m.mean+m.sd),ey=y+12;body+=`<path d="M ${a} ${ey} H ${b} M ${a} ${ey-6} V ${ey+6} M ${b} ${ey-6} V ${ey+6}" stroke="#ecf9ff" fill="none" stroke-width="1.5" pointer-events="none"/>`;}
 body+=`<text x="${x(m.mean+(showSd?(m.sd??0):0))+9}" y="${y+17}" fill="#e5f3ff" font-size="13">${fxFmt(m.mean)}</text>`;
 });
 host.innerHTML=`<p class="fx-note">${rows.length} measured ${rows.length===1?'material':'materials'} · ${fxEsc(def.unit)} · independent valid sample counts</p><svg data-flexural-bars="${fxEsc(key)}" viewBox="0 0 ${width} ${height}" role="img" aria-label="${fxEsc(def.label+' material comparison')}">${body}</svg>`;fxBindTips(host);
}
function fxEnsureSection(){
 let root=document.getElementById('flexuralWebsiteSection');if(root)return root;
 const anchor=document.getElementById('torsionMeasurementsCard')||document.getElementById('tensileChart')?.closest('section');if(!anchor)return null;
 root=document.createElement('section');root.id='flexuralWebsiteSection';root.className='card';
 root.innerHTML=`<div class="fx-heading"><div><h2>Flexural Performance</h2><p>How printed materials bend, carry load and fracture.</p></div><div class="fx-controls"><label>Sort Flexural results<select id="flexuralSort"><option value="high">Highest measured value</option><option value="low">Lowest measured value</option><option value="name">Material name</option></select></label><label class="fx-check"><input type="checkbox" id="flexuralShowSd" checked> Show sample SD error bars</label></div></div><p class="fx-note">Per-material measurements; shared database filters apply. Missing results are omitted. Error bars show actual sample standard deviation with at least two samples, not instrument uncertainty or confidence intervals. Flexural charts retain individual products; group averages and orientation-specific sorting are not pooled into specimen statistics. These metrics do not alter Overall scores.</p><div class="fx-summary" id="flexuralCoverage"></div><div class="fx-grid" id="flexuralPerformance">${['modulus','stress35','strength','extendedPeak','breakStrain'].map(key=>`<article class="fx-panel"><h3>${fxEsc(FX_METRICS[key].label)}</h3><p class="fx-note">${fxEsc(FX_METRICS[key].help)}</p><div class="fx-chart" id="flexuralBar-${key}"></div></article>`).join('')}</div>
 <article class="fx-panel" id="flexuralExtendedAnalysis" style="margin-top:16px"><h2>Extended Flexural Analysis</h2><p class="fx-note">One comparison chart, with the app-calculated metric and its own valid sample count. Endpoint metrics require matching, identified method and fixture settings.</p><div class="fx-controls"><label>Metric<select id="flexuralExtendedMetric">${['retention','finalForce','survival','fracture','cv','maximumStress','reduction','postPeakDisplacement','postReferenceIncrease','maximumForce','maxDeflection','maxStrain','breakStress','breakStrain','breakDeflection','endStress','endStrain','endDeflection','confirmedPeakRate','referenceCompletionRate','modulusSd'].map(k=>`<option value="${k}">${fxEsc(FX_METRICS[k].label)}</option>`).join('')}</select></label></div><p id="flexuralExtendedNote" class="fx-note"></p><div class="fx-chart" id="flexuralExtendedChart"></div><h3>Reference stress vs confirmed extended peak</h3><p class="fx-note">Each bar keeps its own valid sample count. Paired post-reference increase is calculated by the app and reported separately; no ratio is inferred from these material averages.</p><div class="fx-chart" id="flexuralReferencePeakChart"></div></article>
 <article class="fx-panel" id="flexuralMaterialDetails" style="margin-top:16px" hidden><div class="fx-heading"><h2 id="flexuralMaterialTitle" tabindex="-1">Material details</h2><button type="button" id="flexuralCloseDetails">Close details</button></div><div id="flexuralMaterialSummary"></div></article>
 <article class="fx-panel" id="flexuralBehaviorExplorer">
  <h2>Flexural Behavior Explorer</h2>
  <p class="fx-note">Compare up to five filaments from the main filters. Each point is the average of paired readings at the same test stage. Hover, tap or focus a point for the values and sample count.</p>
  <div class="fx-controls">
   <details class="fx-picker" id="flexuralPicker">
    <summary id="flexuralPickerToggle">Filaments <span id="flexuralSelectedCount"></span></summary>
    <div class="fx-menu">
     <input type="search" id="flexuralProductSearch" aria-label="Find a filament" placeholder="Search filament or manufacturer">
     <p class="fx-note" id="flexuralPickerHint" aria-live="polite"></p>
     <div id="flexuralProducts" class="fx-products" role="group" aria-label="Filtered filaments"></div>
     <div class="fx-menu-actions"><button type="button" id="flexuralMenuClear">Clear selection</button><button type="button" id="flexuralPickerDone">Done</button></div>
    </div>
   </details>
   <label>Plot<select id="flexuralBehaviorMode"><option value="force">Force–Deflection</option><option value="strain">Stress–Strain (nominal)</option></select></label>
   <label>View region<select id="flexuralRegion"><option value="full">Full Test</option><option value="modulus">Modulus Region</option><option value="reference">Reference Region</option></select></label>
   <button type="button" id="flexuralClearSelection">Clear selection</button>
  </div>
  <div id="flexuralBehaviorLegend" class="fx-legend"></div>
  <p class="fx-note" id="flexuralSelectionStatus" aria-live="polite"></p>
  <div class="fx-chart" id="flexuralBehaviorChart"></div>
  <div id="flexuralObservationTable"></div>
 </article>
 <p class="fx-note">Comparative modified manual method, inspired by ISO 178; not an ISO 178-compliant test. The configured extended endpoint is provisional pending fixture validation. Large-deflection stress and strain are nominal beam-theory approximations. <a href="#methodology" id="flexuralMethodLink">Read the Flexural methodology and limitations</a>.</p>`;
 anchor.after(root);
 const tip=document.createElement('div');tip.id='flexuralTooltip';tip.setAttribute('role','tooltip');tip.hidden=true;document.body.append(tip);
 document.getElementById('flexuralSort').addEventListener('change',renderFlexuralWebsite);
 document.getElementById('flexuralRegion').addEventListener('change',e=>{fxState.region=e.target.value;fxRenderBehavior();});
 window.matchMedia('(max-width: 675px)').addEventListener('change',fxRenderBehavior);
 document.getElementById('flexuralShowSd').addEventListener('change',renderFlexuralWebsite);
 document.getElementById('flexuralExtendedMetric').addEventListener('change',fxRenderExtended);
 const picker=document.getElementById('flexuralPicker'),search=document.getElementById('flexuralProductSearch');
 function closePicker(){picker.open=false;document.getElementById('flexuralPickerToggle').focus();}
 picker.addEventListener('toggle',()=>{
  if(!picker.open&&search.value){search.value='';fxState.search='';fxRenderProducts();}
 });
 picker.addEventListener('keydown',e=>{if(e.key==='Escape'){e.preventDefault();closePicker();}});
 document.addEventListener('click',e=>{if(picker.open&&!picker.contains(e.target))picker.open=false;});
 document.getElementById('flexuralPickerDone').addEventListener('click',closePicker);
 search.addEventListener('input',()=>{fxState.search=search.value;fxRenderProducts();});
 document.getElementById('flexuralProducts').addEventListener('change',e=>{
  const input=e.target;
  fxSelect(input.checked?[...fxState.selected,input.value]:fxState.selected.filter(id=>id!==input.value));
 });
 document.getElementById('flexuralBehaviorMode').addEventListener('change',e=>{fxState.mode=e.target.value;fxRenderBehavior();});
 for(const id of ['flexuralClearSelection','flexuralMenuClear'])document.getElementById(id).addEventListener('click',()=>fxSelect([]));
 document.getElementById('flexuralBehaviorLegend').addEventListener('click',e=>{
  const button=e.target.closest('[data-fx-remove]');if(!button)return;
  const index=fxState.selected.indexOf(button.dataset.fxRemove);
  fxSelect(fxState.selected.filter(id=>id!==button.dataset.fxRemove));
  const buttons=document.querySelectorAll('#flexuralBehaviorLegend button');
  (buttons[index]||buttons[index-1]||document.getElementById('flexuralPickerToggle')).focus();
 });
 document.getElementById('flexuralCloseDetails').addEventListener('click',()=>{fxState.detail=null;document.getElementById('flexuralMaterialDetails').hidden=true;const origin=fxState.lastFocus;fxState.lastFocus=null;(origin?.isConnected?origin:document.getElementById('flexuralPickerToggle'))?.focus();});
 document.getElementById('flexuralMethodLink').addEventListener('click',e=>{const tab=document.querySelector('[data-portal-target="methodology"]');if(tab){e.preventDefault();tab.click();requestAnimationFrame(()=>document.getElementById('methodology-flexural')?.scrollIntoView({behavior:'smooth',block:'start'}));}});
 window.addEventListener('scroll',fxHideTip,{passive:true});document.addEventListener('keydown',e=>{if(e.key==='Escape')fxHideTip();});return root;
}
function fxRenderExtended(){
 const key=document.getElementById('flexuralExtendedMetric').value,def=FX_METRICS[key],note=document.getElementById('flexuralExtendedNote'),host=document.getElementById('flexuralExtendedChart');
 let rows=fxRows();
 if(!def.endpoint){note.textContent=def.help;fxDrawBars('flexuralExtendedChart',rows,key);return;}
 rows=rows.filter(r=>r.flexural?.behavior?.fixtureMetadataKnown===true&&r.flexural.behavior.comparisonKey);
 const groups=new Map();rows.forEach(r=>{const key=r.flexural.behavior.comparisonKey;if(!groups.has(key))groups.set(key,[]);groups.get(key).push(r);});
 note.textContent=def.help+' Comparable measurements are selected automatically. Unknown fixture metadata or mixed specimen configurations are excluded from endpoint comparisons.';
 if(groups.size<=1){fxDrawBars('flexuralExtendedChart',rows,key);return;}
 const charts=[];let index=0;groups.forEach(group=>{fxDrawBars('flexuralExtendedChart',group,key);charts.push('<section class="fx-comparison-group"><h4>Test conditions '+(++index)+' · '+fxEsc(fxConfiguration(group[0]))+'</h4>'+host.innerHTML+'</section>');});
 host.innerHTML=charts.join('');fxBindTips(host);
}
function fxRenderProducts(){
 const host=document.getElementById('flexuralProducts'),needle=fxState.search.trim().toLocaleLowerCase();
 const matches=fxState.options.filter(({row})=>(fxName(row)+' '+(row.manufacturer||'')).toLocaleLowerCase().includes(needle));
 host.innerHTML=matches.map(({row,available})=>{
  const id=fxId(row);
  return `<label><input type="checkbox" value="${fxEsc(id)}"><span>${fxEsc(fxName(row))}<small>${available?'':'No paired measurements'}</small></span></label>`;
 }).join('')||'<p class="fx-note">No filaments match these filters.</p>';
 fxSyncProducts();
}
function fxSelectedRows(){
 return fxState.selected.map(id=>fxState.byId.get(id)?.row).filter(Boolean);
}
function fxSyncProducts(){
 const selected=fxSelectedRows(),full=selected.length>=FX_COLORS.length;
 document.getElementById('flexuralSelectedCount').textContent=`${selected.length} / 5`;
 document.getElementById('flexuralPickerHint').textContent=full?'Five selected. Deselect one to choose another.':
  `${selected.length} of 5 selected. Only matching test settings can be compared.`;
 document.getElementById('flexuralProducts').querySelectorAll('input').forEach(input=>{
  const {row,available}=fxState.byId.get(input.value);
  input.checked=fxState.selected.includes(input.value);
  const incompatible=!input.checked&&available&&!fxCompatible([...selected,row]);
  input.disabled=!input.checked&&(!available||full||incompatible);
  if(available)input.parentElement.querySelector('small').textContent=incompatible?'Different test settings':'';
 });
}
function fxSelect(ids){
 const selected=fxLimitSelection(ids.filter(id=>fxState.byId.get(id)?.available));
 if(fxCompatible(selected.map(id=>fxState.byId.get(id).row))){
  fxState.automatic=false;
  fxState.selected=selected;
  fxRenderBehavior();
 }
 fxSyncProducts();
}
function fxRefreshOptions(){
 const options=fxFilteredRows().map(row=>({row,available:fxMeanPoints(row,'force').length>0}))
  .sort((a,b)=>Number(b.available)-Number(a.available)||fxName(a.row).localeCompare(fxName(b.row)));
 fxState.byId=new Map(options.map(item=>[fxId(item.row),item]));
 fxState.options=[...fxState.byId.values()];
 fxState.selected=fxState.automatic?fxDefaultSelection(fxState.options.filter(item=>item.available).map(item=>item.row)):
  fxState.selected.filter(id=>fxState.byId.get(id)?.available);
 fxRenderProducts();
 fxRenderBehavior();
}
function fxRenderBehavior(){
 fxHideTip();
 const host=document.getElementById('flexuralBehaviorChart'),legend=document.getElementById('flexuralBehaviorLegend'),table=document.getElementById('flexuralObservationTable'),status=document.getElementById('flexuralSelectionStatus');
 const rows=fxSelectedRows(),mode=fxState.mode,region=fxState.region;
 const unitX=mode==='strain'?'%':'mm',unitY=mode==='strain'?'MPa':'N';
 for(const id of fxState.colors.keys())if(!fxState.selected.includes(id))fxState.colors.delete(id);
 const records=rows.map(row=>{
  const id=fxId(row);
  if(!fxState.colors.has(id))fxState.colors.set(id,FX_COLORS.find(color=>![...fxState.colors.values()].includes(color)));
  return {row,color:fxState.colors.get(id),points:fxMeanPoints(row,mode)};
 });
 legend.innerHTML=records.map(({row,color,points})=>{
  const peak=points.find(p=>p.role==='Maximum');
  return `<span class="fx-selected"><svg width="12" height="12" aria-hidden="true"><circle cx="6" cy="6" r="5" fill="${color}"/></svg><span>${fxEsc(fxName(row))}${peak?`<strong>Mean maximum · ${fxFmt(peak.y)} ${unitY}</strong>`:''}</span><button type="button" aria-label="Remove ${fxEsc(fxName(row))}" data-fx-remove="${fxEsc(fxId(row))}">×</button></span>`;
 }).join('');
 const available=fxState.options.filter(item=>item.available).length;
 status.textContent=`${rows.length} ${fxState.automatic&&rows.length?'preselected':'selected'} · ${available} with paired readings in the current filters${rows.length?' · '+fxConfiguration(rows[0]):''}`;
 table.innerHTML='';
 if(!rows.length){host.innerHTML=fxEmpty(available?'Choose up to five filaments from the Filaments menu.':'No paired flexural measurements match the main filters.');return;}
 const allValues=records.flatMap(r=>r.points);
 const focus=region==='full'?allValues:allValues.filter(p=>region==='modulus'?p.role==='Modulus1'||p.role==='Modulus2':p.role==='Reference');
 let xMin=0,xMax=Math.max(1,...allValues.map(p=>p.x));
 if(region!=='full'&&focus.length){
  const min=Math.min(...focus.map(p=>p.x)),max=Math.max(...focus.map(p=>p.x)),pad=Math.max(.05,(max-min)*.15,max*.08);
  xMin=Math.max(0,min-pad);xMax=max+pad;
 }
 const visible=p=>p.x>=xMin&&p.x<=xMax;
 const values=allValues.filter(visible);
 if(!allValues.length)host.innerHTML=fxEmpty('No valid paired readings for this plot.');
 else if(!focus.length)host.innerHTML=fxEmpty('No averages in this region. Choose Full Test to see all available points.');
 else{
  const compact=typeof matchMedia==='function'&&matchMedia('(max-width: 675px)').matches;
  const width=compact?360:820,height=compact?320:365,left=compact?62:70,right=26,top=25,bottom=62;
  const peak=Math.max(1,...values.map(p=>p.y))*1.05,scale=10**Math.floor(Math.log10(peak/5));
  const yMax=Math.ceil(peak/(5*scale))*5*scale;
  const x=v=>left+(v-xMin)/(xMax-xMin||1)*(width-left-right),y=v=>height-bottom-v/yMax*(height-top-bottom);
  let svg='';
  for(let i=0;i<=5;i++){
   const xv=xMin+(xMax-xMin)*i/5,yv=yMax*i/5;
   svg+=`<line x1="${x(xv)}" x2="${x(xv)}" y1="${top}" y2="${height-bottom}" stroke="#283c51"/><line x1="${left}" x2="${width-right}" y1="${y(yv)}" y2="${y(yv)}" stroke="#283c51"/><text x="${x(xv)}" y="${height-bottom+23}" fill="#b6c9df" font-size="12" text-anchor="middle">${fxFmt(xv)}</text><text x="${left-10}" y="${y(yv)+4}" fill="#b6c9df" font-size="12" text-anchor="end">${fxFmt(yv)}</text>`;
  }
  for(const {row,points,color} of records){
   for(const [a,b] of fxMeanSegments(row,points.filter(visible),mode)){
    svg+=`<line data-fx-guide="role-means" x1="${x(a.x)}" y1="${y(a.y)}" x2="${x(b.x)}" y2="${y(b.y)}" stroke="${color}" stroke-width="2" opacity=".85" pointer-events="none"/>`;
   }
  }
  for(const {row,points,color} of records){
   for(const p of points.filter(visible)){
    const label=`${FX_ROLES[p.role]} average · ${fxFmt(p.x)} ${unitX} · ${fxFmt(p.y)} ${unitY}`;
    const tip=`<strong>${fxEsc(fxName(row))}</strong><br>${label}<br>Samples: ${p.n}`;
    svg+=`<circle class="fx-point" tabindex="0" role="button" aria-describedby="flexuralTooltip" aria-label="${fxEsc(fxName(row)+' · '+label+' · Samples: '+p.n)}" data-fx-tip="${fxEsc(tip)}" cx="${x(p.x)}" cy="${y(p.y)}" r="${p.role==='Maximum'?6.5:4.5}" fill="${color}" stroke="#071423" stroke-width="1.5"/>`;
   }
  }
  svg+=`<text x="${(left+width-right)/2}" y="${height-10}" fill="#dbeafa" text-anchor="middle" font-size="13">${mode==='strain'?'Nominal flexural strain (%)':'Deflection (mm)'}</text><text transform="translate(17 ${(top+height-bottom)/2}) rotate(-90)" fill="#dbeafa" text-anchor="middle" font-size="13">${mode==='strain'?'Nominal stress (MPa)':'Force (N)'}</text>`;
  host.innerHTML=`<svg data-flexural-profile="role-means" viewBox="0 0 ${width} ${height}" role="group" aria-label="${mode==='strain'?'Nominal stress strain':'Force deflection'} averages by filament">${svg}</svg>`;
  fxBindTips(host);
 }
 const means=records.flatMap(({row,points})=>points.map(p=>`<tr><td>${fxEsc(fxName(row))}</td><td>${FX_ROLES[p.role]}</td><td>${fxFmt(p.x)}</td><td>${fxFmt(p.y)}</td><td>${p.n}</td></tr>`));
 table.innerHTML=`<p class="fx-note">Lines guide the eye between averages. Sample counts can vary by point. Missing readings are omitted.</p>
  <details><summary>Average values by filament</summary><div class="fx-table-wrap"><table class="fx-table"><caption>All test stages for the selected filaments</caption><thead><tr><th>Filament</th><th>Stage</th><th>${mode==='strain'?'Mean strain (%)':'Mean deflection (mm)'}</th><th>${mode==='strain'?'Mean stress (MPa)':'Mean force (N)'}</th><th>Samples</th></tr></thead><tbody>${means.join('')}</tbody></table></div></details>
  ${fxRecordedTable(rows)}`;
}
function fxRecordedTable(rows){
 const observations=rows.flatMap(row=>{
  const b=row.flexural.behavior;
  if(!b?.specimenDetailsPublished)return [];
  return (b.specimens||[]).flatMap(sample=>sample.points.map(p=>({row,sample,p})));
 });
 return observations.length?`<details><summary>Recorded observations (${observations.length})</summary><div class="fx-table-wrap"><table class="fx-table"><caption>Individual readings. A position without force stays visible here and is excluded from the paired average.</caption><thead><tr><th>Filament / sample</th><th>Stage</th><th>Deflection mm</th><th>Force N</th><th>Nominal strain %</th><th>Nominal stress MPa</th><th>Position evidence</th></tr></thead><tbody>${observations.map(({row,sample,p})=>`<tr><td>${fxEsc(fxName(row))} · S${fxEsc(sample.specimenNumber)}</td><td>${fxEsc(p.role)}</td><td>${fxFmt(p.displacementMm??p.recordedDisplacementMm)}</td><td>${fxFmt(p.forceN)}</td><td>${fxFmt(p.nominalStrainPercent)}</td><td>${fxFmt(p.nominalStressMPa)}</td><td>${fxEsc(p.positionOrigin||'Historical unknown')} · ${p.validForProfile?'paired point':'unpaired or invalid'}</td></tr>`).join('')}</tbody></table></div></details>`:'';
}
function fxRenderDetails(){const row=fxRows().find(r=>fxId(r)===fxState.detail),host=document.getElementById('flexuralMaterialDetails');if(!row){host.hidden=true;return;}host.hidden=false;document.getElementById('flexuralMaterialTitle').textContent=fxName(row);const b=row.flexural.behavior||{},s=b.survival||{};document.getElementById('flexuralMaterialSummary').innerHTML=`<p class="fx-note">${fxEsc(fxConfiguration(row))}<br>${fxEsc(row.flexural.qualityStatus||'Quality unavailable')} · measured ${fxEsc(b.testDate||'date unavailable')}</p><div class="fx-detail-metrics">${Object.keys(FX_METRICS).map(key=>{const m=fxMetric(row,key);return `<div><span>${fxEsc(m.label)}</span><strong>${fxFmt(m.mean)} ${fxEsc(m.unit)}</strong><small>Samples: ${m.n} · SD ${fxFmt(m.sd)}${m.numerator!=null?' · outcomes '+m.numerator+'/'+m.n:''}</small></div>`;}).join('')}</div><p class="fx-note">Survival assessment: ${fxEsc(s.successfulCount??0)} survivors / ${fxEsc(s.determinateCount??0)} determinate; ${fxEsc(s.indeterminateCount??0)} indeterminate; ${fxEsc(s.excludedCount??0)} excluded. Unknown outcomes do not count as survival.<br>${fxEsc(row.flexural.limitation||b.limitations||'Comparative provisional method.')}</p>${fxRecordedTable([row])}`;}
function fxOpenMaterial(id){if(!fxEnsureSection())return;const row=fxRows().find(r=>fxId(r)===String(id));if(!row)return;const origin=document.activeElement;fxState.lastFocus=origin&&origin!==document.body&&typeof origin.focus==='function'?origin:null;fxState.detail=String(id);fxRenderDetails();document.getElementById('flexuralMaterialDetails').scrollIntoView({behavior:'smooth',block:'start'});document.getElementById('flexuralMaterialTitle').focus({preventScroll:true});}
function renderFlexuralWebsite(){if(!fxEnsureSection())return;const rows=fxRows();fxHideTip();document.getElementById('flexuralCoverage').textContent=`${rows.length} measured ${rows.length===1?'material':'materials'} in the current filters · statistics are calculated independently for each metric`;['modulus','stress35','strength','extendedPeak','breakStrain'].forEach(key=>fxDrawBars('flexuralBar-'+key,rows,key));fxRenderExtended();fxDrawPaired(rows);fxRefreshOptions();fxRenderDetails();}
window.FlexuralWebsite={metrics:FX_METRICS,metric:fxMetric,approved:fxApproved,compatible:fxCompatible,meanPoints:fxMeanPoints,meanSegments:fxMeanSegments,limitSelection:fxLimitSelection,escape:fxEsc,openMaterial:fxOpenMaterial,render:renderFlexuralWebsite};
