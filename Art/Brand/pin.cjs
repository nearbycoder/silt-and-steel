// Sealed, sun-shaded two-axis dump guide with a separate height strip.
const { Resvg }=require('@resvg/resvg-js');
const fs=require('fs');
const out='Game/Assets/Resources/Print/PinSight.png';
let line='';
for(let i=1;i<=7;i++){
    const n=5+i*8;
    line+='<path d="M'+n+' 12V76M5 '+(n+7)+'H69" stroke="#263b31" stroke-width=".76"/>';
    const l=i===4?5:2;
    line+='<path d="M'+n+' 12v'+l+'M'+n+' 76v-'+l+'M5 '+(n+7)+'h'+l+'M69 '+(n+7)+'h-'+l+'M77 '+(n+7)+'h'+l+'" stroke="#8aab87" stroke-width=".98"/>';
}
const mask=`<svg xmlns="http://www.w3.org/2000/svg" width="368" height="364" viewBox="0 0 92 91">
<defs>
 <linearGradient id="a" x1=".38" y1="0" x2=".6" y2="1"><stop stop-color="#808678"/><stop offset=".05" stop-color="#4f5448"/><stop offset=".32" stop-color="#353a32"/><stop offset=".87" stop-color="#282a25"/><stop offset="1" stop-color="#626457"/></linearGradient>
 <radialGradient id="b"><stop stop-color="#172e24"/><stop offset="1" stop-color="#0a1611"/></radialGradient>
 <linearGradient id="c" x2=".7" y2="1"><stop stop-color="#e6e5bb" stop-opacity=".18"/><stop offset=".62" stop-color="#bdb587" stop-opacity="0"/></linearGradient>
</defs>
<rect x="1" y="2" width="90" height="87" rx="6" fill="#080c0b"/>
<rect x="1.5" y="2.4" width="89" height="84" rx="5" fill="url(#a)" stroke="#535948" stroke-width=".6"/>
<rect x="3.8" y="10.9" width="66.3" height="66.3" rx="3.7" fill="url(#b)" stroke="#0a100c" stroke-width="2"/>
<rect x="75" y="11" width="11" height="66" rx="2.5" fill="#101d16" stroke="#0a100c" stroke-width="2"/>
<rect x="76" y="37.6" width="9" height="12.8" fill="#477859"/>
${line}
<rect x="30" y="37" width="14" height="14" rx="1" fill="#67c38d" fill-opacity=".38" stroke="#8dcc9e" stroke-width="1"/>
<path d="M37 17V32M37 56V71M9 44H25M49 44H65" stroke="#86c797" stroke-width="1.45"/>
<path d="M13 31V20H24 M50 20H61V31 M61 57V68H50 M24 68H13V57" fill="none" stroke="#78a583" stroke-width="1.2"/>
<path d="M76 44H85 M78 17H83 M80.5 14.5V19.5 M78 71H83" stroke="#beccab" stroke-width="1.1"/>
<path d="M5 14Q5 12 8 12H64L6 68Z" fill="url(#c)"/>
<path d="M11 6h49 M75 6h10 M8 82h31" stroke="#a2a594" stroke-width=".9"/>
<path d="M45 82h6m2 0h9m3 0h6m2 0h11" stroke="#d7bf74" stroke-width="1.4"/>
</svg>`;
fs.writeFileSync(out,new Resvg(mask).render().asPng());
