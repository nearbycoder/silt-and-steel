#ifndef SILT_ASSAY_INCLUDED
#define SILT_ASSAY_INCLUDED
float _GoldShadow;

// The scale, jars and enamel pan sit on an old elm worktop. Their contact
// shadows are smaller than a texel in the outdoor cascade at this distance.
half benchContact(float2 p)
{
    float2 q=abs(p-float2(0,.01))-float2(.121,.146);
    half body=smoothstep(-.006,.034,length(max(0,q))+min(0,max(q.x,q.y)));
    half pan=smoothstep(.094,.138,distance(p,float2(.325,-.177)));
    float jars=min(distance(p,float2(.135,-.21))-.031,distance(p,float2(.055,-.221))-.027);
    jars=min(jars,distance(p,float2(-.136,-.209))-.014);
    return (.291+.709*min(body,pan))*(.5+.5*smoothstep(-.003,.012,jars));
}

half3 assayMetal(half kind,float3 q,half3 n,half3 v,half3 base,half shade,half ao)
{
    half3 r=reflect(-v,n);
    half3 reflected=environment(r,.18);
    half3 desk=half3(.229,.149,.086);
    // Broad highlights from the assay shed door, a warm task strip and the
    // dark wall behind it. Their bearing changes with the view and the tool.
    float up=smoothstep(-.11,.24,r.y);
    float bar=abs(r.x+.317*r.z+.13*r.y);
    float box=abs(r.z-.29*r.x-.544*r.y);
    float key=(1-smoothstep(.018,.263,bar))*up;
    float kick=(1-smoothstep(.013,.079,box))*up;
    half3 env=lerp(desk,lerp(reflected,half3(.114,.124,.143),.463),up);
    env+=half3(.95,.804,.623)*(.73*key+.32*kick);
    env*=.51+.49*smoothstep(.106,.32,abs(r.z-.42*r.x));
    half coat=.535+.465*ao;
    if(kind==114)
    {
        half3 light=.319+.717*saturate(dot(n,half3(-.267,.917,-.303)))+
            .379*saturate(dot(n,_Solar.xyz))*shade;
        half glint=pow(saturate(dot(r,half3(-.204,.804,-.558))),53);
        return (base*(light+.831*env)+half3(2.12,1.391,.46)*glint+
                sunGlint(n,v,.19,shade)*half3(1.62,1.161,.47))*coat;
    }
    float2 p=q.xz+float2(0,.022);
    float radius=length(p);
    float2 radial=p/max(.0001,radius);
    float ring=radius;
    float2 brush=p;
    if(kind==121)
    {
        radial=float2(1,0);
        brush=q.xz;
        ring=q.z;
    }
    float2 axis=float2(-radial.y,radial.x);
    half rub=VALUE(MAP(_Weathering,brush*1.53).rgb);
    half wear=VALUE(MAP(_Dirt,brush*3.27).rgb);
    half grain=VALUE(MAP(_Scree,float2(ring*11.382,brush.x*.48+brush.y*.861)).rgb);
    half fan=pow(saturate(1-abs(dot(axis,r.xz-.38*_Solar.xz))),3.6);
    half grooves=sin(ring*3841.)*.52+sin(ring*7911.)*.21;
    grooves*=1.-smoothstep(.00012,.00072,fwidth(ring));
    half polish=clamp(.69+.49*grain+.66*wear+.377*rub+.091*grooves,.64,1.31);
    half3 light=(.107+.074*saturate(n.y))*half3(.977,1,1.11);
    light+=env*(kind==118?.54:.84)+(.14+.67*fan)*half3(.813,.809,.77);
    if(kind==118)
    {
        float contact=1.-smoothstep(.039*_GoldShadow,.054*_GoldShadow+.0027,radius);
        half bounce=1-smoothstep(.037*_GoldShadow,.077*_GoldShadow+.0024,radius);
        light+=bounce*half3(.24,.11,.008);
        light*=(1-.89*contact)*(.63-.303*smoothstep(.057,.081,radius));
    }
    else if(kind==119)
        light*=.19+.81*smoothstep(.071,.123,radius);
    else if(kind==117)
        light*=.49+.51*smoothstep(.099,.12,q.y);
    else if(kind==121)
        light*=.83+.17*smoothstep(.013,.123,q.x);
    return (light*base*polish+sunGlint(n,v,.33,shade)*.41)*coat;
}
#endif
