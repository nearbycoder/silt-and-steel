// Exercise the published game in a fresh browser profile. All interaction
// with the Unity player is through its keyboard, canvas and file buttons.
const { chromium, firefox, webkit }=require('playwright-core');
const assert=require('node:assert/strict');
const fs=require('node:fs');
const path=require('node:path');

async function test(){
    const name=process.argv[2]||'chromium';
    const engine={chromium,firefox,webkit}[name];
    assert(engine,'Pass chromium, firefox or webkit.');
    const url=process.argv[3]||'https://nearbycoder.github.io/silt-and-steel/play/';
    const dest=path.resolve(__dirname,'../../Builds/Trials');
    fs.mkdirSync(dest,{recursive:true});
    const dir=fs.mkdtempSync(path.join(dest,'web-'+name+'-'));
    console.log('Screenshots and backups',dir);
    const browser=await engine.launch({headless:!process.env.SILT_HEADED,
        executablePath:process.env.SILT_BROWSER||undefined});
    try{
        // Use a fixed 16:9 canvas for the desktop control layout.
        const width=1360,height=765;
        const context=await browser.newContext({viewport:{width,height},acceptDownloads:true});
        const page=await context.newPage();
        const errors=[];
        page.on('pageerror',e=>errors.push(String(e)));
        page.on('dialog',async d=>{errors.push(d.message());await d.dismiss()});
        page.on('console',m=>{
            if(m.text().includes('[Basin] Ready.'))console.log(m.text().trim());
            if(/NullReferenceException|Unhandled Exception|Out of memory/i.test(m.text()))errors.push(m.text().slice(0,300));
        });
        const frame=label=>page.screenshot({path:path.join(dir,label+'.png')});
        async function ready(){
            await page.locator('#loader').waitFor({state:'hidden',timeout:120000});
            await page.waitForTimeout(1500);
            assert.equal(await page.locator('#claim').count(),1);
        }
        async function press(key){
            await page.keyboard.press(key,{delay:150});
            await page.waitForTimeout(1100);
        }
        // Unity draws directly into a canvas. Pause between input edges for
        // slower software renderers to present their next frame.
        async function click(x,y){
            await page.mouse.click(x*width,y*height,{delay:160});
            await page.waitForTimeout(1050);
        }
        async function save(x,file){
            const download=page.waitForEvent('download',{timeout:15000});
            await click(x,.713);
            const saved=await download;
            assert(saved.suggestedFilename().endsWith('.silt'));
            const target=path.join(dir,file);
            await saved.saveAs(target);
            return target;
        }

        await page.goto(url,{waitUntil:'domcontentloaded',timeout:60000});
        await ready();
        await frame('01-title');
        await press('Enter');
        await press('Space');
        await page.waitForTimeout(8000);
        await frame('02-creek');
        await press('Escape');
        await page.waitForTimeout(1500);
        await page.reload({waitUntil:'domcontentloaded'});
        await ready();
        await frame('03-resume');
        await click(.147,.724);
        await frame('04-careers');
        const original=await save(.18,'original.silt');
        const data=fs.readFileSync(original,'utf8').trim();
        assert(/^SILT-3-[0-9A-Fa-f]{8}-/.test(data));
        const g=JSON.parse(Buffer.from(data.substring(16),'base64').toString('utf8'));
        assert(g.Week===1 && g.Day>=1 && !g.Tutorial && g.TimeOfDay>0,'No progress before reload');
        assert.equal(g.Money,0,'Paid before the end of the week');
        const picker=page.waitForEvent('filechooser',{timeout:15000});
        await click(.482,.713);
        await (await picker).setFiles(original);
        await page.waitForTimeout(1550);
        await frame('05-import');
        await click(.48,.787);
        await frame('06-restored');
        const restored=await save(.465,'restored.silt');
        assert(fs.readFileSync(original).equals(fs.readFileSync(restored)),'Backup changed in transit');
        assert.deepEqual(errors,[]);
        console.log(name,browser.version(),'PASS. Recovered a working shift after reload and an identical backup in file 2.');
    }finally{await browser.close()}
}
test().catch(e=>{console.error(e);process.exitCode=1});
