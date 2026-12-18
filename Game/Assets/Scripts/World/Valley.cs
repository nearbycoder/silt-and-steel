using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Silt.Basin;
using Random = System.Random;

namespace Silt
{
    // Local layers use the same elevation function as the road, camera, vehicles and survey pins.
    public sealed partial class Valley
    {
        readonly ModelBank art;
        readonly Transform root, sky;
        readonly Light sun;
        readonly Dictionary<Vector2Int, Patch> active = new Dictionary<Vector2Int, Patch>();
        readonly List<Vector2Int> missing = new List<Vector2Int>(), expired = new List<Vector2Int>();
        readonly bool small;
        const int Size = 60;
        readonly int radius;
        Vector2Int focus = new Vector2Int(10000,10000);
        public readonly Vector3[] sites = new Vector3[Sites.Length];
        public readonly Vector3[] caches = new Vector3[24];
        readonly Transform[] markers=new Transform[24];
        int recovered;
        void ShowSupplies(Vector2Int key)
        {
            // Use the same square as the streamed land. A marker outside
            // the loaded terrain would appear to float above the foothills.
            for(int i=0;i<markers.Length;i++){
                var delta=Square(caches[i])-key;
                bool visible=(recovered&(1<<i))==0&&Abs(delta.x)<=radius&&Abs(delta.y)<=radius;
                if(markers[i].gameObject.activeSelf!=visible)markers[i].gameObject.SetActive(visible);
            }
        }
        public void ShowSupplies(int cacheBits){recovered=cacheBits;ShowSupplies(focus);}
        public readonly Vector3[,] cores = new Vector3[Sites.Length,3];
        public readonly Transform[,] flags = new Transform[Sites.Length,3];
        readonly List<Circle> obstacles = new List<Circle>();
        readonly List<Transform> clouds = new List<Transform>();
        readonly List<Rig> eagles = new List<Rig>();
        readonly Transform[] bridges=new Transform[Access.Crossings.Length];
        readonly List<Rig> pennants = new List<Rig>();
        readonly Transform[] camps = new Transform[Sites.Length];
        readonly Transform[] restored=new Transform[Sites.Length*Benches];
        public void SetProgress(int marks)
        {
            for(int i=0;i<restored.Length;i++)
            {
                if(i>=marks){if(restored[i])restored[i].gameObject.SetActive(false);continue;}
                if(restored[i]){restored[i].gameObject.SetActive(true);continue;}
                int site=i/Benches,pass=i%Benches;
                var block=restored[i]=ModelBank.Empty("Reclaimed plot "+(pass+1),camps[site]);
                var rng=new Random(i*1013+479);
                var trees=new Canopy();
                for(int j=0;j<9;j++)
                {
                    float x=4.57f+j*1.99f+Rand(rng,-.51f,.51f);
                    float z=26.94f+pass*1.87f+Rand(rng,-1,1);
                    var p=Local(site,x,z);
                    if(Bank(p.x,p.z)<2.56f||Access.At(p.x,p.z).Distance<3.7f)continue;
                    // Young trees use the same species and wind response as the forest.
                    float a=Rand(rng,0,2*PI),h=Rand(rng,.728f,2.11f);
                    var crown=p+Vector3.up*h+Radial(a)*h*.043f;
                    int kind=rng.Next(2);
                    var light=new Color32((byte)rng.Next(191,212),(byte)rng.Next(208,233),189,255);
                    trees.Limb(p,crown,.016f*h,.0024f,C(0xa39b7b),5);
                    for(int k=0;k<3;k++)
                        trees.Leaf(kind,p,crown,Radial(a+k*PI/3)*Rand(rng,.226f,.31f)*h,light,.67f);
                }
                trees.Finish(new Patch{node=block},art.branches);
                if(pass==0)art.Place("CoreFlag",block,Local(site,6,24.82f),179,.94f);
                art.Place("Peg"+pass,block,Local(site,7.32f+pass*1.37f,24.864f+Rand(rng,-.17f,.26f)),174+Rand(rng,-5,12),1);
            }
        }
        public static readonly Color32 Ink = C(0x24453c);
        public static Color32 C(int rgb,int alpha=0) => new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,(byte)alpha);
        internal static float Noise(float x,float z) => PerlinNoise(578.37f+x,322.87f+z);
        static float Rand(Random rng,float a,float b) => Lerp(a,b,(float)rng.NextDouble());
        public static float Bank(float x,float z) => Abs(x-River(z))-Width(z);
        public static float Road(float z) => Access.East(z);
        public static float Trail(float z) => Access.West(z);
        static float Ragged(float x,float z) =>
            1.27f*(Noise(x*.497f,z*.656f)-.5f)+.68f*(Noise(x*1.46f,z*1.73f)-.5f)+.29f*(Noise(x*3.117f,z*3.44f)-.5f);
        public static float Height(float x,float z)=>Access.OnDeck(x,z)?Access.Deck:Access.Surface(x,z);
        internal static float BaseHeight(float x,float z)
        {
            float shore=Bank(x,z);
            if(Abs(shore)<3)shore+=Ragged(x,z)*(1-Abs(shore)/3);
            if(Abs(z-Sites[0].Z)<4){
                // An eddy cuts a shallow shelf into the old bar.
                float dx=x-Sites[0].X+2.86f,dz=z-Sites[0].Z;
                float rim=SmoothStep(0,1,InverseLerp(.584f,2.131f,Sqrt(dx*dx+dz*dz)));
                if(rim<1)shore=Min(shore,Lerp(-.259f,3.1f,rim));
            }
            if(shore < 0) return Max(-2.35f, -.18f + shore*.31f);
            float flat=1;
            for(int i=0;i<Sites.Length;i++)
            {
                float dz=z-Sites[i].Z;
                if(Abs(dz)>75) continue;
                float dx=x-Sites[i].X;
                flat=Min(flat, SmoothStep(0,1, InverseLerp(30,74,Sqrt(dz*dz+dx*dx))));
            }
            float foothill=SmoothStep(0,1,InverseLerp(17,257,shore))*flat;
            float rise=Noise(x*.00413f,z*.00413f);
            float ripples=.12f+Noise(x*.073f,z*.073f)*.6f;
            float h=SmoothStep(0,1,InverseLerp(.1f,2.55f,shore))*.57f-.18f;
            return h+flat*(ripples*.5f+Noise(x*.022f,z*.022f)*Min(4,shore*.032f))+
                foothill*(2+rise*rise*34+Noise(x*.0093f,z*.0093f)*6.2f)
                +SmoothStep(0,1,InverseLerp(890,1990,shore))*(24+rise*rise*166);
        }
        public static Vector3 Point(float x,float z) => new Vector3(x,Height(x,z),z);
        public static Vector3 At(Vector3 p) => Point(p.x,p.z);
        public static float Flat(Vector3 a,Vector3 b) => new Vector2(a.x-b.x,a.z-b.z).magnitude;
        public static Vector3 Normal(float x,float z)
        {
            return new Vector3(Height(x-.52f,z)-Height(x+.52f,z),1.04f,Height(x,z-.52f)-Height(x,z+.52f)).normalized;
        }
        struct Circle
        {
            public Vector3 p; public float r;
            public Circle(Vector3 p,float r){this.p=p;this.r=r;}
        }
        public Vector3 Move(Vector3 before,Vector3 pos,float size,bool onRoad)
        {
            pos.x=Clamp(pos.x,-HalfWidth,HalfWidth); pos.z=Clamp(pos.z,-HalfLength,HalfLength);
            if(onRoad)return At(pos);
            int steps=Max(1,CeilToInt(Flat(before,pos)/Min(.48f,size)));
            Vector3 delta=(pos-before)/steps;
            pos=before;
            for(int step=0;step<steps;step++)
            {
                var previous=pos;
                pos+=delta;
                if(delta.sqrMagnitude>1e-9f&&Stratigraphy.Nearest(pos.x,pos.z)>=0&&
                    Bank(pos.x,pos.z)>4.6f&&Access.At(pos.x,pos.z).Distance>4.6f)
                {
                    // Follow the contour when a climb would take a vehicle
                    // up the exposed face. Preserve the downhill escape.
                    float climb=GroundUnder(pos)-GroundUnder(previous);
                    if(climb>Flat(pos,previous)*(size<.4f?1.049f:.723f))
                    {
                        var normal=Normal(pos.x,pos.z);normal.y=0;normal.Normalize();
                        float along=Vector3.Dot(delta,normal);
                        pos=along<0?pos-normal*along:previous;
                    }
                }
                foreach(var shape in structures)shape.Push(ref pos,size);
                foreach(var shape in equipment)shape.Push(ref pos,size);
                foreach(var obj in obstacles) Resolve(ref pos,obj,size);
                var square=Square(pos);
                // A protruding face can straddle a patch border.
                var local=pos-new Vector3(square.x*Size,0,square.y*Size);
                float edge=3.6f+size;
                for(int a=local.x<edge?-1:0;a<=(local.x>Size-edge?1:0);a++)
                    for(int b=local.z<edge?-1:0;b<=(local.z>Size-edge?1:0);b++){
                        if(active.TryGetValue(square+new Vector2Int(a,b),out var patch))
                            foreach(var obj in patch.solid)Resolve(ref pos,obj,size);
                    }
                if(Access.Crossing(pos.x,pos.z,out var at)&&Access.OnDeck(previous.x,previous.z))
                    pos.z=Clamp(pos.z,at.y-2.32f+size,at.y+2.32f-size);
                else if(!Access.OnDeck(pos.x,pos.z)){
                    float margin=size<.4f?-.84f:(size<.8f?.723f:1.139f);
                    if(Bank(pos.x,pos.z)<margin){
                        float bank=River(pos.z),side=Sign(previous.x-River(previous.z));
                        pos.x=bank+side*(Width(pos.z)+margin);
                    }
                }
            }
            pos.x=Clamp(pos.x,-HalfWidth,HalfWidth);pos.z=Clamp(pos.z,-HalfLength,HalfLength);
            return At(pos);
        }
        static void Resolve(ref Vector3 pos,Circle obj,float size)
        {
            Vector3 diff=pos-obj.p;
            if(Abs(diff.x)>obj.r+size || Abs(diff.z)>obj.r+size)return;
            diff.y=0;
            if(diff.sqrMagnitude<(size+obj.r)*(size+obj.r))
                pos=obj.p+(diff.sqrMagnitude>.001f ? diff.normalized : Vector3.right)*(obj.r+size);
        }
        public Valley(ModelBank bank,Vector3 initial,Light light, bool fast)
        {
            art=bank;sun=light;small=fast;
            radius=small?3:4;
            root=ModelBank.Empty("Gannet Basin");
            sky=ModelBank.Empty("Sky",root);
            var cube=GameObject.CreatePrimitive(PrimitiveType.Cube);
            ModelBank.Show(sky,cube.GetComponent<MeshFilter>().sharedMesh,art.sky,false);
            UnityEngine.Object.Destroy(cube);
            sky.localScale=Vector3.one*3500;
            BuildRange();
            BuildCamps();
            BuildRelics();
            for(int j=0;j<bridges.Length;j++)
            {
                float z=Access.Crossings[j];
                var b=bridges[j]=art.Place("Trestle",root,new Vector3(River(z),Access.Deck,z),90);
                b.localScale=new Vector3(1,1,Access.Span(z)/22);
            }
            for(int i=0;i<4;i++) eagles.Add(art.Create("Falcon",root));
            Stream(initial,true);
        }

        public static Vector3 Local(int index,float x,float z)
        {
            var a=Sites[index];
            float direction=Mathf.Sign(a.X-River(a.Z));
            return Point(a.X+direction*x,a.Z+direction*z);
        }
        Transform SurveyFlag(Transform parent,Vector3 p,float yaw,float height)
        {
            var marker=art.Create("Flag",parent);
            marker.root.localPosition=p;
            marker.root.localScale=Vector3.one*height;
            marker.root.localRotation=Quaternion.Euler(0,yaw,0);
            pennants.Add(marker);
            return marker.root;
        }
        void BuildCamps()
        {
            for(int i=0;i<Sites.Length;i++)
            {
                var site=Sites[i]; sites[i]=Point(site.X,site.Z);
                var camp=camps[i]=ModelBank.Empty(site.Name,root);
                float yaw=site.X<River(site.Z)?180:0;
                void Prop(string id,float x,float z,float rot=0,float scale=1,float solid=0)
                {
                    var at=Local(i,x,z);
                    var p=art.Place(id,camp,at,rot+yaw,scale);
                    Register(p,solid);
                }
                Prop("Stake",1.023f,4.574f,-137,.94f,.63f);
                Prop("Lot"+i.ToString("00"),1.023f,4.574f,-137,.94f);
                if (i%4==0 || i==15)
                {
                    Prop("Lodge",13.45f,-14.874f,-37,1,3.47f);
                    Prop("Logs",21.47f,-13.241f,8,.93f,1.41f);
                    Prop("Tent",4.112f,-12.176f,8,.946f,2.37f);
                    if(i>0)Prop("Shop",24.148f,9.893f,-96,1,3.47f);
                    for(int j=0;j<2;j++) Prop("Fence",1.744f+j*2.976f,-8.86f,-3,.98f);
                }
                else
                {
                    Prop(i%3==2?"Shop":"Tent",12.631f,-14.365f,-33,1,i%3==2?3.47f:2.369f);
                    Prop("Logs",21.799f,-13.517f,-15,1,1.57f);
                }
                Prop("Diesel",6.384f,-5.067f,-17,1,.31f);Prop("Diesel",6.154f,-4.382f,-34,1,.31f);
                Prop("Crate",5.004f,-4.714f,-4,.94f,.62f);Prop("Crate",3.392f,-4.813f,11,.72f,.49f);
                Prop("Crate",5.018f,-4.751f,5,.67f);
                camp.GetChild(camp.childCount-1).position+=Vector3.up*.912f;
                for(int j=0;j<3;j++)
                {
                    var point=Local(i,j==0?.514f:j==1?26:29,j==0?11.871f:j==1?4:-8);
                    cores[i,j]=point;
                    flags[i,j]=SurveyFlag(camp,point,j*39,.83f);
                }
            }
            for(int i=0;i<caches.Length;i++)
            {
                var at=Access.Cache(i);
                caches[i]=Point(at.x,at.y);
                markers[i]=art.Place("Cache",root,caches[i],57*i,1.23f);
                SurveyFlag(markers[i],new Vector3(.668f,0,-.334f),0,1.22f);
            }
        }
        Transform range;
        sealed class Soup
        {
            readonly List<Vector3> points=new List<Vector3>(),normals=new List<Vector3>();
            readonly List<Color32> colors=new List<Color32>();
            readonly List<int> faces=new List<int>();
            public void Tri(Vector3 a,Vector3 b,Vector3 c,Color32 col)
            {
                int t=points.Count;
                Vector3 norm=Vector3.Cross(b-a,c-a).normalized;
                faces.Add(t); faces.Add(t+1);faces.Add(t+2);
                points.Add(a); points.Add(b);points.Add(c);
                normals.Add(norm);normals.Add(norm);normals.Add(norm);
                colors.Add(col);colors.Add(col);colors.Add(col);
            }
            public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color32 col)
            { Tri(a,b,c,col);Tri(a,c,d,col); }
            public void Gradient(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 left, Color32 right)
            {
                Tri(a,b,c,left);
                colors[colors.Count-1]=right;
                Tri(a,c,d,right);
                colors[colors.Count-3]=left;
            }
            public Mesh Object(Transform root,string label,Material mat,bool cast)
            {
                if(points.Count==0)return null;
                Mesh m=new Mesh { name=label };
                if(points.Count>65534)m.indexFormat=IndexFormat.UInt32;
                m.SetVertices(points); m.SetNormals(normals);m.SetColors(colors);m.SetTriangles(faces,0);
                ModelBank.Show(ModelBank.Empty(label,root),m,mat,cast);
                return m;
            }
        }
        sealed class Patch
        {
            public Transform node;
            public Soil soil;
            public List<Circle> solid=new List<Circle>();
            public List<Mesh> made=new List<Mesh>();
            public Detail gravel,brush,grit;
            public Renderer water,slough;
            public sealed class Detail
            {
                readonly MeshRenderer renderer;
                readonly MeshFilter filter;
                readonly Mesh near,distant;
                readonly ShadowCastingMode shade;
                readonly Bounds bounds;
                bool low;
                public Detail(MeshRenderer r,Mesh high,Mesh reduced)
                {
                    renderer=r;filter=r.GetComponent<MeshFilter>();
                    bounds=r.bounds;shade=r.shadowCastingMode;
                    near=high;distant=reduced;
                }
                public void Set(Vector3 eye,float range)
                {
                    float reach=low?range*.953f:range*1.058f;
                    bool far=bounds.SqrDistance(eye)>reach*reach;
                    if(far==low)return;
                    low=far;
                    renderer.enabled=!low||distant;
                    renderer.shadowCastingMode=low?ShadowCastingMode.Off:shade;
                    filter.sharedMesh=low?distant:near;
                }
            }
            public void Destroy()
            {
                node.gameObject.SetActive(false);
                UnityEngine.Object.Destroy(node.gameObject);
                foreach(var m in made) if(m!=null)UnityEngine.Object.Destroy(m);
            }
        }
        internal void SelectTerrain(Vector3 eye,float scale)
        {
            foreach(var tile in active.Values){
                tile.brush?.Set(eye,48*scale);
                tile.gravel?.Set(eye,33*scale);
                tile.grit?.Set(eye,17*scale);
            }
        }
        public bool Reflects(Plane[] view)
        {
            foreach(var tile in active.Values)
                if((tile.water&&GeometryUtility.TestPlanesAABB(view,tile.water.bounds))||
                   (tile.slough&&GeometryUtility.TestPlanesAABB(view,tile.slough.bounds)))return true;
            return false;
        }
        Vector2Int Square(Vector3 p) => new Vector2Int(FloorToInt(p.x/Size),FloorToInt(p.z/Size));
        public float GroundUnder(Vector3 p)
        {
            float grade=NativeGround(p);
            return installed!=null?installed.HeapHeight(p,grade):grade;
        }
        internal float NativeGround(Vector3 p)
        {
            if(Access.OnDeck(p.x,p.z))return Access.Deck;
            return active.TryGetValue(Square(p),out var tile) ? tile.soil.At(p.x,p.z).y : Height(p.x,p.z);
        }
        public void Stream(Vector3 p,bool immediate=false)
        {
            var key=Square(p);
            if(key!=focus || immediate)
            {
                focus=key;ShowSupplies(key);missing.Clear();expired.Clear();
                foreach(var cell in active.Keys)
                    if(Abs(cell.x-key.x)>radius||Abs(cell.y-key.y)>radius)expired.Add(cell);
                foreach(var x in expired){active[x].Destroy();active.Remove(x);}
                for(int u=-radius;u<=radius;u++)
                    for(int v=-radius;v<=radius;v++)
                    {
                        var target=key+new Vector2Int(u,v);
                        if(!active.ContainsKey(target))missing.Add(target);
                    }
                missing.Sort((a,b)=>(b-key).sqrMagnitude.CompareTo((a-key).sqrMagnitude));
                foreach(var bridge in bridges)
                    bridge.gameObject.SetActive(Flat(bridge.position,p)<Size*radius+35);
                for(int i=0;i<camps.Length;i++)camps[i].gameObject.SetActive(Flat(sites[i],p)<Size*radius);
            }
            int budget=immediate?missing.Count:2;
            while(missing.Count>0 && budget-->0)
            {
                var x=missing[missing.Count-1];missing.RemoveAt(missing.Count-1);
                active[x]=Make(x);
            }
        }

        static readonly string[] stones={"Stone0","Stone1","Stone2","Stone3","Stone4","Stone5","Stone6"};
        static readonly string[] outcrops={"Boulder0","Boulder1","Boulder2","Boulder3","Boulder4","Boulder5"};
        Patch Make(Vector2Int key)
        {
            var tile=new Patch{node=ModelBank.Empty("Bench "+key,root)};
            int x0=key.x*Size,z0=key.y*Size;
            var rng=new Random(unchecked(key.x*24281+key.y*971539+27877));
            var soil=tile.soil=Ground(tile,x0,z0);
            var canopy=new Canopy{distant=Application.isBatchMode?null:new Canopy()};
            if((x0<=River(z0+30)&&x0+Size>River(z0+30))) WaterStrip(tile,z0);
            var batch=new List<CombineInstance>();
            void Place(string id,Vector3 p,float yaw,Vector3 size)
            {
                if(Abs(p.x-Sites[0].X+2.86f)<1.276f&&Abs(p.z-Sites[0].Z)<1.281f)
                    size*=Min(1,.097f/size.x);
                batch.Add(new CombineInstance{mesh=art.MeshOf(id),transform=Matrix4x4.TRS(p,Quaternion.Euler(0,yaw,0),size)});
            }
            const int treeCount=73;
            for(int j=0;j<treeCount;j++)
            {
                float x=x0+Rand(rng,0,Size),z=z0+Rand(rng,0,Size);
                float clearance=Access.At(x,z).Distance,shore=Bank(x,z);
                if(shore<5||clearance<4.111f||NearSite(x,z,30))continue;
                if(Occupied(x,z,1.741f))continue;
                var zone=Stratigraphy.Read(x,z,clearance,shore);
                if(zone.Open>.47f||zone.index==13&&Noise(x*.062f,z*.067f)<.654f)continue;
                Vector3 p=soil.At(x,z); float size=Rand(rng,.58f,1.43f);
                int kind=Noise(x*.011f,z*.012f)>.52f&&rng.Next(3)==0?rng.Next(2,4):rng.Next(2);
                if(zone.index==13)size*=.634f;
                if(zone.index==6||zone.index==2)kind=Noise(x*.089f,z*.112f)<.6f?3:kind;
                if(zone.index==3||zone.index==11)kind=2;
                if(rng.Next(33)==0)Place("Snag",p,rng.Next(360),Vector3.one*size);
                else Tree(canopy,rng,p+Vector3.down*.19f,size,kind);
                tile.solid.Add(new Circle(p,.18f*size));
            }
            Understory(canopy,new Random(rng.Next()),soil,x0,z0);
            if(soil.shelf!=null)Waterline(tile,canopy);
            canopy.Finish(tile,art.branches);
            bool riparian=Abs(x0+Size/2-River(z0+Size/2))<96;
            for(int j=0;j<(riparian?116:48);j++)
            {
                float x=x0+Rand(rng,0,Size),z=z0+Rand(rng,0,Size);
                float bank=Bank(x,z);
                if(bank < -4 || Access.At(x,z).Distance<4.62f||Occupied(x,z,1.61f))continue;
                bool site=NearSite(x,z,30);
                if(site && bank>3.5f)continue;
                Vector3 p=soil.At(x,z);
                if(bank<3.6 || rng.Next(4)==0 || site)
                {
                    bool big = !site && rng.Next(8)==0;
                    float s=big?Rand(rng,.85f,1.86f):Rand(rng,.147f,.776f);
                    var kind=big?outcrops[(j+Abs(key.x)*13+Abs(key.y)*17)%outcrops.Length]:stones[rng.Next(7)];
                    Place(kind,p-Vector3.up*(big?.112f:.079f),rng.Next(360),Vector3.one*s);
                    if(big)tile.solid.Add(new Circle(p,1.129f*s));
                }
            }
            for(int j=0;j<sites.Length;j++)
            {
                var pos=sites[j];
                if(Square(pos)!=key)continue;
                float direction=Sign(pos.x-River(pos.z));
                for(int i=0;i<265;i++)
                {
                    float phi=Rand(rng,0,PI*2),d=Rand(rng,1.3f,18);
                    var p=Point(pos.x+Cos(phi)*d,pos.z+Sin(phi)*d);
                    float s=Rand(rng,.051f,.359f);
                    if(Bank(p.x,p.z)<.62f)s*=2.06f;
                    var kind=stones[rng.Next(7)];
                    int turn=rng.Next(360);
                    if(Pit.ClearForCrew(direction*(pos.z-p.z),direction*(p.x-pos.x)))s*=.109f;
                    Place(kind,p,turn,new Vector3(s,s*.68f,s));
                }
            }
            Bedrock(tile,x0,z0,batch);
            if(batch.Count>0)
            {
                Mesh RockFace(string label,int count)
                {
                    if(count==0)return null;
                    var surface=new Mesh { name=label,indexFormat=IndexFormat.UInt32 };
                    surface.CombineMeshes(batch.ToArray(),true,true,false);
                    surface.UploadMeshData(true);
                    tile.made.Add(surface);
                    return surface;
                }
                var m=RockFace("Bank stones",batch.Count);
                var r=ModelBank.Show(ModelBank.Empty("Rock field",tile.node),m,art.paint);
                if(!Application.isBatchMode){
                    int used=0;
                    for(int i=0;i<batch.Count;i++)
                    {
                        var piece=batch[i];
                        var axis=piece.transform.GetColumn(0);
                        if(axis.sqrMagnitude<.027f)continue;
                        piece.mesh=art.LongView(piece.mesh);
                        batch[used++]=piece;
                    }
                    batch.RemoveRange(used,batch.Count-used);
                    tile.gravel=new Patch.Detail(r,m,RockFace("Distant bank",used));
                }
            }
            return tile;
        }
        bool NearSite(float x,float z,float dist)
        {
            for(int i=0;i<sites.Length;i++)
                if(Abs(z-sites[i].z)<dist && Abs(x-sites[i].x)<dist)return true;
            return false;
        }
        static readonly float[] banks={-1.15f,-.91f,-.74f,-.39f,0,.39f,.74f,.91f,1.15f};
        static readonly Color32[] stream={ C(0x869793,60),C(0x53675f,144),C(0x354d47,216),C(0x293f3e,234),C(0x20373a,245) };
        void WaterStrip(Patch t,int z0)
        {
            var w=new Soup();
            for(int z=z0;z<z0+Size;z+=2)
            {
                Vector3 Q(float dist,float offset) => new Vector3(River(dist)+Width(dist)*offset,0,dist);
                for(int j=0;j<banks.Length-1;j++)
                {
                    var a=Q(z,banks[j]);var b=Q(z+2,banks[j]);var c=Q(z+2,banks[j+1]);var d=Q(z,banks[j+1]);
                    w.Gradient(a,b,c,d,stream[4-Abs(4-j)],stream[4-Abs(3-j)]);
                }
            }
            t.made.Add(w.Object(t.node,"River",art.water,false));
            var river=t.node.GetChild(t.node.childCount-1);
            river.gameObject.layer=4;
            t.water=river.GetComponent<MeshRenderer>();
        }
        public float Rain{get;private set;}
        public float Wind{get;private set;}
        public float Frost{get;private set;}
        public float Mist{get;private set;}
        public void LightAndSky(Vector3 observer,Operation g,float seconds,float hour=-1,int overrideSky=-1)
        {
            sky.position=observer;
            range.position=new Vector3(observer.x*.983f,Max(0,observer.y-4),observer.z*.985f);
            float a=hour>=0?hour:(float)g.DayFraction;
            float warmth=Pow(Abs(a-.5f)*2,2.6f);
            float twilight=1-SmoothStep(0,1,InverseLerp(.013f,.132f,Min(a,1-a)));
            if(g.Tool==0&&!g.Riding)twilight*=.44f;
            // Blend consecutive forecasts with the Baku front take. The
            // previous day's weather survives a reload during this interval.
            float phase=art.clips["front"].tracks[0].At((float)g.TimeOfDay/Min(5.33f,.172f*g.DayLength));
            Sky prior=g.Forecast(-1),now=g.Weather;
            if(hour>=0)prior=now=overrideSky<0?Sky.Fair:(Sky)overrideSky;
            float Weight(Sky condition)=>Lerp(prior==condition?1:0,now==condition?1:0,phase);
            Rain=Weight(Sky.Rain);Wind=Weight(Sky.Wind);Mist=Weight(Sky.Fog);Frost=Weight(Sky.Frost);
            float heat=Weight(Sky.Heat);
            float overcast=.825f*Rain+.682f*Mist+.298f*Frost+.059f*Wind;
            float elevation=Lerp(13,58,Sin(PI*a))-twilight*8.64f,heading=Lerp(68,247,a);
            var dir=Quaternion.Euler(-elevation,heading,0)*Vector3.forward;
            sun.transform.rotation=Quaternion.LookRotation(-dir);
            sun.intensity=1.13f;
            sun.shadowStrength=1-overcast*.38f;
            Color horizon=Color.Lerp(new Color(.496f,.566f,.636f),new Color(.796f,.548f,.342f),warmth);
            Color zenith=Color.Lerp(new Color(.136f,.268f,.399f),new Color(.122f,.201f,.277f),warmth);
            var tint=Color.Lerp(new Color(1.722f,1.664f,1.578f),new Color(1.879f,1.042f,.553f),warmth)*(1-overcast*.92f);
            tint*=1-.71f*twilight;
            tint.a=(.914f+.214f*overcast-warmth*.218f)*(1-twilight*.538f);
            tint.r*=1-.143f*Frost+.064f*heat;
            tint.b*=1+.211f*Frost-.072f*heat;
            Shader.SetGlobalVector("_Climate",new Vector4((heading-128)/360,warmth,overcast,Rain));
            Shader.SetGlobalVector("_Season",new Vector4(Frost,Wind,Mist,hour>=0&&overrideSky<0?0:g.Season));
            float light=Max(twilight,Max(Rain*.53f,Mist*.89f+Frost*.41f));
            Windscreens(seconds);
            RecordWind(seconds);
            WorkLights(g,observer,light);
            Shader.SetGlobalVector("_BlueHour",new Vector4(twilight,light,0,0));
            Color baseSky=Color.Lerp(horizon,new Color(.5f,.545f,.603f),overcast);
            Shader.SetGlobalColor("_Horizon",Color.Lerp(baseSky,new Color(.204f,.223f,.294f),twilight*.863f));
            Shader.SetGlobalColor("_Zenith",Color.Lerp(zenith,new Color(.34f,.398f,.49f),overcast)*(1-.57f*twilight));
            Shader.SetGlobalColor("_Daylight",tint);
            Shader.SetGlobalVector("_Solar",new Vector4(dir.x,dir.y,dir.z,(1+warmth)*.83f));
            float fog=(small?133:185)*(1-Rain*.517f-Mist*.783f-Frost*.127f);
            Shader.SetGlobalVector("_Watershed",new Vector4(seconds%3600,19-15*Mist,fog,heat));
            // The three delayed angular tracks in the Baku wind take are
            // shared by the pennants and the flexible tips of the canopy.
            var gust=art.clips["pennant"].tracks;
            float wind=Repeat(seconds*.138f,1);
            Shader.SetGlobalVector("_Gust",new Vector4(gust[0].At(wind),gust[3].At(wind),
                gust[6].At(wind),1+Wind*2.13f+Rain*.59f));
            for(int j=0;j<pennants.Count;j++)
            {
                var pennant=pennants[j];
                if(!pennant.root.gameObject.activeInHierarchy||(pennant.root.position-observer).sqrMagnitude>130*130)continue;
                pennant.Play("pennant",Repeat(seconds*.372f+Wind*.085f*Sin(seconds*3.6f)+j*.3271f,1));
            }
            for(int j=0;j<eagles.Count;j++)
            {
                float theta=seconds*(.11f+j*.011f)+j*1.34f;
                var bird=eagles[j];
                bird.root.position=observer+new Vector3(68*Cos(theta),18+4*j+4*Sin(theta),72*Sin(theta));
                bird.root.rotation=Quaternion.Euler(0,-theta*Rad2Deg,16);
                bird.Play("soar",Repeat(seconds*.43f+j*.186f,1));
            }
        }
    }
}
