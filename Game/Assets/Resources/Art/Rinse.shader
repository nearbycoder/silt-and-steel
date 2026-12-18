Shader "Basin/Rinse"
{
    Properties { _Rinse("Phase, eddy, cloud, bonus",Vector)=(0,0,1,0) }
    SubShader
    {
        Tags { "Queue"="Transparent+4" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "BasinLight.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Rinse;
            CBUFFER_END
            TEXTURE2D(_GravelNormal); SAMPLER(sampler_GravelNormal);
            struct A { float4 p:POSITION; half4 c:COLOR; };
            struct V { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 p:TEXCOORD1; half4 c:COLOR; };
            V vert(A v)
            {
                V o;o.p=v.p.xyz;o.c=v.c;o.world=TransformObjectToWorld(v.p.xyz);
                o.pos=TransformWorldToHClip(o.world);return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 ray=_WorldSpaceCameraPos-i.world;
                float dist=length(ray);
                half3 eye=ray/max(.01,dist);
                float2 uv=i.p.xz;
                float t=_Rinse.x;
                float a=_Rinse.y*4;
                float2 p=uv*cos(a)+float2(uv.y,-uv.x)*sin(a);
                float2 waves=MAP(_GravelNormal,p*2.142+float2(t*.388,-t*.751)).xy*2-1;
                float2 chop=MAP(_ScreeNormal,(uv+float2(t*.167,-t*.42))*4.46).xy*2-1;
                // The thin overflow follows the lip before it falls. Preserve
                // the sloping surface in the highlights on that sheet.
                float3 face=cross(ddy(i.world),ddx(i.world));
                float3 baseNormal=face*rsqrt(max(dot(face,face),1.e-22));
                baseNormal*=dot(baseNormal,eye)<0?-1:1;
                half3 n=lerp(half3(0,1,0),baseNormal,.19+.77*i.c.g);
                n=normalize(n+half3(waves.x*.298+chop.y*.149,.026,waves.y*.301+chop.x*.138));
                float edge=1-saturate(dot(eye,n));
                float lace=abs(chop.r)*.39+abs(waves.g)*.284+abs(chop.g*waves.r)*.318;
                half froth=smoothstep(.238,.69,i.c.g+lace);
                half rim=(1-smoothstep(.08,.74,saturate(3*i.c.b)))*.31;
                froth=max(froth,rim*smoothstep(.082,.22,lace));
                half3 refl=environment(reflect(-eye,n),.083);
                half3 water=lerp(half3(.044,.112,.109),half3(.128,.081,.032),i.c.r*.94);
                half3 col=lerp(water,refl,.224+edge*edge*.713);
                half wisp=smoothstep(.392,.71,abs(waves.r-waves.g*.32)+chop.y*.51);
                col+=wisp*wisp*half3(.51,.63,.67)*_Daylight.a;
                col=lerp(col,half3(.659,.698,.663),froth*.563);
                col+=sunGlint(n,eye,.074,1)*.281;
                float opacity=.107+i.c.b*.16+i.c.r*.179+edge*.246+froth*.594+wisp*.139;
                return half4(air(finishStock(col),dist,i.world.y),saturate(opacity)*i.c.a);
            }
            ENDHLSL
        }
    }
}
