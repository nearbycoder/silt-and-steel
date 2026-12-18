Shader "Basin/Prints"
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
            float4 _TrackArea;
            struct A {float3 p:POSITION;float2 uv:TEXCOORD0;};
            struct B {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float tool:TEXCOORD1;};
            B vert(A v){
                B o;
                float2 p=(v.p.xy-_TrackArea.xy)*(_TrackArea.z*2);
                #if UNITY_UV_STARTS_AT_TOP
                    p.y*=-1;
                #endif
                o.pos=float4(p,.5,1);
                o.uv=v.uv;
                o.tool=v.p.z;
                return o;
            }
            half4 frag(B i):SV_Target
            {
                float x=i.uv.x,y=i.uv.y;
                half pigment=0;
                if(i.tool>2.5){
                    x*=i.tool<3.5?1:-1;
                    half toe=(y-.65)*1.95;
                    half heel=(y-.21)*4.21;
                    half arch=1.-smoothstep(.75,1.03,min(dot(float2(1.168*x,toe),float2(1.168*x,toe)),
                        dot(float2(x*1.32,heel),float2(x*1.32,heel))));
                    half rib=smoothstep(-.17,.19,sin((y*7.8+abs(x)*.271)*6.283185));
                    pigment=arch*(.48+.51*rib);
                }else{
                    half a=abs(x);
                    half edge=1-smoothstep(.691,.994,a);
                    float bias=x<0?.43:0;
                    float t=frac(y/.16+bias-.461*a);
                    float lug=1-smoothstep(.186,.29,abs(t-.5));
                    half seam=smoothstep(.051,.132,a);
                    half teeth=1-smoothstep(.356,.471,abs(a-.504));
                    if(i.tool<1.5)pigment=(.251+.681*lug*seam)*edge*teeth;
                    else{
                        float groove=1-smoothstep(.064,.134,abs(a-.328));
                        float s=frac(y/.12+bias-.214*a);
                        float block=1-smoothstep(.288,.448,abs(s-.51));
                        pigment=(.65*block*groove+.29)*edge;
                    }
                }
                return half4(pigment.xxx,1);
            }
            ENDHLSL
        }
    }
}
