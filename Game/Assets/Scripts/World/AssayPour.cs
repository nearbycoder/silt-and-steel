using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // A sealed week's weight is immutable. Replay the same sample on reload and
    // read the fraction which has actually crossed the surface of the scale.
    // All distances are measured in the scale's own metre frame.
    sealed class AssayPour
    {
        struct Flake
        {
            public Vector3 lip,velocity;
            public float offset,release,flight,bounce,spin,twist,radius;
        }
        readonly Rig rig;
        readonly Mesh mesh;
        readonly GameObject stream;
        readonly Flake[] grain;
        readonly Vector3[] point,normal,seed;
        readonly PoseTrack x,y,z,spin,twist;
        readonly Vector3 neutral;
        float amount;
        int count;
        public float Reading {get;private set;}

        public AssayPour(ModelBank art,Rig display,bool small)
        {
            rig=display;
            var lamp=ModelBank.Empty("Inspection lamp",rig.root);
            lamp.localPosition=new Vector3(-.307f,.314f,-.306f);
            lamp.localRotation=Quaternion.LookRotation(new Vector3(.32f,-.237f,.277f));
            var bulb=lamp.gameObject.AddComponent<Light>();
            bulb.type=LightType.Spot;
            bulb.spotAngle=78;bulb.innerSpotAngle=31;bulb.range=3.02f;
            bulb.color=new Color(1,.871f,.694f);bulb.intensity=1.136f;
            bulb.shadowNearPlane=.061f;bulb.shadowBias=.058f;bulb.shadowNormalBias=.307f;
            bulb.shadowStrength=.713f;bulb.shadows=small?LightShadows.None:LightShadows.Soft;
            var tracks=art.clips["jar"].tracks;
            PoseTrack Axis(int a)=>System.Array.Find(tracks,t=>t.part=="Scoop"&&t.axis==a);
            x=Axis(3);y=Axis(5);z=Axis(4);
            neutral=rig["Scoop"].localPosition;
            spin=art.clips["flake"].tracks[0];twist=art.clips["flake"].tracks[1];
            grain=new Flake[small?228:424];
            mesh=new Mesh{name="Assay  /  free gold"};
            mesh.MarkDynamic();
            point=new Vector3[grain.Length*7];normal=new Vector3[point.Length];seed=new Vector3[point.Length];
            var swatch=new Color32[point.Length];
            var face=new int[grain.Length*30];
            var shape=new System.Random(339);
            int[] ore={0xffcc55,0xeab042,0xeab233,0xffdf88,0xf1c05b,0xe6a243,0xfec956};
            int index=0;
            for(int i=0;i<grain.Length;i++)
            {
                int first=i*7;
                Color32 shade=Valley.C(ore[shape.Next(ore.Length)],114);
                seed[first]=new Vector3(.11f,.39f,-.06f);
                seed[first+1]=new Vector3(-.12f,-.38f,.04f);
                swatch[first]=swatch[first+1]=shade;
                for(int j=0;j<5;j++)
                {
                    float a=2*PI*j/5;
                    float spread=.812f+.36f*(float)shape.NextDouble();
                    int b=first+j+2,c=first+(j+1)%5+2;
                    seed[b]=new Vector3(Sin(a)*spread,.19f*((float)shape.NextDouble()-.5f),Cos(a)*spread*.668f);
                    swatch[b]=shade;
                    face[index++]=first;face[index++]=b;face[index++]=c;
                    face[index++]=first+1;face[index++]=c;face[index++]=b;
                }
            }
            mesh.vertices=point;mesh.normals=normal;mesh.colors32=swatch;mesh.triangles=face;
            mesh.bounds=new Bounds(new Vector3(.16f,.237f,0),new Vector3(.84f,.54f,.46f));
            stream=ModelBank.Empty("Free gold",rig.root).gameObject;
            ModelBank.Show(stream.transform,mesh,art.paint,false);
        }
        public void Begin(double grams,int week)
        {
            Reading=0;
            amount=grams>0?Clamp(.237f+Pow((float)grams/6500,.32f)*.75f,.237f,1.06f):0;
            count=RoundToInt(grain.Length*Min(1,.31f+amount*.73f));
            if(grams<=0){count=0;return;}
            var random=new System.Random(week*4871+259);
            float R(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
            for(int i=0;i<count;i++)
            {
                float k=(i+R(.01f,.99f))/count;
                ref Flake f=ref grain[i];
                // A gradual start, a denser centre to the pour and a few strays.
                f.release=.214f+1.532f*(.311f*k+.689f*Acos(1-2*k)/PI);
                float t=f.release*.45f;
                f.offset=R(-.0067f,.0067f)*Sqrt(amount);
                f.lip=neutral+new Vector3(x.At(t),y.At(t)+.002f,z.At(t)+f.offset);
                float r=Sqrt(R(.002f,1))*.047f*amount*Pow(k,.33333f);
                float az=R(0,2*PI);
                float height=.1f+Max(0,.021f*amount*Pow(k,.33333f)-.34f*r);
                float u=R(-.233f,-.064f);
                f.flight=(u+Sqrt(u*u+19.62f*(f.lip.y-height)))/9.81f;
                f.velocity=new Vector3((r*Cos(az)-f.lip.x)/f.flight,u,(-.022f+r*Sin(az)-f.lip.z)/f.flight);
                f.bounce=R(.041f,.083f);f.spin=R(.76f,1.234f);f.twist=R(0,360);
                f.radius=R(.00117f,.00336f)*Lerp(.736f,1.14f,amount);
            }
            System.Array.Clear(point,0,point.Length);
        }
        public void Pose(float time)
        {
            bool active=time<=2.14f&&count>0;
            rig.Prop("Scoop",active);
            if(stream.activeSelf!=active)stream.SetActive(active);
            int landed=0,released=0;
            if(active)
            {
                var scoop=rig["Scoop"];
                for(int i=0;i<count;i++)
                {
                    ref Flake f=ref grain[i];
                    float age=time-f.release,after=age-f.flight;
                    if(age>=0)released++;
                    if(after>=0)landed++;
                    int b=i*7;
                    if(age<-.165f||after>f.bounce){
                        for(int j=b;j<b+7;j++)point[j]=Vector3.zero;
                        continue;
                    }
                    Vector3 p;
                    float a=Clamp01(age/(f.flight+f.bounce));
                    Quaternion rot;
                    if(age<0)
                    {
                        float dist=-age*(.829f+age*1.47f);
                        p=scoop.localPosition+scoop.localRotation*new Vector3(dist,.002f+.128f*dist,f.offset);
                        rot=scoop.localRotation*Quaternion.Euler(0,f.twist,0);
                    }
                    else
                    {
                        float t=Min(age,f.flight);
                        p=f.lip+f.velocity*t;
                        p.y-=4.905f*t*t;
                        if(after>0){
                            p.y+=4.905f*after*(f.bounce-after);
                            p.x+=.23f*f.velocity.x*after;
                            p.z+=.23f*f.velocity.z*after;
                        }
                        rot=Quaternion.Euler(-spin.At(a)*f.spin,f.twist-twist.At(a),33*(1-a));
                    }
                    for(int j=b;j<b+7;j++)
                    {
                        var q=rot*seed[j];
                        point[j]=p+q*f.radius;
                        normal[j]=q.normalized;
                    }
                }
                mesh.vertices=point;mesh.normals=normal;
                float left=1-released/(float)count;
                rig.Prop("Packet",left>.001f);
                rig["Packet"].localScale=new Vector3(Pow(left,.46f),Pow(left,.28f),Pow(left,.26f))*Lerp(.665f,1,amount);
            }
            Reading=count==0?SmoothStep(0,1,Clamp01((time-.19f)*.545f)):active?landed/(float)count:1;
            rig.Prop("Cleanout",Reading>0&&count>0);
            float footprint=amount*Pow(Reading,.33333f);
            Shader.SetGlobalFloat("_GoldShadow",footprint);
            if(count>0)rig["Cleanout"].localScale=Vector3.one*footprint;
        }
    }
}
