using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // The chassis follows the fitted plane of four contacts. Each hub displaces
    // within the travel of its own spring, a separate degree of freedom from roll.
    sealed class Chassis
    {
        readonly Valley valley;
        readonly Transform frame,bars,helm,needle,tach;
        readonly PoseTrack[] gauges;
        readonly Transform[] tires=new Transform[4];
        readonly Vector3[] home=new Vector3[4];
        readonly float[] ground=new float[4];
        readonly float track,baseLength,limit,radius;
        readonly PoseTrack[] steering,travel;
        float height,heave,previousSpeed,transfer;
        Quaternion tilt;
        bool settled;
        public Vector3 Hub(int wheel)=>tires[wheel].position;
        public Vector3 Across(int wheel)=>tires[wheel].right;
        public Chassis(ModelBank art,Rig vehicle,bool quad,Valley valley)
        {
            this.valley=valley;
            frame=vehicle.root;bars=vehicle["Bars"];helm=vehicle["Helm"];
            needle=vehicle["Needle"];tach=vehicle["Tach"];
            gauges=art.clips["truckWheel"].tracks;
            steering=art.clips["steering"].tracks;
            travel=art.clips["travel"].tracks;
            for(int i=0;i<4;i++)
            {
                tires[i]=vehicle[travel[i].part];home[i]=tires[i].localPosition;
            }
            track=home[1].x-home[0].x;
            baseLength=home[0].z-home[2].z;
            radius=home[0].y;
            limit=quad?.106f:.15f;
        }
        float HeightUnder(Vector3 point,Vector3 fore)
        {
            // Approximate the contact patch on both sides of the vertical through the hub.
            var v=fore*radius*.475f;
            float center=valley.GroundUnder(point);
            float sides=Max(valley.GroundUnder(point+v),valley.GroundUnder(point-v));
            return Max(-.225f,Max(center,sides-radius*.12f));
        }
        public void Sit(Vector3 at,float heading,float speed,float turn,float dt,bool reset)
        {
            Quaternion straight=Quaternion.Euler(0,heading,0);
            Vector3 forward=straight*Vector3.forward;
            float sum=0;
            for(int i=0;i<4;i++)
            {
                Vector3 contact=at+straight*home[i];
                ground[i]=HeightUnder(contact,forward);sum+=ground[i];
            }
            var toward=(ground[0]+ground[1]-ground[2]-ground[3])/(2*baseLength);
            var cross=(ground[1]+ground[3]-ground[0]-ground[2])/(2*track);
            float accel=dt>1e-5f?(speed-previousSpeed)/dt:0;
            previousSpeed=speed;
            transfer=Lerp(transfer,Clamp(accel*.085f,-1.4f,1.4f),1-Exp(-dt*8));
            var body=Quaternion.FromToRotation(Vector3.up,new Vector3(-cross,1,-toward).normalized)*
                Quaternion.Euler(-transfer,0,turn*Min(Abs(speed)*.31f,2.68f));
            float average=sum*.25f;
            if(!settled||reset)
            {
                height=average;heave=0;tilt=body;settled=true;
            }
            else
            {
                height=SmoothDamp(height,average,ref heave,.067f,40,dt);
                height=Clamp(height,average-limit*.81f,average+limit*.79f);
                tilt=Quaternion.Slerp(tilt,body,1-Exp(-dt*18));
            }
            at.y=height;
            frame.SetPositionAndRotation(at,straight*tilt);
            float steeringPhase=.5f+.5f*turn;
            if(bars)bars.localRotation=Quaternion.Euler(0,-steering[0].At(steeringPhase),0);
            if(helm){
                helm.localRotation=Quaternion.AngleAxis(-gauges[0].At(steeringPhase),new Vector3(0,-.221f,.975f));
                float kmh=Abs(speed)*3.6f;
                needle.localRotation=Quaternion.AngleAxis(-gauges[1].At(kmh/160),Vector3.forward);
                float rpm=Min(6800,804+kmh*52/(1+.28f*Floor(kmh/32))+Clamp(transfer,0,1)*760);
                tach.localRotation=Quaternion.AngleAxis(-gauges[2].At(rpm/8000),Vector3.forward);
            }
            for(int i=0;i<4;i++)
            {
                var p=frame.TransformPoint(home[i]-Vector3.up*radius);
                float u=InverseLerp(-limit,limit,(ground[i]-p.y)/Max(.42f,frame.up.y));
                tires[i].localPosition=home[i]+Vector3.up*(travel[i].At(u)*limit/.106f);
                if(i<2)tires[i].localRotation=Quaternion.Euler(0,-steering[i+1].At(steeringPhase),0)*tires[i].localRotation;
            }
            Vector4 Pair(int i){
                Vector3 a=tires[i].position,b=tires[i+1].position;
                return new Vector4(a.x,a.z,b.x,b.z);
            }
            Shader.SetGlobalVector("_FrontAxle",Pair(0));
            Shader.SetGlobalVector("_RearAxle",Pair(2));
        }
    }
}
