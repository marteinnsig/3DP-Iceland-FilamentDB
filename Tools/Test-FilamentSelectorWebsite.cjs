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
assert.match(template, /id="selectorWeightMode"[^>]* hidden>/);
assert.match(template, /id="selectorEqual" aria-pressed="true"/);
assert.match(template, /id="selectorCustom" aria-pressed="false"/);
assert.match(template, /<template id="selectorLockTemplate">\s*<button type="button" class="fs-lock" aria-pressed="false"/);
assert.match(template, /id="selectorLockStatus" role="status"/);
assert.equal((html.match(/id="portalPageFilamentSelector"/g)||[]).length, 1);
assert.equal((html.match(/id="filamentSelectorScript"/g)||[]).length, 1);
assert.ok(template.includes(script));
const api = {};
vm.runInNewContext(script.replace("if(document.readyState==='loading')", "Object.assign(api,{rankedRows,measurements,distribute,adjustWeight,resizeWeights});if(document.readyState==='loading')"),
  {api, document:{readyState:'loading',addEventListener(){}}});

// Percentages in tenths stay exact even for thirds and repeated changes.
assert.deepEqual(api.distribute([1,1,1]),[333,334,333]);
assert.deepEqual(api.distribute([0,0],700),[350,350]);
assert.deepEqual(api.distribute([600,200]),[750,250]);
assert.deepEqual(api.adjustWeight([500,500],0,750),[750,250]);
assert.deepEqual(api.adjustWeight([750,250],1,900),[100,900]);
assert.deepEqual(api.adjustWeight([500,250,250],1,300),[500,300,200]);
assert.deepEqual(api.adjustWeight([500,300,200],2,100),[500,400,100]);
assert.deepEqual(api.adjustWeight([500,300,200],1,900),[100,900,0]);
assert.deepEqual(api.adjustWeight([1000,0,0],0,400),[400,300,300]);
for(let n=2;n<=5;n++){
  let w=api.distribute(Array(n).fill(1));
  for(let index=0;index<n;index++)for(const amount of [0,1000,375,1,999,0,500,337]){
    const before=w.slice(),next=api.adjustWeight(w,index,amount);
    assert.deepEqual(w,before,'The start of a slider gesture must remain stable');
    assert.equal(next.length,n);
    assert.equal(next[index],amount);
    assert.ok(next.every(v=>Number.isInteger(v)&&v>=0&&v<=1000));
    assert.equal(next.reduce((sum,v)=>sum+v),1000);
    w=next;
  }
}

// A lock is a fixed percentage, including when another field is clamped or removed.
const lockFirst=[true,false,false];
assert.deepEqual(api.adjustWeight([500,300,200],1,900,lockFirst),[500,500,0]);
assert.deepEqual(api.adjustWeight([500,300,200],2,350,lockFirst),[500,150,350]);
assert.deepEqual(api.adjustWeight([500,300,200],0,100,lockFirst),[500,300,200]);
assert.deepEqual(api.adjustWeight([500,500],1,900,[true,false]),[500,500]);
assert.deepEqual(api.adjustWeight([0,1000,0],0,200,[false,true,false]),[0,1000,0]);
assert.deepEqual(api.adjustWeight([400,0,600],0,300,[false,true,false]),[300,0,700]);
assert.deepEqual(api.resizeWeights([500,500],[true,false]),[500,250,250]);
assert.deepEqual(api.resizeWeights([500,500],[true,true]),[500,500,0]);
assert.deepEqual(api.resizeWeights([500,300,200],lockFirst,1),[500,500]);
assert.deepEqual(api.resizeWeights([500,300,200],lockFirst,0),[600,400]);
assert.equal(api.resizeWeights([500,300,200],[true,true,false],2),null);
assert.deepEqual(api.resizeWeights([500,500,0],[true,true,false],2),[500,500]);
for(let n=2;n<=5;n++){
  const start=api.distribute([17,3,0,5,1].slice(0,n));
  for(let mask=0;mask<(1<<n);mask++){
    const locks=start.map((_,i)=>!!(mask&(1<<i)));
    const available=start.reduce((sum,w,i)=>sum+(locks[i]?0:w),0);
    const check=(next,removed=-1)=>{
      assert.equal(next.reduce((a,b)=>a+b,0),1000);
      assert.ok(next.every(v=>Number.isInteger(v)&&v>=0));
      start.forEach((w,i)=>{
        if(locks[i]&&i!==removed)assert.equal(next[removed>=0&&i>removed?i-1:i],w);
      });
    };
    if(n<5)check(api.resizeWeights(start,locks));
    for(let i=0;i<n;i++){
      const frozen=locks[i]||locks.filter(v=>!v).length<2;
      for(const amount of [0,1,234,501,999,1000]){
        const next=api.adjustWeight(start,i,amount,locks);
        check(next);
        assert.equal(next[i],frozen?start[i]:Math.min(available,amount));
      }
      if(n>2){
        const next=api.resizeWeights(start,locks,i);
        if(start[i]>0&&locks.every((locked,j)=>locked||j===i))assert.equal(next,null);
        else check(next,i);
      }
    }
  }
}

// Each measurement contributes to the average even when earlier values differ.
const numbers = {
  a:[50,7,6,5,4], b:[50,7,6,5,8], c:[50,7,6,0,9], d:[50,7,0,9,9],
  e:[50,0,9,9,9], f:[50,null,99,99,99], g:[0,99,99,99,99], h:[null,100,100,100,100],
  i:[50.001,7,6,5,8], j:[51,null,null,null,null]
};
const rows = Object.keys(numbers).reverse().map(id=>({
  materialId:id,label:'Same name',type:id==='e'?'PETG':'PLA',manufacturer:id==='d'?'Other':'Maker',
  flat:numbers[id][0],upright:numbers[id][4],tensileReferenceMpa:80
}));
const series = i=>Object.keys(numbers).map(id=>{
  const value=numbers[id][i],score=value===null?null:Math.min(100,value/80*100);
  return {materialId:id,value,score,stiffnessScore:value===null?null:value/3000*100};
});
const data={tensile:rows,izod:series(1),charpy:series(2),stiffness:series(3),torsion:[],shrinkage:[],impact:[],thermal:[]};
const fx={metrics:{},approved:()=>false};
const metrics=api.measurements(data,fx,[]);
const five=['tensile','izod','charpy','stiffness','adhesion'].map(k=>metrics.get(k));
const order=(p,m='',type='')=>api.rankedRows(rows,m,type,p).map(r=>r.row.materialId).join('');
assert.equal(order([]),'');
assert.equal(order(five.slice(0,1)),'jabcdefig');
const pair=five.slice(0,2);
const pairResults=api.rankedRows(rows,'','',pair);
assert.equal(pairResults[0].row.materialId,'g','Zero tensile with a high Izod score can outrank higher tensile');
assert.equal(pairResults[0].score,50);
assert.equal(pairResults.find(r=>r.row.materialId==='a').score,(62.5+8.75)/2);
assert.equal(pairResults.length,7);
assert.equal(order(pair),order(pair.slice().reverse()));
assert.equal(order(pair).includes('j'),false,'Missing impact must not be treated as zero');
assert.equal(order(pair).includes('i'),true);
assert.ok(order(pair).indexOf('i')<order(pair).indexOf('a'),'Score before display rounding');
const weighted=(selected,weights)=>api.rankedRows(rows,'','',selected,weights).map(r=>[r.row.materialId,r.score]);
const custom=weighted(pair,[75,25]);
assert.equal(custom.length,7);
assert.equal(custom[0][0],'i');
assert.equal(new Map(custom).get('a'),49.0625);
assert.equal(new Map(custom).get('g'),25);
assert.deepEqual(weighted(pair.slice().reverse(),[25,75]),custom);
assert.deepEqual(weighted(pair,[1,1]),weighted(pair));
assert.equal(weighted(pair,[25,75])[0][1],75);
assert.equal(weighted(pair,[100,0]).length,7,'Every selected reading is required even when its weight is zero');
for(const invalid of [[0,0],[1],[-1,2],[1,NaN],[1,Infinity]])assert.equal(weighted(pair,invalid).length,0);
for(let n=2;n<=5;n++){
  const chosen=five.slice(0,n);
  const weights=api.distribute([7,5,4,3,1].slice(0,n));
  const scored=weighted(chosen,weights);
  assert.deepEqual(scored,weighted(chosen.slice().reverse(),weights.slice().reverse()));
  for(const [id,score] of scored){
    const expected=numbers[id].slice(0,n).reduce((sum,v,j)=>sum+weights[j]*Math.min(100,v/(j===3?3000:80)*100),0)/1000;
    assert.ok(Math.abs(score-expected)<1e-10);
  }
  const results=api.rankedRows(rows,'','',chosen);
  assert.equal(results.length,7);
  assert.equal(order(chosen),order(chosen.slice().reverse()));
  for(const [i,item] of results.entries()){
    const input=numbers[item.row.materialId].slice(0,n);
    const expected=input.reduce((sum,v,j)=>sum+Math.min(100,v/(j===3?3000:80)*100),0)/n;
    assert.ok(Math.abs(item.score-expected)<1e-10);
    if(i)assert.ok(results[i-1].score>=item.score);
  }
}
assert.equal(order(five,'Other'),'d');
assert.equal(order(five,'','PETG'),'e');
assert.equal(order(five,'Maker','PLA'),order(five).replace(/[de]/g,''));
assert.equal(order(five,'Other','PETG'),'');
const noScore={...pair[1],points:new Map(pair[1].points)};
noScore.points.set('a',null);
assert.ok(!order([pair[0],noScore]).includes('a'));
const distances=new Map([['a',-0.2],['d',0],['b',0.1],['c',null]]);
assert.equal(order([{...metrics.get('shrinkage'),values:distances}]),'dba');
assert.equal(order([{...metrics.get('shrinkage'),order:'low',values:distances}]),'adb');
const range=api.measurements({...data,shrinkage:[...distances].map(([materialId,value])=>({
  materialId,value,shrinkageReferenceMaximumPercent:2.5
})),impact:series(0)},fx,rows.map(({materialId},i)=>({
  materialId,groupId:'loss',metric:'Residual height loss',mean:i
})));
assert.equal(range.get('shrinkage').points.get('a'),92);
assert.equal(range.get('shrinkage').points.get('d'),100);
assert.ok(!range.get('shrinkage').points.has('c'));
assert.equal(range.get('flexible-loss').points.get(rows[0].materialId),100);
assert.equal(range.get('flexible-loss').points.get(rows.at(-1).materialId),0);
const mixed=[range.get('tensile'),range.get('flexible-loss')];
const unfiltered=api.rankedRows(rows,'','',mixed);
for(const r of api.rankedRows(rows,'Maker','PLA',mixed))
  assert.equal(r.score,unfiltered.find(s=>s.row.materialId===r.row.materialId).score);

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
  const izod=new Map(snapshot.izod.map(t=>[t.materialId,t]));
  const publishedPair=[actual.get('tensile'),actual.get('izod')];
  const combined=api.rankedRows(snapshot.tensile,'','',publishedPair);
  const complete=snapshot.tensile.filter(t=>Number.isFinite(t.flat)&&Number.isFinite(izod.get(t.materialId)?.value)&&
    Number.isFinite(izod.get(t.materialId)?.score));
  assert.equal(combined.length,complete.length);
  for(const [i,r] of combined.entries()){
    const impact=izod.get(r.row.materialId);
    const expected=(Math.min(100,r.row.flat/80*100)+impact.score)/2;
    assert.ok(Math.abs(r.score-expected)<1e-10,r.row.materialId);
    if(i)assert.ok(combined[i-1].score>=r.score);
  }
  const reverse=publishedPair.slice().reverse();
  assert.deepEqual(combined.map(x=>x.row.materialId),api.rankedRows(snapshot.tensile,'','',reverse).map(x=>x.row.materialId));
  const weightedPair=api.rankedRows(snapshot.tensile,'','',publishedPair,[750,250]);
  assert.equal(weightedPair.length,complete.length);
  const keyed=items=>items.map(r=>[r.row.materialId,r.score]);
  assert.deepEqual(keyed(weightedPair),keyed(api.rankedRows(snapshot.tensile,'','',reverse,[250,750])));
  assert.deepEqual(keyed(weightedPair.filter(r=>r.row.type==='PLA')),keyed(api.rankedRows(snapshot.tensile,'','PLA',publishedPair,[750,250])));
  for(const [i,r] of weightedPair.entries()){
    const expected=.75*Math.min(100,r.row.flat/80*100)+.25*izod.get(r.row.materialId).score;
    assert.ok(Math.abs(r.score-expected)<1e-10,r.row.materialId);
    if(i)assert.ok(weightedPair[i-1].score>=r.score);
  }
  console.log('Tensile + Izod:',combined.length,'complete filaments');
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
console.log('PASS: Filament Selector defaults, equal and custom weights for 2–5 inputs, locks, rebalancing, filters, precision, identity, missing values, zero and sort direction.');
