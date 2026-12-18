using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // Coarse rejects leave the stacker at belt speed. The unscaled coordinates
    // here are those of the truck at its loading mark. The subframe translated
    // by Baku carries the wheels, the turn point of the bed and the lift ram.
    sealed class HaulCircuit : GranularBed
    {
        const float Period=40, FeedUntil=18.2f, Dt=1/48f;
        readonly Rig truck, driver;
        readonly Transform bed,frame,gate;
        readonly LooseGravel surface;
        readonly ushort[] grounded;
        // Count new spoil contacts separately from subsequent bounces.
        // The sound desk reads this monotonically increasing total.
        internal int Touchdowns { get; private set; }
        readonly Vector3 pileOrigin;
        readonly Quaternion toPile;
        float pileScale;
#if SILT_QA
        internal int FirstContacts,Rebounds,Rolls;
        internal float Deepest;
        internal bool VerifyHoist()
        {
            // Check both ends of each hydraulic section during the lift,
            // including subframes between authored samples. The minimum
            // remaining overlap is what matters at the tipping limit.
            float contact=0,axisError=0,lap=1,minGap=10,maxGap=0;
            var origin=frame.position;frame.position=Vector3.zero;
            try{
                foreach(var side in new[]{"L","R"}){
                    var grip=driver["Grip"+side];
                    var aim=new Vector3(-.711f+(side=="L"?-.186f:.186f),2.806f,2.128f);
                    var barrel=truck["Hoist"+side+"Barrel"];
                    var rod=truck["Hoist"+side+"Rod"];
                    var stage=truck["Stage"+side];
                    for(int n=0;n<=1920;n++){
                        truck.Play("tip",n/1920f);driver.Play("haulSeat",n/1920f);
                        var anchor=barrel.InverseTransformPoint(rod.position);
                        minGap=Min(minGap,anchor.z);maxGap=Max(maxGap,anchor.z);
                        float sleeve=stage.localPosition.z;
                        float low=1.385f-(.234f+sleeve);
                        float high=1.466f+sleeve-(anchor.z-1.115f);
                        lap=Min(lap,Min(low,high));
                        axisError=Max(axisError,new Vector2(anchor.x,anchor.y).magnitude);
                        contact=Max(contact,(Carrier.InverseTransformPoint(grip.position)-aim).magnitude);
                    }
                }
            }
            finally{
                frame.position=origin;truck.Play("tip",Time/Period);driver.Play("haulSeat",Time/Period);
            }
            Debug.Log($"[Hydraulics] 3842 samples. Hoist {minGap:F3} to {maxGap:F3} m, minimum engagement {lap*1000:F1} mm, off axis {axisError*1000:F3} mm, driver grip {contact*1000:F3} mm.");
            return lap>.26f&&minGap>1.82f&&maxGap>2.94f&&axisError<.001f&&contact<.0015f;
        }
#endif
        Vector3 gateTangent,gateNormal;
        readonly float diameter;
        readonly System.Random jitter=new System.Random(44826);
        Matrix4x4 previous;
        float carry,travel;
        int step,delivered;
        public float Time=>step*Dt;
        public bool Feeding=>Time<FeedUntil;
        public readonly Transform pile;
        public HaulCircuit(ModelBank art,Transform plant,bool small)
            : this(art,art.Create("Hauler",plant),small) {}
        HaulCircuit(ModelBank art,Rig rig,bool small)
            : base(art,rig.root,"Oversize",small?244:622,new Vector3(6,7,18),
                new Vector3(-3,-.6f,-16),small?.332f:.246f,1,small,true)
        {
            truck=rig;
            surface=art.Stock;grounded=new ushort[grains.Length];
            diameter=small?.332f:.246f;
            frame=truck.root;
            frame.localPosition=new Vector3(-11.693f,0,-1.91f);
            frame.localRotation=Quaternion.Euler(0,180,0);
            bed=rig["Bed"];gate=rig["Gate"];
            pile=art.Place("Tailings",frame,new Vector3(0,0,-11.67f),4);
            pileOrigin=pile.localPosition;toPile=Quaternion.Inverse(pile.localRotation);
            truck.Play("tip",0);
            driver=art.Create("Miner",Carrier);
            driver.Prop("Pan",false);driver.Prop("Spade",false);
            driver.root.localPosition=new Vector3(-.711f,1.723f,1.81f);
            driver.Play("haulSeat",0);
            previous=bed.worldToLocalMatrix*frame.localToWorldMatrix;
        }
        float Offset(float range)=>range*(float)(jitter.NextDouble()*2-1);

        void Feed()
        {
            // The stream is narrower than the side boards and leaves the head
            // pulley with a small spread in speed and direction.
            float f=Clamp01(Time/FeedUntil);
            int required=Min(grains.Length,CeilToInt(f*grains.Length));
            while(delivered<required)
            {
                float r=diameter*(.50f+Offset(.081f));
                // Three or four staggered discharge lanes prevent neighbours
                // from being born at the same point and ejecting one another.
                int lanes=diameter>.3f?3:4;
                float across=(delivered%lanes-(lanes-1)*.5f)*(diameter*1.1f)+Offset(.024f);
                grounded[delivered]=0;
                grains[delivered++]=new Grain{
                    attitude=Quaternion.identity,
                    spin=new Vector3(1.97f+across*2.1f,across*1.09f,-4.6f+across*1.149f),
                    position=new Vector3(-1.344f+.659f*across,5.701f+Offset(.033f),-.163f+.752f*across),
                    velocity=new Vector3(1.659f+Offset(.142f),.829f+Offset(.099f),-1.138f+Offset(.165f)),
                    radius=r,mass=r*r*r
                };
            }
        }
        // Inside the bed, use the kicked lip and forward bulkhead from the
        // Blender profile. The open end is unconstrained, even during braking.
        void Box(ref Grain a,Matrix4x4 inv,Matrix4x4 toWorld)
        {
            Vector3 last=previous.MultiplyPoint3x4(a.position);
            Vector3 q=inv.MultiplyPoint3x4(a.local);
            if(q.z< -1.127f || q.z>4.09f || last.y<.105f || q.y>2.33f ||
                Abs(last.x)>1.661f || last.z< -1.17f)return;
            float r=a.radius;
            var before=q;
            // Rotate the collision face with the hinged tailboard. Extending the
            // section a rim's width caps the seam between the lip and the board.
            var d=q-gate.localPosition;
            float along=Vector3.Dot(d,gateTangent);
            float gap=Vector3.Dot(d,gateNormal);
            if(along> -r*.72f&&along<1.128f+r&&gap<r+.039f&&gap> -.42f)
                q+=gateNormal*(r+.039f-gap);
            float floor=.28f+.019f*Max(0,q.z)+Max(0,-q.z-.066f)*.135f+Max(0,-q.z-.767f)*.275f;
            q.y=Max(q.y,floor+r);
            if(q.y<1.406f+q.z*.091f+r)
                q.x=Clamp(q.x,-1.548f+r,1.548f-r);
            q.z=Min(q.z,3.184f+.214f*q.y-r);
            Vector3 pressure=q-before;
            float norm=pressure.sqrMagnitude;
            if(norm>1e-11f)
            {
                Vector3 slide=q-last;
                Vector3 tangent=slide-pressure*(Vector3.Dot(pressure,slide)/norm);
                q-=tangent*Min(.94f,.607f*Sqrt(norm/(tangent.sqrMagnitude+1e-9f)));
                a.local=toWorld.MultiplyPoint3x4(q);
            }
        }
        float SpoilSurface(Vector3 p)
        {
            if(Abs(p.z-pileOrigin.z)>3.23f*pileScale)return 0;
            Vector3 q=toPile*(p-pileOrigin)/pileScale;
            return surface.Height(q.x,q.z)*pileScale;
        }
        void Land(int index,ref Grain a,ref Vector3 p,float h)
        {
            // Settle against the same rough surface used for the work boots.
            // A coarse piece rebounds and rolls downslope until friction and
            // inelastic contacts dissipate its speed. The load is waste here.
            float reach=Max(.094f,a.radius*.916f);
            var right=Vector3.right*reach;var fore=Vector3.forward*reach;
            var normal=h>.005f?new Vector3(
                SpoilSurface(p-right)-SpoilSurface(p+right),2*reach,
                SpoilSurface(p-fore)-SpoilSurface(p+fore)).normalized:Vector3.up;
            float closing=Vector3.Dot(normal,a.velocity);
            p.y=h+a.radius*.804f;
            float incoming=Max(0,-closing);
            float rebound=incoming>.911f?incoming*(.079f+.114f*(index%7)/6):0;
            Vector3 slide=a.velocity-normal*closing;
            // Wet gravel slips further on the face than on the packed apron.
            float friction=(h>.047f?.371f:.685f)+(index%9)*.027f;
            float drag=(incoming+rebound)*friction+.034f;
            float magnitude=slide.magnitude;
            a.velocity=slide*Max(0,1-drag/(magnitude+.00001f))+normal*rebound;
            if(grounded[index]==0)Touchdowns++;
#if SILT_QA
            if(grounded[index]==0)FirstContacts++;
            if(rebound>.152f)Rebounds++;
            if(grounded[index]==3&&magnitude>.57f)Rolls++;
            Deepest=Max(Deepest,Abs(p.x));
#endif
            ushort hits=++grounded[index];
            Spin(ref a,normal,slide,Dt,.441f);
            if((hits>=5&&a.velocity.sqrMagnitude<.038f)||hits>87){
                // The matrix incorporates grains resting on the wet heap.
                // Leave stray cobbles around its outside edge until the next run.
                a.velocity=Vector3.zero;a.spent=true;
                a.arrived=h>.056f;
            }
        }
        void Next()
        {
            if(++step>=Period/Dt){ step=0;delivered=0; }
            if(step<2 || Time>=19){
                truck.Play("tip",Time/Period);
                travel=Max(travel,-Carrier.localPosition.z);
            }
            pileScale=Max(.001f,pile.localScale.y);
            var toWorld=frame.worldToLocalMatrix*bed.localToWorldMatrix;
            var inv=toWorld.inverse;
            gateTangent=gate.localRotation*new Vector3(0,-.7941f,-.6078f);
            gateNormal=new Vector3(0,gateTangent.z,-gateTangent.y);
            if(Time<FeedUntil+Dt)Feed();
            ResetGrid();
            for(int i=0;i<delivered;i++)
            {
                ref Grain a=ref grains[i];
                if(a.spent)continue;
                a.velocity.y-=9.81f*Dt;
                a.local=a.position+a.velocity*Dt;
                // Until a stone passes below the canopy it is part of the
                // falling stream. Resolve contacts in and below the truck.
                if(a.position.y<3.796f)Separate(i);
            }
            for(int i=0;i<delivered;i++)
            {
                ref Grain a=ref grains[i];
                if(a.spent)continue;
                Box(ref a,inv,toWorld);
                Vector3 target=a.local;
                var change=(target-a.position)/Dt;
                a.velocity=Vector3.ClampMagnitude((a.velocity+Vector3.ClampMagnitude(change-a.velocity,6.3f)*.849f)*.996f,11.38f);
                float h=target.y<1.976f*pileScale+a.radius?SpoilSurface(target):0;
                if(target.y<h+a.radius*.804f)Land(i,ref a,ref target,h);
                else{
                    var carried=toWorld.MultiplyPoint3x4(previous.MultiplyPoint3x4(a.position));
                    var relative=(target-carried)/Dt;
                    var j=(change-a.velocity);
                    Spin(ref a,j,relative,Dt,Min(.284f,j.magnitude*.82f));
                }
                a.position=target;
                dirty=true;
            }
            previous=inv;
        }
        public void Advance(float dt)
        {
            carry+=dt;
            while(carry>=Dt){Next();carry-=Dt;}
            driver.Play("haulSeat",Time/Period);
            Render();
        }
        public Transform Carrier=>truck["Carrier"];
        // Track the extent of the backing manoeuvre. The haul route is
        // defined in the loading frame so it follows the plant scale and
        // the opposite bank without mirroring any ground textures.
        public void HaulTracks(int passes)
        {
            var forward=frame.forward/frame.lossyScale.x;
            Shader.SetGlobalVector("_Runout",new Vector4(frame.position.x,frame.position.z,forward.z,forward.x));
            Shader.SetGlobalFloat("_Ruts",passes>6?5.92f:travel);
        }
#if SILT_QA
        public int Settled{get{int n=0;foreach(var a in grains)if(a.spent)n++;return n;}}
        public int Pieces=>grains.Length;
        public int Held
        {
            get
            {
                int n=0;
                for(int i=0;i<delivered;i++)
                {
                    var p=previous.MultiplyPoint3x4(grains[i].position);
                    if(!grains[i].spent&&Abs(p.x)<1.62f&&p.y>.22f&&p.z> -1.13f&&p.z<3.76f)n++;
                }
                return n;
            }
        }
#endif
    }
}
