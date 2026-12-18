// Two-colour panning instructions in the style of the workshop engravings.
const fs=require('fs'), {Resvg}=require('@resvg/resvg-js');
const out='Game/Assets/Resources/Parts/';
const pan='<path d="M-54 -4C-54 -22 54 -22 54 -4L37 19C30 30 -29 30 -37 19ZM-54 -4C-54 14 54 14 54 -4M-50 -3C-49 -17 49 -17 50 -3S-49 12 -50 -3Z"/><path stroke-width="1.1" d="M-29 11l8 12m-14 -14 10 13m-12 -10 6 8m9 -8 6 11m-21 -24 6 3m-1 -6 6 3m-1 -6 6 3m-1 -5 6 3M24 -7l-5 4m10 -3 -5 5m11 -4 -5 5m10 -3 -5 4M-12 1q15 -9 31 0m-20 1 3 -1m5 -2 1 3m6 -2 2 1M30 14l5 -4m-7 9 7 -6"/></g>';
const bowl=(x,y,a)=>'<g transform="translate('+x+' '+y+') rotate('+a+')">'+pan;
const red=p=>'<path stroke="#a34727" stroke-width="3.3" d="'+p+'"/>';
const draws=[
 bowl(110,47,0)+red("M42 42H8m13 -10L8 42l13 10M178 42h34m-13 -10 13 10 -13 10M55 18Q105 3 162 18m-98 -11 -9 11 14 5m84 -16 9 11 -14 5")+'<path d="M62 69l23 8m-40 -15 14 5m96 2 -22 8m40 -15 -14 5"/>',
 bowl(86,36,21)+red("M32 54Q78 87 131 72m-15 -5 15 5 -10 9M158 11q21 14 15 40m-7 -13 7 13 12 -10")+'<path d="M134 49q15 3 24 25m-25 -20q13 8 15 19m-10 -21q17 7 21 12m-25 -5 3 4m16 15q9 -3 18 -1t15 0m-7 -4h18m-56 5h8"/>',
 bowl(58,39,-3)+'<path d="M163 18h33v8h-33zm4 8v5l-9 8v30l4 4h34l4 -4V39l-9 -8v-5Zm-4 16h32v20h-32zm5 20v4m8 -4v6m8 -6v5m7 -5v4m-9 -22 5 5 -5 5 -5 -5Z"/>'+red("M118 42h30m-10 -10 10 10 -10 10")
];
for(let i=0;i<draws.length;i++){
  const svg='<svg xmlns="http://www.w3.org/2000/svg" width="440" height="176" viewBox="0 0 220 88" stroke="#344a40" fill="none" stroke-width="2.1" stroke-linecap="round" stroke-linejoin="round">'+draws[i]+'</svg>';
  fs.writeFileSync(out+'Wash'+i+'.png',new Resvg(svg).render().asPng());
}
const fsDial='Game/Assets/Resources/Print/';
const dial=(name,parts)=>fs.writeFileSync(fsDial+name+'.png',new Resvg('<svg xmlns="http://www.w3.org/2000/svg" width="320" height="320" viewBox="0 0 120 120">'+parts+'</svg>').render().asPng());
const ticks=[];
for(let j=0;j<=52;j++){
 const angle=-128+j*256/52,mark=-12+39*j/52,ink=mark>22.7?'#ed8254':mark>=14?'#abd699':'#eee4c9';
 ticks.push('<path d="M60 14V'+(j%4===0?24:18.3)+'" transform="rotate('+angle+' 60 60)" stroke="'+ink+'" stroke-width="'+(j%4===0?2:1.1)+'"/>')
}
dial('TiltDial','<defs><linearGradient id="c" x2=".18" y2="1"><stop stop-color="#d2c3a5"/><stop offset=".3" stop-color="#6d7266"/><stop offset=".63" stop-color="#2f342e"/><stop offset="1" stop-color="#a3997f"/></linearGradient><radialGradient id="s"><stop stop-color="#2c3530"/><stop offset="1" stop-color="#0e1312"/></radialGradient></defs>'+
'<circle cx="60" cy="60" r="59" fill="#0d100f"/><circle cx="60" cy="60" r="56" fill="url(#s)" stroke="url(#c)" stroke-width="4"/><circle cx="60" cy="60" r="51" fill="none" stroke="#8e8863" stroke-width=".7"/>'+
'<g stroke-width="3.9" fill="none"><path d="M67 11.5A49 49 0 0 1 92 22.8" stroke="#d09540"/><path d="M92 22.8A49 49 0 0 1 108.6 66" stroke="#a9c891"/><path d="M108.6 66A49 49 0 0 1 98.6 90.2" stroke="#cc552e"/></g>'+ticks.join('')+
'<path d="M18 32Q57 -1 102 33Q68 34 37 61Z" fill="#fff" opacity=".045"/>');
dial('TiltHand','<path d="M57 61 59.8 12 63 61 62 68H58Z" fill="#f6b13d" stroke="#c5782e" stroke-width="1"/><circle cx="60" cy="60" r="6" fill="#201c18" stroke="#b6a57a" stroke-width="1.3"/><circle cx="60" cy="60" r="3.2" fill="#deaf62"/>');
