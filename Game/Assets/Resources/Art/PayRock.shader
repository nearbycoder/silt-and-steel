Shader "Basin/PayRock"
{
    Properties
    {
        _Tint("Tint",Color) = (1,1,1,1)
        _Panel("Factory enamel",Color) = (1,1,1,0)
        _Band("Fleet markings",Color) = (1,1,1,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Tint, _Panel, _Band;
        CBUFFER_END
        ENDHLSL
        Pass
        {
            Name "Field"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            #include "BasinLight.hlsl"
            TEXTURE2D(_Jointed); SAMPLER(sampler_Jointed);
            TEXTURE2D(_JointedNormal); SAMPLER(sampler_JointedNormal);
            TEXTURE2D(_Weathering); SAMPLER(sampler_Weathering);
            TEXTURE2D(_Timber); SAMPLER(sampler_Timber);
            TEXTURE2D(_Bench); SAMPLER(sampler_Bench);
            TEXTURE2D(_BenchNormal); SAMPLER(sampler_BenchNormal);
            TEXTURE2D(_Gravel); SAMPLER(sampler_Gravel);
            #include "AssaySteel.hlsl"
            float4 _DrivingLight;
            struct Attributes { float4 positionOS:POSITION; float3 normalOS:NORMAL; half4 color:COLOR; half2 data:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 normal:TEXCOORD1; half4 paint:TEXCOORD2; float3 anchor:TEXCOORD3; half4 grain:TEXCOORD4; };
            Varyings vert(Attributes v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Varyings o;
                o.world=TransformObjectToWorld(v.positionOS.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.normal=TransformObjectToWorldNormal(v.normalOS);
                o.paint=v.color;
                bool particle=abs(v.color.a*255-31)<.45;
                o.anchor=particle?float3(v.data.xy,0):v.positionOS.xyz;
                o.grain=half4(v.normalOS,particle?1:lerp(1,v.data.x,v.data.y));
                return o;
            }
            half4 frag(Varyings i):SV_Target
            {
                float3 delta=_WorldSpaceCameraPos.xyz-i.world;
                float dist=length(delta);
                half3 eye=delta/max(.01,dist);
                half3 n=normalize(i.normal);
                half3 albedo=pow(max(i.paint.rgb,.001h),2.18h)*_Tint.rgb;
                half kind=round(i.paint.a*255);
                half access=i.grain.w;
                half shade=sunVisibility(i.world);
                half nl=saturate(dot(n,_Solar.xyz));
                half3 norm=abs(i.grain.xyz);
                float3 q=i.anchor;
                float2 uv=(norm.y>norm.z && norm.y>norm.x)?q.xz:(norm.x>norm.z?q.zy:q.xy);
                // A separate surface response per stock. Coordinates are attached to the
                // moving part so cylinder rods, rock and cloth carry their own wear.
                half gloss=.65;
                half fres=1-saturate(dot(n,eye));
                half f5=fres*fres*fres*fres*fres;
                half3 worn=MAP(_Weathering,uv*.63).rgb;
                half rust=saturate((worn.r-worn.b)*6);
                half grit=VALUE(MAP(_Dirt,uv*.72).rgb);
                half porous=clamp(.661+grit*3.14,.53,1.33);
                if(kind<17)
                {
                    // Glacial rock and forest bands in the far range.
                    half m=VALUE(MAP(_Scree,uv*.042).rgb);
                    half3 fine=MAP(_ScreeNormal,uv*.047).rgb*2-1;
                    half snow=kind<13?saturate((albedo.b-.57)*4):0;
                    n=normalize(n+half3(fine.r,fine.g,0)*.213);
                    albedo*=clamp(.54+m*3.45,.49,1.43);
                    half3 col=albedo*(half3(.21,.276,.344)*_Daylight.a+_Daylight.rgb*saturate(dot(n,_Solar.xyz)));
                    half mist=saturate(.09+.000306*dist-.000395*i.world.y+.23*_Climate.z);
                    return half4(finishStock(lerp(col,_Horizon.rgb,mist)),1);
                }
                else if(kind<28)
                {
                    half3 grain=MAP(_Timber,uv*(kind==23?float2(.87,1.62):float2(.44,.58))).rgb;
                    albedo*=clamp(.16+VALUE(grain)*5.67,.26,1.85)*porous;gloss=.88;
                    if(kind==23)albedo*=benchContact(q.xz);
                }
                else if(kind<33)
                {
                    float2 stone=kind==31?q.xy:uv*.91+q.yx*.27;
                    half3 scan=MAP(_Scree,stone).rgb;
                    half3 fine=MAP(_ScreeNormal,stone).rgb*2-1;
                    n=normalize(n+half3(fine.r,fine.g,fine.r*.5)*.31);
                    albedo*=clamp(.155+VALUE(scan)*6.65,.28,1.57)*porous;
                    gloss=kind==31?.713:.93;
                }
                else if(kind<36)
                {
                    // Project each rock face on all three axes. Natural foliation
                    // continues around exposed corners and breaks off in patches.
                    half3 weights=abs(n);
                    weights=weights*weights*weights;
                    weights/=max(.001,dot(weights,half3(1,1,1)));
                    float3 p=i.world*.168;
                    p.y+=p.x*.104-p.z*.077;
                    p+=.033*(grit-.102);
                    half3 surface=MAP(_Jointed,p.zy).rgb*weights.x+MAP(_Jointed,p.xz).rgb*weights.y+MAP(_Jointed,p.xy).rgb*weights.z;
                    half2 dx=MAP(_JointedNormal,p.zy).xy*2-1;
                    half2 dy=MAP(_JointedNormal,p.xz).xy*2-1;
                    half2 dz=MAP(_JointedNormal,p.xy).xy*2-1;
                    half3 grain=half3(0,dx.y,dx.x)*weights.x+half3(dy.x,0,dy.y)*weights.y+half3(dz.x,dz.y,0)*weights.z;
                    half lichen=smoothstep(.112,.223,grit+.042*n.y)*smoothstep(.227,.624,n.y);
                    half split=sin((q.y+.283*q.x-.137*q.z)*32.41+12.07*VALUE(surface));
                    albedo*=clamp(.108+VALUE(surface)*5.83,.157,2.07)*clamp(porous,.573,1.293);
                    albedo*=1.-.173*smoothstep(.726,.995,split);
                    albedo=lerp(albedo,half3(.112,.121,.051)*porous,.766*lichen);
                    n=normalize(n+grain*.891);
                    gloss=.912;
                }
                else if(kind<52)
                {
                    if(kind==41) albedo=lerp(albedo,_Panel.rgb,_Panel.a);
                    if(kind==42) albedo=lerp(albedo,_Band.rgb,_Band.a);
                    half grunge=saturate(.72*rust+.84*(1-porous)+.61*(1-access));
                    half flake=smoothstep(.55,.81,grunge+.17*(1-n.y));
                    albedo=lerp(albedo,half3(.088,.054,.031),grunge*.36);
                    albedo=lerp(albedo,worn*.72,flake*.67);
                    albedo*=clamp(.6+VALUE(worn)*2.39,.58,1.36)*lerp(1,porous,.59);
                    // Oxide takes hold in hollows, then a much finer line of
                    // bare steel cuts through the older coat. Keep this in
                    // object coordinates when a bucket or tipper rotates.
                    if(kind==41||kind==42||kind==43)
                    {
                        half grade=VALUE(MAP(_Dirt,uv*3.7+float2(.32,.393)).rgb);
                        half crest=saturate(.19+1.64*(grit-grade)+.47*(1-access)+.27*rust);
                        half cut=smoothstep(.445,.601,crest);
                        half chip=smoothstep(.556,.663,crest);
                        albedo=lerp(albedo,half3(.124,.059,.025),.68*cut);
                        albedo=lerp(albedo,half3(.143,.126,.103),.91*chip);
                        albedo*=.936+clamp(grade,.044,.218)*.51;
                    }
                    gloss=kind<44? .44+grunge*.38:.54+grunge*.31;
                }
                else if(kind<60)
                {
                    albedo=lerp(albedo,half3(.12,.078,.048),.13*rust);
                    if(kind==54||kind==55)
                    {
                        // Packed earth in the lugs, finer dust on the casing.
                        // Wheel-space samples rotate with each individual hub.
                        half dry=VALUE(MAP(_Dirt,uv*2.79+q.yz*.871).rgb);
                        half mask=saturate((.16-grit)*2.86+(.117-dry)*4.91+.55*(1-access));
                        half clay=smoothstep(.14,.68,mask)*(kind==54?.475:.258);
                        albedo=lerp(albedo,half3(.152,.104,.066)*(.54+dry*3.),clay);
                        albedo*=.86+1.28*dry;
                    }
                    albedo*=porous;gloss=.86;
                }
                else if(kind<77)
                {
                    float weft=sin(uv.x*1807.)*sin(uv.y*1613.);
                    half field=clamp(.71+VALUE(MAP(_Dirt,uv*3.2).rgb)*2.39,.71,1.3);
                    albedo*=lerp(1,porous,.55)*(.943+.079*weft*saturate(1.-dist*.42))*field;
                    albedo=lerp(albedo,half3(.108,.078,.05),saturate(rust*.324-.048+(1-field)*.29));
                    gloss=kind<68?.88:.67;
                }
                else if(kind<85)
                {
                    half skin=kind==78?1:0;
                    half grain=clamp(.896+VALUE(MAP(_Dirt,uv*16.9).rgb)*.73,.91,1.11);
                    albedo*=(.921+.147*porous)*lerp(1,grain,skin);
                    albedo.r*=1.0+.038*skin;
                    gloss=.793-.114*skin;
                }
                else if(kind<101)
                {
                    half3 r=reflect(-eye,n);
                    half3 reflection=environment(r,kind<93?.14:.28);
                    half3 col=lerp(albedo*.69,reflection*half3(.61,.84,.88),.205+.64*f5);
                    col+=sunGlint(n,eye,.13,shade);
                    return half4(air(finishStock(col*access*lerp(.91,1.06,porous)),dist,i.world.y),1);
                }
                else if(kind<109) gloss=.14;
                else if(kind<125)
                {
                    if(kind==114||kind==117||kind==118||kind==119||kind==121)
                        return half4(finishStock(assayMetal(kind,q,n,eye,albedo,shade,access)),1);
                    bool auric=kind<117;
                    half3 r=environment(reflect(-eye,n),.36);
                    half3 metal=albedo*(.24+r*1.08+nl*_Daylight.rgb*shade*.77);
                    metal+=sunGlint(n,eye,.16,shade)*(auric?half3(2,1.54,.52):half3(1.3,1.3,1.3));
                    return half4(air(finishStock(metal*access),dist,i.world.y),1);
                }
                else if(kind<141)
                {
                    half power=1.17+_BlueHour.y*.96;
                    float3 d=i.world-_DrivingLight.xyz;
                    if(kind==128&&_DrivingLight.w>=0&&dot(d,d)<1.012)
                        power=lerp(.33,2.15,_DrivingLight.w);
                    return half4(air(finishStock(albedo*power+sunGlint(n,eye,.15,shade)),dist,i.world.y),1);
                }
                else if(kind>160)
                {
                    half3 bed=MAP(_Gravel,q.xz*5.146).rgb;
                    half3 blackSand=MAP(_Dirt,q.xz*6.715).rgb;
                    albedo=bed*.232+blackSand*.414;
                    gloss=.276;
                }
                else if(kind>150)
                {
                    float2 slope=float2(q.x+.219*q.z,.667*q.y+.763*q.z);
                    half3 coarse=MAP(_Bench,slope*.377).rgb;
                    half3 fine=MAP(_Gravel,slope*.71).rgb;
                    half3 loam=MAP(_Dirt,slope*.514).rgb;
                    half stratum=saturate(sin(q.y*7.312+q.x*.941+loam.r*7.23)*.52+.479);
                    half3 bed=lerp(fine*1.67,coarse,stratum*.63+.26);
                    albedo=lerp(bed,loam*1.18,saturate(.29+grit))*half3(.958,.901,.819);
                    half2 surface=MAP(_BenchNormal,slope*.377).rg*2-1;
                    n=normalize(n+half3(surface.y*.88,surface.x*.68,surface.x*.71));
                    gloss=.922;
                }
                else {gloss=.97;albedo*=porous;}
                // The depot uses an orthographic lens and a dry, neutral light tent.
                if(unity_OrthoParams.w>.5)
                {
                    half3 key=normalize(half3(-.37,.83,.46)+eye*.62);
                    half3 rim=normalize(half3(.37,.54,-.28)-eye*.72);
                    half sky=saturate(n.y*.45+.55);
                    half3 bounce=lerp(half3(.26,.217,.193),half3(.514,.599,.674),sky);
                    half3 light=bounce*access+saturate(dot(n,key))*half3(1.22,1.151,1.042)*(.47+.53*shade);
                    light+=half3(.83,.918,.989)*saturate(dot(n,rim))*.74;
                    half hl=pow(saturate(dot(normalize(eye+key),n)),10+85*(1-gloss));
                    return half4(finishStock((albedo*light+(.38*hl+.29*f5)*(1-gloss))*access),1);
                }
                half upward=saturate(n.y*1.68-.263)*access;
                half outdoor=(kind<60||kind>150)?1:.26;
                half frost=outdoor*_Season.x*upward*smoothstep(.069,.171,grit);
                half damp=outdoor*_Climate.w*(.176+.749*upward);
                albedo=lerp(albedo,half3(.658,.677,.691),.512*frost);
                albedo*=1-.22*damp;
                gloss*=1-.551*damp;
                half3 col=albedo*diffuseLight(n,shade,access);
                col+=albedo*taskLight(i.world,n,eye,gloss,access,0);
                col+=sunGlint(n,eye,gloss,shade)*(.54+.46*access);
                col+=f5*(1-gloss)*.115*_Daylight.a;
                col+=damp*_Horizon.rgb*(.041+.28*f5);
                return half4(air(finishStock(col),dist,i.world.y),1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0 Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            struct Input { float4 pos:POSITION; float3 normal:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 vert(Input v):SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                float3 world=TransformObjectToWorld(v.pos.xyz);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                float3 direction=normalize(_LightPosition-world);
                #else
                float3 direction=_LightDirection;
                #endif
                float4 p=TransformWorldToHClip(ApplyShadowBias(world,TransformObjectToWorldNormal(v.normal),direction));
                #if UNITY_REVERSED_Z
                p.z=min(p.z,p.w*UNITY_NEAR_CLIP_VALUE);
                #else
                p.z=max(p.z,p.w*UNITY_NEAR_CLIP_VALUE);
                #endif
                return p;
            }
            half4 frag():SV_Target { return 0; }
            ENDHLSL
        }
        // Some mobile and desktop MSAA configurations require a prepass
        // instead of copying the opaque depth buffer for the closing lenses.
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ZTest LEqual ColorMask R Cull Back
            HLSLPROGRAM
            #pragma vertex DepthVertex
            #pragma fragment DepthFragment
            #pragma multi_compile_instancing
            struct Input { float4 pos:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            float4 DepthVertex(Input v):SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(v);
                return TransformWorldToHClip(TransformObjectToWorld(v.pos.xyz));
            }
            float DepthFragment(float4 pos:SV_POSITION):SV_Target { return pos.z; }
            ENDHLSL
        }
        // Desktop ambient occlusion requests depth and surface normals
        // together. A depth-only pass is skipped in this configuration.
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On ZTest LEqual Cull Back
            HLSLPROGRAM
            #pragma vertex NormalsVertex
            #pragma fragment NormalsFragment
            #pragma multi_compile_instancing
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
            struct Input { float4 pos:POSITION; float3 normal:NORMAL; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Projected { float4 clip:SV_POSITION; half3 n:TEXCOORD0; };
            Projected NormalsVertex(Input v)
            {
                UNITY_SETUP_INSTANCE_ID(v);
                Projected o;
                o.clip=TransformWorldToHClip(TransformObjectToWorld(v.pos.xyz));
                o.n=TransformObjectToWorldNormal(v.normal);
                return o;
            }
            half4 NormalsFragment(Projected i):SV_Target
            {
                return half4(PackNormalWSToTexture(normalize(i.n)),0);
            }
            ENDHLSL
        }
    }
}
