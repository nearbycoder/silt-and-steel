Shader "Basin/Divide"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+50" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "BasinLight.hlsl"
            struct A {float4 p:POSITION;float3 n:NORMAL;half4 c:COLOR;};
            struct B {float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 c:TEXCOORD2;};
            B vert(A i)
            {
                B o;o.p=i.p.xyz;o.pos=TransformObjectToHClip(i.p.xyz);o.n=i.n;o.c=i.c;return o;
            }
            half4 frag(B i):SV_Target
            {
                float2 uv=i.p.xz*float2(.0163,.0147)+i.p.y*float2(.003,.0126);
                half3 stone=MAP(_Scree,uv).rgb;
                half3 ledge=MAP(_ScreeNormal,uv).rgb*2-1;
                half grains=VALUE(MAP(_Dirt,uv*1.91).rgb);
                half textureHeight=VALUE(stone)*1.7+grains*1.8;
                half3 n=normalize(i.n+half3(ledge.x,ledge.z*.29,ledge.y)*.41);
                half layer=i.c.a;
                half altitude=i.c.r;
                half snow=smoothstep(.68,.864,altitude*.414+layer*.186+n.y*.234+textureHeight*.332+ledge.x*.116);
                snow*=smoothstep(.46,.94,layer)*smoothstep(.125,.32,altitude);
                half forest=saturate(1.25-layer*.52-altitude*1.63+.39*grains);
                half3 albedo=lerp(half3(.156,.151,.14),half3(.025,.047,.037),forest);
                albedo*=clamp(.4+textureHeight*1.14,.53,1.51);
                albedo=lerp(albedo,half3(.725,.771,.813)*(.76+textureHeight*.27),snow);
                half facing=dot(n,_Solar.xyz);
                half3 col=albedo*(half3(.219,.293,.361)*_Daylight.a+_Daylight.rgb*(.04+saturate(facing)*.87));
                float dist=length(i.p);
                float fog=saturate(.142+layer*.137+dist*.000224-i.p.y*.000602+_Climate.z*.577);
                half3 haze=lerp(_Horizon.rgb*half3(.68,.747,.803),_Horizon.rgb,.72*layer);
                return half4(finishStock(lerp(col,haze,fog)),1);
            }
            ENDHLSL
        }
        UsePass "Basin/PayRock/DepthOnly"
        UsePass "Basin/PayRock/DepthNormals"
    }
}
