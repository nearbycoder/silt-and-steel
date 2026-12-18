using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
namespace Silt
{
    // A small rolling map of the last physical contacts. The mask follows the
    // operator in whole metres. Stamps stay in world space on an uneven bank.
    sealed class Impressions
    {
        struct Stroke
        {
            public Vector2 centre,right;
            public float distance;
        }
        readonly Stroke[] previous=new Stroke[4];
        readonly Vector3[] vertices;
        readonly Vector2[] coords;
        readonly int[] faces;
        readonly bool light;
        readonly Mesh sole;
        readonly Material stamp;
        readonly RenderTexture map;
        readonly CommandBuffer batch;
        readonly float span;
        readonly int capacity;
        Vector2 centre;
        float gait;
        int cursor,filled;
        bool connected,walking,dirty;
        public Impressions(bool lite)
        {
            light=lite;
            span=lite?28:40;
            int grid=lite?768:1536;
            capacity=lite?824:1712;
            vertices=new Vector3[4*capacity];
            coords=new Vector2[4*capacity];
            faces=new int[6*capacity];
            for(int i=0;i<capacity;i++)
            {
                int a=i*4,f=i*6;
                faces[f]=a;faces[f+1]=a+1;faces[f+2]=a+2;
                faces[f+3]=a;faces[f+4]=a+2;faces[f+5]=a+3;
            }
            sole=new Mesh{name="Tyre and sole contact"};
            sole.MarkDynamic();
            sole.vertices=vertices;sole.uv=coords;
            sole.triangles=faces;
            stamp=new Material(Resources.Load<Shader>("Art/Prints"));
            var format=SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8)?RenderTextureFormat.R8:RenderTextureFormat.ARGB32;
            map=new RenderTexture(grid,grid,0,format,RenderTextureReadWrite.Linear);
            map.name="Recent spoor";map.wrapMode=TextureWrapMode.Clamp;map.filterMode=FilterMode.Bilinear;
            map.Create();
            batch=new CommandBuffer{name="Stamp loam"};
            Clear();
        }
        public void Clear()
        {
            cursor=filled=0;connected=walking=dirty=false;
            Shader.SetGlobalVector("_TrackArea",Vector4.zero);
        }
        void Add(Stroke a,Stroke b,float tool)
        {
            int i=(cursor%capacity)*4;
            cursor=(cursor+1)%capacity;
            filled=Min(capacity,filled+1);
            Vector3 V(Vector2 p)=>new Vector3(p.x,p.y,tool);
            vertices[i]=V(a.centre-a.right);
            vertices[i+1]=V(a.centre+a.right);
            vertices[i+2]=V(b.centre+b.right);
            vertices[i+3]=V(b.centre-b.right);
            coords[i]=new Vector2(-1,a.distance);
            coords[i+1]=new Vector2(1,a.distance);
            coords[i+2]=new Vector2(1,b.distance);
            coords[i+3]=new Vector2(-1,b.distance);
            dirty=true;
        }
        static Vector2 Plane(Vector3 at)=>new Vector2(at.x,at.z);
        public void Wheel(Chassis axles,bool bike,float velocity)
        {
            walking=false;
            for(int j=0;j<4;j++)
            {
                Vector2 p=Plane(axles.Hub(j));
                var prior=previous[j];
                float d=(p-prior.centre).magnitude;
                bool link=connected&&d<7.46f;
                if(link&&d<(light?.184f:.114f))continue;
                float nextDistance=link?prior.distance+Sign(velocity)*d:0;
                var mark=new Stroke{centre=p,right=Plane(axles.Across(j)).normalized*(bike?.174f:.22f),
                    distance=nextDistance};
                if(link&&!Access.OnDeck(p.x,p.y)&&!Access.OnDeck(prior.centre.x,prior.centre.y))
                    Add(prior,mark,bike?1:2);
                // Keep the sub-centimetre phase even after several kilometres.
                mark.distance=Repeat(nextDistance,14.4f);
                previous[j]=mark;
            }
            connected=true;
        }
        public void Step(Rig miner,float phase,bool moving)
        {
            connected=false;
            if(moving&&walking){
                for(int i=0;i<2;i++){
                    // Both gaits have the sole flat from phase .09 to .21.
                    float heel=i==0?.123f:.623f;
                    if(Repeat(heel-gait,1)>=Repeat(phase-gait,1))continue;
                    var boot=miner[i==0?"FootL":"FootR"];
                    Vector2 p=Plane(boot.TransformPoint(0,-.111f,.066f));
                    if(Access.OnDeck(p.x,p.y))continue;
                    var side=Plane(boot.right).normalized;
                    var fwd=new Vector2(-side.y,side.x)*.173f;
                    Add(new Stroke{centre=p-fwd,right=side*.085f,distance=0},
                        new Stroke{centre=p+fwd,right=side*.085f,distance=1},i==0?3:4);
                }
            }
            gait=phase;walking=moving;
        }
        public void Render(Vector3 position)
        {
            if(filled==0)return;
            var p=Plane(position);
            if(!dirty&&(p-centre).sqrMagnitude<9)return;
            if(dirty){
                sole.vertices=vertices;sole.uv=coords;
                sole.SetIndices(faces,0,filled*6,MeshTopology.Triangles,0,false);
                dirty=false;
            }
            centre=new Vector2(Round(p.x),Round(p.y));
            var area=new Vector4(centre.x,centre.y,1/span,1f/map.width);
            Shader.SetGlobalVector("_TrackArea",area);
            Shader.SetGlobalTexture("_TrackMap",map);
            batch.Clear();
            batch.SetRenderTarget(map);
            batch.ClearRenderTarget(false,true,Color.clear);
            batch.DrawMesh(sole,Matrix4x4.identity,stamp,0,0);
            Graphics.ExecuteCommandBuffer(batch);
        }
        public void Dispose()
        {
            Shader.SetGlobalVector("_TrackArea",Vector4.zero);
            batch.Dispose();map.Release();
            Object.Destroy(map);Object.Destroy(stamp);Object.Destroy(sole);
        }
    }
}
