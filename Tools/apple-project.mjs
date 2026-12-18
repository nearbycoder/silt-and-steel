// Player-only Xcode distribution. Share common game data between both
// Apple SDKs, shipping the compiled engine, game and metadata as a unit.
// No shell build phase, editor files, user settings or team identity.
import fs from 'node:fs';
import path from 'node:path';
import {createHash} from 'node:crypto';
import {fileURLToPath} from 'node:url';
import {execFileSync} from 'node:child_process';
import assert from 'node:assert/strict';

const host=fileURLToPath(new URL('./Apple',import.meta.url));
const hash=file=>createHash('sha256').update(fs.readFileSync(file)).digest('hex');
function digest(entry) {
    if (!fs.statSync(entry).isDirectory()) return hash(entry);
    return JSON.stringify(fs.readdirSync(entry).sort().map(name=>[name,digest(path.join(entry,name))]));
}
// Xcode’s project format is an ASCII property list. Stable IDs make it
// possible to diff two distributions with different player resources.
function encode(value,level=0) {
    if(typeof value==='number')return String(value);
    if(typeof value==='string')return JSON.stringify(value);
    if(Array.isArray(value))return '('+value.map(v=>encode(v,level+1)).join(', ')+')';
    const pad='\t'.repeat(level);
    return '{\n'+Object.entries(value).map(([key,v])=>pad+'\t'+JSON.stringify(key)+' = '+encode(v,level+1)+';\n').join('')+pad+'}';
}
export function appleProject(projects,native,out) {
    const sdk=['iphoneos','iphonesimulator'];
    const product=s=>path.join(native,s,'Build/Products/Release-'+s,'SiltSteel.app');
    const data=s=>path.join(product(s),'Data');
    const project=path.join(out,'Unity-iPhone.xcodeproj');
    const schemes=path.join(project,'xcshareddata','xcschemes');
    const source=path.join(projects,'iOS');
    const objects={};
    function add(isa,key,config){
        const id=createHash('sha256').update(isa+'/'+key).digest('hex').slice(0,24).toUpperCase();
        assert(!objects[id],'Duplicate Xcode object '+key);
        objects[id]={isa,...config};
        return id;
    }
    function ref(name,type,sourceTree='<group>'){
        return add('PBXFileReference',name,{lastKnownFileType:type,path:name,sourceTree});
    }
    function file(id,settings){
        return add('PBXBuildFile',id,settings?{fileRef:id,settings}:{fileRef:id});
    }
    const copy=(from,to)=>fs.cpSync(from,path.join(out,to),{recursive:true,errorOnExist:true,force:false});
    const inputs=fs.readdirSync(data(sdk[0])).sort();
    assert.deepEqual(inputs,fs.readdirSync(data(sdk[1])).sort(),'Both Apple SDKs must be built from the same game.');
    assert(!fs.existsSync(out),'Choose an empty output path.');
    fs.mkdirSync(schemes,{recursive:true});
    const inProject=[],resources=[],levelFiles=[];
    copy(path.join(host,'main.m'),'main.m');
    const main=ref('main.m','sourcecode.c.objc');
    inProject.push(main);
    const images='Images.xcassets';
    copy(path.join(source,'Unity-iPhone',images),images);
    const icons=ref(images,'folder.assetcatalog');
    inProject.push(icons);resources.push(file(icons));
    for(const name of ['Info.plist','LaunchScreen-iPad.png','LaunchScreen-iPhonePortrait.png',
        'LaunchScreen-iPhoneLandscape.png','LaunchScreen-iPad.storyboard','LaunchScreen-iPhone.storyboard']){
        copy(path.join(source,name),name);
        const pl=name==='Info.plist';
        const resource=ref(name,pl?'text.plist.xml':name.endsWith('.png')?'image.png':'file.storyboard');
        inProject.push(resource);
        if(!pl)resources.push(file(resource));
    }
    const fw='UnityFramework.framework';
    for(const s of sdk)copy(path.join(product(s),'Frameworks',fw),'Runtime/'+s+'/'+fw);
    const engine=ref(fw,'wrapper.framework','SILT_PLATFORM');
    const files=[];
    for(const name of inputs){
        const a=path.join(data(sdk[0]),name),b=path.join(data(sdk[1]),name);
        const same=digest(a)===digest(b);
        if(same)copy(a,'Shared/'+name);
        else for(const s of sdk)copy(path.join(data(s),name),'Runtime/'+s+'/'+name);
        const id=ref(name,fs.statSync(a).isDirectory()?'folder':'file',same?'SILT_SHARED':'SILT_PLATFORM');
        files.push(id);levelFiles.push(file(id));
    }
    const group=(name,children)=>add('PBXGroup',name,{name,children,sourceTree:'<group>'});
    const productRef=add('PBXFileReference','SiltSteel.app',{explicitFileType:'wrapper.application',
        includeInIndex:0,path:'SiltSteel.app',sourceTree:'BUILT_PRODUCTS_DIR'});
    const products=group('Products',[productRef]);
    const mainGroup=group('Silt & Steel',[...inProject,group('Game data',files),engine,products]);
    function phase(type,name,files,more={}){
        return add('PBX'+type+'BuildPhase',name,{name,buildActionMask:2147483647,
            files,runOnlyForDeploymentPostprocessing:0,...more});
    }
    const phases=[
        phase('Sources','Compile Sources',[file(main)]),
        phase('Frameworks','Link Binary With Libraries',[]),
        phase('Resources','Copy Bundle Resources',resources),
        phase('CopyFiles','Gannet Basin data',levelFiles,{dstSubfolderSpec:7,dstPath:'Data'}),
        phase('CopyFiles','Embed Frameworks',[file(engine,{ATTRIBUTES:['CodeSignOnCopy','RemoveHeadersOnCopy']})],
            {dstSubfolderSpec:10,dstPath:''})
    ];
    function configs(key,values){
        const cfg=['Debug','Release'].map(name=>add('XCBuildConfiguration',key+name,{name,buildSettings:values(name)}));
        return add('XCConfigurationList',key,{buildConfigurations:cfg,defaultConfigurationIsVisible:0,defaultConfigurationName:'Release'});
    }
    const projectSettings=configs('project',name=>({
        SDKROOT:'iphoneos',SUPPORTED_PLATFORMS:'iphoneos iphonesimulator',ARCHS:'arm64',
        IPHONEOS_DEPLOYMENT_TARGET:'16.0',CLANG_ENABLE_MODULES:'YES',CLANG_ENABLE_OBJC_ARC:'YES',
        CLANG_C_LANGUAGE_STANDARD:'gnu17',ENABLE_USER_SCRIPT_SANDBOXING:'YES',GCC_WARN_UNUSED_VARIABLE:'YES',
        DEBUG_INFORMATION_FORMAT:name==='Release'?'dwarf-with-dsym':'dwarf',
        GCC_OPTIMIZATION_LEVEL:name==='Release'?'s':'0',ALWAYS_SEARCH_USER_PATHS:'NO',
        SILT_SHARED:'$(SRCROOT)/Shared',SILT_PLATFORM:'$(SRCROOT)/Runtime/$(PLATFORM_NAME)'
    }));
    const settings=configs('app',()=>({
        PRODUCT_NAME:'SiltSteel',PRODUCT_BUNDLE_IDENTIFIER:'com.nearbycoder.siltandsteel',
        CODE_SIGN_STYLE:'Automatic',INFOPLIST_FILE:'Info.plist',TARGETED_DEVICE_FAMILY:'1,2',
        ASSETCATALOG_COMPILER_APPICON_NAME:'AppIcon',SUPPORTED_PLATFORMS:'iphoneos iphonesimulator',
        SUPPORTS_MACCATALYST:'NO',LD_RUNPATH_SEARCH_PATHS:['$(inherited)','@executable_path/Frameworks']
    }));
    const app=add('PBXNativeTarget','player',{buildConfigurationList:settings,buildPhases:phases,buildRules:[],
        dependencies:[],name:'Unity-iPhone',productName:'SiltSteel',productReference:productRef,
        productType:'com.apple.product-type.application'});
    const projectID=add('PBXProject','project',{attributes:{LastUpgradeCheck:'2730',
        TargetAttributes:{[app]:{CreatedOnToolsVersion:'27.3',ProvisioningStyle:'Automatic'}}},
        buildConfigurationList:projectSettings,compatibilityVersion:'Xcode 14.0',developmentRegion:'en',
        hasScannedForEncodings:0,knownRegions:['en','Base'],mainGroup,productRefGroup:products,
        projectDirPath:'',projectRoot:'',targets:[app]});
    const spec={archiveVersion:1,classes:{},objectVersion:56,objects,rootObject:projectID};
    fs.writeFileSync(path.join(project,'project.pbxproj'),'// !$*UTF8*$!\n'+encode(spec)+'\n');
    const scheme='Unity-iPhone.xcscheme';
    fs.writeFileSync(path.join(schemes,scheme),fs.readFileSync(path.join(host,scheme),'utf8').replaceAll('__APP_TARGET__',app));
    execFileSync('plutil',['-lint',path.join(project,'project.pbxproj')]);
}
if(process.argv[1]&&path.resolve(process.argv[1])===fileURLToPath(import.meta.url)){
    const [exports,native,destination]=process.argv.slice(2);
    if(!destination)throw Error('Pass Unity export root, Xcode product root and new project directory.');
    appleProject(exports,native,destination);
}
