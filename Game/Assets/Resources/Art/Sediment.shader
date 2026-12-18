Shader "Basin/Sediment"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" "RenderType"="Opaque" }
        Pass
        {
            Name "Ground"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "BasinLight.hlsl"
            #include "HaulPad.hlsl"
            TEXTURE2D(_Shingle); SAMPLER(sampler_Shingle);
            TEXTURE2D(_ShingleNormal); SAMPLER(sampler_ShingleNormal);
            TEXTURE2D(_Bench); SAMPLER(sampler_Bench);
            TEXTURE2D(_BenchNormal); SAMPLER(sampler_BenchNormal);
            TEXTURE2D(_Gravel); SAMPLER(sampler_Gravel);
            TEXTURE2D(_GravelNormal); SAMPLER(sampler_GravelNormal);
            TEXTURE2D(_Roadway); SAMPLER(sampler_Roadway);
            TEXTURE2D(_RoadwayNormal); SAMPLER(sampler_RoadwayNormal);
            TEXTURE2D(_Tundra); SAMPLER(sampler_Tundra);
            TEXTURE2D(_TundraNormal); SAMPLER(sampler_TundraNormal);
            TEXTURE2D(_TrackMap); SAMPLER(sampler_TrackMap);
            float4 _TrackArea;
            TEXTURE2D(_YardMap); SAMPLER(sampler_YardMap);
            float4 _Boots, _HeelL, _HeelR, _FrontAxle, _RearAxle;
            float4 _SitePlan,_FrontBody,_BackBody,_CarrierBody;
            float _HubShade;
            struct A {float4 p:POSITION;float3 n:NORMAL;half4 c:COLOR;float2 uv:TEXCOORD0;float2 verge:TEXCOORD1;half4 mineral:TEXCOORD2;};
            struct B {float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 c:TEXCOORD2;float2 path:TEXCOORD3;half2 verge:TEXCOORD4;half4 mineral:TEXCOORD5;};
            B vert(A i)
            {
                B o; o.p=TransformObjectToWorld(i.p.xyz);o.pos=TransformWorldToHClip(o.p);
                o.n=i.n;o.c=i.c;o.path=i.uv;o.verge=i.verge;o.mineral=i.mineral;return o;
            }
            half contact(float2 p,float4 zone){
                float2 a=(p-zone.xy)*zone.zw;
                return zone.z>0 ? saturate(1-dot(a,a)):0;
            }
            half hub(float2 p,float4 pair){
                float4 v=p.xyxy-pair;
                float d=min(dot(v.xy,v.xy),dot(v.zw,v.zw));
                return saturate(1-d*4.21/max(.01,_HubShade));
            }
            half sole(float3 p,float4 foot){
                float3 d=(p-foot.xyz)*float3(4.52,5.73,4.52);
                return saturate(1-dot(d,d))*foot.w;
            }
            half4 contactMap(float2 delta,float lod)
            {
                return SAMPLE_TEXTURE2D_LOD(_YardMap,sampler_YardMap,delta+.5,lod);
            }
            half rolling(float2 p,float4 frame,int channel,float coarse)
            {
                float2 r=p-frame.xy;
                float2 local=float2(dot(r,frame.zw*float2(1,-1)),dot(r,frame.wz));
                half depth=0;
                UNITY_BRANCH if(dot(local,local)<.248)
                    depth=contactMap(local,3.84-coarse)[channel]*.32+
                          contactMap(local,5.61-coarse)[channel]*.33+
                          contactMap(local,6.914-coarse)[channel]*.288;
                return depth;
            }
            half yard(float2 p)
            {
                float2 q=(p-_SitePlan.xy)*_SitePlan.z;
                half result=0;
                UNITY_BRANCH if(_SitePlan.z>0&&max(abs(q.x),abs(q.y))<.5)
                {
                    float coarse=step(_SitePlan.w,.55);
                    result=contactMap(q,1.053-coarse).r*.283+
                           contactMap(q,2.91-coarse).r*.34+
                           contactMap(q,4.339-coarse).r*.293;
                    if(dot(_FrontBody.zw,_FrontBody.zw)>0){
                        result=max(result,rolling(p,_FrontBody,1,coarse));
                        result=max(result,rolling(p,_BackBody,2,coarse));
                    }
                    if(dot(_CarrierBody.zw,_CarrierBody.zw)>0)
                        result=max(result,rolling(p,_CarrierBody,3,coarse));
                }
                return result;
            }
            half4 frag(B i):SV_Target
            {
                if(_WorldSpaceCameraPos.y<-.01)clip(i.p.y-.008);
                float3 delta=_WorldSpaceCameraPos-i.p;
                float dist=length(delta);half3 view=delta/max(dist,.001);
                float2 p=i.p.xz;
                half macro=VALUE(MAP(_Dirt,p*.029).rgb);
                half sediment=VALUE(MAP(_Dirt,p*.24).rgb);
                float2 a=p*.24+float2(.5,.13);
                float2 b=i.path*.271+float2(.51,.09);
                float2 c=p*.337;
                float2 d=p*.146;
                half visible=smoothstep(.04,.34,i.p.y+.22*sediment);
                half3 shingle=lerp(MAP(_Gravel,a).rgb*1.74,MAP(_Bench,p*.244).rgb,visible*.77+.23);
                half3 track=lerp(neutral(MAP(_Roadway,b).rgb,.33)*1.17,MAP(_Bench,p*.276).rgb*.93,.39);
                // Two compacted bands and displaced gravel along the shoulder of each rut.
                float wander=.08*sin(i.path.y*.31)+.207*sin(i.path.y*.073)+.037*(sediment-.137);
                float lane=abs(i.path.x+wander)-.89;
                half groove=1-smoothstep(.164,.374,abs(lane)+sediment*.213);
                half brim=1-smoothstep(.013,.123,abs(abs(lane)-.317));
                half ribs=smoothstep(-.16,.57,cos(35.36*i.path.y+abs(lane)*22+(sediment-.095)*3.89));
                half wear=1-smoothstep(2.4,4.15,i.verge.x);
                track*=1.+wear*(.209*brim-groove*(.221+.186*ribs));
                half3 litter=MAP(_Tundra,c).rgb;
                half3 shale=MAP(_Shingle,d).rgb*1.493;
                half4 w=i.c;
                half wet=1-smoothstep(-.04,.375,i.p.y);
                half ruts=1-smoothstep(2.04,3.5,i.verge.x+(sediment-.116)*4.25);
                ruts*=1-i.verge.y*(1-groove)*.47;
                w.y=max(w.y,ruts);
                w.z*=1-.94*ruts;
                w.x=saturate(w.x*(1-ruts)+(.141-sediment)*2+.3*brim*wear);
                // Bias the blend by local relief, including stones that protrude into tire ruts.
                w+=half4(VALUE(shingle),VALUE(track),VALUE(litter),VALUE(shale))*.52;
                w=max(.004h,w-(max(max(w.r,w.g),max(w.b,w.a))-.34h));
                w*=rcp(dot(w,half4(1,1,1,1)));
                half greening=saturate(macro*4.73h-.013);
                half3 grass=lerp(half3(.446,.421,.309),half3(.167,.281,.222),greening);
                grass*=lerp(half3(1,1,1),half3(1.22,1.017,.671),saturate(_Season.w-1));
                half3 albedo=shingle*w.x*half3(.88,.828,.776)+track*w.y*half3(1.02,.978,.94)
                    +litter*w.z*grass+shale*w.w*.83;
                // The flood plain and the scarp share a survey. Rotate
                // the texture up near-vertical walls so ledges keep their
                // aggregate size instead of stretching into vertical smears.
                half3 faceBump=0;
                half exposure=saturate(i.mineral.a);
                UNITY_BRANCH if(exposure>.015)
                {
                    half3 weight=abs(i.n);
                    weight*=weight*weight;
                    weight/=max(.001,dot(weight,half3(1,1,1)));
                    float3 at=i.p*.144;
                    half3 split=MAP(_Shingle,at.zy).rgb*weight.x+shale*weight.y*.702+MAP(_Shingle,at.xy).rgb*weight.z;
                    half2 cutX=MAP(_ShingleNormal,at.zy).rg*2.-1.;
                    half2 cutZ=MAP(_ShingleNormal,at.xy).rg*2.-1.;
                    faceBump=exposure*(half3(0,cutX.y,cutX.x)*weight.x+half3(cutZ.x,cutZ.y,0)*weight.z);
                    float stratum=i.p.y+sin(p.x*.192+p.y*.11)*.89+.037*p.y+.51*macro+.62*VALUE(split);
                    half layers=.856+.091*sin(stratum*3.8)+.046*sin(stratum*21.7+VALUE(split)*5.66);
                    half veinWeight=1.-smoothstep(.056,.23,abs(frac(stratum*.292+.246)-.51));
                    half3 rock=split*layers*lerp(half3(1.422,1.271,1.145),half3(2.237,2.106,2.026),veinWeight);
                    half soil=VALUE(MAP(_Bench,p*.0743+i.p.y*.037).rgb);
                    half shelf=smoothstep(.019,.217,macro+.62*soil+.23*layers-.289);
                    rock*=lerp(half3(.736,.778,.811),half3(1.634,1.52,1.24),shelf);
                    albedo=lerp(albedo,rock,exposure*lerp(.96,.41,smoothstep(.314,.89,i.n.y)));
                }
                albedo*=1.+i.mineral.xyz*(1.-ruts*.824);
                // A separate lane under the stacker. Outer shoulders and
                // dual rear tracks extend as the truck backs up to the dump.
                float2 haulUV=truckRoad(p);
                half haulPrint=0;
                float2 haulGradient=0;
                UNITY_BRANCH if(dot(_Runout.zw,_Runout.zw)>.05&&abs(haulUV.x)<5&&abs(haulUV.y+4.75)<13)
                {
                    float edge=vergeDistance(haulUV);
                    half apron=1-smoothstep(2.04,4.835,edge+sediment*.96-.403*macro);
                    float crossRoad=abs(haulUV.x)+.023*(macro-.167);
                    float s=haulUV.y;
                    float back=1-smoothstep(.014,.378,abs(s+2.107+.5*_Ruts)-.5*_Ruts);
                    float fore=1-smoothstep(.014,.366,abs(s-2.107+.5*_Ruts)-.5*_Ruts);
                    float sideTyre=crossRoad-1.337;
                    float innerTyre=crossRoad-.777;
                    half outer=max(back,fore)*(1-smoothstep(.221,.332,abs(sideTyre)));
                    half inner=back*(1-smoothstep(.203,.291,abs(innerTyre)));
                    half rib=.616+.301*smoothstep(-.134,.499,cos(s*28.44+abs((inner>outer?innerTyre:sideTyre))*14.67));
                    haulPrint=(inner+outer)*rib;
                    half3 base=lerp(shingle,MAP(_Roadway,haulUV*.226).rgb,.632);
                    albedo=lerp(albedo,base*half3(1.094,1.017,.965)*(1-.44*haulPrint),apron);
                    float2 right=float2(_Runout.z,-_Runout.w);
                    haulGradient=(outer*sideTyre+inner*innerTyre)*sign(haulUV.x)*right*1.83;
                    ruts=max(ruts,haulPrint);
                }
                half dry=saturate(1-wet*.41-_Climate.w*.25);
                half stain=clamp(.72+macro*1.47+sediment*.89,.61,1.23);
                albedo*=dry*stain;
                half rimed=_Season.x*smoothstep(.013,.206,sediment+macro*.27-ruts*.053)*smoothstep(.13,.59,i.p.y);
                albedo=lerp(albedo,half3(.633,.651,.653)*(.679+sediment),rimed*.674);
                float2 mark=(p-_TrackArea.xy)*_TrackArea.z;
                half imprint=0;
                half2 compressed=0;
                UNITY_BRANCH if(_TrackArea.z>0&&max(abs(mark.x),abs(mark.y))<.5)
                {
                    half taper=1-smoothstep(.412,.498,max(abs(mark.x),abs(mark.y)));
                    float2 t=mark+.5;
                    half low=MAP(_TrackMap,t).r;
                    half2 ridge=half2(MAP(_TrackMap,t+float2(_TrackArea.w,0)).r,
                        MAP(_TrackMap,t+float2(0,_TrackArea.w)).r);
                    imprint=taper*low;
                    compressed=taper*(low-ridge);
                    albedo*=1-imprint*lerp(.509,.744,_Climate.w);
                }
                half2 gx=lerp(MAP(_GravelNormal,a).xy,MAP(_BenchNormal,p*.244).xy,visible*.77+.23)*w.x+MAP(_RoadwayNormal,b).xy*w.y
                    +MAP(_TundraNormal,c).xy*w.z+MAP(_ShingleNormal,d).xy*w.w;
                gx=gx*2-1;
                gx.x+=w.y*.226*sign(i.path.x+wander)*sign(lane)*brim*wear;
                gx+=compressed*.739+haulGradient;
                half low=sediment+.164*macro-.043*ruts-.026*groove*wear-.027*imprint;
                half puddle=_Climate.w*(1-smoothstep(.017,.067,low))*smoothstep(.948,.998,i.n.y);
                gx*=1.-.964*puddle;
                half3 n=normalize(i.n+faceBump*.709+half3(gx.x,0,gx.y)*(.81-.27*wet)*lerp(1.,i.n.y,exposure));
                half shade=sunVisibility(i.p);
                half underfoot=contact(p,_Boots)*.28+yard(p);
                underfoot+=.431*max(sole(i.p,_HeelL),sole(i.p,_HeelR));
                if(_HubShade>.04)underfoot+=.72*(hub(p,_FrontAxle)+hub(p,_RearAxle));
                half3 col=albedo*diffuseLight(n,shade,1-saturate(underfoot));
                col+=albedo*taskLight(i.p,n,view,.87-.44*wet-.21*_Climate.w,1-.67*saturate(underfoot),0);
                col+=sunGlint(n,view,.89-.51*wet-.22*_Climate.w,shade)*(.29+.71*wet);
                half fres=1-saturate(dot(n,view));
                half3 reflection=lerp(half3(.194,.199,.193),_Horizon.rgb,.68*shade);
                col=lerp(col,reflection,puddle*(.176+.663*fres*fres*fres));
                col+=_Climate.w*shade*(.022+.164*puddle)*fres*fres;
                col*=1-.325*saturate(underfoot);
                return half4(air(finishStock(col),dist,i.p.y),1);
            }
            ENDHLSL
        }
        UsePass "Basin/PayRock/ShadowCaster"
        UsePass "Basin/PayRock/DepthOnly"
        UsePass "Basin/PayRock/DepthNormals"
    }
}
