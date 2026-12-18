// Bookcloth, brass corners, cotton tie, field envelope and silver-print mounts.
// Run from the repository root with @napi-rs/canvas available to Node.
const {createCanvas,GlobalFonts,Path2D}=require('@napi-rs/canvas'),fs=require('fs');
const output='Game/Assets/Resources/Print/';
GlobalFonts.registerFromPath('Game/Assets/Resources/Fonts/IBMPlexMono-SemiBold.ttf','Cutter');
GlobalFonts.registerFromPath('Game/Assets/Resources/Fonts/Anton-Regular.ttf','Stamp');
let c,p,seed=121131;
const rand=(n=1)=>(seed=Math.imul(seed,1664525)+1013904223>>>0)*n/4294967296;
const image=(w,h,scale=2)=>{
 c=createCanvas(w*scale,h*scale);p=c.getContext('2d');p.scale(scale,scale);
 p.lineJoin='round';p.lineCap='round';p.textAlign='center';p.textBaseline='middle';
};
const ink=(d,f,s=null,w=1)=>{
 let path=typeof d==='string'?new Path2D(d):d;
 if(f){p.fillStyle=f;p.fill(path)}
 if(s){p.strokeStyle=s;p.lineWidth=w;p.stroke(path)}
};
const box=(x,y,w,h,f)=>{p.fillStyle=f;p.fillRect(x,y,w,h)};
const circle=(x,y,r,f,s,w)=>{let a=new Path2D();a.arc(x,y,r,0,2*Math.PI);ink(a,f,s,w)};
const text=(t,x,y,size,f,fam='Cutter')=>{p.fillStyle=f;p.font=size+'px "'+fam+'"';p.fillText(t,x,y)};
const grad=(x,y,a,b,...colors)=>{
 let q=p.createLinearGradient(x,y,a,b);
 for(let i=0;i<colors.length;i++)q.addColorStop(i/(colors.length-1),colors[i]);
 return q;
};
function finish(name,grain=0,fibre=.76){
 if(grain>0){
  const raw=p.getImageData(0,0,c.width,c.height),D=raw.data;
  for(let y=0;y<c.height;y++){
   let row=0;
   for(let x=0;x<c.width;x++){
    let a=(x+y*c.width)*4;
    if(!D[a+3])continue;
    row=.64*row+rand()-.5;
    let n=(rand()+rand()-.985+row*fibre)*grain;
    for(let i=a;i<a+3;i++)D[i]=Math.max(0,Math.min(255,Math.round(D[i]+n)));
   }
  }
  p.putImageData(raw,0,0);
 }
 fs.writeFileSync(output+name+'.png',c.toBuffer('image/png'));
}
function cloth(){
 image(512,512,1);
 box(0,0,512,512,grad(0,0,512,36,'#182622','#283732','#263630','#21332d','#1a2622'));
 for(let k=0;k<512;k+=3){
  box(k,0,.83,512,'#c1afa11b');box(0,k,512,1,'#0009004f');
  box(k+1,0,1.3,512,'#0a16132f');box(0,k+1,512,1,'#adac9a0d');
 }
 for(let j=0;j<11000;j++){
  let x=rand(512),y=rand(512);
  ink('M'+x+' '+y+'l'+rand(17)+' '+(rand(2)-1),null,rand()>.52?'#d8c4a309':'#04080316',rand(.78)+.33);
 }
 finish('Buckram',14,.92);
}
function fastener(){
 image(76,50,2);
 circle(16,26,10,'#151614','#675b44',2);
 circle(60,26,10,'#241f19','#9f8560',2);
 for(let x of [16,60])circle(x,26,6.4,'#0d100e','#453c32',1.15);
 let path='M15 26C19 -2 58 -2 61 26';
 ink('M15 27C19 3 58 3 61 27',null,'#090f0d7f',11);
 ink(path,null,'#312e25',10);
 ink(path,null,grad(7,9,67,24,'#473324','#ab8250','#f4ddac','#846740','#d4b980','#563e2d'),7.9);
 ink('M15 25C19 -3 57 -3 61 24',null,'#ecddaecc',1.48);
 ink('M18 24C20 2 52 1 58 24',null,'#483121b7',1.51);
 finish('BrassLoop',9);
}
function corner(){
 image(64,64,2);
 ink('M3 3H62L3 62Z','#16181592');
 ink('M1 1H59L1 59Z',grad(24,6,35,37,'#916f39','#ead493','#b08b4d','#7c643b','#cfb573'),'#332a18');
 ink('M5 5H49L5 49Z','#353328','#70592f');
 ink('M8 8H40L8 40Z',null,'#d4b473',1.3);
 circle(15,15,3.1,'#d9b87b','#553a1b',.6);
 ink('M16 16Q32 13 19 20Q13 31 16 16',null,'#d9b87b',1.3);
 for(let i=0;i<8;i++)circle(8+5*i,46-5*i,.86,'#352a21');
 finish('PhotoCorner',17);
}
function sleeve(){
 image(480,320);
 box(0,0,480,320,grad(0,0,432,324,'#ad7841','#c59e68','#bd9357','#caa877'));
 ink('M0 0L222 176L0 320Z','#b3854e','#996430',1);
 ink('M480 0L251 164L480 320Z','#b48e56','#926d3e',1);
 ink('M0 321V309L194 144H286L480 309V321Z',grad(0,131,0,320,'#a8783b','#c19351','#c3995d'),'#805a32',1.2);
 ink('M0 1V27L193 151Q241 178 288 150L480 28V0Z','#37251130');
 ink('M0 1V20L190 144Q241 171 287 143L480 20V0Z',grad(0,0,0,158,'#d1ab6c','#c3a16a','#c79854'),'#805931',1);
 ink('M8 19L193 137Q241 164 284 136L472 19',null,'#edd29f99',1.5);
 for(let i=0;i<1750;i++){
  let x=rand(480),y=rand(320);
  ink('M'+x+' '+y+'l'+rand(8)+' '+(rand(3)-1.5),null,rand()>.5?'#d7c7a72b':'#7f4e252c',.46+rand());
 }
 // Steel eyelets on leather washers, with the tie crossed around them.
 for(let y of [119,201]){
  circle(242,y+3,18,'#2c1a156e');
  circle(240,y,17.25,'#923c2b','#693022',1.3);
  circle(240,y,14.99,null,'#ce8364',.7);
  circle(240,y,7.4,'#c2964d','#714620',1.4);
  circle(240,y,4.1,'#41291b','#e8cf81',1.36);
 }
 let thread='M284 241Q248 215 231 185C225 176 222 163 233 146L246 127C256 115 239 102 233 116C226 127 249 165 248 192C250 211 231 218 232 200C233 182 251 147 258 130Q263 115 253 107';
 p.save();p.translate(1.9,1.7);ink(thread,null,'#52321797',3.1);p.restore();
 ink(thread,null,'#e8d1a8',2.33);ink(thread,null,'#b4916373',.81);
 for(let x of [26,454]){
  for(let y of [25,296])circle(x,y,1.75,'#412820aa');
 }
 text('G A N N E T     /     F I E L D   S U R V E Y',240,29,12,'#402d1e');
 box(64,45,352,.97,'#584127ae');box(64,48,352,.56,'#684620ae');
 text('GLASS   PLATE',240,76,34,'#563722','Stamp');
 p.save();p.rotate(-.088);
 ink('M13 152H125V214H13Z',null,'#94432be0',2.5);
 text('FRAGILE',69,181,23,'#94432b','Stamp');
 p.restore();
 p.save();p.translate(381,171);p.rotate(.096);
 circle(0,0,40,null,'#483928d9',2);circle(0,0,35.9,null,'#483928b6',1);
 ink('M-25 -8H-13L-8 -17H9L14 -8H25V19H-25Z',null,'#483928',2.55);
 circle(0,5,10.4,null,'#483928',2.4);circle(17,-2,2,'#483928');
 p.restore();
 text('KEEP DRY      /      OPEN IN THE DARKROOM',240,284,13,'#432d1f');
 box(54,300,372,.88,'#755631');
 finish('Glassine',14.3);
}
cloth();fastener();corner();sleeve();
