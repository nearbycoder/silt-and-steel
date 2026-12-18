// Original lithology drawings and sectional core trays for the survey office.
// All weights and coordinates are in points on a 600 x 240 field sketch.
const fs=require('fs'),{createCanvas}=require('@napi-rs/canvas');
const output='Game/Assets/Resources/Parts/';
let seed,ctx,page;
const {sin,cos,PI,abs,floor,min,max,pow,exp}=Math;
function rng(){seed=(Math.imul(seed,1664525)+1013904223)>>>0;return seed/4294967296}
const roll=(a,b)=>a+(b-a)*rng(),pick=a=>a[(rng()*a.length)|0];
function open(x,y,scale,tag){
 seed=tag;
 page=createCanvas(x*scale,y*scale);ctx=page.getContext('2d');
 ctx.scale(scale,scale);ctx.lineJoin='round';ctx.lineCap='round'
}
function close(name){
 fs.writeFileSync(output+name+'.png',page.toBuffer('image/png'))
}
function path(points,stroke,fill,lw=1){
 const c=ctx;c.beginPath();
 for(let i=0;i<points.length;i+=2)c[i?'lineTo':'moveTo'](points[i],points[i+1]);
 if(fill){c.closePath();c.fillStyle=fill;c.fill()}
 if(stroke){c.strokeStyle=stroke;c.lineWidth=lw;c.stroke()}
}
function pebble(x,y,w,h,rot,ink,colour,line=.7){
 const p=[],n=7+floor(rng()*4);
 for(let j=0;j<n;j++){
   const a=2*PI*j/n,dx=cos(a)*w*roll(.8,1.11),dy=sin(a)*h*roll(.82,1.2);
   p.push(x+dx*cos(rot)-dy*sin(rot),y+dx*sin(rot)+dy*cos(rot))
 }
 p.push(p[0],p[1]);path(p,ink,colour,line)
}
function transect(level){
 open(600,240,2,8314+level);
 const top=x=>102-51*(x/600)-7*sin(x*.012)-7*exp(-((x-266)**2)/3100)+5*cos(x*.044)+sin(x*.135)+.84*cos(x*.61)+13*exp(-((x-21)**2)/1271);
 const pay=x=>top(x)+(level===0?0:(.33*level+.05)*(49+7*sin(x*.028)+12*cos(x*.0093)));
 const bed=x=>180+20*sin(x*.015)+11*cos(x*.029)+3.7*sin(x*.116)+1.94*cos(x*.87)+4*sin(x*.051)-x*.029;
 const bottom=x=>223+5*cos(x*.086)+3*cos(x*.22)+1.83*cos(x*.78)+1.4*sin(x*2.3);
 const zone=(upper,lower,f,c,line=1)=>{
   const pts=[];
   for(let x=0;x<=600;x+=1.5)pts.push(x,upper(x));
   for(let x=600;x>=0;x-=1.5)pts.push(x,lower(x));
   path(pts,c,f,line)
 };
 // Hatching, graphite lines, and the strata column are printed over the paper.
 for(let x=0;x<=600;x+=15)path([x,0,x,237],'#39655333',null,x%60===0?.67:.37);
 for(let y=0;y<240;y+=15)path([0,y,600,y],'#39655332',null,y%60===0?.67:.37);
 const horizon=x=>51+9*cos(x*.034)-12*sin(x*.01)+3*sin(x*.084)+1.87*cos(x*.42)+sin(x*.986);
 zone(horizon,top,'#7e998f31','#546c5d8b',.87);
 for(let i=0;i<278;i++){
   const x=rng()*600,y=horizon(x);path([x,y+.4,x+roll(3,11),y+roll(4,13)],'#4569554a',null,.66)
 }
 for(let i=0;i<185;i++){
    const x=roll(86,597),y=top(x)+3,h=(roll(7,30)+16*(x/600))*pow(.84+.23*sin(x*.041),2);
    const dark=pick(['#2d4b3dda','#305347bb','#526756ad','#455747ea','#274836b8']);
    path([x,y,x+.37,y-h],dark,null,max(.61,h*.026));
    for(let k=.22;k<.89;k+=roll(.056,.125)){
      const v=h*k,wide=max(1,v*.183);
      path([x-wide*roll(.57,1),y-h+v+wide*.48,x,y-h+v*.78,x+wide*roll(.71,1.14),y-h+v+wide*.69,x,y-h+v*.986],dark,dark,.67)
    }
 }
 // The water at the low edge of the bar and loose stones at the surface.
 zone(x=>min(top(x),104),top,'#5b948aa0','#416d62',.7);
 for(let i=0;i<91;i++){
   const x=roll(0,97),y=roll(103,126);
   if(y<top(x))path([x,y,x+roll(3,11),y-.65],'#fcf7da91',null,.77)
 }
 zone(bed,bottom,'#687168d3','#343e36',1.45);
 for(let i=0;i<155;i++){
   const x=roll(0,600),y=bed(x)+roll(3,67);if(y>bottom(x)-3)continue;
   path([x,y,min(600,x+roll(4,20)),y-6],'#e9dfbc71',null,.87)
 }
 for(let x=0;x<600;x+=roll(8,22)){
   let pt=[x,bed(x)],a=x;
   while(pt[pt.length-1]<bottom(x)-19){
     a+=roll(2.27,12.8);pt.push(a,pt[pt.length-1]+roll(8,16))
   }
   pt.push(a+9,bottom(x));path(pt,'#303e38c7',null,1.18);
   path([pt[0]+1,pt[1],pt[2]+1,pt[3]],'#f2e3b77d',null,.89)
 }
 zone(pay,bed,'#cb9442ce','#7e572d',1.26);
 for(let i=0;i<1580;i++){
   const x=roll(1,599),a=pay(x),b=bed(x),y=roll(a+2,b-4);
   if(y<a+2)continue;
   const r=roll(.85,4.83)*min(1,(b-a)*.04);
   if(rng()>.34)pebble(x,y,r,r*.58,roll(-.74,.27),'#674822b8',pick(['#f5d788','#f0c574ac','#b67e36aa','#814e2f55','#f1db9f95']),.73);
   else path([x-.3,y,x+r*.58,y-.25],'#66492cc2',null,.94)
 }
 for(let x=0;x<600;x+=roll(1,3)){
   path([x,bed(x)-1,x+2,bed(x)-roll(3,7)],'#713f2299',null,.88)
 }
 if(level){
   zone(top,pay,'#ae8662d1','#60452f',1.1);
   for(let i=0;i<905;i++){
     const x=rng()*600,a=top(x)+2,b=pay(x)-2,y=roll(a,b);
     if(rng()>.27)path([x,y,x+roll(1,7),y+roll(-1.34,.2)],pick(['#583e2baa','#f1d6a195']),null,.82);
     else pebble(x,y,roll(1,3),1.1,roll(-1,.34),'#654b34a3','#46291553',.52)
   }
 }
 zone(x=>top(x)-3.3,top,'#556143','#464f3b',1.63);
 for(let i=0;i<260;i++){
   const x=roll(55,600),y=top(x)-2.9;
   path([x,y,x+roll(-2,4),y-roll(1.6,6)],'#3c4f37d3',null,roll(.5,1.35))
 }
 for(let j=0;j<70;j++){
    const x=roll(22,587),r=roll(.79,4.17);
    pebble(x,top(x)-4,r,r*.74,roll(-.43,.25),'#44432dd6','#cbb280',.8)
 }
 close('Section'+level)
}
for(let i=0;i<4;i++)transect(i);

// A split tube in a felt-lined core box. Cracks are generated in cylinder
// space, with a common light across the clay, pay, and fractured rock.
function cylinder(soil,variant) {
 open(334,36,2,19508+soil*29+variant*1036);
 const c=ctx;
 const grad=(x,y,u,v,a)=>{
    const g=c.createLinearGradient(x,y,u,v);for(let i=0;i<a.length;i+=2)g.addColorStop(a[i],a[i+1]);return g
 };
 function slot(x,y,w,h,r,paint){c.beginPath();c.roundRect(x,y,w,h,r);c.fillStyle=paint;c.fill()}
 slot(0,0,334,36,3,grad(0,0,0,36,[0,'#191712',.857,'#131513',.94,'#282d25',1,'#706d5f']));
 for(const x of [5,329]){
    slot(x-3.5,1,7,33,2,grad(x-3.5,0,x+3.5,0,[0,'#222520',.27,'#c1aa85',.46,'#9c8865',.75,'#5a5744',1,'#171511']));
    path([x-2,22,x+.9,22],'#eee1bb6e',null,.62)
 }
 if(soil<0){
    for(let i=17;i<322;i+=7)path([i,24,i+6,14],'#6f70633f',null,1.02);
    close('CoreEmpty');return;
 }
 const boundary=soil===0?13:[82,103,66][variant], contact=roll(210,256);
 const gravel=['#926846','#816241','#996d3c'][variant];
 c.save();
 slot(11,4,312,27,2,gravel);c.clip();
 const pigment=i=>i===0?['#816049','#897059','#855f46'][variant]:i===1?['#67675e','#786651','#636358'][variant]:
                    i===2?['#905f44','#91603f','#80563e'][variant]:'#686965';
 const front=y=>boundary+sin(y*.43)*1.8+5.4*cos(y*.089);
 const tail=y=>contact+3.4*sin(y*.489)+cos(y*.271-1)*4;
 if(soil>0)for(let i=3;i<31;i+=.4)path([10,i,front(i),i],pigment(soil-1),null,.8);
 for(let i=3;i<31;i+=.4)path([tail(i),i,324,i],pigment(3),null,.8);
 for(let i=0;i<5800;i++){
    const x=roll(9,325),y=roll(4,31),dist=x>front(y)&&x<tail(y),rock=x>=tail(y);
    const pal=dist?['#43261699','#482a1d9f','#ad8b65af','#f9dea675','#7e4b2d7a','#2b211bbf','#fff2af7a']:
     ['#13130f6c','#e1c8a752','#eaeada91','#00000056','#f8e8b841','#d2b69365'];
    path([x,y,x+(rock?.37:roll(.05,1.13)),y+roll(-.95,.46)],pick(pal),null,roll(.18,.91))
 }
 for(let k=0;k<146;k++){
    const x=roll(boundary+3,contact),y=roll(4,30),w=roll(1.2,4.36),h=w*roll(.42,.95);
    const ink=pick(['#a27d56','#786759','#9d724c','#67523a','#bda481','#6d6157','#966950']);
    pebble(x,y,w,h,roll(-.6,.3),'#3a302bbe',ink,.57);
    path([x-w*.52,y-h*.49,x-w*.16,y-h*.7,x+w*.44,y-h*.51],'#fff4cf89',null,.59);
 }
 for(let k=0;k<30;k++){
    const x=roll(contact+2,324);let p=[x,2];
    for(let j=1;j<10;j++)p.push(x+j*.82+roll(-1.48,2.34),j*4);
    path(p,pick(['#ccc8b441','#3c34292e','#ddd1ae53']),null,roll(.37,1.4))
 }
 for(const x of [45,138,contact+9,305]){
    const p=[x,1];for(let j=1;j<=8;j++)p.push(x+roll(-3,3)-j*.45,j*4);
    path(p.map((v,i)=>i%2?v:v+.72),'#fff4c28a',null,.84);
    path(p,'#251e1ca6',null,roll(.57,1.56));
 }
 c.fillStyle=grad(0,4,0,32,[0,'#100f0e8e',.08,'#f6e7c33b',.23,'#fff7db60',.44,'#f6d79819',.57,'#07090e12',.80,'#18151aa3',.95,'#0c0d0eee',1,'#9a7d5c8a']);
 c.fillRect(10,3,315,31);c.restore();
 for(let i=0;i<24;i++){
   const x=roundEdge(i<12?11:323);
   path([x,roll(3,30),x+roll(-2,2),roll(6,31)],'#1d1b16b3',null,.59)
 }
 function roundEdge(x){return x+roll(-.84,1.37)}
 close('Core'+soil+variant)
}
for(let s=0;s<4;s++)for(let i=0;i<3;i++)cylinder(s,i);
cylinder(-1,0);
