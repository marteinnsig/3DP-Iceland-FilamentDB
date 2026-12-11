'use strict';
// Owner-operated disposable preview only; never selects the owner database.
const fs=require('node:fs'),path=require('node:path'),os=require('node:os'),crypto=require('node:crypto'),{spawn}=require('node:child_process');
const repository=path.resolve(__dirname,'..');
const candidate=path.join(repository,'.private','shrinkage-radar2mm','candidate','3DPIcelandFilamentDB.exe');
const seed='C:\\Seed-Database\\filamentdb.sqlite';
const profileRoot=path.resolve(os.tmpdir(),'3DPIceland-Automation');
const sha=file=>crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex').toUpperCase();
if(!fs.existsSync(candidate))throw Error('Retained Shrinkage candidate is missing.');
const args=process.argv.slice(2);
let manifestPath=args.find(arg=>arg!=="--prepare-only");
if(manifestPath){
 manifestPath=path.resolve(manifestPath);
 if(!manifestPath.startsWith(profileRoot+path.sep)||path.basename(manifestPath)!=='.3dpiceland-disposable-profile.json')throw Error('Only a disposable tester manifest is supported.');
 const m=JSON.parse(fs.readFileSync(manifestPath,'utf8').replace(/^\uFEFF/,''));
 if(m.ExpectedExecutableSha256!==sha(candidate)||m.RootPath!==path.dirname(manifestPath)||m.ProductionAndFtpsBlocked!==true||m.UpdatesBlocked!==true)throw Error('Disposable manifest or candidate identity mismatch.');
}else{
 if(!fs.existsSync(seed))throw Error('Canonical tester seed is missing.');
 const id='shrinkage-owner-'+crypto.randomUUID().replaceAll('-','');const root=path.join(profileRoot,id);
 const folders=Object.fromEntries(['database','preferences','output','evidence'].map(n=>[n,path.join(root,n)]));
 for(const p of Object.values(folders))fs.mkdirSync(p,{recursive:true});
 fs.copyFileSync(seed,path.join(folders.database,'filamentdb.sqlite'));
 manifestPath=path.join(root,'.3dpiceland-disposable-profile.json');
 fs.writeFileSync(manifestPath,JSON.stringify({ProfileId:id,Purpose:'verification',RootPath:root,DatabaseFolder:folders.database,PreferencesFolder:folders.preferences,OutputFolder:folders.output,EvidenceFolder:folders.evidence,ExpectedExecutableSha256:sha(candidate),ProductionAndFtpsBlocked:true,UpdatesBlocked:true,MaterialCrudAuthorized:false,RecoveryAuthorized:false,ReportGenerationAuthorized:true},null,2));
 fs.writeFileSync(path.join(folders.evidence,'seed-source.json'),JSON.stringify({source:seed,sha256:sha(seed)},null,2));
}
console.log('Disposable Shrinkage preview: '+manifestPath);
console.log('For restart persistence, pass this exact manifest path to this launcher. Owner database and live publishing are blocked.');
if(args.includes('--prepare-only'))process.exit(0);
const app=spawn(candidate,['--automation-profile',manifestPath],{cwd:path.dirname(candidate),detached:true,stdio:'ignore',windowsHide:true});app.unref();
