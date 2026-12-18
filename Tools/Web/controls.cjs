// Test the photographic controls without downloading a game or starting a save.
// Use the same Playwright installation as career.cjs.
const {chromium,firefox,webkit}=require('playwright-core');
const assert=require('node:assert/strict');
const root=process.argv[3]||'https://nearbycoder.github.io/silt-and-steel/';
const engine={chromium,firefox,webkit}[process.argv[2]||'chromium'];
const sizes=[
  [1440,900],[390,844],[1280,720],[1920,1080],[768,1024],[844,390],[412,915],
  [320,606],[375,667],[1024,768],[1536,864],[720,980],[900,1030],[1365,768],
  [568,320],[320,568],[344,882],[667,375],[360,740],[820,1180],[916,412]
];

async function run() {
  assert(engine,'Pass chromium, webkit or firefox.');
  const errors=[],images=new Set();
  const browser=await engine.launch({executablePath:process.env.SILT_BROWSER||undefined,headless:!process.env.SILT_HEADED});
  try {
    const page=await browser.newPage({viewport:{width:1440,height:900},reducedMotion:'reduce',hasTouch:true});
    const book=page.locator('#lesson');
    const step=book.locator('#count');
    const press=key=>page.keyboard.press(key);
    const select=name=>book.locator('[data-lesson="'+name+'"]');
    page.on('pageerror',e=>errors.push(e.message));
    page.on('request',request=>{
      const name=new URL(request.url()).pathname;
      if(name.includes('/media/controls/')&&name.endsWith('.webp'))images.add(name);
      if(name.includes('/Build/')||name.endsWith('.mp4'))errors.push('Unexpected download '+name);
    });
    await page.goto(root,{waitUntil:'load'});
    await page.evaluate(()=>document.fonts.ready);
    assert.equal(images.size,0,'The guide loaded photographs before opening.');
    await page.locator('#learn').tap();
    const count=async n=>assert.equal(Number((await step.textContent()).match(/\d+/)[0]),n);
    for(const [width,height] of sizes) {
      await page.setViewportSize({width,height});
      for(const [mode,n] of [['pan',3],['excavator',5],['loader',5]]) {
        await select(mode).tap();
        assert.equal(await select(mode).getAttribute('aria-pressed'),'true');
        for(let i=1;i<=n;i++) {
          await count(i);
          const problems=await book.evaluate(async node=>{
            const photo=node.querySelector('#procedure');
            await photo.decode();
            const bad=[];
            if(photo.naturalWidth!==1280||!photo.alt)bad.push('Invalid photograph');
            for(const el of node.querySelectorAll('button,p,h2,h3,b,span,figcaption,.leaf,.spread,#count')){
              if(el.clientWidth&&el.scrollWidth>el.clientWidth+2)bad.push('Overflow in '+el.textContent.trim().slice(0,55));
            }
            if(node.scrollWidth>node.clientWidth+1)bad.push('Horizontal scroll');
            if(node.scrollHeight>node.clientHeight+1)bad.push('Vertical scroll');
            return bad;
          });
          if(problems.length)errors.push([width,height,mode,i,problems]);
          if(i<n)await press('ArrowRight');
        }
      }
    }
    assert.equal(images.size,13);
    await book.locator('#advance').tap();
    assert(!await book.isVisible());
    await page.setViewportSize({width:1280,height:720});
    await page.locator('#learn').click();
    await book.locator('.sequence button').last().click();
    await count(3);
    await press('Home');await count(1);
    await book.locator('#advance').click();
    // Pointer clicks do not focus buttons on every browser. Activate Previous
    // from the keyboard, then check that arrow navigation survives its disabling.
    await book.locator('.prev').press('Enter');
    await count(1);
    await press('ArrowRight');await count(2);
    await press('Escape');
    assert(!await book.isVisible());
    for(const mode of ['pan','excavator','loader']){
      await page.goto(root+'#learn-'+mode);
      await book.waitFor({state:'visible'});
      assert.equal(await select(mode).getAttribute('aria-pressed'),'true');
      await press('End');await count(mode==='pan'?3:5);
      await book.locator('.shut').click();
      await page.waitForFunction(()=>!location.hash);
    }
    assert.deepEqual(errors,[]);
    console.log('Passed',images.size,'photos at',sizes.length,'sizes, including keyboard, touch and direct links.');
  } finally { await browser.close(); }
}
run().catch(e=>{console.error(e);process.exitCode=1});
