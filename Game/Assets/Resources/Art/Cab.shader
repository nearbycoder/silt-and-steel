Shader "Basin/Cab"
{
    Properties {
        _Cull("Face culling", Float)=2
        _Bow("Curved windscreen", Float)=0
        _CabLayer("Cab layer", Float)=0
        _Dial("Load computer", 2D)="black" {}
        _Load("Load, capture, machine, stock", Vector)=(0,0,1,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent+9" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Cull [_Cull] ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "BasinLight.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _Load;
                float _CabLayer, _Bow;
            CBUFFER_END
            #include "RainGlass.hlsl"
            TEXTURE2D(_Dial); SAMPLER(sampler_Dial);
            TEXTURE2D(_LocalSurvey); SAMPLER(sampler_LocalSurvey);
            TEXTURE2D(_RearScreen); SAMPLER(sampler_RearScreen);
            float4 _CabFix;
            float _LiveMirrors;
            struct Input { float4 p:POSITION; half3 n:NORMAL; };
            struct Output { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 local:TEXCOORD1; half3 n:TEXCOORD2; };
            Output vert(Input v){
                Output o; o.p=TransformObjectToWorld(v.p.xyz);
                o.pos=TransformWorldToHClip(o.p);o.local=v.p.xyz;o.n=TransformObjectToWorldNormal(v.n);
                return o;
            }
            half4 frag(Output i):SV_Target
            {
                float3 ray=_WorldSpaceCameraPos.xyz-i.p;
                float dist=length(ray);
                half3 v=ray/max(.001,dist),n=normalize(i.n);
                if(_CabLayer>2.5)
                {
                    // Rebuild the two screen axes from the authored faceplate tilt.
                    float2 q=float2(dot(i.local,float3(.945519,0,-.325568)),
                                    dot(i.local,float3(.095189,.956305,.276443)));
                    float2 px=float2(256,320)+q*float2(3160.494,-3160.494);
                    float2 grid=(px-float2(36,180))/float2(83,136);
                    float2 cell=frac(grid);
                    float digit=floor(clamp(grid.x,0,3));
                    float pow10=exp2((3-digit)*3.321928);
                    float mass=floor(min(9999,_Load.x)+.5);
                    float glyph=fmod(floor(mass/pow10+.00001),10);
                    float2 page=(float2(6+glyph*50,757)+cell*float2(50,97));
                    float2 uv=px/float2(512,1024);
                    half3 plate=MAP(_Dial,float2(uv.x,1-uv.y)).rgb;
                    float2 symbol=page/float2(512,1024);
                    float2 deriv=grid*float2(50.0/512.0,-97.0/1024.0);
                    half3 lcd=SAMPLE_TEXTURE2D_GRAD(_Dial,sampler_Dial,float2(symbol.x,1-symbol.y),ddx(deriv),ddy(deriv)).rgb;
                    if(grid.x>=0&&grid.y>=0&&grid.x<4&&grid.y<1&&(mass>=pow10||digit>=3))plate=lcd;
                    float2 bar=(px-float2(162,373))/float2(328,86);
                    float val=bar.y<1?_Load.y:bar.y<2?_Load.z:_Load.w;
                    if(bar.x>=0&&bar.x<=val&&bar.y>=0&&bar.y<3&&frac(bar.y)<.535)
                    {
                        half3 tint=bar.y>=2?half3(.93,.505,.069):
                            (bar.y>=1&&_Load.z<.28)?half3(.925,.08,.035):half3(.192,.835,.583);
                        plate=lerp(plate,tint,smoothstep(.006,.11,frac(bar.x*10)));
                    }
                    return half4(plate*.86+half3(.006,.009,.009),1);
                }
                if(_CabLayer>1.5)
                {
                    // The survey office and the in-dash receiver use the same georeferenced sheet.
                    float2 p=i.local.xy;
                    float2 uv=_CabFix.xy+p*float2(.594,.503);
                    half3 terrain=MAP(_LocalSurvey,saturate(uv)).rgb;
                    half3 map=lerp(half3(.025,.047,.046),terrain*half3(.344,.521,.423),.79);
                    half2 grid=abs(frac(uv*float2(21,24.8))-.5);
                    map+=step(.488,max(grid.x,grid.y))*.041;
                    float2 pointer=float2(dot(p,_CabFix.wz*float2(1,-1)),dot(p,_CabFix.zw));
                    half dart=step(abs(pointer.x),(.019-pointer.y)*.41)*step(-.009-abs(pointer.x)*.6,pointer.y);
                    half3 col=lerp(map,half3(.013,.014,.012),1-smoothstep(.016,.023,length(p)));
                    col=lerp(col,half3(.985,.443,.031),dart);
                    return half4(col,1);
                }
                if(_CabLayer<.5&&dot(n,v)<0)return wetInside(i.local,TransformWorldToObjectNormal(n),i.pos,dist);
                half3 reflection=environment(reflect(-v,n),.014);
                if(_CabLayer>.5)
                {
                    bool center=abs(i.local.x)<.7;
                    float side=sign(i.local.x);
                    float2 uv=center? (float2(.5,.51)+float2(i.local.x*2.69,(i.local.y-1.885)*6.65)):
                        (float2(.5+side*.343,.447)+float2((i.local.x-side*1.149)*1.631,(i.local.y-1.466)*4.173));
                    half3 back=MAP(_RearScreen,saturate(uv)).rgb;
                    return half4(lerp(reflection,back*half3(.789,.856,.917),_LiveMirrors),1);
                }
                float2 q=float2(i.local.x+i.local.z,i.local.y);
                half dirt=saturate(4.3*VALUE(MAP(_Dirt,q*.49).rgb)-.326);
                half edge=1-abs(dot(n,v));
                half fresnel=edge*edge*edge*edge;
                half3 glass=reflection*half3(.44,.574,.63);
                glass+=half3(.048,.038,.023)*dirt+sunGlint(n,v,.056,1);
                return half4(air(finishStock(glass),dist,i.p.y),saturate(.49+.337*fresnel+.133*dirt));
            }
            ENDHLSL
        }
    }
}
