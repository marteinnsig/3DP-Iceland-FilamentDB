// Pure exported-data/browser presentation contracts. No browser, database or network mutation.
const fs=require('node:fs'),path=require('node:path'),vm=require('node:vm'),assert=require('node:assert/strict');
const root=path.join(__dirname,'..');
const script=fs.readFileSync(path.join(root,'App/FilamentDbApp/Assets/Website/FlexuralWebsite.js'),'utf8');
const integration=fs.readFileSync(path.join(root,'App/FilamentDbApp/Services/Website/FlexuralWebsiteIntegrationService.cs'),'utf8').match(/private const string Script = """\r?\n([\s\S]*?)\r?\n""";/)?.[1];
assert.ok(integration,'Versioned integration script exists');
assert.doesNotMatch(script,/fxScope|LOCAL PREVIEW|Approved export/,'Preview has no publication-status decoration');
assert.doesNotMatch(integration,/LOCAL PREVIEW/,'Selected profile has no preview warning');
const integrationSource=fs.readFileSync(path.join(root,'App/FilamentDbApp/Services/Website/FlexuralWebsiteIntegrationService.cs'),'utf8');
assert.doesNotMatch(integrationSource,/flexuralRadarModulus|checkbox\.checked/,'Retired radar checkbox and state are removed');
assert.match(integrationSource,/" metrics\.push\(\['Flexural modulus'/,'Flexural modulus axis is always appended');
const hosts={zero:{querySelectorAll:()=>[]},singleton:{querySelectorAll:()=>[]},empty:{querySelectorAll:()=>[]},flexuralShowSd:{checked:true}};
const context={window:{},document:{getElementById:id=>hosts[id]??null},DATA:{tensile:[]},apply:rows=>rows,
 advancedRows:()=>context.baseAdvancedRows||[],profileAverageRow:()=>({}),performanceMetricConfig:id=>({id}),performancePriceRows:()=>context.basePriceRows||[],renderPerformanceProfile:()=>{},
 renderPricePerformance:()=>{},renderValueRankings:()=>{},
 $:id=>hosts[id]??null,profileReinforcementKey:x=>x||'',sampleAdvancedRows:()=>[],fmt:String,esc:String};
vm.createContext(context);vm.runInContext(script,context);vm.runInContext(integration,context);
const api=context.window.FlexuralWebsite,integrations=context.window.FlexuralWebsiteIntegration;
const stat=(mean,n=1,sd=null)=>({mean,validSpecimenCount:n,sampleStandardDeviation:sd,excludedSpecimenCount:1,cvPercent:n>=2?4:null});
const row={materialId:'A',label:'<img src=x onerror="bad()">',flexural:{hasNumericResults:true,publicationApproved:true,
 estimatedFlexuralModulusMPa:stat(0,2,0),stressAtApprox35PercentMPa:stat(18,3,2),flexuralStrengthMPa:stat(24),
 maximumMeasuredFlexuralStressMPa:stat(30,4,3),extendedFlexuralPeakStressMPa:stat(null,0),strainAtBreakPercent:stat(5,1,99),
 behavior:{publicationApproved:true,development:false,fixtureMetadataKnown:true,comparisonKey:'CONFIG-A',
 statistics:{loadRetentionAtLimitPercent:stat(81.82,2,3),finalForceAtLimitN:stat(85.5)},
 survival:{ratePercent:50,successfulCount:1,determinateCount:2,indeterminateCount:3,testedCount:5,excludedCount:1},
 fracture:{ratePercent:40,fracturedCount:2,applicableOutcomeCount:5}}}};
assert.equal(api.approved(row),true);
assert.equal(api.approved({...row,flexural:{...row.flexural,behavior:{...row.flexural.behavior,publicationApproved:false}}}),false);
assert.equal(api.approved({...row,flexural:{...row.flexural,behavior:{...row.flexural.behavior,development:true}}}),false);
assert.equal(api.approved({...row,flexural:{...row.flexural,localPreview:true,behavior:{publicationApproved:false,development:false}}}),true,'Explicit local review remains distinct from approval');
assert.equal(api.metric(row,'modulus').mean,0,'Real measured zero survives');
assert.equal(api.metric(row,'modulus').sd,0,'Real zero SD survives with n2');
assert.equal(api.metric(row,'extendedPeak').mean,null,'Missing peak remains absent');
assert.equal(api.metric(row,'breakStrain').sd,null,'Singleton cannot acquire even supplied fake SD');
assert.equal(api.metric(row,'stress35').n,3);assert.equal(api.metric(row,'maximumStress').n,4,'Metric populations stay independent');
assert.equal(api.metric(row,'survival').n,2);assert.equal(api.metric(row,'survival').numerator,1);assert.equal(api.metric(row,'survival').indeterminate,3);
assert.equal(api.metric(row,'fracture').n,5);assert.equal(api.metric(row,'fracture').numerator,2);
assert.equal(api.metric(row,'cv').mean,4,'CV is read from export, not reconstructed');
const zeroSpreadTip=context.fxMetricTip(row,'modulus'),spreadTip=context.fxMetricTip(row,'stress35');
assert.match(zeroSpreadTip,/Sample SD:\s*0 MPa/,'A measured zero SD remains actual SD even when exported CV is nonzero');
assert.doesNotMatch(zeroSpreadTip,/Sample SD:\s*Not applicable/,'Numeric metric CV must not masquerade as the CV-summary flag');
assert.match(spreadTip,/Sample SD:\s*2 MPa/,'Ordinary mean metric tooltip shows its actual supplied sample SD');
assert.match(spreadTip,/CV:?\s*4\s*%/,'Ordinary mean metric tooltip keeps the same metric CV');
assert.equal(api.compatible([row,{...row,materialId:'B'}]),true);
assert.equal(api.compatible([row,{...row,flexural:{...row.flexural,behavior:{...row.flexural.behavior,comparisonKey:'OTHER'}}}]),false);
assert.equal(api.compatible([row,{...row,flexural:{...row.flexural,behavior:{...row.flexural.behavior,fixtureMetadataKnown:false}}}]),false);
assert.deepEqual(Array.from(api.limitSelection(['A','A','B','C','D','E','F'])),['A','B','C','D','E']);
const specimen={points:[
 {role:'Reference',validForProfile:true,displacementMm:5.97,forceN:18,nominalStrainPercent:3.5,nominalStressMPa:10.8,positionOrigin:'Nominal'},
 {role:'Maximum',validForProfile:true,displacementMm:8,forceN:0,nominalStrainPercent:4.6,nominalStressMPa:0,peakConfirmed:true},
 {role:'Fracture',validForProfile:false,displacementMm:12,forceN:null,nominalStrainPercent:7,nominalStressMPa:null},
 {role:'Missing',validForProfile:true,displacementMm:null,forceN:9,nominalStrainPercent:null,nominalStressMPa:5.4}
]};
assert.deepEqual(Array.from(api.profilePoints(specimen,'force'),p=>[p.x,p.y,p.role]),[[5.97,18,'Reference'],[8,0,'Maximum']]);
assert.deepEqual(Array.from(api.profilePoints(specimen,'strain'),p=>[p.x,p.y]),[[3.5,10.8],[4.6,0]]);
const paired=(role,x,y,extra={})=>({role,displacementMm:x,forceN:y,nominalStrainPercent:x,nominalStressMPa:y,validForProfile:true,...extra});
const coordinates=sample=>Array.from(api.profileSegments(sample,'force'),pair=>Array.from(pair,p=>[p.x,p.y]));
assert.deepEqual(coordinates({points:[paired('Reference',5.97,18),paired('Maximum',8,20),paired('Fracture',12,9)]}),[[[5.97,18],[8,20]],[[8,20],[12,9]]],'Fracture is an alternative terminal: peak-to-fracture guide reaches recorded fracture');
assert.deepEqual(coordinates({points:[paired('Modulus2',1.5,15),paired('Maximum',8,20)]}),[],'Missing intermediate Reference observation breaks the guide');
assert.deepEqual(coordinates({points:[paired('Modulus1',.5,5),paired('Modulus2',1.5,null,{validForProfile:false}),paired('Reference',5.97,18)]}),[],'An invalid paired point cannot be bridged');
assert.deepEqual(coordinates({points:[paired('Modulus1',1.5,5),paired('Modulus2',.5,15)]}),[[[.5,15],[1.5,5]]],'Only actual coordinates are joined, stably ordered by displacement');
assert.deepEqual(coordinates({points:[paired('Modulus1',.5,5),paired('Modulus2',.5,15)]}),[[[.5,5],[.5,15]]],'Equal-position guides preserve stable role order without inventing chronology');
assert.deepEqual(coordinates({points:[paired('Reference',5.97,18),paired('Maximum',8,0),paired('Fracture',12,null,{validForProfile:false})]}),[[[5.97,18],[8,0]]],'Missing fracture force does not fabricate an endpoint or zero-force line');

assert.match(api.escape(row.label),/&lt;img/);assert.doesNotMatch(api.escape(row.label),/<img/);
context.fxDrawBars('zero',[row],'modulus');assert.match(hosts.zero.innerHTML,/data-flexural-bars="modulus"/);assert.match(hosts.zero.innerHTML,/Samples:\s*2/);
assert.doesNotMatch(hosts.zero.innerHTML,/<img/,'Product labels are escaped in chart, tooltip attributes and accessibility text');
const visibleText=markup=>markup.replace(/<[^>]*>/g,'');
assert.doesNotMatch(visibleText(hosts.zero.innerHTML),/n\s*=/,'Bar labels omit sample shorthand');
assert.doesNotMatch(context.fxMetricTip(row,'modulus'),/>A(?:<| ·)|n\s*=/,'Metric tips use Samples rather than internal ID/n labels');
context.fxDrawBars('singleton',[row],'breakStrain');assert.doesNotMatch(hosts.singleton.innerHTML,/<path d=/,'No singleton error bar');
context.fxDrawBars('empty',[row],'extendedPeak');assert.match(hosts.empty.innerHTML,/No eligible measurements/);
hosts.flexuralExtendedMetric={value:'retention'};
hosts.flexuralExtendedNote={};hosts.flexuralExtendedChart={querySelectorAll:()=>[]};
context.DATA.tensile=[{...row,flexural:{...row.flexural,behavior:{...row.flexural.behavior,fixtureMetadataKnown:false}}}];
context.fxRenderExtended();assert.match(hosts.flexuralExtendedChart.innerHTML,/No eligible measurements/);
assert.match(hosts.flexuralExtendedNote.textContent,/Unknown fixture metadata/i,'Unknown fixture never silently enters fixed-endpoint comparison');
context.DATA.tensile=[row];context.fxRenderExtended();assert.match(hosts.flexuralExtendedChart.innerHTML,/81\.82/,'Known matching endpoint can display its exported result');
context.DATA.tensile=[row,{...row,materialId:'B',label:'Other setup',flexural:{...row.flexural,behavior:{...row.flexural.behavior,comparisonKey:'OTHER'}}}];
context.fxRenderExtended();assert.equal((hosts.flexuralExtendedChart.innerHTML.match(/<svg /g)||[]).length,2,'Different endpoint cohorts are shown separately without a setup selector or pooled means');
context.DATA.tensile=[row];
assert.equal(integrations.values(row).flexuralModulusScore,0);
const high={...row,flexural:{...row.flexural,estimatedFlexuralModulusMPa:stat(6000,2,0)}};
assert.equal(integrations.values(high).flexuralModulusScore,100,'Only fixed5000 MPa normalization, capped100');
const unknownEndpoint={...row,materialId:'UNKNOWN',flexural:{...row.flexural,behavior:{...row.flexural.behavior,fixtureMetadataKnown:false}}};
assert.deepEqual(Array.from(integrations.endpointRows([row,unknownEndpoint]),r=>r.materialId),['A'],'Unknown setup values never enter the automatic endpoint cohort');
assert.deepEqual(Array.from(integrations.endpointRows([row,{...row,materialId:'OTHER',flexural:{...row.flexural,behavior:{...row.flexural.behavior,comparisonKey:'OTHER'}}}])),[],'Price/scatter with multiple endpoint cohorts withhold incomparable values automatically');
assert.equal(integrations.value(row,'flexuralMaximumStress'),30);assert.equal(integrations.value(row,'flexuralStrength'),24);
assert.equal(integrations.values({...row,flexural:null}).flexuralModulusScore,null);
assert.equal(Object.hasOwn(integrations.values(row),'overallScore'),false,'Flexural does not replace Overall');
const sameLabel={...high,materialId:'B',label:row.label};context.DATA.tensile=[row,sameLabel];
context.baseAdvancedRows=[{materialId:'A',label:row.label,original:'A'},{materialId:'B',label:row.label,original:'B'}];
const joined=context.advancedRows();
assert.deepEqual(Array.from(joined,r=>r.materialId),['A','B'],'Colliding display labels must not replace canonical MaterialIDs or duplicate rows');
assert.equal(joined[0].flexuralModulus,0);assert.equal(joined[1].flexuralModulus,6000);
context.basePriceRows=context.baseAdvancedRows;
const joinedPrices=context.performancePriceRows();
assert.deepEqual(Array.from(joinedPrices,r=>r.materialId),['A','B'],'Price integration resolves MaterialID before label');
assert.equal(joinedPrices[0].flexuralModulus,0);assert.equal(joinedPrices[1].flexuralModulus,6000);
assert.equal(context.flexuralIntegrationKeyLookup(row.label),null,'Ambiguous label-only selection must not guess a material');
assert.equal(context.flexuralIntegrationKeyLookup('A').materialId,'A');
assert.equal(integrations.value({...row,flexural:{...row.flexural,estimatedFlexuralModulusMPa:stat(1000,0)}},'flexuralModulus'),null,'No value is drawn when metric n is zero');
const circle={dataset:{key:'A',tip:'Existing price evidence'},setAttribute(name,value){this[name]=value;}};
hosts.performancePriceMetric={value:'flexuralModulus'};hosts.pricePerformanceChart={querySelectorAll:()=>[circle]};
context.renderPricePerformance();assert.match(circle.dataset.tip,/Samples:\s*2/);assert.match(circle.dataset.tip,/sample SD 0 MPa/);assert.match(circle.dataset.tip,/test endpoint/);
const appended=[],ranking={dataset:{flexuralKey:'B'},querySelector:()=>({parentElement:{append:node=>appended.push(node)}})};
context.document.createElement=()=>({});hosts.valueMetric={value:'flexuralModulus'};hosts.valueRankingList={querySelectorAll:()=>[ranking]};
context.renderValueRankings();assert.equal(appended.length,1);assert.match(appended[0].textContent,/6000 MPa/);assert.match(appended[0].textContent,/Samples:\s*2/);
assert.ok(script.includes("['modulus','stress35','strength','extendedPeak','breakStrain']"),'Five primary metrics');
assert.ok(script.includes('data-flexural-profile="discrete-points"'),'Explorer retains exported points and separate straight guide segments');
assert.doesNotMatch(script,/<polyline|bezier|smoothCurve|calculateModulus|calculateStress/,'No smoothed curve or JS engineering engine');
assert.doesNotMatch(script,/id="flexuralConfiguration"|function fxRenderConfigurations/,'Retired setup dropdown and handler are removed');
// Render new presentation paths with a minimal DOM fixture. This verifies control/data
// contracts only; it deliberately makes no screenshot, layout or browser-usability claim.
const host=()=>({innerHTML:'',textContent:'',hidden:false,value:'',isConnected:true,querySelectorAll:()=>[],scrollIntoView:()=>{},focus(){this.focusCalls=(this.focusCalls||0)+1;context.document.activeElement=this;}});
for(const id of ['flexuralBehaviorChart','flexuralBehaviorLegend','flexuralObservationTable','flexuralSelectionStatus','flexuralProducts',
 'flexuralMaterialDetails','flexuralMaterialTitle','flexuralMaterialSummary','flexuralReferencePeakChart','flexuralWebsiteSection','flexuralCoverage',
 'flexuralBar-modulus','flexuralBar-stress35','flexuralBar-strength','flexuralBar-extendedPeak','flexuralBar-breakStrain','flexuralTooltip'])hosts[id]=host();
const points=[
 {role:'Modulus1',validForProfile:true,displacementMm:.5,forceN:5,nominalStrainPercent:.3,nominalStressMPa:3},
 {role:'Modulus2',validForProfile:true,displacementMm:1.5,forceN:15,nominalStrainPercent:.9,nominalStressMPa:9},
 ...specimen.points.slice(0,2),
 {role:'Fracture',validForProfile:false,validForDisplacementMarker:true,displacementMm:12,forceN:null,nominalStrainPercent:7,nominalStressMPa:null}
];
const detailed={...row,flexural:{...row.flexural,extendedFlexuralPeakStressMPa:stat(24,4,2),
 behavior:{...row.flexural.behavior,specimenDetailsPublished:true,specimens:[{specimenNumber:1,points},{specimenNumber:2,points:points.slice(0,2)}]}}};
context.DATA.tensile=[detailed];vm.runInContext("Object.assign(fxState,{selected:['A'],sample:'all',mode:'force',region:'full',detail:'A'});",context);
context.fxRenderBehavior();
assert.equal((hosts.flexuralBehaviorChart.innerHTML.match(/<circle class="fx-point"/g)||[]).length,6,'All Samples retains separate recorded point populations');
assert.equal((hosts.flexuralBehaviorChart.innerHTML.match(/data-fx-guide="recorded-points"/g)||[]).length,4,'Guides remain inside each specimen: three segments for sample1 and one for sample2, with no cross-sample edge');
assert.match(hosts.flexuralBehaviorChart.innerHTML,/Fracture position only · force \/ stress N\/A/);
assert.match(hosts.flexuralBehaviorChart.innerHTML,/not a zero-force measurement/);
assert.equal((hosts.flexuralBehaviorChart.innerHTML.match(/<path class="fx-point"/g)||[]).length,1,'Unknown fracture force is a separate position-only marker, never a force-axis point');
vm.runInContext("fxState.region='modulus';",context);context.fxRenderBehavior();
assert.equal((hosts.flexuralBehaviorChart.innerHTML.match(/<circle class="fx-point"/g)||[]).length,4,'Modulus zoom crops actual captured points only');
assert.doesNotMatch(hosts.flexuralBehaviorChart.innerHTML,/Fracture position only/,'Out-of-region fracture is not moved into zoom');
vm.runInContext("fxState.region='reference';fxState.sample='1';fxState.mode='strain';",context);context.fxRenderBehavior();
assert.equal((hosts.flexuralBehaviorChart.innerHTML.match(/<circle class="fx-point"/g)||[]).length,1,'Reference zoom retains actual exported reference point');
assert.match(hosts.flexuralBehaviorChart.innerHTML,/Nominal flexural strain/);
vm.runInContext("fxState.sample='2';",context);context.fxRenderBehavior();
assert.match(hosts.flexuralBehaviorChart.innerHTML,/No valid recorded points for the selected view region/,'Missing reference does not become synthetic point');
context.fxDrawPaired([detailed]);assert.match(hosts.flexuralReferencePeakChart.innerHTML,/Samples:\s*3/);assert.match(hosts.flexuralReferencePeakChart.innerHTML,/Samples:\s*4/,'Paired comparison retains independent reference/peak populations');
for(const key of Object.keys(api.metrics)){hosts.flexuralExtendedMetric.value=key;context.fxRenderExtended();assert.ok(hosts.flexuralExtendedChart.innerHTML.length,'Every metric renders available/empty contract: '+key);}
context.fxRenderDetails();assert.match(hosts.flexuralMaterialSummary.innerHTML,/Samples:\s*3/);assert.doesNotMatch(hosts.flexuralMaterialSummary.innerHTML,/>A ·|n\s*=/,'Material details omit internal IDs and n shorthand');assert.doesNotMatch(hosts.flexuralMaterialSummary.innerHTML,/<img/);
vm.runInContext("fxState.search='not-a-real-product';",context);context.fxRenderProducts();assert.match(hosts.flexuralProducts.innerHTML,/No measured materials/);
vm.runInContext("fxState.search='';fxState.region='full';fxState.sample='all';",context);context.renderFlexuralWebsite();
assert.match(hosts.flexuralCoverage.textContent,/1 measured material/);
const internalOnly={...detailed,materialId:'MAT-PRIVATE-999',label:'Public product name'};
hosts.privateIdentity=host();context.fxDrawBars('privateIdentity',[internalOnly],'modulus');
assert.match(hosts.privateIdentity.innerHTML,/data-fx-material="MAT-PRIVATE-999"/,'Canonical identity stays in hidden action metadata');
assert.doesNotMatch(visibleText(hosts.privateIdentity.innerHTML),/MAT-PRIVATE-999|n\s*=/,'Public bar text does not expose internal identity or n shorthand');
assert.doesNotMatch(context.fxMetricTip(internalOnly,'modulus'),/MAT-PRIVATE-999|n\s*=/,'Public tooltip does not expose internal identity');
context.DATA.tensile=[internalOnly];vm.runInContext("fxState.detail='MAT-PRIVATE-999';",context);context.fxRenderDetails();context.fxRenderProducts();
assert.doesNotMatch(visibleText(hosts.flexuralMaterialSummary.innerHTML),/MAT-PRIVATE-999|n\s*=/,'Public details omit internal identity and shorthand');
assert.doesNotMatch(visibleText(hosts.flexuralProducts.innerHTML),/MAT-PRIVATE-999/,'Product list omits database IDs');
context.DATA.tensile=[detailed];vm.runInContext("fxState.detail='A';",context);

hosts.flexuralSampleMode=host();hosts.flexuralProductSearch=host();context.document.body={};
const focusOrigin=host();context.document.activeElement=focusOrigin;context.fxOpenMaterial('A');
assert.equal(context.document.activeElement,hosts.flexuralMaterialTitle,'Keyboard drill-down focuses its material-detail heading');
const closeBody=script.match(/document\.getElementById\('flexuralCloseDetails'\)\.addEventListener\('click',\(\)=>\{([\s\S]*?)\}\);/)?.[1];
assert.ok(closeBody,'Owned close-details handler exists');vm.runInContext('(()=>{'+closeBody+'})()',context);
assert.equal(context.document.activeElement,focusOrigin,'Closing details returns focus to the surviving originating control');
context.document.activeElement=focusOrigin;context.fxOpenMaterial('A');focusOrigin.isConnected=false;vm.runInContext('(()=>{'+closeBody+'})()',context);
assert.equal(context.document.activeElement,hosts.flexuralProductSearch,'Removed bar origin falls back to the product search, not a hidden detail control');
// Bounded Node-only volume contract: one reusable chart per metric, not a graph
// per product. This is not a browser frame-rate, layout or mobile-performance test.
const primary=['modulus','stress35','strength','extendedPeak','breakStrain'];
const volume=Array.from({length:250},(_,index)=>{
 const f={...row.flexural};
 for(const key of primary)f[api.metrics[key].path]=stat(index%23,2,index%5===0?0:1);
 return {materialId:`V${index}<>&"'`,label:`Product ${index} <script>unsafe</script>`,flexural:f};
});
const unavailable={...row,materialId:'V-MISSING',flexural:{...row.flexural}};
for(const key of primary)unavailable.flexural[api.metrics[key].path]=stat(null,0);
const volumeStart=performance.now();let totalBars=0,totalCharts=0;
for(const key of primary){
 const id='volume-'+key;hosts[id]=host();context.fxDrawBars(id,[...volume,unavailable],key);
 const markup=hosts[id].innerHTML,bars=(markup.match(/<rect class="fx-bar"/g)||[]).length,charts=(markup.match(/<svg /g)||[]).length;
 assert.equal(bars,250,key+' contains exactly 250 measured bars, including zero and omitting missing');
 assert.equal(charts,1,key+' uses one chart for all materials');assert.doesNotMatch(markup,/<script>unsafe/);
 assert.match(markup,/&lt;script&gt;unsafe/);assert.match(markup,/V0&lt;&gt;&amp;&quot;&#39;/,'Canonical IDs are escaped in tip/action attributes');
 totalBars+=bars;totalCharts+=charts;
}
assert.equal(totalBars,1250);assert.equal(totalCharts,5);
assert.equal(api.limitSelection(volume.map(r=>r.materialId)).length,5,'Large-product selection remains bounded to five canonical IDs');
assert.ok(performance.now()-volumeStart<5000,'Bounded Node rendering fixture must complete within a generous five-second limit');
console.log('PASS: bounded Node fixture renders 250 measured products as 1,250 bars in five reusable charts; missing/zero and escaped identifiers preserved. Browser/mobile performance remains unverified.');
if(process.argv[2]){
 const html=fs.readFileSync(process.argv[2],'utf8');
 assert.ok(html.includes('/* 3DP-FLEXURAL-WEBSITE-v1 */')&&html.includes('/* 3DP-FLEXURAL-INTEGRATION-v1 */'));
 assert.ok(html.includes('function renderAll(){renderFlexuralWebsite();renderFlexuralIntegrations();'),'Flexural section exists before dependent integration controls render');
 const match=html.match(/const DATA\s*=\s*(\{.*?\});/s);assert.ok(match,'Generated DATA exists');
 const payload=JSON.parse(match[1]);const numeric=(payload.tensile||[]).filter(r=>r.flexural?.hasNumericResults);
 assert.ok(numeric.length,'Preview includes real or explicitly synthetic test data');
 const reviews=numeric.filter(r=>r.flexural.localPreview===true);
 if(reviews.length){assert.ok(reviews.every(r=>r.flexural.behavior.localPreview===true),'Hidden preview provenance remains intact');assert.doesNotMatch(html,/<aside\b[^>]*id=["']flexuralLocalPreviewBanner/i,'Preview has no visible warning banner');}
 assert.ok(!html.includes('PRIVATE-NOTE'),'No private verification fixture text');
 const scripts=[...html.matchAll(/<script\b([^>]*)>([\s\S]*?)<\/script\s*>/gi)].filter(m=>!/(?:application\/json|ld\+json)/i.test(m[1])).map(m=>m[2]);
 scripts.forEach((text,index)=>new vm.Script(text,{filename:'generated-inline-'+index+'.js'}));
 new vm.Script(scripts.join('\n;\n'),{filename:'generated-inline-combined.js'});
 const functions=new Set([...scripts.join('\n').matchAll(/function\s+([A-Za-z_$][\w$]*)\s*\(/g)].map(m=>m[1]));
 for(const required of ['advancedRows','profileAverageRow','performanceMetricConfig','performancePriceRows','renderPerformanceProfile',
  'sampleAdvancedRows','scatterChart','profileReinforcementKey','renderAll','renderFlexuralWebsite','renderFlexuralIntegrations'])assert.ok(functions.has(required),'Integration resolves actual existing function '+required);
 assert.ok(html.includes('id="tensileChart"')&&html.includes('id="performanceProfileChart"')&&html.includes('id="performancePriceMetric"'),'Existing chart anchors remain');
 // Fixture expectation for this owner-requested first-material review. Can be broadened
 // when a later preview deliberately contains more real materials.
 if(process.argv.includes('--expect-five-samples')){
  assert.equal(numeric.length,1,'First-material acceptance fixture contains one measured material');
  const f=numeric[0].flexural;assert.equal(f.estimatedFlexuralModulusMPa.validSpecimenCount,5);
  assert.equal(f.behavior.specimens.length,5);assert.ok(f.behavior.specimens.every(s=>s.points.length===5));
  assert.equal(f.publicationApproved,false,'First real material remains a draft in local review');
  assert.equal(api.metric(numeric[0],'retention').n,4,'Endpoint-retention population stays independent of five modulus samples');
  assert.equal(api.metric(numeric[0],'survival').n,5);assert.equal(api.metric(numeric[0],'survival').numerator,4);
  assert.equal(api.metric(numeric[0],'survival').mean,80);
 }
 console.log(`Compiled ${scripts.length} generated inline script blocks together; existing chart/integration functions resolve.`);
 console.log(`Generated preview contains ${numeric.length} measured Flexural material(s), ${reviews.length} local-review payload(s).`);
}
console.log('PASS: Flexural metrics/independentn/SD/nullzero; exact outcomes; five-product/configuration limits; discrete points; escaping; bar geometry; fixed always-on modulus radar; distinct Strength/Maximum; unchanged Overall');
