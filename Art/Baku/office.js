// Overhead exposures for the assay office, survey office and motor pool.
// Station pitch is 2,420 units of half a millimetre on the work surface.
import {Vector} from "mathutils";
const scene=C.scene;
const setup=["Records","Fieldwork","Spares"];
const add=(name,data)=>{const o=D.objects.new(name,data);scene.collection.objects.link(o);return o;};
const sun=(id,a,tint,power,radius)=>{
    const bulb=D.lights.new(id,"SUN");
    bulb.energy=power;bulb.angle=radius*Math.PI/180;bulb.color=tint;
    const lamp=add(id,bulb);
    lamp.rotation_euler=Vector(a).to_track_quat("Z","Y").to_euler();
};
scene.render.engine='CYCLES';scene.render.film_transparent=false;
scene.render.image_settings.file_format="PNG";scene.render.image_settings.color_mode="RGB";
scene.render.resolution_x=3000;scene.render.resolution_y=1800;scene.render.resolution_percentage=100;
scene.view_settings.view_transform="AgX";scene.view_settings.look="AgX - Medium High Contrast";
scene.view_settings.exposure=.28;
scene.cycles.max_bounces=8;scene.cycles.transmission_bounces=7;scene.cycles.use_denoising=true;
scene.world.use_nodes=false;scene.world.color=[.292,.328,.384];
sun("Office window",[-4.72,2.813,5.56],[1,.871,.689],3.64,5.3);
sun("North wall",[4.36,3.672,2.473],[.777,.936,1],.78,41);
sun("Warm timber",[-.96,-2.618,1.283],[.98,.815,.628],.5,54);
for (const m of Array.from(scene.timeline_markers))scene.timeline_markers.remove(m);
for (const [i,label] of setup.entries()){
    let lens=D.cameras.new("Copy stand "+label);
    lens.type="ORTHO";lens.ortho_scale=.90;lens.clip_start=.025;lens.clip_end=4;
    let cam=add("Table "+label,lens);
    cam.location=[i*1.21,0,.76];cam.rotation_euler=[0,0,0];
    let m=scene.timeline_markers.new(label,{frame:i+1});
    m.camera=cam;
    if(i===0)scene.camera=cam;
}
scene.frame_start=1;scene.frame_end=setup.length;scene.frame_set(1);C.view_layer.update();
return {stations:setup,objects:D.objects.length};
