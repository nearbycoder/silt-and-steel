using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // Fine aggregate is integrated in the coordinates of the cut, independently
    // of the PhysX cobbles. A particle represents a small parcel of wet sand.
    // Only contacts are solved in the moving steel frame. A free parcel keeps
    // its inertia as the arm rotates away from it.
    sealed class Fines : GranularBed
    {
        readonly int across,rows,layers;
        readonly float size,width,diameter;
        readonly Transform root,hinge;
        readonly Matrix4x4 intoBin;
        readonly System.Random random=new System.Random(81956);
        Matrix4x4 previous;
        float weight,landed;
        bool active;
        public float Yield=>weight>0?Clamp01(landed/weight):0;
        public float Payload=>weight;
        public int Count=>grains.Length;
        static int Across(float span,bool small)=>Max(4,RoundToInt((span-.148f)/(small?.186f:.138f)));

        public Fines(ModelBank bank,Transform parent,Transform dipper,Transform bin,float span,float scale,bool small)
            : base(bank,parent,"Sand and chips",Across(span,small)*(small?12:24),
                new Vector3(span+.4f,1.89f,2.49f),new Vector3(-span*.5f-.29f,-1.291f,-1.61f),
                small?.186f:.138f,scale,small)
        {
            root=parent;hinge=dipper;size=scale;width=span;
            intoBin=bin.worldToLocalMatrix*root.localToWorldMatrix;
            diameter=small?.186f:.138f;
            across=Across(span,small);
            rows=small?6:8;layers=small?2:3;
        }
        float Range(float a,float b)=>a+(b-a)*(float)random.NextDouble();
        public void Pack(Vector3 position,Quaternion slope)
        {
            active=false;dirty=true;
            previous=hinge.worldToLocalMatrix*root.localToWorldMatrix;
            var place=root.worldToLocalMatrix*Matrix4x4.TRS(position,slope,Vector3.one*size);
            weight=landed=0;
            float step=(width-.17f)/across, length=1.158f/rows;
            int i=0;
            for(int k=0;k<layers;k++)
                for(int j=0;j<rows;j++)
                    for(int n=0;n<across;n++)
                    {
                        float radius=diameter*Range(.419f,.579f);
                        var v=new Vector3((n+.5f-across*.5f)*step+Range(-.018f,.018f),
                            -.803f+k*diameter+Range(-.023f,.024f),
                            -.971f+j*length+Range(-.023f,.023f));
                        float mass=4.18879f*Pow(radius*size,3)*1470;
                        grains[i++]=new Grain{attitude=Quaternion.identity,position=place.MultiplyPoint3x4(v),radius=radius,mass=mass};
                        weight+=mass;
                    }
        }

        public void Loosen()
        {
            previous=hinge.worldToLocalMatrix*root.localToWorldMatrix;
            active=true;
        }
        // Deposit wet material against the bucket floor, curved heel, back
        // and cheeks. The open lip has no artificial restraint. Inelastic
        // tangential friction is proportional to normal correction.
        void Dipper(ref Grain a)
        {
            var q=a.local;float r=a.radius;
            if(q.z< -1.18f||q.z>.624f||q.y>.154f||q.y< -1.152f||Abs(q.x)>width*.5f+.12f)return;
            float h=-.898f+Max(0,q.z-.086f)*.729f;
            float far=.445f+.116f*Min(0,q.y);
            float side=width*.5f-.038f;
            float lip=-.124f+Min(0,q.z+.167f)*.619f;
            if(a.previous.y< -1.017f||a.previous.z>.518f||Abs(a.previous.x)>width*.5f+.028f)return;
            if(q.y>lip+r)return;
            var before=q;
            q.y=Max(h+r,q.y);
            q.z=Min(far-r,q.z);
            q.x=Clamp(q.x,-side+r,side-r);
            var push=q-before;
            float d2=push.sqrMagnitude;
            if(d2>1e-11f){
                var slip=q-a.previous;
                var tangent=slip-push*(Vector3.Dot(push,slip)/d2);
                float friction=Min(.89f,.659f*Sqrt(d2/(tangent.sqrMagnitude+1e-7f)));
                q-=tangent*friction;
            }
            a.local=q;
        }

        public void Step(float dt)
        {
            if(!active||dt<=0)return;
            var frame=root.worldToLocalMatrix*hinge.localToWorldMatrix;
            var inv=frame.inverse;
            float rate=1/dt;
            ResetGrid();
            for(int i=0;i<grains.Length;i++){
                ref var a=ref grains[i];
                if(a.spent)continue;
                a.velocity.y-=9.81f*dt;
                a.previous=previous.MultiplyPoint3x4(a.position);
                a.local=inv.MultiplyPoint3x4(a.position+a.velocity*dt);
                Separate(i);
            }
            previous=inv;
            int moving=0;
            for(int i=0;i<grains.Length;i++){
                ref var a=ref grains[i];
                if(a.spent)continue;
                Dipper(ref a);
                Vector3 end=frame.MultiplyPoint3x4(a.local);
                var at=intoBin.MultiplyPoint3x4(end);
                if(Abs(at.x)<1.319f&&Abs(at.z)<1.319f&&at.y<2.367f&&at.y>1.61f){
                    if(!a.arrived){a.arrived=true;landed+=a.mass;}
                    if(at.y<1.811f){a.spent=true;continue;}
                }
                if(end.y<.018f||end.sqrMagnitude>1296){
                    end.y=.018f;a.spent=true;
                }
                // Position projection resolves penetration. Do not turn a
                // correction, in particular at a heel corner, into a launch.
                var speed=(end-a.position)*rate;
                if(Mathf.Abs(a.local.x)<width*.5f+.13f&&a.local.y> -1.1f&&a.local.y<.12f&&a.local.z> -1.17f&&a.local.z<.54f){
                    var carry=(frame.MultiplyPoint3x4(a.previous)-a.position)*rate;
                    speed=carry+Vector3.ClampMagnitude(Vector3.Lerp(a.velocity,speed,.638f)-carry,4.22f)*.978f;
                }
                var correction=speed-a.velocity;
                var slip=frame.MultiplyVector(a.local-a.previous)*rate;
                Spin(ref a,correction,slip,dt,Min(.358f,correction.magnitude*.481f));
                a.velocity=Vector3.ClampMagnitude(speed*.998f,16);
                a.position=end;
                moving++;
            }
            active=moving>0;
            dirty=true;
        }
#if SILT_QA
        public string Readout(){
            int contained=0,spent=0;
            float highest=-5,peak=0;
            Vector3 centroid=Vector3.zero;
            foreach(var a in grains){
                if(a.spent){spent++;continue;}
                if(Abs(a.local.x)<width*.5f+.03f && a.local.y> -1.08f && a.local.y<.18f && a.local.z<.59f && a.local.z> -1.21f)contained++;
                highest=Max(highest,a.local.y);
                peak=Max(peak,a.velocity.magnitude);
                centroid+=intoBin.MultiplyPoint3x4(a.position);
            }
            return $"held {contained}/{Count} spent {spent} top {highest:F2} speed {peak:F1} wet {centroid/Max(1,Count-spent)} landed {Yield:P1}";
        }
#endif
    }
}
