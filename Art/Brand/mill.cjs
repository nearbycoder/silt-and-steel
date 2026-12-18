// Wet end instrument faces. Values are etched onto the dial before the moving
// index, pivot and glass are drawn. Keep the sweep in sync with Switchboard.
const fs=require('fs'),{createCanvas,GlobalFonts}=require('@napi-rs/canvas');
const out='Game/Assets/Resources/Print/';
const {PI,sin,cos,pow,round}=Math,ink='#22271f';
const face='IBM Plex Sans Condensed';
GlobalFonts.registerFromPath('Game/Assets/Resources/Fonts/IBMPlexSansCondensed-Bold.ttf',face);
const c=createCanvas(384,384),p=c.getContext('2d');p.scale(2,2);p.translate(96,96);
const save=name=>{fs.writeFileSync(out+name+'.png',c.toBuffer('image/png'));p.clearRect(-96,-96,192,192)};
let s=448;
function r(){s=(Math.imul(s,1664525)+1013904223)>>>0;return s/4294967296}
function stops(g,...pairs){for(let k=0;k<pairs.length;k+=2)g.addColorStop(pairs[k],pairs[k+1]);return g}
function disc(radius,fill,x=0,y=0){p.beginPath();p.arc(x,y,radius,0,2*PI);p.fillStyle=fill;p.fill()}
const angle=t=>(t-.5)*PI*1.44;
function band(a,b,radius,thick,ink){
 p.strokeStyle=ink;p.lineWidth=thick;p.beginPath();p.arc(0,0,radius,angle(a)-PI/2,angle(b)-PI/2);p.stroke()
}
function type(text,x,y,size,colour=ink){
 p.fillStyle=colour;p.font='bold '+size+'px "'+face+'"';p.textAlign='center';p.textBaseline='middle';p.fillText(text,x,y);
}
const ruby='#b33e27',pine='#387359',amber='#c78a2a';
for(const [idx,title,unit,limit,values,ranges] of [
 [0,'SLURRY','WATER / ROCK',8,8,[[0,.37,ruby],[.37,.447,amber],[.447,.553,pine],[.553,.63,amber],[.63,1,ruby]]],
 [1,'RECOVERY','PERCENT',100,5,[[0,.42,ruby],[.42,.69,amber],[.69,1,pine]]],
 [2,'PLANT LOAD','PERCENT',200,4,[[0,.36,amber],[.36,.5,pine],[.5,.62,amber],[.62,1,ruby]]]
]){
 disc(95,'#070b09',0,1);
 disc(92.5,stops(p.createLinearGradient(-66,-75,59,83),0,'#4e5145',.19,'#e1dcc4',.25,'#a49777',.41,'#524f40',.65,'#2f3430',.78,'#7d7d6b',.88,'#b5ae90',1,'#3b3a2e'));
 disc(90,'#353832');disc(87,stops(p.createLinearGradient(0,-82,0,83),0,'#121510',.6,'#494a37',1,'#dac6a0'));
 disc(84,'#171713');
 disc(81.5,stops(p.createRadialGradient(-6,5,6,0,4,83),0,'#f7f0d5',.85,'#e5d7ac',.94,'#cab787',1,'#6f6849'));
 for(let j=0;j<6900;j++){
    const radius=81*Math.sqrt(r()),a=r()*PI*2;
    disc(.06+r()*.73,r()<.31?'#fffaec49':'#34230a12',sin(a)*radius,-cos(a)*radius)
 }
 p.lineCap='butt';
 for(const [a,b,colour]of ranges)band(a,b,73.5,6.3,colour);
 band(0,1,69.4,1.12,'#46442f');
 const ticks=limit===8?40:limit===100?50:40,step=ticks/values;
 for(let j=0;j<=ticks;j++){
   const t=j/ticks,a=angle(t),x=sin(a),y=-cos(a),major=j%step===0;
   const bottom=major?59:j%5?65:62;
   p.beginPath();p.strokeStyle=ink;p.lineWidth=major?2.1:1.31;
   p.moveTo(x*69,y*69);p.lineTo(x*bottom,y*bottom);p.stroke();
   if(major)type(round(limit*t).toString(),x*48,y*48,limit===200?13:15)
 }
 type(title,0,45,12.7);
 type(unit,0,57,9.4,'#4a4938');
 for(const x of [-38,38]){disc(2.2,'#736e59',x,56);disc(1.8,'#433e31',x,55.4);p.fillStyle='#bcae8c';p.fillRect(x-1.8,55,3.6,.64)}
 save('Gauge'+idx)
}
p.shadowBlur=3;p.shadowColor='#362a1394';p.shadowOffsetX=2;p.shadowOffsetY=3;
p.beginPath();p.moveTo(0,-76);p.lineTo(3.67,-4);p.lineTo(3.1,20);p.lineTo(-3.1,20);p.lineTo(-3.67,-4);p.closePath();
p.fillStyle='#ae361b';p.fill();p.lineWidth=.83;p.strokeStyle='#742918';p.stroke();p.shadowColor='transparent';
p.fillStyle='#ec7044';p.fillRect(.25,-44,.77,47);
disc(10,ink);disc(8.2,'#a59468');disc(6.45,'#28302a');disc(3.5,'#605e46');
p.fillStyle='#221e14';p.fillRect(-3,-.6,6,1.2);save('GaugeNeedle');
p.beginPath();p.moveTo(-79,-9);p.arc(0,0,80,PI+.11,PI*1.87);p.quadraticCurveTo(22,-53,-44,29);p.closePath();
p.fillStyle=stops(p.createLinearGradient(-31,-49,-12,24),0,'#fffef321',.75,'#fff9d611',1,'#fffed404');p.fill();
band(.18,.29,78,1.15,'#fff8de9e');band(.95,1.18,79,1.33,'#fff8de9e');
save('GaugeGlass');
