using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Silt
{
    [Serializable] public class PoseTrack
    {
        public string part;
        public int axis;
        public float[] values;
        public float At(float unit)
        {
            float index = Mathf.Clamp01(unit) * (values.Length - 1);
            int a = (int)index, b = Math.Min(a + 1, values.Length - 1);
            return Mathf.LerpUnclamped(values[a], values[b], index - a);
        }
    }
    [Serializable] public class MotionClip { public string name; public int frames, start; public PoseTrack[] tracks; }
    [Serializable] public class MotionLibrary { public MotionClip[] clips; public string[] cylinders; }

    public sealed partial class ModelBank
    {
        [Serializable]
        internal sealed class Order
        {
            public string model,badge,coat,stripe;
            public int tier;
            public float width;
            [NonSerialized] public Material finish;
            [NonSerialized] public string prefix;
        }
        [Serializable] sealed class Schedule { public Order[] orders; }
        readonly Dictionary<(string,int),Order> fleet=new Dictionary<(string,int),Order>();
        void ReadOrders()
        {
            var data=Resources.Load<TextAsset>("Art/Liveries");
            var schedule=JsonUtility.FromJson<Schedule>(data.text);
            foreach(var order in schedule.orders)
            {
                var list=order.width>0?Basin.Diggers:Basin.Plants;
                if(list[order.tier].Model!=order.model ||
                   !ColorUtility.TryParseHtmlString("#"+order.coat,out var panel) ||
                   !ColorUtility.TryParseHtmlString("#"+order.stripe,out var stripe))
                    throw new InvalidDataException("Unknown equipment order "+order.badge);
                order.finish=new Material(paint){name=order.badge};
                order.finish.SetColor("_Panel",panel);
                order.finish.SetColor("_Band",stripe);
                order.prefix="Fit"+order.tier.ToString("00");
                fleet.Add((order.model,order.tier),order);
            }
            Resources.UnloadAsset(data);
        }
        public class Node
        {
            public Mesh mesh;
            public string name;
            internal string bend;
            internal bool cloth;
            public Vector3 pivot;
            public Node[] children;
        }

        public readonly Material paint, water, sky, earth, branches, glass, windscreen, mirrors, receiver, monitor, wash, jets;
        public readonly Dictionary<string, MotionClip> clips = new Dictionary<string, MotionClip>();
        public readonly string[] cylinders;
        readonly Dictionary<string, Node> forms = new Dictionary<string, Node>();
        public int Count => forms.Count;
        public ModelBank()
        {
            paint = new Material(Resources.Load<Shader>("Art/PayRock")) { enableInstancing = false };
            ReadOrders();
            water = new Material(Resources.Load<Shader>("Art/River"));
            sky = new Material(Resources.Load<Shader>("Art/Daybreak"));
            earth = new Material(Resources.Load<Shader>("Art/Sediment"));
            branches = new Material(Resources.Load<Shader>("Art/Boughs"));
            var flow=Resources.Load<Shader>("Art/Launder");
            wash=new Material(flow);
            jets=new Material(flow);jets.SetFloat("_Spray",1);
            var cabin=Resources.Load<Shader>("Art/Cab");
            glass=new Material(cabin);glass.SetFloat("_Cull",0);
            windscreen=new Material(glass);windscreen.SetFloat("_Bow",1);
            mirrors=new Material(cabin);mirrors.SetFloat("_CabLayer",1);
            receiver=new Material(cabin);receiver.SetFloat("_CabLayer",2);
            monitor=new Material(cabin);monitor.SetFloat("_CabLayer",3);
            monitor.SetTexture("_Dial",Resources.Load<Texture2D>("Surfaces/GS40"));
            receiver.SetTexture("_LocalSurvey",Resources.Load<Texture2D>("Cartography/District"));
            void Map(string uniform,string source)
            {
                var map = Resources.Load<Texture2D>("Surfaces/"+source);
                if(map!=null)Shader.SetGlobalTexture(uniform,map);
            }
            Map("_Firmament","rocky_ridge_puresky");
            Map("_Weathering","metal_plate_02_diff_1k");
            Map("_Dirt","forest_ground_04_diff_1k");
            Map("_Timber","wood_planks_diff_1k");
            Map("_Boreal","Boreal");
            Map("_Thicket","Thicket");
            void Scanned(string layer,string name)
            {
                Map(layer,name+"_diff_1k");
                Map(layer+"Normal",name+"_nor_gl_1k");
            }
            Scanned("_Gravel","pebbles");
            Scanned("_Bark","pine_bark");
            Scanned("_Bench","rocky_trail");
            Scanned("_Scree","rock_3");
            Scanned("_Jointed","cliff_side");
            Scanned("_Shingle","gravel_stones");
            Scanned("_Roadway","muddy_tracks");
            Scanned("_Tundra","forrest_ground_01");
            TextAsset data = Resources.Load<TextAsset>("Art/Foundry");
            using (var input = new BinaryReader(new MemoryStream(data.bytes)))
            {
                if (new string(input.ReadChars(4)) != "SS04") throw new InvalidDataException("Unsupported model library");
                int count = input.ReadInt32();
                for (int i = 0; i < count; i++)
                {
                    var node = ReadNode(input);
                    if(node.name=="Miner"||node.name.StartsWith("Crew",StringComparison.Ordinal))Workwear.Tailor(node);
                    forms.Add(node.name, node);
                }
            }
            // Hand tools are authored on the specialist who demonstrates each job in
            // Blender. Reuse the same meshes and bind points when a hire changes job.
            foreach(var equipment in new[]{
                ("Crew00","Chest","Rake"),("Crew01","ForeR","Signal"),("Crew02","Chest","Board"),
                ("Crew02","Chest","Pencil"),("Crew03","Chest","Socket")})
            {
                var tool=Find(forms[equipment.Item1],equipment.Item3);
                foreach(var entry in forms)
                {
                    if(!entry.Key.StartsWith("Crew",StringComparison.Ordinal)||entry.Key==equipment.Item1)continue;
                    var mount=Find(entry.Value,equipment.Item2);
                    Array.Resize(ref mount.children,mount.children.Length+1);
                    mount.children[mount.children.Length-1]=tool;
                }
            }
            Resources.UnloadAsset(data);
            ReadCastings();
            var library = JsonUtility.FromJson<MotionLibrary>(Resources.Load<TextAsset>("Art/Motion").text);
            cylinders=library.cylinders;
            foreach (var clip in library.clips) clips.Add(clip.name, clip);
            var walk=clips["walk"].tracks;
            var jog=clips["jog"].tracks;
            if(walk.Length!=jog.Length)throw new InvalidDataException("Stride channel count");
            for(int i=0;i<walk.Length;i++)
                if(walk[i].part!=jog[i].part || walk[i].axis!=jog[i].axis)
                    throw new InvalidDataException("Stride channel order");
        }
        static Node Find(Node root,string name)
        {
            if(root.name==name)return root;
            foreach(var part in root.children)
            {
                var match=Find(part,name);
                if(match!=null)return match;
            }
            return null;
        }
        static Vector3 Triple(BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        static Node ReadNode(BinaryReader r)
        {
            var node = new Node { name = new string(r.ReadChars(r.ReadByte())), pivot = Triple(r) };
            int n = r.ReadInt32(), k = r.ReadInt32();
            if (n > 0)
            {
                MeshRecord.Read(r,n,k,out byte[] bytes,out int[] indices);
                Vector3[] points = new Vector3[n], normals = new Vector3[n];
                Color32[] paint = new Color32[n];
                Vector2[] surface = new Vector2[n];
                for (int i = 0; i < n; i++)
                {
                    points[i] = new Vector3(MeshRecord.Coordinate(bytes,i,n),
                        MeshRecord.Coordinate(bytes,i+4*n,n), MeshRecord.Coordinate(bytes,i+8*n,n));
                    normals[i] = new Vector3((sbyte)bytes[i+12*n], (sbyte)bytes[i+13*n], (sbyte)bytes[i+14*n]) / 127f;
                    paint[i] = new Color32(bytes[i+15*n], bytes[i+16*n], bytes[i+17*n], bytes[i+18*n]);
                    surface[i] = new Vector2(bytes[i+19*n]/255f,1);
                }
                var m = new Mesh { name = node.name };
                if (n > 65534) m.indexFormat = IndexFormat.UInt32;
                m.vertices = points; m.normals = normals; m.colors32 = paint; m.uv = surface; m.triangles = indices;
                node.mesh = m;
            }
            node.children = new Node[r.ReadByte()];
            for (int i = 0; i < node.children.Length; i++) node.children[i] = ReadNode(r);
            return node;
        }
        public Mesh MeshOf(string id) => forms[id].mesh;
        LooseGravel loose;
        internal LooseGravel Stock=>loose??=new LooseGravel(MeshOf("Tailings"));
        public Rig Create(string id, Transform parent = null,int tier=-1)
        {
            fleet.TryGetValue((id,tier),out var trim);
            return new Rig(this,forms[id],parent,trim);
        }
        public static Transform Empty(string name, Transform parent = null)
        {
            var g = new GameObject(name).transform;
            if (parent != null) g.SetParent(parent, false);
            return g;
        }
        public static MeshRenderer Show(Transform t, Mesh mesh, Material surface, bool shadows = true)
        {
            t.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var render = t.gameObject.AddComponent<MeshRenderer>();
            render.sharedMaterial = surface;
            if (!shadows) render.shadowCastingMode = ShadowCastingMode.Off;
            return render;
        }
        public Transform Place(string id, Transform parent, Vector3 at, float yaw = 0, float size = 1, bool shadow = true)
        {
            var t = Empty(id, parent);
            t.localPosition = at; t.localEulerAngles = new Vector3(0, yaw, 0);
            t.localScale = Vector3.one * size;
            ShowPart(t, MeshOf(id), paint, shadow);
            return t;
        }
    }

    public sealed class Rig
    {
        sealed class Joint
        {
            public Transform target;
            public Vector3 home, angles, offset;
            public bool active;
        }
        readonly ModelBank bank;
        readonly ModelBank.Order order;
        public float Mouth => order?.width ?? 0;
        readonly Dictionary<string, Joint> joints = new Dictionary<string, Joint>();
        readonly List<Joint> animated = new List<Joint>();
        readonly List<(Transform barrel,Transform rod)> pins=new List<(Transform,Transform)>();
        public readonly Transform root;
        internal Rig(ModelBank bank, ModelBank.Node def, Transform parent,ModelBank.Order order)
        {
            this.bank = bank;
            this.order=order;
            root = Assemble(def, parent, true);
            if(this["House"]||this["Bed"])
            {
                foreach(string name in bank.cylinders)
                {
                    var barrel=this[name+"Barrel"];var rod=this[name+"Rod"];
                    if(barrel&&rod)pins.Add((barrel,rod));
                }
            }
        }
        Transform Assemble(ModelBank.Node node, Transform parent, bool first)
        {
            var t = ModelBank.Empty(node.name, parent);
            t.localPosition = node.pivot;
            if (node.mesh != null && !node.cloth){
                var surface=node.name switch{
                    "HaulGlass"=>bank.glass,
                    "Laminated"=>parent.name=="Station"?bank.glass:bank.windscreen,"Mirrors"=>bank.mirrors,"NavPanel"=>bank.receiver,
                    "Monitor"=>bank.monitor,"Runoff" or "RunoffB" or "TubWater"=>bank.wash,
                    "Jets"=>bank.jets,_=>bank.paint
                };
                bank.ShowPart(t,node.mesh,surface==bank.paint&&order!=null?order.finish:surface,surface==bank.paint);
                if(surface==bank.mirrors)t.gameObject.layer=27;
            }
            joints.Add(first ? "Root" : node.name, new Joint { target = t, home = node.pivot });
            foreach (var child in node.children)
            {
                // Discard alternatives at assembly so there are no hidden renderers,
                // ticking transforms or extra colliders for the unpurchased variants.
                if(child.name.StartsWith("Fit",StringComparison.Ordinal)&&
                    (order==null||!child.name.StartsWith(order.prefix,StringComparison.Ordinal)))continue;
                Assemble(child, t, false);
            }
            if(node.cloth)Workwear.Wear(node,t,bank.paint);
            return t;
        }
        public Transform this[string id] => joints.TryGetValue(id, out var j) ? j.target : null;
        bool seatedView,handView;
        public void FirstPerson(bool seated,bool panning=false)
        {
            if(seatedView==seated&&handView==panning)return;
            seatedView=seated;
            handView=panning;
            foreach(string part in new[]{"Head","Chest","ArmL","ArmR"})
            {
                var t=this[part];
                bool omit=seated&&(!panning||part=="Head"||part=="Chest");
                if(t&&t.TryGetComponent<Renderer>(out var m))
                    m.shadowCastingMode=omit?ShadowCastingMode.ShadowsOnly:ShadowCastingMode.On;
            }
        }
        public void Visible(bool on)
        {
            if (root.gameObject.activeSelf != on) root.gameObject.SetActive(on);
        }
        public void Prop(string id, bool on)
        {
            var joint = this[id];
            if (joint && joint.gameObject.activeSelf != on) joint.gameObject.SetActive(on);
        }

        public void Play(string id, float phase) => Play(bank.clips[id],phase,null,0);
        // The two rows are interpolated separately. Crossing a row boundary
        // must never interpolate between the left and right handle extremes.
        public void HoldPan(Vector2 wrist)
        {
            var table=bank.clips["wrist"];
            float x=Mathf.Clamp01(.5f+.5f*wrist.x)*8, y=Mathf.Clamp01(.5f+.5f*wrist.y)*8;
            int row=Math.Min(7,(int)y);
            Play(table,(row*9+x)/80,table,y-row,((row+1)*9+x)/80);
        }
        // These clips run independently of the wheels, hydraulic cylinders and
        // driver. X/Y/Z channels are grouped by part. Slerp between evaluated
        // samples so the parallel arms cross their Euler singularity smoothly.
        bool wiped;
        internal void Sweep(float phase,bool pickup)
        {
            if(!wiped&&phase==0||!root)return;
            wiped=phase!=0;
            var c=bank.clips[pickup?"sweep":"parallel"];
            float k=phase*c.frames;
            int a=Mathf.FloorToInt(k),b=Math.Min(c.frames,a+1);
            for(int i=0;i<c.tracks.Length;i+=3)
            {
                var x=c.tracks[i];var y=c.tracks[i+1];var z=c.tracks[i+2];
                if(!joints.TryGetValue(x.part,out var joint))continue;
                if(x.axis==0)
                {
                    Quaternion At(int t) => Quaternion.AngleAxis(-z.values[t],Vector3.up)
                        * Quaternion.AngleAxis(-y.values[t],Vector3.forward)
                        * Quaternion.AngleAxis(-x.values[t],Vector3.right);
                    joint.target.localRotation=Quaternion.SlerpUnclamped(At(a),At(b),k-a);
                }
                else joint.target.localPosition=joint.home+new Vector3(x.At(phase),z.At(phase),y.At(phase));
            }
        }
        public void Stride(float phase,float run) => Play(bank.clips["walk"],phase,bank.clips["jog"],run);
        void Play(MotionClip clip,float phase,MotionClip second,float factor,float otherPhase=-1)
        {
            foreach (var j in animated)
            {
                j.angles = j.offset = Vector3.zero;
                j.active = false;
            }
            for(int i=0;i<clip.tracks.Length;i++)
            {
                var curve=clip.tracks[i];
                if (!joints.TryGetValue(curve.part, out var j)) continue;
                if (!j.active)
                {
                    if (!animated.Contains(j)) animated.Add(j);
                    j.active = true;
                }
                float v=curve.At(phase);
                if(second!=null)v=Mathf.LerpUnclamped(v,second.tracks[i].At(otherPhase>=0?otherPhase:phase),factor);
                if (curve.axis < 3) j.angles[curve.axis] = v;
                else j.offset[curve.axis - 3] = v;
            }
            foreach (var j in animated)
            {
                var v = j.angles;
                var q = Quaternion.AngleAxis(-v.z, Vector3.up) * Quaternion.AngleAxis(-v.y, Vector3.forward)
                      * Quaternion.AngleAxis(-v.x, Vector3.right);
                if (j.target != root) j.target.localPosition = j.home + new Vector3(j.offset.x, j.offset.z, j.offset.y);
                j.target.localRotation = q;
            }
            Pistons();
        }
        // Baku's +Y damped tracks become +Z aim constraints in the game basis.
        void Pistons()
        {
            foreach(var pair in pins)
            {
                var ray=pair.rod.position-pair.barrel.position;
                var x=pair.barrel.parent.right;
                pair.barrel.rotation=Quaternion.LookRotation(ray,Vector3.Cross(ray,x));
                pair.rod.rotation=Quaternion.LookRotation(-ray,Vector3.Cross(-ray,x));
            }
        }
        public void Valves(bool loader, float house, float boom, float stick, float bucket)
        {
            var channels=bank.clips[loader?"fork":"valves"].tracks;
            float yaw=channels[0].At(Mathf.InverseLerp(-24,108,house));
            float rise=channels[1].At(loader?Mathf.InverseLerp(-12,44,boom):Mathf.InverseLerp(20,66,boom));
            this["House"].localRotation=Quaternion.Euler(0,-yaw,0);
            this[loader?"Lift":"Boom"].localRotation=Quaternion.Euler(-rise,0,0);
            if(loader)
            {
                float f=Mathf.InverseLerp(-24,108,house);
                this["House"].localPosition=new Vector3(channels[4].At(f),0,channels[5].At(f));
                float reach=Mathf.InverseLerp(-105,145,bucket+rise);
                this["Bucket"].localRotation=Quaternion.AngleAxis(-channels[3].At(f),Vector3.up)*
                    Quaternion.AngleAxis(-channels[2].At(reach),Vector3.right);
                this["Bell"].localRotation=Quaternion.AngleAxis(-channels[6].At(reach),Vector3.right);
                this["Pull"].localRotation=Quaternion.AngleAxis(-channels[7].At(reach),Vector3.right);
                this["Rear"].localRotation=Quaternion.AngleAxis(-channels[8].At(f),Vector3.up);
                for(int i=9;i<13;i++)this[channels[i].part].localRotation=Quaternion.AngleAxis(-channels[i].At(f),Vector3.right);
            }
            else
            {
                float dip=channels[2].At(Mathf.InverseLerp(-178,-48,stick-rise));
                this["Stick"].localRotation=Quaternion.Euler(-dip,0,0);
                float lever=Mathf.InverseLerp(-14,207,bucket-rise-dip);
                this["Bucket"].localRotation=Quaternion.Euler(-channels[3].At(lever),0,0);
                this["Rocker"].localRotation=Quaternion.Euler(-channels[4].At(lever),0,0);
                this["Dogbone"].localRotation=Quaternion.Euler(-channels[5].At(lever),0,0);
            }
            Pistons();
        }
        public void Remove() { if (root) { Visible(false); UnityEngine.Object.Destroy(root.gameObject); } }
    }
}
