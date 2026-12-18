using UnityEngine;
using System.Collections.Generic;
using static Silt.Basin;
using static UnityEngine.Mathf;

namespace Silt
{
    public sealed class Pit
    {
        readonly ModelBank art;
        readonly Operation g;
        readonly bool small;
        readonly int initialKey;
        public readonly Transform root;
        public readonly Rig rig, plant;
        public readonly Gravel gravel;
        public readonly Vector3 center;
        public readonly Vector3 Stand;
        public readonly float HandHeading;
        internal readonly Transform spoil,pile;
        internal float HeapHeight(Vector3 at,float baseLevel)
        {
            if(pile==null||Abs(at.x-center.x)>34||Abs(at.z-center.z)>34)return baseLevel;
            return art.Stock.Surface(spoil,at,art.Stock.Surface(pile,at,baseLevel));
        }
        internal readonly Transform tower;
        readonly CutFace cut;
        internal readonly YardShade shade;
        readonly List<Rig> staff=new List<Rig>();
        internal readonly HaulCircuit haul;
        public readonly Rig driver;
        readonly WashCircuit circuit;
        readonly int fitout;
        readonly bool loader;
        readonly float scale;
        readonly Vector3 directPin,cyclePin;
        // Express the horizontal error in the operator's frame. Both reference
        // points are fixed to the hopper, not to the moving chassis. They allow
        // for the bucket's reach beyond its pin at the start of the tip.
        public Vector3 FeedOffset(bool manual)
        {
            var target=plant["Throat"].TransformPoint(manual?directPin:cyclePin);
            return rig["House"].InverseTransformDirection(rig["Bucket"].position-target)/scale;
        }
        // Assembly points face their own work surfaces. The lane alongside the cut,
        // the articulation area behind the loader and the feed throat stay clear.
        static readonly Vector3[] stations={
            new(-2.707f,1.182f,29),new(4.49f,9.469f,-82),new(1.67f,2.01f,55),
            new(.133f,3.102f,-71),new(-10.68f,13.46f,132),new(-11.821f,16.836f,-106),
            new(9.78f,7.88f,-132),new(9.041f,12.471f,-53),new(-8.43f,14.29f,115),
            new(-5.27f,14.41f,-97),new(6.071f,13.538f,75),new(-6.763f,16.982f,-75)
        };
        internal static bool ClearForCrew(float x,float z)
        {
            // The task benches and the signal lane stand on swept gravel.
            foreach(var station in stations)
                if(Abs(x-station.x)<.819f && Abs(z-station.y)<.819f)return true;
            return Abs(x+3.809f)<.819f&&Abs(z-3.307f)<.819f;
        }
        readonly Transform[] stands=new Transform[Team.Length];
        static readonly string[] benches={"Lane","TestTray","Cores","Overhaul"};
        static readonly float[] heightScale={.934f,1.03f,.953f,1.018f,.972f,1,.95f,.983f,1.054f,.97f,1.006f,.915f};
        static readonly float[] build={.91f,1.064f,.94f,1.12f,.92f,.99f,.905f,.989f,1.051f,1.104f,.935f,.925f};
        static readonly string[] jobs={"banksman","tend","assay","ratchet"};
        float workTime;
#if SILT_QA
        public Transform Worker(int i)=>staff[i].root;
#endif
        public float Aim {get=>g.Aim;set=>g.Aim=Clamp(value,-31,31);}
        public float Ratio => gravel==null ? 1 : gravel.Yield;
        public bool Stale => initialKey!=Key(g)||fitout!=Equipment(g);
        static int Equipment(Operation o)=>(o.Level(Mod.Pump)>0?1:0)+(o.Level(Mod.Tents)>1?2:0)+
            (o.Level(Mod.Tools)>0?4:0)+(o.Level(Mod.Fuel)>1?8:0)+(o.Level(Mod.Radar)>0?16:0)+
            (o.Level(Mod.Lamps)>0?32:0)+(o.Level(Mod.Reserve)>0?64:0);
        static int Key(Operation o)=>o.Face*1000000+o.Tool*10000+o.Plant*100+o.Hands;
        public Pit(ModelBank bank,Operation op,bool fast)
        {
            art=bank;g=op;small=fast; initialKey=Key(g);fitout=Equipment(g);
            root=ModelBank.Empty("Wash circuit");
            var site=Sites[g.Face];
            float facing=site.X>River(site.Z)?90:-90;
            root.position=Valley.Point(site.X,site.Z);
            root.localEulerAngles=new Vector3(0,facing,0);
            center=root.position;
            if(g.IsDigging)
            {
                string model=Diggers[g.Tool].Model;
                rig=art.Create(model,root,g.Tool);
                driver=art.Create("Miner",rig["Station"]);
                driver.Prop("Pan",false);driver.Prop("Spade",false);
                driver.root.localPosition=new Vector3(0,0,-.257f);
                loader=model=="Loader";
                scale=MachineScale(model);
                rig.root.localPosition=new Vector3(0,0,9.55f);
                rig.root.localScale=Vector3.one*scale;
                center=root.TransformPoint(-2*scale,1.7f,10.55f);
                rig.Play(loader?"load":"excavate",(float)g.Phase);
                float width=rig.Mouth;
                if(width<=0)throw new System.InvalidOperationException("Missing bucket for "+model);
                string processor=Plants[g.Plant].Model;
                if(g.Plant<4)processor="Feeder";
                plant=art.Create(processor,root,g.Plant);
                plant.root.localPosition=rig.root.localPosition+(loader?new Vector3(-6.87f,0,-.838f):new Vector3(-5.87f,0,.873f))*scale;
                plant.root.localScale=Vector3.one*scale;
                // Read the cutting plane from the Baku rig before returning to the live pose.
                rig.Play(loader?"load":"excavate",.164f);
                var bucket=rig["Bucket"];
                Vector3 at=bucket.position;
                Quaternion attitude=bucket.rotation;
                var bin=plant["Throat"];
                if(!loader)bin.localPosition=new Vector3(0,0,.321f);
                else
                {
                    // The wheel loader needs a longer apron than the crawler. Leave
                    // room between its near wheel and the grating when it tips.
                    bin.localPosition=new Vector3(0,0,.91f);
                    bin.localScale=new Vector3(1.135f,1,1.14f);
                }
                rig.Valves(loader,loader?87:79,loader?42:61,-42,-26);
                directPin=bin.InverseTransformPoint(bucket.position);
                rig.Play(loader?"load":"excavate",.617f);
                cyclePin=bin.InverseTransformPoint(bucket.position);
                rig.Play(loader?"load":"excavate",(float)g.Phase);
                gravel=new Gravel(art,root,bucket,bin,width,small,scale,at,attitude);
                cut=new CutFace(art,g,root,rig.root.localPosition,scale,loader);
                if(g.Tool>=5&&g.Plant>=4)haul=new HaulCircuit(art,plant.root,small);
                spoil=haul!=null?haul.pile:art.Place("Tailings",root,plant.root.localPosition+
                    (g.Plant>=4?new Vector3(-12.04f,0,-.43f)*scale:new Vector3(-7.23f,0,-3.15f)));
                pile=art.Place("Tailings",root,new Vector3(7.041f,0,23.146f),-13);
                if(g.Plant<4)
                {
                    var sluice=art.Create(g.Plant<2?"Sluice":"Banker",root,g.Plant);
                    sluice.root.localPosition=plant.root.localPosition+Vector3.back*3.463f;
                    circuit=new WashCircuit(art,g,sluice,small);
                }
            }
            else if(g.Plant>0)
            {
                plant=art.Create(Plants[g.Plant].Model,root,g.Plant);
                plant.root.localPosition=g.Plant>=4 ? new Vector3(-5.6f,0,9) : new Vector3(-1.76f,0,.613f);
                if(g.Plant<4)plant.root.localEulerAngles=new Vector3(0,12,0);
            }
            if(g.Tool==1||g.Tool==2)
            {
                bool bench=g.Plant>0&&g.Plant<4;
                Transform work=bench?plant.root:root;
                var at=bench?new Vector3(1.025f,0,g.Plant==1?.081f:-.363f):new Vector3(.284f,0,.742f);
                Stand=work.TransformPoint(at);
                HandHeading=work.eulerAngles.y;
                if(!bench)art.Place("Classifier",work,at+new Vector3(-.823f,0,.949f),11);
                art.Place("ShovelPay",work,at+new Vector3(-.077f,0,1.144f),3);
            }
            if(plant!=null && circuit==null)circuit=new WashCircuit(art,g,plant,small);
            if((fitout&1)!=0)art.Place("FieldPump",root,new Vector3(-13.791f,0,3.35f),164,.921f);
            if((fitout&2)!=0)art.Place("Tent",root,new Vector3(20.167f,0,4.049f),-89,1.08f);
            if((fitout&4)!=0)art.Place("Crate",root,new Vector3(5.284f,0,2.121f),5,1.06f);
            if((fitout&8)!=0)art.Place("Tank",root,new Vector3(6.858f,0,10.378f),-44,1.12f);
            if((fitout&16)!=0)art.Place("AssayDesk",root,new Vector3(7.235f,0,3.966f),-86);
            if((fitout&32)!=0)tower=art.Place("LightTower",root,new Vector3(7.385f,0,16.621f),-126,1.064f);
            if((fitout&64)!=0)
            {
                var spare=art.Create("Mini",root,3);
                spare.root.localPosition=new Vector3(-1.269f,0,23.275f);
                spare.root.localRotation=Quaternion.Euler(0,91,0);
                spare.root.localScale=Vector3.one*.77f;
                spare.Play("park",0);
            }
            for(int i=0;i<g.Hands;i++)
            {
                var mate=art.Create("Crew"+i.ToString("00"),root);
                var spot=stations[i];
                if(i==0&&g.Plant<4&&!g.IsDigging)spot=new Vector3(-3.809f,3.307f,62);
                mate.root.localPosition=new Vector3(spot.x,0,spot.y);
                mate.root.localEulerAngles=new Vector3(0,spot.z,0);
                float height=heightScale[i];
                mate.root.localScale=new Vector3(height*build[i],height,height);
                staff.Add(mate);
            }
            if(gravel!=null&&!g.Awaiting&&g.Phase>=.164)ResumeLoad();
            Visuals(0);
            if(!Application.isBatchMode&&(g.Tool>0||g.Plant>0||g.Hands>0||fitout!=0))
                shade=new YardShade(root,loader?rig:null,haul?.Carrier,small);
        }
        // A career save contains the pass and lever setting, not native rigid
        // bodies. Reconstruct the unbanked load without advancing the calendar,
        // awarding a second load or charging for wear twice.
        void ResumeLoad()
        {
            const float tick=1/60f;
            double target=g.Phase;
            double du=tick/g.CycleTime;
            g.Phase=.146;
            PhysicsStep(0,false);
            gravel.ResetControls();
            Physics.SyncTransforms();
            while(g.Phase<target)
            {
                g.Phase=System.Math.Min(target,g.Phase+du);
                PhysicsStep(tick,true);
                Physics.Simulate(tick);
            }
        }
        public void PhysicsStep(float dt,bool working)
        {
            if(!g.IsDigging)return;
            float phase=(float)g.Phase;
            rig.Play(loader?"load":"excavate",phase);
            float slew=SmoothStep(0,1,InverseLerp(.36f,.57f,phase))*(1-SmoothStep(0,1,InverseLerp(.75f,.93f,phase)));
            rig["House"].localRotation*=Quaternion.Euler(0,Aim*slew,0);
            if(working)gravel.Tick(phase,dt);
        }
        public void Visuals(float dt)
        {
            bool running=(g.AutoWork||g.Hands>0)&&g.Service<=0;
            if(running)workTime=Repeat(workTime+dt,600);
            if(haul!=null&&running&&dt>0)haul.Advance(dt);
            circuit?.Step(dt,running,haul);
            if(plant!=null)
            {
                if(plant["Drum"])plant.Play(plant["DrumB"]?"rotateTwin":"rotate",Repeat(workTime*.38f,1));
                if(plant["Screen"])plant.Play("screen",Repeat(workTime*4.22f,1));
            }
            if(g.IsDigging)
            {
                art.monitor.SetVector("_Load",new Vector4(gravel.Payload,gravel.Yield,
                    (float)g.Condition,Clamp01((float)(g.Material/g.StockLimit))));
                gravel.Render();
                driver.Visible(g.AutoWork||g.Hands>0);
                driver.Play("seat",(float)g.Phase);
                float p=(float)g.Progress;
                cut.Refresh();
                spoil.localScale=Vector3.one*Lerp(.34f,haul!=null?1.54f:g.Plant>=4?1.07f:.76f,p);
                // A fixed angle of repose makes the characteristic length
                // proportional to the cube root of the stored volume.
                bool stocked=g.Material>1e-8;
                if(stocked!=pile.gameObject.activeSelf)pile.gameObject.SetActive(stocked);
                if(stocked)pile.localScale=Vector3.one*(1.14f*Pow(Clamp01((float)(g.Material/g.StockLimit)),1f/3));
            }
            for(int j=0;j<staff.Count;j++)
            {
                var member=staff[j]; int station=g.Roles[j];
                if(!stands[j]||stands[j].name!=benches[station])
                {
                    if(stands[j]){stands[j].gameObject.SetActive(false);UnityEngine.Object.Destroy(stands[j].gameObject);}
                    if(shade!=null)shade.dirty=true;
                    stands[j]=art.Place(benches[station],member.root,Vector3.zero);
                    member.Prop("Signal",station==0);
                    member.Prop("Rake",station==1);
                    member.Prop("Board",station==2);member.Prop("Pencil",station==2);
                    member.Prop("Socket",station==3);
                }
                // Pause the pose with the tool in the hands when the line stops.
                float elapsed=station==3?workTime+(float)g.Hours*1240:workTime;
                member.Play(jobs[station],Repeat(elapsed*(.237f+j*.005f)+j*.317f,1));
            }
        }
        // Called on a separate, stationary copy of the final wash circuit.
        // Preserve the player's live payload and controls while the film runs.
        Rig foreman;
        int frontRow;
        public void Arrange()
        {
            int count=staff.Count;
            frontRow=count<=6?count:(count+1)/2;
            int rear=count-frontRow;
            if(rear>0)
                art.Place("PhotoStack",root,new Vector3(0,0,1.116f),0);
            foreman=art.Create("Miner",root);
            foreman.Prop("Spade",false);foreman.Prop("Pan",false);
            foreman.root.localPosition=new Vector3(0,0,-.361f);
            foreman.root.localEulerAngles=new Vector3(0,181,0);
            driver?.Visible(false);
            for(int i=0;i<count;i++)
            {
                var worker=staff[i];
                if(stands[i])stands[i].gameObject.SetActive(false);
                foreach(string kit in new[]{"Signal","Rake","Socket","Board","Pencil"})worker.Prop(kit,false);
                bool back=i>=frontRow;
                int seat=back?i-frontRow:i;
                float x=back?(seat-(rear-1)*.5f-.5f*(rear%2))*.934f:(seat%2==0?1:-1)*(1+seat/2)*.796f;
                float z=back?1.119f:.026f+.037f*x*x;
                worker.root.localPosition=new Vector3(x,back?.287f:0,z);
                worker.root.localEulerAngles=new Vector3(0,180+6.41f*x,0);
            }
            if(shade!=null)shade.dirty=true;
            Pose(0);
        }
        static readonly string[] postures={"buckles","lookRight","pockets","lookLeft","folded","rest",
            "pockets","lookRight","buckles","lookLeft","rest","folded"};
        public void Pose(float time)
        {
            foreman.Play("folded",Repeat(.46f+time*.187f,1));
            for(int i=0;i<staff.Count;i++)
            {
                var worker=staff[i];
                bool wave=i==(frontRow%2==0?frontRow-1:Max(0,frontRow-2));
                string pose=wave?"acknowledge":postures[i];
                float t=wave?Clamp01((time-.26f)/4.8f):Repeat(i*.383f+time*(.174f+i*.0031f),1);
                worker.Play(pose,t);
            }
        }
        public void Dispose()
        {
            root.gameObject.SetActive(false);
            gravel?.Clear();haul?.Clear();cut?.Dispose();shade?.Dispose();
            UnityEngine.Object.Destroy(root.gameObject);
        }
    }
}
