// Deterministic browser-logic contract. Visual layout/readability remains owner acceptance.
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const assert = require('node:assert/strict');
const source = fs.readFileSync(path.join(__dirname, '../App/FilamentDbApp/Services/Website/TorsionWebsitePresentationService.cs'), 'utf8');
const script = source.match(/const string script = """\r?\n([\s\S]*?)\r?\n""";/)?.[1];
assert.ok(script, 'Versioned torsion browser script exists');
let mode = 'samples', unlocked = 0, draws = [];
const elements = { chartMode: { get value() { return mode; } }, tensileChart: { closest: () => ({}) }, torsionChart: {}, torsionCount: {}, torsionShearChart: {}, torsionShearCount: {} };
const a = { materialId: 'A', label: '<Yellow & PLA>', manufacturer: 'Maker', upright: 0, flat: null,
  uprightErr: 0, uprightCvPercent: null, uprightSamples: 2, uprightConfidence: 2,
  uprightReadings: [0, 0, null, null, null], flatReadings: [null, null, null, null, null],
  flatSamples: 0, measuredDate: '2026-12-05', score: 0, referenceMaximumNm: 2, referencePolicyVersion: 'fixed2nm-v1', rawDetailsPublished: true,
  diameterMm:6, uprightNominalShearMpa:0, flatNominalShearMpa:null, uprightNominalShearSdMpa:0 };
const b = { ...a, materialId: 'B', label: 'B', upright: 2, flat: 4, score: 100, uprightReadings: [2, null, null, null, null], uprightNominalShearMpa:47.1570201753764, flatNominalShearMpa:94.3140403507528 };
const other = { ...a, materialId: 'C', manufacturer: 'Other', label: 'DO NOT INCLUDE' };
const context = {
  DATA: { torsion: [a, b, other, { ...a, materialId: 'MISSING', upright: null }] },
  $: id => elements[id], apply: rows => rows.filter(r => r.materialId !== 'C'),
  safeAvg: values => { const good = values.filter(v => v != null && Number.isFinite(v)); return good.length ? good.reduce((x, y) => x + y, 0) / good.length : null; },
  sortValue: row => row.upright ?? row.flat ?? 0,
  fmt: value => String(value), esc: value => String(value).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'),
  lockedTooltipElement: { closest: selector => selector === '#torsionChart' },
  unlockTooltip: () => { unlocked++; },
  drawHorizontalMetrics: (id, rows, series) => draws.push({ id, rows, series })
};
vm.createContext(context); vm.runInContext(script, context);
let tip = context.torsionMeasurementTip(a, 0, 'upright', [a, b, other]);
assert.match(tip, /Upright peak torque: 0 N·m/);
assert.match(tip, /&lt;Yellow &amp; PLA&gt; · A/);
assert.match(tip, /Measured date: 2026-12-05/);
assert.match(tip, /samples 2 \/ 5/);
assert.match(tip, /CV N\/A/);
assert.match(tip, /1: 0 N·m; 2: 0 N·m; 3: not measured/);
assert.match(tip, /Flat printed specimens — mean N\/A/);
assert.doesNotMatch(tip, /<Yellow| · B/);
const restricted = context.torsionMeasurementTip({ ...a, rawDetailsPublished: false, uprightReadings: null }, 0, 'upright', [a]);
assert.match(restricted, /not approved for public detail publication/);
assert.doesNotMatch(restricted, /1: 0 N·m/);
context.renderTorsionChart();
assert.equal(unlocked, 1);
assert.equal(draws[0].rows.length, 2, 'Missing/filtered readings do not create measured bars');
assert.equal(draws[0].rows[1].upright, 0, 'Measured zero remains available');
assert.equal(draws[0].series.length, 2, 'Two print orientations are drawn');
assert.equal(draws[1].id,'torsionShearChart');
assert.equal(draws[1].rows.length,2);
assert.equal(draws[1].series[0].unit,'MPa');
assert.equal(draws[1].rows[0].upright,b.uprightNominalShearMpa);
assert.equal(draws[1].rows[1].upright,0);
assert.match(tip,/assumed solid diameter 6 mm/);
assert.match(context.torsionStressTip(b,b.uprightNominalShearMpa,'upright',[a,b]),/47.1570201753764 MPa/);
const sameLabel={...b,label:a.label};
const identified=context.torsionStressTip(sameLabel,sameLabel.uprightNominalShearMpa,'upright',[a,sameLabel]);
assert.match(identified,/ · B/); assert.match(identified,/Upright peak torque: 2 N·m/);
assert.doesNotMatch(identified,/ · A/);
mode = 'manufacturer';
const grouped = context.torsionChartRows([a, b]);
assert.equal(grouped[0].upright, 1);
assert.equal(grouped[0].flat, 4, 'Missing orientation does not contribute zero');
assert.equal(grouped[0].uprightErr, null, 'Group does not invent pooled specimen deviation');
tip = context.torsionMeasurementTip(grouped[0], 1, 'upright', [a, b, other]);
assert.match(tip, /no pooled specimen SD, CV or sample count/);
assert.match(tip, / · A/); assert.match(tip, / · B/); assert.doesNotMatch(tip, /DO NOT INCLUDE/);
console.log('PASS: torsion click evidence, escaping, 5-slot blanks/zero, independent orientations, filtered groups and stale-pin release');
