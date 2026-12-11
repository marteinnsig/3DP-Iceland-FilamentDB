// Executes the real Flexible draw/tooltip code without browser or source-data access.
// Visual hover/pin acceptance remains an owner/browser check.
const fs = require('node:fs'), path = require('node:path'), vm = require('node:vm');
const assert = require('node:assert/strict');
const html = fs.readFileSync(path.join(__dirname, '../App/FilamentDbApp/Assets/Website/FlexibleTestingPortal.html'), 'utf8');
let script = html.match(/<script id="flexibleTestingScript">([\s\S]*?)<\/script>/)[1];
script = script.replace('__FLEXIBLE_DATA__', '[]').replace('window.renderFlexibleTesting=render;',
  'window.testFlexibleDraw=draw;window.testFlexibleTooltip=tooltip;window.renderFlexibleTesting=render;');
class Node {
  constructor(tag) { this.tag = tag; this.attributes = {}; this.children = []; this.dataset = {}; this.events = {}; }
  setAttribute(key, value) { this.attributes[key] = String(value); }
  append(...nodes) { this.children.push(...nodes); }
  addEventListener(type, callback) { this.events[type] = callback; }
  getBoundingClientRect() { return { x: 10, y: 20, width: 100, height: 26 }; }
  dispatchEvent(event) { this.dispatched = event; }
}
let unlocked = 0;
const context = { Intl, window: {}, unlockTooltip: () => unlocked++, MouseEvent: class {
  constructor(type, args) { this.type = type; Object.assign(this, args); }
}, document: {
  readyState: 'loading', addEventListener() {}, getElementById: () => ({clientWidth: 1100}),
  createElement: tag => tag === 'canvas' ? {getContext: () => ({measureText: s => ({width: s.length * 9})})} : new Node(tag),
  createElementNS: (_, tag) => new Node(tag)
}};
vm.createContext(context); vm.runInContext(script, context);
const measured = { label: '<TPU & Air>', metric: 'Apparent Compressive Stress at 20% Strain',
  condition: '10 s hold · 2 mm displacement · cycle 1', unit: 'MPa', mean: 0,
  specimenCount: 10, standardDeviation: 0, coefficientOfVariation: 0 };
const card = context.window.testFlexibleDraw([measured, {...measured, mean: 1.5, label: 'Second'},
  {...measured, mean: null, label: 'MISSING'}]);
const walk = node => [node, ...(node.children || []).flatMap(walk)];
const nodes = walk(card), bars = nodes.filter(n => n.tag === 'rect' && n.attributes.class === 'bar');
assert.equal(bars.length, 2, 'Measured zero remains a bar; missing result does not');
assert.equal(nodes.filter(n => n.tag === 'title' || 'title' in n.attributes).length, 0,
  'No native delayed tooltip is attached to a bar or ancestor');
const bar = bars.find(n => n.attributes['aria-label'].startsWith(measured.label));
assert.match(bar.attributes['aria-label'], /mean 0 MPa.*n 10.*sample SD 0.*CV 0 percent/,
  'Accessible measurement identity and statistics remain');
assert.match(bar.dataset.tip, /&lt;TPU &amp; Air&gt;/);
assert.match(bar.dataset.tip, /Specimens n: 10/);
assert.match(bar.dataset.tip, /Sample SD: 0 MPa/);
assert.match(bar.dataset.tip, /CV: 0%/);
for (const key of ['Enter', ' ']) {
  let prevented = false;
  bar.events.keydown({ key, preventDefault: () => {prevented = true;} });
  assert.ok(prevented); assert.equal(bar.dispatched.type, 'click');
  assert.equal(bar.dispatched.bubbles, true, 'Shared pinned-tooltip click path remains');
}
bar.events.keydown({key: 'Escape'}); assert.equal(unlocked, 1);
const shore = context.window.testFlexibleTooltip({...measured, unit: 'Shore A', shoreSpecimens: [
  {specimenNumber: 1, readingCount: 5, mean: 63.8, standardDeviation: 1, coefficientOfVariation: 1.5}
]});
assert.match(shore, /Within-specimen location statistics/);
assert.match(shore, /Specimen 1: 5 readings/);
assert.ok(html.includes("attachTips(chart.id)"), 'Render still registers the shared hover/pin tooltip handler');
console.log('PASS: no native SVG tooltip; accessible label and custom escaped stats retained; zero/missing, keyboard pin/close and Shore details preserved');
