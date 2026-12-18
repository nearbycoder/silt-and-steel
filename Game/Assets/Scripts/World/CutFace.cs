using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // One deformable instance per active cut. Derive the exposed surface from recorded
    // cubic metres so that revisiting a partially worked bench restores the same profile.
    public sealed class CutFace
    {
        readonly Vector3[] bed, current;
        readonly Mesh surface;
        readonly float[] bite;
        readonly Operation game;
        float previous=-1;
        public CutFace(ModelBank art,Operation g,Transform mount,Vector3 at,float size,bool loader)
        {
            game=g;
            var t=ModelBank.Empty("Working face",mount);
            t.localPosition=at+new Vector3(0,-.037f,(loader?6.23f:4.88f)*size);
            t.localScale=new Vector3(size, size*(.96f+.16f*g.Cut+.019f*g.Face),size);
            surface=Object.Instantiate(art.MeshOf("CutBank"));
            surface.name="Alluvial bank";
            bed=surface.vertices;
            var shade=Stratigraphy.Till(g.Face);
            var colors=surface.colors32;
            for(int i=0;i<colors.Length;i++){
                Color c=colors[i];
                var p=bed[i];
                float line=p.y+.091f*Sin(.77f*p.x+1.14f*p.z)+.043f*Sin(4.26f*p.x-.749f*p.z);
                float high=Clamp01(.5f+(line-.96f)*.8f);
                float bedrock=1-.23f*Clamp01((.67f-line)*2);
                float raw=1+.118f*Sin(11.6f*line+.5f*Cos(.53f*p.x));
                float chroma=Lerp(.946f,.585f,high);
                colors[i]=new Color(c.r*Sqrt(Lerp(1,shade.x,chroma)*bedrock*raw),
                    c.g*Sqrt(Lerp(1,shade.y,chroma)*bedrock*raw),
                    c.b*Sqrt(Lerp(1,shade.z,chroma)*bedrock*raw),c.a);
            }
            surface.colors32=colors;
            current=new Vector3[bed.Length];bite=new float[bed.Length];
            for(int i=0;i<bed.Length;i++)
            {
                Vector3 p=bed[i];
                float width=loader?2.33f:1.76f;
                float throat=1-SmoothStep(0,1,InverseLerp(width*.39f,width,Abs(p.x)));
                float margin=1-SmoothStep(0,1,InverseLerp(-.1f,3.77f,p.z));
                bite[i]=Clamp01(.15f+.68f*throat+.17f*margin);
            }
            surface.MarkDynamic();
            ModelBank.Show(t,surface,art.paint);
            Refresh();
        }
        public void Refresh()
        {
            float p=(float)game.Progress;
            if(Abs(p-previous)<.0018f)return;
            previous=p;
            for(int i=0;i<bed.Length;i++)
            {
                Vector3 v=bed[i];
                float r=bite[i]*p;
                // The throat recedes first. A low ribbon of gravel remains available for overtime.
                v.y=Min(0,v.y)+Max(0,v.y)*(1-.82f*r);
                v.z+=r*Clamp01((3.33f-v.z)*.314f)*1.87f;
                current[i]=v;
            }
            surface.vertices=current;
            surface.RecalculateNormals();surface.RecalculateBounds();
        }
        public void Dispose()=>Object.Destroy(surface);
    }
}
