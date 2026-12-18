// Plate list for the operator's guide on the website. These are stills of the
// Unity simulation. A stroke is a 60 Hz sample of the Baku-driven controls.
const fs=require('node:fs');
const {execFileSync}=require('node:child_process');
const path=require('node:path');

const [operation,directory]=process.argv.slice(2);
if(!['plan','pack'].includes(operation)||!directory)throw Error('Pass plan shots.json or pack <Unity still directory>.');
const views=[];
function pan(name,speed,from,aim,fov){
    views.push({name,subject:'bowl',scene:'concentrate',phase:.034,progress:.39,heading:-48,
        light:.331,mm:39,iris:4.7,speed,from,aim,fov});
}
pan('loosen',53,[.21,.498,.398],[.038,.017,.01],38);
pan('rinse',127,[.31,.279,.22],[.004,.02,.014],51);
pan('seal',178,[.006,.44,-.332],[.01,.017,.002],48);

function pose(name,stroke,from,aim,fov){
    const loader=name.startsWith('loader');
    views.push({name,subject:'dig',scene:'valves',phase:0,progress:.43,claim:loader?4:0,
        tool:loader?6:7,plant:loader?5:6,light:loader ? .35 : .274,from,aim,fov,stroke});
}
pose('crawler-curl',24,[-5.52,3.34,8.56],[.08,1.36,3.43],38);
pose('crawler-lift',93,[-7.97,4.3,8.41],[.176,3.037,3.18],47);
pose('crawler-align',199,[1.63,7,11.9],[-3.5,3.29,1.35],40);
pose('crawler-tip',256,[-2.64,4.47,7.18],[-5.99,3.64,.61],35);
pose('crawler-return',0,[4.03,4.195,10.62],[-.74,2.02,3.24],47);
pose('loader-curl',24,[-5.52,3.34,8.56],[.08,1.36,3.43],38);
pose('loader-lift',97,[-6.94,4.8,8.17],[.14,3.09,3.26],49);
pose('loader-align',230,[1.63,7,11.9],[-3.5,3.29,1.35],40);
pose('loader-tip',282,[-7.74,4.56,5.28],[-5.68,3.68,.934],45);
pose('loader-return',0,[-8.62,1.64,7.7],[.28,2.57,2.03],44);
if(operation==='plan'){
    fs.writeFileSync(directory,JSON.stringify({views},null,2)+'\n');
}else{
    const out='docs/media/controls';
    fs.mkdirSync(out,{recursive:true});
    for(const {name} of views){
        const file=path.join(directory,name+'.png');
        const bytes=fs.readFileSync(file);
        if(bytes.readUInt32BE(16)!==1280||bytes.readUInt32BE(20)!==720)throw Error('Render at 1280 by 720. Check '+name);
        execFileSync('cwebp',['-quiet','-mt','-sharp_yuv','-m','5','-q','86',file,'-o',out+'/'+name+'.webp']);
    }
    fs.copyFileSync('Game/Assets/Resources/Print/Gimbal.png',out+'/gimbal.png');
    console.log(views.length,'operator photographs packed.');
}
