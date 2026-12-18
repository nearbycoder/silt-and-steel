// Screen printing for the GS-40 load computer. The lower edge of the atlas
// holds the numeric glyphs addressed by the in-cab shader.
const {createCanvas,Path2D,GlobalFonts}=require('@napi-rs/canvas');
const fs=require('fs'), root='Game/Assets/Resources/';
GlobalFonts.registerFromPath(root+'Fonts/IBMPlexSansCondensed-Bold.ttf','Panel');
GlobalFonts.registerFromPath(root+'Fonts/IBMPlexMono-SemiBold.ttf','Register');
const c=createCanvas(512,1024),g=c.getContext('2d');
const ink='#101c1d', type='#dce6d3', amber='#ffd060', mint='#92ebc6';
const fill=(x,y,w,h,color)=>{g.fillStyle=color;g.fillRect(x,y,w,h)};
const shape=(d,c)=>{g.fillStyle=c;g.fill(new Path2D(d))};
const text=(s,x,y,sz,color,f='Panel')=>{g.fillStyle=color;g.font=sz+'px '+f;g.fillText(s,x,y)};
fill(0,0,512,1024,ink);fill(0,0,512,80,amber);
// Twin peaks identification mark, edge alignment and radio bars
shape('M18 58L48 21H70L40 58ZM50 58L80 21H102L72 58Z',ink);
text('GANNET',107,58,49,ink);
text('GS-40',363,56,40,ink,'Register');
text('PAYLOAD',22,138,44,mint);
for(let i=0;i<5;i++)fill(386+21*i,126-i*7,13,8+i*7,mint);
fill(19,160,474,178,'#071213');
text('kg',387,295,72,amber);
for(const [j,s] of ['BIN','LIFE','STOCK'].entries()){
  const y=373+j*86;
  text(s,22,y+40,42,type);
  fill(162,y,328,46,'#38494a');
  for(let k=1;k<10;k++)fill(162+32.8*k,y,4,46,ink);
}
for(let k=0;k<10;k++){
  // Stroke ends are clipped on the bias of the original LCD.
  const print=['abcdef','bc','abged','abgcd','fgbc','afgcd','afgcde','abc','abcdefg','abcdfg'][k];
  const segments={a:[25,4,0],b:[44,26,1],c:[44,71,1],d:[25,93,0],e:[6,71,1],f:[6,26,1],g:[25,48,0]};
  g.save();g.translate(6+k*50,757);
  for(const [key,[x,y,r]] of Object.entries(segments)){
    g.save();g.translate(x,y);g.rotate(r*Math.PI*.5);
    shape('M-20 0L-15 -5H15L20 0L15 5H-15Z',print.includes(key)?amber:'#1b2320');
    g.restore();
  }g.restore();
}
fs.writeFileSync(root+'Surfaces/GS40.png',c.toBuffer('image/png'));
