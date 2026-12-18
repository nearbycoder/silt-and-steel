// Public delivery check. Runs without GitHub credentials or a local build.
// Large responses are sampled by default. Pass --full to hash all downloads.
import * as fs from 'node:fs';
import {createHash} from 'node:crypto';
import {fileURLToPath} from 'node:url';
import path from 'node:path';
import assert from 'node:assert/strict';

const root=fileURLToPath(new URL('../../docs/',import.meta.url));
const html=fs.readFileSync(path.join(root,'index.html'),'utf8');
const site=new URL(html.match(/<link rel="canonical" href="([^"]+)"/)[1]);
const owner='nearbycoder/silt-and-steel';
const pages=[...html.matchAll(/href="(https:\/\/github\.com\/nearbycoder\/silt-and-steel\/releases\/download\/([^/]+)\/[^"]+)"/g)];
assert(pages.length>0,'No download links found');
const tag=pages[0][2];
const full=process.argv.includes('--full');
const sha=data=>createHash('sha256').update(data).digest('hex');
async function get(address,range) {
    const headers={'Accept-Encoding':'identity','User-Agent':'Silt-and-Steel-Release-Check'};
    if(range)headers.Range=range;
    for(let attempt=0;attempt<3;attempt++){
        const response=await fetch(address,{headers,signal:AbortSignal.timeout(300000)});
        if(response.ok)return response;
        await response.body?.cancel();
        if(response.status<500||attempt>=2)throw Error(address+' returned '+response.status);
    }
}
const release=await (await get('https://api.github.com/repos/'+owner+'/releases/tags/'+tag)).json();
assert.equal(release.draft,false);
assert.equal(release.tag_name,tag);
const assets=new Map(release.assets.map(r=>[r.name,r]));
const manifest=assets.get('SHA256SUMS.txt');
assert(manifest,'Missing checksum manifest');
const hashes=Buffer.from(await (await get(manifest.browser_download_url)).arrayBuffer());
assert.equal('sha256:'+sha(hashes),manifest.digest);
const entries=hashes.toString().trim().split(/\r?\n/).map(line=>line.split('  '));
assert.equal(assets.size,entries.length+1);
assert.equal(new Set(entries.map(a=>a[1])).size,entries.length);
assert.deepEqual(new Set(pages.map(([_,link])=>link)),new Set(entries.map(([_,name])=>assets.get(name)?.browser_download_url)));
async function compare(url,size,hex,local){
    const part=!full&&size>524288;
    const take=4096;
    const response=await get(url,part?'bytes=0-'+(take-1):null);
    if(part){
        assert.equal(response.status,206,String(url));
        assert.equal(response.headers.get('content-range'),'bytes 0-'+(take-1)+'/'+size,String(url));
        const data=Buffer.from(await response.arrayBuffer());
        assert.equal(data.length,take);
        if(local)assert(data.equals(local.subarray(0,take)),String(url));
    }else{
        const hash=createHash('sha256');
        let length=0;
        for await(const chunk of response.body){hash.update(chunk);length+=chunk.length;}
        assert.equal(length,size,String(url));
        assert.equal(hash.digest('hex'),hex,String(url));
    }
}
for(const [hex,name] of entries){
    const a=assets.get(name);
    assert.equal(a.state,'uploaded');
    assert.equal(a.digest,'sha256:'+hex,name);
    await compare(a.browser_download_url,a.size,hex);
    console.log('Download',name,a.size);
}
const local=fs.readdirSync(root,{recursive:true}).filter(entry=>{
    return !entry.split(path.sep).some(n=>n.startsWith('.'))&&fs.statSync(path.join(root,entry)).isFile();
});
let checked=0;
async function worker(){
    for(let file;(file=local.shift())!==undefined;){
        const target=new URL(file.split(path.sep).join('/').replace(/index\.html$/,''),site);
        const buf=fs.readFileSync(path.join(root,file));
        await compare(target,buf.length,sha(buf),buf);
        ++checked;
    }
}
await Promise.all([worker(),worker(),worker()]);
console.log('Passed',checked,'site files and',release.assets.length,'release files,',full?'all bytes':'manifest and byte-range checks');
