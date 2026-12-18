'use strict';
const get = id => document.getElementById(id);
const canvas = get('claim'), basin = get('basin');
const progress = get('meter'), stage = get('phase');
const expand = document.querySelectorAll('.expand');
const fullscreen = async () => {
  try {
    if (document.fullscreenElement) await document.exitFullscreen();
    else await basin.requestFullscreen({navigationUI:'hide'});
  } catch { canvas.focus(); }
};
for (const button of expand) {
  if (!document.fullscreenEnabled) button.hidden=true;
  else button.addEventListener('click',fullscreen);
}
document.addEventListener('fullscreenchange',()=>{
  for(const label of document.querySelectorAll('.expand span')) {
    label.textContent = document.fullscreenElement ? 'Windowed' : 'Fullscreen';
  }
  canvas.focus();
});
document.addEventListener('keydown',e=>{
  if(e.code==='KeyZ'&&!e.ctrlKey&&!e.metaKey&&!e.altKey&&!e.repeat&&document.fullscreenEnabled) fullscreen();
});
canvas.addEventListener('contextmenu',e=>e.preventDefault());
let failed=false;
function problem(info) {
  if(failed)return;
  failed=true;
  console.error(info);
  get('loader').hidden=false;
  stage.textContent='Game could not start';
  get('message').textContent='Check your connection and that your browser supports WebGL 2. You can also get a desktop build from base camp.';
  get('value').hidden=progress.hidden=true;
  get('retry').hidden=false;
}
const config={
  dataUrl:'Build/Web.data.unityweb',
  frameworkUrl:'Build/Web.framework.js.unityweb',
  codeUrl:'Build/Web.wasm.unityweb',
  streamingAssetsUrl:'StreamingAssets',
  fullscreenElementID:'basin',
  companyName:'Nearby',productName:'Silt & Steel',productVersion:'0.9.0',
  autoSyncPersistentDataPath:true,
  devicePixelRatio:Math.min(window.devicePixelRatio||1,1.4),
  showBanner(text,level){if(level==='error')problem(text);else console.warn(text);}
};
const script=document.createElement('script');
script.src='Build/Web.loader.js';
script.onerror=()=>problem('The web player could not be downloaded.');
script.onload=async ()=>{
  try {
    await createUnityInstance(canvas,config,p=>{
      let complete=Math.max(0,Math.min(100,Math.floor(p*100)));
      progress.firstElementChild.style.transform='scaleX('+(complete/100)+')';
      progress.setAttribute('aria-valuenow',String(complete));
      get('value').textContent=complete+'%';
      if(!failed)stage.textContent=complete<85?'Loading Gannet Basin':'Opening the claim';
    });
    if(!failed){
      get('loader').hidden=true;
      canvas.focus({preventScroll:true});
    }
  } catch(e) { problem(e); }
};
document.body.append(script);
