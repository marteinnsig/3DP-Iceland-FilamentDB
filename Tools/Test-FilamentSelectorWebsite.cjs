// Run with Node, optionally passing a generated portal to check real data and wiring.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');
const vm = require('node:vm');
const template = fs.readFileSync(path.join(__dirname, '../App/FilamentDbApp/Assets/Website/FilamentSelectorPortal.html'), 'utf8');
const html = process.argv[2] ? fs.readFileSync(process.argv[2], 'utf8') : template;
const script = html.match(/<script id="filamentSelectorScript">([\s\S]*?)<\/script>/)[1];
assert.doesNotMatch(template, /\s(?:style|onchange|onclick)=/i);
assert.match(template, /<select id="selectorBaseMaterial"[^>]*><option value="">All materials<\/option><\/select>/);
assert.match(template, /<select id="selectorManufacturer"[^>]*><option value="">All manufacturers<\/option><\/select>/);
assert.equal((html.match(/id="portalPageFilamentSelector"/g)||[]).length, 1);
assert.equal((html.match(/id="filamentSelectorScript"/g)||[]).length, 1);
assert.ok(template.includes(script));
const api = {};
vm.runInNewContext(script.replace("if(document.readyState==='loading')", "Object.assign(api,{rankedRows,measurements});if(document.readyState==='loading')"),
  {api, document:{readyState:'loading',addEventListener(){}}});

// Every later priority must break a tie, without overriding any earlier one.
const numbers = {
  a:[50,7,6,5,4], b:[50,7,6,5,8], c:[50,7,6,0,9], d:[50,7,0,9,9],
  e:[50,0,9,9,9], f:[50,null,99,99,99], g:[0,99,99,99,99], h:[null,100,100,100,100],
  i:[50.001,7,6,5,8], j:[51,null,null,null,null]
};
const rows = Object.keys(numbers).reverse().map(id=>({
  materialId:id,label:'Same name',type:id==='e'?'PETG':'PLA',manufacturer:id==='d'?'Other':'Maker',
  flat:numbers[id][0],upright:numbers[id][4]
}));
const series = i=>Object.keys(numbers).map(id=>({materialId:id,value:numbers[id][i]}));
const data={tensile:rows,izod:series(1),charpy:series(2),stiffness:series(3),torsion:[],shrinkage:[],impact:[],thermal:[]};
const fx={metrics:{},approved:()=>false};
const metrics=api.measurements(data,fx,[]);
const five=['tensile','izod','charpy','stiffness','adhesion'].map(k=>metrics.get(k));
const order=(p,m='',type='')=>api.rankedRows(rows,m,type,p).map(r=>r.row.materialId).join('');
assert.equal(order([]),'');
assert.equal(order(five),'jbiacdefg');
assert.equal(order(five.slice(0,1)),'jabcdefig');
assert.equal(order(five,'Other'),'d');
assert.equal(order(five,'','PETG'),'e');
assert.equal(order(five,'Maker','PLA'),'jbiacfg');
assert.equal(order(five,'Other','PETG'),'');
assert.equal(order([five[1],five[0]]),'hgabcdie');
const distances=new Map([['a',-0.2],['d',0],['b',0.1],['c',null]]);
assert.equal(order([{...metrics.get('shrinkage'),values:distances}]),'dba');
assert.equal(order([{...metrics.get('shrinkage'),order:'low',values:distances}]),'adb');

// Endpoint comparisons require a known, uniform fixture. Equal method labels alone do not merge groups.
const fixtureRows=['first','other',null,'first'].map((comparisonKey,index)=>({
  materialId:String(index),flexural:{hasNumericResults:true,behavior:{
    fixtureMetadataKnown:!!comparisonKey,configurationUniform:index!==3,comparisonKey
  }}
}));
const endpoints={metrics:{survival:{endpoint:true,label:'Survival',unit:'%'}},
  approved:()=>true,metric:row=>({mean:Number(row.materialId)})};
const methods=['different','original'].map((groupId,i)=>({groupId,metric:'Shore A Hardness',
  condition:'10 s',unit:'Shore A',materialId:'0',mean:i}));
const separated=api.measurements({...data,tensile:fixtureRows},endpoints,methods);
assert.deepEqual(Object.fromEntries(separated.get('flex-survival-0').values), {'0':0});
assert.deepEqual(Object.fromEntries(separated.get('flex-survival-1').values), {'1':1});
assert.equal(separated.get('flexible-different').values.get('0'),0);
assert.equal(separated.get('flexible-original').values.get('0'),1);

if(process.argv[2]){
  assert.equal((html.match(/data-portal-target="filament-selector"/g)||[]).length,1);
  assert.match(html,/const valid=\['database','filament-selector',/);
  assert.ok(html.indexOf('data-portal-target="database"') < html.indexOf('data-portal-target="filament-selector"'));
  assert.ok(html.indexOf('data-portal-target="filament-selector"') < html.indexOf('data-portal-target="pricing"'));
  assert.match(html,/window\.getFlexibleTestingRows=\(\)=>rows/);
  const snapshot=JSON.parse(html.match(/const DATA\s*=\s*(\{[\s\S]*?\});/)[1]);
  const flexible=JSON.parse(html.match(/const rows=(\[[^\n]*\]);/)[1]);
  const actual=api.measurements(snapshot,fx,flexible);
  for(const [key,set,field] of [['tensile','tensile','flat'],['adhesion','tensile','upright'],['izod','izod','value'],
      ['charpy','charpy','value'],['stiffness','stiffness','value'],['thermal','thermal','value'],['shrinkage','shrinkage','value'],
      ['torque-flat','torsion','flat'],['overall','tensile','overallScore']]){
    const metric=actual.get(key);
    const ranked=api.rankedRows(snapshot.tensile,'','',[metric]);
    const expected=new Map(snapshot[set].filter(r=>Number.isFinite(r[field])).map(r=>[r.materialId,r[field]]));
    assert.equal(ranked.length,expected.size,key);
    let last=key==='shrinkage'?0:Infinity;
    for(const result of ranked){
      const value=result.values[0];
      assert.equal(value,Number(expected.get(result.row.materialId).toFixed(metric.digits)));
      assert.ok(key==='shrinkage'?Math.abs(value)>=Math.abs(last):value<=last,key);
      last=value;
    }
  }
  for(const row of flexible.filter(r=>Number.isFinite(r.mean)))
    assert.equal(actual.get('flexible-'+row.groupId).values.get(row.materialId),row.mean);
}
console.log('PASS: Filament Selector defaults, priority 1–5, filters, precision, identity, missing values, zero and sort direction.');
