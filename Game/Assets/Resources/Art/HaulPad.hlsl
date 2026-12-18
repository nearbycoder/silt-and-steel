#ifndef SILT_PAD_INCLUDED
#define SILT_PAD_INCLUDED
float4 _Runout;
float _Ruts;
float2 truckRoad(float2 p)
{
    float2 delta=p-_Runout.xy;
    return float2(dot(delta,_Runout.zw*float2(1,-1)),dot(delta,_Runout.wz));
}
float vergeDistance(float2 p)
{
    float2 q=float2(p.x,p.y-clamp(p.y,-12.4,2.86));
    return length(q);
}
#endif
