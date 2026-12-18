// The creek, weather, engine beds and instrument feedback are synthesized from scratch.
const fs=require('node:fs');
const {Sound,seed,rnd,noise,tau,ease}=require('./instruments.cjs');
const {sin,exp,cos,PI,min,max}=Math;
seed(1273);
const folder='Game/Assets/Resources/Audio';
fs.mkdirSync(folder,{recursive:true});
function cue(name,length,compose,vol=.73,loop=false) {
  const s=new Sound(length);
  compose(s);
  s.wav(folder+'/'+name+'.wav',vol,loop?.006:.037);
}
cue('current',18,s=>{
  let a=0,b=0,c=0,d=0;
  s.add(0,18,1,0,(t,u)=>{
    a+=(noise()-a)*.47; b+=(a-b)*.052; c+=(noise()-c)*.023; d+=(c-d)*.027;
    return (a-b)*(.32+.06*sin(tau*8*u)+.022*sin(tau*19*u))+(c-.81*d)*(.72+.17*sin(tau*13*u));
  });
  for(let i=0;i<250;i++) {
    const pitch=(260+rnd()**1.7*1480)*tau;
    s.add(rnd()*17.9,.025+rnd()*.057,.01+rnd()*.028,0,(t,u)=>sin(pitch*t*(1+u*.217))*exp(-5*u)*ease(t/.004));
  }
},.78,true);
cue('breeze',19,s=>{
  let a=0,b=0,c=0,d=0,low=0;
  s.add(0,19,1,0,(t,u)=>{
    let r=.12+.025*sin(tau*u*4);
    a+=(noise()-a)*r;b+=(a-b)*.124;c+=(b-c)*.069;d+=(c-d)*.045;low+=(d-low)*.021;
    return (.48*(b-c)+.61*(d-low)+.07*b)*(.78+.14*sin(tau*2*u)+.08*sin(tau*5*u));
  });
},.73,true);
cue('rain',11,s=>{
  s.brush(0,11,.119,0,690,9480,0);
  for(let i=0;i<1850;i++){
    const base=370+rnd()*1240;
    s.add(rnd()*11,.012+rnd()*.033,.021+rnd()**6*.12,0,(t,u)=>(sin(tau*t*base*(1-.13*u))+.93*noise())*ease(u*19)*exp(-6*u));
  }
},.77,true);
function motor(s,len,high=false,rev=false){
  let lp=0,low=0, angle=0;
  s.add(0,len,1,0,(t,u)=>{
    const speed=(high?53:31)*(1+sin(tau*u*3)*.011+sin(tau*u*8)*.002);
    angle+=tau/s.rate*speed*(rev?.31+ease(u*2)*1.03:1);
    lp+=(noise()-lp)*.22;low+=(lp-low)*.17;
    const rattle=sin(angle*2+.8*sin(angle));
    const fire=(.5+.5*rattle)**7;
    let body=sin(angle)*.36+sin(angle*2)*.39+.16*sin(angle*3)+.12*sin(angle*6);
    return (body+fire*(.87*lp+low)+low*.37+(high?.073:0)*sin(angle*8.01))*(rev?ease(u*16)*ease((1-u)*3):1);
  });
}
cue('diesel',6,s=>motor(s,6),.75,true);
cue('motor',5,s=>motor(s,5,true),.73,true);
cue('engine',1.07,s=>{motor(s,1.07,true,true);s.plank(.012,.38,0,206)},.62);
cue('wash',.79,s=>{s.splash(.03,.633,.69);s.plank(.026,.074,0,535);s.brush(.32,.36,.078,0,840,6100)},.56);
cue('scrape',1.25,s=>{
  s.brush(.03,.93,.49,0,143,2650,1.7);
  for(let i=0;i<24;i++)s.plank(.05+.69*rnd(),.04+rnd()*.09,0,100+rnd()*640);
  s.thump(.025,41,.43,.49);
},.60);
cue('load',1.5,s=>{
  s.thump(.046,35,.97,.62);
  s.brush(0,.79,.61,0,156,4030,2.71);
  for(let i=0;i<67;i++){
    let t=rnd()**1.27*.75, k=(1-.69*t);
    s.plank(t,.13*k,0,100+rnd()*390);
    if(i%5===0)s.thump(t,42+12*rnd(),.24*k,.17);
  }
  s.bell(.03,58,.72,.081,0,.4);s.bell(.14,53,.84,.059);
},.73);
cue('chirp',2.16,s=>{
  for(const [at,f,len,dir] of [[.03,1715,.162,1],[.276,1932,.125,-1],[.49,1600,.128,1],[1.31,1730,.133,1],[1.52,2083,.19,-1]]){
    s.add(at,len,.39,0,(t,u)=>{
      const a=tau*t*f*(1+dir*.136*u+.007*sin(u*tau*4));
      return (sin(a)+.14*sin(a*2))*sin(PI*u)**1.4;
    });
  }s.room(.21);
},.49);
cue('grit',.33,s=>{
  s.thump(0,42,.29,.139);s.brush(.01,.193,.54,0,570,4400);
  for(let i=0;i<8;i++)s.plank(rnd()*.09,.024+rnd()*.104,0,130+rnd()*370);
},.54);
cue('ui',.12,s=>{s.plank(.003,.6,0,407);s.thump(.006,56,.53,.091)},.39);
cue('tick',.55,s=>{s.plank(.004,.31,0,557);s.string(.005,74,.39,.47,0,'banjo');s.bell(.09,81,.361,.24)},.55);
cue('gold',1.41,s=>{s.jangle(.011,.22);s.string(.06,74,.74,.34);s.bell(.18,81,.82,.32);s.bell(.327,86,.941,.19);s.room(.18)},.63);
cue('miss',.36,s=>{s.plank(.012,.34,0,191);s.plank(.098,.273,0,147);s.brush(.028,.15,.139)},.48);
cue('start',.42,s=>{s.string(.006,50,.35,.56);s.string(.058,57,.31,.44);s.string(.11,62,.255,.35)},.55);
cue('buy',.95,s=>{s.plank(.007,.39);s.jangle(.075,.14);s.string(.021,59,.5,.42);s.string(.1,62,.5,.43);s.string(.18,69,.716,.39)},.63);
cue('bell',1.42,s=>{s.bell(.01,74,1.195,.42,0,.6);s.bell(.143,69,1.05,.28);s.room(.21)},.52);
cue('weigh',2.73,s=>{
  for(let i=0;i<52;i++) {
    const a=rnd()*1.7+.22;
    s.bell(a,74+rnd()*27,.075+rnd()*.116,.026+rnd()*.067,0,.72);
    s.plank(a,.078,0,621+rnd()*473);
  }
  for(let j=0;j<6;j++)s.string(.37+j*.282,[50,54,57,62,66,69][j],.835,.31,0,'banjo');
  s.bell(1.92,74,.78,.35);s.room(.16);
},.67);
cue('paid',1.82,s=>{
  s.jangle(.046,.11);
  for(let i=0;i<5;i++)s.string(.05+i*.089,[50,57,62,69,74][i],1.19,.29);
  s.thump(.483,38,.37,.9);s.bell(.51,78,1.12,.14);s.room(.21);
},.68);
