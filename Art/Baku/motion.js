// Run with Anomaly Baku in a session containing Foundry.blend. Values are measured from
// bind pose. Sampling Blender's evaluated F-curves keeps the same interpolation in Unity.
import { Euler, Vector, Matrix } from "mathutils";
const scene=C.scene, clips=[], base={}, curves={};
let start=1, clip, model, count=0;
const rad=Math.PI/180;
for(const o of Array.from(D.objects)){
    if(o.animation_data) throw Error("Reopen Foundry.blend before keying. A posed file changes the binding offsets.");
    if(o.parent) o.rotation_euler=[0,0,0];
    base[o.name]=o.location.toArray();
}
for(const a of Array.from(D.actions)) if(a.users===0) D.actions.remove(a);
function begin(name,root,frames) {
    if(clip) start+=clip.frames+12;
    clip={name,frames,start,root,tracks:[]}; model=root; clips.push(clip);
}
function key(part,axis,points,linear=false) {
    let name=part==='Root' ? model : model+'.'+part;
    const o=D.objects.get(name);
    if(!o) throw Error("Missing pivot "+name);
    const index="xyzXYZ".indexOf(axis),location=index>2,id=index%3;
    const a=location ? base[name][id]:0;
    const path=location?"location":"rotation_euler", token=name+axis;
    let fc=curves[token];
    if(!fc){
        if(!o.animation_data){
            o.animation_data_create(); o.animation_data.action=D.actions.new(name+" | Basin");
        }
        fc=o.animation_data.action.fcurve_ensure_for_datablock(o,path,{index:id});
        curves[token]=fc;
    }
    const pts=typeof points==='number'?[[0,points],[1,points]]:points;
    for(const pair of pts){
        const p=fc.keyframe_points.insert(start+pair[0]*clip.frames,a+pair[1]*(location?1:rad));
        p.interpolation=linear?"LINEAR":"BEZIER";
        if(!linear){p.handle_left_type="AUTO_CLAMPED";p.handle_right_type="AUTO_CLAMPED";}
        count++;
    }
    fc.update();
    const values=[];
    for(let j=0;j<=clip.frames;j++){
        values.push(Math.round((fc.evaluate(start+j)-a)*(location?1:1/rad)*100000)/100000);
    }
    // Preserve the prop and hip solutions at every knot before other clips add
    // neighbouring keyframes. Auto-clamped tangents across take boundaries
    // would otherwise change a few positions after the hands were fitted.
    if(!linear&&(part==="Pan"||part==="Board"||part==="Hips")){
        for(let j=0;j<=clip.frames;j++){
            const v=a+values[j]*(location?1:rad);
            fc.keyframe_points.insert(start+j,v).interpolation="LINEAR";
        }
        fc.update();
    }
    clip.tracks.push({part,axis:index,values});
}
function seq(part,axis,vals,linear=false){
    key(part,axis,vals.map((v,i)=>[i/(vals.length-1),v]),linear);
}
function mirrored(p,a,L,R){seq(p+'L',a,L);seq(p+'R',a,R);}
function both(p,a,v){key(p+'L',a,v);key(p+'R',a,v);}
function fourBar() {
    // Intersect the two coupler circles in the plane normal to the linkage pins.
    // A lookup per frame is also used for the independent hydraulic control clip.
    const angles=clip.tracks.find(t=>t.part==="Bucket"&&t.axis===0).values;
    const yoke=[],link=[];
    for(let k=0;k<=clip.frames;k++){
        const b=angles[k]*rad, f=k/clip.frames;
        const u=3.35-2.681+.286*Math.cos(b)-.229*Math.sin(b);
        const v=-.018+.286*Math.sin(b)+.229*Math.cos(b);
        const d=Math.hypot(u,v);
        const r=.591,l=.624;
        const alpha=Math.atan2(v,u)+Math.acos(Math.min(1,Math.max(-1,(r*r+d*d-l*l)/(2*r*d))));
        const beta=Math.atan2(v-r*Math.sin(alpha),u-r*Math.cos(alpha));
        yoke.push([f,alpha/rad]);link.push([f,(beta-alpha)/rad]);
    }
    key("Rocker","x",yoke,true);
    key("Dogbone","x",link,true);
}
function zBar(){
    // The loader hinge faces in the opposite direction from the excavator stick.
    const angles=clip.tracks.find(t=>t.part==="Bucket"&&t.axis===0).values;
    const crank=[],rod=[];
    for(let i=0;i<=clip.frames;i++){
        const a=angles[i]*rad,f=i/clip.frames;
        const u=3.97-2.651-.286*Math.cos(a)+.229*Math.sin(a);
        const v=-.193+.286*Math.sin(a)+.229*Math.cos(a);
        const r=.627,l=1.312,d=Math.hypot(u,v);
        const angle=Math.atan2(v,u)-Math.acos((r*r+d*d-l*l)/(2*r*d));
        const pull=Math.atan2(v-r*Math.sin(angle),u-r*Math.cos(angle));
        if(!Number.isFinite(angle))throw Error("Z-bar cannot reach pin at "+i);
        crank.push([f,angle/rad]);rod.push([f,(pull-angle)/rad]);
    }
    key("Bell","x",crank,true);
    key("Pull","x",rod,true);
}
const cylinders=["MainL","MainR","Crowd","Curl","LiftL","LiftR","HoistL","HoistR","ArtL","ArtR","Tilt"];
for(const rig of ["Mini","Excavator","Shovel","Loader","Hauler"]){
    for(const cylinder of cylinders){
        for(const side of ["Barrel","Rod"]){
            const shaft=D.objects.get(rig+"."+cylinder+side);
            if(!shaft)continue;
            const partner=D.objects.get(rig+"."+cylinder+(side==="Rod"?"Barrel":"Rod"));
            const name=shaft.name+" pivot";
            let pin=D.objects.get(name);
            if(!pin){
                pin=D.objects.new(name,null);
                scene.collection.objects.link(pin);pin.empty_display_size=.042;
            }
            pin.parent=partner.parent;pin.location=partner.location.toArray();
            const c=shaft.constraints.get("Follow pin")||shaft.constraints.new("DAMPED_TRACK");
            c.name="Follow pin";c.target=pin;c.track_axis="TRACK_Y";
        }
    }
}
function xyz(p,roll,pitch,yaw) {
    let [x,y,z]=p;
    const c=a=>Math.cos(rad*a),s=a=>Math.sin(rad*a);
    [y,z]=[c(roll)*y-s(roll)*z,s(roll)*y+c(roll)*z];
    [x,z]=[c(pitch)*x+s(pitch)*z,-s(pitch)*x+c(pitch)*z];
    return [c(yaw)*x-s(yaw)*y,s(yaw)*x+c(yaw)*y,z];
}
function handleInChest(clip,s,i){
    const track=(n,a)=>clip.tracks.find(t=>t.part===n&&t.axis===a)?.values[i]||0;
    const orient=(joint)=>Euler([0,1,2].map(a=>track(joint,a)*rad),"XYZ").to_matrix();
    let v=[0,1,0],tool=null;
    switch(clip.name){
        case "pan":case "wrist": tool="Pan";break;
        case "shovel":case "feedBank": tool="Spade"; v=s>0?[1,0,0]:[0,.804,-.595]; break;
        case "tend":tool="Rake";v=[.257,-.44,.543];break;
        case "assay":tool=s>0?"Pencil":"Board";if(s>0)v=[0,0,1];break;
        case "ratchet":tool="Socket";v=[1,0,0];break;
        case "haulSeat":case "drive":{
            const a=clip.name==="haulSeat"?0:(58-116*i/clip.frames)*rad;
            v=[-.186*Math.sin(a),.041*Math.cos(a),.181*Math.cos(a)];break;
        }
        case "ride":{
            const turn=(20-40*i/clip.frames)*rad;
            const bars=Euler([0,0,turn],"XYZ").to_matrix();
            const at=orient("Chest").inverted().matmul(bars).matmul(Vector([s,-.132,0]));
            v=at.toArray();break;
        }
        case "seat":v=[0,-.09,1];break;
    }
    const axis=tool?orient(tool).matmul(Vector(v)):Vector(v);
    return axis.normalized();
}
const digits=["Index","Middle","Ring","Little"];
// Bend is relative to the sewn, closed pose. The little finger relaxes less
// than the index. The thumb opens away from its rest on the middle phalanx.
function relax(s,vals){
    const side=s<0?"L":"R";
    const curve=(part,a,n)=>seq(part+side,a,vals.map(x=>x*n));
    digits.forEach((name,j)=>{
        curve(name,"y",-s*(13.4-1.7*j));
        curve(name+"Mid","y",-s*(54.5-2.9*j));
        curve(name+"Tip","y",-s*(64-5*j));
        curve(name,"x",7-3.4*j);
    });
    curve("Thumb","x",19);
    curve("Thumb","y",s*8);
    curve("ThumbTip","x",36);
}
function looseHands(amount){
    for(const s of [-1,1]){
        const values=amount.map((x,i)=>amount[s>0?i:amount.length-1-i]);
        relax(s,values);
        seq("Grip"+(s<0?"L":"R"),"z",values.map(v=>s*(4+v*5.8)));
    }
}
function wrapGrip(s){
    const side=s>0?"R":"L",task=clip.name;
    if(task==="pan"||task==="wrist"){
        // Pose from the glove lasts against the conical outside surface. The
        // pads at the end of each finger sit underneath, the thumb is inside.
        const joints=[[-8,1,-105.75],[-7,6,-116.25],[-7,12.5,-111],[2.25,4,-103.5]];
        for(const [j,finger] of digits.entries()){
            const [a,b,c]=joints[j];
            key(finger+side,"y",s*a);
            key(finger+"Mid"+side,"y",s*b);
            key(finger+"Tip"+side,"y",s*c);
        }
        key("Thumb"+side,"x",-36.5);
        key("Thumb"+side,"y",-s*9.25);
        key("ThumbTip"+side,"x",-13.75);
        key("ThumbTip"+side,"y",s*4.75);
    }else if(task==="assay"&&s<0){
        for(const [j,finger] of digits.entries()){
            // Fingers extend under a flat edge with the thumb opposing on top.
            key(finger+side,"y",s*(1-j*.96));
            key(finger+"Mid"+side,"y",s*(2-j));
            key(finger+"Tip"+side,"y",-s*(107-j*4.3));
        }
        key("Thumb"+side,"x",4);
        key("Thumb"+side,"y",s*3);
        key("ThumbTip"+side,"x",6);
    }else if(task==="assay"){
        key("IndexR","y",10);key("IndexMidR","y",12);key("IndexTipR","y",17);
        key("ThumbR","x",-13);key("ThumbR","y",-20);key("ThumbTipR","x",-11);
        key("MiddleR","y",6);key("MiddleMidR","y",10);key("MiddleTipR","y",12);
    }else if(task==="drive"||task==="haulSeat"||task==="ride"||task==="seat"){
        key("Index"+side,"y",-s*3);key("IndexMid"+side,"y",-s*5);
        key("Thumb"+side,"y",s*6);
    }
}
const gripCheck={frames:0,solve:0,worst:0,tuck:[]};
// An arm is two rigid links, then an offset from the wrist hinge to the
// tool. Resolve the forearm to the wrist of the fitted hand.
// The palm pin remains exactly on its target, including the extreme corners
// of the 9 by 9 manual pan take.
function fitHands(target,flare){
    const track=(name,index,frame)=>clip.tracks.find(t=>t.part===name&&t.axis===index)?.values[frame]||0;
    const point=(part,p,i)=>{
        const at=base[model+'.'+part];
        return xyz(p,track(part,0,i),track(part,1,i),track(part,2,i))
            .map((v,k)=>v+at[k]+track(part,k+3,i));
    };
    const mat=(x,y,z)=>Euler([x,y,z],"XYZ").to_matrix();
    const clamped=(v,max)=>Math.min(max,Math.max(-max,v));
    for(const s of [-1,1]){
        const side=s>0?"R":"L", a=base[model+".Arm"+side], u=base[model+".Fore"+side];
        const samples=Array.from({length:10},()=>[]);
        const hand=base[model+".Grip"+side];
        const palm=.070;
        const h=-u[2],dy=hand[1];
        const isRim=clip.name==="pan"||clip.name==="wrist";
        const pick=clip.name==="shovel"||clip.name==="feedBank";
        const centre=clip.name==="ride"||pick||clip.name==="ratchet"?s*74:
                     clip.name==="assay"&&s<0?-64:0;
        function solve([x,y,z],length){
            const d2=x*x+y*y+z*z-u[0]*u[0], k=Math.hypot(length,dy);
            if(d2>(h+k+.0000001)**2)return null;
            const bend=Math.acos(clamped((d2-h*h-k*k)/(2*h*k),1));
            // The elbow pole cannot force the hand beyond the horizontal
            // radius of the shoulder. Allow the upper arm to tuck before it
            // reaches vertical, maintaining the 12 mm lateral elbow offset.
            let abduction=-s*flare*rad;
            const lateral=(u[0]+z*Math.sin(abduction))/Math.cos(abduction);
            const radius=Math.hypot(x,y);
            if(Math.abs(lateral)>.774*radius&&Math.abs(z)>.04){
                const beyond=Math.abs(lateral)/radius-.774;
                const permitted=Math.sign(lateral)*radius*(.774+.18*Math.tanh(beyond/.18));
                for(let k=0;k<4;k++){
                    const sn=Math.sin(abduction),cs=Math.cos(abduction);
                    abduction-=(u[0]+z*sn-permitted*cs)/(z*cs+permitted*sn);
                }
            }
            const sa=Math.sin(abduction),ca=Math.cos(abduction);
            const z1=(z+sa*u[0])/ca, y1=Math.sqrt(Math.max(0,d2-z1*z1));
            const swing=Math.atan2(y1,-z1)-Math.atan2(k*Math.sin(bend),h+k*Math.cos(bend));
            const turn=Math.atan2(y,x)-Math.atan2(y1,u[0]*ca+z1*sa);
            const elbow=bend-Math.atan2(dy,length);
            const arm=mat(swing,abduction,turn);
            return {swing,abduction,turn,elbow,arm,basis:arm.matmul(mat(elbow,0,0))};
        }
        let prev=Euler([0,0,0],"XYZ");
        for(let i=0;i<=clip.frames;i++){
            const at=target(i,s,point,track).map((v,k)=>v-a[k]);
            const initial=solve(at,-hand[2]);
            if(!initial)throw Error(clip.name+" grip too far at "+i);
            let world;
            if(isRim){
                // Hold the upper lip in a fixed palm frame. With the thumb on
                // top, the last knuckles point down the 44-degree outer wall.
                const tilt=mat(...[0,1,2].map(a=>track("Pan",a,i)*rad));
                world=tilt.matmul(mat(23*rad,s*24*rad,0));
            }else{
                const reverse=clip.name==="ride"||pick||clip.name==="ratchet"&&s>0||
                              clip.name==="assay"&&s<0;
                const axis=handleInChest(clip,s,i);
                const local=initial.basis.inverted().matmul(axis).toArray().map(n=>reverse?-n:n);
                const limit=clip.name==="drive"?31:25;
                const spin=Math.atan2(-local[0],Math.max(.084,local[1]))/rad;
                let twist=clamped(centre+clamped(spin-centre,clip.name==="drive"?79:54),89);
                if(pick&&s>0){
                    // The powered spade rolls far enough to point the D grip
                    // end-on during discharge. Ease across the pole.
                    const t=Math.min(1,Math.abs(local[2]));
                    twist=twist*(1-t*t)+69*t*t;
                }
                const pitch=clamped(Math.asin(clamped(local[2],1))/rad,limit);
                world=initial.basis.matmul(mat(pitch*rad,0,twist*rad));
            }
            // Solve to the wrist 70 mm back from the pin. At full extension
            // ease toward an axial wrist until the two-link chain can reach.
            const delta=initial.basis.inverted().matmul(world).to_euler();
            const home=Vector([0,0,palm]);
            function reach(effect){
                const pose=effect===1?world:initial.basis.matmul(mat(delta[0]*effect,delta[1]*effect,delta[2]*effect));
                const off=pose.matmul(home);
                const aim=at.map((v,k)=>v+off[k]);
                const joint=solve(aim,-hand[2]-palm);
                return joint?{pose,joint}:null;
            }
            let chosen=reach(1);
            if(!chosen){
                gripCheck.tuck.push([clip.name,side,i]);
                let lo=0,hi=1;
                for(let j=0;j<11;j++){
                    const f=(lo+hi)*.5,sample=reach(f);
                    if(sample){lo=f;chosen=sample;}else hi=f;
                }
                if(!chosen)throw Error(clip.name+" wrist out of range "+side+" "+i);
            }else gripCheck.solve++;
            const {joint,pose}=chosen;
            const upper=joint.arm.matmul(Vector(u)).toArray();
            const inverse=joint.basis.inverted();
            const pin=inverse.matmul(Vector(at.map((v,k)=>v-upper[k])));
            const relative=inverse.matmul(pose);
            const wrist=relative.to_euler("XYZ",prev);
            prev=wrist;
            const shifts=pin.toArray().map((v,k)=>v-hand[k]);
            const err=relative.matmul(home).toArray().map((v,k)=>v+shifts[k]-home[k]);
            const residual=Math.hypot(...err);
            gripCheck.worst=Math.max(gripCheck.worst,residual);
            gripCheck.frames++;
            const angles=[joint.swing/rad,joint.abduction/rad,joint.turn/rad,joint.elbow/rad,
                          wrist[0]/rad,wrist[1]/rad,wrist[2]/rad,...shifts];
            angles.forEach((v,n)=>samples[n].push([i/clip.frames,v]));
        }
        for(let n=0;n<10;n++){
            const joint=n<3?"Arm":n===3?"Fore":"Grip";
            key(joint+side,"xyzxxyzXYZ"[n],samples[n],true);
        }
        wrapGrip(s);
    }
}
// Shared analytic rig for standing, walking and running. Solve in the plane
// of the kneecap, then counter-rotate the ankle to hold the shoe on the soil.
// Incorporate the 18 mm forward and 7 mm lateral offsets of the joint pins.
function legs(plant) {
    for(const s of [-1,1]){
        const side=s<0?"L":"R";
        const hip=base[model+".Thigh"+side], shin=base[model+".Shin"+side];
        const first=Math.hypot(shin[1],shin[2]), second=-base[model+".Foot"+side][2];
        const offset=Math.atan2(shin[1],-shin[2]);
        const channels=Array.from({length:7},()=>[]);
        for(let i=0;i<=clip.frames;i++){
            const {position,knee,foot}=plant(s,i);
            const [x,y,z]=xyz(position.map((v,j)=>v-hip[j]),0,0,-knee);
            const depth=Math.sqrt(x*x+z*z-shin[0]*shin[0]);
            const lean=Math.atan2(shin[0],depth)-Math.atan2(x,-z);
            const d2=depth*depth+y*y;
            if(d2>Math.pow(first+second+.00003,2))throw Error(clip.name+" boot overreach "+i+" "+Math.sqrt(d2));
            const bend=Math.acos(Math.min(1,(d2-first*first-second*second)/(2*first*second)));
            const hipSwing=Math.atan2(y,depth)+Math.atan2(second*Math.sin(bend),first+second*Math.cos(bend))-offset;
            const ankle=Euler([hipSwing+offset-bend,lean,knee*rad],"XYZ").to_matrix().inverted()
                .matmul(Euler(foot.map(v=>v*rad),"XYZ").to_matrix()).to_euler();
            [hipSwing,lean,knee*rad,offset-bend,...ankle.toArray()].forEach((v,k)=>channels[k].push([i/clip.frames,v/rad]));
        }
        for(let k=0;k<7;k++)key((k<3?"Thigh":k===3?"Shin":"Foot")+side,"xyzxxyz"[k],channels[k],true);
    }
}
function stance(width,forward,back,turn,shifts) {
    for (let j=0;j<3;j++) seq("Hips","XYZ"[j],shifts.map(v=>v[j]));
    const m=[3,4,5].map(k=>clip.tracks.find(t=>t.part==="Hips"&&t.axis===k).values);
    legs((s,i)=>({position:[s*width-m[0][i],(s<0?forward:back)-m[1][i],.116-.937-m[2][i]],
                  knee:-s*turn, foot:[0,0,-s*turn+(s<0?2:-4)]}));
}
function gait(run) {
    // Stride and support ratio correspond to the two paces in the game.
    // During stance the heel, flat sole and toe are successively the pivot.
    // Key the swing in the same world space, with clearance for the toes.
    const stride=run?2.38:1.476, hold=run?.328:.562, reach=run?.312:.356;
    const ease=t=>{t=Math.min(1,Math.max(t,0));return t*t*(3-2*t)};
    // Sample the actual lug profile. Integrating its support height moves
    // the pivot continuously from heel to toe as the sole rolls forward.
    const lugs=Array.from(D.objects.get("Miner.FootR").data.vertices)
        .map(v=>v.co.toArray()).filter(v=>v[2]<-.064);
    const support=p=>{
        const v=Math.sin(p),w=Math.cos(p);
        let h=0;
        for(const pt of lugs)h=Math.max(h,-pt[1]*v-pt[2]*w);
        return h;
    };
    function ankle(t,s){
        const side=run?.072:.095, turn=-s*(run?3.6:7);
        const up=run?7:14, down=run?-42:-33;
        const angle=up*(1-ease(t/.089))+down*ease((t-hold+.118)/.118);
        const point=p=>{
            let step=0;
            for(let j=0;j<16;j++)step-=support((j+.5)*p*rad/16)*p*rad/16;
            return xyz([0,step,support(p*rad)-.0007],0,0,turn);
        };
        if(t<=hold){
            const a=point(angle);
            return [s*side+a[0],reach-stride*t+a[1],a[2],angle,turn];
        }
        const u=(t-hold)/(1-hold);
        const a=point(down),b=point(up);
        const lo=reach-stride*hold+a[1],hi=reach+b[1];
        // Shape-preserving cubic interpolation. The initial and terminal
        // velocities are both the negative of forward travel.
        function swing(knots,entry,exit){
            let i=0;
            while(u>knots[i+1][0])i++;
            const [t0,p0]=knots[i],[t1,p1]=knots[i+1];
            const r=(u-t0)/(t1-t0),q=1-r;
            const tangent=j=>{
                if(j===0)return entry;
                if(j===knots.length-1)return exit;
                const [l,v]=knots[j-1],[t,p]=knots[j],[h,w]=knots[j+1];
                if((p-v)*(w-p)<=0)return 0;
                return 2/((t-l)/(p-v)+(h-t)/(w-p));
            };
            return (q*q*(1+2*r)*p0+r*r*(1+2*q)*p1)+(t1-t0)*q*r*(q*tangent(i)-r*tangent(i+1));
        }
        const y=swing([[0,lo],[.15,lo-(run?.11:.044)],[.5,run?-.09:-.029],[.878,hi+(run?.061:.032)],[1,hi]],
                      -stride*(1-hold),-stride*(1-hold));
        const z=swing([[0,a[2]],[.22,run?.358:.247],[.59,run?.237:.174],[.82,run?.198:.173],[1,b[2]]],.28,-.18);
        const pitch=swing([[0,down],[.219,run?-59:-39],[.52,run?-19:-4],[.864,up+3],[1,up]],0,0);
        return [s*(side+(run?.052:.026)*Math.sin(u*Math.PI))+a[0]*(1-u)+b[0]*u,y,Math.max(z,support(pitch*rad)-.0007),pitch,turn];
    }
    const poses=[];
    for(let i=0;i<=clip.frames;i++){
        const t=i/clip.frames, a=t*Math.PI*2;
        const x=-(run?.016:.027)*Math.cos(a-(run?.93:1.41)), turn=-(run?8:6)*Math.cos(a-.22);
        const feet=[ankle(t%1,-1),ankle((t+.5)%1,1)];
        const bounce=-Math.cos(2*a-(run?1.78:-.23));
        let z=(run?.883:.913)+bounce*(run?.043:.019);
        for(let j=0;j<2;j++){
            const leg=xyz([j===0?-.096:.096,0,0],0,0,turn);
            const [px,py,pz]=feet[j];
            z=Math.min(z,pz+.019+Math.sqrt(.796**2-(px-x-leg[0])**2-(py-leg[1])**2));
        }
        poses.push({x,z,turn,feet,cycle:a});
    }
    const series=(part,axis,fn)=>seq(part,axis,poses.map(fn),true);
    series("Hips","X",p=>p.x);
    series("Hips","Z",p=>p.z-.937);
    series("Hips","z",p=>p.turn);
    legs((s,i)=>{
        const {feet,x,z,turn}=poses[i];
        const [px,py,pz,pitch,yaw]=feet[s>0?1:0];
        return {position:xyz([px-x,py,pz-z],0,0,-turn),knee:yaw-turn,foot:[pitch,0,yaw-turn]};
    });
    series("Chest","x",p=>(run?-12:-5)+1.8*Math.cos(2*p.cycle-.45));
    series("Chest","z",p=>-p.turn*1.8);
    series("Chest","y",p=>(run?4:2)*Math.sin(p.cycle));
    series("Head","z",p=>p.turn*.76);
    series("Head","x",p=>(run?7:1)-1.36*Math.cos(2*p.cycle-.47));
    for(const s of [-1,1]){
        const side=s>0?"R":"L";
        series("Arm"+side,"x",p=>(run?-26:-9)+s*(run?37:22)*Math.cos(p.cycle-.36));
        series("Arm"+side,"y",p=>-s*(run?9:6)+3.2*Math.sin(p.cycle));
        series("Arm"+side,"z",p=>s*(run?12:6)+6*Math.sin(p.cycle-.72));
        series("Fore"+side,"x",p=>(run?77:24)+s*(run?17:13)*Math.cos(p.cycle-.71));
    }
}
function stow(part) {
    // Visibility of the two independent tool meshes is selected by the game.
    const o=D.objects.get("Miner."+part);
    o.hide_render=true; o.hide_viewport=true;
}

begin("rest","Miner",84);
stance(.147,.089,-.082,9,[[-.019,-.005,-.017],[-.008,.002,-.015],[.003,0,-.017],[-.019,-.005,-.017]]);
seq("Chest","x",[-2,-4,-2]);
seq("Head","z",[-5,4,1,-5]); seq("Head","x",[-3,1,-3]);
mirrored("Arm","x",[-7,-9,-7],[-8,-6,-8]);both("Fore","x",17);
looseHands([.714,.754,.702,.714]);
begin("walk","Miner",28);gait(false);looseHands([.52,.606,.69,.61,.52]);
begin("ride","Miner",30);
key("Hips","Z",-.798);
// Keep the soles planted on the two serrated footboards while the rider leans.
for(const s of [-1,1]){
    const side=s>0?"R":"L";
    const top=[69.7,0,-s*43.6],foot=[0,-s*.75,-s*9.4];
    const orientation=a=>Euler(a.map(v=>v*rad),"XYZ").to_matrix();
    const shin=orientation(top).inverted().matmul(orientation(foot)).to_euler();
    for(const [i,a] of Array.from("xyz").entries()){
        key("Thigh"+side,a,top[i]);key("Shin"+side,a,shin[i]/rad);
    }
}
seq("Chest","x",[-31,-25,-31],true);seq("Head","x",[27,21,27],true);
seq("Chest","z",[15,0,-15],true);seq("Head","z",[7,0,-7],true);
fitHands((i,s,p,t)=>{
    const grip=xyz([s*.445,.299-.352,.081],0,0,20-40*i/clip.frames);
    const aligned=xyz([grip[0],grip[1]+.352+.206,grip[2]+1.04-.874-.937+.798-.089],0,0,-t("Chest",2,i));
    return xyz(aligned,-t("Chest",0,i),0,0);
},20);

begin("pan","Miner",96);
// Kneel with the right pad at the gravel and the left sole across the current.
// The sluicing motion is authored in field coordinates, then expressed relative
// to the ribs. The two-link solve below leaves the wrists on opposite grips.
key("Hips","Z",-.441);
key("ThighL","x",94.2);key("ThighL","z",36);
key("ShinL","x",-94.2);
key("ThighR","x",14);key("ThighR","y",-5);
key("ShinR","x",-117);
const wash=[
 // fraction, lean, across, reach, height, lip angle, roll, twist, water depth, head
 [0,  -61,  .0, .595,.202,-10, 1, 0,.033,23],
 [.07,-62,-.026,.621,.196, -6,-6, 6,.035,24],
 [.14,-57, .029,.612,.273,  3, 6,-7,.021,17],
 [.22,-53,-.038,.596,.316, -3,-8, 8,.019,12],
 [.29,-56, .046,.609,.275,-12, 7,-9,.016,18],
 [.36,-57,-.041,.599,.271, -1,-6, 7,.015,16],
 [.44,-51, .033,.591,.335, -4, 5,-5,.013,10],
 [.51,-54, .009,.599,.309,-15,-6, 4,.011,13],
 [.59,-54,-.028,.617,.308, -7, 3,-2,.009,14],
 [.66,-56, .012,.625,.281,-17,-2, 2,.004,17],
 [.71,-53, .031,.613,.327,-12, 5,-5,-.003,13],
 [.78,-43, .001,.569,.457,  6, 2, 4,-.013,4],
 [.86,-41,-.015,.581,.462,  9,-5, 2,-.018,1],
 [.92,-52, .019,.609,.342,  3, 5,-3,-.005,12],
 [1,  -61,  .0, .595,.202,-10, 1, 0,.033,23]
];
key("Chest","x",wash.map(p=>[p[0],p[1]]));
key("Head","x",wash.map(p=>[p[0],p[9]]));
seq("Head","z",[0,4,-4,3,0]);
const localPan=wash.map(([u,lean,x,y,z,pitch,roll,twist])=>{
    const v=xyz([x,y,z-.585],-lean,0,0);
    const orient=a=>Euler(a.map(t=>t*rad),"XYZ").to_matrix();
    const q=orient([-lean,0,0]).matmul(orient([pitch,roll,twist])).to_euler();
    return [u,...v,q[0]/rad,q[1]/rad,q[2]/rad];
});
for(let j=0;j<6;j++){
    const initial=j>2?0:base["Miner.Pan"][j];
    key("Pan","XYZxyz"[j],localPan.map(p=>[p[0],p[j+1]-initial]));
}
key("Slurry","Z",wash.map(p=>[p[0],p[8]]));
seq("Slurry","z",[0,41,-23,11,-56,12,0]);seq("Slurry","x",[1,2,-3,1,0,-1,1]);
seq("Slurry","X",[0,.014,-.012,.012,-.013,0]);
fitHands((i,s,p)=>p("Pan",[s*.219,-.012,.026],i),12);
function shovelling(high){
    begin(high?"feedBank":"shovel","Miner",108);
    // A key describes the centre of the D grip and the shaft's elevation,
    // azimuth and roll. The last rotation is around the actual ash handle.
    // Body rotation is subtracted before solving the two arm chains.
    const d=high?.318:0, r=high?5:0;
    const path=[
      // u     x     y     z     up   yaw  roll  lean twist hips
      [0,    .186, .246,1.196,   -5, 19,  0,  -19, -5, -.071],
      [.096, .173, .277,1.042,  -14, 14,  0,  -37, -9, -.132],
      [.183, .147, .315, .991,  -19, 15,  0,  -45, -6, -.174],
      [.245, .127, .34,  .947,   -8, 15,  1,  -44, -4, -.182],
      [.32,  .148, .223, .958,   11, 24, -3,  -31,  1, -.124],
      [.414, .146, .212,1.038,   27, 29, -6,  -19, 12, -.083],
      [.552, .076, .246,1.124+d, 38+r,47,-9,  -14, 30, -.053],
      [.614, .032, .242,1.148+d, 39+r,52, 3,  -11, 36, -.068],
      [.685,-.019, .253,1.143+d, 35+r,55,82,  -16, 43, -.068],
      [.741,-.016, .242,1.138+d, 34+r,51,126, -15, 39, -.059],
      [.803, .009, .223,1.126+d, 34+r,49,63,  -10, 35, -.058],
      [.872, .085, .233,1.135,   24, 37,17,  -12, 19, -.051],
      [.938, .136, .253,1.214,    7, 26, 2,  -16,  5, -.064],
      [1,    .186, .246,1.196,   -5, 19, 0,  -19, -5, -.071]
    ];
    // Subdivide the handle roll before converting to Euler channels. A direct
    // interpolation between two shallow blade attitudes can cross a pole,
    // swinging the blade through the hopper even if both keys are correct.
    const poses=Array.from({length:clip.frames+1},(_,i)=>{
        const t=i/clip.frames;
        let j=1;
        while(t>path[j][0])j++;
        const a=path[j-1],b=path[j],length=b[0]-a[0],u=(t-a[0])/length;
        const slope=(f,k)=>{
            if(f<=0||f>=path.length-1)return 0;
            const p=path[f-1],r=path[f+1],q=path[f];
            const before=(q[k]-p[k])/(q[0]-p[0]),after=(r[k]-q[k])/(r[0]-q[0]);
            return before*after<=0?0:2*before*after/(before+after);
        };
        return a.map((v,k)=>k===0?t:v+u*u*(3-2*u)*(b[k]-v)
              +length*u*(u-1)*((u-1)*slope(j-1,k)+u*slope(j,k)));
    });
    key("Hips","Z",poses.map(p=>[p[0],p[9]]));
    key("Chest","x",poses.map(p=>[p[0],p[7]]));
    key("Chest","z",poses.map(p=>[p[0],p[8]]));
    seq("Head","x",[-18,-5,-2,-11,-21,-17,-21,-21,-18]);
    seq("Head","z",[8,4,6,14,7,0,-4,-5,8]);
    // Feet remain planted on either side of the weight transfer.
    for(const s of [-1,1]){
        const side=s<0?"L":"R";
        const upper=[],shin=[],boot=[];
        for(const p of poses){
            const y=s>0?-.151:.196;
            const z=.937+p[9]-.019-.119;
            const t=Math.atan2(y,z),h=Math.acos(Math.min(1,Math.hypot(y,z)/.802));
            upper.push([p[0],(t+h-.0453)/rad]);
            shin.push([p[0],(-2*h+.0453)/rad]);
            boot.push([p[0],(h-t)/rad]);
        }
        key("Thigh"+side,"x",upper);key("Shin"+side,"x",shin);key("Foot"+side,"x",boot);
    }
    const matrix=a=>Euler(a.map(v=>v*rad),"XYZ").to_matrix();
    let rotation;
    const armature=poses.map(([u,x,y,z,pitch,bearing,roll,lean,twist,h])=>{
        const v=xyz(xyz([x,y,z-1.026-h],0,0,-twist),-lean,0,0);
        const q=matrix([lean,0,twist]).inverted().matmul(matrix([pitch-36.5,0,bearing]))
                     .matmul(matrix([0,roll,0])).matmul(matrix([36.5,0,0])).to_euler("XYZ",rotation??Euler([0,0,0],"XYZ"));
        rotation=q;
        return [u,...v,q[0]/rad,q[1]/rad,q[2]/rad];
    });
    // Unwrap the three angles independently to keep the turn on the short arc.
    for(let j=4;j<7;j++)for(let k=1;k<armature.length;k++){
        let d=armature[k][j]-armature[k-1][j];
        armature[k][j]-=360*Math.round(d/360);
    }
    for(let j=0;j<6;j++){
        const bind=j<3?base["Miner.Spade"][j]:0;
        key("Spade","XYZxyz"[j],armature.map(p=>[p[0],p[j+1]-bind]),true);
    }
    fitHands((i,s,p)=>p("Spade",s>0?[.009,0,0]:[0,.301,-.223],i),12);
    const vibration=[];
    for(let i=0;i<=clip.frames;i++)vibration.push([i/clip.frames,i%2===0?.0028:-.0028]);
    key("Electric","Z",vibration,true);
}
shovelling(false);
begin("scan","Miner",54);
seq("Chest","x",[-3,-31,-18,-3]);seq("Head","x",[-7,-24,-12,-7]);
seq("ArmR","x",[0,57,24,0]);seq("ForeR","x",[12,23,96,12]);
seq("ArmL","x",[-6,35,34,-6]);seq("ForeL","x",[20,38,89,20]);

looseHands([.71,.41,.114,.71]);

// Crews work at a staggered cadence. A banksman signals the operator, the wash
// hand rakes a riffle, the surveyor records a core and the fitter works the ratchet.
begin("banksman","Crew01",116);
stance(.172,.122,-.108,13,[[-.021,-.008,-.026],[-.013,.01,-.032],[.019,.004,-.024],
                            [.028,.017,-.025],[.013,.01,-.021],[-.021,-.008,-.026]]);
seq("Chest","x",[-3,-6,1,0,-4,-3]);
seq("Chest","z",[-4,7,16,12,2,-4]);seq("Head","x",[4,14,9,4]);
seq("Head","z",[-15,11,-4,-13,-15]);seq("ArmL","x",[-8,2,-9,-8]);
seq("ForeL","x",[22,15,24,22]);
seq("ArmR","x",[3,68,88,69,88,77,3]);
seq("ArmR","y",[-4,-19,-27,-24,-29,-16,-4]);
seq("ForeR","x",[18,82,64,89,63,81,18]);seq("ForeR","z",[0,18,34,0,23,0]);
relax(-1,[.56,.488,.61,.56]);
// Pin a tool to the bench coordinates. The inverses compensate for the lean of
// the worker, so the rake can scrape the mat and the socket stays on the nut.
function prop(part,sample){
    const track=(joint,index,f)=>clip.tracks.find(t=>t.part===joint&&t.axis===index)?.values[f]||0;
    const bind=base[model+"."+part], curves=[[],[],[],[],[],[]];
    for(let i=0;i<=clip.frames;i++){
        const u=i/clip.frames;
        const [offset,angles]=sample(u,(p,n)=>track(p,n,i));
        for(let j=0;j<3;j++){
            curves[j].push([u,offset[j]-bind[j]]);
            curves[j+3].push([u,angles[j]]);
        }
    }
    for(let j=0;j<6;j++)key(part,"XYZxyz"[j],curves[j],true);
}
function fixedTool(part,sample){
    prop(part,(u,get)=>{
        const [at,bearing]=sample(u);
        const lean=get("Chest",0);
        const local=xyz([at[0]-get("Hips",3),at[1]-get("Hips",4),at[2]-1.026-get("Hips",5)],-lean,0,0);
        const orient=(newMatrix)=>Euler(newMatrix.map(v=>v*rad),"XYZ").to_matrix();
        const r=orient([-lean,0,0]).matmul(orient([0,0,bearing])).to_euler();
        return [local,[r[0]/rad,r[1]/rad,r[2]/rad]];
    });
}
const wave=t=>.5-.5*Math.cos(t*2*Math.PI);
begin("tend","Crew00",90);
stance(.158,.134,-.121,8,[[-.017,-.008,-.031],[-.01,.01,-.036],[.016,.034,-.043],
                          [.006,.014,-.037],[-.017,-.008,-.031]]);
seq("Chest","x",[-19,-23,-31,-23,-19]);seq("Head","z",[7,-3,6,11,7]);
seq("Head","x",[-19,-14,-8,-15,-19]);
fixedTool("Rake",u=>[[-.061+.046*Math.sin(u*Math.PI*2),.687+.251*wave(u),
                       .697+.064*(u<.5?wave(u*2):0)],0]);
fitHands((i,s,p)=>p("Rake",s>0?[.187,-.389,.576]:[.116,-.264,.422],i),11);
begin("assay","Crew02",113);
stance(.131,.081,-.075,7,[[.013,.001,-.014],[.023,.015,-.019],[.021,.006,-.017],
                           [.009,.005,-.019],[.013,.001,-.014]]);
seq("Chest","x",[-3,-11,-9,-3]);seq("Head","x",[2,-26,-22,-25,2]);seq("Head","z",[18,-6,-8,-4,18]);
seq("Board","x",[9,25,26,30,9]);
seq("Board","Z",[-.021,.048,.051,.047,-.021]);
key("Board","X",-.032);
prop("Pencil",(u,get)=>{
    const t=wave(u);
    const x=u<.18?.074-.124*wave(u/.36):u>.82?.082-.008*wave((u-.82)/.36):-.05+.132*(u-.18)/.64;
    const lift=.039*(1+Math.cos(Math.min(1,Math.min(u,1-u)/.18)*Math.PI));
    const pt=xyz([x,-.033+.009*Math.sin(u*26*Math.PI),.02+lift],get("Board",0),0,0);
    const at=base[model+".Board"];
    return [pt.map((v,j)=>v+at[j]+get("Board",3+j)),[-14+9*t,29-8*t,0]];
});
fitHands((i,s,p)=>s>0?p("Pencil",[0,0,.064],i):p("Board",[-.125,-.079,.008],i),18);
begin("ratchet","Crew03",76);
stance(.164,.134,-.102,12,[[.013,-.003,-.032],[-.012,.022,-.039],[.012,-.001,-.031],
                            [-.018,.02,-.038],[.013,-.003,-.032]]);
seq("Chest","x",[-22,-27,-21,-28,-22]);seq("Head","z",[-6,5,-5,4,-6]);
seq("Head","x",[-12,-17,-11,-17,-12]);
fixedTool("Socket",u=>[[-.063,.532,1.036],-19+51*wave(u*2)]);
fitHands((i,s,p)=>p("Socket",s>0?[.244,0,.122]:[-.085,0,.117],i),12);

// Dig, curl, carry, swing, dump, return. Absolute joint angles from the side elevation
// keep the cutting edge level until crowding the dipper. The crew loader has a shorter reach.
begin("excavate","Excavator",192);
const dig=[[0,0,34,-58,31],[.09,0,26,-73,9],[.178,0,26,-87,-5],[.253,0,31,-98,-28],
           [.339,9,49,-96,-39],[.434,40,59,-65,-39],[.501,66,63,-48,-35],[.577,79,61,-41,-19],
           [.612,79,61,-41,2],[.709,79,61,-41,95],[.763,79,61,-41,99],[.81,79,61,-41,96],
           [.842,66,65,-38,51],[.884,42,65,-38,8],[.941,12,52,-51,7],[.979,1,38,-58,24],[1,0,34,-58,31]];
key("House","z",dig.map(p=>[p[0],p[1]]));
key("Boom","x",dig.map(p=>[p[0],p[2]]));
key("Stick","x",dig.map(p=>[p[0],p[3]-p[2]]));
key("Bucket","x",dig.map(p=>[p[0],p[4]-p[3]]));
fourBar();
begin("load","Loader",174);
const loader=[[0,0,8,13],[.115,0,-9,6],[.19,0,-10,-7],[.231,0,-7,-16],[.31,5,6,-27],
              [.414,31,22,-31],[.519,65,35,-27],[.596,87,41.74,-18],[.64,87,41.74,8],
              [.716,87,41.74,86],[.755,87,41.74,81],[.798,87,41.74,88],[.862,59,41,26],[.914,24,31,3],[1,0,8,13]];
key("House","z",loader.map(p=>[p[0],p[1]]));
key("Lift","x",loader.map(p=>[p[0],p[2]]));
// The loader bucket opens forward. The vehicle backs away from the bank before turning in.
key("Bucket","x",loader.map(p=>[p[0],p[3]+p[2]])); key("Bucket","z",180);
const shuttle=[[0,0,-1.36,0],[.116,0,-.38,-58],[.222,0,.41,-105],[.345,.18,-.59,-44],
 [.459,.28,-1.021,-1],[.532,-.785,-.699,-65],[.62,-2.216,.028,-154],[.788,-2.216,.028,-154],
 [.865,-.334,-.461,-49],[.931,.312,-1.122,14],[.96,.06,-1.397,19],[1,0,-1.36,0]];
key("House","X",shuttle.map(p=>[p[0],p[1]]));key("House","Y",shuttle.map(p=>[p[0],p[2]]));
for(const c of ["FL","FR","BL","BR"])key("Wheel"+c,"x",shuttle.map(p=>[p[0],p[3]]));
key("Rear","z",[[0,0],[.25,0],[.354,17],[.526,-29],[.641,-7],[.81,-5],[.88,-27],[.97,16],[1,0]]);
zBar();
begin("rotate","Trommel",72);
seq("Drum","y",[0,360],true);
begin("rotateTwin","Twin",72);
seq("Drum","y",[0,360],true);seq("DrumB","y",[0,-360],true);
begin("screen","Shaker",16);
seq("Screen","Z",[0,.044,0,-.044,0]);seq("Screen","Y",[.044,0,-.044,0,.044]);
begin("wheel","Quad",48);
for(const corner of ["FL","FR","BL","BR"])seq("Wheel"+corner,"x",[0,-360],true);
begin("tip","Hauler",480);
// Forty-second circuit. The stacker is parked as the truck backs out. Both
// axles cover the same distance as the carrier and brake before the bed rises.
const runout=[[0,0],[.475,0],[.591,-5.92],[.841,-5.92],[.985,0],[1,0]];
key("Carrier","Y",runout);
for(const a of ["F1","F3","R1","R3"])key("Hub"+a,"x",runout.map(([u,d])=>[u,-d/(.844*rad)]));
key("Bed","x",[[0,0],[.603,0],[.678,35],[.707,51],[.755,51],[.831,0],[1,0]]);
// Resolve the moving intermediate stages from the keyed bed angle.
// The lower trunnions are fixed to the frame. The upper pins rotate with the tray.
const liftStroke=clip.tracks[clip.tracks.length-1].values.map((angle,i)=>{
    const a=angle*rad;
    const gap=Math.hypot(2.68*Math.cos(a)-.083*Math.sin(a)-1.037,
                          .75+2.68*Math.sin(a)+.083*Math.cos(a));
    return [i/clip.frames,Math.max(0,Math.min(.859,(gap-Math.hypot(1.643,.833))*.809))];
});
for(const side of ["L","R"])key("Stage"+side,"Y",liftStroke,true);
key("Gate","x",[[0,0],[.63,0],[.67,-44],[.7,-84],[.77,-84],[.809,-12],[.825,0],[1,0]]);
begin("stacker","Belt",125);
// A metering belt sends oversize to the inclined stacker at the outside of the
// catwalk. The final 21 samples describe free fall for a plant without a truck.
const journey=[];
for(let j=0;j<=125;j++){
    const t=j/125,d=Math.min(j/104,1)*9.6,fall=Math.max(0,j-104)/24;
    const travel=(d+fall*2.215)*Math.cos(22.83*rad);
    journey.push([t,-3.748-travel*Math.sin(49*rad),-7.562+travel*Math.cos(49*rad),
                  1.966+(d+fall*2.215)*Math.sin(22.83*rad)-4.905*fall*fall]);
}
for(const [axis,i] of [['X',1],['Y',2],['Z',3]])key("Ballast",axis,journey.map(v=>[v[0],v[i]]),true);
key("Ballast","z",[[0,49],[.832,49],[1,169]]);
key("Ballast","x",[[0,22.83],[.832,22.83],[1,-139]]);
begin("classify","ScreenPass",69);
seq("RockBed","Y",[1.931,.77,-.66,-2.069],true);
seq("RockBed","Z",[.414,.242,.018,-.212],true);
seq("RockBed","X",[0,.046,-.103,.086,0]);key("RockBed","x",9);
for(const large of [false,true]){
    begin(large?"currentWide":"current","Rill",54);
    const reach=large?2.436:1.262;
    const slope=large?.155:.21;
    seq("Cascade","Y",[reach,0,-reach],true);
    seq("Cascade","Z",[.105+reach*slope,.102,.104-reach*slope],true);
    seq("Cascade","X",[0,.031,-.028,0]);seq("Cascade","z",[0,9,-9,0]);
}
begin("meter","Belt",58);
seq("Ballast","X",[-.05,-3.714],true);
seq("Ballast","Y",[-6.647,-7.578],true);
key("Ballast","Z",2.213);key("Ballast","z",104.202);
begin("scrub","Pulp",94);
seq("Charge","Y",[1.891,.961,-.181,-1.312,-2.016,-2.654],true);
seq("Charge","Z",[-.553,-.512,-.605,-.514,-.611,-.656,-.494,-.611,-.702]);
seq("Charge","y",[-11,-33,-14,-7,-38,-21,-4,-18,-17]);
seq("Charge","X",[-.084,-.27,-.082,-.038,-.28,-.17,-.01,-.128,-.101]);
begin("soar","Falcon",84);
mirrored("Wing","y",[-7,32,-27,25,-13,-7,-7],[7,-32,27,-25,13,7,7]);
begin("jar","Scale",60);
// Day seven, the camera eases in over the assay table and the load cell settles.
key("Root","z",[[0,-12],[.51,-4],[1,3]]);
key("Ledger0","z",12);key("Ledger1","z",4);
key("Cleanout","Z",[[0,-.00023],[.08,.00061],[.158,-.00016],[.235,.00011],[.31,0],[1,0]]);
// Hold the lip over the pan as the wooden handle rises. Two small knocks
// loosen the fines clinging to the inside edge before the scoop is withdrawn.
key("Scoop","X",[[0,.53],[.089,.01],[.168,-.003],[.36,-.008],[.528,.002],[.676,-.006],[.793,-.001],[.952,.48],[1,.6]]);
key("Scoop","Y",[[0,.128],[.107,.011],[.24,.002],[.406,-.006],[.626,.003],[.775,-.004],[1,.103]]);
key("Scoop","Z",[[0,.112],[.099,.01],[.267,-.016],[.459,-.008],[.534,-.012],[.579,.002],
    [.602,-.007],[.703,-.008],[.727,.004],[.751,-.005],[.794,.004],[1,.171]]);
key("Scoop","y",[[0,-10],[.084,-23],[.168,-38],[.364,-43],[.536,-46],[.579,-49],[.6,-46],
    [.712,-52],[.727,-55],[.75,-52],[.785,-56],[.893,-21],[1,-12]]);
key("Scoop","z",[[0,37],[.127,22],[.371,19],[.646,28],[.785,24],[1,32]]);
key("Scoop","x",[[0,2],[.22,-1],[.417,4],[.572,-3],[.612,-1],[.735,3],[.79,-2],[1,6]]);
key("Assayer","x",[[0,8],[.095,3],[.392,-4],[.55,-6],[.75,-10],[1,9]]);
key("Packet","Z",[[0,.002],[.459,.001],[.6,0],[.745,-.0004],[.788,-.005],[1,-.005]]);
// Independent ram limits. The operator can feather each control in either direction.
// Relative boom/elbow angles are coupled in Unity to hold the requested world pitch.
begin("valves","Excavator",120);
seq("House","z",[-24,108],true);seq("Boom","x",[20,66],true);
seq("Stick","x",[-178,-48],true);seq("Bucket","x",[-14,207],true);
fourBar();
begin("fork","Loader",120);
seq("House","z",[-24,108],true);seq("Lift","x",[-12,44],true);seq("Bucket","x",[-105,145],true);key("Bucket","z",180);
key("House","X",[[0,0],[.182,0],[.47,-.503],[.841,-2.184],[1,-2.268]]);
key("House","Y",[[0,.34],[.182,.34],[.47,-.397],[.841,-.151],[1,-.12]]);
zBar();
key("Rear","z",[[0,14],[.182,0],[.38,-26],[.561,-31],[.765,-7],[1,3]]);
for(const c of ["FL","FR","BL","BR"])key("Wheel"+c,"x",[[0,0],[.182,0],[.42,109],[.58,97],[.765,-63],[1,-101]]);
begin("steering","Quad",30);
seq("Bars","z",[20,0,-20],true);
// Inner wheel turns more sharply. The ride suspension selects each hub separately.
seq("WheelFL","z",[31.6,0,-23.7],true);
seq("WheelFR","z",[23.7,0,-31.6],true);
begin("travel","Quad",24);
for(const corner of ["FL","FR","BL","BR"])seq("Wheel"+corner,"Z",[-.106,0,.106],true);
// A rigid column and two independent needles in every pickup.
begin("truckWheel","Pickup",60);
seq("Helm","y",[-58,0,58],true);
seq("Needle","y",[-120,0,120],true);
seq("Tach","y",[-120,0,120],true);
// A common motor curve drives two different linkages. The two curved pickup
// blades change pitch on the beam pins. The upright in the loader/excavator
// cab translates with no roll as the parallel rods move from stop to stop.
// Wet glass samples the inverse of this 48-frame stroke + 12-frame rest.
function sweep(tilt,angle,pitch){
    const m=(x,y,z)=>Euler([x,y,z],"XYZ").to_matrix();
    return m(tilt,0,0).matmul(m(0,-angle,0)).matmul(m(0,0,pitch));
}
function wipeTravel(part,path){
    const rest=path(0);
    const inv=rest.frame?.inverted();
    const track=[[],[],[],[],[],[]];
    let before=Euler([0,0,0],"XYZ");
    for(let j=0;j<=clip.frames;j++){
        const f=.5-.5*Math.cos(Math.min(j,48)*Math.PI/24);
        const pose=path(f);
        if(inv){
            const v=pose.frame.matmul(inv).to_euler("XYZ",before);
            for(let i=0;i<3;i++)track[i].push(v[i]/rad);
            before=v;
        }
        if(pose.at)for(let i=0;i<3;i++)track[i+3].push(pose.at[i]-rest.at[i]);
    }
    for(let i=0;i<6;i++)if(track[i].length)seq(part,"xyzXYZ"[i],track[i],true);
}
begin("sweep","Pickup",60);
for(const side of ["L","R"]){
    const x=side==="L"?-.722:.104;
    const phi=Math.atan2(.603,.686);
    const bow=(p,h)=>{
        let u=p/.914;
        for(let i=0;i<3;i++){
            const v=(h-.032593*u*u)/.913326;
            u=p/(.914-.131*v);
        }
        return -.055222*u*u;
    };
    function glass(f,blade){
        const angle=.089+1.436*f;
        const c=Math.cos(angle),s=Math.sin(angle);
        const d=(r)=>bow(x+c*r,.043+s*r);
        const pitch=blade?Math.atan2(d(.712)-d(.064),.648):Math.atan2(d(.388)-d(0)+.021,.388);
        const frame=sweep(phi,angle,pitch);
        if(!blade)return {frame};
        const n=d(.388),up=.388*s;
        return {frame,at:[.388*c,n*Math.cos(phi)-up*Math.sin(phi),n*Math.sin(phi)+up*Math.cos(phi)]};
    }
    wipeTravel("Wiper"+side,f=>glass(f,false));
    wipeTravel("Blade"+side,f=>glass(f,true));
}
begin("parallel","Excavator",60);
{
    const phi=Math.atan2(.241,.98);
    for (const side of ["L","R"])
        wipeTravel("Pantograph"+side,f=>({frame:sweep(phi,-126*f*rad,0)}));
    wipeTravel("Upright",f=>{
        const a=(2*f-1)*63*rad,h=.494*Math.cos(a);
        return {at:[.494*Math.sin(a),-h*Math.sin(phi),h*Math.cos(phi)]};
    });
}
begin("drive","Miner",60);
key("Hips","Z",-.075);
for(const s of [-1,1]){
    const side=s>0?"R":"L";
    key("Thigh"+side,"x",89);key("Thigh"+side,"z",-s*5);
    key("Shin"+side,"x",-71);
}
seq("Head","z",[15,0,-15],true);
key("Head","x",-3);
fitHands((i,s)=>{
    const a=(58-116*i/clip.frames)*rad;
    return [s*.186*Math.cos(a),.623-.305+s*.041*Math.sin(a),1.189-.106-.937+.075-.089+s*.181*Math.sin(a)];
},15);
// The haul driver checks the nearside mirror while reversing and turns
// back to the plant before rolling forward to the loading mark.
begin("haulSeat","Miner",180);
key("Hips","Z",-.075);
for(const s of [-1,1]){
    const side=s>0?"R":"L";
    key("Thigh"+side,"x",89);key("Thigh"+side,"z",-s*5);
    key("Shin"+side,"x",-71);
}
key("Head","z",[[0,0],[.213,9],[.385,0],[.456,-54],[.55,-68],[.623,-41],[.749,-32],[.837,0],[.96,11],[1,0]]);
key("Head","x",[[0,-3],[.16,7],[.21,-1],[.412,4],[.491,-3],[.642,-8],[.749,4],[.837,-4],[1,-3]]);
fitHands((i,s)=>[s*.186,.318,1.189-.106-.937+.075-.089],15);
begin("seat","Miner",60);
key("Hips","Z",-.18);
for(const s of [-1,1]){
    const side=s>0?"R":"L";
    key("Thigh"+side,"x",87);key("Thigh"+side,"z",-s*8.8);
    key("Shin"+side,"x",-76);
}
seq("Head","z",[-9,0,12,3,-9]);seq("Head","x",[-14,-3,7,-6,-14]);
fitHands((i,s)=>[s*.332,.386,1.104-.937+.18-.089],11);
shovelling(true);
// A shutdown pose. The hoe rests on the foot of the bucket with the
// linkage folded clear of both the walkways and the service door.
begin("park","Mini",4);
key("House","z",0);key("Boom","x",25.12);
key("Stick","x",-131.12);key("Bucket","x",100);
fourBar();
begin("pennant","Flag",88);
for(let j=0;j<3;j++){
    let yaw=[],pitch=[],roll=[];
    for(let f=0;f<=clip.frames;f+=2){
        let t=f/clip.frames,a=t*Math.PI*2,phi=4*a-.93*j;
        yaw.push([t,(j===0?13:20)*Math.sin(phi)+9*Math.cos(7*a-.47*j)+7*Math.cos(a)]);
        pitch.push([t,6*Math.sin(3*a-.92*j)+3*Math.sin(phi)]);
        roll.push([t,3+6*Math.sin(3*a-.74*j)+(j+1)*2*Math.sin(7*a-.819*j)]);
    }
    key("Tab"+j,"z",yaw);key("Tab"+j,"x",pitch);key("Tab"+j,"y",roll);
}
// World-space trajectories. The particle system repeats these takes at a
// different phase and local scale for each drop, puff of rock flour or leaf.
// These are guides, not visible mesh copies in the equipment library.
function guide(name,frames){
    const label="Field "+name;
    let o=D.objects.new(label,null);
    scene.collection.objects.link(o);
    o.empty_display_size=.17;
    base[label]=[0,0,0];begin(name,label,frames);
}
guide("downpour",36);
seq("Root","X",[0,.436,1.206,2.36]);
seq("Root","Y",[0,.209,.453,.693]);
seq("Root","Z",[7,-7],true);
guide("drift",81);
seq("Root","X",[0,.311,1.387,2.193,3.15,3.602,4.14,4.529]);
seq("Root","Y",[0,-.164,.235,.657,.155,-.334,.681]);
seq("Root","Z",[3.2,2.619,2.482,1.72,1.875,.797,.42,.073]);
seq("Root","x",[-37,112,205,61,-16,180,269,341]);
seq("Root","y",[8,19,-63,18,87,-29,5]);
seq("Root","z",[31,159,224,313,489,728]);
guide("powder",54);
key("Root","X",[[0,0],[.126,.27],[.36,.623],[.7,.92],[1,1.21]]);
seq("Root","Y",[0,.179,.096,-.352,-.215,.161]);
key("Root","Z",[[0,.018],[.17,.431],[.392,.707],[.688,.882],[1,1.186]]);
key("Root","z",[[0,12],[.34,114],[1,158]]);
guide("runoff",24);
const jet=[];
for(let i=0;i<=24;i++){
    const t=i/24;
    jet.push([t,4.905*t*(1-t)]);
}
seq("Root","X",[0,1],true);seq("Root","Y",[0,.136,.23],true);key("Root","Z",jet,true);
guide("front",96);
key("Root","Z",[[0,0],[.173,.026],[.42,.323],[.716,.865],[1,1]]);
begin("jog","Miner",56);gait(true);looseHands([.219,.267,.293,.241,.219]);
// A live pan is a two-axis pose table. Rows tip the rim towards the river.
// Columns rock the handles across the current. Express both hands and pan
// in rib space before solving, as in the automatic sluicing take above.
function wrist() {
    const reach=9;
    begin("wrist","Miner",reach*reach-1);
    key("Hips","Z",-.441);
    key("ThighL","x",94.2);key("ThighL","z",36);key("ShinL","x",-94.2);
    key("ThighR","x",14);key("ThighR","y",-5);key("ShinR","x",-117);
    const table=[];
    const orient=a=>Euler(a.map(t=>t*rad),"XYZ").to_matrix();
    for(let j=0;j<reach;j++)for(let i=0;i<reach;i++){
        const x=2*i/(reach-1)-1,pour=2*j/(reach-1)-1;
        const tilt=pour>0?-5-22*pour:-5-17*pour;
        const lean=-54+4*pour;
        const world=[.071*x,.571+.03*pour,.312+.046*pour+.019*x*x];
        const body=xyz([world[0],world[1],world[2]-.585],-lean,0,0);
        const r=orient([-lean,0,0]).matmul(orient([tilt,11*x,-8*x])).to_euler();
        table.push({lean,look:16-6*pour,yaw:-x*5,pan:[...body,r[0]/rad,r[1]/rad,r[2]/rad]});
    }
    seq("Chest","x",table.map(p=>p.lean),true);
    seq("Head","x",table.map(p=>p.look),true);seq("Head","z",table.map(p=>p.yaw),true);
    for(let j=0;j<6;j++){
        const bind=j>2?0:base["Miner.Pan"][j];
        seq("Pan","XYZxyz"[j],table.map(p=>p.pan[j]-bind),true);
    }
    fitHands((i,s,p)=>p("Pan",[s*.219,-.012,.026],i),12);
}
wrist();
guide("flake",30);
seq("Root","x",[0,61,131,198,254,322,371]);
seq("Root","z",[0,26,48,90,108,187,213]);
// Pose a relaxed arm by placing the grip and choosing the plane in which
// the elbow will settle. The second joint is offset 12 mm from the upper
// arm's centreline, and the glove centre lies 6 mm ahead of the cuff.
function drape(s,keys,open=.656){
    const side=s>0?"R":"L";
    const top=base[model+".Arm"+side], u=base[model+".Fore"+side], h=base[model+".Grip"+side];
    const sum=(a,b)=>a.map((v,i)=>v+b[i]);
    const sub=(a,b)=>a.map((v,i)=>v-b[i]);
    const mul=(a,b)=>a.map(v=>v*b);
    const len=a=>Math.hypot(...a), unit=a=>mul(a,1/len(a));
    const dot=(a,b)=>a.reduce((x,v,i)=>x+v*b[i],0);
    const cross=(a,b)=>[0,1,2].map(i=>a[(i+1)%3]*b[(i+2)%3]-a[(i+2)%3]*b[(i+1)%3]);
    const rise=len(u),reach=len(h);
    const bias=Math.atan2(u[0],-u[2]),drift=Math.atan2(h[1],-h[2]);
    const slew=Euler([0,bias,0],"XYZ").to_matrix();
    let last=Euler([0,0,0],"XYZ");
    const axes=Array.from({length:7},()=>[]);
    for(let i=0;i<=clip.frames;i++){
        const t=i/clip.frames;
        let k=0;
        while(k<keys.length-2&&keys[k+1][0]<t)k++;
        const a=keys[k],b=keys[k+1];
        let q=(t-a[0])/(b[0]-a[0]);q=q*q*(3-2*q);
        const v=a.map((x,j)=>x+(b[j]-x)*q);
        const target=[s*v[1],v[2],v[3]],pole=[s*v[4],v[5],v[6]];
        const d=sub(target,top),along=unit(d),dist=len(d);
        if(dist>rise+reach)throw Error(clip.name+" arm extends past cuff "+i);
        const offset=sub(pole,top);
        const perpendicular=unit(sub(offset,mul(along,dot(along,offset))));
        const baseLine=(rise*rise-reach*reach+dist*dist)/(2*dist);
        const elbow=sum(mul(along,baseLine),mul(perpendicular,Math.sqrt(rise*rise-baseLine*baseLine)));
        const axisZ=mul(unit(elbow),-1),axisX=unit(cross(sub(d,elbow),axisZ)),axisY=cross(axisZ,axisX);
        const basis=Matrix([0,1,2].map(j=>[axisX[j],axisY[j],axisZ[j]]));
        const rot=basis.matmul(slew).to_euler("XYZ",last);last=rot;
        const bend=Math.acos((dist*dist-rise*rise-reach*reach)/(2*rise*reach));
        [rot[0]/rad,rot[1]/rad,rot[2]/rad,(bend-drift)/rad,-bias/rad,v[7],v[8]*s].forEach((v,j)=>axes[j].push(v));
    }
    for(let j=0;j<7;j++)seq((j<3?"Arm":j<5?"Fore":"Grip")+side,"xyzxyxz"[j],axes[j],true);
    relax(s,Array.isArray(open)?open:[open,open*.91,open]);
}
function shoulder(s,posture){
    // x-y-z of glove, x-y-z of elbow pole, wrist tilt and roll.
    const poses={
        hip:[.198,.121,.033,.459,-.042,.183,-9,32],
        belt:[.14,.166,.013,.399,.015,.103,4,52],
        foldHigh:[-.194,.191,.321,.242,.211,.244,10,14],
        foldLow:[-.146,.219,.214,.213,.161,.167,-5,-36],
        low:[.251,.136,-.165,.286,-.041,.184,7,-9],
        join:[.021,.189,-.078,.233,.016,.169,-7,36],
        wrist:[-.016,.188,.013,.235,.026,.151,4,-26],
        back:[.092,-.176,-.053,.309,-.162,.209,-6,-28]
    };
    let v=poses[posture];
    const ease=posture==="low"?.017:.003;
    let w=v.slice();w[1]+=ease;w[2]+=.007;w[5]+=.018;w[7]+=3;
    drape(s,[[0,...v],[.43,...w],[1,...v]],posture==="belt"?.412:posture.startsWith("fold")?.811:.693);
}

// Field portrait. Settle the boots before raising the hand. The two
// neighbours look in from opposite sides, then hold for the shutter.
begin("acknowledge","Crew01",144);
stance(.159,.048,-.077,8,[[-.014,0,-.022],[.012,0,-.018],[.018,-.002,-.023],
    [.01,0,-.015],[-.024,.002,-.018],[-.014,0,-.022]]);
seq("Chest","x",[-3,-1,-3,-4,-3,-1,-3]);
seq("Chest","z",[-5,-3,4,3,1,-5]);
seq("Head","z",[1,5,3,-4,-2,1]); seq("Head","x",[5,8,4,6,5,5]);
shoulder(-1,"belt");
drape(1,[
    [0,.25,.113,-.165,.3,-.071,.172,3,-9],
    [.18,.318,.19,-.106,.37,-.03,.192,4,-12],
    [.285,.467,.336,.32,.51,.024,.24,7,-33],
    [.362,.407,.304,.652,.61,.162,.415,5,-61],
    [.451,.559,.232,.658,.61,.162,.415,5,-77],
    [.536,.331,.252,.698,.61,.162,.415,8,-68],
    [.634,.563,.242,.679,.61,.162,.415,5,-73],
    [.705,.393,.29,.637,.61,.162,.415,3,-63],
    [.792,.447,.37,.31,.51,.031,.241,7,-30],
    [.89,.286,.168,-.112,.37,-.03,.192,7,-16],
    [1,.25,.113,-.165,.3,-.071,.172,3,-9]
],[.687,.721,.823,1.11,1.12,1.13,1.13,1.093,.962,.73,.687]);
begin("lookLeft","Crew01",151);
stance(.162,.037,-.067,13,[[.018,.001,-.024],[-.008,.004,-.022],[-.018,-.006,-.019],[.013,.001,-.021],[.018,.001,-.024]]);
seq("Chest","z",[4,5,3,2,4]);seq("Chest","x",[-2,1,-2,-1,-2]);
seq("Head","z",[1,12,23,7,-3,-4,-2,1]);seq("Head","x",[6,2,-4,4,6,6,5,6]);
shoulder(-1,"low");shoulder(1,"belt");
begin("lookRight","Crew01",127);
stance(.138,-.073,.069,6,[[-.013,0,-.022],[.009,.008,-.015],[.02,.003,-.023],[-.018,.004,-.025],[-.013,0,-.022]]);
seq("Chest","z",[-2,-6,-7,-3,-2]);seq("Chest","x",[-3,-5,-1,-3]);
seq("Head","z",[4,1,-9,-18,-3,4,6,4]);seq("Head","x",[6,9,5,5,4,-1,5,6]);
shoulder(-1,"hip");shoulder(1,"low");
begin("folded","Crew01",159);
stance(.173,-.094,.061,11,[[-.025,.004,-.027],[-.019,.002,-.026],[.013,0,-.024],[-.025,.004,-.027]]);
seq("Chest","x",[4,2,2,4]);seq("Chest","z",[-12,-9,-8,-12]);
seq("Head","z",[12,8,1,9,12]);seq("Head","x",[-3,1,-3,-2,-3]);
shoulder(-1,"foldHigh");shoulder(1,"foldLow");
begin("buckles","Crew01",134);
stance(.151,.076,-.047,9,[[.009,0,-.022],[.018,0,-.019],[-.006,.001,-.021],[.009,0,-.022]]);
seq("Chest","x",[-3,-5,-2,-3]);seq("Chest","z",[-2,-4,-6,-2]);
seq("Head","z",[8,2,4,8]);seq("Head","x",[5,1,8,5]);
shoulder(-1,"wrist");shoulder(1,"join");
begin("pockets","Crew01",129);
stance(.147,-.03,.067,10,[[-.018,.009,-.018],[.016,.011,-.023],[.021,.003,-.018],[-.018,.009,-.018]]);
seq("Chest","x",[3,1,3]);seq("Chest","z",[4,2,1,4]);
seq("Head","z",[-4,2,9,0,-4]);seq("Head","x",[-.5,-3,1,-.5]);
shoulder(-1,"belt");shoulder(1,"belt");
// Cup anemometer on the Juniper mast. Five complete turns, a gust
// over the second bearing, then a damped return across north.
begin("forecast","WeatherStation",204);
seq("Cups","z",[0,-273,-622,-962,-1334,-1567,-1800],true);
key("Vane","z",[[0,12],[.156,7],[.347,-22.4],[.456,-14.7],[.575,-17.3],
    [.749,7],[.861,14.2],[.929,10.5],[1,12]]);
// An Action is shared by Blender's timeline. Return inactive channels to their
// bind values between takes so one clip's keys never bleed into another.
for(const c of clips){
    const root=c.root;
    const keyed=new Set(c.tracks.map(t=>(t.part==="Root"?root:root+'.'+t.part)+"xyzXYZ"[t.axis]));
    for(const [token,fc] of Object.entries(curves)){
        const obj=token.slice(0,-1);
        if((obj!==root&&!obj.startsWith(root+"."))||keyed.has(token))continue;
        const a="xyzXYZ".indexOf(token.slice(-1)), val=a>2?base[obj][a-3]:0;
        for(const f of [c.start,c.start+c.frames]){
            fc.keyframe_points.insert(f,val).interpolation="LINEAR";count++;
        }
        fc.update();
    }
}
// Re-evaluate after editing the adjacent handles, exactly as in the saved scene.
for(const c of clips)for(const t of c.tracks){
    const name=t.part==="Root"?c.root:c.root+"."+t.part;
    const offset=t.axis>2?base[name][t.axis-3]:0;
    const fc=curves[name+"xyzXYZ"[t.axis]];
    t.values=t.values.map((_,i)=>Math.round((fc.evaluate(c.start+i)-offset)*(t.axis>2?1:1/rad)*100000)/100000);
}
stow("Spade");stow("Ash");stow("Electric");
scene.frame_start=1;scene.frame_end=start+clip.frames;
scene.frame_set(clips[3].start);
fs.write("Game/Assets/Resources/Art/Motion.json",JSON.stringify({clips,cylinders}));
const saved=await ba.session.save({path:params.output,compress:true});
return {count,gripCheck,clips:clips.map(c=>[c.name,c.start,c.frames]),file:saved.path};
