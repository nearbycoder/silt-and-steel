Shader "Basin/Underside"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZTest Always ZWrite Off Cull Off
            Blend One One
            BlendOp Max
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _SeatLayer;
            struct A {float3 p:POSITION;};
            struct B {float4 pos:SV_POSITION;float height:TEXCOORD0;};
            B vert(A i)
            {
                B o;
                float3 p=TransformObjectToWorld(i.p);
                o.pos=float4(p.xz*2,.5,1);
                #if UNITY_UV_STARTS_AT_TOP
                    o.pos.y*=-1;
                #endif
                o.height=p.y;
                return o;
            }
            half4 frag(B i):SV_Target
            {
                // Max blending selects the underside, with a soft roll-off
                // under a chassis and a tight dark core where a shoe lands.
                return _SeatLayer*saturate(exp2(-1.57*max(0,i.height)));
            }
            ENDHLSL
        }
    }
}
