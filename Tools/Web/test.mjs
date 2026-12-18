import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import {execFileSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
import {compressPcm} from './pcm.mjs';

const root = fileURLToPath(new URL('../../',import.meta.url));
const audio = path.join(root,'Game/Assets/Resources/Audio');
const out = fs.mkdtempSync(path.join(os.tmpdir(),'silt-test-'));
let input=0, output=0;
function pair(name,wave) {
  const encoded=compressPcm(wave);
  input+=wave.length;
  output+=encoded.length;
  fs.writeFileSync(path.join(out,name),wave);
  fs.writeFileSync(path.join(out,name+'.bytes'),encoded);
}
try {
  const names = fs.readdirSync(audio).filter(name=>name.endsWith('.wav'));
  for (const name of names) pair(name, fs.readFileSync(path.join(audio,name)));
  console.log(names.length+' sounds. '+input+' bytes of original audio packed into '+output+' bytes.');
  const header = fs.readFileSync(path.join(audio,names[0])).subarray(0,44);
  for (const channels of [1,2]) for(const frames of [1,127,128,129,513,911]) {
    const wave=Buffer.alloc(44+2*channels*frames);
    header.copy(wave);
    wave.writeUInt32LE(wave.length-8,4);
    wave.writeUInt16LE(channels,22);
    wave.writeUInt32LE(channels*2*wave.readUInt32LE(24),28);
    wave.writeUInt16LE(channels*2,32);
    wave.writeUInt32LE(wave.length-44,40);
    for(let i=0; i<frames; ++i)
      for(let c=0; c<channels; ++c) {
        const v=i<128?0:i<256?(c?32767:-32768):i<384?i:i<512?i*i:(c+i)%2?32767:-32768;
        wave.writeUInt16LE(v&65535,44+2*(i*channels+c));
      }
    pair('edge-'+channels+'-'+frames+'.wav',wave);
  }
  execFileSync('dotnet',['run','--project',path.join(root,'Tools/Web/VerifyPcm'),'-c','Release','--',out],{stdio:'inherit'});
} finally { fs.rmSync(out,{recursive:true,force:true}); }
