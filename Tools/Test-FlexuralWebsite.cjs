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
const row={materialId:'A',label:'<img src=x onerror="bad()">',flexuralModulusScore:0,flexural:{hasNumericResults:true,publicationApproved:true,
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
const paired=(role,x,y,extra={})=>({role,displacementMm:x,forceN:y,nominalStrainPercent:x,nominalStressMPa:y,validForProfile:true,...extra});
const mean=(role,x,y,n,extra={})=>({role,displacementMm:x,forceN:y,nominalStrainPercent:x,nominalStressMPa:y,validSpecimenCount:n,nominalSpecimenCount:n,...extra});
const withProfile=(meanPoints,readings)=>({...row,flexural:{...row.flexural,extendedFlexuralPeakStressMPa:stat(24,4,2),
 behavior:{...row.flexural.behavior,specimenDetailsPublished:true,meanPoints,specimens:readings.map((points,i)=>({specimenNumber:i+1,points}))}}});
const reading=withProfile([mean('Reference',5.97,18,4,{nominalStrainPercent:3.5,nominalStressMPa:10.8,nominalSpecimenCount:3}),
 mean('Maximum',8,0,1,{nominalStrainPercent:4.6}),mean('Fracture',12,null,1),mean('Final',20,10,0)],[]);
assert.deepEqual(Array.from(api.meanPoints(reading,'force'),p=>[p.x,p.y,p.n]),[[5.97,18,4],[8,0,1]],'Measured zero and independent valid counts survive, missing points stay absent');
assert.deepEqual(Array.from(api.meanPoints(reading,'strain'),p=>[p.x,p.y,p.n]),[[3.5,10.8,3],[4.6,0,1]]);
assert.equal(api.meanPoints({...reading,flexural:{...reading.flexural,behavior:{...reading.flexural.behavior,specimenDetailsPublished:false}}},'force').length,0);
function segments(...samples){
 const points=[...new Set(samples.flat().map(p=>p.role))].map((role,i)=>mean(role,i,12,1));
 const material=withProfile(points,samples);
 return Array.from(api.meanSegments(material,api.meanPoints(material,'force'),'force'),pair=>Array.from(pair,p=>p.role));
}
const m1=paired('Modulus1',.5,5),m2=paired('Modulus2',1.5,15),ref=paired('Reference',5.97,18),max=paired('Maximum',8,20);
assert.deepEqual(segments([m1,m2,ref,max,paired('Final',20,15)],[ref,max,paired('Fracture',12,9)]),
 [['Modulus1','Modulus2'],['Modulus2','Reference'],['Reference','Maximum'],['Maximum','Final'],['Maximum','Fracture']],
 'Means are connected once within the filament, never from Final to Fracture');
assert.deepEqual(segments([m2,max]),[],'Missing intermediate role breaks the guide');
assert.deepEqual(segments([m1,{...m2,validForProfile:false}],[m2,ref]),[['Modulus2','Reference']],'Adjacent roles must share a valid specimen');
assert.deepEqual(segments([m1],[m2]),[],'Separate samples alone cannot establish the guide');
const early=withProfile([mean('Modulus2',1.5,15,1),mean('Reference',5.97,18,1),mean('Maximum',4,20,1)],
 [[m2,ref,paired('Maximum',4,20)]]);
assert.deepEqual(Array.from(api.meanSegments(early,api.meanPoints(early,'force'),'force'),pair=>Array.from(pair,p=>p.role)),
 [['Modulus2','Maximum'],['Maximum','Reference']],'Early maximum guides follow displacement without doubling back');
assert.deepEqual(segments([ref,max,paired('Fracture',12,null)]),[['Reference','Maximum']],'Missing fracture force cannot fabricate an endpoint');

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
const high={...row,flexuralModulusScore:100,flexural:{...row.flexural,estimatedFlexuralModulusMPa:stat(6000,2,0)}};
assert.equal(integrations.values(high).flexuralModulusScore,100,'Use the exported capped modulus score');
assert.equal(integrations.values({...high,flexuralModulusScore:null}).flexuralModulusScore,null,'Missing exported scores stay missing');
assert.equal(integrations.values({...high,flexuralModulusScore:73}).flexuralModulusScore,73,'The browser never normalizes a second time');
const unknownEndpoint={...row,materialId:'UNKNOWN',flexural:{...row.flexural,behavior:{...row.flexural.behavior,fixtureMetadataKnown:false}}};
assert.deepEqual(Array.from(integrations.endpointRows([row,unknownEndpoint]),r=>r.materialId),['A'],'Unknown setup values never enter the automatic endpoint cohort');
assert.deepEqual(Array.from(integrations.endpointRows([row,{...row,materialId:'OTHER',flexural:{...row.flexural,behavior:{...row.flexural.behavior,comparisonKey:'OTHER'}}}])),[],'Price/scatter with multiple endpoint cohorts withhold incomparable values automatically');
assert.equal(integrations.value(row,'flexuralMaximumStress'),30);assert.equal(integrations.value(row,'flexuralStrength'),24);
assert.equal(integrations.values({...row,flexural:null}).flexuralModulusScore,null);
assert.equal(Object.hasOwn(integrations.values(row),'overallScore'),false,'Flexural details leave the exported eight-family Overall intact');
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
assert.ok(script.includes('data-flexural-profile="role-means"')&&script.includes('id="flexuralPicker"'));
assert.doesNotMatch(script,/flexuralSampleMode|fxState\.sample/,'Specimen selector is retired');
assert.doesNotMatch(script,/<polyline|bezier|smoothCurve|calculateModulus|calculateStress/,'No smoothed curve or JS engineering engine');
assert.doesNotMatch(script,/id="flexuralConfiguration"|function fxRenderConfigurations/,'Retired setup dropdown and handler are removed');
// Render new presentation paths with a minimal DOM fixture. This verifies control/data
// contracts only; it deliberately makes no screenshot, layout or browser-usability claim.
const host=()=>({innerHTML:'',textContent:'',hidden:false,value:'',isConnected:true,querySelectorAll:()=>[],scrollIntoView:()=>{},focus(){this.focusCalls=(this.focusCalls||0)+1;context.document.activeElement=this;}});
for(const id of ['flexuralBehaviorChart','flexuralBehaviorLegend','flexuralObservationTable','flexuralSelectionStatus','flexuralProducts',
 'flexuralSelectedCount','flexuralPickerHint','flexuralPickerToggle',
 'flexuralMaterialDetails','flexuralMaterialTitle','flexuralMaterialSummary','flexuralReferencePeakChart','flexuralWebsiteSection','flexuralCoverage',
 'flexuralBar-modulus','flexuralBar-stress35','flexuralBar-strength','flexuralBar-extendedPeak','flexuralBar-breakStrain','flexuralTooltip'])hosts[id]=host();
const missingForce=paired('Fracture',12,null,{validForProfile:false,validForDisplacementMarker:true});
const detailed=withProfile([mean('Modulus1',.55,6,2),mean('Modulus2',1.5,15,2),
 mean('Reference',5.97,18,1,{nominalStrainPercent:3.5,nominalStressMPa:10.8}),mean('Maximum',8,20,1)],
 [[m1,m2,ref,max,missingForce],[paired('Modulus1',.6,7),m2]]);
context.DATA.tensile=[detailed];vm.runInContext("fxState.detail='A';",context);
context.fxRefreshOptions();
const chart=()=>hosts.flexuralBehaviorChart.innerHTML;
const pointCount=()=>(chart().match(/<circle class="fx-point"/g)||[]).length;
assert.equal(pointCount(),4,'Two specimens yield one point per stage, with no force for the fracture');
assert.equal((chart().match(/data-fx-guide="role-means"/g)||[]).length,3);
assert.match(chart(),/0.55 mm · 6 N · Samples: 2/);
assert.match(hosts.flexuralObservationTable.innerHTML,/Recorded observations \(7\)/);
assert.match(hosts.flexuralObservationTable.innerHTML,/Fracture<\/td><td>12<\/td><td>N\/A/);
assert.doesNotMatch(chart()+hosts.flexuralObservationTable.innerHTML+hosts.flexuralBehaviorLegend.innerHTML,/<img/);
vm.runInContext("fxState.region='modulus';",context);context.fxRenderBehavior();
assert.equal(pointCount(),2,'Modulus region shows the two averaged stages');
vm.runInContext("fxState.region='reference';fxState.mode='strain';",context);context.fxRenderBehavior();
assert.equal(pointCount(),1);assert.match(chart(),/3.5 % · 10.8 MPa/);
context.DATA.tensile=[withProfile([mean('Modulus1',.5,5,1)],[[m1]])];context.fxRefreshOptions();
assert.match(chart(),/No averages in this region/,'Missing reference does not become a synthetic point');
vm.runInContext("fxState.region='full';fxState.mode='force';",context);
const six=Array.from({length:6},(_,i)=>({...detailed,materialId:String(i),label:'Filament '+i}));
const different={...detailed,materialId:'other',label:'Other fixture',flexural:{...detailed.flexural,
 behavior:{...detailed.flexural.behavior,comparisonKey:'OTHER'}}};
context.DATA.tensile=[different,...six,{materialId:'none',label:'Unmeasured'}];context.fxRefreshOptions();
const chosen=()=>Array.from(context.fxSelectedRows(),r=>r.materialId);
assert.deepEqual(chosen(),['0','1','2','3','4']);
assert.equal(pointCount(),20,'Five filaments give five mean series, not one series per specimen');
assert.equal((hosts.flexuralBehaviorLegend.innerHTML.match(/data-fx-remove=/g)||[]).length,5);
assert.match(hosts.flexuralProducts.innerHTML,/Unmeasured.*No paired measurements/);
context.fxSelect(['1','2','3','4','5','0']);assert.deepEqual(chosen(),['1','2','3','4','5']);
context.fxSelect(['5','other']);assert.deepEqual(chosen(),['1','2','3','4','5'],'Incompatible selection fails closed');
context.apply=rows=>rows.filter(r=>r.materialId==='3'||r.materialId==='5');
context.fxRefreshOptions();assert.deepEqual(chosen(),['3','5']);assert.equal(pointCount(),8);
assert.doesNotMatch(hosts.flexuralProducts.innerHTML,/Filament [0124]|Other fixture|Unmeasured/,'Main filters govern every choice');
context.fxSelect([]);context.fxRefreshOptions();assert.deepEqual(chosen(),[],'Intentional clear survives redraw');
assert.equal(pointCount(),0);context.apply=rows=>rows;context.DATA.tensile=[detailed];
vm.runInContext("fxState.automatic=true;",context);context.fxRefreshOptions();
context.fxDrawPaired([detailed]);assert.match(hosts.flexuralReferencePeakChart.innerHTML,/Samples:\s*3/);assert.match(hosts.flexuralReferencePeakChart.innerHTML,/Samples:\s*4/,'Paired comparison retains independent reference/peak populations');
for(const key of Object.keys(api.metrics)){hosts.flexuralExtendedMetric.value=key;context.fxRenderExtended();assert.ok(hosts.flexuralExtendedChart.innerHTML.length,'Every metric renders available/empty contract: '+key);}
context.fxRenderDetails();assert.match(hosts.flexuralMaterialSummary.innerHTML,/Samples:\s*3/);assert.doesNotMatch(hosts.flexuralMaterialSummary.innerHTML,/>A ·|n\s*=/,'Material details omit internal IDs and n shorthand');assert.doesNotMatch(hosts.flexuralMaterialSummary.innerHTML,/<img/);
vm.runInContext("fxState.search='not-a-real-product';",context);context.fxRenderProducts();assert.match(hosts.flexuralProducts.innerHTML,/No filaments/);
vm.runInContext("fxState.search='';fxState.region='full';",context);context.renderFlexuralWebsite();
assert.match(hosts.flexuralCoverage.textContent,/1 measured material/);
const internalOnly={...detailed,materialId:'MAT-PRIVATE-999',label:'Public product name'};
hosts.privateIdentity=host();context.fxDrawBars('privateIdentity',[internalOnly],'modulus');
assert.match(hosts.privateIdentity.innerHTML,/data-fx-material="MAT-PRIVATE-999"/,'Canonical identity stays in hidden action metadata');
assert.doesNotMatch(visibleText(hosts.privateIdentity.innerHTML),/MAT-PRIVATE-999|n\s*=/,'Public bar text does not expose internal identity or n shorthand');
assert.doesNotMatch(context.fxMetricTip(internalOnly,'modulus'),/MAT-PRIVATE-999|n\s*=/,'Public tooltip does not expose internal identity');
context.DATA.tensile=[internalOnly];vm.runInContext("fxState.detail='MAT-PRIVATE-999';",context);context.fxRenderDetails();context.fxRefreshOptions();
assert.doesNotMatch(visibleText(hosts.flexuralMaterialSummary.innerHTML),/MAT-PRIVATE-999|n\s*=/,'Public details omit internal identity and shorthand');
assert.doesNotMatch(visibleText(hosts.flexuralProducts.innerHTML),/MAT-PRIVATE-999/,'Product list omits database IDs');
context.DATA.tensile=[detailed];vm.runInContext("fxState.detail='A';",context);

context.document.body={};context.fxRefreshOptions();
const focusOrigin=host();context.document.activeElement=focusOrigin;context.fxOpenMaterial('A');
assert.equal(context.document.activeElement,hosts.flexuralMaterialTitle,'Keyboard drill-down focuses its material-detail heading');
const closeBody=script.match(/document\.getElementById\('flexuralCloseDetails'\)\.addEventListener\('click',\(\)=>\{([\s\S]*?)\}\);/)?.[1];
assert.ok(closeBody,'Owned close-details handler exists');vm.runInContext('(()=>{'+closeBody+'})()',context);
assert.equal(context.document.activeElement,focusOrigin,'Closing details returns focus to the surviving originating control');
context.document.activeElement=focusOrigin;context.fxOpenMaterial('A');focusOrigin.isConnected=false;vm.runInContext('(()=>{'+closeBody+'})()',context);
assert.equal(context.document.activeElement,hosts.flexuralPickerToggle,'Removed bar origin falls back to the visible Filaments menu, not a hidden detail control');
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
 assert.match(html,/id="flexuralPicker"/);assert.doesNotMatch(html,/id="flexuralSampleMode"/);
 let checkedMeans=0;
 for(const material of numeric){
  const b=material.flexural.behavior;
  if(!b.specimenDetailsPublished){assert.equal(b.meanPoints,null);continue;}
  for(const [mode,x,y] of [['force','displacementMm','forceN'],['strain','nominalStrainPercent','nominalStressMPa']]){
   const valid=b.specimens.flatMap(s=>s.points).filter(p=>p.validForProfile&&Number.isFinite(p[x])&&Number.isFinite(p[y]));
   const expected=new Set(valid.map(p=>p.role));
   const actual=api.meanPoints(material,mode);
   assert.equal(actual.length,expected.size,'One exported mean for each valid stage');
   for(const p of actual){
    assert.ok(expected.delete(p.role),'Each stage appears exactly once');
    const pairs=valid.filter(v=>v.role===p.role);
    assert.equal(p.n,pairs.length);
    for(const [coordinate,key] of [[p.x,x],[p.y,y]]){
     const mean=pairs.reduce((sum,v)=>sum+v[key],0)/pairs.length;
     assert.ok(Math.abs(coordinate-mean)<1e-8,'Both coordinates use the same valid specimens');
    }
    checkedMeans++;
   }
  }
 }
 console.log('Verified '+checkedMeans+' paired means and sample counts against generated specimen data.');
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
console.log('PASS: Flexural metrics, independent sample counts, SD, null and zero, paired means, filtered five-filament selection, guides, escaping, radar and bar geometry.');
