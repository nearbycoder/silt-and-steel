// Assemble local test downloads on the macOS build host. This step never
// signs, uploads or changes a player. All staging areas are private copies.
import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { fileURLToPath } from 'node:url';
import { appleProject } from './apple-project.mjs';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..');
const folder=path.join(root,'Builds');
const destination=path.resolve(process.env.SILT_RELEASE || path.join(folder,'Release'));
const args=process.argv.slice(2);
const builds=path.resolve(args[1] || folder);
const native=path.resolve(args[2] || path.join(folder,'Native'));
const items={
  mac:'macOS-arm64.zip', windows:'Windows-x64.zip', linux:'Linux-x64.tar.gz',
  android:'Android-arm64.apk', xcode:'iOS-Xcode.zip', device:'iOS-unsigned.ipa',
  sim:'iOS-Simulator-arm64.zip', film:'Trailer-1080p.mp4'
};
const file=key=>path.join(destination,'Silt-and-Steel-'+items[key]);
fs.mkdirSync(destination,{recursive:true});
const run=(cwd,tool,...flags)=>execFileSync(tool,flags,{cwd,stdio:'inherit',
    env:{...process.env,COPYFILE_DISABLE:'1'}});
function zip(parent,output){
  run(path.dirname(parent),'ditto','-c','-k','--norsrc','--noextattr','--noacl','--keepParent',path.basename(parent),output);
}
function verify(src){
  const files=fs.readdirSync(src);
  if(!files.length)throw new Error('Empty source '+src);
  if(files.some(name=>name.includes('ButDontShipItWithYourGame'))){
    throw new Error('Select a shipping directory, not the debug backup.');
  }
}
function publishable(name){
  return !/BackUpThisFolder|ButDontShip|\.DS_Store|\.dSYM$|\.pdb$|_BurstDebugInformation_DoNotShip|^xcuserdata$/i.test(path.basename(name));
}
function copy(src,dest){
  fs.cpSync(src,dest,{recursive:true,verbatimSymlinks:true,filter:publishable});
  verify(dest);
}
function one(key){
  if(!items[key]||key==='film')throw new Error('Pass mac, windows, linux, android, device, sim, xcode, all or checksums.');
  const tmp=fs.mkdtempSync(path.join(destination,'.parcel-'));
  const out=path.join(tmp,path.basename(file(key)));
  try{
    if(key==='mac'){
      const app=path.join(builds,'macOS','Silt and Steel.app');
      run(root,'codesign','--verify','--strict','--deep',app);
      zip(app,out);
    }
    if(key==='windows'||key==='linux'){
      const base='Silt and Steel';
      const dir=path.join(tmp,base);
      copy(path.join(builds,key==='windows'?'Windows':'Linux'),dir);
      if(key==='windows'){
        fs.accessSync(path.join(dir,'SiltAndSteel.exe'));
        zip(dir,out);
      }else{
        fs.accessSync(path.join(dir,'SiltAndSteel.x86_64'),fs.constants.X_OK);
        run(tmp,'tar','--no-acls','--no-xattrs','--no-fflags','--no-mac-metadata',
          '--uid','0','--gid','0','--uname','root','--gname','root','-czf',out,base);
      }
    }
    if(key==='android')fs.copyFileSync(path.join(builds,'Android','SiltAndSteel.apk'),out);
    if(key==='xcode'){
      const project=path.join(tmp,'iOS');
      appleProject(builds,native,project);
      zip(project,out);
    }
    if(key==='device'||key==='sim'){
      const sdk=key==='device'?'iphoneos':'iphonesimulator';
      const product=path.join(native,sdk,'Build','Products','Release-'+sdk);
      const apps=fs.readdirSync(product).filter(n=>n.endsWith('.app'));
      if(apps.length!==1)throw new Error('Expected one app at '+product);
      const player=path.join(product,apps[0]);
      if(key==='sim')zip(player,out);
      else{
        const payload=path.join(tmp,'Payload');
        copy(player,path.join(payload,apps[0]));
        zip(payload,out);
      }
    }
    if(key!=='linux')run(tmp,'unzip','-tqq',out);
    fs.renameSync(out,file(key));
    console.log(path.basename(out),fs.statSync(file(key)).size);
  }finally{
    fs.rmSync(tmp,{recursive:true,force:true});
  }
}
function checksums(){
  let list='';
  for(const key of Object.keys(items)){
    const data=fs.readFileSync(file(key));
    if(data.length<1048576)throw new Error('Incomplete download '+file(key));
    list+=createHash('sha256').update(data).digest('hex')+'  '+path.basename(file(key))+'\n';
  }
  fs.writeFileSync(path.join(destination,'SHA256SUMS.txt'),list);
  console.log(list);
}
if(args[0]==='checksums')checksums();
else if(args[0]==='all'){
  for(const key of Object.keys(items))if(key!=='film')one(key);
  checksums();
}else one(args[0]);
