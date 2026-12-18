#if SILT_QA
using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public sealed partial class Valley
    {
        internal Transform Camp(int site)=>camps[site];
    }
    public partial class ClaimGame
    {
        // Measure where actual triangle surfaces share space. Bounds alone include
        // the empty space under conveyors, porches and booms. Sampling is confined
        // to the QA player and leaves the render meshes and PhysX state intact.
        sealed class Clearance
        {
            const float Pitch=.082f;
            readonly Dictionary<int,int> cells=new Dictionary<int,int>();
            readonly HashSet<int> points=new HashSet<int>();
            readonly List<string> names=new List<string>();
            readonly Dictionary<int,(int n,Vector3 at)> hits=new Dictionary<int,(int,Vector3)>();
            readonly List<Vector3> corners=new List<Vector3>();
            readonly List<int> indices=new List<int>();
            readonly Matrix4x4 local;
            public int samples;
            int fixedCount;
            public void Lock()
            {
                fixedCount=names.Count;
                hits.Clear();
            }
            public void Next()
            {
                hits.Clear();
                names.RemoveRange(fixedCount,names.Count-fixedCount);
            }
            public Clearance(Transform root){local=root.worldToLocalMatrix;}
            void Add(Vector3 p)
            {
                if(p.y<.063f||p.y>9)return;
                int key=(RoundToInt(p.x/Pitch)+512)*1048576+(RoundToInt(p.z/Pitch)+512)*1024+RoundToInt(p.y/Pitch);
                points.Add(key);
            }
            public void Shape(string id,Transform root,Transform skip=null,bool recursive=true)
            {
                points.Clear();
                foreach(var part in root.GetComponentsInChildren<Renderer>())
                {
                    if((!recursive&&part.transform!=root)||(skip&&part.transform.IsChildOf(skip)))continue;
                    Mesh mesh;
                    if(part is SkinnedMeshRenderer cloth)
                    {
                        mesh=new Mesh();
                        cloth.BakeMesh(mesh);
                    }
                    else if(part.TryGetComponent<MeshFilter>(out var filter)&&filter.sharedMesh&&filter.sharedMesh.isReadable)
                        mesh=filter.sharedMesh;
                    else continue;
                    var m=local*part.transform.localToWorldMatrix;
                    mesh.GetVertices(corners);
                    for(int i=0;i<corners.Count;i++)
                    {
                        var v=m.MultiplyPoint3x4(corners[i]);corners[i]=v;Add(v);
                    }
                    for(int sub=0;sub<mesh.subMeshCount;sub++)
                    {
                        mesh.GetTriangles(indices,sub);
                        for(int i=0;i<indices.Count;i+=3)
                        {
                            var a=corners[indices[i]];
                            var b=corners[indices[i+1]]-a;
                            var c=corners[indices[i+2]]-a;
                            float largest=Max(b.sqrMagnitude,c.sqrMagnitude);
                            if(largest<Pitch*Pitch)continue;
                            int steps=CeilToInt(Sqrt(largest)/Pitch);
                            b/=steps;c/=steps;
                            for(int u=0;u<=steps;u++)
                                for(int v=0;v<=steps-u;v++)Add(a+u*b+v*c);
                        }
                    }
                    if(part is SkinnedMeshRenderer)DestroyImmediate(mesh);
                }
                int serial=names.Count;
                names.Add(id);samples+=points.Count;
                foreach(int key in points)
                {
                    if(!cells.TryGetValue(key,out int match)){
                        if(fixedCount==0)cells.Add(key,serial);
                        continue;
                    }
                    int pair=serial*1024+match;
                    hits.TryGetValue(pair,out var joint);
                    var pos=new Vector3((key>>20)-512,key&1023,((key>>10)&1023)-512)*Pitch;
                    hits[pair]=(joint.n+1,joint.at+pos);
                }
            }
            public int Report(string stamp,StreamWriter report)
            {
                int conflicts=0;
                foreach(var e in hits)
                {
                    string a=names[e.Key%1024],b=names[e.Key/1024];
                    int n=e.Value.n;
                    var p=e.Value.at/n;
                    report.WriteLine(FormattableString.Invariant($"{stamp},{a},{b},{n},{p.x:F2},{p.y:F2},{p.z:F2}"));
                    if(n<=5)continue;
                    if((a=="Crate"&&b=="Crate")||(a=="Fence"&&b=="Fence")||
                       (a=="Active"&&b=="Working face"))continue;
                    conflicts++;
                }
                return conflicts;
            }
            public void Plan(string path)
            {
                using var paper=new StreamWriter(path);
                var keys="ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789@#";
                char[,] tile=new char[101,65];
                foreach(var pair in cells)
                {
                    if((pair.Key&1023)*Pitch>2.17f)continue;
                    int i=RoundToInt(((pair.Key>>20)-512)*Pitch*2)+52;
                    int j=RoundToInt((((pair.Key>>10)&1023)-512)*Pitch*2)+4;
                    if(i<0||i>100||j<0||j>64)continue;
                    tile[i,j]=keys[pair.Value%keys.Length];
                }
                for(int j=60;j>=0;j--){
                    paper.Write(((j-4)/2f).ToString("F1").PadLeft(4)+" ");
                    for(int i=0;i<=100;i++)
                        paper.Write(tile[i,j]==0?(i==52?'|':j==4?'-':(i%10==2&&j%10==4?'+':' ')):tile[i,j]);
                    paper.WriteLine();
                }
                for(int i=0;i<names.Count;i++)paper.Write(keys[i%keys.Length]+" "+names[i]+", ");
            }
        }
        void SlewTest()
        {
            int measured=0,flags=0;
            using var report=new StreamWriter(Path.Combine(output,"swing.csv"));
            report.WriteLine("site,digger,plant,phase,fixed,moving,cells,x,y,z");
            foreach(var schedule in new[]{(3,4),(4,4),(5,6),(6,16),(7,5),(7,16),(8,6),(9,9),(10,11),
                       (11,8),(12,10),(13,12),(14,13),(15,14),(16,16),(16,4),(16,2)})
            {
                var(dig,wash)=schedule;
                pit.Dispose();
                game=new Operation{Face=4,Lease=4,Tool=dig,Plant=wash,Hands=12,Marks=18,AutoWork=true};
                for(int j=0;j<Mods.Length;j++)game.Upgrades[j]=Min(3,Mods[j].Max);
                for(int j=0;j<game.Hands;j++)game.Roles[j]=(int)Team[j].Rate;
                pit=new Pit(art,game,fast);
                var stage=new Clearance(pit.root);
                var plant=pit.plant.root;
                stage.Shape("Throat",pit.plant["Throat"]);
                stage.Shape("Frame",plant,pit.plant["Throat"]);
                for(int j=0;j<game.Hands;j++)stage.Shape("Crew"+j,pit.Worker(j));
                foreach(Transform attachment in pit.root)
                    if(attachment.name=="Tank"||attachment.name=="LightTower"||attachment.name=="FieldPump")stage.Shape(attachment.name,attachment);
                stage.Lock();
                var parts=pit.rig.root.GetComponentsInChildren<MeshFilter>();
                for(int j=0;j<=60;j++){
                    float t=j/60f;
                    stage.Next();game.Phase=t;pit.PhysicsStep(0,false);
                    foreach(var part in parts)stage.Shape(part.name,part.transform,null,false);
                    flags+=stage.Report(FormattableString.Invariant($"4,{dig},{wash},{t:F3}"),report);
                    measured++;
                }
            }
            Debug.Log($"[Slew] {measured} poses with {flags} possible contacts.");
            if(Flag("-curves")==null)Expect(flags==0,"equipment collision during swing");
        }
        void YardTest()
        {
            int contacts=0,sampled=0,total=0;
            using(var report=new StreamWriter(Path.Combine(output,"clearance.csv")))
            {
                report.WriteLine("site,digger,plant,pose,object,other,cells,x,y,z");
                foreach(var caseId in new[]{(4,16,16),(6,16,11),(0,4,4),(1,7,5),(3,5,6),(8,9,9),(7,1,1),(0,2,2),(2,3,3),(3,12,10),(12,10,8),
                    (0,16,16),(1,16,16),(2,16,16),(3,16,16),(5,16,16),(7,16,16),(8,16,16),(9,16,16),
                    (10,16,16),(11,16,16),(12,16,16),(13,16,16),(14,16,16),(15,16,16)})
                {
                    var (site,dig,wash)=caseId;
                    pit.Dispose();
                    game=new Operation{Face=site,Lease=site,Tool=dig,Plant=wash,Hands=12,Marks=site*Benches+3,AutoWork=true};
                    for(int i=0;i<Mods.Length;i++)game.Upgrades[i]=Min(3,Mods[i].Max);
                    for(int i=0;i<game.Hands;i++)game.Roles[i]=(int)Team[i].Rate;
                    game.CoverMoved=game.Cover;game.BenchVolume=game.Target*.81;
                    game.Material=game.StockLimit*.92;
                    valley.SetProgress(game.Marks);
                    pit=new Pit(art,game,fast);
                    float previous=0;
                    foreach(float at in pit.haul!=null?new[]{0,21.1f,26.78f,31,32,33,34}:new[]{0f,31,32,33,34})
                    {
                        if(at>=31)
                            for(int j=0;j<game.Hands;j++)game.Roles[j]=(int)at-31;
                        game.Phase=at==0?.158:at<22?.387:.6;
                        pit.PhysicsStep(0,false);pit.Visuals(at-previous);previous=at;
                        var stage=new Clearance(pit.root);
                        foreach(Transform prop in valley.Camp(site))
                        {
                            if(prop.name.StartsWith("Lot")||!prop.gameObject.activeSelf)continue;
                            stage.Shape(prop.name,prop);
                        }
                        foreach(Transform prop in pit.root)
                        {
                            if(!prop.gameObject.activeSelf)continue;
                            if(prop==pit.rig?.root)stage.Shape("Active",prop);
                            else if(prop==pit.plant?.root)
                            {
                                var tipper=prop.Find("Hauler");
                                stage.Shape("Plant",prop,tipper);
                                if(tipper)stage.Shape("Hauler",tipper);
                            }
                            else if(prop.name=="Working face"||prop.name=="ShovelPay"||prop.name.StartsWith("Crew")||
                                    prop.name=="LightTower"||prop.name=="AssayDesk"||prop.name=="FieldPump"||
                                    prop.name=="Tank"||prop.name=="Tailings"||prop.name=="Tent"||prop.name=="Crate"||
                                    prop.name=="Sluice"||prop.name=="Banker"||prop.name=="Mini")stage.Shape(prop.name,prop);
                        }
                        if(at==0)stage.Plan(Path.Combine(output,"slots"+dig+".txt"));
                        sampled+=stage.samples;total++;
                        contacts+=stage.Report(FormattableString.Invariant($"{site},{dig},{wash},{at}"),report);
                    }
                }
            }
            Debug.Log($"[Yard] {total} shifts, {sampled} surface cells, {contacts} potential contacts.");
            if(Flag("-curves")==null)Expect(contacts==0,"stockyard clearance");
        }
    }
}
#endif
