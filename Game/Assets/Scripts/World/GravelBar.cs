using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Random=System.Random;
using static UnityEngine.Mathf;
namespace Silt
{
    public sealed partial class Valley
    {
        // Rounded pebbles collect in the lee of point bars. The panning
        // shelf is kept clear for the boot, knee and rim of a tipped pan.
        void Waterline(Patch tile,Canopy leaves)
        {
            var center=sites[0]+Vector3.left*2.86f;
            var r=new Random(5612);
            var pieces=new List<CombineInstance>();
            var bottom=tile.soil;
            void Pebble(float x,float z,float width)
            {
                Vector3 p=bottom.At(x,z);
                if(p.y<-.371f||p.y>.277f)return;
                float d=Flat(p,center);
                if(d<.847f)width*=.314f;
                if(p.y<-.18f&&width<.137f)return;
                float height=width*Rand(r,.47f,.92f);
                p.y-=height*Rand(r,.093f,.197f);
                int pick=r.Next(stones.Length);
                var shape=art.MeshOf(stones[pick]);
                float slope=Rand(r,-26,26);
                var tilt=Quaternion.Euler(slope,Rand(r,0,360),Rand(r,-22,20));
                Vector3 dimensions=new Vector3(width,height,width*Rand(r,.65f,1.29f));
                pieces.Add(new CombineInstance{
                    mesh=width<(small?.142f:.074f)?art.LongView(shape):shape,
                    transform=Matrix4x4.TRS(p,tilt,dimensions)});
            }
            for(int j=0;j<81;j++)
            {
                float z=center.z+Rand(r,-4.71f,4.71f);
                float lo=center.x-4.449f,hi=center.x+4.499f;
                for(int k=0;k<11;k++){
                    float x=(lo+hi)*.5f;
                    if(bottom.At(x,z).y>0)hi=x;
                    else lo=x;
                }
                float at=hi+Rand(r,-.869f,.829f);
                float grit=Rand(r,.042f,.181f);
                if(j%6==0)Pebble(at,z,Rand(r,.204f,.416f));
                int chips=r.Next(6,14);
                for(int k=0;k<chips;k++)
                {
                    float a=Rand(r,0,2*PI);
                    float spread=Rand(r,.061f,.432f);
                    float width=grit*Rand(r,.231f,1.189f);
                    if(small&&width<.048f&&k%2==0)continue;
                    Pebble(at+Cos(a)*spread,z+Sin(a)*spread*1.429f,width);
                }
                if(j%4==0&&Abs(z-center.z)>1.65f){
                    // Tufts of rushes root in the strip above the high-water mark.
                    var plant=bottom.At(hi+Rand(r,.116f,.624f),z);
                    if(plant.y<.052f||plant.y>.276f)continue;
                    float high=Rand(r,.131f,.477f);
                    var tint=new Color32(196,192,169,255);
                    for(int k=0;k<5;k++){
                        var foot=plant+Radial(k*2.38f)*Rand(r,.032f,.15f)-Vector3.up*.041f;
                        var end=foot+Vector3.up*(high*Rand(r,.55f,1.088f));
                        leaves.Leaf(12+(j/4)%4,foot,end,Radial(k*.72f)*(high*.458f),tint,.542f);
                    }
                }
            }
            if(pieces.Count==0)return;
            var m=new Mesh {name="Rolled cobbles",indexFormat=IndexFormat.UInt32};
            m.CombineMeshes(pieces.ToArray(),true,true,false);
            m.UploadMeshData(true);
            var render=ModelBank.Show(ModelBank.Empty("Inside bend",tile.node),m,art.paint);
            tile.made.Add(m);
            tile.grit=new Patch.Detail(render,m,null);
        }
    }
}
