Shader "Basin/Launder"
{
    Properties { _Spray("Mist", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent+1" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "BasinLight.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float _Spray;
            CBUFFER_END
            TEXTURE2D(_GravelNormal); SAMPLER(sampler_GravelNormal);
            float4 _Headwater;
            struct A { float4 p:POSITION; half3 n:NORMAL; half4 c:COLOR; };
            struct V { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 p:TEXCOORD1; half3 n:TEXCOORD2; half3 jet:TEXCOORD3; };
            V vert(A v)
            {
                V o;
                o.p=v.p.xyz;o.jet=v.c.rgb;
                float ripple=sin(v.p.z*61.2+v.p.x*33.+_Headwater.x*17.8)+.61*sin(v.p.x*48.-v.p.z*46.1-_Headwater.x*33.);
                v.p.y+=(_Spray>.5?.0012:.0037)*ripple*_Headwater.y;
                o.world=TransformObjectToWorld(v.p.xyz);
                o.pos=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(v.n);
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 ray=_WorldSpaceCameraPos-i.world;
                float dist=length(ray);
                half3 eye=ray/max(.01,dist);
                float t=_Headwater.x;
                half shade=sunVisibility(i.world);
                if(_Spray>.5)
                {
                    float u=i.jet.x*2.-1, fall=i.jet.y;
                    float clock=t*3.11+i.jet.z*11.3;
                    float2 a=float2(u,fall-clock);
                    float jitter=.062*sin(clock*8.42+u*12.1+fall*3.11);
                    a.x+=jitter*(.08+fall);
                    float2 fine=MAP(_GravelNormal,a*float2(.193,.161)).rg;
                    float2 stream=MAP(_ScreeNormal,a*float2(.177,.021)).rg;
                    float spread=abs(a.x);
                    float core=(1.-smoothstep(.082,.326+.271*fall,spread))*.143;
                    float fan=(1.-smoothstep(.18,.95,spread))*smoothstep(.86,1.269,.76*fine.g+1.3*stream.r);
                    float beads=smoothstep(.552,.869,fine.r)*smoothstep(.04,.394,fall);
                    float opacity=(core+fan*.329+beads*.38)*saturate((1.-fall)*12.);
                    half3 mist=half3(.646,.724,.718)*(.34*_Daylight.a+.64*shade);
                    return half4(air(mist,dist,i.world.y),opacity*_Headwater.z);
                }
                float2 p=float2(i.p.x,i.p.z+i.p.y*.807);
                float2 flow=float2(.047*sin(9.82*p.y+2.44*t),t*1.26);
                float2 grit=MAP(_GravelNormal,(p+flow)*float2(.842,.594)).rg*2-1;
                float2 wake=MAP(_ScreeNormal,(p+flow*.56)*float2(1.66,2.128)).rg*2-1;
                float white=abs(grit.y)+abs(wake.x)*.78+1-abs(i.n.y);
                half foam=smoothstep(.302,.952,white);
                foam+=.34*smoothstep(.44,.84,abs(grit.x)+abs(wake.y)*.66)*saturate(1.3-foam);
                foam=lerp(foam,.26,smoothstep(8,26,dist));
                half3 change=TransformObjectToWorldDir(half3(grit.x*.366+wake.y*.288,.11,grit.y*.409+wake.x*.215),false);
                half3 n=normalize(i.n+change*(1-smoothstep(7,28,dist)*.73));
                half3 refl=environment(reflect(-eye,n),.157);
                half3 wet=lerp(half3(.041,.082,.079),half3(.109,.077,.034),_Headwater.w);
                half edge=1-abs(dot(n,eye));
                half3 color=lerp(wet*(_Daylight.a+.28),refl,.131+edge*edge*edge*.681);
                color=lerp(color,half3(.584,.624,.603)*(_Daylight.a*.47+.51*shade),foam);
                color+=sunGlint(n,eye,.119,shade);
                return half4(air(finishStock(color),dist,i.world.y),
                             saturate((.356+foam*.671+edge*.131)*(.146+.854*_Headwater.z)));
            }
            ENDHLSL
        }
    }
}
