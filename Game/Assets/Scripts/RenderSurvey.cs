#if SILT_QA
using System.IO;
using UnityEngine;

namespace Silt
{
    public partial class ClaimGame
    {
        // Main-view bounds in the QA player. Does not include the shadow atlas,
        // reflected view, individual submesh batches, or interface geometry.
        void CountSurfaces(string shotName)
        {
            if(Flag("-cost")!="1")return;
            var planes=GeometryUtility.CalculateFrustumPlanes(eye);
            using var file=File.CreateText(Path.Combine(output,shotName+".tsv"));
            file.WriteLine("root\tnode\tmesh\ttriangles\tdistance\twidth\tinView\tcasts");
            int count=0,tri=0;
            foreach(var r in FindObjectsByType<Renderer>()){
                if(!r.enabled||r.forceRenderingOff||!r.gameObject.activeInHierarchy)continue;
                if(r.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly||
                   (eye.cullingMask&(1<<r.gameObject.layer))==0)continue;
                var mesh=r is SkinnedMeshRenderer skin?skin.sharedMesh:r.GetComponent<MeshFilter>()?.sharedMesh;
                if(!mesh)continue;
                int n=0;
                for(int i=0;i<mesh.subMeshCount;i++)n+=(int)mesh.GetIndexCount(i)/3;
                bool visible=GeometryUtility.TestPlanesAABB(planes,r.bounds);
                int lit=r.shadowCastingMode==UnityEngine.Rendering.ShadowCastingMode.Off?0:1;
                if(visible){count++;tri+=n;}
                var d=Mathf.Sqrt(r.bounds.SqrDistance(eye.transform.position));
                file.WriteLine($"{r.transform.root.name}\t{r.name}\t{mesh.name}\t{n}\t{d:F1}\t{r.bounds.size.magnitude:F1}\t{(visible?1:0)}\t{lit}");
            }
            Debug.Log($"[Surfaces] {shotName} / {count} objects / {tri} triangles.");
        }
    }
}
#endif
