Shader "Basin/Weather"
{
    SubShader
    {
        Tags { "Queue"="Transparent+8" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "BasinLight.hlsl"
            struct A {float3 p:POSITION;half4 c:COLOR;float4 uv:TEXCOORD0;};
            struct V {float4 p:SV_POSITION;half4 c:COLOR;float4 uv:TEXCOORD0;float3 at:TEXCOORD1;};
            V vert(A a)
            {
                V o;o.at=a.p;
                o.p=TransformWorldToHClip(a.p);
                o.c=a.c;o.uv=a.uv;
                return o;
            }
            half4 frag(V i):SV_Target
            {
                float2 q=i.uv.xy;
                half a=i.c.a;
                float kind=i.uv.z;
                float seed=i.uv.w;
                half3 color=i.c.rgb;
                float depth=distance(i.at,_WorldSpaceCameraPos);
                if(kind<.5) // A moving drop integrated over the shutter.
                {
                    half streak=(1-smoothstep(.026,.925,abs(q.x)))*(1-smoothstep(.414,1.,abs(q.y)));
                    a*=streak;
                }
                else if(kind<1.5) // Aspen blades twisting in the crosswind.
                {
                    half shape=abs(q.x)-.523*(1-q.y*q.y)*(1-q.y*.334);
                    clip(-shape);
                    color*=lerp(.691,1.086,step(0,q.x))+(.148-.426*abs(q.x));
                }
                else if(kind<2.5) // Sunlit fines over tyres and working gravel.
                {
                    float2 uv=q*.173+float2(seed,seed*.14);
                    half breakup=VALUE(MAP(_Dirt,uv).rgb);
                    half relief=VALUE(MAP(_Scree,q*.246+seed*.83).rgb);
                    half thickness=1.-smoothstep(.018,.927,dot(q,q)+.33*relief-.66*breakup);
                    a*=thickness*thickness*saturate(.257+breakup*3.18+1.38*relief);
                    color*=.76+.231*q.y+breakup*1.21;
                    color*=.612*_Daylight.a+.417*_Daylight.rgb;
                }
                else
                {
                    half droplet=saturate(1-dot(q,q));
                    a*=droplet*1.27;
                    color*=min(1,.867+.466*droplet);
                }
                a*=smoothstep(.33,1.31,depth);
                return half4(air(color,depth,i.at.y),saturate(a));
            }
            ENDHLSL
        }
    }
}
