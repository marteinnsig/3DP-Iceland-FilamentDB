// Mean/range presentation only: engineering results remain owned by the verified app summaries.
function baseMaterialStats(rows, type, key) {
  const values = new Map();
  for (const row of rows || []) {
    const value = row[key];
    if ((row.type || '(blank)') === type && typeof value === 'number' && Number.isFinite(value)) {
      // A public dataset contains one row per MaterialID. Do not pool or weight specimens.
      if (!values.has(row.materialId)) values.set(row.materialId, value);
    }
  }
  const nums = [...values.values()];
  if (!nums.length) return null;
  return { mean: nums.reduce((a,b)=>a+b,0)/nums.length, min: Math.min(...nums), max: Math.max(...nums), count: nums.length };
}
function baseMaterialAdditionalRows(data, type, flexibleRows = []) {
  const result = [];
  // Flexible exports already separate method/condition groups; Shore A and D never share a group.
  const groups = new Map();
  for(const row of flexibleRows) {
    if((row.type||'(blank)')!==type) continue;
    const key=JSON.stringify([row.groupId,row.metric,row.condition,row.unit]);
    if(!groups.has(key)) groups.set(key,[]);
    groups.get(key).push({...row,value:row.mean});
  }
  for(const rows of groups.values()) {
    const first=rows[0];
    result.push({label:first.metric+' · '+first.condition,unit:first.unit,stats:baseMaterialStats(rows,type,'value')});
  }
  const flexuralGroups=new Map();
  for(const row of data.tensile||[]) {
    const f=row.flexural;
    if((row.type||'(blank)')!==type||!f?.hasNumericResults)continue;
    const comparable=f.behavior?.fixtureMetadataKnown===true && f.behavior?.configurationUniform===true && f.behavior?.comparisonKey;
    const key=JSON.stringify([f.printOrientation,comparable||('individual:'+row.materialId)]);
    if(!flexuralGroups.has(key))flexuralGroups.set(key,[]);
    flexuralGroups.get(key).push({...row,modulus:f.estimatedFlexuralModulusMPa?.mean,strength:f.flexuralStrengthMPa?.mean,context:f});
  }
  for(const rows of flexuralGroups.values()) {
    const f=rows[0].context;
    const scope=' · '+(f.printOrientation||'orientation not recorded')+' · '+f.methodCode+' '+f.methodVersion+' · '+f.nominalWidthMm+' × '+f.nominalThicknessMm+' mm, span '+f.supportSpanMm+' mm'+(f.behavior?.fixtureMetadataKnown===true&&f.behavior?.configurationUniform===true?' · compatible test setup':' · individual result; setup compatibility unconfirmed');
    for(const [key,label] of [['modulus','Flexural modulus'],['strength','Confirmed flexural strength']])
      result.push({label:label+scope,unit:'MPa',stats:baseMaterialStats(rows,type,key)});
  }
  return result;
}
function baseMaterialMeasurementRows(data, type, flexibleRows = []) {
  const metrics = [
    ['tensile','flat','Tensile strength · Flat','MPa'],['tensile','upright','Layer adhesion strength · Upright','MPa'],
    ['impact','flat','Legacy impact · Flat','kJ/m²'],['impact','upright','Legacy impact · Upright','kJ/m²'],
    ['izod','value','Izod impact','kJ/m²'],['charpy','value','Charpy impact','kJ/m²'],
    ['stiffness','value',"Young’s modulus / stiffness",'MPa'],['thermal','value','Fixture thermal deflection temperature','°C'],
    ['torsion','flat','Peak torque · Flat','N·m'],['torsion','upright','Peak torque · Upright','N·m'],
    ['torsion','flatNominalShearMpa','Nominal torsion shear · Flat','MPa'],['torsion','uprightNominalShearMpa','Nominal torsion shear · Upright','MPa'],
    ['shrinkage','value','Linear print shrinkage · 80 mm model','%'],
    ['tensile','tpuCompressionForce30N','TPU compression · 20% strain, 30 s','N']
  ];
  return metrics.map(([dataset,key,label,unit]) => ({label,unit,stats:baseMaterialStats(data[dataset],type,key)})).concat(baseMaterialAdditionalRows(data,type,flexibleRows));
}
function baseMaterialRangeGraphic(stats) {
  // SVG geometry attributes work under the public CSP, which forbids inline style attributes.
  // Every row uses its own min–max scale; a single value has no interval to draw.
  const spread = stats.max - stats.min;
  const position = spread > 0 ? Math.max(0,Math.min(1,(stats.mean-stats.min)/spread)) : 0.5;
  const x = 2 + position * 136;
  return '<svg class="bm-range" viewBox="0 0 140 14" width="140" height="14" aria-hidden="true" focusable="false">'+
    (spread > 0 ? '<rect class="bm-range-band" x="2" y="3" width="136" height="8" rx="4"></rect>' : '')+
    '<line class="bm-range-mean" x1="'+x+'" x2="'+x+'" y1="0" y2="14"></line></svg>'+
    (spread > 0 ? '' : '<span class="bm-range-note">No spread</span>');
}
function renderBaseMaterialsReference(){
  const esc = value => String(value).replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;').replace(/"/g,'&quot;').replace(/'/g,'&#39;');
  const fmt = value => value.toLocaleString('en-GB',{maximumFractionDigits:3});
  let flexibleRows=[];
  const flexibleJson=document.getElementById('flexibleTestingScript')?.textContent.match(/const rows=(\[[^\n]*\]);/);
  if(flexibleJson) flexibleRows=JSON.parse(flexibleJson[1]);
  const cards = [...document.querySelectorAll('#portalPageBaseMaterials [data-base-material]')];
  for (const card of cards) {
    const metrics = baseMaterialMeasurementRows(typeof DATA==='undefined'?{}:DATA,card.dataset.baseMaterial,flexibleRows);
    const body = metrics.map(({label,unit,stats:s})=>{
      if(!s) return '<tr><th scope="row">'+esc(label)+'</th><td colspan="3" class="bm-empty">Not measured</td></tr>';
      return '<tr><th scope="row">'+esc(label)+'</th><td>'+fmt(s.mean)+' '+esc(unit)+'</td><td>'+fmt(s.min)+'–'+fmt(s.max)+' '+esc(unit)+baseMaterialRangeGraphic(s)+'</td><td>'+s.count+'</td></tr>';
    }).join('');
    card.querySelector('.bm-measurements').innerHTML='<div class="bm-table-scroll"><table><caption>Mean of available filament means · each bar: its own min–max scale · blue: range · gold: mean · count: filaments with this result. No spread: all available values are equal.</caption><thead><tr><th>Measurement</th><th>Average</th><th>Range</th><th>Count</th></tr></thead><tbody>'+body+'</tbody></table></div><p>Fixture thermal results are comparative, not certified HDT. Nominal torsion MPa uses the generation-time assumed solid diameter in the Filament Database details. Shrinkage compares printed length with an 80 mm model; negative values mean expansion. Legacy impact, Izod and Charpy are separate methods. Flexible results retain their method/condition groups; Flexural modulus and confirmed strength retain method, orientation and geometry groups (provisional comparative beam-theory results). See <a href="#methodology">Methodology</a> for test limits.</p>';
  }
  document.getElementById('baseMaterialSelect')?.addEventListener('change',event=>{
    const selected=event.target.value;
    cards.forEach(card=>card.hidden=!!selected&&card.dataset.baseMaterial!==selected);
  });
}
if(document.readyState==='loading') document.addEventListener('DOMContentLoaded',renderBaseMaterialsReference,{once:true});
else renderBaseMaterialsReference();
