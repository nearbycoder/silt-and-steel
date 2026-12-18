// Run the standalone development driver or check an existing weekly CSV.
// Paths supplied to Unity are absolute so running from an .app works too.
import fs from 'node:fs';
import path from 'node:path';
import {fileURLToPath} from 'node:url';
import {spawnSync} from 'node:child_process';
import assert from 'node:assert/strict';

const root=fileURLToPath(new URL('../',import.meta.url));
const [mode,...args]=process.argv.slice(2);
const modes=['tour','realtour','accelerated','real','roads','hands','bucket','pans','heaps','ground','yard','slew','valves'];
const real=mode==='real'||mode==='realtour'||args.includes('--real');
const headers='week,seconds,realSeconds,certificates,tool,plant,crew,ride,passes,washed,gold,net,balance';
const shifts=[19,39,64,83];

function verify(file) {
    const [first,...rows]=fs.readFileSync(file,'utf8').trim().split(/\r?\n/);
    assert.equal(first,headers,'Unexpected ledger format');
    let elapsed=0,wall=0,marks=0,passes=0,balance=0,grams=0,volume=0;
    let gear=[0,0,0,0];
    for(const [index,line] of rows.entries()){
        const cols=line.split(',');
        assert.equal(cols.length,13,'Missing entry, week '+(index+1));
        assert(cols.every(c=>c.length>0&&Number.isFinite(+c)),'Invalid number, week '+(index+1));
        const [week,t,clock,n,tool,plant,crew,ride,runs,washed,gold,net,cash]=cols.map(Number);
        assert.equal(week,index+1,'Missing week');
        elapsed+=7*(shifts[index]??104);
        assert.equal(t,elapsed,'A weekly payment was made outside the seven-day cycle');
        assert(clock>=wall,'Clock moved backwards');
        // Real time is sampled at settlement, after any work owed for this frame.
        if(real)assert(clock>=t-0.01,'A payment preceded its wall-clock deadline');
        assert(marks<64 && (n===marks||n===marks+1),'Certificate sequence at week '+week);
        const equipment=[tool,plant,crew,ride];
        assert(equipment.every((x,i)=>Number.isInteger(x)&&x>=gear[i]&&x<=[16,16,12,5][i]),'Equipment or roster at week '+week);
        assert(runs>=passes&&Number.isInteger(runs)&&washed>=0&&gold>=0,'Production at week '+week);
        assert(/^[-]?\d+\.\d{2}$/.test(cols[11])&&/^\d+\.\d{2}$/.test(cols[12]),'Cent precision at week '+week);
        // Between two settlements the scripted buyer may spend, never grants cash.
        assert(cash<=balance+net+.011,'Unexplained income at week '+week);
        if(index===0)assert.equal(cash,net,'First payout');
        [marks,wall,passes,balance,gear]=[n,clock,runs,cash,equipment];
        grams+=gold;
        volume+=washed;
    }
    assert.equal(marks,64,'Missing final cut certificate');
    assert(elapsed>=45115,'Campaign shorter than 64 full weeks');
    console.log(path.basename(file),rows.length+' weeks, '+elapsed+' active seconds, '+wall.toFixed(2)+
        ' elapsed seconds, '+marks+' cuts, '+passes+' passes, '+volume.toFixed(3)+' m³, '+grams.toFixed(3)+' g.');
}

if(mode==='check'){
    const ledgers=args.filter(a=>a!=='--real');
    assert(ledgers.length,'Usage: node Tools/trial.mjs check weekly.csv [--real]');
    for(const file of ledgers)verify(file);
}else{
    assert(modes.includes(mode),'Use '+modes.join(', ')+' or check.');
    const player={darwin:'macOS/Silt and Steel.app/Contents/MacOS/Silt _ Steel',
        win32:'Windows/SiltAndSteel.exe', linux:'Linux/SiltAndSteel.x86_64'}[process.platform];
    const app=path.resolve(process.env.SILT_PLAYER||path.join(root,'Builds/QA',player));
    assert(fs.existsSync(app),'Build a standalone QA player with Tools/build.mjs and --qa first.');
    const base=path.join(root,'Builds','Trials');
    fs.mkdirSync(base,{recursive:true});
    const out=fs.mkdtempSync(path.join(base,mode+'-'));
    const log=path.join(out,'player.log');
    const flags=['-batchmode','-nographics','-testPath',out,'-clock',mode,'-logFile',log];
    if(args.includes('--lite'))flags.push('-lite','1');
    console.log('Unity trial',out);
    const result=spawnSync(app,flags,{cwd:out,stdio:'inherit'});
    if(result.error)throw result.error;
    const text=fs.readFileSync(log,'utf8');
    const lines=text.split(/\r?\n/);
    for(const line of lines.filter(x=>x.includes('PASS')||x.includes('Exception:')||/^\[(Yard|Slew)\]/.test(x)).slice(-9))console.log(line);
    assert.equal(result.status,0,'Trial failed. Inspect '+log);
    assert(!/Trial failed|Unhandled Exception|NullReferenceException|Fatal Error/.test(text),'Inspect '+log);
    if(['real','realtour','tour','accelerated'].includes(mode)){
        assert(text.includes('[Trial] PASS ')&&text.includes('game hours,'),'Missing trial end');
        if(mode.endsWith('tour'))assert(text.includes('[Tour] PASS'),'Tour incomplete');
        verify(path.join(out,'trial.csv'));
    }else if(mode==='yard'){
        assert(/\[Yard\] \d+ shifts, \d+ surface cells, 0 potential contacts\./.test(text),'Inspect '+log);
    }else if(mode==='slew'){
        assert(/\[Slew\] \d+ poses with 0 possible contacts\./.test(text),'Inspect '+log);
    }else assert(/\[(?:Trial|Ground)\] PASS/.test(text),'Missing trial verdict. Inspect '+log);
}
