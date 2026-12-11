// Run against a prepared main page; no browser, database or remote mutations.
const fs = require('node:fs'), vm = require('node:vm'), assert = require('node:assert/strict');
const html = fs.readFileSync(process.argv[2], 'utf8');
const before = fs.readFileSync(process.argv[3], 'utf8');
const data = text => JSON.parse(text.match(/const DATA\s*=\s*(\{.*?\});/s)[1]);
assert.deepEqual(data(html), data(before), 'Complete public DATA remains unchanged');
function fn(name, next) { return html.slice(html.indexOf('function '+name+'('), html.indexOf('function '+next+'(')); }
let mode = 'samples', draws = [], counts = [], inputs = [];
const elements = {chartMode:{get value(){return mode;}}};
const mean = a => a.reduce((s,v)=>s+v,0)/a.length;
const group = (rows, keys) => {
  inputs.push(rows);
  if(mode==='samples') return rows;
  const out = new Map();
  for(const row of rows){ if(!out.has(row.brand))out.set(row.brand,[]);out.get(row.brand).push(row); }
  return [...out].map(([label,items])=>Object.fromEntries([['label',label],['sampleCount',items.length],...keys.map(k=>{const a=items.map(r=>r[k]).filter(Number.isFinite);return [k,a.length?mean(a):null];})]));
};
const context = {$:id=>elements[id]??={}, apply:r=>r.filter(x=>!x.excluded),
 aggregateGrouped:r=>group(r,['flat','upright']), aggregateSingle:r=>group(r,['value']),
 sortValue:r=>r.flat??r.upright??0, updateMethodLink:(...a)=>counts.push(a),
 rankMap:()=>new Map(), drawHorizontalMetrics:(id,rows)=>draws.push(rows)};
vm.createContext(context);
vm.runInContext(fn('renderGrouped','renderSingle')+fn('renderSingle','rowScore'),context);
const missing={label:'MISSING',brand:'Empty',flat:null,upright:null,value:null};
const zero={label:'ZERO',brand:'Measured',flat:0,upright:null,value:0};
const one={label:'ONE',brand:'Measured',flat:null,upright:4,value:4};
const invalid={label:'INVALID',brand:'Empty',flat:NaN,upright:Infinity,value:NaN};
const rows=[missing,zero,one,invalid,{...one,label:'FILTERED',excluded:true}];
for(mode of ['samples','brand']){
 context.renderGrouped('tensileChart','tensileCount',rows,'MPa');
 context.renderSingle('stiffnessChart','stiffnessCount',rows,'MPa');
 for(const selected of inputs.splice(0))assert.deepEqual(Array.from(selected,r=>r.label).sort(),['ONE','ZERO']);
 for(const selected of draws.splice(0)){
   assert.equal(selected.length,mode==='samples'?2:1);
   if(mode==='brand') assert.equal(selected[0].sampleCount,2,'Missing members cannot inflate group count');
 }
}
assert.ok(counts.every(c=>c[2]===3),'Total counts include measured rows before user filters');
// Test the actual geometry guard: missing rows must not produce labels or height slots.
context.fmt=String;context.esc=String;context.attachTips=()=>{};
const host={clientWidth:1000,querySelectorAll:()=>[]};elements.geometry=host;
vm.runInContext(fn('drawHorizontalMetrics','renderGrouped'),context);
context.drawHorizontalMetrics('geometry',rows,[{key:'value',tip:r=>r.label,color:'red'}]);
assert.doesNotMatch(host.innerHTML,/MISSING|INVALID/);
assert.match(host.innerHTML,/ZERO/);
// Existing method-specific and comparison charts must retain their measured-row guards.
assert.match(html,/const source=apply\(DATA\[method\]\|\|\[\]\)\.filter\(r=>r.value!=null&&isFinite\(r.value\)\)/);
assert.match(html,/function renderHorizontalBar[^\n]*\n rows=rows.filter/);
assert.ok((html.match(/rows=rows.filter\(r=>r.value!=null&&isFinite\(r.value\)\)/g)||[]).length>=2);
console.log('PASS: unchanged DATA; missing/nonfinite rows; real zero; one orientation; filters; group membership/counts; geometry; method/comparison guards');
