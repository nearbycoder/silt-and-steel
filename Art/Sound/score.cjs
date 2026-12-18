// Silt & Steel. Original cues "First light", "Scree", "At the willows", and "On the divide".
// Run with Node from the repository root. The film cue is a source instrument track for the Baku timeline.
const {Sound,seed,rnd,noise,tau,ease}=require('./instruments.cjs');
const fs=require('node:fs');
const folder='Game/Assets/Resources/Audio';
const reel=process.env.SILT_REEL||'.work/reel';
fs.mkdirSync(folder,{recursive:true});
const chords={
 D:[38,45,50,57,62,66], G:[31,43,50,55,59,67], A:[33,40,45,52,61,64],
 Bm:[35,42,47,54,62,66], Em:[28,40,47,55,59,64], Fm:[30,42,49,54,57,64],
 Dm:[38,45,50,57,62,65], C:[36,43,48,55,60,64], F:[29,41,48,57,60,65],
 Bb:[34,41,46,53,62,65], Am:[33,40,45,52,60,64], As:[33,40,45,52,62,64]
};
const themes=[
 { name:'firstLight',tempo:89,
   changes:'D G D As Bm G D A D D G D Em Bm G A Bm G D As Em D G D',
   tune:[
   '69 - - 66 64 - 62 -','67 - 69 71 - 69 67 -','66 - - 62 66 - 69 -','64 - - - 62 - 61 -',
   '62 - - 66 69 - 71 -','74 - 71 69 67 - 62 -','66 - 64 - 62 - 57 -','61 - - - 64 - 69 -',
   '74 - - - 69 - 66 -','62 64 66 - - 69 71 69','67 - - - 71 - 74 -','69 - 66 62 - - 61 62',
   '64 - - - 67 - 71 -','74 - - 73 71 - - -','67 - - 69 71 69 67 -','64 - 62 61 - 57 - -',
   '62 - 66 - 69 - 71 -','67 - - - 69 - 71 74','78 - 76 - 74 - 69 -','64 - - - - - 62 -',
   '59 - - 62 64 - 67 -','66 - 62 57 - - 62 -','59 - - - 67 - 64 -','62 - - - - - - -'] },
 { name:'scree',tempo:81,
   changes:'Dm C Bb F Dm Am C G Dm Dm Bb C Am F C Dm Bb F C G Dm Am C Dm',
   tune:[
   '57 - - 60 62 - - -','64 - - - 60 - 55 -','58 - - - 62 - 65 -','69 - - 67 65 - - -',
   '62 - 60 57 - - 65 -','64 - - - 60 - 57 -','55 - - 60 64 - - -','67 - - - - - 65 64',
   '62 - 65 - 69 - - 72','74 - - - 69 - 65 -','70 - - - 65 - 62 -','67 - 65 64 - 60 - -',
   '57 - - - 60 - 64 -','65 - - 69 72 - - -','67 - - 64 60 - 57 60','62 - - - - - - -',
   '58 - 62 - 65 - - -','69 - - 67 65 - - -','64 - - - 60 - 67 -','71 - - - - 69 67 -',
   '65 - 62 57 - - - -','64 - - - 60 - 57 -','55 - 57 60 - - 64 -','62 - - - - - - -']},
 { name:'willows',tempo:76,
   changes:'G D Em G C D Em D G Bm C G Em Bm C D G Em C G Bm C D G',
   tune:[
   '67 - - - 71 - 74 -','69 - - - 66 - 62 -','64 - 67 - 71 - - 74','79 - - - - - 78 -',
   '76 - - 74 72 - - -','69 - - - 66 - 69 -','71 - 74 76 - - 74 -','69 - - - - - - -',
   '67 - - 69 71 - 74 -','78 - 74 - 71 - - -','72 - - - 67 - 64 -','62 - - - 59 - 55 -',
   '59 - 62 64 - - 67 -','66 - - - 62 - 59 -','60 - - 64 67 - - -','69 - 67 66 - 69 - -',
   '71 - - 69 67 - - -','64 - 67 - 71 - - -','72 - 76 - 79 - - -','74 - - - - - 71 -',
   '66 - 62 - 59 - - -','60 - - 64 67 - - -','69 - - 67 66 - 62 -','67 - - - - - - -']}
];
const strum = (song,time,ch,level,len=1.1,up=false) => {
  for(let j=1;j<6;j++)
    song.string(time+(j-1)*.013+noise()*.003,ch[up?6-j:j],len,level*(.91+noise()*.12),-.35,'guitar');
};
function fieldScore(theme,k) {
  seed(52171+43*k);
  const beat=60/theme.tempo;
  const song=new Sound(beat*96+3.6,32000);
  theme.changes.split(' ').forEach((symbol,i)=>{
    const ch=chords[symbol], t=i*beat*4+.15, last=i===23;
    const shape=(k===0? [1,3,4,2,5,4,2,3] : k===1?[1,2,3,4,1,3,4,5]:[1,4,3,5,2,4,3,5]);
    song.string(t,ch[0],last?3.8:beat*2.3,.337,0,'bass');
    if(!last&&i%4!==3)song.string(t+beat*2,ch[0]+7,beat*1.54,.241,0,'bass');
    const line=theme.tune[i].split(' ');
    line.forEach((value,j)=>{
      if(value!=='-'){
        const start=t+beat*j*.5+.023;
        let length=1;
        while(line[j+length]==='-')length++;
        song.string(start,Number(value),beat*(length*.5+.5),.25+noise()*.023,.27,k===1?'guitar':k===2?'harp':'banjo');
        if(i>=8&&i<16&&length>=2)song.bow(start+.026,Number(value)-12,beat*(length*.5+.27),.098,.2,true);
        if(j===0&&i%4===0)song.bell(start,Number(value)+12,1.73,.032,.35);
      }
    });
    if(last){strum(song,t,ch,.126,4.2);return}
    for(let j=0;j<8;j++) {
      if((i%4===3&&j>4)||(i<4&&j%2===1&&k!==0))continue;
      let step=j*.5+(j%2===1?.049:0);
      song.string(t+beat*step+.007+noise()*.012,ch[shape[j]],beat*(1.29+rnd()*.45),.112+noise()*.009,-.27,'guitar');
    }
    if(i>2&&i<22){
      song.bow(t-.089,ch[1],4.33*beat,.071,-.4);
      song.bow(t-.074,ch[4],4.49*beat,.046,.42);
    }
    if(i>=6&&i<21&&k!==2){
      for(let j=0;j<4;j++){
        if(j%2===0)song.thump(t+beat*j,34,.125,.29);
        else{song.brush(t+beat*j,.185,.101);song.plank(t+beat*j,.036,-.3,381);}
        song.brush(t+beat*(j+.537),.125,.034,.35,2400,9000);
      }
    }
    if(i>=12&&i<19)strum(song,t+beat*1.034,ch,.047,.64,i%2>0);
  });
  song.room(.28).wav(folder+'/'+theme.name+'.wav',.80,1.95);
}
// 96 BPM. One measure covers 60 frames at 24 fps. Instrumentation grows with the size of the site.
function divide() {
  seed(88217);
  const bar=2.5, beat=bar/4;
  const music=new Sound(60,48000,true);
  const progression='Dm Dm C G Dm F C G Dm C Bb G Dm Am C G Bb C Dm F C G Dm Dm'.split(' ');
  const hook=[
    '62 - 65 67 69 - 72 69','67 - 64 - 60 62 64 -','65 - - 69 70 69 65 -','67 - - - 62 - 60 -',
    '62 - 65 69 74 - - 72','69 - 65 - 60 - 64 -','67 69 72 - 76 - 72 -','71 - 67 - 62 - 60 -'
  ];
  progression.forEach((name,i)=>{
    const start=i*bar+.006, ch=chords[name], end=i>=22;
    if(i===23)return;
    let phrase=hook[i%8];
    if(i===1)phrase='- - 57 - 60 - - 62';
    if(i===2)phrase='64 - - - 60 - 55 -';
    if(i===3)phrase='59 - - - - - 60 -';
    if(i===16)phrase='70 - 69 65 62 - - 65';
    if(i===17)phrase='67 - 69 - 72 74 76 -';
    if(i===18)phrase='74 - - 72 69 - 67 -';
    if(i===19)phrase='65 - 69 - 72 - 69 -';
    if(i===20)phrase='67 - - - 64 - 60 -';
    if(i===21)phrase='62 - - - - - - -';
    if(end)phrase='62 - - - - - - -';
    music.bow(start,ch[0],end?4.56:3.02,.122,0);
    music.bow(start,ch[2],end?4.12:3.07,.11,-.4);
    if(i>=4)music.bow(start,ch[4],end?4:2.96,.075,.5);
    music.string(start,ch[0],end?4.68:2.43,.46,0,'bass');
    strum(music,start,ch,(i<4?.069:.145),end?4.78:1.4);
    if(i!==0)phrase.split(' ').forEach((pitch,j)=>{
      if(pitch==='-')return;
      let t=start+.023+beat*j*.5;
      const n=Number(pitch);
      music.string(t,n,end?3.22:1.21,.263,.2,'banjo');
      music.string(t+.008,n-12,end?3.12:1.19,.177,-.12,'guitar');
      if(i>=12&&i<21)music.bow(t,n,j%2===0?.79:.408,.139,.11,true);
      if(i>=16&&j%4===0)music.bell(t,n+12,1.03,.047,-.51);
    });
    if(i>=2&&i<21){
      for(let j=0;j<8;j++){
        const t=start+beat*(j*.5+(j%2===1?.029:0));
        music.string(t+noise()*.01,ch[[1,3,4,3,5,2,4,3][j]],.77,.119,-.52,'guitar');
        if(i>=4){
          music.brush(t,.129,j%2?.083:.052,.45,3200,10000);
          if(j%2===1)music.plank(t,.045,.4,480);
        }
        if(i>=8&&(j===3||j===7))strum(music,t,ch,.086,.33,true);
      }
      if(i>=4){
        for(const n of [0,2])music.thump(start+beat*n,33,n===0?.57:.49,.56);
        for(const n of [1,3]){
          music.brush(start+beat*n,.267,.36,-.1,550,8050);
          music.thump(start+beat*n,52,.225,.217);
          music.plank(start+beat*n+.009,.125,.19,397);
        }
        if(i>=8){
          music.string(start+beat*2,ch[0]+7,1.1,.39,.07,'bass');
          music.thump(start+beat*1.51,35,.32,.4);
          music.thump(start+beat*3.54,34,.26,.3);
        }
        if(i>=12){
          music.string(start+beat*1.5,ch[0],.39,.33,.07,'bass');
          music.string(start+beat*3.53,ch[0]+5,.29,.24,.07,'bass');
        }
      }
    }
    if([0,4,8,12,16,20,22].includes(i)){
      music.thump(start,29,end?.94:.68,1.211);
      music.brush(start,2.01,.142,.21,4700,11450,4.44);
      if(i>0&&i!==22)for(let j=0;j<5;j++)music.thump(start-(5-j)*beat*.25,52-3*j,.20+j*.034,.33,j*.145-.28);
    }
  });
  music.room(.215).wav(reel+'/divide.wav',.86,1.45);
}
// "Returning" follows the four Baku takes. Each new subject starts on
// the downbeat. Let the last open D ring over the stamped certificate.
function returning(){
  seed(76191);
  const cue=new Sound(29.1,32000,true);
  const bars=[0,2.625,5.25,7.625,10,12.417,14.833,17.25,20.375,23.5,29.1];
  const symbols=['D','G','Bm','A','G','D','Em','G','A','D'];
  const tune=[
   '62 - 66 - 69 - - -','67 - - 71 69 - 67 -','66 - 62 - - - 59 -',
   '61 62 64 - - - 69 -','71 - 74 - 76 - 74 -','69 - - 71 66 - 62 -',
   '64 - 67 - 71 - - 69','67 - - - 62 - 59 -','61 - 64 - 69 - 67 64','62 - - - - - - -'
  ];
  symbols.forEach((symbol,i)=>{
    const t=bars[i],duration=bars[i+1]-t,beat=duration/4,ch=chords[symbol],end=i===9;
    cue.bow(t,ch[1],duration+.23,.096,-.17);
    if(i>=2)cue.bow(t,ch[4],duration+.22,.067,.34);
    cue.string(t,ch[0],duration,.47,0,'bass');
    if(i>2)strum(cue,t,ch,.084,end?4.7:1.5);
    const phrase=tune[i].split(' ');
    for(let j=0;j<8;j++){
      let at=t+beat*j/2;
      if(!end&&!(i<2&&j%2===1))
        cue.string(at+.013+noise()*.009,ch[[2,3,4,3,5,3,2,4][j]],beat*1.73,.113,-.37,'guitar');
      if(phrase[j]==='-')continue;
      const n=Number(phrase[j]);
      let steps=1;while(phrase[j+steps]==='-')steps++;
      let len=(steps+.44)*beat/2;
      cue.string(at+.023,n,len+.064,.261,.231,i<2?'banjo':'harp');
      cue.string(at+.036,n-12,len+.11,.158,-.218,'guitar');
      if(i>=4&&i<9)cue.bow(at+.026,n,len,.085,.122,true);
    }
    if([0,2,4,7,9].includes(i)){
      cue.bell(t+.062,ch[4]+12,2.5,.044,.47);
      cue.thump(t+.024,33,.182,.417);
    }
    if(i>=4&&i<7)for(const j of [1,3]){
      cue.brush(t+j*beat,.182,.121,-.268,1010,8310);
      cue.plank(t+j*beat,.034,.276,381);
    }
  });
  cue.room(.34).wav(folder+'/returning.wav',.82,2.567);
}
if(!process.argv.includes('--film-only')){
  if(!process.argv.includes('--coda'))themes.forEach(fieldScore);
  returning();
}
if(process.argv.includes('--film')||process.argv.includes('--film-only')){
  fs.mkdirSync(reel,{recursive:true});divide();
}
