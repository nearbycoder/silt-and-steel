using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // A separate optical bench. The depot never reparents or animates the
    // operating machine, its load, the operator, or any physics bodies.
    internal sealed class Turntable : System.IDisposable
    {
        public const int Layer=28;
        public const float Aspect=1.5f;
        readonly Camera lens;
        readonly Transform bench,floor;
        readonly Material print;
        readonly Mesh plane;
        readonly ModelBank bank;
        public readonly RenderTexture plate;
        public Fleet Type{get;private set;}
        public int Number{get;private set;}
        public bool Running{get;private set;}
        public bool Animated=>clip!=null;
        public float Width=>item.Mouth*size;
        public float Blade=>bank.MeshOf(model).bounds.size.x;
        public float Zoom{get;private set;}
        public float Angle=>Repeat(heading,360);
        public float Height=>pitch;
        public float Phase=>phase;
        public float Span=>lens.orthographicSize*2;
        public float Grid{get;private set;}
        public Vector3 Dimensions{get;private set;}

        Rig item;
        Vector3 center;
        float phase,heading,pitch,size,extent;
        Vector2 offset;
        string model,clip;
        bool dirty,snap;

        // Directional support samples tightly enclose each rigid part, including
        // the moving arm. They let the camera follow a full cycle without
        // reading tens of thousands of vertices back on every rendered frame.
        sealed class Outline
        {
            readonly Transform part;
            readonly Vector3[] points=new Vector3[26];
            public Outline(MeshFilter filter,List<Vector3> buffer,ref Bounds whole,Matrix4x4 local)
            {
                part=filter.transform;
                filter.sharedMesh.GetVertices(buffer);
                var m=local*part.localToWorldMatrix;
                foreach(var v in buffer)whole.Encapsulate(m.MultiplyPoint3x4(v));
                int i=0;
                for(int x=-1;x<=1;x++)
                for(int y=-1;y<=1;y++)
                for(int z=-1;z<=1;z++)
                {
                    if(x==0&&y==0&&z==0)continue;
                    var d=new Vector3(x,y,z);float far=float.MinValue;
                    foreach(var v in buffer){
                        var at=Vector3.Dot(v,d);
                        if(at<=far)continue;
                        far=at;points[i]=v;
                    }
                    i++;
                }
            }
            public void Project(Matrix4x4 local,ref Bounds limits)
            {
                var m=local*part.localToWorldMatrix;
                foreach(var p in points)limits.Encapsulate(m.MultiplyPoint3x4(p));
            }
        }
        readonly List<Outline> contours=new List<Outline>();
        readonly List<Vector3> buffer=new List<Vector3>();
        static Bounds EmptyBounds()
        {
            var b=new Bounds();b.SetMinMax(Vector3.one*10000,-Vector3.one*10000);
            return b;
        }

        public Turntable(ModelBank art,bool small)
        {
            bank=art;
            int w=small?900:1440;
            var spec=new RenderTextureDescriptor(w,w*2/3,RenderTextureFormat.ARGB32,24){
                msaaSamples=small?2:4,sRGB=QualitySettings.activeColorSpace==ColorSpace.Linear
            };
            spec.msaaSamples=Max(1,SystemInfo.GetRenderTextureSupportedMSAASampleCount(spec));
            plate=new RenderTexture(spec){
                name="Gannet inspection plate",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear
            };
            plate.Create();
            bench=ModelBank.Empty("Gannet inspection bench");
            bench.position=new Vector3(0,845,0);
            lens=ModelBank.Empty("Inspection optics",bench).gameObject.AddComponent<Camera>();
            lens.orthographic=true;
            lens.cullingMask=1<<Layer;
            lens.clearFlags=CameraClearFlags.SolidColor;
            lens.backgroundColor=new Color(.076f,.17f,.203f,1);
            lens.depth=-8;
            lens.allowHDR=false;lens.allowMSAA=spec.msaaSamples>1;
            lens.nearClipPlane=.009f;
            lens.targetTexture=plate;
            lens.aspect=Aspect;
            floor=ModelBank.Empty("Graduated bedplate",bench);
            floor.gameObject.layer=Layer;
            print=new Material(Resources.Load<Shader>("Art/ShopFloor"));
            plane=new Mesh{name="Drafting surface"};
            plane.vertices=new[]{new Vector3(-1,0,-1),new Vector3(-1,0,1),new Vector3(1,0,1),new Vector3(1,0,-1)};
            plane.triangles=new[]{0,1,2,2,3,0};
            ModelBank.Show(floor,plane,print,false);
        }
        public void Exhibit(Fleet type,int index)
        {
            Type=type;Number=index;
            item?.Remove();
            model=type switch {
                Fleet.Dig when index==0=>"Pan",
                Fleet.Dig when index==1=>"Spade",
                Fleet.Dig when index==2=>"Boost",
                Fleet.Ride when index==0=>"Boots",
                _=>Basin.Catalog(type)[index].Model
            };
            item=bank.Create(model,bench,index);
            size=Basin.MachineScale(model);
            item.root.localScale=Vector3.one*size;
            if(model=="Boost"||model=="Spade")
                item.root.localRotation=Quaternion.Euler(46,7,-27);
            clip=type switch {
                Fleet.Dig when index>=3=>model=="Loader"?"load":"excavate",
                Fleet.Ride when index>0=>"wheel",
                Fleet.Plant when item["Drum"]=>item["DrumB"]?"rotateTwin":"rotate",
                Fleet.Plant when item["Screen"]=>"screen",
                _=>null
            };
            // Drain the launders. The shop has no water or material supply.
            foreach(string s in new[]{"Runoff","RunoffB","Jets","TubWater"})item.Prop(s,false);
            foreach(var t in item.root.GetComponentsInChildren<Transform>(true))t.gameObject.layer=Layer;
            Reset();
            var dimensions=EmptyBounds();
            contours.Clear();
            foreach(var mf in item.root.GetComponentsInChildren<MeshFilter>())
                contours.Add(new Outline(mf,buffer,ref dimensions,bench.worldToLocalMatrix));
            Dimensions=dimensions.size;
            extent=Max(Dimensions.x,Max(Dimensions.y,Dimensions.z));
            Grid=extent>8?1:extent>3?.5f:extent>.8f?.2f:.05f;
            floor.localScale=Vector3.one*(extent*18);
            Vector3 c=dimensions.center;
            floor.localPosition=new Vector3(0,dimensions.min.y-.003f*extent,0);
            print.SetVector("_Plan",new Vector4(c.x,c.z,extent,Grid));
            print.SetVector("_Stock",new Vector4(Dimensions.x,Dimensions.z,0,0));
            Step(0);dirty=true;
        }
        public void Reset()
        {
            Running=false;
            heading=model switch{
                "Pan"=>205,"Boots"=>142,"Spade" or "Boost"=>172,
                "Sluice"=>-57,"Banker"=>63,"Twin" or "Trommel" or "Shaker"=>52,
                "Loader"=>125,"Mini" or "Shovel" or "Excavator"=>112,_=>139
            };
            pitch=model switch{
                "Pan"=>42,"Spade" or "Boost"=>23,"Sluice" or "Banker"=>29,"Boots"=>24,
                "Twin" or "Shaker" or "Trommel"=>22,_=>15
            };
            phase=clip=="load"?.14f:clip=="excavate"?.186f:0;
            if(Animated)item.Play(clip,phase);
            offset=Vector2.zero;Zoom=1;dirty=snap=true;
        }
        public void Toggle()
        {
            if(Animated){Running=!Running;dirty=true;}
        }
        public void Orbit(Vector2 drag)
        {
            heading=Repeat(heading+drag.x*.389f,360);
            pitch=Clamp(pitch-drag.y*.298f,7,87);
            dirty=snap=true;
        }
        public void Move(Vector2 drag,float height)
        {
            offset=Vector2.ClampMagnitude(offset+new Vector2(-drag.x,drag.y)/(height*Zoom),.69f);
            dirty=snap=true;
        }
        public void Magnify(float ratio)
        {
            Zoom=Clamp(Zoom*ratio,.72f,3.6f);
            if(Zoom<1.1f)offset=Vector2.zero;
            dirty=snap=true;
        }
        public void Step(float dt)
        {
            lens.enabled=Running||dirty;
            if(!lens.enabled)return;
            if(Running)
            {
                float speed=clip switch {"load" or "excavate"=>1/(float)Basin.SecondsPerPass(Number),"wheel"=>.274f,"screen"=>4.22f,_=>.38f};
                phase=Repeat(phase+speed*dt,1);
                item.Play(clip,phase);
            }
            var rotation=Quaternion.Euler(pitch,heading,0);
            var local=Matrix4x4.Rotate(Quaternion.Inverse(rotation))*bench.worldToLocalMatrix;
            var b=EmptyBounds();
            foreach(var outline in contours)outline.Project(local,ref b);
            float frame=Max(b.extents.y*1.309f,b.extents.x*1.161f/Aspect);
            frame=Max(frame,extent*.226f);
            Vector3 aim=b.center+new Vector3(2*offset.x,2*offset.y+.012f,0)*frame;
            float f=snap?1:1-Exp(-dt*9.5f);
            center=Vector3.Lerp(center,aim,f);
            lens.orthographicSize=Lerp(lens.orthographicSize,frame/Zoom,f);
            lens.transform.localRotation=rotation;
            lens.transform.localPosition=rotation*(center-Vector3.forward*(extent*2.23f));
            lens.farClipPlane=extent*22;
            dirty=snap=false;
        }

        public void Dispose()
        {
            lens.enabled=false;lens.targetTexture=null;
            bench.gameObject.SetActive(false);
            plate.Release();
            Object.Destroy(bench.gameObject);
            Object.Destroy(plate);Object.Destroy(plane);Object.Destroy(print);
        }
    }
}
