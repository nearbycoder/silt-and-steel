// Instruments for Gannet Basin. No sample library is required.
const fs = require('node:fs');
const { sin, cos, max, min, exp, floor, round, tanh, PI } = Math;
const tau = PI*2, hz = pitch => 440*2**((pitch-69)/12);
let state=751;
function seed(n){state=n>>>0;}
function rnd(){state=(Math.imul(state,1664525)+1013904223)>>>0;return state/4294967296;}
const noise=()=>2*rnd()-1;
const clamp=x=>min(1,max(0,x));
const ease=x=>clamp(x)**2*(3-2*clamp(x));

class Sound {
  constructor(length, rate=32000, stereo=false) {
    this.rate=rate;
    this.length=length;
    this.L=new Float32Array(round(rate*length));
    this.R=stereo?new Float32Array(this.L.length):null;
  }
  add(at,len,level,pan,wave) {
    const sr=this.rate, i0=round(at*sr), n=round(len*sr);
    const lv=this.R?level*Math.sqrt(1-pan):level, rv=level*Math.sqrt(1+pan);
    for(let j=0;j<n && j+i0<this.L.length;j++) {
      const value=wave(j/sr,j/n,j);
      if(j+i0<0)continue;
      this.L[j+i0]+=lv*value;
      if(this.R)this.R[j+i0]+=rv*value;
    }
  }
  // A fractionally tuned loop with frequency-dependent damping. Pick near the bridge for a brighter attack.
  string(at,note,len,level,pan=0,kind='guitar'){
    const bass=kind==='bass', bright=kind==='banjo', dulcet=kind==='harp';
    const sr=this.rate;
    const freq=hz(note)*(1+noise()*.00085), period=sr/freq;
    const damping=bass?.495:bright?.14:dulcet?.36:.26;
    const delay=period-damping, size=floor(delay), frac=delay-size, ring=new Float32Array(size+1);
    const position=bright?.124:bass?.293:dulcet?.4:.224;
    const loss=exp(-1.9/(freq*(bright?1.1:bass?1.8:2.39)));
    let prev=0, mean=0, pointer=0, hp=0, top=0;
    for(let i=0;i<=size;i++){
      // Rounded triangle with a noisy edge.
      const f=i/(size+1);
      const triangle=f<position ? f/position : (1-f)/(1-position);
      ring[i]=2*triangle-1+noise()*(bright?.45:bass?.06:.189);
      mean+=ring[i]/(size+1);
    }
    for(let i=0;i<=size;i++)ring[i]-=mean;
    let z=0,z2=0;
    this.add(at,len,level,pan,(t,u)=>{
      const next=(pointer+1)%(size+1);
      const v=ring[pointer]*frac+ring[next]*(1-frac);
      ring[pointer]=(v*(1-damping)+prev*damping)*loss;
      prev=v;pointer=next;
      hp+=.008*(v-hp);
      z+=(v-z)*(bass?.09:bright?.57:.34);z2+=(z-z2)*.23;
      top+=(z-top)*.044;
      const transient=exp(-t*(bright?31:54))*(.075*noise()+.15*sin(tau*161*t));
      const body=bass?.94*z2+.3*sin(t*tau*freq)*exp(-2*t):.42*z2+.68*z-.18*top;
      return (body-.27*hp+transient)*ease(t/(bass?.008:.002))*ease((len-t)/min(.13,len*.28));
    });
  }
  // Two slightly detuned string voices with a slow bow or bellows envelope.
  bow(at,note,len,level,pan=0,lead=false){
    const detuning=1+noise()*.0014, f=hz(note)*tau*detuning;
    const phase=rnd()*tau;
    this.add(at,len,level,pan,(t,u)=>{
      const drift=sin(tau*t*(lead?5.14:4.3)+phase)*ease(t/.4);
      const a=f*t+.13*drift-.36*exp(-13*t);
      const v=sin(a)+.30*sin(a*2)+.168*sin(a*3)+.108*sin(a*5);
      const b=a*1.0032+.12*sin(15*t);
      return (.55*v+.45*sin(b)+.13*sin(b*2)+.01*noise())*ease(t/(lead?.14:.49))*ease((len-t)/(lead?.19:.65))*(.86+.12*sin(6*t+phase));
    });
  }
  bell(at,note,len,level,pan=0,hard=0){
    const f=hz(note)*tau;
    this.add(at,len,level,pan,(t,u)=>{
      const a=f*t;
      return (sin(a)+.35*sin(a*2.012)*exp(-6*t)+.27*sin(a*3.07)*exp(-9*t)+hard*.18*sin(a*4.87)*exp(-19*t))*exp(-5*u)*ease(t/.0025)*ease((len-t)/.018);
    });
  }
  thump(at,note,level,tail=.49,pan=0){
    const f=hz(note)*tau;
    this.add(at,tail,level,pan,(t,u)=> {
      const a=f*t+8.8*(1-exp(-37*t)) + 1.13*(1-exp(-183*t));
      return (sin(a)+.28*sin(1.49*a)*exp(-28*t)+.21*noise()*exp(-120*t))*exp(-5*u)*ease(t/.0015)*ease((tail-t)/.023);
    });
  }
  brush(at,len,level,pan=0,lo=600,hi=7000,decay=5) {
    let z=0,b=0;
    const h=1-exp(-tau*hi/this.rate), l=1-exp(-tau*lo/this.rate);
    this.add(at,len,level,pan,(t,u)=>{
      z+=(noise()-z)*h;b+=(z-b)*l;
      return (z-b)*exp(-decay*u)*ease(t/.001)*ease((len-t)/.015);
    });
  }
  plank(at,level,pan=0,tone=645){
    const m=tau*tone;
    this.add(at,.107,level,pan,(t,u)=>{
      let a=m*t;
      return (sin(a)+.48*sin(a*1.59)+.235*sin(a*.52)+.3*noise())*exp(-8*u)*ease(t/.0007);
    });
  }
  jangle(at,level,pan=0){
    for(let j=0;j<4;j++)this.bell(at+j*(.03+rnd()*.015),89+[0,7,4,12][j]+noise()*.34,.19+rnd()*.24,level*(.4+rnd()*.43),pan,.96);
  }
  splash(at,duration,level,pan=0){
    for(let i=0;i<21;i++) {
      const start=at+duration*rnd()*.73, f=(420+1700*rnd())*tau;
      this.add(start,.043+rnd()*.093,level*(.028+rnd()*.076),pan+noise()*.12,(t,u)=>sin(f*t*(1+u*.26))*exp(-6*u)*ease(t/.002));
    }
    let l=0,r=0;
    this.add(at,duration,level,pan,(t,u)=>{
      l+=.23*(noise()-l); r+=.035*(l-r);
      return (l-.6*r)*ease(u*8)*ease(1-u)*(.6+.4*sin(14*u));
    });
  }
  // The little room response is part of the instrument, before the film edit.
  room(wet=.2) {
    const sr=this.rate;
    for(const [c,channel] of [this.L,this.R].entries()) {
      if(!channel)continue;
      const dry=channel.slice();
      for(const [j,seconds] of [.0331,.087,.1325,.206,.307,.412].entries()){
        const n=round(sr*seconds*(1+c*.059)),g=wet*(1-j*.1);
        let v=0;
        for(let t=n;t<dry.length;t++){
          v+=.19*(dry[t-n]-v);
          channel[t]+=v*g*(j%2===0?.86:-.57);
        }
      }
    }return this;
  }
  wav(path,peak=.82,fade=.012) {
    const n=this.L.length,channels=this.R?2:1, size=2*channels*n, sr=this.rate;
    const b=Buffer.alloc(44+size);
    b.write('RIFF',0);b.writeUInt32LE(36+size,4);b.write('WAVEfmt ',8);
    b.writeUInt32LE(16,16);b.writeUInt16LE(1,20);b.writeUInt16LE(channels,22);
    b.writeUInt32LE(sr,24);b.writeUInt32LE(2*channels*sr,28);
    b.writeUInt16LE(2*channels,32);b.writeUInt16LE(16,34);b.write('data',36);b.writeUInt32LE(size,40);
    let mx=1e-7;
    for(let i=0;i<n;i++)mx=max(mx,Math.abs(this.L[i]),this.R?Math.abs(this.R[i]):0);
    for(let i=0;i<n;i++){
      const env=ease(i/(.003*sr))*ease((n-i)/(fade*sr));
      const gain=env*peak*32766/tanh(1.22);
      b.writeInt16LE(round(tanh(1.22*this.L[i]/mx)*gain),44+i*channels*2);
      if(this.R)b.writeInt16LE(round(tanh(1.22*this.R[i]/mx)*gain),46+i*channels*2);
    }
    fs.writeFileSync(path,b);
    console.log(path,n/sr,'s');
  }
}
module.exports={Sound,seed,rnd,noise,ease,tau,hz};
