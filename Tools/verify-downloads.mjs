// Check a release set against its shipping list and the links in Pages.
// macOS or Linux with Node.js, bsdtar/tar and unzip.
import fs from 'node:fs';
import path from 'node:path';
import assert from 'node:assert/strict';
import {execFileSync} from 'node:child_process';
import {createHash} from 'node:crypto';
import {fileURLToPath} from 'node:url';
import {gunzipSync} from 'node:zlib';

const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..');
const dir=path.resolve(process.argv[2]||path.join(root,'Builds','Release'));
const docs=path.join(root,'docs');
const notices=fs.readFileSync(path.join(root,'Game/Assets/StreamingAssets/Notices.txt'));
assert.match(notices.toString(),/The Anton Project Authors/);
assert.match(notices.toString(),/Copyright © 2017 IBM Corp/);
assert.match(notices.toString(),/FXAA3_11/);
assert.deepEqual(fs.readFileSync(path.join(docs,'play/StreamingAssets/Notices.txt')),notices,'Web notices');
const html=fs.readFileSync(path.join(docs,'index.html'),'utf8');
const listed=[...html.matchAll(/href="https:\/\/github\.com\/nearbycoder\/silt-and-steel\/releases\/download\/v0\.9\.0\/([-\w.]+)"/g)].map(m=>m[1]);
const lines=fs.readFileSync(path.join(dir,'SHA256SUMS.txt'),'utf8').trim().split(/\r?\n/);
const contents={
    'macOS-arm64.zip':['Silt and Steel.app/Contents/MacOS/Silt _ Steel','Silt and Steel.app/Contents/Info.plist'],
    'Windows-x64.zip':['Silt and Steel/SiltAndSteel.exe','Silt and Steel/UnityPlayer.dll','Silt and Steel/Managed/Assembly-CSharp.dll'],
    'Linux-x64.tar.gz':['Silt and Steel/SiltAndSteel.x86_64','Silt and Steel/UnityPlayer.so'],
    'Android-arm64.apk':['AndroidManifest.xml','lib/arm64-v8a/libunity.so','classes.dex'],
    'iOS-Xcode.zip':['iOS/Unity-iPhone.xcodeproj/project.pbxproj','iOS/Info.plist','iOS/main.m',
        'iOS/Unity-iPhone.xcodeproj/xcshareddata/xcschemes/Unity-iPhone.xcscheme',
        'iOS/Runtime/iphoneos/UnityFramework.framework/UnityFramework',
        'iOS/Runtime/iphonesimulator/UnityFramework.framework/UnityFramework',
        'iOS/Shared/resources.assets','iOS/Shared/Raw/Notices.txt'],
    'iOS-unsigned.ipa':['Payload/SiltSteel.app/Info.plist','Payload/SiltSteel.app/SiltSteel'],
    'iOS-Simulator-arm64.zip':['SiltSteel.app/Info.plist','SiltSteel.app/SiltSteel'],
    'Trailer-1080p.mp4':[]
};
const names=Object.keys(contents).map(x=>'Silt-and-Steel-'+x);
assert.deepEqual([...new Set(listed)].sort(),[...names].sort(),'Check the release links on Pages');
assert.deepEqual(lines.map(line=>line.split('  ')[1]).sort(),names.sort(),'Release manifest');
for (const line of lines) {
    const [sha,name]=line.split('  '),file=path.join(dir,name);
    const hash=createHash('sha256');
    for await(const buf of fs.createReadStream(file))hash.update(buf);
    assert.equal(hash.digest('hex'),sha,'Checksum mismatch '+name);
    const want=contents[name.slice('Silt-and-Steel-'.length)];
    if(want.length){
        const tgz=name.endsWith('.tar.gz');
        const files=execFileSync(tgz?'tar':'unzip',[tgz?'-tzf':'-Z1',file],{encoding:'utf8',maxBuffer:16*1024*1024}).trim().split(/\r?\n/);
        if(!tgz)execFileSync('unzip',['-tqq',file],{stdio:'inherit'});
        for(const entry of want)assert(files.includes(entry),'Missing '+entry);
        const notice=files.filter(x=>x.endsWith('/Notices.txt'));
        assert.equal(notice.length,1,'Missing player notices in '+name);
        const bundled=execFileSync(tgz?'tar':'unzip',[tgz?'-xOzf':'-p',file,notice[0]]);
        assert.deepEqual(bundled,notices,'Notices mismatch in '+name);
        const bad=files.filter(x=>/BackUpThisFolder|ButDontShip|Il2CppOutputProject|\.dSYM\/|\/xcuserdata\/|__MACOSX|(^|\/)\.\.(\/|$)|^\//i.test(x));
        assert.equal(bad.length,0,'Unexpected '+bad.slice(0,4).join(', '));
    }
    console.log('Verified',name,fs.statSync(file).size);
}
const build=path.join(docs,'play/Build');
let total=0;
for(const suffix of ['loader.js','framework.js.unityweb','data.unityweb','wasm.unityweb']){
    const file='Web.'+suffix;
    const data=fs.readFileSync(path.join(build,file));
    total+=data.length;
    assert(data.length<100*1024*1024&&data.length>10000,file);
    const unpacked=suffix.endsWith('unityweb')?gunzipSync(data):data;
    if(suffix.startsWith('wasm'))assert.equal(unpacked.readUInt32LE(0),0x6d736100);
    if(suffix.startsWith('data'))assert.equal(unpacked.toString('ascii',0,15),'UnityWebData1.0');
}
assert(fs.statSync(path.join(docs,'media/trailer.mp4')).size<100*1024*1024);
console.log('Verified web payload',total,'bytes.');
