using UnityEngine;
using static UnityEngine.Mathf;
namespace Silt
{
    // Baku supplies the attitude, displacement, and lift of the pan. The gravel
    // and free surface are solved in bowl space. Height zero is the rolled rim
    // minus 36 mm. The inner wall flares out from a 119 mm flat at its foot.
    sealed class PanCharge : GranularBed
    {
        const int Segments=56, Rings=11, Samples=192;
        const float Bottom=-.0465f, Lip=.032f, Reach=.203f;
        const float Dt=3.15f/Samples;
        struct Sample
        {
            public Vector3 gravity,force;
            public float depth,swirl;
        }
        readonly Sample[] poses=new Sample[Samples+1];
        readonly Vector3[] water=new Vector3[(Segments+1)*Rings];
        readonly Color32[] spray=new Color32[(Segments+1)*Rings];
        readonly Mesh skin;
        readonly Material rinse;
        readonly Transform pan;
        readonly int gangue;
        readonly Vector2[] response;
        readonly Rig owner;
        Sample live;
        Vector3 oldPosition,oldVelocity;
        int escaped;
        float goldMass,escapedMass;
        public float GravelOut=>escaped/(float)gangue;
        public float Retained=>goldMass>0?Clamp01(1-escapedMass/goldMass):1;
        readonly Rig bath;
        readonly bool small;
        int frame=-1,lastCycle=-1;
        float toBed;
        public PanCharge(ModelBank art,Rig owner,bool lightweight)
            : base(art,owner["Pan"],"Wash gravel and placer gold",lightweight?132:252,
                new Vector3(.453f,.179f,.453f),new Vector3(-.224f,-.062f,-.224f),
                lightweight?.023f:.018f,1,lightweight,heavy:lightweight?24:36)
        {
            this.owner=owner;
            gangue=lightweight?108:216;
            response=new Vector2[gangue];
            small=lightweight;
            pan=owner["Pan"];
            bath=art.Create("PanTub",owner.root);bath.Visible(false);
            var gauge=owner["Slurry"];
            var previous=Vector3.zero;var movement=Vector3.zero;
            float twist=0;
            for(int i=0;i<=Samples;i++)
            {
                owner.Play("pan",i/(float)Samples);
                Vector3 at=pan.position;
                Vector3 v=(at-previous)/Dt;
                var phi=gauge.localEulerAngles.y;
                poses[i]=new Sample{
                    depth=Clamp(gauge.localPosition.y*1.301f-.0207f,-.044f,.033f),
                    gravity=pan.InverseTransformDirection(Physics.gravity),
                    force=i>1?Vector3.ClampMagnitude(pan.InverseTransformDirection((movement-v)/Dt),4.18f):Vector3.zero,
                    swirl=i>0?DeltaAngle(twist,phi)*Deg2Rad/Dt:0
                };
                movement=v;previous=at;twist=phi;
            }
            var faces=new int[Segments*(Rings-1)*6];
            int cursor=0;
            for(int row=0;row<Rings-1;row++)
            for(int j=0;j<Segments;j++)
            {
                int v=row*(Segments+1)+j,b=v+Segments+1;
                faces[cursor++]=v;faces[cursor++]=b;faces[cursor++]=b+1;
                faces[cursor++]=v;faces[cursor++]=b+1;faces[cursor++]=v+1;
            }
            skin=new Mesh{name="Pan water"};skin.MarkDynamic();
            skin.vertices=water;skin.triangles=faces;
            skin.bounds=new Bounds(Vector3.zero,new Vector3(1,1.5f,1));
            rinse=new Material(Resources.Load<Shader>("Art/Rinse"));
            ModelBank.Show(ModelBank.Empty("Spill",pan),skin,rinse,false);
        }

        void Scoop(int cycle)
        {
            float seed=Repeat(cycle*.7321f,1)*6.283f;
            escaped=0;
            escapedMass=goldMass=0;
            for(int i=0;i<grains.Length;i++)
            {
                float t=i*2.399963f+seed;
                bool heavy=i>=gangue;
                float dist=heavy?.086f*Sqrt((i-gangue+.5f)/(grains.Length-gangue)):
                    .112f*Sqrt(Repeat((i+.5f)*2/gangue,1));
                float r=heavy?(small?.0049f:.0041f)*(.9f+.393f*Sin(t*2.67f)):
                    (small?.0105f:.0085f)*(.856f+.269f*Sin(t*3.373f));
                // Each particle represents a parcel. The heavy parcels have
                // about 7.3 times the density of the dominant quartz gravel.
                float mass=r*r*r*(heavy?7.28f:1);
                float height=heavy?r*.52f:r+.004f+(i>=gangue/2?.021f:0);
                if(heavy)goldMass+=mass;
                else response[i]=new Vector2(Sin(t*4.7f)*.28f,Repeat(.71191f*i+.017f*cycle,1));
                grains[i]=new Grain{position=new Vector3(dist*Cos(t),Bottom+height,dist*Sin(t)),
                    radius=r,mass=mass};
            }
            dirty=true;frame=0;lastCycle=cycle;
        }
        static Vector2 Tilt(Sample p)
        {
            var gravity=p.gravity+p.force*.167f;
            return Vector2.ClampMagnitude(new Vector2(gravity.x,gravity.z)/Max(7,-gravity.y),.382f);
        }
        void Wash(int index)
        {
            float u=index/(float)Samples;
            float flow=SmoothStep(0,1,InverseLerp(.114f,.51f,u))*(1-SmoothStep(0,1,InverseLerp(.67f,.8f,u)));
            Integrate(poses[index],flow,Dt,0,false);
        }
        void Integrate(Sample sample,float flow,float dt,float scour,bool manual)
        {
            Vector2 pitch=Tilt(sample);
            float stream=Max(0,pitch.y)*3.2f;
            ResetGrid();
            for(int i=0;i<grains.Length;i++)
            {
                ref var a=ref grains[i];
                if(a.spent)continue;
                var q=a.position;
                var velocity=a.velocity;
                if(a.arrived)
                {
                    velocity+=sample.gravity*dt;
                    a.local=q+velocity*dt;
                }
                else
                {
                    float immersed=Clamp01((sample.depth+q.x*pitch.x+q.z*pitch.y-q.y+.009f)*51);
                    float washout=(.571f+.382f*immersed)*flow;
                    Vector3 current=new Vector3(q.z*sample.swirl*.466f,-.048f,-q.x*sample.swirl*.466f);
                    current.z+=washout*(.326f+stream*1.335f);
                    Vector3 impulse=sample.gravity+sample.force*.861f;
                    if(i>=gangue)
                    {
                        // Flakes settle quickly and slide against the pan.
                        // An excessive tilt can still scour them out over the riffles.
                        float grit=Clamp01((a.radius-.002f)*255);
                        float carry=Clamp01(scour*(1.15f-grit*.71f));
                        velocity+=(sample.gravity+.56f*sample.force)*dt;
                        velocity=Vector3.Lerp(velocity,current*(.063f+.94f*carry),.06f+.36f*carry);
                        if(q.y<Bottom+Max(0,q.magnitude-.127f)*.94f+a.radius*1.6f)
                        {
                            float friction=.391f+.498f*carry;
                            velocity.x*=friction;velocity.z*=friction;
                        }
                    }
                    else
                    {
                        // Different sizes leave in several ribbons. A coarse
                        // stone uptilt of a pressed rib lingers in its lee.
                        var drag=response[i];
                        float side=Clamp01(30*(q.z-.116f))*Clamp01((.191f-q.z)*51);
                        float riffle=side*(1-Abs(Repeat(q.z*102.04f,1)*2-1));
                        current.x+=drag.x*washout*(manual?1:.47f);
                        float speed=manual?.43f+.49f*drag.y:.85f+.22f*drag.y;
                        current.z*=speed*(1-riffle*(manual?.391f:.19f));
                        velocity+=impulse*dt;
                        velocity=Vector3.Lerp(velocity,current,.065f+.247f*immersed+.123f*washout);
                    }
                    a.local=q+velocity*dt;
                    Separate(i);
                }
                a.velocity=velocity;
            }
            for(int i=0;i<grains.Length;i++)
            {
                ref var a=ref grains[i];
                if(a.spent)continue;
                var q=a.local;
                float d=Sqrt(q.x*q.x+q.z*q.z);
                if(!a.arrived)
                {
                    float floor=Bottom+Max(0,d-.119f)*.968f;
                    float support=i>=gangue?a.radius*.46f:a.radius;
                    if(q.y<floor+support)
                    {
                        float depth=floor+support-q.y;
                        float projection=d>.119f?.485f:0;
                        q.y+=depth*(1-projection);
                        if(d>.119f)
                        {
                            float s=Max(0,1-depth*projection/d);
                            q.x*=s;q.z*=s;
                        }
                        if(q.y<Bottom+support)q.y=Bottom+support;
                    }
                    if(q.x*q.x+q.z*q.z>Reach*Reach)
                    {
                        a.arrived=true;
                        a.velocity+=new Vector3(q.x,0,q.z)*.571f;
                        if(i>=gangue)escapedMass+=a.mass;
                        else escaped++;
                    }
                }
                if(a.arrived&&(q.y< -.249f||d>.49f))a.spent=true;
                a.velocity=Vector3.ClampMagnitude(Vector3.Lerp(a.velocity,(q-a.position)/dt,.823f),3);
                a.position=q;
            }
            dirty=true;
        }
        // Intersect the liquid plane with the sloped wall for each azimuth.
        // On the low side, continue the flow over the lip as a falling sheet.
        void Surface(Sample sample,float phase,bool strong,float density)
        {
            Vector2 pitch=Tilt(sample);
            float center=Min(sample.depth,Lip+.013f-Reach*pitch.magnitude);
            for(int i=0;i<=Segments;i++)
            {
                float theta=i*2*PI/Segments;
                Vector3 outwards=new Vector3(Sin(theta),0,Cos(theta));
                float slope=outwards.x*pitch.x+outwards.z*pitch.y;
                float limit=Clamp((.119f+center+.048f)/(1-slope),.022f,Reach);
                float pour=SmoothStep(0,1,InverseLerp(Lip,Lip+.014f,center+Reach*slope));
                for(int j=0;j<Rings;j++)
                {
                    float f=Min(j,6)/6f;
                    float r=f*limit;
                    float y=center+slope*r;
                    float ripple=Sin(phase*81+theta*4+f*10)*.0022f+Sin(phase*55-theta*3+f*16)*.0016f;
                    y+=ripple*f;
                    float thickness=y-Bottom-Max(0,r-.119f)*.977f;
                    float alpha=Clamp01(thickness*73);
                    float froth=0;
                    if(j>6)
                    {
                        float t=(j-6)*.25f;
                        alpha=pour*(1-t*.712f);
                        r+=pour*t*(.088f+.026f*Sin(theta*5+phase*81));
                        y-=pour*t*t*toBed;
                        froth=t*.61f;
                    }
                    else froth=f*f*.163f+Max(0,ripple*71);
                    int id=j*(Segments+1)+i;
                    water[id]=outwards*r+Vector3.up*y;
                    spray[id]=new Color(density,froth,Min(1,thickness*16),alpha);
                }
            }
            skin.vertices=water;skin.colors32=spray;
            rinse.SetVector("_Rinse",new Vector4(phase,Sin(phase*17.1f)*.201f,density,strong?1:0));
        }
        public void Update(bool working,bool dry,float phase,int cycle,bool strong)
        {
            bath.Visible(working&&dry);
            if(!working)return;
            int current=Clamp(RoundToInt(phase*Samples),0,Samples);
            if(frame<0||frame>current||cycle!=lastCycle)Scoop(cycle);
            while(frame<current)Wash(++frame);
            toBed=Max(.035f,pan.position.y-(dry?bath.root.position.y+.191f:0)+.044f);
            if(!Application.isBatchMode)Surface(poses[frame],phase,strong,1-SmoothStep(0,1,InverseLerp(.365f,.812f,phase)));
            Render();
        }
        public void StartHand(int cycle)
        {
            Scoop(cycle);frame=-1;
            owner.HoldPan(Vector2.zero);
            oldPosition=owner.root.InverseTransformPoint(pan.position);
            oldVelocity=Vector3.zero;
            live=new Sample{depth=.024f,gravity=pan.InverseTransformDirection(Physics.gravity)};
        }
        public void Grip(Vector2 grip,float motion,float flush,float dt)
        {
            owner.HoldPan(grip);
            var p=owner.root.InverseTransformPoint(pan.position);
            var velocity=(p-oldPosition)/dt;
            var a=Vector3.ClampMagnitude((oldVelocity-velocity)/dt,5.148f);
            oldPosition=p;oldVelocity=velocity;
            live.gravity=pan.InverseTransformDirection(Physics.gravity);
            live.force=pan.InverseTransformDirection(owner.root.TransformDirection(a));
            live.swirl=motion*1.04f;
            live.depth=Min(.028f-.014f*flush,.027f-.067f*GravelOut);
            float over=SmoothStep(0,1,InverseLerp(.79f,.989f,grip.y));
            Integrate(live,flush,dt,over,true);
        }
        public void ShowHand(bool dry,float elapsed,bool clean)
        {
            bath.Visible(dry);
            toBed=Max(.036f,pan.position.y-(dry?bath.root.position.y+.191f:0)+.044f);
            if(!Application.isBatchMode)Surface(live,elapsed*.296f,clean,1-GravelOut);
            Render();
        }
#if SILT_QA
        public int Washed=>escaped;
        public int Total=>gangue;
#endif
    }
}
