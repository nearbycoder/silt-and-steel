'use strict';
(() => {
  const book = document.querySelector('#lesson');
  const find = selector => book.querySelector(selector);
  const launch = document.querySelector('#learn');
  const equipment = Array.from(book.querySelectorAll('[data-lesson]'));
  const guide = {
    pan: {
      caption: 'Alder Bend  /  Steel pan',
      tip: 'Space or the gold button helps with a wash.',
      steps: [
        {
          title: 'Loosen the gravel', photo: 'loosen',
          alt: 'A thin layer of water covers gravel in a green steel pan.',
          note: 'Choose Wash by hand. Rock the pan side to side until the bar fills. Keep the rim level.',
          keys: '[G] then alternate [A] and [D]', gesture: 'Drag left and right across the bowl.'
        },
        {
          title: 'Wash off the gravel', photo: 'rinse',
          alt: 'Light gravel pours over the lip while flakes settle in the pan.',
          note: 'Tip the far rim forward. Keep the needle in the green band. You can spill gold in the orange zone.',
          keys: 'Hold [W] to tip. Release to level.', gesture: 'Slide up and hold in the green band.'
        },
        {
          title: 'Seal the jar', photo: 'seal',
          alt: 'The gloved hands have levelled a pan of dark sand and gold.',
          note: 'Level the pan once the light stones clear. Seal the gold in your jar for the day seven weigh-in.',
          keys: 'Release [W] then press [Space]', gesture: 'Lift your finger. Tap Seal the jar.'
        }
      ]
    },
    excavator: {
      caption: 'Alder Bend  /  Wapiti 120',
      tip: 'Space or the gold button guides one stroke.',
      steps: machine(false)
    },
    loader: {
      caption: 'Copper Mill  /  Grouse 90',
      tip: 'Space or the gold button guides one stroke.',
      steps: machine(true)
    }
  };

  function machine(loader) {
    const prefix = loader ? 'loader-' : 'crawler-';
    return [
      {
        title: 'Curl the bucket', photo: prefix+'curl',
        alt: loader ? 'A wheel loader scoops gravel at the foot of the pile.' : 'The excavator curls its bucket into the gravel.',
        note: 'Start the rig. Choose Direct control and curl into the pile. Watch the weight rise.',
        keys: '[G] then briefly hold [J]', gesture: 'Move the right stick left.', direction: 'left'
      },
      {
        title: loader ? 'Lift the load' : 'Raise the boom', photo: prefix+'lift',
        alt: loader ? 'The loader holds the bucket clear of the pile.' : 'The excavator lifts a closed bucket above the pile.',
        note: loader ? 'Raise the arms until the bucket clears the bin. Keep it curled. The loader has a fixed reach.' :
          'Raise the boom and extend the stick together. Aim for the green part of the height bar.',
        keys: loader ? 'Raise with [W] and lower with [S].' : 'Hold [W] and [I] together.',
        gesture: loader ? 'Move the left stick up.' : 'Move both sticks up.', direction: 'up'
      },
      {
        title: 'Line up the bin', photo: prefix+'align',
        alt: loader ? 'The hinged chassis turns the bucket over the opening.' : 'The boom has swung over the yellow-rimmed hopper.',
        note: (loader ? 'Steer left. ' : 'Swing left. ')+
          'Make small corrections until the bucket dot and height bar both turn green.',
        keys: '[A] to move left, [D] to correct.', gesture: 'Move the left stick left.', direction: 'left'
      },
      {
        title: 'Tip the bucket', photo: prefix+'tip',
        alt: 'Gravel falls in a stream between the yellow rails of the hopper.',
        note: 'When the bin guide reads Aligned, uncurl the bucket. Check the percentage caught in the bin.',
        keys: 'Hold [L] until the load tips.', gesture: 'Move the right stick right.', direction: 'right'
      },
      {
        title: 'Return to the cut', photo: prefix+'return',
        alt: loader ? 'The loader lowers its bucket to the base of the gravel pile.' : 'The excavator returns to the gravel face.',
        note: 'Swing right, curl level and lower to the pile. Return to cut guides the whole stroke.',
        keys: loader ? '[Space] or [D]+[J] then [S]' : '[Space] or [D]+[J] then [S]+[K]',
        gesture: 'Tap Return to cut.'
      }
    ];
  }

  const numbers = n => String(n).padStart(2,'0');
  const imageFile = step => 'media/controls/'+step.photo+'.webp';
  let current, index;
  function showStep(to) {
    const {steps} = guide[current];
    index = Math.max(0,Math.min(steps.length-1,to));
    const step = steps[index];
    find('#procedure').src = imageFile(step);
    find('#procedure').alt = step.alt;
    find('#count').textContent = 'Step '+numbers(index+1)+' / '+numbers(steps.length);
    find('#instruction').textContent = step.title;
    find('#method').textContent = step.note;
    find('#gesture').textContent = step.gesture;
    find('.stick-face').dataset.direction = step.direction || 'finger';
    find('#keys').replaceChildren(...step.keys.split(/\[([^\]]+)\]/).map((part,i) => {
      if(i%2===0)return document.createTextNode(part);
      const key=document.createElement('kbd');
      key.textContent=part;
      return key;
    }));
    const buttons = find('.sequence').children;
    for(let i=0;i<buttons.length;i++)buttons[i].setAttribute('aria-pressed',String(i===index));
    // Keep keyboard navigation inside the guide when Previous disables itself.
    if(index===0 && document.activeElement===find('.prev'))find('#advance').focus({preventScroll:true});
    find('.prev').disabled=index===0;
    find('#advance span').textContent=index===steps.length-1?'Done':'Next step';
  }
  function choose(name) {
    current=name;
    const entry=guide[name];
    equipment.forEach(b => b.setAttribute('aria-pressed',String(b.dataset.lesson===name)));
    find('#station').textContent=entry.caption;
    find('#tip').textContent=entry.tip;
    find('.sequence').replaceChildren(...entry.steps.map((step,i) => {
      const button=document.createElement('button');
      button.setAttribute('aria-label','Step '+(i+1)+'. '+step.title);
      const picture=new Image(1280,720);
      picture.alt='';
      picture.src=imageFile(step);
      const label=document.createElement('span');
      label.textContent=numbers(i+1);
      button.append(picture,label);
      button.addEventListener('click',()=>showStep(i));
      return button;
    }));
    showStep(0);
  }

  // A link to one machine can open the book directly. Preserve the calling
  // page's position and anchor when the guide was opened from the button.
  const linked = () => equipment.find(b=>'#learn-'+b.dataset.lesson===location.hash);
  function open(name) {
    if(typeof book.showModal!=='function'){location.assign(launch.href);return}
    if(!book.open)book.showModal();
    choose(name);
    book.scrollTop=0;
    equipment.find(b=>b.dataset.lesson===name).focus({preventScroll:true});
  }
  function fromURL() {
    const item=linked();
    if(!item){if(book.open)book.close();return}
    const viewer=document.querySelector('#theatre');
    if(viewer.open)viewer.close();
    open(item.dataset.lesson);
  }
  equipment.forEach(b=>b.addEventListener('click',()=>{
    choose(b.dataset.lesson);
    if(linked())history.replaceState(null,'','#learn-'+current);
  }));
  launch.addEventListener('click',event=>{
    if(event.metaKey||event.ctrlKey||event.shiftKey||event.altKey||!book.showModal)return;
    event.preventDefault();
    open('pan');
  });
  find('.shut').addEventListener('click',()=>book.close());
  find('.prev').addEventListener('click',()=>showStep(index-1));
  find('#advance').addEventListener('click',()=>{
    if(index===guide[current].steps.length-1)book.close();
    else showStep(index+1);
  });
  // Some browsers put focus on the document after a tap or Shift+Tab.
  // Keep the arrows working while this is the topmost dialog.
  document.addEventListener('keydown',event=>{
    if(!book.open||event.metaKey||event.ctrlKey||event.altKey||!current)return;
    const move={ArrowLeft:index-1,ArrowRight:index+1,Home:0,End:guide[current].steps.length-1};
    if(!Object.hasOwn(move,event.key))return;
    event.preventDefault();
    showStep(move[event.key]);
    if(event.target.closest('.sequence'))find('.sequence').children[index].focus({preventScroll:true});
  });
  book.addEventListener('click',e=>{if(e.target===book)book.close()});
  book.addEventListener('close',()=>{
    if(!book.open&&linked())history.replaceState(null,'',location.pathname+location.search);
  });
  const photo=find('#procedure');
  let start;
  photo.addEventListener('pointerdown',e=>{
    start=e.isPrimary&&e.pointerType==='touch'?e.clientX:null;
  });
  photo.addEventListener('pointercancel',()=>{start=null});
  photo.addEventListener('pointerup',e=>{
    if(start!=null&&Math.abs(e.clientX-start)>48)showStep(index+(start>e.clientX?1:-1));
    start=null;
  });
  window.addEventListener('hashchange',fromURL);
  fromURL();
})();
