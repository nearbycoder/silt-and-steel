// Negative list for the field album. Metres relative to each site's landmark.
// Run the desktop QA player with -angles and -still at a 3:2 aspect ratio.
const exposures=[
 [[4.32,1.79,7.19],[0,1.43,.37],33,.712],
 [[5.64,2.69,8.677],[.36,1.01,1.42],48,.703],
 [[4.376,1.478,4.712],[-.178,1.236,.35],35,.382],
 [[5.186,1.922,5.394],[0,.921,.166],38,.326],
 [[-9.34,2.756,10.67],[0,4.023,.61],44,.271],
 [[6.399,1.564,7.681],[.36,2.638,.216],42,.746],
 [[-4.97,1.835,12.068],[-.251,5.048,.21],56,.384],
 [[-6.143,2.446,6.582],[-.2,1.184,-.168],43,.464],
 [[-6.47,3.691,9.239],[0,3.816,0],49,.179],
 [[6.923,1.276,6.28],[.93,.73,.08],36,.715],
 [[-3.621,1.697,8.41],[.437,1.816,1.014],43,.732],
 [[12.664,4.476,15.535],[1.73,2.483,.104],37,.293],
 [[-11.481,3.287,13.193],[.116,3.522,0],48,.266],
 [[3.516,1.423,10.738],[.414,3.599,0],46,.73],
 [[-6.424,3.756,12.516],[.272,7.628,1.823],41,.243],
 [[7.61,2.411,16.236],[.16,6.891,.04],57,.666]
];
const views=exposures.map(([from,aim,fov,light],claim)=>({
 name:'s'+String(claim).padStart(2,'0'),subject:'historic',scene:'plate',claim,from,aim,fov,light,phase:.284,
 tool:0,plant:0,heading:151,mm:46,iris:5.6
}));
if(process.argv.includes('--bracket')){
 for(let k=0;k<2;k++)exposures.forEach(([from,aim,fov,light],claim)=>{
  let x={...views[claim],name:'s'+views.length};
  if(k===0){x.from=[-from[0],from[1]*1.1,from[2]];x.light=1-light;}
  else{
   x.from=[-from[0]*.72,from[1]+3.873,from[2]*.837];
   x.fov=fov+4;x.light=light<.5?.359:.626;
  }
  views.push(x);
 });
}
require('fs').writeFileSync(process.argv[2],JSON.stringify({views}));
