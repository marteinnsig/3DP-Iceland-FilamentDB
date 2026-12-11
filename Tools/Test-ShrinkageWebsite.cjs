// Deterministic browser/data contracts. Layout and owner keyboard acceptance stay manual.
// No private template, database, browser, network or owner profile is required.
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const root = path.resolve(__dirname, '..');
const source = fs.readFileSync(path.join(root, 'App/FilamentDbApp/Services/Website/ShrinkageWebsitePresentationService.cs'), 'utf8');
const pendulum = fs.readFileSync(path.join(root, 'App/FilamentDbApp/Services/Website/PendulumWebsitePresentationService.cs'), 'utf8');
const rawScript = text => text.match(/const string script = """\r?\n([\s\S]*?)\r?\n""";/)?.[1];
const script = rawScript(source);
assert.ok(script, 'Owned Shrinkage script is present');
const pairRegion = source.slice(source.indexOf('var replacements ='), source.indexOf('foreach (var (oldValue'));
const literals = [...pairRegion.matchAll(/\("((?:\\.|[^"\\])*)", "((?:\\.|[^"\\])*)"\)/g)]
  .map(match => [JSON.parse('"' + match[1] + '"'), JSON.parse('"' + match[2] + '"')]);
assert.equal(literals.length, 7, 'All governed transform literal pairs are exercised');
const migration = source.match(/html = html\.Replace\("((?:\\.|[^"\\])*)",\s*"((?:\\.|[^"\\])*)", StringComparison\.Ordinal\);/);
assert.ok(migration, 'Prior draft migration is explicit');
const migrationValues = migration.slice(1).map(value => JSON.parse('"' + value + '"'));

// Exercise production literals, not a reimplemented chart. This shell models the
// supported template boundaries; canonicalScoreRows itself comes from its owning service.
let canonical = rawScript(pendulum).split('function renderPendulumCharts(){')[0];
canonical = canonical.replace("'legacyImpactRadarPercent'];", "'legacyImpactRadarPercent','torsionScore'];");
const template = `<head></head><script>
${canonical}
function advancedRows(){
 const canonicalScores=new Map(canonicalScoreRows().map(r=>[r.label,r]));
 const base=aggregateGrouped(apply(DATA.tensile)).map(ref=>{
   const label=ref.label;
   return {label,tensileMean:null,torsionMean:ref.torsionMeanNm??null,};
 }).filter(r=>r.tensileMean!=null||r.torsionMean!=null);
 return base.map(r=>({...r,...canonicalScores.get(r.label)}));
}
function profileAverageRow(group){return {
   torsionScore:avg(group.map(x=>x.torsionScore)),
};}
function radarMetrics(row){const metricValue=v=>v??null;return [
 ['Torsion',metricValue(row.torsionScore)]
];}
function renderProfile(selected,target){
 attachTips('performanceProfileChart');
}
function renderAll(){}
</script>`;
function applyTemplate(html) {
  html = html.replace(/<script id="shrinkagePresentation">[\s\S]*?<\/script>\s*/g, '')
    .replace(/<style id="shrinkageTooltipLayer">[\s\S]*?<\/style>\s*/g, '')
    .replaceAll(...migrationValues);
  for (const [oldValue, newValue] of literals) {
    if (html.includes(newValue)) continue;
    assert.ok(html.includes(oldValue), 'Supported template boundary: ' + oldValue);
    html = html.replaceAll(oldValue, newValue);
  }
  assert.ok(html.includes('</head>'));
  return html.replaceAll('</head>', script + '\n</head>');
}
const rendered = applyTemplate(template);
assert.equal(applyTemplate(rendered), rendered, 'Owned script/style upgrades are idempotent');
assert.equal(applyTemplate(rendered.replaceAll(migrationValues[1], migrationValues[0])), rendered, 'Old grouped source is upgraded');
assert.equal([...rendered.matchAll(/id="shrinkagePresentation"/g)].length, 1);
assert.equal([...rendered.matchAll(/id="shrinkageTooltipLayer"/g)].length, 1);
assert.match(rendered, /max-height:70vh/);
assert.match(rendered, /overflow-y:auto/);
assert.match(rendered, /pointer-events:auto/);
const blocks = [...rendered.matchAll(/<script\b[^>]*>([\s\S]*?)<\/script>/g)].map(match => match[1]);
blocks.forEach(block => new vm.Script(block));

let mode = 'samples', draws = [], unlocks = 0;
const elements = { chartMode: { get value() { return mode; } }, tensileChart: { closest: () => ({}) }, shrinkageChart: {}, shrinkageCount: {} };
const a = { materialId: 'A', label: '<A & zero>', manufacturer: 'Maker', value: 0, standardDeviation: 0,
  cvPercent: null, samples: 5, confidence: 5, score: 100, shrinkageMeanPercent: 0, shrinkageScore: 100 };
const b = { ...a, materialId: 'B', label: 'B', value: 1.25, standardDeviation: 0.2, cvPercent: 16,
  shrinkageMeanPercent: 1.25, shrinkageScore: 50, score: 50 };
const missing = { ...a, materialId: 'MISSING', label: 'Missing', value: null, shrinkageMeanPercent: null, shrinkageScore: null };
const filtered = { ...b, materialId: 'OTHER', label: 'FILTERED MATERIAL', manufacturer: 'Other' };
const average = values => { const present = values.filter(value => typeof value === 'number' && Number.isFinite(value));
  return present.length ? present.reduce((a, b) => a + b, 0) / present.length : null; };
const context = {
  DATA: { tensile: [a, b, missing, filtered], shrinkage: [a, b, missing, filtered] },
  $: id => elements[id], apply: rows => rows.filter(row => row.materialId !== 'OTHER'), safeAvg: average, avg: average,
  // Real grouped template rows have a fixed shape and omit common shrinkage fields.
  aggregateGrouped: rows => mode === 'samples' ? rows : [{ label: 'Maker average', upright: null, flat: null }],
  fmt: value => String(value), esc: value => String(value).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'),
  lockedTooltipElement: { closest: selector => selector === '#shrinkageChart' }, unlockTooltip: () => { unlocks++; },
  drawHorizontalMetrics: (id, rows, series) => draws.push({ id, rows, series }), attachTips: () => {}
};
vm.createContext(context);
blocks.forEach(block => vm.runInContext(block, context));
context.renderShrinkageChart();
assert.equal(draws[0].rows.length, 2, 'Missing/filtered results create no bars');
assert.equal(draws[0].rows[0].value, 0, 'Measured zero remains the first ascending bar');
assert.equal(elements.shrinkageCount.textContent, '2 measured materials');
assert.equal(draws[0].series[0].err, 'standardDeviation');
assert.equal(unlocks, 1);
let tip = draws[0].series[0].tip(a, 0);
assert.match(tip, /&lt;A &amp; zero&gt;/);
assert.match(tip, /CV N\/A/);
assert.match(tip, /n=5\/5/);
assert.match(tip, /confidence 5\/10/);
assert.doesNotMatch(tip, /<A|FILTERED MATERIAL/);
assert.equal(context.radarMetrics({ shrinkageScore: 0 })[1][1], 0, 'Measured worst score remains zero');
assert.equal(context.radarMetrics({})[1][1], null, 'Missing score remains absent');
mode = 'manufacturer';
context.renderShrinkageChart();
assert.equal(draws[1].rows.length, 1);
assert.equal(draws[1].rows[0].value, 0.625, 'Group means omit missing results');
assert.equal(draws[1].rows[0].standardDeviation, null, 'Group invents no pooled SD');
tip = draws[1].series[0].tip(draws[1].rows[0], 0.625);
assert.match(tip, /separate constituent statistics/);
assert.match(tip, / · A/); assert.match(tip, / · B/);
assert.doesNotMatch(tip, /FILTERED MATERIAL| · MISSING/);
const cohort = context.advancedRows();
assert.equal(cohort.length, 1, 'Shrinkage-only grouped cohort survives the pre-score filter');
assert.equal(cohort[0].shrinkageMeanPercent, 0.625);
assert.equal(cohort[0].shrinkageScore, 75);
assert.equal(context.profileAverageRow([a, b, missing]).shrinkageScore, 75);

const baseScript = fs.readFileSync(path.join(root, 'App/FilamentDbApp/Assets/Website/BaseMaterialsWebsite.js'), 'utf8');
const baseContext = { document: { readyState: 'loading', addEventListener: () => {} } };
vm.createContext(baseContext); vm.runInContext(baseScript, baseContext);
const summary = baseContext.baseMaterialMeasurementRows({ shrinkage: [a, b, missing, filtered].map(row => ({ ...row, type: row.materialId === 'OTHER' ? 'PET' : 'PLA' })) }, 'PLA')
  .find(row => row.label.startsWith('Linear print shrinkage'));
assert.deepEqual(JSON.parse(JSON.stringify(summary.stats)), { mean: 0.625, min: 0, max: 1.25, count: 2 });
console.log('PASS: Shrinkage template literal boundaries, owned refresh/idempotence, stale upgrade, JavaScript syntax, zero/missing/filter/group statistics, tooltip escaping, grouped-only radar and Base Materials');
