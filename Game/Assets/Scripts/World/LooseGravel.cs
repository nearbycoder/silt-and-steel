using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // One height field per source mesh. Both heaps can move or change scale
    // without recooking a collider. Sample the upper envelope of the original
    // triangles once, including the larger cobbles embedded in the gravel.
    internal sealed class LooseGravel
    {
        const int Half=96,Size=2*Half+1;
        const float Density=30;
        readonly float[] bed=new float[Size*Size];

        public LooseGravel(Mesh heap)
        {
            var points=heap.vertices;
            var triangles=heap.triangles;
            var raw=new float[Size*Size];
            for(int i=0;i<points.Length;i++)
            {
                points[i].x=points[i].x*Density+Half;
                points[i].z=points[i].z*Density+Half;
            }
            for(int i=0;i<triangles.Length;i+=3)
            {
                var a=points[triangles[i]];
                var b=points[triangles[i+1]];
                var c=points[triangles[i+2]];
                if(Max(a.y,Max(b.y,c.y))<=0)continue;
                float x1=b.x-a.x,x2=c.x-a.x,z1=b.z-a.z,z2=c.z-a.z;
                float d=x1*z2-x2*z1;
                if(Abs(d)<.00001f)continue;
                int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),xN=Min(Size-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                int z0=Max(0,CeilToInt(Min(a.z,Min(b.z,c.z)))),zN=Min(Size-1,FloorToInt(Max(a.z,Max(b.z,c.z))));
                for(int z=z0;z<=zN;z++)for(int x=x0;x<=xN;x++)
                {
                    float u=((x-a.x)*z2-(z-a.z)*x2)/d;
                    float v=((z-a.z)*x1-(x-a.x)*z1)/d;
                    if(u<-.00001f||v<-.00001f||u+v>1.00001f)continue;
                    int q=z*Size+x;
                    raw[q]=Max(raw[q],a.y+(b.y-a.y)*u+(c.y-a.y)*v);
                }
            }
            // A boot or a pneumatic tire spreads the load over several stones.
            // Suppress single-point peaks without flattening the crest.
            for(int z=3;z<Size-3;z++)for(int x=3;x<Size-3;x++){
                float h=0,total=0;
                for(int j=-3;j<=3;j++)for(int i=-3;i<=3;i++){
                    float weight=Max(0,14-i*i-j*j);
                    h+=raw[(z+j)*Size+x+i]*weight;total+=weight;
                }
                bed[z*Size+x]=h/total;
            }
        }
        public float Surface(Transform t,Vector3 p,float level)
        {
            if(!t||!t.gameObject.activeSelf)return level;
            var origin=t.position;
            if(Abs(origin.x-p.x)>6||Abs(origin.z-p.z)>6)return level;
            var q=t.InverseTransformPoint(p);
            float height=Height(q.x,q.z);
            return height>.001f?Max(level,origin.y+height*t.lossyScale.y):level;
        }
        public float Height(float localX,float localZ)
        {
            float u=Half+localX*Density,v=Half+localZ*Density;
            if(u<0||u>=Size-1||v<0||v>=Size-1)return 0;
            int x=(int)u,z=(int)v,i=z*Size+x;
            return Lerp(Lerp(bed[i],bed[i+1],u-x),Lerp(bed[i+Size],bed[i+Size+1],u-x),v-z);
        }
    }
}
