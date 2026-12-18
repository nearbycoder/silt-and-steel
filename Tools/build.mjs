// Build a player from an isolated copy of the Unity project. Keeps the editor's
// per-target compilation cache and does not switch the open development project.
import { spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import * as fs from 'node:fs';
import * as path from 'node:path';
import { fileURLToPath } from 'node:url';
import { compressPcm } from './Web/pcm.mjs';
import { prepareTouch } from './Web/touch.mjs';

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..');
const target = process.argv[2];
const choices = {
  mac: 'StandaloneOSX', linux: 'StandaloneLinux64', windows: 'StandaloneWindows64',
  android: 'Android', ios: 'iOS', simulator: 'iOS', web: 'WebGL'
};
if (!Object.hasOwn(choices,target)) {
  throw new Error('Usage: node Tools/build.mjs '+Object.keys(choices).join('|')+' [--qa] [--pages]');
}
const qa=process.argv.includes('--qa');
const publish=process.argv.includes('--pages');
if (publish && (qa || target!=='web')) throw new Error('Only a release web player can be copied to Pages.');
const env={...process.env,SILT_SIM:target==='simulator'?'1':'0',SILT_QA:qa?'1':'0'};
env.SILT_OUTPUT=path.resolve(env.SILT_OUTPUT||path.join(root,'Builds',qa?'QA':''));
const version=fs.readFileSync(path.join(root,'Game/ProjectSettings/ProjectVersion.txt'),'utf8')
  .match(/m_EditorVersion:\s*(\S+)/)[1];
const platform=process.platform;
const editor=env.UNITY || (platform==='darwin'?
    '/Applications/Unity/Hub/Editor/'+version+'/Unity.app/Contents/MacOS/Unity':
    platform==='win32'?path.join(env.ProgramFiles,'Unity','Hub','Editor',version,'Editor','Unity.exe'):
    path.join(env.HOME,'Unity','Hub','Editor',version,'Editor','Unity'));
if(!fs.existsSync(editor))throw new Error('Set UNITY to the '+version+' editor executable.');
const cache=env.SILT_CACHE || path.join(root,'Builds','EditorCache');
const stage=path.resolve(cache,target);
const marker=path.join(stage,'.silt-build');
if(fs.existsSync(stage)){
  if(fs.lstatSync(stage).isSymbolicLink()||!fs.existsSync(marker))
    throw new Error('Unrecognized project at '+stage);
}else{
  fs.mkdirSync(stage,{recursive:true});
  fs.writeFileSync(marker,'Disposable copy for the '+target+' player.\n');
}
if(fs.existsSync(path.join(stage,'Temp','UnityLockfile')))throw new Error('The staged project is in use.');
for (const dir of ['Assets','Packages','ProjectSettings']){
  const output=path.join(stage,dir);
  fs.rmSync(output,{recursive:true,force:true});
  fs.cpSync(path.join(root,'Game',dir),output,{recursive:true,preserveTimestamps:true,
    filter:file=>!file.endsWith('.DS_Store')&&!file.endsWith('.gen.csproj')});
}
// The source identity in each desktop assembly also identifies the packed
// geometry and motion library when comparing releases of the same version.
if(['mac','windows','linux'].includes(target)){
  const hash=createHash('sha256').update([version,target,qa?'qa':'release'].join('/'));
  const scripts=path.join(stage,'Assets/Scripts');
  for(const file of fs.readdirSync(scripts,{recursive:true}).filter(f=>f.endsWith('.cs')).sort()){
    hash.update(file.replaceAll('\\','/')).update('\0').update(fs.readFileSync(path.join(scripts,file)));
  }
  for(const asset of ['Foundry.bytes','Distance.bytes','Motion.json','Liveries.json']){
    hash.update(fs.readFileSync(path.join(stage,'Assets/Resources/Art',asset)));
  }
  const seal=hash.digest('hex');
  fs.writeFileSync(path.join(stage,'Assets','PlayerRecord.cs'),
    '[assembly: System.Reflection.AssemblyMetadata("SiltPlayer", "'+seal+'")]\n');
  console.log('Desktop player stamp',seal);
}
if(target==='web'){
  // The browser player reads the original PCM. All native targets keep the
  // AudioImporter assets and their chosen platform compression.
  const audio=path.join(stage,'Assets','Resources','Audio');
  for (const entry of fs.readdirSync(audio)){
    if(!entry.endsWith('.wav'))continue;
    const file=path.join(audio,entry);
    fs.writeFileSync(file+'.bytes',compressPcm(fs.readFileSync(file)));
    fs.unlinkSync(file);
    fs.rmSync(file+'.meta',{force:true});
  }
}
const log=path.join(stage,'player-build.log');
console.log('Building',target,'with Unity',version,'·',log);
const child=spawnSync(editor,['-batchmode','-quit','-projectPath',stage,'-logFile',log,
  '-buildTarget',choices[target],'-executeMethod','SiltBuild.Player'],{cwd:root,env,stdio:'inherit'});
if(child.error)throw child.error;
const messages=fs.readFileSync(log,'utf8').split('\n')
  .filter(s=>s.includes('[Basin]')||s.includes('error CS')||s.includes('Shader error')||s.includes('Exception:'));
for(const line of messages.slice(-20))console.log(line.slice(0,330));
// Unity can finish a player with a failed shader and substitute pink geometry.
if(child.status!==0||!messages.some(s=>s.includes('[Basin] Succeeded'))||
    messages.some(s=>s.includes('Shader error')||s.includes('error CS')))
  throw new Error('Inspect '+log);
if(target==='web')prepareTouch(path.join(env.SILT_OUTPUT,'Web','Build','Web.framework.js.unityweb'),version);
if(publish){
  const src=path.join(env.SILT_OUTPUT,'Web','Build');
  const dest=path.join(root,'docs','play','Build');
  const streaming=path.join(env.SILT_OUTPUT,'Web','StreamingAssets');
  fs.cpSync(streaming,path.join(root,'docs','play','StreamingAssets'),{recursive:true});
  fs.mkdirSync(dest,{recursive:true});
  for (const suffix of ['loader.js','framework.js.unityweb','wasm.unityweb','data.unityweb']){
    const name='Web.'+suffix;
    if(fs.statSync(path.join(src,name)).size>100*1024*1024)throw new Error(name+' exceeds the GitHub file limit');
    fs.copyFileSync(path.join(src,name),path.join(dest,name));
  }
}
