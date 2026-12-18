// Package licensed in-game artwork and photographs for GitHub Pages.
// No renderer or external assets are required once the game stills are taken.
import {execFileSync} from 'node:child_process';
import fs from 'node:fs';
import path from 'node:path';

const dir = process.argv[2];
const out = 'docs/media';
const resources = 'Game/Assets/Resources';
fs.mkdirSync(out+'/fleet',{recursive:true});

function webp(file,base,q=89,width=0) {
  const size=width?['-resize',String(width),'0']:[];
  execFileSync('cwebp',['-quiet','-mt','-sharp_yuv','-m','5','-q',String(q),...size,file,'-o',out+'/'+base+'.webp']);
}
if(dir){
  for(const key of ['intake','iron','river','bridge','trail','wash','grade','basin','shift','staff','swing','receipt','depot','pour','tipping','map','practice','mill']){
    const file=path.join(dir,key+'.png');
    const wide=['intake','river','iron'].includes(key);
    webp(file,key,wide?89:85,wide?0:1536);
    if(wide)webp(file,key+'-small',83,1280);
  }
}

const source = fs.readFileSync('Game/Assets/Scripts/Simulation/Basin.cs','utf-8');
const groups = {};
for(const [group,qty] of [['Diggers',17],['Plants',17],['Rides',6]]){
  const block = source.split('Item[] '+group+' = {')[1].split('};')[0];
  const all = [...block.matchAll(/new Item\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*([\d.]+),\s*([\d.]+)(?:,\s*(\d+))?\)/g)];
  if(all.length!==qty)throw new Error('Check the '+group+' listings');
  groups[group]=all.map(([,name,description,model,price,rate,unlock],i)=>{
    const ref=String(i).padStart(2,'0');
    const plate=group==='Diggers'?(['Pan','Spade','Boost'][i]||'Dig'+ref):
      group==='Plants'&&i>=2?'Wash'+ref:group==='Rides'&&!i?'Boots':model;
    webp(resources+'/Catalog/'+plate+'.png','fleet/'+plate,91);
    return {name,description,plate,price:Number(price),rate:Number(rate),unlock:Number(unlock||0)};
  });
}
fs.writeFileSync('docs/fleet.js','// Generated from the game by Tools/Web/presskit.mjs\nwindow.siltFleet = '+JSON.stringify(groups,null,2)+';\n');
for(const key of ['Blueprint','Seal','Rivet','Spring','PhotoCorner','Tape','Compass','Pinked','Shadow','Thumbtack','Clip','Graph','Tag']){
  webp(resources+'/Print/'+key+'.png',key);
}
for(const key of ['pan','plant','truck','drill','map','weigh','crew','spanner','camp','shovel','flagpole','hand','axes','gear','book']){
  fs.copyFileSync(resources+'/Signs/'+key+'.png',out+'/'+key+'.png');
}
console.log('Packed',Object.values(groups).flat().length,'items.');
