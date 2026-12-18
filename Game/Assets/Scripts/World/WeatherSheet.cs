using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Object=UnityEngine.Object;
using Random=System.Random;
namespace Silt
{
    // One transparent draw for drops, airborne dust, grit and windblown leaves.
    // Sky positions wrap in world coordinates, not screen coordinates. Travelling
    // through the rain changes the projected velocity of each streak.
    sealed class WeatherSheet
    {
        readonly struct Sample
        {
            public readonly float x,z,phase,rate,roll;
            public Sample(Random seed)
            {
                x=(float)seed.NextDouble();z=(float)seed.NextDouble();
                phase=(float)seed.NextDouble();rate=.731f+.532f*(float)seed.NextDouble();
                roll=2*PI*(float)seed.NextDouble();
            }
        }
        struct Puff
        {
            public Vector3 origin,roll;
            public Color shade;
            public float born,life,scale,side,seed,kind;
        }
        readonly Transform frame;
        readonly Mesh mesh;
        readonly MeshRenderer renderer;
        readonly Material material;
        readonly List<Vector3> points;
        readonly List<Vector4> tex;
        readonly List<Color32> colors;
        readonly List<int> faces;
        readonly Sample[] showers;
        readonly Puff[] airborne;
        readonly Random random=new Random(915711);
        readonly PoseTrack[] rain,fall,powder,runoff;
        int head;
        float time,amount,working;
        bool mobile;
        Vector3 cameraAt,right,up,forward;
        public WeatherSheet(ModelBank bank,bool lite)
        {
            mobile=lite;
            rain=bank.clips["downpour"].tracks;
            fall=bank.clips["drift"].tracks;
            powder=bank.clips["powder"].tracks;
            runoff=bank.clips["runoff"].tracks;
            frame=ModelBank.Empty("Rain and airborne gravel");
            material=new Material(Resources.Load<Shader>("Art/Weather"));
            mesh=new Mesh{name="Local conditions"};mesh.MarkDynamic();
            renderer=ModelBank.Show(frame,mesh,material,false);
            frame.gameObject.layer=4;
            renderer.enabled=false;
            showers=new Sample[lite?1728:3590];
            var seed=new Random(341567);
            for(int n=0;n<showers.Length;n++)showers[n]=new Sample(seed);
            airborne=new Puff[lite?114:278];
            int nmax=showers.Length+airborne.Length+118;
            points=new List<Vector3>(4*nmax);tex=new List<Vector4>(4*nmax);
            colors=new List<Color32>(4*nmax);faces=new List<int>(6*nmax);
        }
        public void Reset()
        {
            time=amount=working=head=0;
            System.Array.Clear(airborne,0,airborne.Length);
            renderer.enabled=false;
        }
        float Range(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
        static float Axis(float at,float eye,float span)=>Repeat(at-eye+span*.5f,span)+eye-span*.5f;
        static Vector3 Along(PoseTrack[] clip,float f)=>new Vector3(clip[0].At(f),clip[2].At(f),clip[1].At(f));
        void Quad(Vector3 p,Vector3 x,Vector3 y,Color32 tint,float kind,float seed)
        {
            int a=points.Count;
            points.Add(p-x-y);points.Add(p+x-y);points.Add(p+x+y);points.Add(p-x+y);
            for(int i=0;i<4;i++)colors.Add(tint);
            tex.Add(new Vector4(-1,-1,kind,seed));tex.Add(new Vector4(1,-1,kind,seed));
            tex.Add(new Vector4(1,1,kind,seed));tex.Add(new Vector4(-1,1,kind,seed));
            faces.Add(a);faces.Add(a+1);faces.Add(a+2);
            faces.Add(a);faces.Add(a+2);faces.Add(a+3);
        }
        void Drops(float seconds,float factor,bool cab,Vector3 velocity)
        {
            Color tint=new Color(.659f,.746f,.814f,1);
            const float span=21.3f;
            Vector3 focus=cameraAt+forward*(span*.29f);
            foreach(var s in showers){
                float timer=seconds*(.661f*s.rate)+s.phase;
                float cycle=Floor(timer),t=timer-cycle;
                var d=Along(rain,t);
                Vector3 p=new Vector3(
                    Axis(s.x*span+d.x+cycle*2.36f,focus.x,span),
                    Axis(d.y,focus.y,14),
                    Axis(s.z*span+d.z+cycle*.693f,focus.z,span));
                Vector3 ray=p-cameraAt;
                float ahead=Vector3.Dot(ray,forward);
                if(ahead<(cab?2.84f:.854f)||ray.sqrMagnitude>232)continue;
                float fade=Clamp01(3.45f-.262f*ahead)*Clamp01((ahead-.36f)*.591f);
                float radius=Max(.0031f,ahead*.00126f);
                var line=(new Vector3(.892f+1.31f*t,-9.06f,.419f)*s.rate-velocity)*.00742f;
                var width=Vector3.Cross(ray,line).normalized*radius;
                tint.a=fade*factor*(.155f+s.z*.292f);
                Quad(p,width,line,tint,0,s.x);
            }
        }
        void Leaves(float seconds,float breeze)
        {
            for(int i=0;i<(mobile?42:103);i++)
            {
                var s=showers[i];
                float t=Repeat(seconds*.213f*s.rate+s.phase,1);
                var drift=Along(fall,t);
                float x=Axis(s.x*31+drift.x,cameraAt.x,31);
                float z=Axis(s.z*31+drift.z,cameraAt.z,31);
                var p=new Vector3(x,Max(0,Valley.Height(x,z))+drift.y*(1+1.06f*s.z),z);
                if(Vector3.Dot(p-cameraAt,forward)<.97f)continue;
                var r=Quaternion.Euler(fall[3].At(t),fall[5].At(t)+s.roll*Rad2Deg,fall[4].At(t));
                Color c=Color.Lerp(new Color(.219f,.162f,.044f),new Color(.695f,.371f,.059f),s.z);
                float size=.038f+.041f*s.x;
                c.a=breeze*Clamp01(Min(t,1-t)*8);
                Quad(p,r*Vector3.right*size,r*Vector3.forward*size,c,1,s.phase);
            }
        }
        void Spawn(Vector3 p,Vector3 velocity,Color c,float radius,float life,float kind=2)
        {
            airborne[head]=new Puff{origin=p,roll=velocity,shade=c,born=time,life=life,
                scale=radius,side=Range(-1,1),seed=Range(0,25),kind=kind};
            head=(head+1)%airborne.Length;
        }
        void Wake(Valley valley,Chassis chassis,float speed,float dt)
        {
            float velocity=Abs(speed);
            if(velocity<1.7f){amount=0;return;}
            float intensity=InverseLerp(1.7f,19f,velocity);
            amount+=dt*Lerp(9,64,intensity)*(mobile?.59f:1);
            while(amount>=1){
                amount--;
                int j=2+random.Next(2);
                var at=chassis.Hub(j);
                if(Access.OnDeck(at.x,at.z))continue;
                at.y=Valley.Height(at.x,at.z)+.028f;
                Vector3 side=chassis.Across(j);side.y=0;side.Normalize();
                var fore=Vector3.Cross(side,Vector3.up)*Sign(speed);
                var origin=at-fore*Range(.023f,.132f)+side*Range(-.087f,.087f);
                float water=Max(valley.Rain,Clamp01(.96f-at.y*3.32f));
                float wet=Max(water,.568f*valley.Frost);
                float motion=Range(.32f,1.17f)*intensity;
                if(wet<.98f){
                    var tint=Color.Lerp(new Color(.283f,.201f,.147f),new Color(.556f,.373f,.229f),Range(0,1));
                    tint.a=(1-wet)*Range(.272f,.531f)*(.256f+.762f*intensity);
                    Spawn(origin,side*Range(-.58f,.58f)-fore*(.611f+motion*.822f),tint,
                        Range(.46f,1.336f)*(.43f+.64f*intensity),Range(.86f,2.233f));
                }
                if(intensity>.59f||wet>.39f)
                {
                    int drops=wet>.57f?5:1;
                    for(int k=0;k<drops;k++)
                    {
                        Vector3 spray=side*Range(-.779f,.571f)-fore*(.342f+Range(.639f,2.97f)*motion);
                        var col=Color.Lerp(new Color(.11f,.079f,.054f),new Color(.56f,.593f,.565f),water*Range(.39f,.91f));
                        col.a=1-water*.48f;
                        Spawn(origin,spray,col,Range(.005f,.017f)*(.71f+.386f*motion),Range(.263f,.831f)*(.58f+.52f*motion),3);
                    }
                }
            }
        }
        void Face(Pit pit,Operation op,float dt,Valley world)
        {
            if(pit.rig==null||op.Service>0||(!op.AutoWork&&op.Hands==0))return;
            float phase=(float)op.Phase;
            bool loading=phase>.138f&&phase<.315f;
            bool dropping=phase>.586f&&phase<.743f&&pit.gravel.Payload>.16f;
            if(!loading&&!dropping)return;
            var bucket=pit.rig["Bucket"];
            var at=bucket.TransformPoint(0,loading?-.851f:-.624f,-.647f);
            working+=dt*(mobile?18:33);
            while(working>=1){
                working--;
                float span=Range(-.767f,.759f);
                var p=at+bucket.right*span;
                p.y=Max(pit.root.position.y+.124f,p.y-.136f);
                var drift=bucket.right*span*.688f+pit.root.forward*Range(-.94f,.13f);
                Spawn(p,drift,new Color(.457f,.321f,.213f,Range(.109f,.304f)*(1-.913f*world.Rain)),Range(.333f,1.061f),Range(.843f,1.671f));
            }
        }
        public void Advance(float dt,Valley world,Pit pit,Operation operation,Chassis chassis,float speed)
        {
            if(dt<=0)return;
            time+=dt;
            if(chassis!=null)Wake(world,chassis,speed,dt);
            if((pit.center-cameraAt).sqrMagnitude<130*130 || time<3.1f)Face(pit,operation,dt,world);
        }
        void Airborne()
        {
            for(int i=0;i<airborne.Length;i++)
            {
                var a=airborne[i];
                float age=time-a.born;
                if(age<0||age>=a.life)continue;
                float u=age/a.life;
                if(a.kind>2.5f){
                    var flight=Along(runoff,u);
                    var d=a.roll*flight.x+Vector3.up*flight.y*a.life*a.life;
                    Vector3 at=a.origin+d;
                    if(Vector3.Dot(at-cameraAt,forward)<.31f)continue;
                    Quad(at,right*a.scale,up*(a.scale*1.294f),a.shade,a.kind,a.seed);
                    continue;
                }
                var offset=Along(powder,u);
                var p=a.origin+offset.x*a.roll+new Vector3(offset.z*a.side,offset.y*.89f,-offset.z*.29f);
                if(Vector3.Dot(p-cameraAt,forward)<.67f)continue;
                float extent=a.scale*(.139f+1.331f*offset.y);
                float angle=powder[3].At(u)*Deg2Rad*a.side+a.seed;
                var y=up*Cos(angle)+right*Sin(angle);
                var x=right*Cos(angle)-up*Sin(angle);
                var tint=a.shade;tint.a*=SmoothStep(0,1,Min(1,u*11))*(1-u)*(1-u);
                Quad(p,x*extent,y*extent,tint,2,a.seed);
            }
        }
        public void Render(Camera camera,Valley world,float seconds,bool field,bool cab,Vector3 velocity)
        {
            if(!field){renderer.enabled=false;return;}
            var t=camera.transform;
            cameraAt=t.position;right=t.right;up=t.up;forward=t.forward;
            points.Clear();tex.Clear();colors.Clear();faces.Clear();
            if(world.Rain>.013f)Drops(seconds,world.Rain,cab,velocity);
            if(world.Wind>.04f)Leaves(seconds,world.Wind);
            Airborne();
            renderer.enabled=points.Count!=0;
            if(!renderer.enabled)return;
            mesh.Clear();
            mesh.SetVertices(points);mesh.SetUVs(0,tex);mesh.SetColors(colors);
            mesh.SetTriangles(faces,0);
        }
        public void Dispose()
        {
            if(frame)Object.Destroy(frame.gameObject);
            if(material)Object.Destroy(material);
            if(mesh)Object.Destroy(mesh);
        }
    }
}
