Shader "Basin/River"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #include "BasinLight.hlsl"
            TEXTURE2D(_BankReflection); SAMPLER(sampler_BankReflection);
            TEXTURE2D(_GravelNormal); SAMPLER(sampler_GravelNormal);
            float _HasMirror;
            float4 _Boots, _Frame, _SamplePan;
            float hash(float2 p)
            {
                float3 q=frac(p.xyx*float3(.1031,.103,.0973));
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            struct A { float4 v:POSITION; half4 c:COLOR; };
            struct V { float4 pos:SV_POSITION; float3 p:TEXCOORD0; half4 c:TEXCOORD1; float4 screen:TEXCOORD2; };
            V vert(A v) {
                V o; o.p=TransformObjectToWorld(v.v.xyz);o.pos=TransformWorldToHClip(o.p);
                o.c=v.c;o.screen=ComputeScreenPos(o.pos);return o;
            }
            half4 frag(V i):SV_Target
            {
                float3 delta=_WorldSpaceCameraPos-i.p;
                float dist=length(delta);
                half3 v=delta/max(.001,dist);
                float2 p=i.p.xz;
                float t=_Watershed.x;
                // Two bands of capillary ripples on top of the slower current.
                half openChannel=step(.15h,i.c.a);
                float2 flow=float2(.075*sin(p.y*.19)+.08*t,t*.575)*lerp(.048,1.,openChannel);
                float2 wind=float2(.027*t,-t*.091);
                float2 wave=(p+flow)*float2(.194,.394);
                float2 s1=MAP(_ScreeNormal,wave).rg*2-1;
                float2 s2=MAP(_GravelNormal,(p+flow*.49+wind)*float2(.249,.661)).rg*2-1;
                float2 tangents=(s1*.178+s2*.099)*(1+_Season.y*.92+_Climate.w*.53);
                // Cross-current eddies survive the high mip levels at a grazing
                // angle. Twist the sample frame so no crest spans both banks.
                float2 turn=float2(p.x*.812+p.y*.558,p.y*.812-p.x*.558);
                float2 broad=MAP(_ScreeNormal,turn*float2(.0571,.0843)+flow.yx*float2(.031,.043)+wind*.376).rg*2-1;
                float2 eddy=MAP(_GravelNormal,turn.yx*float2(.0853,.1151)-wind*.53+broad*.046).rg*2-1;
                tangents+=lerp(.43,1.,openChannel)*(.109*broad+.084*eddy);
                tangents*=lerp(.316,1.,openChannel);
                float2 r=p-_Boots.xy;
                float width=length(r);
                float ring=sin((width-t*.356)*32.66);
                half wading=saturate(.72-_Frame.z);
                tangents+=r/max(.15,width)*ring*(.061*saturate(1.-width*.89))*wading;
                float2 scoop=p-_SamplePan.xy;
                float span=length(scoop);
                half charge=saturate(1.-span*1.63)*_SamplePan.z;
                tangents+=scoop/max(.042,span)*sin(span*46.-_SamplePan.w*47.12)*charge*.172;
                float storm=0.;
                if(_Climate.w>.015&&dist<34)
                {
                    for(int j=0;j<2;j++)
                    {
                        float2 cell=p*(2.13+j*.729)+float2(j*12.,.17*t);
                        float seed=hash(floor(cell)+j);
                        float drop=t*(1.86+seed*.678)+47.*seed;
                        float tick=frac(drop);
                        float2 offset=frac(cell)-.5+.495*(frac(float2(seed*716.4,seed*241.67)+floor(drop)*float2(.377,.563))-.5);
                        float radius=length(offset);
                        float ring=radius-.236*tick;
                        float ripple=cos(133.*ring)*(1.-smoothstep(.0,.051,abs(ring)))*(1-tick);
                        storm+=max(0.,ripple);
                        tangents+=offset/max(.014,radius)*(.181*_Climate.w*ripple);
                    }
                }
                tangents*=1.-.69*smoothstep(6,71,dist);
                half3 n=normalize(half3(tangents.x,1,tangents.y));
                half rim=1-saturate(dot(n,v));
                half fresnel=.095+rim*rim*rim*rim*.91;
                half3 incident=reflect(-v,n);
                float2 uv=i.screen.xy/i.screen.w;
                uv.y=1-uv.y;
                uv+=tangents*.131;
                float border=smoothstep(0,.036,min(min(uv.x,uv.y),min(1.-uv.x,1.-uv.y)));
                half4 reflected=MAP(_BankReflection,saturate(uv));
                half3 backdrop=environment(incident,.096);
                half3 reflection=lerp(backdrop,reflected.rgb,border*(_HasMirror>1.5?reflected.a:_HasMirror));
                half shade=sunVisibility(i.p);
                half3 bed=pow(max(i.c.rgb,.001),2.13)*half3(.58,1.015,1.18);
                half3 scatter=half3(.037,.095,.087)*(.23+.77*shade)*_Daylight.a;
                half3 water=lerp(bed*.64,scatter,i.c.a*.67);
                half3 col=lerp(water,reflection*half3(.875,.978,.98),fresnel);
                // Occlusion and a displaced meniscus around waders. A separate
                // small lobe follows the edge as the pan takes on water.
                float2 local=float2(dot(r,float2(_Frame.y,-_Frame.x)),dot(r,_Frame.xy));
                half knees=wading*(1-smoothstep(.083,.619,length(local*float2(1.13,.739))));
                col*=1.-knees*.347-charge*.177;
                col+=saturate(ring-.84)*knees*.051*shade;
                half sun=pow(saturate(dot(incident,(half3)_Solar.xyz)),788);
                col+=_Daylight.rgb*(sun*1.16*shade);
                col+=saturate(s2.y-.86)*.12*shade;
                half shore=(1.-smoothstep(.45,.916,i.c.a))*smoothstep(.27,.608,i.c.a);
                half crest=smoothstep(.43,.681,s1.y+s2.x*.483+sin(p.y*6.15+t*1.9)*.144);
                half foam=saturate(.79*charge+.442*shore+.331*wading*saturate(1.-width*1.66));
                col=lerp(col,half3(.773,.831,.786)*_Daylight.a,saturate(foam*crest+storm*.137*_Climate.w));
                return half4(air(finishStock(col),dist,i.p.y),saturate(i.c.a*.903+.077+fresnel*.431));
            }
            ENDHLSL
        }
    }
}
