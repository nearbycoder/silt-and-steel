Shader "Basin/Daybreak"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderPipeline"="UniversalPipeline" "RenderType"="Background" }
        Pass
        {
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "BasinLight.hlsl"
            struct V { float4 pos:SV_POSITION; float3 ray:TEXCOORD0; };
            V vert(float4 v:POSITION)
            {
                V o; o.ray=TransformObjectToWorld(v.xyz)-_WorldSpaceCameraPos;
                o.pos=TransformWorldToHClip(_WorldSpaceCameraPos+o.ray);
                return o;
            }
            half4 frag(V i):SV_Target {return half4(finishStock(daySky(normalize(i.ray),.1)),1);}
            ENDHLSL
        }
    }
}
