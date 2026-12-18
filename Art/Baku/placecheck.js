import {Vector} from "mathutils";
// Check the closest rigid neighbours on the prop tableaus after office.js.
// Each mesh keeps its own modifier stack and world transform.
const listing=Array.from(D.objects);
const children=o=>Array.from(o.children_recursive).filter(a=>a.type==='MESH');
const candidates=['Assay vial','Dividers','Enamel cup','Pocket compass','Ring spanner','Rule','Specimen tray','Steel punch','Survey pencil','Hex nut','Washer','Felt','Writing pad'];
let groups=[];
for(const obj of listing) {
    if(!obj.parent||obj.parent.parent||!candidates.includes(obj.name.split('.')[0]))continue;
    let parts=obj.type==='EMPTY'?children(obj):[obj];
    parts=parts.filter(a=>a.dimensions[0]+a.dimensions[1]+a.dimensions[2]>.012);
    groups.push([obj.name,parts.map(p=>{
        const v=Array.from(p.bound_box,v=>Array.from(p.matrix_world.to_3x3().matmul(Vector(Array.from(v)))).map((d,j)=>d+p.matrix_world[j][3]));
        const b=[0,1,2].map(j=>[Math.min(...v.map(q=>q[j])),Math.max(...v.map(q=>q[j]))]);
        return {name:p.name,b};
    })]);
}
let pairs=[],owners=[];
for(let i=1;i<groups.length;i++)for(let j=0;j<i;j++){
    const [label,items]=groups[i], [other,targets]=groups[j];
    if(label.startsWith('Writing pad')&&other.startsWith('Felt'))continue;
    for(const a of items)for(const b of targets){
        if(a.b.every(([l,h],k)=>b.b[k][1]+.0006>=l&&b.b[k][0]-.0006<=h)){
            pairs.push({a:a.name,b:b.name});
            owners.push([label,other]);
        }
    }
}
if(!pairs.length)return {pairs:0};
const proof=[];
for(let start=0;start<pairs.length;start+=64)
    proof.push(await ba.spatial.clearance({pairs:pairs.slice(start,start+64),frame:1,contact_mm:.12,near_gap_mm:1}));
return {owners,pairs,proof};
