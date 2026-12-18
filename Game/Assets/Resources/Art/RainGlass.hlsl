#ifndef SILT_RAIN_INCLUDED
#define SILT_RAIN_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
float4 _Wipe;
float _WetOptics;
// Calculate the last blade crossing at a point on the pane. The inverse of
// motion.js's 48/60 cosine cam gives two crossings and one dwell per cycle.
float sinceBlade(float amount)
{
    float advance=acos(clamp(1-2*amount,-1,1))*.127323954;
    return min(frac(_Wipe.x-advance),frac(_Wipe.x-.8+advance));
}
float pickupAge(float2 p,float socket)
{
    p-=float2(socket,.043);
    float r=length(p);
    float turn=(atan2(p.y,p.x)-.089)/1.436;
    return turn>0&&turn<1&&r>.064&&r<.712?sinceBlade(turn):1.;
}
float wetAge(float3 p,bool windscreen,bool curved)
{
    if(!windscreen)return 1;
    if(curved)
    {
        float2 q=float2(p.x,dot(p.zy-float2(1.363,1.324),float2(-.6602,.7511)));
        return min(pickupAge(q,-.722),pickupAge(q,.104));
    }
    float h=dot(p.zy-float2(.815,.731),float2(-.238803,.971068))-.027;
    float a=asin(clamp(p.x/.494,-1,1));
    float relative=h-.494*cos(a);
    if(abs(a)>1.099558||relative<-.184||relative>.443)return 1;
    return sinceBlade(.5+a*.4547284);
}
// A hand-held camera sees the background refracted through the drop, a
// bright lower rim and a dark upper rim. Jitter on the pane stays in place
// while the driver looks about or the chassis rolls over broken ground.
float3 seeding(float2 p)
{
    float3 a=frac(p.xyx*float3(.1031,.103,.0973));
    a+=dot(a,a.yzx+33.33);
    return frac((a.xxy+a.yzz)*a.zyx);
}
half4 wetInside(float3 p,half3 localNormal,float4 screen,float dist)
{
    if(_Climate.w<.01||dist>2.51)discard;
    bool bend=_Bow>.5;
    bool front=localNormal.z>.48;
    float age=wetAge(p,front&&(bend||p.y>.735),bend);
    float2 glass=float2(abs(localNormal.z)>.48?p.x:p.z,p.y);
    if(front&&bend)glass.y=dot(p.zy,float2(-.6602,.7511));
    float2 cell=glass*float2(54,41);
    float3 seed=seeding(floor(cell));
    float tick=frac(seed.x*21+_Wipe.y*(.253+seed.z*.193));
    float runoff=smoothstep(.79,1.,tick);
    float2 v=frac(cell)-.176-seed.yz*.648;
    v.y=(v.y+runoff*.122)*(.89-.474*runoff);
    v.x+=v.y*v.y*(seed.z-.5)*1.85;
    float size=(.036+.136*seed.x*seed.x)*smoothstep(.074,.201,tick)*(1-smoothstep(.832,1.,tick));
    float spread=length(v)/max(size,.00001);
    float rewet=age>=.999?1:smoothstep(.008,.164,age-seed.z*.709)*.82;
    float surface=smoothstep(-.05,.27,_Climate.w-.803*seed.z);
    float film=.012+.018*(age>=.999)+.008*age;
    // A second set of much finer beads between the large drops.
    float2 mist=glass*137;
    float3 speck=seeding(floor(mist)+51.7);
    float distance=length(frac(mist)-.22-speck.xy*.56);
    float grain=(1-smoothstep(.055,.246,distance))*smoothstep(.43,.77,speck.z)*.139;
    half bead=(1-smoothstep(.674,1.32,spread))*rewet*surface;
    float2 lens=v/max(.036,size);
    half rim=smoothstep(.54,.993,spread);
    half light=smoothstep(.052,.97,-lens.y)*.514;
    float2 glint=lens-float2(.286,-.601);
    light+=.39*(1-smoothstep(.015,.21,dot(glint,glint)));
    half3 wet=lerp(half3(.055,.079,.088),half3(.792,.878,.922),light);
    if(_WetOptics>.5){
        float2 uv=GetNormalizedScreenSpaceUV(screen);
        float2 offset=lens*float2(.034,.058);
        half3 view=SampleSceneColor(saturate(uv-offset));
        wet=lerp(view,wet,.101+.431*rim+.33*light);
    }
    half fleck=grain*rewet;
    half opacity=film*_Climate.w+fleck+bead*.677;
    wet=lerp(half3(.388,.472,.512),wet,bead*.677/max(.0001,opacity));
    wet*=lerp(1.,.457,_BlueHour.x);
    return half4(wet,saturate(opacity*min(_Climate.w*2.,1.)));
}
#endif
