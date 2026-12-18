'use strict';
(() => {
  const pick = selector => document.querySelector(selector);
  const list = selector => Array.from(document.querySelectorAll(selector));
  const loop = (n,length) => (n+length)%length;
  const num = n => String(n).padStart(2,'0');
  const menu = pick('.fold');
  function fold(show) {
    menu.setAttribute('aria-expanded',String(show));
    menu.setAttribute('aria-label',show?'Close navigation':'Open navigation');
    menu.querySelector('use').setAttribute('href',show?'#x':'#bars');
  }
  menu.addEventListener('click',()=>fold(menu.getAttribute('aria-expanded')!=='true'));
  document.addEventListener('click',e=>{
    if(!menu.contains(e.target))fold(false);
  });
  document.addEventListener('focusin',e=>{if(!e.target.closest('header'))fold(false)});
  document.addEventListener('keydown',e=>{
    if(e.key==='Escape'&&menu.getAttribute('aria-expanded')==='true'){
      fold(false); menu.focus();
    }
  });
  const views = [
    ['intake','Drum 18 wash plant'],['river','Alder Bend at dusk'],['iron','Wapiti 120']
  ];
  let view=0,request=0;
  async function changeView(by) {
    view=loop(view+by,views.length);
    const [photo,title]=views[view];
    const own=++request;
    const full='media/'+photo+'.webp',small='media/'+photo+'-small.webp';
    const next=new Image();
    next.src=matchMedia('(max-width: 840px)').matches?small:full;
    try{await next.decode()}catch{return}
    if(own!==request)return;
    pick('.scene source').srcset=small;
    pick('.scene img').src=full;
    pick('#scene-name').textContent=title;
    pick('#which').textContent=num(view+1);
  }
  list('[data-view]').forEach(b=>b.addEventListener('click',()=>changeView(+b.dataset.view)));

  // The guide has a shared photo viewer. A gallery arrow changes only the
  // current chapter, keeping the selected tab and its description together.
  const guide=[
    {
      title:'Read the gravel',
      notes:pick('#notes').textContent,
      photos:[
        ['wash','Alder Bend · First wash','A miner kneels in a clear stream with a green pan.'],
        ['practice','Washing by hand','First-person view as the miner pours light stones over the lip of the pan.'],
        ['grade','Colour in the pan','A close view of gold flakes in the bottom of the ridged pan.']
      ]
    },
    {
      title:'Take the long way',
      notes:'A $79 ATV puts the far bank within reach. Survey the orange flags, compare gravel grades and look for the 16 plate boxes scattered across 20.8 km² of old workings.',
      photos:[
        ['trail','Trail 250 · Access road','A miner drives a red ATV along a dirt road through the forest.'],
        ['bridge','Gannet River · Timber crossing','The Scout pickup crosses a timber-deck bridge above the river.'],
        ['map','Survey office · Claim map','The annotated map shows numbered claims, sample lines and route options.'],
        ['basin','Gannet Basin · Southern reach','Aerial view up a winding river to a snow-covered range.']
      ]
    },
    {
      title:'Staff the shift',
      notes:'Hire up to 12 people and assign them to digging, washing, sampling or repairs. Each person takes a 1.6% share of weekly sales. A good match between a job and a specialty pays off as skills grow.',
      photos:[
        ['shift','Crew portrait','Eight miners in hard hats and safety vests gather beside the machinery.'],
        ['staff','Crew board · Assignments','Four personnel cards list experience and the assigned role for each member of the crew.'],
        ['depot','Supply depot · Equipment','The catalogue shows a loader, wash drum, pickup and land permit.']
      ]
    },
    {
      title:'Run the wash plant',
      notes:'Swing a loaded bucket over the hopper. Use direct hydraulic controls or time the assisted passes. Adjust the water and feed so the wash plant can keep up with the digger.',
      photos:[
        ['swing','Cab view · Loading the hopper','The operator looks through the cab windscreen at the raised bucket and hopper.'],
        ['mill','Spray bars · Screening deck','Water jets wash stones on a vibrating screen.'],
        ['tipping','R38 · Tailings','A rigid haul truck tips a load beside the pit wall.'],
        ['iron','Wapiti 120 · Alder Bend','A yellow excavator lifts a bucket from the bank.']
      ]
    },
    {
      title:'Break the seal',
      notes:'The jar stays sealed through seven shifts. At the weigh-in, check each day’s yield, deduct crew shares and running costs, then bank the proceeds. Unfinished cuts carry into the next week.',
      photos:[
        ['pour','Assay office · The pour','Gold falls from a scoop into the bowl of a bench scale.'],
        ['receipt','Settlement · Week one','The receipt shows the daily gold chart and a net payment after the perfect-pass bonus.']
      ]
    }
  ];
  let chapter=0,photo=0;
  const viewer=pick('#theatre'), video=pick('#trailer'), big=pick('#big');
  function showPage(change=0) {
    const entries=guide[chapter].photos;
    photo=loop(photo+change,entries.length);
    const [file,title,alt]=entries[photo];
    const label=(photo+1)+' / '+entries.length;
    pick('#print').src='media/'+file+'.webp';
    pick('#print').alt=alt;
    pick('#footnote').textContent=title;
    pick('#photo-index').textContent=label;
    if(viewer.open&&!big.hidden) {
      big.src=pick('#print').src;
      big.alt=alt;
      pick('#feature').textContent=title;
      pick('#print-id').textContent=label;
    }
  }
  const chapters=list('#chapters [role=tab]');
  const narrow=matchMedia('(max-width:900px)');
  function orientation(){
    pick('#chapters').setAttribute('aria-orientation',narrow.matches?'horizontal':'vertical');
  }
  narrow.addEventListener('change',orientation);orientation();
  function select(i,focus=false) {
    chapter=i;photo=0;
    chapters.forEach((button,n)=>{
      button.setAttribute('aria-selected',String(i===n));
      button.tabIndex=i===n?0:-1;
    });
    const active=chapters[i],bar=pick('#chapters');
    pick('#folio').setAttribute('aria-labelledby',active.id);
    pick('#subject').textContent=guide[i].title;
    pick('#notes').textContent=guide[i].notes;
    pick('#folio-id').textContent=num(i+1)+' / '+num(guide.length);
    showPage();
    if(focus)active.focus({preventScroll:true});
    if(narrow.matches){
      bar.scrollLeft+=active.getBoundingClientRect().left-bar.getBoundingClientRect().left-
        (bar.clientWidth-active.offsetWidth)/2;
    }
  }
  chapters.forEach((b,i)=>b.addEventListener('click',()=>select(i)));
  pick('#chapters').addEventListener('keydown',e=>{
    let index;
    if(e.key==='Home')index=0;
    else if(e.key==='End')index=chapters.length-1;
    else if(e.key===(narrow.matches?'ArrowLeft':'ArrowUp'))index=loop(chapter-1,chapters.length);
    else if(e.key===(narrow.matches?'ArrowRight':'ArrowDown'))index=loop(chapter+1,chapters.length);
    else return;
    e.preventDefault();select(index,true);
  });
  list('[data-page]').forEach(b=>b.addEventListener('click',()=>showPage(+b.dataset.page)));

  function openViewer(isFilm) {
    video.hidden=pick('#film-links').hidden=!isFilm;
    big.hidden=pick('#browse').hidden=isFilm;
    pick('#feature').textContent=isFilm?'Silt & Steel · Gameplay trailer':pick('#footnote').textContent;
    viewer.showModal();
    if(isFilm){
      // No trailer request until the visitor asks for it.
      video.preload='metadata';
      video.poster='media/iron.webp';
      video.src=pick('#watch').href;
      video.play().catch(()=>{}); // native controls remain if playback needs another tap
    }else showPage();
  }
  // A permalink opens the player with native controls, even if autoplay is blocked.
  function linkedScreening(){
    if(location.hash!=='#trailer'||viewer.open)return;
    if(typeof viewer.showModal==='function')openViewer(true);
    else location.replace(pick('#watch').href);
  }
  window.addEventListener('hashchange',linkedScreening);
  linkedScreening();
  pick('#watch').addEventListener('click',e=>{
    if(typeof viewer.showModal!=='function'||e.ctrlKey||e.shiftKey||e.metaKey||e.altKey)return;
    e.preventDefault();openViewer(true);
  });
  pick('#enlarge').addEventListener('click',()=>openViewer(false));
  pick('.dismiss').addEventListener('click',()=>viewer.close());
  viewer.addEventListener('close',()=>{
    // A close event from a photo may arrive after a new film has opened.
    if(viewer.open)return;
    if(video.hasAttribute('src')){
      if(location.hash==='#trailer')history.replaceState(null,'',location.pathname+location.search);
      video.pause();video.removeAttribute('src');video.load();
    }
  });
  viewer.addEventListener('click',e=>{if(e.target===viewer)viewer.close()});
  viewer.addEventListener('keydown',e=>{
    if(big.hidden||!['ArrowLeft','ArrowRight'].includes(e.key))return;
    e.preventDefault();showPage(e.key==='ArrowRight'?1:-1);
  });
  function swipe(element,onSwipe){
    let origin=null;
    element.addEventListener('pointerdown',e=>{
      if(e.pointerType!=='touch'||!e.isPrimary){origin=null;return}
      origin={x:e.clientX,y:e.clientY};
    });
    element.addEventListener('pointercancel',()=>{origin=null});
    element.addEventListener('pointerup',e=>{
      if(!origin)return;
      const dx=e.clientX-origin.x,dy=e.clientY-origin.y;
      if(Math.abs(dx)>50&&Math.abs(dx)>Math.abs(dy)*1.5)onSwipe(dx<0?1:-1);
      origin=null;
    });
  }
  swipe(big,showPage);

  const shelves=window.siltFleet;
  const labels={Diggers:'DIG',Plants:'WASH',Rides:'TRAVEL'};
  const cursor={Diggers:7,Plants:6,Rides:1};
  const models=pick('#models');
  const value=new Intl.NumberFormat('en-US',{maximumFractionDigits:3});
  let current='Diggers';
  function loadItem(i){
    const group=shelves[current];
    cursor[current]=i;
    const item=group[i];
    const ride=current==='Rides';
    const sum=group.slice(0,i+1).reduce((total,part)=>total+part.price,0);
    models.selectedIndex=i;
    pick('#model').src='media/fleet/'+item.plate+'.webp';
    pick('#model').alt=item.name+' · '+item.description;
    pick('#ref').textContent=labels[current]+'  /  '+num(i+1)+' of '+num(group.length);
    pick('#purpose').textContent=item.description;
    pick('#measure').textContent=ride?'Base speed':'Base capacity';
    pick('#rating').textContent=value.format(item.rate*(ride?3.6:60))+(ride?' km/h':' m³/min');
    pick('#certified').textContent=item.unlock;
    pick('#price').textContent=item.price?'$'+value.format(item.price):'Included';
    pick('#total').textContent='$'+value.format(sum);
    pick('#previous').textContent=i?'Requires '+group[i-1].name:'Starting equipment';
  }
  function loadShelf(name){
    current=name;
    list('[data-stock]').forEach(b=>b.setAttribute('aria-pressed',String(b.dataset.stock===name)));
    models.replaceChildren(...shelves[name].map((part,i)=>new Option(part.name,String(i))));
    loadItem(cursor[name]);
  }
  function changeItem(step){loadItem(loop(cursor[current]+step,shelves[current].length))}
  models.addEventListener('change',()=>loadItem(models.selectedIndex));
  list('[data-item]').forEach(b=>b.addEventListener('click',()=>changeItem(+b.dataset.item)));
  list('[data-stock]').forEach(b=>b.addEventListener('click',()=>loadShelf(b.dataset.stock)));
  swipe(pick('#model'),changeItem);
  loadShelf(current);
})();
