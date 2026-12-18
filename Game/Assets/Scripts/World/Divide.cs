using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
namespace Silt
{
    public sealed partial class Valley
    {
        void BuildRange()
        {
            range=ModelBank.Empty("Divide",root);
            var rock=new Material(Resources.Load<Shader>("Art/Divide"));
            for(int layer=0;layer<3;layer++) Ridge(layer,rock);
        }

        // Annuli overlap the edge of the playable land. Continuous ridged noise warps
        // each spur across successive elevations. Indexed normals keep the skyline
        // smooth while the slope shader resolves the scree and the broken snowline.
        static float Crag(float x,float y)
        {
            float h=0, a=.56f, weight=1;
            for(int k=0;k<6;k++)
            {
                float n=1-Abs(Noise(x,y)*2-1);
                n*=n*weight;
                weight=Clamp01(n*1.84f+.07f);
                h+=n*a;a*=.51f;
                float nx=x*1.58f-y*1.07f;
                y=y*1.58f+x*1.07f+13.45f;x=nx+37.98f;
            }
            return h;
        }
        void Ridge(int layer,Material mat)
        {
            int rows=small?34:63, spokes=small?565:1051;
            var verts=new Vector3[spokes*(rows+1)];
            var colors=new Color32[verts.Length];
            var ix=new int[spokes*rows*6];int count=0;
            float inside=layer==0?153:layer==1?421:770;
            float span=layer==0?479:layer==1?847:1503;
            float summit=layer==0?60:layer==1?165:385;
            float seed=17.52f+53.07f*layer;
            for(int k=0;k<spokes;k++)
            {
                float angle=k*2*PI/spokes;
                float x=Cos(angle),z=Sin(angle);
                float crest=Noise(x*3.16f,z*3.16f+seed);
                float line=.61f+.16f*(Noise(x*4.7f,z*4.7f+seed)-.5f);
                for(int j=0;j<=rows;j++)
                {
                    int v=k*(rows+1)+j;
                    float t=j/(float)rows;
                    float radius=inside+span*t;
                    float u=x*4.151f+z*t*1.13f+seed;
                    float w=z*4.151f-x*t*1.13f+seed;
                    float ridge=Crag(u+t*2.95f,w+3.046f*t);
                    float height=1-Pow(Abs(t-line)*1.97f,1.29f);
                    float h=height*(.37f+.56f*crest+ridge*.378f)+.054f*ridge-.19f;
                    h+=.012f*(Noise(x*57+t*6,z*57+seed)-.5f);
                    if(j==0||j==rows)h=-.48f;
                    verts[v]=new Vector3(radius*x,h*summit,radius*z);
                    colors[v]=new Color(Clamp01((h-.2f)*1.55f),ridge,crest,layer*.5f);
                    if(j==rows)continue;
                    int b=((k+1)%spokes)*(rows+1)+j;
                    ix[count++]=v;ix[count++]=b;ix[count++]=b+1;
                    ix[count++]=v;ix[count++]=b+1;ix[count++]=v+1;
                }
            }
            var mesh=new Mesh {name="Glacial range",indexFormat=verts.Length>65534?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.vertices=verts;mesh.colors32=colors;mesh.triangles=ix;
            mesh.RecalculateNormals();
            // Compute normals over the full circle first. Each sector includes
            // both end spokes so its silhouette and light agree at every join.
            var smooth=mesh.normals;
            UnityEngine.Object.Destroy(mesh);
            const int slices=12;
            int stride=rows+1;
            for(int s=0;s<slices;s++)
            {
                int first=s*spokes/slices,stop=(s+1)*spokes/slices;
                int n=(stop-first+1)*stride;
                T[] Slice<T>(T[] source)
                {
                    var copy=new T[n];
                    int take=Min(n,source.Length-first*stride);
                    Array.Copy(source,first*stride,copy,0,take);
                    if(take<n)Array.Copy(source,0,copy,take,n-take);
                    return copy;
                }
                var faces=new int[(stop-first)*rows*6];
                for(int i=0;i<faces.Length;i++)
                {
                    int vertex=ix[first*rows*6+i]-first*stride;
                    faces[i]=vertex<0?vertex+verts.Length:vertex;
                }
                var section=new Mesh {name="Glacial range"};
                section.vertices=Slice(verts);section.normals=Slice(smooth);
                section.colors32=Slice(colors);section.triangles=faces;
                section.UploadMeshData(true);
                ModelBank.Show(ModelBank.Empty("Ridge "+layer,range),section,mat,false);
            }
        }
    }
}
