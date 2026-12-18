#ifndef SILT_LIGHT_INCLUDED
#define SILT_LIGHT_INCLUDED
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
float4 _Horizon, _Zenith, _Solar, _Watershed, _Daylight, _Climate, _Season, _BlueHour;
TEXTURE2D(_Firmament); SAMPLER(sampler_Firmament);
TEXTURE2D(_Scree); SAMPLER(sampler_Scree);
TEXTURE2D(_ScreeNormal); SAMPLER(sampler_ScreeNormal);
TEXTURE2D(_Dirt); SAMPLER(sampler_Dirt);
#define MAP(m,coord) SAMPLE_TEXTURE2D(m,sampler##m,coord)
#define VALUE(c) dot(c,half3(.26,.62,.12))
half3 neutral(half3 color,half amount) {return lerp(color,VALUE(color).xxx,amount);}
half3 daySky(float3 d, float bias)
{
    // Latitude-longitude panorama. The solar azimuth tracks the shift.
    float2 uv=float2(atan2(d.x,d.z)*.15915494+.5+_Climate.x,.5+asin(clamp(d.y,-.99999,.99999))*.3183099);
    half3 sky=SAMPLE_TEXTURE2D_LOD(_Firmament,sampler_Firmament,uv,bias).rgb;
    float s=saturate(dot(d,_Solar.xyz));
    half warm=_Climate.y;
    half3 tint=lerp(half3(.90,.96,1.03),half3(1.09,.787,.62),warm);
    half3 body=lerp(sky,neutral(sky,.89)*half3(.83,.895,.985),_Climate.z)*tint;
    body=lerp(body,half3(.285,.352,.394)*(.75+.614*VALUE(sky)),.691*_Climate.w);
    body*=lerp(half3(1,1,1),half3(.28,.405,.596),_BlueHour.x);
    body=lerp(body,_Horizon.rgb,.71*_Season.z);
    body=lerp(_Horizon.rgb,body,smoothstep(-.071,.27,d.y)*.84+.16);
    body+=half3(1,.704,.42)*((.08+.55*warm)*pow(s,9)+.39*pow(s,240))*(1-_Climate.z)*(1-.56*_BlueHour.x);
    body=lerp(body,half3(2.1,1.79,1.37),smoothstep(.999914,.999972,s)*(1-_Climate.z));
    return body;
}
half3 air(half3 col,float dist, float y)
{
    float haze=max(0,dist-_Watershed.y)/_Watershed.z;
    half mist=saturate((1-exp2(-haze*haze))*(1.017-saturate((y-35)*.0011)));
    half bank=_Season.z*smoothstep(.4,32.,dist)*.207;
    return lerp(col,_Horizon.rgb,saturate(mist+bank*(1-mist)));
}
half sunVisibility(float3 p)
{
    return GetMainLight(TransformWorldToShadowCoord(p,false),true,false).shadowAttenuation;
}
half3 diffuseLight(half3 n,half shade,half accessibility)
{
    half sky=saturate(.52+n.y*.48);
    half3 ambient=lerp(half3(.184,.154,.131),half3(.384,.461,.556),sky);
    half nl=saturate(dot(n,(half3)_Solar.xyz)*.965+.035);
    half direct=nl*lerp(.045h,1.h,shade);
    return ambient*_Daylight.a*accessibility*accessibility+_Daylight.rgb*direct*(.38+.62*accessibility);
}
// Spotlights use the renderer's visible light list and shadow atlas. The
// secondary cameras see the same lights from their own viewpoint.
half3 taskLight(float3 p,half3 n,half3 v,half rough,half ambient,half scatter)
{
    half3 result=0;
#ifdef _ADDITIONAL_LIGHTS
    uint count=GetAdditionalLightsCount();
    for(uint index=0;index<count;index++)
    {
        Light spot=GetAdditionalLight(index,p,half4(1,1,1,1),true,n);
        half strength=min(5.8,spot.distanceAttenuation*spot.shadowAttenuation);
        half nl=dot(n,spot.direction);
        half lambert=saturate(nl)+scatter*abs(nl);
        half spec=0;
        if(rough<.98){
            half3 h=SafeNormalize(v+spot.direction);
            half shine=1-rough;
            spec=pow(saturate(dot(n,h)),12+138*shine*shine)*shine*.907;
        }
        result+=spot.color*strength*(lambert+spec)*ambient;
    }
#endif
    return result;
}
half3 finishStock(half3 c)
{
    // Shoulder roll-off, retaining headroom for white hard hats and chrome.
    half3 h=max(0,c-.63);
    return min(c,.63)+h/(1+2.46*h);
}
half3 sunGlint(half3 n,half3 v,half roughness,half shade)
{
    half3 h=normalize(v+(half3)_Solar.xyz);
    half nh=saturate(dot(n,h));
    half smoothness=1-roughness;
    half spec=pow(nh,7.+smoothness*smoothness*244.)*(.038+smoothness*smoothness*.9);
    return _Daylight.rgb*shade*spec*min(1,saturate(dot(n,(half3)_Solar.xyz))*10);
}
half3 environment(half3 r,half softness)
{
    half3 sky=daySky(r,3.8+softness*3.5);
    half3 earth=lerp(half3(.157,.122,.09),half3(.052,.076,.07),saturate(r.y+.85));
    return lerp(earth,sky,smoothstep(.047,.198,r.y));
}
#endif
