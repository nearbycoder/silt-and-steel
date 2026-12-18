// In-engine press photographs. Run from the root, then pass this JSON
// to a SILT_QA player with -angles and an empty output directory with -still.
const fs=require('node:fs');
const negative=require('../Baku/Negative.json').views;
const views=[];
function still(name,take,changes){
    const {keys,path,alpha,platen,overlay,frames,start,...stage}=negative.find(x=>x.name===take);
    const at=Math.floor(frames*.5)*7;
    if(path.length) {
        stage.from=path.slice(at,at+3);
        stage.aim=path.slice(at+3,at+6);
        stage.fov=path[at+6];
    }
    views.push({...stage,...changes,name});
}
still('intake','Shower',{from:[-2.23,2.976,13.626],aim:[-4.47,3.37,10.29],phase:.716,light:.231,
                         fov:60,progress:.424,mm:52,iris:3.7});
still('iron','Iron',{from:[-8.06,1.59,18.95],aim:[2.93,3.264,13.21],phase:.294,light:.413,
                     fov:46,progress:.424,mm:73,iris:3.2});
still('river','LastLight',{phase:.438,from:[-4.64,.44,-1.354],aim:[-.078,.676,.108],fov:31,mm:45,iris:5.36});
still('bridge','Mile',{from:[13.19,1.37,-4.85],aim:[0,.979,0],light:.081,stroke:-.291,fov:30});
still('shift','Shift',{light:.843,stroke:.56});
still('wash','Alder',{light:.252,phase:.316,from:[2.31,1.12,2.857],aim:[-.323,.51,.681],fov:37});
still('grade','Flakes',{phase:.685});
still('trail','FourWheels',{from:[-2.81,1.527,3.663],aim:[.024,1.037,.046],light:.337,road:-1855});
still('basin','Basin',{light:.155,from:[31,21,35],aim:[-22,5,-36],fov:50});
still('swing','Cab',{phase:.505});
still('receipt','Weigh',{phase:1});
still('staff','Crew',{});
still('mill','Screen',{});
still('night','Bill',{light:.061,phase:.372,from:[9.36,3.59,18.9],aim:[-2.531,2.861,8.743],fov:43,gear:true,claim:4});
still('depot','PartsCounter',{});
still('map','Chart',{});
still('tipping','Tipping',{haulTime:27.13});
still('pour','CleanUp',{phase:.399});
still('practice','Timing',{speed:119});
fs.writeFileSync(process.argv[2],JSON.stringify({views},null,2)+'\n');
