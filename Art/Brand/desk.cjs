// Production artwork for the field office props, placed in Office.blend by desk.py.
const {createCanvas, GlobalFonts, loadImage}=require('@napi-rs/canvas');
const fs=require('fs'),path=require('path');
const images='Game/Assets/Resources/',out=process.argv[2]||'Builds/Studio/paper';
fs.mkdirSync(out,{recursive:true});
for(const [file,alias] of [['IBMPlexSansCondensed-Bold','Press'],['IBMPlexMono-Medium','PressMono'],['Anton-Regular','Poster']])
    GlobalFonts.registerFromPath(images+'Fonts/'+file+'.ttf',alias);
let c,p,w,h,n=529,ink='#383d38',paper='#e3d7b3',olive='#254b48',stamp='#9d3f23',blue='#3c5361';
const rng=()=>((n=1664525*n+1013904223>>>0)/4294967296),pi=Math.PI;
function sheet(width,height,colour=paper,res=2) {
    w=width;h=height;c=createCanvas(res*w,res*h);p=c.getContext('2d');p.scale(res,res);
    p.lineJoin=p.lineCap='round';rect(0,0,w,h,colour);
}
function rect(x,y,a,b,fill,stroke,r=.9) {
    if(fill){p.fillStyle=fill;p.fillRect(x,y,a,b)}
    if(stroke){p.strokeStyle=stroke;p.lineWidth=r;p.strokeRect(x,y,a,b)}
}
function line(coords,col,width=.9,fill){
    p.beginPath();
    for(let i=0;i<coords.length;i+=2)p[i?'lineTo':'moveTo'](coords[i],coords[i+1]);
    if(fill){p.fillStyle=fill;p.fill()}
    if(col){p.strokeStyle=col;p.lineWidth=width;p.stroke()}
}
function type(s,x,y,size,face='PressMono',col=ink,align='left'){
    p.font=size+'px '+face;p.fillStyle=col;p.textAlign=align;p.fillText(s,x,y);
}
function arc(x,y,r,fill,stroke,size=1,begin=0,end=pi*2){
    p.beginPath();p.arc(x,y,r,begin,end);
    if(fill){p.fillStyle=fill;p.fill()}
    if(stroke){p.strokeStyle=stroke;p.lineWidth=size;p.stroke()}
}
function save(label,spots=true){
    if(spots){
        p.save();
        for(let i=0;i<w*h/26;i++) {
            p.globalAlpha=.06*rng()+.02;rect(rng()*w,rng()*h,rng()*1.8,rng()*.82,i%5?'#28150e':'#fffce6')
        }
        for(let i=0;i<w/10;i++) {
            let x=rng()*w,y=rng()*h;
            p.globalAlpha=.018+rng()*.045;
            line([x,y,x+rng()*146,y+rng()*3-1.5],'#493f36',.61);
        }
        p.restore();
    }
    fs.writeFileSync(path.join(out,label+'.png'),c.toBuffer('image/png'));
}
function seal(x,y,angle,label,serial){
    p.save();p.translate(x,y);p.rotate(angle);p.globalAlpha=.73;
    for(let i of [0,4])rect(-66-i,-22-i,132+2*i,48+2*i,null,stamp,1.9);
    type(label,0,4,24,'Poster',stamp,'center');
    type(serial,0,19,10,'PressMono',stamp,'center');
    p.restore()
}
function rose(x,y,r,light,dark){
    p.save();p.translate(x,y);
    for(let i=0;i<16;i++){
        let v=i%4?i%2?.41:.67:1,b=r*.086;
        line([-b,0,0,-r*v,0,0],dark,.6,dark);
        line([0,0,0,-r*v,b,0],dark,.6,light);
        p.rotate(pi/8)
    }
    arc(0,0,r*.071,light,dark,1.8);p.restore();
}
function compass(){
    sheet(520,520,'#e6e1c5');const r=260;
    for(let radius of [255,232,225,165,96])arc(r,r,radius,null,olive,radius>170?2.1:1.3);
    for(let k=0;k<360;k++){
        p.save();p.translate(r,r);p.rotate(k*pi/180);
        line([0,-255,0,k%10===0?-230:k%5===0?-237:-246],olive,k%10===0?2.4:1.2);
        if(k%90===0)type('NESW'[k/90],0,-177,51,'Poster',k===0?stamp:olive,'center')
        else if(k%15===0)type(String(k),0,-187,20,'PressMono',olive,'center')
        p.restore()
    }
    rose(r,r,148,'#cebe95',olive);
    type('GANNET',r,184,15,'Press',ink,'center');
    type('BASIN',r,350,13,'Press',ink,'center');
    save('Compass')
}
function blueprint(){
    const cream='#d2e5df';
    sheet(742,516,'#23526a');
    for(let i=0;i<w;i+=14)rect(i,0,.61,h,'#baccc634');
    for(let i=0;i<h;i+=14)rect(0,i,w,.61,'#baccc634');
    rect(15,15,w-30,h-30,null,cream,1.7);
    for(let i=0;i<9;i++)type('ABCDEFGHJ'[i],31+i*80,37,11,'PressMono',cream);
    function step(x,y,ratio){
        p.save();p.translate(x,y);p.scale(ratio,ratio)
        for(let j=0;j<8;j++){
            p.save();p.rotate(j*pi/4);
            rect(-7,-97,14,20,null,cream,1.75);
            arc(0,-57,4,null,cream,1.7);
            arc(0,-57,6,null,cream,.91);
            p.restore()
        }
        for(let r of [80,72,67,47,32,20,17])arc(0,0,r,null,cream,r===80?2.5:1.6);
        for(let k=0;k<5;k++){
            let a=k*2*pi/5;
            arc(40*Math.cos(a),40*Math.sin(a),4,null,cream,1.07)
        }
        p.setLineDash([6,4,2,4]);
        line([-112,0,112,0],cream,.98);line([0,-112,0,112],cream,.98);
        p.restore()
    }
    step(157,162,1.07);step(566,220,1.49);step(144,387,.66);
    for(const [x,y,a,b,txt] of [[157,162,256,89,'03'],[566,220,702,110,'05'],[144,387,238,332,'01']]){
        line([x,y,a,b],cream,1.17);arc(a,b,15,'#23526a',cream,1.42);type(txt,a,b+6,14,'PressMono',cream,'center')
    }
    for(let i=0;i<2;i++)for(let j=0;j<4;j++) {
        const l=292+i*53,m=96+j*73;
        rect(l,m,32,55,null,cream,1.3);rect(l+3,m+2,26,51,null,cream,.93);
        for(let k of [11,43])arc(l+16,m+k,7,null,cream,1.12)
    }
    rect(391,402,336,99,null,cream,2);rect(391,458,336,1.5,cream);rect(632,403,1.5,97,cream);
    type('TRACK DRIVE',404,441,32,'Poster',cream);
    type('GANNET   /   MACHINE SHOP',406,485,13,'PressMono',cream);
    type('B  /  17',649,440,17,'Press',cream);type('1 : 5',648,485,16,'PressMono',cream);
    type('IDLER     •     GROUP 03',71,294,12,'PressMono',cream);
    save('Sprocket')
}
function card(code,title,head,touch,colour){
    sheet(476,328,colour);
    for(let i=0;i<13;i++)arc(13.2,14.5+i*25,4.3,'#5b5645');
    line([24,0,24,h],stamp,1.3);type('GANNET    •    BASIN',34,30,12,'PressMono',olive);
    type(code,456,32,17,'PressMono',stamp,'right');
    type(title,34,72,35,'Poster',ink);
    rect(33,84,424,1.4,ink);rect(33,88,424,2,ink);
    for(let x of [33,142,236,308,376,457])rect(x,94,.88,185,'#918e6f');
    for(let i=0;i<=7;i++)rect(33,99+i*26,424,.8,'#88826a');
    head.forEach((v,i)=>type(v,[40,151,244,314,381][i],116,11,'Press',olive));
    const values=[['VALVE',124,.03],['ROLLER',581,.12],['FILTER',373,.24],['SEAL',274,.04]];
    if(code.startsWith('TS'))for(let i=0;i<4;i++)values[i]=[['M. VALE',45,7],['C. SOTO',36,6],['B. WYNN',45,7],['R. HOLT',39,6]][i];
    for(let i=0;i<4;i++){
        const y=143+i*26,v=values[i];
        type(v[0],41,y,13,'PressMono',blue);
        type('GB '+v[1],153,y,12,'PressMono',blue);
        type(String(v[2]),250,y+1,12,'PressMono',blue);
        line([325,y-4,330,y,341,y-13],blue,1.62)
    }
    type('COPY 2    /    FIELD OFFICE',34,310,10,'PressMono',olive);
    seal(386,250,-.228,touch,'GANNET   NO. 462');
    save(code.split(' ')[0])
}
function rule(){
    sheet(1168,154,'#b9bfaf');
    for(let i=0;i<=200;i++){
        for(let j=0;j<2;j++){
            const y=j?154:0,sign=j?-1:1;
            const x=28+i*5.56;
            rect(x,y,1.08,sign*(i%10===0?46:i%5===0?34:21),ink);
            if(!j&&i%10===0)type(String(i/10),x,64,16,'PressMono',i%50===0?stamp:ink,'center')
        }
    }
    type('METRIC   •   SHOP  03',584,96,15,'Press',olive,'center');save('Rule')
}
async function prints(){
    sheet(862,653,'#d7d0aa');
    const river=await loadImage(images+'Cartography/District.png');
    p.globalAlpha=.857;p.drawImage(river,25,25,w-50,h-50);p.globalAlpha=1;
    for(let j=0;j<10;j++){
        let x=j*84+62;
        line([x,25,x,h-25],'#25585292',1);
        type(String(537+j),x-9,20,9,'PressMono',olive)
    }
    for(let j=0;j<7;j++){
        let y=j*82+65;line([25,y,w-25,y],'#25585292',1);
        type(String(6840+j),30,y-4,10,'PressMono',olive)
    }
    rect(25,25,w-50,h-50,null,olive,1.7);rose(112,139,56,paper,ink);
    type('N',112,73,21,'Press',stamp,'center');
    rect(79,496,246,101,'#dcd3afea',olive,1.38);
    type('GANNET BASIN',94,550,42,'Poster',olive);
    type('FIELD SHEET   •   04',94,579,15,'PressMono',ink);
    for(let i=1;i<=3;i++)rect(i*w/4,25,2,h-50,'#d6c8a949');
    save('Traverse')
    for(let j=0;j<2;j++){
        sheet(284,340,'#dbd5c8');rect(16,16,252,261,j?'#3d403c':'#435148');
        let head=await loadImage(images+'Catalog/Crew0'+j+'.png');
        p.drawImage(head,16,20,252,252);
        type(j?'GB 02    /    CAL SOTO':'GB 01    /    MIKA VALE',21,314,16,'PressMono',ink);
        save('Portrait'+j)
    }
}
compass();rule();blueprint()
card('TS  4869','SHIFT CARD',['SURNAME','PAY NO.','DAYS','IN','OUT'],'FILED','#d7be87');
card('WO  3174','WORK ORDER',['PART','STOCK NO.','UNITS','IN','OUT'],'RECEIVED','#ded9bb');
prints().catch(error=>{console.error(error);process.exitCode=1})
