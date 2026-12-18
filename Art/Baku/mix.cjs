// Film mix for Anomaly Baku. Offsets below are in picture frames, local to
// the named take. All positioning and processing is performed by ba edit.
// Run after conforming the picture and music with ba edit conform.
const fs = require('node:fs');
const path = require('node:path');
const {views} = require('./Negative.json');
const reel = process.argv[2] || process.env.SILT_REEL || '.work/reel';
const second = 48000;
const sample = frames => Math.round(frames * second / 24);
const time = Object.fromEntries(views.map(v=>[v.name, v.start]));
const audio = path.join(reel,'foley');
fs.mkdirSync(audio,{recursive:true});
const ops = [];
const ids = new Set();
const ambience = new Set(['current','breeze','chirp']);
const envelope = points => points.map(([t,value])=>({at:sample(t),value}));
const hp = hz=>({kind:'highpass',order:2,hz});
const lp = hz=>({kind:'lowpass',order:2,hz});
function put(stem) {
    if(ids.has(stem.id)) throw new Error('Duplicate stem '+stem.id);
    ids.add(stem.id);
    ops.push({op:'stem.set',stem});
}
function cue(take,id,track,offset,db,pan=0,options={}) {
    if(!(take in time)) throw new Error('Unknown take '+take);
    const source='foley/'+track+'.wav';
    fs.copyFileSync('Game/Assets/Resources/Audio/'+track+'.wav',path.join(reel,source));
    const {attack=3,release=32,from=0,len,env,across,doppler,fx} = options;
    const stem = {id,source,role:ambience.has(track)?'ambience':'sfx',
        at:sample(time[take]+offset),source_in:sample(from),
        fade_in_ms:attack,fade_out_ms:release,gain_db:db,pan};
    if(len) stem.samples=sample(len);
    if(env||across) {
        stem.automation={};
        if(env) stem.automation.gain=envelope(env);
        if(across) stem.automation.pan=envelope(across);
    }
    if(doppler) {
        const [apex,speed,closest]=doppler;
        stem.doppler={apex:sample(apex),speed,closest};
    }
    if(fx) stem.fx=fx;
    put(stem);
}
// Leave room for the opening gravel attack and the unaccompanied
// sluice rattle. Hold the last open chord over the drifting title.
put({id:'track',source:'divide.wav',role:'music',at:0,
    fade_in_ms:4,fade_out_ms:315,fx:[hp(29)],
    automation:{gain:envelope([[0,.58],[38,.74],[52,.99],[280,.91],
        [344,.82],[403,.76],[433,.92],[737,.98],[806,.83],
        [900,.69],[965,.74],[1050,.86],[1140,1],[1193,.77],
        [1230,.79],[1276,.97],[1320,1],[1439,1]])}});

cue('Gravity','first-stone','load',0,-3.1,-.14);
cue('Gravity','cobbles','shingle',0,-6.2,-.09,{
    env:[[0,.76],[12,1],[29,1],[44,.45],[55,.1]],release:205,fx:[hp(55)]});
cue('Gravity','baffle','screen',1,-10,.18,{len:48,attack:25,release:240,from:36});
cue('Gravity','crown','relief',21,-11,.28);
cue('Basin','wind-over-timber','breeze',-6,-15.2,-.07,{
    len:297,attack:732,release:725,env:[[0,.8],[48,1],[85,.48],[285,.39]]});
cue('Basin','river','current',3,-19.8,.22,{
    len:310,attack:1250,release:861,from:40,
    env:[[0,.36],[69,.53],[86,1],[183,.72],[251,.87],[297,.6]],
    across:[[0,.35],[100,.13],[149,-.09],[228,-.18],[310,-.3]],fx:[hp(99),lp(11600)]});
cue('Alder','under-bank','chirp',3,-22,.52,{fx:[lp(7900)]});
cue('Alder','rinse','wash',21,-9,-.26);
cue('Flakes','tail-spill','grit',0,-5,.24);
cue('Flakes','sand','scrape',1,-10.4,.09,{fx:[hp(165),lp(5200)]});
cue('Flakes','colour','gold',21,-10.8,.08);
cue('Timing','swirl','scrape',2,-8.3,-.03,{across:[[0,-.17],[8,.16],[16,-.16],[25,.11]]});
cue('Timing','lip','grit',21,-6.6,.18);
cue('Timing','water-line','wash',28,-8.8,.08);
cue('FirstSluice','spade','grit',1,-5.8,-.2);
cue('FirstSluice','heel','heel',9,-7.4,-.17);
cue('FirstSluice','shank','ratchet',24,-9.7,-.035);
cue('FirstSluice','sluice','shingle',30,-11,.12,{len:33,release:280,fx:[lp(7000)]});
cue('FirstSluice','stones','grit',37,-6.1,.18);
cue('Weigh','receipt','folio',-.8,-5,.34);
cue('Weigh','scale','weigh',3,-11.3,-.23);
cue('Weigh','assay-bell','bell',46,-6.9,-.07);
cue('Weigh','settlement','stamp',51,-5,.37);

cue('FourWheels','electric-start','engine',-13,-12.4,-.18);
cue('FourWheels','single','motor',-3,-11,-.19,{
    len:72,attack:108,release:392,fx:[hp(59)],env:[[0,.44],[48,.97],[60,1],[69,.29]]});
cue('FourWheels','tyres','traverse',0,-12,-.09,{len:63,from:19,attack:115,release:200});
cue('Mile','timber-crossing','traverse',-1,-13,.06,{
    len:67,attack:172,release:490,across:[[0,-.3],[56,.19]],doppler:[29,12.27,18.1],fx:[lp(2960)]});
cue('Mile','bridge-deck','diesel',-4,-14.2,.03,{
    len:68,attack:300,release:495,from:24,doppler:[31,12.27,23.3],across:[[0,-.26],[59,.21]]});
cue('Mile','eddy','current',1,-22,.14,{len:70,from:66,attack:602,release:540});
cue('Chart','folds','unfold',-2,-10,-.19);
cue('Chart','pushpin','clip',13,-6.3,-.28);
cue('Crew','staff-book','binder',-4,-6.8,.12);
cue('Crew','pin','clip',12,-5.2,.26);
cue('Shift','yard','breeze',-6,-15,.15,{len:158,from:150,attack:290,release:526});
cue('Shift','idle','diesel',0,-18,-.36,{len:65,from:64,attack:182,release:255,fx:[lp(1500)]});
cue('PartsCounter','drawer','latch',-1,-5.5,-.07);
cue('PartsCounter','catalogue','folio',5,-5.7,.24);
cue('PartsCounter','order','ratchet',48,-6.3,-.31);
cue('Iron','block','diesel',-10,-10.7,.23,{
    len:138,attack:394,release:650,env:[[0,.56],[15,1],[78,.86],[103,.5],[132,.58]],fx:[hp(53)]});
cue('Iron','bank','scrape',23,-7,-.15,{fx:[lp(3800)]});
cue('Iron','edge','shingle',39,-11.1,-.11,{len:42,release:285});
cue('Lift','ram','pump',-8,-10.4,.05,{
    len:83,attack:176,release:455,from:17,env:[[0,.24],[20,.98],[33,1],[42,.41],[70,.36]]});
cue('Lift','boom','relief',5,-7.9,.18);
cue('Cab','slew','motor',1,-15,0,{len:62,attack:104,release:160,from:44,fx:[lp(620)]});
cue('Cab','detent','ratchet',48,-5,.12);
cue('Shower','inlet','screen',-3,-11.1,-.11,{
    len:145,attack:150,release:720,env:[[0,.26],[52,.61],[64,1],[112,.8],[136,.17]],
    across:[[0,-.21],[62,-.08],[113,.17]],fx:[hp(64)]});
cue('Shower','roll','shingle',-3,-7.2,.04,{from:3,attack:100});
cue('Shower','first-strike','load',4,-4.2,-.13);
cue('Shower','last-strike','grit',43,-5.1,.08);
cue('Screen','spray','current',-4,-15.5,.11,{len:49,attack:133,release:415,from:172,fx:[hp(290)]});
cue('Turn','sprocket','latch',4,-8,.29);
cue('Turn','mat','grit',21,-6,-.23);
cue('Tipping','hoist','pump',-6,-11.3,-.26,{len:83,from:48,attack:144,release:408});
cue('Tipping','truck','diesel',-2,-11.8,-.16,{len:140,attack:194,release:733,fx:[hp(54)]});
cue('Tipping','tailgate','relief',14,-9,-.075);
cue('Tipping','rockslide','shingle',17,-7.2,.31,{attack:160,release:470});
cue('Tipping','tailings','load',31,-5.4,.33,{fx:[lp(3500)]});
cue('Shovel','crowd','pump',6,-12,.14,{len:76,from:12,attack:230,release:590});
cue('Shovel','swing','relief',28,-8,.16);
cue('Wide','workings','screen',-1,-15.2,-.06,{len:64,from:69,attack:203,release:530,fx:[lp(2100)]});
cue('Wide','ridge','breeze',-19,-15,.09,{from:18,len:85,attack:293,release:375});
cue('CleanUp','pour','weigh',-2,-8.8,.04);
cue('CleanUp','colour-again','gold',15,-12,-.01);
cue('CleanUp','weight','bell',48,-7.2,0);
cue('LastLight','dusk','current',-7,-20.8,-.12,{from:315,len:111,attack:445,release:1080,fx:[hp(122),lp(6550)]});
cue('LastLight','return','wash',14,-10.9,-.14);
cue('Bill','final-scoop','scrape',14,-11,.17,{fx:[lp(2000)]});
cue('Bill','home','breeze',-3,-20,-.14,{from:231,len:122,attack:547,release:1839});

ops.push({op:'mastering.set',mastering:{loudness_lufs:-16,true_peak_dbtp:-1.6}});
console.log(JSON.stringify(ops));
