// Blender records the workstation source in the optional PNG File stamp.
// Drop only those stamps. The compressed scanlines and colour profile pass
// through byte-for-byte. Re-running this on a clean set does nothing.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..', 'Game/Assets/Resources');
let files=0;
for(const folder of ['Office','Surfaces','Catalog']){
    const dir=path.join(root,folder);
    for(const file of fs.readdirSync(dir).filter(n=>n.endsWith('.png'))){
        const name=path.join(dir,file);
        const data=fs.readFileSync(name);
        if(data.readUInt32BE(0)!==0x89504e47)throw new Error(file);
        const kept=[data.subarray(0,8)];
        let changed=false;
        for(let at=8;at<data.length;){
            const len=data.readUInt32BE(at),tag=data.toString('ascii',at+4,at+8);
            const end=at+len+12;
            if(end>data.length)throw new Error('Truncated PNG '+name);
            const stamp=tag==='tEXt' && data.toString('ascii',at+8,at+13)==='File\0';
            if(stamp)changed=true;else kept.push(data.subarray(at,end));
            at=end;
        }
        if(changed){fs.writeFileSync(name,Buffer.concat(kept));files++}
    }
}
console.log('Removed source paths from',files,'Blender plates.');
