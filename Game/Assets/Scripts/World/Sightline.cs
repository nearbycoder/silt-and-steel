using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

namespace Silt
{
    // Keep one renderer, one pivot, and one set of collision shapes. Change
    // only the display mesh. A longer lens keeps the original further out.
    public sealed partial class ModelBank
    {
        sealed class Casting
        {
            public MeshFilter holder;
            public MeshRenderer renderer;
            public Mesh close, distant;
            public float limit;
            public ShadowCastingMode shadow;
            public bool low;
            public void Select(Vector3 at,float scale)
            {
                if(!holder.gameObject.activeInHierarchy||holder.gameObject.layer==Turntable.Layer)return;
                float reach=scale*limit;
                float gap=renderer.bounds.SqrDistance(at);
                bool change=gap>reach*reach*(low?.854f:1.133f);
                if(change==low)return;
                low=change;
                holder.sharedMesh=low?distant:close;
                renderer.shadowCastingMode=low&&limit>22?ShadowCastingMode.Off:shadow;
            }
        }
        readonly Dictionary<Mesh,Mesh> rough=new Dictionary<Mesh,Mesh>();
        readonly List<Casting> castings=new List<Casting>();
        void ReadCastings()
        {
            var asset=Resources.Load<TextAsset>("Art/Distance");
            using(var r=new BinaryReader(new MemoryStream(asset.bytes)))
            {
                if(new string(r.ReadChars(4))!="SS04")throw new InvalidDataException("Distance format");
                int count=r.ReadInt32();
                for(int i=0;i<count;i++){
                    Node view=ReadNode(r);
                    int point=view.name.IndexOf('.');
                    var source=point<0?forms[view.name]:Find(forms[view.name.Substring(0,point)],view.name.Substring(point+1));
                    if(source==null||source.cloth||!source.mesh)throw new InvalidDataException("Missing master "+view.name);
                    if(!view.name.StartsWith("Stone")&&!view.name.StartsWith("Boulder")&&
                       !view.name.StartsWith("Bluff")&&!view.name.StartsWith("Talus")&&view.name!="Snag")
                        view.mesh.UploadMeshData(true);
                    rough.Add(source.mesh,view.mesh);
                }
            }
            Resources.UnloadAsset(asset);
        }
        internal Mesh LongView(Mesh original)=>rough.TryGetValue(original,out var reduced)?reduced:original;
        internal void ShowPart(Transform at,Mesh master,Material finish,bool shadow)
        {
            var renderer=Show(at,master,finish,shadow);
            if(!rough.TryGetValue(master,out Mesh reduced))return;
            bool staff=master.name=="Chest"||master.name=="Head"||master.name=="FootL"||master.name=="FootR";
            float width=master.bounds.size.magnitude;
            castings.Add(new Casting{
                holder=at.GetComponent<MeshFilter>(),renderer=renderer,close=master,distant=reduced,
                limit=staff?(master.name=="Head"?6.9f:5.75f):Clamp(4.14f*width,8.1f,38.7f),
                shadow=renderer.shadowCastingMode
            });
        }
        internal void SelectDistance(Vector3 camera,float scale)
        {
            for(int i=castings.Count-1;i>=0;i--){
                Casting item=castings[i];
                if(item.holder)item.Select(camera,scale);
                else castings.RemoveAt(i);
            }
        }
    }
}
