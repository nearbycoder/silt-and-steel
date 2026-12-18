// Copperplate views printed in the land office. Draw the sky, mountains,
// floodplain, distant timber and individual landmarks in separate ink passes.
const fs=require('fs'),{createCanvas,GlobalFonts,Path2D}=require('@napi-rs/canvas');
const out='Game/Assets/Resources/Print/';
GlobalFonts.registerFromPath('Game/Assets/Resources/Fonts/IBMPlexSansCondensed-Bold.ttf','GannetTitle');
GlobalFonts.registerFromPath('Game/Assets/Resources/Fonts/IBMPlexMono-SemiBold.ttf','GannetSerial');
const {PI,sin,cos,abs,sqrt,floor,min,max,pow,exp}=Math,tau=2*PI;
let p,c,seed;
function roll(a=0,b=1){seed=(Math.imul(seed,1664525)+1013904223)>>>0;return a+(b-a)*seed/4294967296}
const pick=a=>a[floor(roll()*a.length)];
function open(w,h,scale,tag){
 c=createCanvas(w*scale,h*scale); p=c.getContext('2d'); p.scale(scale,scale);
 p.lineCap='round';p.lineJoin='round';seed=tag;
}
function save(name){fs.writeFileSync(out+name+'.png',c.toBuffer('image/png'))}
function path(v,stroke,width=.7,fill){
 p.beginPath();
 for(let i=0;i<v.length;i+=2)p[i?'lineTo':'moveTo'](v[i],v[i+1]);
 if(fill){p.closePath();p.fillStyle=fill;p.fill()}
 if(stroke){p.lineWidth=width;p.strokeStyle=stroke;p.stroke()}
}
const line=(v,t,w)=>path(v,t,w);
const shape=(v,t)=>path(v,null,0,t);
function rect(x,y,w,h,t){p.fillStyle=t;p.fillRect(x,y,w,h)}
function ring(x,y,r,ink,w=1,fill){
 p.beginPath();p.arc(x,y,r,0,tau);
 if(fill){p.fillStyle=fill;p.fill()}
 if(ink){p.strokeStyle=ink;p.lineWidth=w;p.stroke()}
}
function words(s,x,y,h,t,font='GannetTitle'){
 p.font='bold '+h+'px "'+font+'"';p.fillStyle=t;p.textAlign='center';p.textBaseline='middle';p.fillText(s,x,y)
}
function hill(a,z,step,amp=2.5){
 const points=[];
 for(let x=a;x<=z;x+=step) points.push(roll(-amp,amp));
 return x=>{
  const k=max(0,(x-a)/step), i=floor(k);
  return (points[i]||0)*(1-k+i)+(points[i+1]||0)*(k-i);
 };
}
function twig(x,y,h,w,t){
 const tip=x+roll(-.033,.041)*h;
 line([x,y,tip,y-h],t,max(.4,h*.019));
 for(let j=0;j<h*.77;j++){
  const f=roll(.11,.91);
  let length=w*pow(1-f,.707)*roll(.39,1.22);
  const s=pick([1,-1]),cx=x*(1-f)+tip*f,cy=y-h*f;
  shape([cx,cy-h*.074,cx+s*length,cy+h*roll(.02,.14),cx+s*length*.61,cy+h*.071,cx,cy+h*.043],t);
 }
}
function boulder(x,y,d,ink,plate){
 const angle=roll(.1,.32);
 let r=[];
 for(let j=0;j<=8;j++){
  let a=j*PI/8+.011,jag=roll(.73,1);
  r.push(x+d*cos(a)*jag,y-d*sin(a)*jag*.609);
 }
 path(r,ink,.691,plate);
 for(let i=0;i<d;i++){
  let u=roll(-.84,.53);
  let h=d*min(.2+abs(u)*.21,.57)*sqrt(1-u*u);
  line([x+d*u,y-h*roll(.49,1),x+d*u+d*angle*.49,y-roll(0,.139)*d],ink,.45);
 }
}
function foliage(x,y,w,h,dark,pale){
 line([x,y,x+w*.21,y-h*.64,x+w*.12,y-h],dark,1.86);
 for(let j=0;j<93;j++){
   let f=roll(),d=roll(-1,1);
   let tx=x+w*(.146+d*(1-.56*f)),ty=y-h*(.397+.571*f);
   if(j%4===0)line([x+.11*w,y-h*.42,tx,ty],dark,.82);
   ring(tx,ty,roll(.67,3.64),dark,.46,pick([dark,dark,pale]));
 }
}
const colours=[
 ['#203f38','#516c56','#a5a77c','#efe1b9','#c4813b'],
 ['#313d39','#706549','#ac9060','#eee2c7','#af512f'],
 ['#233e46','#546e73','#93a3a1','#ece7d4','#c17733'],
 ['#332e28','#7a593b','#b89d66','#eddfbe','#a04f27']];
const claims=[
 // Palette, mountain notch, plate height, sun, channel, pine bank.
 [0,97,47,231,143,1],[1,219,41,126,172,-1],[2,144,37,79,163,0],[3,238,33,93,146,-1],
 [1,97,49,146,110,1],[1,235,57,116,205,-1],[0,186,60,240,139,1],[2,136,54,77,173,-1],
 [2,183,65,127,189,-1],[0,245,52,176,207,-1],[3,116,56,236,166,1],[2,157,42,248,161,0],
 [3,78,69,205,190,1],[2,232,61,104,143,-1],[1,137,77,119,128,0],[0,171,78,111,191,1]
];
function landscape(which){
 const [scheme,notch,high,sun,course,shore]=claims[which];
 open(336,134,2,383413+which*791);
 const [ink,mid,moss,pale,umber]=colours[scheme];
 const fill=(v,t)=>shape(v,t);
 rect(0,0,336,134,pale);
 // Parallel engraved lines become wider at the top of each plate.
 for(let y=1;y<89;y+=1.56)line([0,y,336,y],moss,.984-y*.012);
 let r=roll(10,17);ring(sun,28,r,umber,.5,umber);
 for(let i=0;i<24;i++){
  const x=roll(7,300),y=roll(5,56);
  for(let j=0;j<6;j++)line([x+roll(-4,4),y+j*.479,x+roll(6,52),y+j*.479],pale,.56);
 }
 const peaks=[notch,notch+roll(34,67),notch-roll(37,75),roll(9,55),roll(284,337)];
 for(let layer=0;layer<3;layer++){
  const jit=hill(0,341,2.72,1.8),detail=hill(0,356,8,3.6),coarse=hill(0,381,29,6);
  const slope=layer===0?.97:layer===1?.492:.215;
  function top(x){
    let g=76;
    for(let k=0;k<5;k++){
     const m=peaks[k]+layer*63*(k%2?1:-1);
     g=min(g,84-(high+1.7)*(1-.271*layer)+8*(k>0)+k*1.83+abs(x-m)*slope)
    }
    return min(87,g)+.72*jit(x)+detail(x)+coarse(x)*.64+layer*2;
  }
  const hue=[moss,mid,ink][layer];
  let ribbon=[-1,112];
  for(let x=0;x<340;x+=1.18)ribbon.push(x,top(x));
  ribbon.push(340,113);
  path(ribbon,hue,.8,layer===0?pale:layer===1?moss:mid);
  for(let x=0;x<337;x+=roll(.52,1.26)){
   const steep=top(x+3)-top(x-1),h=top(x),white=h<(which===13?41:27);
   let a=h+(white?max(0,8+3*sin(x*.097)+2*jit(x)):0);
   let recess=(steep>0&&layer<2)||layer===2;
   const vertical=roll(12,39);
   line([x,a,x+vertical*.187,a+vertical*.516,x+vertical*.441,a+vertical],hue,recess?.816:.283);
   if(recess&&x%2<.667)line([x,a+6,x-3,a+10],hue,.438);
   if(!recess&&white)line([x,h,x+2,h+roll(2,12)],pale,.81);
  }
 }
 for(let level=0;level<2;level++){
  const slope=hill(0,384,19,7);
  for(let x=0;x<339;x+=roll(.69,2)){
   const h=roll(4,19+level*4);
   const y=92+level*5+slope(x)*.31-abs(course-x)*.055;
   twig(x,y,h,h*.184,level?ink:mid);
   line([x,y-2,x,y+8],level?ink:mid,3);
  }
 }
 rect(0,93,336,43,moss);
 for(let i=0;i<445;i++){
   let x=roll(0,336),y=roll(93,134);
   line([x,y,x+roll(1,12),y-.146],pick([mid,ink,pale]),roll(.15,.658));
 }
 // Water, bar and narrow shaded bank.
 function branch(center,d,span,bend,turn){
  for(let i=0;i<=129;i++){
   let f=i/129,y=91+f*45;
   let x=center+d*f+bend*sin(f*turn+.271*which)*pow(f,.613);
   let w=(8+span*pow(f,1.19))*(1+.141*cos(f*turn*2));
   let bank=roll(-1,1);
   line([x-w-2+bank,y,x+w+3,y],ink,.92);
   line([x-w+bank,y,x+w,y],pale,.95);
   for(let j=0;j<3;j++){
    let rx=x+w*roll(-.88,.72);
    line([rx,y,rx+w*roll(.08,.28),y-.06],pick([moss,moss,mid]),roll(.12,.49));
   }
  }
 }
 branch(course,shore*-17,which===2?97:which===11?21:which===14?37:63,which===3?114:28,which===3?7.9:5.3);
 if(which===11)for(const i of [-1,1])branch(course,i*117,38,i*32,6.4);
 if(which===1||which===5){
    let lx=which===1?71:122,dy=which===1?5:-12;
    const deck=x=>81+dy*(x-lx)/155;
    for(let i=0;i<6;i++){
      let x=lx+i*31,y=deck(x);
      for(let m of [-1,1])line([x+m*2,y,x+m*6,108],ink,2);
      if(i<5){
       line([x+3,y+2,x+26,99],ink,1.42);
       line([x+28,deck(x+31)+2,x+6,99],ink,1.42);
      }
    }
    line([lx-8,deck(lx-8),lx+161,deck(lx+161)],ink,4.13);
    for(let i=-7;i<161;i+=9.7)line([lx+i,deck(lx+i),lx+i,deck(lx+i)-6],ink,1);
    line([lx-8,deck(lx-8)-5,lx+161,deck(lx+161)-5],ink,1.25);
 }
 if(which===4||which===10){
   p.save();p.translate(which===4?66:238,89);p.scale(which===4?1:.67,which===4?1:.67);
   rect(-6,-42,5,45,ink);rect(15,-25,8,29,ink);
   fill([-34,-16,-15,-31,28,-26,42,-9,41,6,-35,6],ink);
   fill([-31,-13,-13,-24,1,-10,1,3,-31,3],umber);
   for(let i=0;i<6;i++)rect(i*11-27,-9,4,6,pale);
   line([-37,-12,-13,-30,4,-11],pale,1.267);
   for(let i=0;i<21;i++)line([i*2+2,-11,i*2+2,4],mid,.6);
   p.restore();
 }
 if(which===7||which===8||which===12||which===14){
   const channel=(which===8||which===14);
   for(let edge of [-1,1]){
    if(edge===1&&!channel)continue;
    p.save();p.translate(edge<0?0:336,0);p.scale(-edge,1);
    for(let j=0;j<19;j++){
       let w=roll(24,74)+(channel?13:3),y=24+j*4.82+roll(-3,3);
       path([-4,y-7,w*.59,y-2,w,y,w-11,y+13,-4,y+21],ink,.68,mid);
       for(let k=0;k<21;k++){let u=roll(0,w);line([u,y+roll(0,5),u+roll(-2,8),y+roll(3,11)],k%4?ink:moss,.66)}
    }
    p.restore();
   }
 }
 if(shore!==0)for(let j=0;j<13;j++){
  let loc=roll(0,76),h=roll(34,107)*(1-.59*loc/76);
  let x=shore>0?337-loc:loc-1;
  if(which===0&&j%2===0)foliage(x,127,22,h,ink,mid);
  else twig(x,roll(104,137),h,h*.153,ink);
 }
 for(let i=0;i<16;i++){
   let x=pick([roll(-4,65),roll(271,339)]);
   boulder(x,roll(112,137),roll(4,18),ink,pick([mid,moss]));
 }
 if(which===2||which===12||which===11||which===15){
  for(let j=0;j<(which===12?3:7);j++){
   let x=roll(113,211),y=roll(12,38),a=roll(3.2,7);
   line([x-a,y-a*.18,x-a*.371,y-a*.183,x,y+a*.218,x+a*.541,y-a*.23,x+a,y-a*.25],ink,.912);
  }
 }
 if(which===6||which===13||which===0){
  for(let j=0;j<73;j++){
   let x=roll(0,99),h=roll(4,30),w=roll(-7,7);
   line([x,134,x+w,134-h],ink,.761);
   for(let k=.3;k<1;k+=.157){
     let u=x+w*k;
     line([u,134-h*k,u+roll(-2,2),132-h*k],(k>.66&&which!==13)?umber:mid,1.8);
   }
  }
 }
 for(let l=0;l<3;l++){p.lineWidth=[3,.89,1][l];p.strokeStyle=[ink,pale,ink][l];p.strokeRect(1+l*1.73,1+l*1.73,334-l*3.46,132-l*3.46)}
 // Thin broken ink and tiny pinholes imitate a dry pull.
 for(let j=0;j<6800;j++){
  p.globalAlpha=roll(.1,.69);rect(roll(0,336),roll(0,134),roll(.11,.74),roll(.12,.56),pale)
 }
 p.globalAlpha=1;
 save('Plate'+which);
}
for(let i=0;i<16;i++)landscape(i);

// Single-ink surveyor's dry seal. The same die is applied as a light
// watermark on an open claim and in full ink once all four cuts close.
function seal(){
 open(208,208,3,881);p.translate(104,104);const ink='#ffffff';
 for(let j=0;j<2;j++){
  const v=[];for(let k=0;k<1981;k++){
   let a=k*tau/1980,u=94.85+3.4*cos(44*a+j*PI);
   v.push(u*cos(a),u*sin(a));
  }
  line(v,ink,1.38)
 }
 for(const [r,w] of [[90,2.89],[86,.93],[64,.96],[60,2.53],[54,.86]])ring(0,0,r,ink,w);
 function arcText(s,r,h,f,back){
  let v=back?-1:1;
  for(let i=0;i<s.length;i++){
    let phi=v*(i-(s.length-1)*.5)*f;
    p.save();p.rotate(phi);
    words(s[i],0,-r*v,h,ink);p.restore();
  }
 }
 arcText('GANNET BASIN',75,16,.188,false);
 arcText('LAND OFFICE',74.7,16,.186,true);
 for(const sign of [-1,1]){
  ring(sign*75,0,4,null,0,ink);ring(sign*75,0,6.4,ink,.841);
  for(let i=0;i<2;i++){
   p.save();p.rotate(sign*(i?.278:-.278));shape([sign*69,0,sign*75,-5,sign*81,0,sign*75,5],ink);p.restore()
  }
 }
 for(let i=0;i<90;i++){p.save();p.rotate(i*tau/90);line([0,56,0,57.4],ink,1.28);p.restore()}
 p.save();p.translate(0,-15);p.scale(.98,.98);
 line([-43,8,-31,-7,-26,-3,-17,-18,-12,-15,-2,-31,8,-14,13,-18,21,-9,25,-12,39,7],ink,2.1);
 for(let i=0;i<9;i++){
  let x=3*i-1,y=-28+i*3;
  line([x,y,x+6,y+12],ink,.71)
 }
 for(let j=0;j<4;j++)line([-43,10+j*2.34,-20,10+j*2.34],ink,1);
 for(let j=0;j<4;j++)line([25,10+j*2.34,43,10+j*2.34],ink,1);
 p.restore();
 p.save();p.rotate(.885);
 line([2,-31,2,40],ink,4.2);
 line([-14,-21,-5,-28,3,-29,14,-27,21,-22,6,-23,-3,-23,-14,-21],ink,2.21);
 rect(-4,-27,12,5,ink);
 p.restore();
 p.save();p.rotate(-.887);
 line([-1,-27,-1,36],ink,4.25);
 line([-6,31,4,31,5,40,-7,40,-6,31],ink,1.76);
 shape([-12,-18,10,-18,11,-29,5,-37,-1,-42,-8,-36,-13,-29],ink);
 p.restore();
 for(let j=0;j<6;j++)line([-16+j,31+j*2,16-j,31+j*2],ink,.98);
 p.globalCompositeOperation='destination-out';
 for(let j=0;j<10537;j++)rect(roll(-101,101),roll(-101,101),roll(.19,1.06),roll(.21,.87),ink);
 save('LandOffice');
}
seal();
function plateBorder(){
 open(401,221,2,47);p.translate(.5,.5);
 p.strokeStyle='#ffffff';
 for(const [gap,w] of [[1,1.7],[3.73,.79],[12,.79],[14,1.32],[15.7,.44]]){
    p.lineWidth=w;p.strokeRect(gap,gap,400-2*gap,220-2*gap)
 }
 for(let i=0;i<4;i++){
    const width=i%2?220:400;
    for(let n=0;n<4;n++) {
      let v=[];
      for(let j=0;j<=width-24;j+=.42){
       let phi=j*PI/8;
       v.push(12+j+2*sin(phi*2+n*PI/2),8+3*cos(phi+n*PI/2));
      }
      line(v,'#ffffff',.326);
    }
    p.save();p.translate(8,8);
    for(let n=0;n<8;n++){
       p.rotate(PI/4);line([0,0,-2,-3,0,-6.3,2,-3,0,0],'#fff',.53);
    }
    p.restore();
    p.translate(width,0);p.rotate(PI/2);
 }
 save('BankBorder');
}
plateBorder();
