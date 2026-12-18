Shader "Basin/ShopFloor"
{
    Properties
    {
        _Plan("Layout",Vector)=(0,0,1,.1)
        _Stock("Dimensions",Vector)=(1,1,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Name "Reference plane"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "BasinLight.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Plan, _Stock;
            CBUFFER_END
            struct Vertex {float4 pos:SV_POSITION;float3 world:TEXCOORD0;};
            Vertex vert(float4 position:POSITION)
            {
                Vertex o;
                o.world=TransformObjectToWorld(position.xyz);
                o.pos=TransformWorldToHClip(o.world);
                return o;
            }
            float grid(float2 uv,float weight)
            {
                float2 width=max(.0001,fwidth(uv));
                float2 gap=abs(frac(uv+.5)-.5)/width;
                float fade=1-smoothstep(.19,.49,max(width.x,width.y));
                return (1-smoothstep(.0,weight,min(gap.x,gap.y)))*fade;
            }
            float scribe(float x,float w){return saturate(w-abs(x)/max(.0001,fwidth(x)));}
            half4 frag(Vertex i):SV_Target
            {
                float2 q=i.world.xz-_Plan.xy;
                float2 unit=q/_Plan.z;
                float radius=length(unit);
                float mask=1-smoothstep(.53,1.32,radius);
                float2 uv=q/_Plan.w;
                float lines=.205*grid(uv,.96)+.071*grid(uv*5,.83);
                float inset=scribe(radius-.468,1.18)+.53*scribe(radius-.484,1.06);
                float degree=atan2(unit.y,unit.x)*57.29578;
                float tick=abs(frac(degree*.2+.5)-.5);
                float segment=smoothstep(.97,.994,cos(degree*.20943951));
                float ruled=step(.468,radius)*step(radius,.481+segment*.019);
                float ticks=ruled*scribe(tick,1.36+segment);
                half3 light=half3(.229,.432,.471);
                half3 paper=lerp(half3(.0075,.019,.024),half3(.035,.088,.096),exp2(-radius*radius*2.91));
                paper+=light*(lines+.21*inset+.55*ticks)*mask;
                float2 delta=q/(_Stock.xy*.63+_Plan.z*.064);
                float contact=exp2(-dot(delta,delta)*2.77);
                half shade=sunVisibility(i.world);
                paper*=lerp(.515,1,shade)*(1-.67*contact);
                return half4(paper,1);
            }
            ENDHLSL
        }
        UsePass "Basin/PayRock/DepthOnly"
        UsePass "Basin/PayRock/DepthNormals"
    }
}
