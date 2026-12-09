// Public summary presentation contracts; no owner data or publication access.
const fs=require('node:fs'),vm=require('node:vm'),assert=require('node:assert/strict'),path=require('node:path');
const script=fs.readFileSync(path.join(__dirname,'../App/FilamentDbApp/Assets/Website/BaseMaterialsWebsite.js'),'utf8');
const context={document:{querySelectorAll:()=>[],getElementById:()=>null}};
vm.createContext(context);vm.runInContext(script,context);
const rows=[{materialId:'A',type:'PLA',flat:0,upright:null},{materialId:'B',type:'PLA',flat:20,upright:12},{materialId:'C',type:'PETG',flat:900},{materialId:'M',type:'PLA',flat:null},{materialId:'X',type:'PLA',flat:Infinity},{materialId:'A',type:'PLA',flat:0}];
const plain=v=>JSON.parse(JSON.stringify(v));
assert.deepEqual(plain(context.baseMaterialStats(rows,'PLA','flat')),{mean:10,min:0,max:20,count:2});
assert.deepEqual(plain(context.baseMaterialStats(rows,'PLA','upright')),{mean:12,min:12,max:12,count:1});
assert.equal(context.baseMaterialStats(rows,'PLA+','flat'),null);
assert.equal(context.baseMaterialStats(rows,'PVB','flat'),null);
// Range geometry must survive a CSP that rejects inline style attributes.
const rangeX = stats => Number(context.baseMaterialRangeGraphic(stats).match(/x1="([^"]+)"/)[1]);
assert.equal(rangeX({min:10,max:30,mean:15}),36);
assert.equal(rangeX({min:-20,max:20,mean:0}),70);
assert.equal(rangeX({min:0,max:0,mean:0}),70);
assert.equal(rangeX({min:1,max:1,mean:1}),70);
assert.ok(Math.abs(rangeX({min:31.039,max:50.08,mean:39.904})-65.3)<0.1);
assert.doesNotMatch(context.baseMaterialRangeGraphic({min:1,max:1,mean:1}),/bm-range-band/);
assert.match(context.baseMaterialRangeGraphic({min:0,max:20,mean:10}),/class="bm-range-band"/);
assert.match(context.baseMaterialRangeGraphic({min:1,max:1,mean:1}),/No spread/);
const flexible=[{materialId:'A',type:'PLA',groupId:'shoreA',metric:'Shore A',condition:'saved',unit:'Shore A',mean:20},{materialId:'B',type:'PLA',groupId:'shoreD',metric:'Shore D',condition:'saved',unit:'Shore D',mean:40},{materialId:'C',type:'PLA',groupId:'shoreA',metric:'Shore A',condition:'saved',unit:'Shore A',mean:0}];
const extra=context.baseMaterialAdditionalRows({},'PLA',flexible);
assert.equal(extra.length,2);assert.equal(extra[0].stats.mean,10);assert.equal(extra[1].stats.mean,40);
const f={hasNumericResults:true,methodCode:'3DPI-FLEX-001',methodVersion:'1.1',printOrientation:'Flat',nominalWidthMm:10,nominalThicknessMm:4,supportSpanMm:64,estimatedFlexuralModulusMPa:{mean:100},flexuralStrengthMPa:{mean:0}};
const grouped=context.baseMaterialAdditionalRows({tensile:[{materialId:'A',type:'PLA',flexural:f},{materialId:'B',type:'PLA',flexural:{...f,supportSpanMm:80}}]},'PLA');
assert.equal(grouped.length,4);assert.equal(grouped[1].stats.mean,0);assert.equal(grouped[0].stats.count,1);
// Exercise actual DOM wiring and deferred initialization, not only pure helpers.
let initialize, selectedHandler;
const card={dataset:{baseMaterial:'PLA'},querySelector:()=>host};
const host={innerHTML:''};
const domContext={DATA:{tensile:rows},document:{readyState:'loading',addEventListener:(_,fn)=>initialize=fn,querySelectorAll:()=>[card],getElementById:id=>id==='flexibleTestingScript'?{textContent:'const rows='+JSON.stringify(flexible)+';'}:id==='baseMaterialSelect'?{addEventListener:(_,fn)=>selectedHandler=fn}:null}};
vm.createContext(domContext);vm.runInContext(script,domContext);assert.equal(host.innerHTML,'');initialize();
assert.match(host.innerHTML,/Shore A/);assert.match(host.innerHTML,/Shore D/);
assert.doesNotMatch(host.innerHTML,/\sstyle=/);
assert.match(host.innerHTML,/<svg class="bm-range"/);
selectedHandler({target:{value:'PETG'}});assert.equal(card.hidden,true);selectedHandler({target:{value:''}});assert.equal(card.hidden,false);
if(process.argv[2]) {
 const html=fs.readFileSync(process.argv[2],'utf8');
 const data=JSON.parse(html.match(/const DATA\s*=\s*(\{[^]*?\});/)[1]);
 for(const dataset of ['tensile','impact','izod','charpy','stiffness','thermal','torsion']) {
  for(const type of new Set((data[dataset]||[]).map(r=>r.type))) for(const key of ['flat','upright','value']) {
   const values=(data[dataset]||[]).filter(r=>r.type===type&&typeof r[key]==='number'&&Number.isFinite(r[key])).map(r=>r[key]);
   const actual=context.baseMaterialStats(data[dataset],type,key);
   if(!values.length){assert.equal(actual,null);continue;}
   const mean=values.reduce((a,b)=>a+b,0)/values.length;
   assert.equal(actual.mean,mean);assert.equal(actual.count,values.length);assert.equal(actual.min,Math.min(...values));assert.equal(actual.max,Math.max(...values));
  }
 }
 assert.equal((html.match(/id="portalPageBaseMaterials"/g)||[]).length,1);
 assert.equal((html.match(/id="baseMaterialsScript"/g)||[]).length,1);
 const scripts=[...html.matchAll(/<script\b[^>]*>([^]*?)<\/script>/gi)].map(m=>m[1]);new vm.Script(scripts.join('\n'));
}
console.log('PASS: Base materials independent mean/min/max/count, missing/zero, exact base membership, condition separation and public HTML script syntax');
