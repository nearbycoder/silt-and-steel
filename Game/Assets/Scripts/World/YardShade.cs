using UnityEngine;
using UnityEngine.Rendering;

namespace Silt
{
    // One projection per yard layout. Red holds the static structures and
    // crew. The other channels use the independent local frames of the two
    // loader halves and the hauler. They travel with all ten actual tires.
    sealed class YardShade
    {
        const float Span=60, TruckSpan=10;
        readonly Transform site,front,rear,haul;
        readonly Material print;
        readonly RenderTexture map;
        readonly Vector3 center;
        public bool dirty=true;
        public YardShade(Transform root,Rig loader,Transform carrier,bool fast)
        {
            site=root;front=loader?["House"];rear=loader?["Rear"];haul=carrier;
            center=root.TransformPoint(0,0,9.325f);
            int size=fast?512:1024;
            print=new Material(Resources.Load<Shader>("Art/Underside"));
            map=new RenderTexture(size,size,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear){
                name="Ground contact", wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear,
                useMipMap=true,autoGenerateMips=false
            };
        }
        void MakePrint()
        {
            if(!map.IsCreated())map.Create();
            var fixedSpace=Matrix4x4.Scale(new Vector3(1/Span,1,1/Span))*Matrix4x4.Translate(-center);
            var shrink=Matrix4x4.Scale(new Vector3(1/TruckSpan,1,1/TruckSpan));
            var bucket=front?front.Find("Lift"):null;
            using var draw=new CommandBuffer{name="Project skid and tread contact"};
            draw.SetRenderTarget(map);
            draw.ClearRenderTarget(false,true,Color.clear);
            // Skip moving payloads, the bucket linkage and the changing face.
            // They have their own geometry and directional shadows.
            void Stamp(Transform t,Matrix4x4 basis,int layer)
            {
                if(!t.gameObject.activeSelf||t==bucket)return;
                if(t==front||t==rear||t==haul){
                    layer=t==front?1:t==rear?2:3;
                    basis=shrink*t.worldToLocalMatrix;
                }
                else if(t!=site){
                    switch(t.name){
                        case "House":case "Gravity circuit":case "Working face":case "Tailings":
                        case "Oversize":case "Jets":case "Rill":case "Belt":case "ScreenPass":
                        case "Bed":case "Pulp":return;
                    }
                }
                if(t.TryGetComponent<MeshFilter>(out var item)&&item.sharedMesh&&item.sharedMesh.vertexCount>0){
                    Vector4 color=Vector4.zero;color[layer]=1;
                    draw.SetGlobalVector("_SeatLayer",color);
                    draw.DrawMesh(item.sharedMesh,basis*t.localToWorldMatrix,print,0,0);
                }
                for(int j=0;j<t.childCount;j++)Stamp(t.GetChild(j),basis,layer);
            }
            Stamp(site,fixedSpace,0);
            draw.GenerateMips(map);
            Graphics.ExecuteCommandBuffer(draw);
            dirty=false;
        }
        static Vector4 Frame(Transform t)
        {
            if(!t)return Vector4.zero;
            var f=t.forward/(TruckSpan*t.lossyScale.x);
            return new Vector4(t.position.x,t.position.z,f.z,f.x);
        }
        public void Bind()
        {
            if(dirty||!map.IsCreated())MakePrint();
            Shader.SetGlobalTexture("_YardMap",map);
            Shader.SetGlobalVector("_SitePlan",new Vector4(center.x,center.z,1/Span,map.width/1024f));
            Shader.SetGlobalVector("_FrontBody",Frame(front));
            Shader.SetGlobalVector("_BackBody",Frame(rear));
            Shader.SetGlobalVector("_CarrierBody",Frame(haul));
        }
        public void Dispose()
        {
            Shader.SetGlobalVector("_SitePlan",Vector4.zero);
            map.Release();Object.Destroy(map);Object.Destroy(print);
        }
    }
}
