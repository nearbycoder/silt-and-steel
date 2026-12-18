// Original effects for the field desk and Gannet wash yard. Each sound uses
// an independent seed, so a retake doesn't alter the other recordings.
const fs = require('node:fs');
const {Sound,seed,rnd,noise,ease,tau} = require('./instruments.cjs');
const {sin,exp,min,max,pow} = Math;
const folder = 'Game/Assets/Resources/Audio';
fs.mkdirSync(folder,{recursive:true});
function cut(name,length,peak,play,fade=.024) {
  seed([...name].reduce((v,c)=>Math.imul(v^c.charCodeAt(),16777619),41197));
  const s=new Sound(length);
  play(s);
  s.wav(folder+'/'+name+'.wav',peak,fade);
}
// A cluster of damped modes and a separate, very short attack. Higher
// modes radiate quicker. A pitched click and resonating body remain distinct.
function strike(s,start,f,tail,gain,surface='steel'){
  const metal=surface==='steel';
  const ratios=metal?[1,1.72,2.47,3.34,5.72,8.36]:[1,1.41,1.97,2.84,4.61,6.91];
  for(let i=0;i<6;i++){
    const a=f*ratios[i]*(1+noise()*.006),u=tail/(1+.47*i);
    s.add(start,u,gain*[.78,.41,.25,.147,.085,.044][i],0,(t,k)=>
      sin(tau*a*t+.17*exp(-54*t))*exp(-6.5*k)*ease(t/.00071));
  }
  s.brush(start,.011+.022*rnd(),gain*(metal?.847:1.32),0,497,metal?9300:3150,7.7);
}
// Stiff folded paper springs up along the crease. Follow the soft rush
// with the separate corner impacts as it settles onto the desk.
function leaf(s,at,len,gain,fold){
  let a=0,b=0,c=0,d=0;
  s.add(at,len,gain,0,(t,k)=>{
    const ripple=.7+.142*sin(35*k)+.144*sin(k*21+.42)+.084*sin(155*k);
    const top=.79-.18*k;
    a+=(noise()-a)*top;b+=(a-b)*.37;c+=(b-c)*.19;d+=(c-d)*.11;
    return ((a-b)*.313+(b-c)*.53+(c-d)*.86)*ripple*ease(k*5)*ease((1-k)*2.8);
  });
  for(let i=0;i<(fold?39:21);i++){
    const when=at+(.07+rnd()*.73)*len;
    s.brush(when,.012+rnd()*.023,(.052+rnd()*.124)*gain,0,1200+rnd()*1200,7400,4);
  }
  s.brush(at+len*.72,.064,.37*gain,0,780,5780);
  s.brush(at+len*.843,.044,.23*gain,0,1208,6730);
}
cut('folio',.383,.49,s=>{
  leaf(s,.003,.312,.68,false);strike(s,.263,116,.087,.045,'wood');
  s.brush(.276,.051,.14,0,128,2707);
});
cut('unfold',.607,.51,s=>{
  leaf(s,.002,.316,.658,true);leaf(s,.193,.372,.856,true);
  s.brush(.371,.108,.314,0,279,5413);strike(s,.482,107,.099,.062,'wood');
});
cut('clip',.246,.46,s=>{
  strike(s,.003,618,.087,.25);s.brush(.013,.109,.23,0,650,7240);
  strike(s,.084,377,.153,.41);strike(s,.089,1713,.072,.128);
  s.thump(.083,49,.176,.103);
});
cut('latch',.341,.58,s=>{
  strike(s,.003,177,.164,.341);strike(s,.034,672,.191,.147);
  s.brush(.01,.19,.16,0,314,2649,1.024);
  strike(s,.129,122,.194,.286,'wood');strike(s,.137,432,.147,.321);
  s.thump(.127,39,.316,.193);
});
cut('stamp',.508,.72,s=>{
  s.brush(.007,.115,.116,0,303,3125,1.24);
  s.thump(.096,39,.63,.225);strike(s,.104,248,.178,.528,'wood');
  strike(s,.109,157,.203,.327,'wood');strike(s,.126,623,.118,.119);
  s.brush(.114,.122,.43,0,420,3658);
  strike(s,.243,746,.199,.097);s.brush(.226,.131,.116,0,447,4740);
  s.room(.114);
});
cut('ratchet',.252,.54,s=>{
  for(let i=0;i<4;i++){
    strike(s,.004+.026*i,587+18*noise(),.063,.225);
    strike(s,.013+.026*i,1064+42*noise(),.057,.115);
  }
  strike(s,.11,209,.127,.441);s.brush(.101,.081,.259,0,518,4321);
});
cut('binder',.471,.54,s=>{
  s.brush(.008,.178,.298,0,351,2121,1.38);
  leaf(s,.047,.292,.43,true);
  for(const [t,h] of [[.021,292],[.069,560],[.277,140],[.301,303]]){
    strike(s,t,h,.136,.19,'wood');
  }
  s.thump(.291,42,.216,.147);
});
// A positive displacement pump under load. Gear chatter follows the
// same shaft phase as the pressure ripple. The relief crackle is a one-shot.
cut('pump',5.6,.53,s=>{
  let a=0,b=0,phase=0,body=0;
  s.add(0,5.6,1,0,(t,u)=>{
    phase+=tau*(30+.73*sin(tau*5*u)+.19*sin(tau*13*u))/s.rate;
    a+=(noise()-a)*.17;b+=(a-b)*.038;body+=(b-body)*.016;
    const teeth=phase*9+.39*sin(phase*2)+.19*sin(phase);
    const tone=sin(teeth)+.59*sin(teeth*2)+.34*sin(teeth*3+.09);
    return .09*tone*(.89+.16*sin(phase))+.073*sin(phase*3)+.79*(b-body)+.66*(a-b);
  });
},.017);
cut('relief',.817,.62,s=>{
  let phase=0;
  s.add(.006,.62,.214,0,(t,u)=>{
    phase+=tau*(101+382*exp(-4.1*u))/s.rate;
    return (sin(phase)+.283*sin(phase*3)+.07*sin(phase*4.1))*exp(-5*u)*ease(42*u);
  });
  strike(s,.022,326,.222,.187);s.brush(.068,.488,.332,0,655,6841);
  s.brush(.154,.51,.218,0,136,3145);s.thump(.212,41,.105,.379);
  s.room(.126);
});
cut('screen',6.872,.694,s=>{
  // A belt joint and screen cams repeat mechanically. Cobble impact
  // positions vary over the same revolution.
  let a=0,b=0;
  s.add(0,6.872,.363,0,(t,u)=>{
    a+=(noise()-a)*.238;b+=(a-b)*.159;
    const angle=tau*u*31;
    return (a+.87*b)*(.61+.26*sin(angle)+.17*sin(angle*2))+.23*b;
  });
  for(let j=0;j<31;j++){
    const g=j*6.872/31;
    s.thump(g,39,.13,.166);
    strike(s,g+.011,109,.201,.108);
    strike(s,g+.082,209,.108,.059);
    if(j%8===0)strike(s,g+.097,378,.227,.12);
  }
  for(let i=0;i<342;i++){
    const f=rnd(),x=rnd();
    strike(s,(6.82*rnd()),138+f*487,.09+.18*(1-f),.021+.114*x*x);
  }
},.018);
cut('shingle',2.382,.786,s=>{
  s.brush(.019,1.982,.24,0,148,5196,1.42);
  let a=0,b=0;
  s.add(.001,2.196,.551,0,(t,u)=>{
    a+=(noise()-a)*.081;b+=(a-b)*.031;
    return (a+.8*b)*ease(t*2.7)*ease((1-u)*1.56);
  });
  for(let i=0;i<190;i++){
    const u=rnd(),g=(.193+.75*ease(u*5))*ease((1-u)*1.43);
    const when=u*1.945;
    strike(s,when,73+pow(rnd(),1.7)*687,.084+rnd()*.191,(.063+.128*rnd())*g,'wood');
    s.brush(when,.032+.11*rnd(),.103*g,0,510,5024);
    if(i%7===0)s.thump(when,29+12*rnd(),.13*g,.315);
  }
  s.room(.158);
});
cut('heel',.903,.71,s=>{
  strike(s,.009,114,.638,.719);strike(s,.036,227,.423,.428);
  s.thump(.019,31,.627,.56);strike(s,.146,314,.235,.271);
  s.brush(.054,.214,.192,0,370,3870);s.room(.154);
});
cut('traverse',4.8,.672,s=>{
  let lo=0,hi=0;
  s.add(0,4.8,.54,0,(t,u)=>{
    lo+=(noise()-lo)*.082;hi+=(noise()-hi)*.493;
    return (lo+.245*hi)*(.81+.17*sin(tau*u*13)+.083*sin(tau*u*23));
  });
  for(let i=0;i<176;i++){
    const t=4.8*rnd();
    s.brush(t,.037+.13*rnd(),.25*rnd(),0,328+650*rnd(),3192);
    if(i%5===0)strike(s,t,122+153*rnd(),.123,.203*rnd(),'wood');
  }
},.009);
