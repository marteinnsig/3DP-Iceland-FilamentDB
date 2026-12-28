// Deterministic browser-logic checks; visual acceptance remains an owner test.
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const source = fs.readFileSync(path.join(__dirname, '../App/FilamentDbApp/Services/Website/PendulumWebsitePresentationService.cs'), 'utf8');
const script = source.match(/const string Script = """\r?\n([\s\S]*?)\r?\n""";/)?.[1];
assert.ok(script, 'Versioned website script boundary must exist');
let mode = 'samples', unlocked = 0, draws = [];
const elements = {
  chartMode: { get value() { return mode; } },
  stiffnessChart: { closest: () => ({ before: section => inserted.push(section.innerHTML) }) },
  impactChart: { closest: () => assert.fail('Modern impact charts must stay above the historical comparison') },
  izodCount: {}, charpyCount: {}
};
const inserted = [];
const a = { materialId: 'A', label: '<Yellow & PLA>', manufacturer: 'Maker', value: 0,
  measurementEvidence: 'Izod Impact Strength · 2026-11-05\nMean 0 kJ/m²\n<script>private-looking text</script>' };
const b = { ...a, materialId: 'B', value: 2, measurementEvidence: 'Independent B statistics' };
const other = { ...a, materialId: 'C', manufacturer: 'Other', measurementEvidence: 'OTHER MATERIAL' };
const context = {
  document: { createElement: () => ({}) },
  DATA: { izod: [a, b, other, { ...a, materialId: 'MISSING', value: null }], charpy: [] },
  $: id => elements[id], apply: rows => rows.filter(r => r.materialId !== 'C'),
  aggregateSingle: rows => mode === 'samples' ? rows : [{ label: 'Maker average', value: 1 }],
  fmt: value => String(value),
  esc: value => String(value).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'),
  lockedTooltipElement: { closest: selector => selector === '#izodChart,#charpyChart' },
  unlockTooltip: () => { unlocked++; },
  drawHorizontalMetrics: (id, rows, series) => draws.push({ id, rows, tip: series[0].tip })
};
vm.createContext(context);
vm.runInContext(script, context);
let tip = context.pendulumMeasurementTip(a, 0, 'Izod', [a, b, other]);
assert.match(tip, /Izod: 0 kJ\/m²/);
assert.match(tip, /&lt;Yellow &amp; PLA&gt; · A/);
assert.match(tip, /2026-11-05<br>Mean 0/);
assert.doesNotMatch(tip, /<script>|Independent B/);
mode = 'manufacturer';
tip = context.pendulumMeasurementTip({ label: 'Maker average' }, 1, 'Izod', [a, b, other]);
assert.match(tip, /not pooled specimen statistics/);
assert.match(tip, / · A/);
assert.match(tip, / · B/);
assert.doesNotMatch(tip, /OTHER MATERIAL/);
mode = 'samples';
context.renderPendulumCharts();
assert.equal(inserted.length, 2);
assert.match(inserted[0], /id="izodChart"/);
assert.match(inserted[1], /id="charpyChart"/);
assert.equal(unlocked, 1, 'Filter redraw must release a detached pinned pendulum bar');
assert.equal(draws[0].rows.length, 2, 'Filtered/missing materials must not become measured bars');
assert.equal(draws[0].rows[1].value, 0, 'A measured zero remains available');
assert.doesNotMatch(draws[0].tip(draws[0].rows[1], 0), /Independent B/);
const fallback = context.pendulumMeasurementTip({ label: 'No detail' }, 1, 'Charpy', []);
assert.match(fallback, /Saved measurement details unavailable/);
assert.match(fallback, /standard conformity unverified/);

const policy = 'engineering-score-v3-available-weight';
const chartSource = fs.readFileSync(path.join(__dirname, '../App/FilamentDbApp/Assets/Website/HorizontalBarCharts.js'), 'utf8');
const renderCombined = chartSource.match(/\/\/ BEGIN renderCombined\s*([\s\S]*?)\/\/ END renderCombined/)[1];
const combinedRows = source.match(/"(function combinedRows\(\)\{[^"\n]+\})\\n"/)[1];
const completeRow = { manufacturer:'Maker', scorePolicyVersion:policy, isOverallComparable:true, measuredWeightPercent:100, scoreCoverage:'Measured weight: 100%',
  tensileScore:80, stiffnessScore:78, layerAdhesionScore:60, consistencyScore:92, impactFamilyScore:50, izodScore:40, charpyScore:60,
  flexuralModulusScore:90, torsionScore:0, shrinkageScore:30, overallScore:63.6 };
// Exercise both score-key extensions from the real sequential template transforms.
let canonical = script.slice(0, script.indexOf('function renderPendulumCharts()'));
for (const name of ['Torsion', 'Shrinkage']) {
  const transform = fs.readFileSync(path.join(__dirname, '../App/FilamentDbApp/Services/Website/' + name + 'WebsitePresentationService.cs'), 'utf8');
  const [, from, to] = transform.match(/\("('layerAdhesionScore'[^"]+)", "([^"]+)"\)/);
  assert.ok(canonical.includes(from));
  canonical = canonical.replace(from, to);
}
function checkOverall(functions) {
  const elements = { chartMode:{ value:'samples' }, combinedCount:{} };
  // Deliberately supply one different score to ensure the chart uses the exported value as-is.
  const scored = { ...completeRow, label:'<A>', overallScore:23, marketingName:'<probe>' };
  const zero = { manufacturer:'Maker', scorePolicyVersion:policy, isOverallComparable:true, label:'Zero', overallScore:0,
    measuredWeightPercent:7, scoreCoverage:'Measured weight: 7%', izodScore:0 };
  const partial = { ...zero, label:'Charpy only', overallScore:70, izodScore:null, charpyScore:70 };
  const missing = { manufacturer:'Maker', scorePolicyVersion:policy, label:'No scores', overallScore:null,
    measuredWeightPercent:0, isOverallComparable:false };
  let drawn, tip;
  const isolated = {
    DATA:{ tensile:[scored,zero,partial,missing] }, $:id=>elements[id], esc:context.esc, fmt:String, apply:rows=>rows.filter(r=>!r.hidden),
    safeAvg:values=>{const valid=values.filter(Number.isFinite);return valid.length?valid.reduce((a,b)=>a+b,0)/valid.length:null;},
    drawHorizontalMetrics: (id, rows, series, maximum) => {
      assert.equal(id,'combinedChart');assert.equal(maximum,100);drawn=rows;tip=series[0].tip;
    }
  };
  vm.createContext(isolated);vm.runInContext(functions,isolated);
  isolated.renderCombined();
  assert.deepEqual(Array.from(drawn,r=>r.value),[70,23,0]);
  assert.match(elements.combinedCount.textContent,/3 filaments ranked/);
  assert.equal(drawn[0].label,'Charpy only');
  assert.equal(drawn[0].weightLabel,'7%');
  assert.match(tip(drawn[0],70),/Measured weight: 7%.*Izod \(7%\) · N\/A.*Charpy \(7%\) · 70/);
  const text=tip(drawn[1],drawn[1].value);
  for(const item of ['&lt;A&gt;','&lt;probe&gt;','Overall score: 23 / 100','Torsion (14%) · 0','Flexural modulus (14%) · 90',
    'Izod (7%) · 40','Charpy (7%) · 60','Shrinkage (2%) · 30',policy])assert.ok(text.includes(item),item);
  assert.equal(text.split('(14%)').length-1,6);
  assert.doesNotMatch(text,/Legacy Impact|Thermal|NaN|undefined/);
  elements.chartMode.value='manufacturer';
  isolated.renderCombined();
  assert.equal(drawn.length,1);
  assert.equal(drawn[0].value,31);
  assert.equal(drawn[0].measuredWeightPercent,38);
  assert.equal(drawn[0].weightLabel,'38%');
  assert.match(tip(drawn[0],31),/3\/4 filaments scored/);
  partial.hidden=true;isolated.renderCombined();
  assert.equal(drawn[0].value,11.5);
  assert.equal(drawn[0].measuredWeightPercent,53.5);
  assert.equal(drawn[0].flexuralModulusScore,90);
  assert.equal(drawn[0].torsionScore,0);
  assert.equal(drawn[0].shrinkageScore,30);
  scored.hidden=true;zero.hidden=true;isolated.renderCombined();
  assert.equal(drawn.length,0,'A group with no scored members has no ranking');
}
checkOverall([canonical,combinedRows,renderCombined].join('\n'));
const priceGuard = source.match(/\.Replace\("Number\(r\.overallScore\)>=0", "([^"]+)"/)[1];
function checkPrices(test) {
  const eligible=vm.runInNewContext('r=>'+test);
  for(const val of [null,undefined,NaN,Infinity,'',-1])assert.equal(eligible({overallScore:val}),false);
  for(const val of [0,1,100])assert.equal(eligible({overallScore:val}),true);
}
checkPrices(priceGuard);
function checkComparisons(metricValueFor) {
  const item={tensile:{flat:60,upright:40,overallScore:0,isOverallComparable:true},impact:{flat:92,upright:88}};
  assert.equal(metricValueFor(item,'overall'),0);
  item.tensile.overallScore=72;
  assert.equal(metricValueFor(item,'overall'),72);
  item.tensile.isOverallComparable=false;
  assert.equal(metricValueFor(item,'overall'),null);
  assert.equal(metricValueFor({impact:item.impact},'overall'),null);
}
const comparisonGetter=source.match(/const string score = "([^"]+)"/)[1];
checkComparisons(vm.runInNewContext('row=>{'+comparisonGetter+'}'));
console.log('PASS: exported Overall, measured weights, partial groups, independent Izod and Charpy, real zeros and Value Index');
if (process.argv[2]) {
  const html = fs.readFileSync(process.argv[2], 'utf8');
  const weightLabel = html.match(/<text\b[^>]*class="measured-weight"[^>]*>/)?.[0];
  assert.ok(weightLabel, 'Expected measured weight labels in the rating chart');
  assert.doesNotMatch(weightLabel, /\sstyle\s*=/i, 'The website CSP blocks inline styling on weight labels');
  const colors = html.indexOf('id="colorCompareChart"');
  const history = html.indexOf('<h2>Legacy Impact — historical comparison</h2>');
  const impact = html.indexOf('id="impactChart"');
  const pricing = html.indexOf('<section id="portalPagePricing"');
  assert.ok(colors > 0 && colors < history && history < impact && impact < pricing);
  assert.equal(html.lastIndexOf('id="impactChart"'), impact);
  assert.doesNotMatch(html.slice(impact, pricing), /<section\b/);
  const overall = html.slice(html.indexOf('<h2>Overall combined strength rating</h2>'), html.indexOf('id="combinedChart"'));
  assert.match(overall, /14% each.*torsion and flexural modulus, 7% each for Izod and Charpy, and 2% for shrinkage/);
  assert.match(overall, /divided by the measured weight/);
  assert.ok(!/all eight score families|complete profiles; Overall requires|both impact methods are required/i.test(html),'Strict coverage requirement removed');
  assert.ok(!/Combines Upright \+ Flat from tensile and impact|Combined rating from tensile strength and impact resistance|Overall uses five equally|Overall requires all five|Torsion is a radar axis and remains outside Overall|Outside Overall and Consistency|Flexural does not change Overall|New metrics do not change Overall|Number\(r\.overallScore\)>=0/.test(html),'No retired formula or null-as-zero pricing');
  checkOverall([
    html.match(/function canonicalScoreRows\(\)\{[\s\S]*?(?=function renderPendulumCharts\()/)[0],
    html.match(/function combinedRows\(\)\{[\s\S]*?(?=function cvPartsFromRows\()/)[0]
  ].join('\n'));
  const pricedEligibility=html.match(/const validValue=priced\.filter\(r=>(.*?)\);/)[1];
  checkPrices(pricedEligibility);
  assert.ok(html.includes('r.valueIndex=(Number(r.msrpUsdPerKg)>0&&'+pricedEligibility+'&&maxValue>0)'));
  checkComparisons(vm.runInNewContext(html.match(/function metricValueFor\(row,metric\)\{[\s\S]*?(?=function metricUnit\()/)[0]+'\nmetricValueFor'));
  const data = JSON.parse(html.match(/const DATA\s*=\s*(\{.*?\});/s)[1]);
  for (const row of data.tensile || []) {
    const {tensileScore, stiffnessScore, consistencyScore, layerAdhesionScore, izodScore, charpyScore, flexuralModulusScore, torsionScore, shrinkageScore} = row;
    const equal = [tensileScore,stiffnessScore,consistencyScore,layerAdhesionScore,torsionScore,flexuralModulusScore];
    const terms=[...equal.map(v=>[v,14]),[izodScore,7],[charpyScore,7],[shrinkageScore,2]]
      .filter(([v])=>Number.isFinite(v)&&v>=0&&v<=100);
    const weight=terms.reduce((total,[,w])=>total+w,0);
    assert.equal(row.scorePolicyVersion,policy);
    const stat=row.flexural?.estimatedFlexuralModulusMPa;
    if(stat?.validSpecimenCount>0&&Number.isFinite(stat.mean))
      assert.ok(Number.isFinite(flexuralModulusScore)&&Math.abs(flexuralModulusScore-Math.min(100,Math.max(0,stat.mean/5000*100)))<1e-9,row.materialId);
    assert.equal(row.measuredWeightPercent,weight,row.materialId);
    assert.equal(row.isOverallComparable, weight>0);
    if (weight>0) {
      const expected = terms.reduce((total,[v,w])=>total+v*w,0)/weight;
      assert.ok(Number.isFinite(row.overallScore) && Math.abs(row.overallScore - expected) < 1e-9);
    } else assert.equal(row.overallScore, null);
  }
  const definition = html.match(/function radarSvg\(row,subtitle\)\{[\s\S]*?(?=function renderPerformanceProfile\()/)?.[0];
  assert.ok(definition);
  assert.doesNotMatch(html, /Legacy Impact %|% of legacy rig capacity|Its radar axis shows/);
  const radar = vm.runInNewContext(definition + '\nradarSvg', {
    esc: context.esc, fmt: String, flexuralIntegrationProfileSelectionUnique: () => true
  });
  const scores = { label: 'Probe', tensileScore: 0, izodScore: 10, charpyScore: 20, stiffnessScore: 30,
    thermalScore: 40, layerAdhesionScore: 50, consistencyScore: 60, torsionScore: 70, shrinkageScore: 80,
    flexuralModulusScore: 90, legacyImpactRadarPercent: 99 };
  const rendered = radar(scores, 'Selected filament');
  assert.equal((rendered.match(/<line /g) || []).length, 10);
  assert.equal((rendered.match(/<circle /g) || []).length, 10);
  for (const name of ['Tensile','Izod','Charpy','Stiffness','Thermal','Layer adhesion','Consistency','Torsion','Shrinkage','Flexural modulus'])
    assert.ok(rendered.includes('>' + name + '</text>'), name);
  assert.doesNotMatch(rendered, /Legacy Impact|99 \/ 100|NaN/);
  const missing = radar({ ...scores, izodScore: null, groupCount: 2 }, 'Group');
  assert.equal((missing.match(/<circle /g) || []).length, 9);
  assert.match(missing, /Tensile: 0 \/ 100/);
  assert.doesNotMatch(missing, /Izod:|Legacy Impact|NaN/);
  console.log('PASS: ten website axes, historical comparison last, missing scores and real zero');
}
console.log('PASS: method chart order, tooltip escaping, MaterialID identity, separate group members, filters, null/zero and stale-pin dismissal');
