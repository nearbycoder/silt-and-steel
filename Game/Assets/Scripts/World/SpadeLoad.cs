using UnityEngine;
using static UnityEngine.Mathf;
namespace Silt
{
    // Keep gravel in blade coordinates until it clears an edge. The transition
    // to the claim frame includes velocity from both the lift and the handle
    // roll. The same fixed steps can be replayed after resuming a career.
    sealed class SpadeLoad : GranularBed
    {
        const int Frames=324,Start=65;
        const float Dt=3.6f/Frames;
        struct Pose
        {
            public Vector3 p,g,a;
            public Quaternion r;
            public Vector3 Point(Vector3 q)=>p+r*q;
        }
        readonly Pose[][] motion={new Pose[Frames+1],new Pose[Frames+1]};
        readonly Transform root;
        readonly bool lite;
        int frame=-1,last=-1,deck=-1;
        float collected,total;
        int delivered;
        readonly int[] settling;
        public SpadeLoad(ModelBank bank,Rig owner,bool light)
            : base(bank,ModelBank.Empty("Handled pay",owner.root),"Scoop gravel",light?56:104,
                new Vector3(.34f,.39f,.6f),new Vector3(-.17f,-.731f,.609f),light?.057f:.046f,1,light)
        {
            root=owner.root.Find("Handled pay");root.gameObject.SetActive(false);
            lite=light;
            settling=new int[grains.Length];
            var blade=owner["Spade"];
            for(int tier=0;tier<2;tier++)
            {
                var samples=motion[tier];
                Vector3 previous=default,speed=default;
                for(int i=0;i<=Frames;i++){
                    owner.Play(tier==1?"feedBank":"shovel",i/(float)Frames);
                    var p=owner.root.InverseTransformPoint(blade.position);
                    var r=Quaternion.Inverse(owner.root.rotation)*blade.rotation;
                    Vector3 center=p+r*new Vector3(0,-.586f,.913f);
                    Vector3 v=(center-previous)/Dt;
                    samples[i]=new Pose{p=p,r=r,g=Quaternion.Inverse(r)*Physics.gravity,
                        a=i<=1?Vector3.zero:Quaternion.Inverse(r)*Vector3.ClampMagnitude((speed-v)/Dt,5)};
                    previous=center;speed=v;
                }
            }
        }
        void Fill(int cycle,int type)
        {
            last=cycle;frame=Start;deck=type;
            delivered=0;collected=total=0;
            for(int i=0;i<grains.Length;i++)
            {
                float a=i*2.399963f+cycle*.373f,d=Sqrt(Repeat((i+.5f)*2/grains.Length,1));
                float radius=(lite?.0229f:.0167f)*(.907f+.173f*Sin(a*.949f));
                float x=.098f*d*Cos(a),z=.917f+.141f*d*Sin(a);
                float height=Floor(x,z)+radius+(i>=grains.Length/2?radius*1.95f:0);
                grains[i]=new Grain{local=new Vector3(x,height,z),radius=radius,mass=radius*radius*radius};
                total+=grains[i].mass;
                settling[i]=0;
            }
        }
        // Reference section of the dished stamping exported by tools.py.
        static float Floor(float x,float z)
        {
            float edge=Min(1,Abs(x)*8.02f);
            float depth=z<.776f?-.589f+(.776f-z)*.817f:-.589f+(.776f-z)*.216f;
            return depth+edge*edge*edge*Lerp(.092f,.024f,InverseLerp(.91f,1.081f,z));
        }
        void Advance(int f)
        {
            var track=motion[deck==2?1:0];
            var blade=track[f];
            var before=track[f-1];
            var force=blade.g+blade.a*.431f;
            // Project gravity onto the centre plane. Wet material on the
            // blade transmits static friction through the rest of the wedge.
            var slope=new Vector3(force.x,0,force.z-force.y*.216f);
            var resistance=Vector3.ClampMagnitude(slope,Max(0,-force.y)*.872f);
            float contact=Clamp01(-force.y*.231f);
            ResetGrid();
            for(int i=0;i<grains.Length;i++)
            {
                ref var a=ref grains[i];
                if(a.arrived)continue;
                a.previous=a.local;
                a.velocity+=(force-resistance)*Dt;
                a.local+=a.velocity*Dt;
                Separate(i);
            }
            for(int i=0;i<grains.Length;i++)
            {
                ref var a=ref grains[i];
                if(a.arrived){
                    if(a.spent)continue;
                    if(settling[i]>0){
                        // Move the settled charge down through the mesh. The
                        // sluice carries it towards the lower end of the box.
                        int ticks=++settling[i];
                        if(deck==1)a.position.z-=.008f;
                        a.position.y-=ticks*.00042f;
                        if(ticks>12)a.spent=true;
                        continue;
                    }
                    a.velocity+=Physics.gravity*Dt;
                    a.position+=a.velocity*Dt;
                    float y=deck==0?.613f:deck==1?.831f:1.119f;
                    var q=a.position;
                    float x=q.x+(deck==0?.823f:1.025f);
                    float z=q.z-.949f;
                    bool caught=deck==0?x*x+z*z<.265f*.265f:Abs(x)<.481f&&Abs(z)<(deck==1?.304f:.567f);
                    if(q.y<=(caught?y:.003f)+a.radius){
                        if(caught){
                            collected+=a.mass;delivered++;
                            settling[i]=1;
                        }else a.spent=true;
                        a.position.y=(caught?y:0)+a.radius;
                        a.velocity=Vector3.zero;
                    }
                    continue;
                }
                var p=a.local;
                float floor=Floor(p.x,p.z)+a.radius;
                bool exit=Abs(p.x)>.124f||p.z>1.077f||p.z<.687f;
                if(!exit&&p.y<floor){
                    p.y=floor;
                    p.z-=force.y*.216f*Dt*Dt;
                }
                if(contact>.3f&&p.y<-.498f&&p.z>.721f&&p.z<1.017f)
                    p.x=Clamp(p.x,-.111f,.111f);
                a.local=p;
                a.position=blade.Point(p);
                a.velocity=Vector3.ClampMagnitude((p-a.previous)/Dt,1.38f);
                if(!exit){
                    a.velocity.x*=1-.419f*contact;
                    a.velocity.z*=1-.441f*contact;
                    if(a.velocity.y>0)a.velocity.y*=1-.334f*contact;
                }
                if(exit){
                    a.arrived=true;
                    var v=(a.position-before.Point(a.previous))/Dt;
                    a.velocity=Vector3.ClampMagnitude(v,1.48f);
                }
            }
            dirty=true;
        }
        void Seek(int plant,int f,int cycle)
        {
            int type=plant==1?1:plant==2||plant==3?2:0;
            if(last!=cycle||frame<Start||frame>f||type!=deck)Fill(cycle,type);
            while(frame<f)Advance(++frame);
        }
        public float Acceptance(int plant,int cycle)
        {
            Seek(plant,Frames,cycle);
            return total>0?Clamp01(collected/total):0;
        }
        public void Update(bool on,int plant,float phase,int cycle)
        {
            int f=Clamp(RoundToInt(phase*Frames),0,Frames);
            bool loaded=on&&f>Start;
            if(root.gameObject.activeSelf!=loaded)root.gameObject.SetActive(loaded);
            if(!loaded){frame=-1;return;}
            Seek(plant,f,cycle);
            Render();
        }
#if SILT_QA
        public int Total=>grains.Length;
        public int Released {get{int n=0;if(frame>=0)foreach(var g in grains)if(g.arrived)n++;return n;}}
        public int Delivered=>frame<0?0:delivered;
#endif
    }
}
