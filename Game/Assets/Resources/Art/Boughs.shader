Shader "Basin/Boughs"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull Off
        HLSLINCLUDE
        #include "BasinLight.hlsl"
        #include "HaulPad.hlsl"
        TEXTURE2D(_Boreal); SAMPLER(sampler_Boreal);
        TEXTURE2D(_Thicket); SAMPLER(sampler_Thicket);
        TEXTURE2D(_Bark); SAMPLER(sampler_Bark);
        TEXTURE2D(_BarkNormal); SAMPLER(sampler_BarkNormal);
        float4 _Gust, _Frame, _Boots;
        half4 foliage(float2 uv)
        {
            half4 canopy=0;
            UNITY_BRANCH if(uv.y>1.5)canopy=MAP(_Thicket,uv-float2(0,2));
            else canopy=MAP(_Boreal,uv);
            return canopy;
        }
        struct A { float4 p:POSITION;half4 tint:COLOR;float2 uv:TEXCOORD0;half3 n:NORMAL; };
        struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float2 uv:TEXCOORD1;half4 tint:TEXCOORD2;half3 n:TEXCOORD3;};
        V vert(A i)
        {
            V o;o.world=TransformObjectToWorld(i.p.xyz);
            float bend=saturate(i.tint.w*2-1)*_Gust.w;
            float3 wave=sin(float3(o.world.x*.067+o.world.z*.094,o.world.z*.189,o.world.y*.61));
            float shift=dot(wave,_Gust.xyz)*bend;
            o.world+=shift*float3(.00149,-.00023,.000664);
            if(i.uv.y>1.5&&dot(_Runout.zw,_Runout.zw)>.05)
            {
                float strip=vergeDistance(truckRoad(o.world.xz));
                o.world.y-=4.28*(1-smoothstep(2.99,4.031,strip));
            }
            if(i.tint.a>.504&&i.uv.y>1.5)
            {
                float2 d=o.world.xz-_Boots.xy;
                float fwd=dot(d,_Frame.xy);
                float2 right=float2(_Frame.y,-_Frame.x);
                float across=dot(d,right);
                float w=_Frame.w>2?1.14:_Frame.w>.8?.692:.343;
                float press=(1-smoothstep(w-.095,w+.382,abs(across))) *
                    (1-smoothstep(_Frame.w,_Frame.w+.649,abs(fwd)));
                float crush=saturate(i.tint.a*2.064-1.089)*press;
                o.world.xz+=crush*(right*sign(across)*.265-_Frame.xy*.221);
                o.world.y-=crush*max(0,o.world.y-_Frame.z-.084);
            }
            o.pos=TransformWorldToHClip(o.world);o.uv=i.uv;o.tint=i.tint;o.n=i.n;
            return o;
        }
        ENDHLSL
        Pass
        {
            Name "Needles"
            Tags { "LightMode"="UniversalForward" }
            AlphaToMask On
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            half4 frag(V i):SV_Target
            {
                half shade=sunVisibility(i.world);
                float dist=distance(i.world,_WorldSpaceCameraPos);
                half3 n=normalize(i.n);
                UNITY_BRANCH if(i.tint.a<.25)
                {
                    half3 wood=MAP(_Bark,i.uv).rgb;
                    half3 map=MAP(_BarkNormal,i.uv).xyz*2-1;
                    half3 t=cross(half3(0,1,0),n);
                    n=normalize(n+.628*(map.x*t+map.y*cross(n,t)));
                    half3 col=wood*i.tint.rgb*(diffuseLight(n,shade,.964)+taskLight(i.world,n,n,1,.89,0));
                    half3 farTrunk=lerp(col,_Horizon.rgb*half3(.599,.717,.736),
                        saturate((dist-42.)/_Watershed.z)*(.43+.46*_Climate.z));
                    return half4(lerp(farTrunk,air(col,dist,i.world.y),max(_Season.z,_Climate.w*.799)),1);
                }
                half4 leaf=foliage(i.uv);
                half nearClip=saturate((1.272-dist)*1.402);
                clip(leaf.a-max(.363,nearClip*1.09));
                half3 albedo=leaf.rgb*i.tint.rgb;
                if(i.uv.y>1.5)albedo=neutral(albedo,.163)*.836;
                half deciduous=saturate((i.uv.x-.487)*33);
                half amber=saturate(_Season.w-1)*deciduous;
                half3 autumn=half3(1.83,1.023,.491)*VALUE(albedo);
                if(i.uv.y<1.5&&i.uv.x>.749&&_Season.w<1.5)
                    albedo=lerp(albedo,VALUE(albedo)*half3(.783,1.086,.427),.659);
                albedo=lerp(albedo,autumn,amber*.632);
                half tip=saturate(i.tint.a*2.19-1.126);
                half rime=_Season.x*(.28+.72*tip)*(.37+.6*abs(n.y))*smoothstep(.017,.29,VALUE(leaf.rgb));
                albedo=lerp(albedo,half3(.688,.702,.713),rime*.897);
                albedo*=1.-.176*_Climate.w;
                half v=dot(_Solar.xyz,n);
                half3 light=half3(.304,.367,.406)*_Daylight.a+(.246+.653*abs(v))*_Daylight.rgb*lerp(.132,1.,shade);
                half3 col=albedo*(light+taskLight(i.world,n,n,1,.537,.27));
                half back=saturate(dot(normalize(i.world-_WorldSpaceCameraPos),_Solar.xyz));
                col+=albedo*half3(1.16,1.05,.62)*pow(back,5)*.691*shade*(1-.78*_BlueHour.x);
                half mist=saturate((dist-42.)/_Watershed.z)*(.43+.46*_Climate.z);
                col=lerp(col,_Horizon.rgb*half3(.599,.717,.736),mist);
                col=lerp(col,air(col,dist,i.world.y),max(_Season.z,_Climate.w*.799));
                return half4(col,saturate((leaf.a-.092)*1.39));
            }
            ENDHLSL
        }
        Pass
        {
            Name "BoughShadow"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment shadow
            half4 shadow(V i):SV_Target {if(i.tint.a>.253)clip(foliage(i.uv).a-.44h);return 0;}
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ZTest LEqual ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment DepthFragment
            float DepthFragment(V i):SV_Target
            {
                if(i.tint.a>.253)clip(foliage(i.uv).a-.44h);
                return i.pos.z;
            }
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment NormalsFragment
            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/PackNormalsTexture.hlsl"
            half4 NormalsFragment(V i):SV_Target
            {
                if(i.tint.a>.253)clip(foliage(i.uv).a-.44h);
                return half4(PackNormalWSToTexture(normalize(i.n)),0);
            }
            ENDHLSL
        }
    }
}
