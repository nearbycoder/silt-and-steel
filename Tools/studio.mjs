// Regenerate art in a project checkout. All geometry is in metres.
// Run from a clean copy if you have edited any blend or exported files.
import fs from 'node:fs';
import path from 'node:path';
import {spawnSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
import assert from 'node:assert/strict';

const root=fileURLToPath(new URL('../',import.meta.url));
const abs=(...files)=>path.join(root,...files);
const job=process.argv[2],proof=process.argv.includes('--proof');
const options=['models','forest','desks','typeset','sound','motion','cameras','fit','catalog','photos','office'];
if(!options.includes(job))throw Error('Pass one of '+options.join(', '));
const work=abs('Builds','Studio');
fs.mkdirSync(work,{recursive:true});
const staging=fs.mkdtempSync(path.join(work,job+'-'));
console.log('Studio output',staging);
const model=name=>abs('Art/Blender',name+'.blend');
const animation=name=>abs('Art/Baku',name+'.blend');
const session='studio-'+path.basename(staging).toLowerCase();
const blender=process.env.BLENDER||'blender';
const ba=process.env.BAKU||'ba';
function run(bin,args,label){
    const res=spawnSync(bin,args,{cwd:root,encoding:'utf8',maxBuffer:128*1024*1024});
    if(res.error)throw res.error;
    const log=path.join(staging,label);
    fs.writeFileSync(log,res.stdout);
    if(res.stderr)fs.writeFileSync(log+'.stderr',res.stderr);
    if(res.status!==0){
        console.error(res.stdout.slice(-700),res.stderr.slice(-700));
        throw Error('Check '+log);
    }
    return res.stdout;
}
function node(file){
    run(process.execPath,[file],path.basename(file)+'.log');
}
function script(file,scene){
    const result=run(blender,['-b',...(scene?[scene]:['--factory-startup']),
        '--disable-autoexec','--python-exit-code','1','--python',abs('Art/Blender',file+'.py')],file+'.log');
    console.log(result.trim().split('\n').slice(-6).join('\n'));
}
function baku(op,args=[],label=op){
    return JSON.parse(run(ba,['--session',session,op,...args],label+'.json'));
}
function psych(name,params={}){
    return baku('script',['Art/Baku/'+name+'.js','--root',root,'--params',JSON.stringify(params)],name).result;
}
function newScene(file,action){
    // Work only in a new session. Do not reset an artist's open scene.
    if(file)baku('session.open',['--path',file]);
    else baku('session.reset',['--json',JSON.stringify({width:1920,height:1080,fps:24})]);
    try{
        baku('scene.inspect');
        action();
    }finally{baku('session.shutdown');}
}
function render(){
    const office=job==='office',people=job==='photos';
    const [width,height,samples]=office?[3600,2160,72]:people?[384,384,50]:[600,416,40];
    newScene(office?model('Office'):animation('Motion'),()=>{
        let list;
        if(office){
            list=psych('office').stations.map((name,i)=>[i+1,name]);
            psych('placecheck');
        }else list=psych('plates',{people}).result;
        assert.equal(list.length,office?3:people?12:46);
        const frames=list.map(([n])=>n);
        const sheet=path.join(staging,'proof.png');
        baku('render.contact_sheet',['--json',JSON.stringify({
            path:sheet,frames,preset:'workbench',tile_width:office?480:240,tile_height:office?288:people?240:166,
            cols:office?1:people?6:5
        })]);
        console.log('Proof',sheet);
        if(proof)return;
        const seq=baku('render.sequence',['--json',JSON.stringify({
            out_dir:staging,frame_start:1,frame_end:frames.at(-1),width,height,samples,device:'CPU'
        }),'--background']);
        const done=baku('job.wait',['--json',JSON.stringify({job_id:seq.job_id,timeout_ms:1800000})]);
        assert.equal(done.state,'succeeded','See '+staging);
        assert.equal(done.frames_done,list.length);
        const out=abs('Game/Assets/Resources',office?'Office':'Catalog');
        fs.mkdirSync(out,{recursive:true});
        for(const [frame,name] of list){
            const f='frame_'+String(frame).padStart(4,'0')+'.png';
            fs.copyFileSync(path.join(staging,f),path.join(out,name.replace('Miner.','')+'.png'));
        }
        node('Tools/clean-plates.mjs');
    });
}
switch(job){
    case 'typeset':
        for(const name of ['signs','registry','parts','seams','album','mill','monitor','pin','wash'])
            node('Art/Brand/'+name+'.cjs');
        break;
    case 'sound':
        for(const name of ['valley','foley','score'])node('Art/Sound/'+name+'.cjs');
        break;
    case 'models':
        script('pack');
        script('portable',model('Foundry'));
        break;
    case 'forest':
        script('forest');
        for(const file of ['Nursery','Thicket'])script('portable',model(file));
        node('Tools/clean-plates.mjs');
        break;
    case 'desks':
        node('Art/Brand/desk.cjs');
        script('desk');
        script('portable',model('Office'));
        break;
    case 'motion':
        newScene(model('Foundry'),()=>{
            const r=psych('motion',{output:animation('Motion')});
            console.log('Clips',r.clips.length);
            assert.equal(r.clips.length,53);
            psych('footing');
        });
        script('portable',animation('Motion'));
        break;
    case 'cameras':
        newScene(null,()=>{
            const r=psych('cameras',{output:animation('Cameras')});
            console.log('Film',r.shots,'shots,',r.frames,'frames');
            assert.equal(r.frames,1440);
        });
        script('portable',animation('Cameras'));
        break;
    case 'fit':
        script('fitcheck',model('Foundry'));
        break;
    default:render();
}
