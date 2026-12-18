Shader "Basin/PressInk"
{
    Properties { _MainTex ("Print",2D)="white" {} }
    SubShader
    {
        Pass
        {
            ZTest Always Cull Off ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            struct Attributes {float4 p:POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;};
            struct Fragment {float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 c:COLOR;};
            Fragment vert(Attributes v){
                Fragment o;
                o.p=TransformObjectToHClip(v.p.xyz);o.uv=v.uv;o.c=v.c;
                return o;
            }
            half4 frag(Fragment i):SV_Target {
                return SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv)*i.c;
            }
            ENDHLSL
        }
    }
}
