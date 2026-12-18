// Run inside a silt-motion session after motion.js. Measure both foot pins in
// the character's frame at every baked sample, including the loop boundary.
import { Vector } from "mathutils";
const bytes=fs.read_bytes("Game/Assets/Resources/Art/Motion.json");
let buffer="";
for(let i=0;i<bytes.length;i+=8192)buffer+=String.fromCharCode(...bytes.slice(i,i+8192));
const clips=JSON.parse(buffer).clips;
const lookup=name=>clips.find(c=>c.name===name);
const schedule=["rest","banksman","tend","assay","ratchet","acknowledge","lookLeft","lookRight","folded","buckles","pockets"].map(n=>{
    const c=lookup(n);
    return [c.root,c.start,c.frames];
});
const probes=[[-.037,-.054,-.117],[.037,.122,-.117],[-.043,.092,-.117]];
const original=C.scene.frame_current;
const results=[];
for(const [root,first,length] of schedule){
    const actor=D.objects.get(root);
    const soles=["FootL","FootR"].map(n=>D.objects.get(root+"."+n));
    let drift=0,ref=[],high=-1,low=1;
    for(let f=0;f<=length;f++){
        C.scene.frame_set(first+f);
        C.view_layer.update();
        const inverse=actor.matrix_world.inverted();
        let n=0;
        for(const foot of soles){
            const q=inverse.matmul(foot.matrix_world);
            for(const v of probes){
                const point=q.matmul(Vector(v)).toArray();
                high=Math.max(high,point[2]);low=Math.min(low,point[2]);
                if(!f)ref[n]=point;
                else drift=Math.max(drift,Math.hypot(...point.map((p,i)=>p-ref[n][i])));
                n++;
            }
        }
    }
    if(drift>.0003||high>.0003||low<-.002)throw Error(root+" shoe drift "+drift+" heights "+low+" "+high);
    results.push({root,samples:length+1,drift_mm:Math.round(1e6*drift)/1000});
}
// During travel the actor's origin moves exactly one stride per clip. Test
// flat sole contacts in world space and search the entire tread for ground.
const owner=D.objects.get("Miner");
for(const [name,stride,hold] of [["walk",1.476,.562],["jog",2.38,.328]]){
    const {start,frames}=lookup(name);
    let drift=0,low=1,ground=-1;
    const reference=[],soles=["FootL","FootR"].map(n=>D.objects.get("Miner."+n));
    const lugs=soles.map(f=>Array.from(f.data.vertices).map(v=>v.co.toArray()).filter(p=>p[2]<-.064));
    for(let i=0;i<=frames;i++){
        C.scene.frame_set(start+i);C.view_layer.update();
        const inverse=owner.matrix_world.inverted();
        for(let j=0;j<soles.length;j++){
            const q=inverse.matmul(soles[j].matrix_world),u=(i/frames+j*.5)%1;
            const row=q[2];
            let height=1;
            for(const p of lugs[j])height=Math.min(height,p[0]*row[0]+p[1]*row[1]+p[2]*row[2]+row[3]);
            low=Math.min(low,height);
            if(u>hold)continue;
            ground=Math.max(ground,height);
            if(u<.09||u>hold-.118)continue;
            const a=q.matmul(Vector(probes[0])).toArray().map((p,k)=>p+(k===1?u*stride:0));
            if(!reference[j])reference[j]=a;
            else drift=Math.max(drift,Math.hypot(...a.map((p,k)=>p-reference[j][k])));
        }
    }
    if(drift>.0003||ground>.0003||low<-.002)throw Error(name+" stride drift "+drift+" heights "+low+" "+ground);
    results.push({name,samples:frames+1,drift_mm:Math.round(1e6*drift)/1000});
}
C.scene.frame_set(original);return results;
