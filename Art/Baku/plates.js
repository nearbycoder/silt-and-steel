// Baku still cameras. Each station has its own products, a fixed lens and light direction.
// Start each session with Motion.blend. The camera cuts select one print per frame.
import { Vector } from "mathutils";
const scene=C.scene, roster=params.people;
const book=JSON.parse(String.fromCharCode(...fs.read_bytes('Game/Assets/Resources/Art/Liveries.json')));
const gallery=roster ? Array.from({length:12},(_,i)=>'Crew'+String(i).padStart(2,'0')) :
 ['Pan','Spade','Boost','Sluice','Quad','Backtrail','Pickup','Longbed','Racer','Hauler',
  'Scale','Cache','FieldPump','Tank','LightTower','AssayDesk','Boots',...book.orders];
const rad=Math.PI/180, result=[];
scene.frame_set(1);
const originals=Array.from(D.objects);
for (const obj of originals) {
    obj.hide_render=true;obj.hide_viewport=true;
}
const lookup=n=>D.objects.get(n);
const add=(name,data)=>{const o=D.objects.new(name,data);scene.collection.objects.link(o);return o;};
function sun(name,direction,angle,color,power) {
    let light=D.lights.new(name,"SUN");
    light.angle=angle*rad;light.color=color;light.energy=power;
    const o=add(name,light);o.rotation_euler=Vector(direction).to_track_quat("Z","Y").to_euler();
}
if (!scene.world) scene.world=D.worlds.new("Northern daylight");
scene.world.use_nodes=false;
scene.world.color=roster?[.216,.251,.274]:[.47,.55,.61];
sun("Softbox",[-4.6,5.1,roster?3.65:5.7],roster?22:13,[1,.924,.81],roster?2.67:3.81);
sun("Halo",[1,-3,2],9,[.88,.965,1],4.6);
sun("Bounce",[5,4,roster?.2:2],22,[.79,.867,1],roster?.62:1.02);
scene.render.engine='CYCLES';scene.render.film_transparent=true;
scene.render.image_settings.file_format="PNG";
scene.render.image_settings.color_mode="RGBA";
scene.render.resolution_x=roster?384:600;scene.render.resolution_y=roster?384:416;
scene.render.resolution_percentage=100;
scene.view_settings.view_transform="AgX";
scene.view_settings.look="AgX - Medium High Contrast";
scene.view_settings.exposure=.56;
scene.cycles.max_bounces=4;scene.cycles.use_denoising=true;
for(const m of Array.from(scene.timeline_markers))scene.timeline_markers.remove(m);
const finishes=new Map();
function enamel(hex){
    if(finishes.has(hex))return finishes.get(hex);
    const mat=D.materials.new("Fleet "+hex);
    mat.use_nodes=true;
    const c=[0,2,4].map(p=>Math.pow(parseInt(hex.slice(p,p+2),16)/255,2.2));
    mat.diffuse_color=[...c,1];
    const core=mat.node_tree.nodes.get("Principled BSDF");
    core.inputs.get("Base Color").default_value=[...c,1];
    core.inputs.get("Metallic").default_value=.235;
    core.inputs.get("Roughness").default_value=.43;
    finishes.set(hex,mat);
    return mat;
}
for (const [i,article] of gallery.entries()){
    const trim=typeof article==='object'?article:null;
    const name=trim?trim.model:article;
    const label=trim?(trim.width?'Dig':'Wash')+String(trim.tier).padStart(2,'0'):name;
    const body=lookup(name);
    if(!body)throw Error("No model for "+label);
    const cx=i*49;
    const source=[body,...body.children_recursive],objects=[];
    const frame=name==="Loader"?1133: name==="Hauler"?1564: 937;
    const rig=["Mini","Excavator","Shovel"].includes(name);
    const prefix=trim?'Fit'+String(trim.tier).padStart(2,'0'):'';
    const eligible=obj=>{
        const key=obj.name.split('.').pop();
        if(key.startsWith("Fit")&&(!trim||!key.startsWith(prefix)))return false;
        if(name==="Scale"&&/^Scale\.(Bench|Jars|Ledger|Scoop|Packet|Assayer|AssayOffice|Milli|Kilo)/.test(obj.name))return false;
        if(roster&&['Pencil','Board','Socket','Signal','Rake'].includes(key))return false;
        return true;
    };
    for(const obj of source)obj.hide_viewport=false;
    scene.frame_set(frame);C.view_layer.update();
    if(name==="Mini"||name==="Shovel"){
        // These two machines use the reference excavator's full Baku linkage.
        for (const part of ["Boom","Stick","Rocker","Dogbone","Bucket"]){
            const joint=lookup(name+"."+part);
            if(joint.animation_data)joint.animation_data_clear();
            joint.rotation_euler=lookup("Excavator."+part).rotation_euler.toArray();
        }
    }
    if(["Spade","Boost"].includes(name))body.rotation_euler=[-.81,.47,-.12];
    body.location=[cx,0,0];
    if(roster){
        for(const obj of source)if(obj.animation_data){
            obj.animation_data_clear();obj.rotation_euler=[0,0,0];
        }
        body.rotation_euler=[0,0,([17,-30,24,-18,27,-21,33,-24,6,-25,19,-26][i])*rad];
        lookup(name+".Head").rotation_euler=[(1.2+Math.sin(i*2)*5)*rad,Math.cos(i*4.1)*.058,-body.rotation_euler.z*.487];
    }
    C.view_layer.update();
    // Freeze the evaluated pose, including both ends of every hydraulic ram.
    // Copies share the mesh data. Object material overrides preserve the
    // original library and allow each order to wear its own enamel colours.
    for(const part of source){
        if(!eligible(part)||part.type!=="MESH"||!part.data.vertices.length)continue;
        const node=add(label+' / '+part.name,part.data);
        node.matrix_world=part.matrix_world;
        if(trim){
            for(const slot of Array.from(node.material_slots)){
                const id=slot.material?.name;
                let hex=null;
                if(book.primers[name].includes(id)||id==='fleetcoat')hex=trim.coat;
                if(id==='fleetstripe'||(id==='railgold'&&!trim.width&&name!=='Banker'))hex=trim.stripe;
                if(hex){slot.link='OBJECT';slot.material=enamel(hex);}
            }
        }
        objects.push(node);
    }
    for(const obj of source)obj.hide_viewport=true;
    C.view_layer.update();
    const lens=D.cameras.new("Print "+label);
    lens.type="ORTHO";lens.clip_start=.008;lens.clip_end=38;
    const cam=add("Plate "+label,lens);
    const direction=(roster?[.08,1,.062]:name==="Pan"?[.43,1,.93]:
       ["Spade","Boost"].includes(name)?[-.18,1,.38]:
       name==="AssayDesk"?[.84,-1.65,.88]:name==="Loader"?[-1.54,1,.58]:rig?[-2.4,1,.92]:name==="Sluice"?[1.86,-1.1,1.3]:
       ["Drift","Trommel","Twin","Shaker","Banker","Belt"].includes(name)?[-1.72,-1,.831]:[-1,1,.524]);
    const eye=Vector(direction).normalized(), q=eye.to_track_quat("Z","Y");
    cam.rotation_euler=q.to_euler();
    if(roster){
        cam.location=Vector([cx,0,1.617]).add(eye.mul(3));lens.ortho_scale=.491;
    } else {
        let lo=[1e6,1e6,1e6],hi=[-1e6,-1e6,-1e6];
        for(const obj of objects)if(!obj.hide_render&&obj.type==="MESH"&&obj.data.vertices.length){
            const view=q.inverted().to_matrix().to_4x4().matmul(obj.matrix_world);
            for(let p of Array.from(obj.bound_box)){
                const v=view.matmul(Vector(Array.from(p)));
                for(let a=0;a<3;a++){lo[a]=Math.min(lo[a],v[a]);hi[a]=Math.max(hi[a],v[a]);}
            }
        }
        let target=q.to_matrix().matmul(Vector(hi.map((v,i)=>(v+lo[i])*.5)));
        lens.ortho_scale=Math.max(hi[0]-lo[0],(hi[1]-lo[1])*(600/416))*1.04;
        cam.location=target.add(eye.mul(17));
    }
    const m=scene.timeline_markers.new(label,{frame:i+1}); m.camera=cam;
    if(i===0) scene.camera=cam;
    result.push([i+1,label,Math.round(lens.ortho_scale*100)/100]);
}
scene.frame_start=1;scene.frame_end=gallery.length;scene.frame_set(1);C.view_layer.update();
return {result};
