// Anomaly Baku / Blender camera negative. Local coordinates here are in game axes
// (right, up, forward), converted to Blender axes when each key is inserted.
// One beat is 15 frames. The two measures after the last downbeat belong to the title.
const scene=C.scene;
const film=[];
const starts={};
let running=0;
const pan={subject:"pan",tool:0,plant:0,hands:0,heading:-48};
const mine={subject:"cut",tool:7,plant:6,hands:2,claim:0};
const trail={subject:"ride",tool:0,plant:1,ride:1,road:-1898,speed:12.3};
const face={subject:"cut",tool:16,plant:16,hands:12,claim:15,gear:true};
const H=(name,beats,stage,phase,light,speed,keys,overlay="",more={})=>{
  film.push({name,frames:beats*15,start:running,phase,light,rate:speed,overlay,progress:.39,...stage,...more,keys});
  starts[name]=running;running+=beats*15;
};
// The score runs at 96 bpm. Eight beats make the final hold.
// All the equipment and titles below are rendered by the game camera.
const close={mm:49,iris:3.3};
const macro={mm:27,iris:5.1};
H("Gravity",3,mine,.671,.373,.357,[
    [0,-4.04,3.156,9.341,-5.446,3.46,10.874,49],
    [1,-3.836,2.956,9.712,-5.516,2.834,10.91,49]],"",{mm:34,iris:3.1});
H("Basin",5,pan,.09,.079,.91,[
    [0,37,26,47,-18,6,-58,52],
    [1,25,15,23,-21,6,-35,49]],"place",{subject:"world"});
H("Alder",4,pan,.105,.209,.636,[
    [0,2.643,1.237,2.783,-.592,.56,.679,39],
    [1,1.856,.837,1.916,-.474,.542,.531,38]],"pan",close);
H("Flakes",3,{...pan,subject:"bowl"},.506,.239,.497,[
    [0,.326,.511,.443,.073,.022,.017,31],
    [1,.089,.495,.351,.002,.011,.008,34]],"",macro);
H("Timing",4,pan,.034,.311,.917,[],"",{hud:true,scene:"concentrate",speed:63});
H("FirstSluice",4,{...pan,tool:1,plant:1,subject:"pan"},.367,.369,.676,[
    [0,2.46,1.427,2.78,-.273,.913,.571,42],
    [.57,1.76,1.476,2.824,-.391,1.022,.62,43],
    [1,.942,1.512,2.978,-.396,.964,.658,46]],"",close);
H("Weigh",5,{...pan,subject:"scale"},0,.17,1,[],"",{hud:true,scene:"weigh"});
H("FourWheels",4,trail,.05,.62,1,[
    [0,-3.148,1.71,3.96,.053,1.09,-.119,42],
    [1,-1.786,.81,3.427,0,.921,.142,42]],"",{...close,road:-1898,speed:12.8});
H("Mile",4,trail,.18,.222,.856,[
    [0,-18.236,10.127,-27.167,1.338,.565,.061,47],
    [1,-26.78,14.279,-28.407,1.203,.718,2.62,49]],"land",
    {subject:"cross",road:1368,stroke:-13.276,speed:12.273,ride:4});
H("Chart",3,trail,0,.26,.7,[],"",{claim:2,hud:true,scene:"map"});
H("Crew",3,{...mine,hands:8,claim:7},.55,.56,.26,[],"",{hud:true,scene:"crew"});
H("Shift",4,{...mine,hands:8,claim:7,gear:true},.4,.856,.961,[
    [0,-3.178,1.341,-5.752,-1.349,1.127,.115,36],
    [1,-1.623,1.514,-5.42,-1.186,1.194,.1,35]],"crew",{...close,scene:"portrait",stroke:.366});
H("PartsCounter",4,{...mine,claim:4,ride:2,tool:5,plant:5},.09,.423,1,[],"",{hud:true,scene:"outfit"});
H("Iron",4,mine,.068,.351,.631,[
    [0,-6.369,1.54,17.61,1.781,2.194,12.67,49],
    [1,-6.621,2.34,18.36,1.72,2.736,11.946,48]],"iron");
H("Lift",2,mine,.252,.425,.549,[
    [0,-4.412,2.28,16.627,-.515,1.988,14.547,45],
    [1,-4.195,3.391,16.911,-.808,3.083,14.074,46]],"",{mm:72,iris:2.63});
H("Cab",4,{...mine,claim:5},.432,.66,.69,[],"",{hud:true,scene:"cab"});
H("Shower",4,mine,.641,.45,.368,[
    [0,-2.57,3.68,13.26,-5.3,3.04,10.82,49],
    [1,-3.56,4.07,13.91,-5.32,3.13,10.82,49]],"",{mm:58,iris:2.91});
H("Screen",2,{...mine,plant:4,subject:"wash"},.783,.37,.54,[
    [0,1.03,4.849,-6.423,.139,2.61,-4.037,46],
    [1,.391,4.267,-5.839,-.034,2.527,-4.395,48]],"",close);
H("Turn",2,{...mine,subject:"wash"},.72,.329,1,[
    [0,-.64,3.296,-8.053,.12,2.846,-5.808,42],
    [1,.317,2.884,-6.919,0,2.827,-4.808,44]],"",{mm:47,iris:3.47});
H("Tipping",4,{...mine,tool:8,plant:9,claim:5,hands:4,gear:true,subject:"truck"},.34,.662,.923,[
    [0,-8.447,3.77,-6.71,-.048,2.421,-1.078,41],
    [1,-6.971,1.894,-5.236,-.196,2.853,-.972,49]],"",{haulTime:25.876});
H("Shovel",4,face,.225,.338,.622,[
    [0,-7.26,3.46,19.39,1.1,3.737,12.476,52],
    [1,-6.92,3.861,20.237,1.23,4.181,12.38,53]],"cuts");
H("Wide",4,face,.566,.284,.797,[
    [0,-12.976,10.673,24.579,-3.587,3.583,9.76,46],
    [1,-22.306,19.014,27.744,-4.834,2.984,8.36,50]]);
H("CleanUp",5,{...face,subject:"scale"},.017,.148,.813,[
    [0,-.257,.287,.383,.028,.151,-.028,36],
    [.58,-.091,.221,.391,.006,.141,-.009,34],
    [1,.089,.234,.361,.017,.113,-.006,34]],"pay",{scene:"gold",mm:24,iris:6.4});
H("LastLight",3,pan,.178,.962,.483,[
    [0,-4.338,.351,-1.354,-.168,.64,.194,30],
    [1,-5.546,.57,-2.472,.024,.785,.166,33]],"",{mm:46,iris:4.4});
H("Bill",8,mine,.187,.219,.619,[
    [0,8.883,2.568,18.81,-1.514,2.807,6.93,45],
    [1,9.271,3.272,19.177,-1.763,2.89,6.399,45]],"end");
// The game's title loop shares the trailer's lens and field placement.
const title={name:"Attract",start:running+24,frames:576,keys:[
  [0,9.11,2.76,19.106,-1.475,2.882,6.679,45],
  [.5,8.358,2.165,18.184,-1.069,2.821,7.14,46],
  [1,9.11,2.76,19.106,-1.475,2.882,6.679,45]]};
if(running!==1440)return {wrongLength:running,starts};
// The ending runs in the game with the player's own crew and equipment.
// Each sight line is local to its subject. Keep the final aerial slower
// than the group shot so the land office can overprint the certificate.
const closing=[];
let after=title.start+title.frames+25;
function closingTake(name,frames,keys){
   closing.push({name,start:after,frames,keys,overlay:"closing"});
   after+=frames+10;
}
closingTake("First gold",126,[
 [0,1.155,1.179,2.22,.372,.559,.502,42.8],
 [.53,1.433,1.311,2.479,.573,.592,.531,42.85],
 [1,1.715,1.411,2.741,.735,.653,.515,43.7]]);
closingTake("The nursery",114,[
 [0,-22.016,1.417,4.326,-26.885,1.207,9.148,39.8],
 [1,-22.886,1.24,5.29,-27.612,1.096,10.69,42.9]]);
closingTake("Last shift",174,[
 [0,.427,1.695,-6.711,.043,1.093,.191,32],
 [.65,.071,1.609,-5.939,.031,1.07,.173,34.71],
 [1,-.098,1.587,-5.77,.014,1.053,.17,35.3]]);
closingTake("Divide",150,[
 [0,-11.45,7.31,-12.781,-.116,2.538,9.48,44.16],
 [.51,-19.884,14.92,-18.438,-2.54,4.028,10.16,44.81],
 [1,-31.968,26.442,-21.662,-5.206,6.472,10.52,46.15]]);
for(const thing of Array.from(D.objects))D.objects.remove(thing,{do_unlink:true});
for(const c of Array.from(D.cameras))if(c.users===0)D.cameras.remove(c);
for(const a of Array.from(D.actions))if(a.users===0)D.actions.remove(a);
for(const m of Array.from(scene.timeline_markers))scene.timeline_markers.remove(m);
function node(name,data){
  const obj=D.objects.new(name,data);
  scene.collection.objects.link(obj);return obj;
}
let count=0;
function track(o,path,axis,keys){
  if(!o.animation_data){o.animation_data_create();o.animation_data.action=D.actions.new(o.name+" curve");}
  const fc=o.animation_data.action.fcurve_ensure_for_datablock(o,path,{index:axis});
  for(const [f,v] of keys){
    const p=fc.keyframe_points.insert(f,v);
    p.interpolation=keys.length===2?"LINEAR":"BEZIER";
    if(keys.length!==2){p.handle_left_type="AUTO_CLAMPED";p.handle_right_type="AUTO_CLAMPED";}
    count++;
  }
  fc.update();return fc;
}
for(const seq of [...film,title,...closing]){
  const label=String(seq.start+1).padStart(4,"0")+" "+seq.name;
  const marker=scene.timeline_markers.new(label,{frame:1+seq.start});
  const samples=[];
  if(seq.keys.length){
    const cam=node(label,D.cameras.new(label+" optics"));
    cam.data.sensor_fit='HORIZONTAL';
    cam.data.sensor_width=36;
    const aim=node(label+" focus",null);
    aim.empty_display_type="SPHERE";aim.empty_display_size=.165;
    let look=cam.constraints.new("TRACK_TO");
    look.target=aim;look.track_axis="TRACK_NEGATIVE_Z";look.up_axis="UP_Y";
    if(!scene.camera)scene.camera=cam;
    marker.camera=cam;
    const curves=[];
    for(let j=1;j<=6;j++){
      const o=j<4?cam:aim;
      curves.push(track(o,"location",[0,2,1][(j-1)%3],seq.keys.map(a=>[1+seq.start+a[0]*seq.frames,a[j]])));
    }
    curves.push(track(cam.data,"lens",0,seq.keys.map(a=>[1+seq.start+a[0]*seq.frames,10.125/Math.tan(a[7]*Math.PI/360)])));
    for(let f=0;f<=seq.frames;f++){
       for(let i=0;i<7;i++){
          let v=curves[i].evaluate(f+1+seq.start);
          if(i===6)v=Math.atan(10.125/v)*360/Math.PI;
          samples.push(Math.round(v*100000)/100000);
       }
    }
  }
  // The three insert shots are rostrum moves over the live game sheets.
  // Store x/y as normalized registration points, z as magnification.
  const sheets={Chart:[[.391,.53,1.102],[.48,.52,1.004]],
                Crew:[[.446,.476,1.006],[.537,.479,1.081]],
                PartsCounter:[[.468,.51,1.087],[.538,.49,1.001]]};
  if(sheets[seq.name]){
    const rig=node(label+" platen",null);
    const xyz=sheets[seq.name][0].map((_,i)=>track(rig,"location",i,
      sheets[seq.name].map((v,k)=>[1+seq.start+k*seq.frames,v[i]])));
    seq.platen=Array.from({length:seq.frames},(_,i)=>
      xyz.map(fc=>Math.round(fc.evaluate(i+seq.start+1)*100000)/100000)).flat();
  }
  if(seq.overlay){
    const graphic=node(label+" type guide",null);
    const linger=Math.min(.26,12/seq.frames);
    const keys=[[0,0],[linger,1],[1-linger,1],[1,0]];
    const path=track(graphic,'location',0,keys.map(a=>[1+seq.start+a[0]*seq.frames,a[1]]));
    seq.alpha=Array.from({length:seq.frames},(_,i)=>Math.round(path.evaluate(i+seq.start+1)*1000)/1000);
  }
  seq.path=samples;
  delete seq.keys;
}
scene.frame_start=1;scene.frame_end=after-9;scene.frame_set(1);
fs.write("Game/Assets/Resources/Art/Attract.json",JSON.stringify(title));
fs.write("Art/Baku/Negative.json",JSON.stringify({views:film}));
fs.write("Game/Assets/Resources/Art/Closing.json",JSON.stringify({takes:closing}));
const saved=await ba.session.save({path:params.output,compress:true});
return {count,shots:film.length,frames:running,starts,file:saved.path};
