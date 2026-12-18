using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    public sealed partial class Valley
    {
        // Four reusable circuits. The tower's two yokes and the headlamps
        // share the limit. A single pair of tower heads can stay live as
        // a vehicle enters the yard. The cab light follows the slewing house.
        readonly Light[] lamps = new Light[4];
        Transform tower, transport, roof;
        Rig drivingCab,workingCab;
        float motorStart,parkAt;
        bool winding;
        public enum BeamMode { Auto, Low, High, Off }
        public BeamMode headlights;
        public bool LightsOn{get;private set;}
#if SILT_QA
        public void ResetSweep(float now){winding=false;motorStart=parkAt=now;}
#endif
        // Finish the return stroke between changes in weather. Both the glass
        // and linkage take their phase from this same motor, even at 30 fps.
        void Windscreens(float now)
        {
            const float period=1.56f;
            if(Rain>.09f){
                winding=true;
                float elapsed=Max(0,now-motorStart)/period;
                parkAt=motorStart+(Floor(elapsed)+.8f)*period;
            }
            else if(!winding||now>=parkAt){
                winding=false;
                motorStart=now;
            }
            float phase=winding?Repeat((now-motorStart)/period,1):0;
            drivingCab?.Sweep(phase,true);
            workingCab?.Sweep(phase,false);
            Shader.SetGlobalVector("_Wipe",new Vector4(phase,Repeat(now,4096),0,0));
        }
        internal void Connect(Pit pit,Rig vehicle)
        {
            tower=pit.tower;
            drivingCab=vehicle?["WiperL"]?vehicle:null;
            workingCab=pit.rig;
            transport=vehicle?.root;
            roof=pit.rig?["Station"];
        }
        void WorkLights(Operation state,Vector3 observer,float strength)
        {
            if(Application.isBatchMode)return;
            int live=0;
            void Beam(string name,Transform t,Vector3 offset,Vector3 angles,Color tint,float power,
                      float reach,float inner,float outer,bool shadow,float overridePower=-1)
            {
                if(live>=lamps.Length)return;
                var bulb=lamps[live];
                if(!bulb){
                    bulb=ModelBank.Empty(name,root).gameObject.AddComponent<Light>();
                    bulb.type=LightType.Spot;
                    bulb.cullingMask &= ~(1<<Turntable.Layer);
                    bulb.shadowNearPlane=.21f;
                    bulb.shadowBias=.084f;
                    bulb.shadowNormalBias=.49f;
                    bulb.shadowStrength=.78f;
                    lamps[live]=bulb;
                }
                live++;bulb.enabled=true;
                bulb.transform.SetPositionAndRotation(t.TransformPoint(offset),t.rotation*Quaternion.Euler(angles));
                bulb.range=reach;
                bulb.spotAngle=outer;bulb.innerSpotAngle=inner;
                bulb.color=tint;bulb.intensity=power*(overridePower>=0?overridePower:strength);
                bulb.shadows=!small&&shadow&&sun.shadows!=LightShadows.None?LightShadows.Soft:LightShadows.None;
            }
            bool driving=state.Riding&&transport&&!state.Awaiting;
            float beam=headlights switch{
                BeamMode.Auto=>strength,
                BeamMode.Low=>.94f,BeamMode.High=>1,_=>0};
            bool main=headlights==BeamMode.Auto||headlights==BeamMode.High;
            LightsOn=driving&&beam>.012f;
            var nose=driving?transport.TransformPoint(0,state.Ride<3?.687f:1.002f,state.Ride<3?1.083f:2.865f):Vector3.zero;
            Shader.SetGlobalVector("_DrivingLight",driving?new Vector4(nose.x,nose.y,nose.z,beam):new Vector4(0,0,0,-1));
            if((strength>.012f||LightsOn)&&!state.Awaiting){
                if(LightsOn)
                {
                    bool quad=state.Ride<3;
                    for(int i=-1;i<=1;i+=2){
                        Vector3 lens=quad?new Vector3(.339f*i,.687f,1.083f):new Vector3(.712f*i,1.002f,2.865f);
                        Beam("Headlight",transport,lens,new Vector3(quad?3.1f:2.19f,i*3,0),
                            new Color(1,.972f,.905f),quad?103:244,quad?28:38,11,quad?42:32,false,beam);
                    }
                    // In front of the near pair, the long-throw lenses put
                    // a narrow patch of light beyond the bonnet.
                    if(quad&&headlights==BeamMode.High)
                        Beam("Trail beam",transport,new Vector3(0,.751f,1.092f),new Vector3(1.21f,0,0),
                            new Color(.955f,.977f,1),521,36,7,18,false,beam);
                    if(!quad&&main){
                        bool rack=state.Ride==5;
                        Beam("Driving lights",transport,rack?new Vector3(0,2.227f,-1.2f):new Vector3(0,1.002f,2.865f),
                            new Vector3(rack?4.4f:1.71f,0,0),new Color(.955f,.977f,1),
                            rack?1690:1120,rack?52:45,7.3f,17.5f,false,beam);
                    }
                }
                if(strength>.012f&&roof&&(state.AutoWork||state.Hands>0)&&(observer-roof.position).sqrMagnitude<42*42)
                {
                    Beam("Cab work lamp",roof,new Vector3(.13f,1.797f,.786f),
                        new Vector3(27,6,0),new Color(1,.939f,.846f),44,15,34,79,false);
                }
                if(strength>.012f&&tower&&(observer-tower.position).sqrMagnitude<54*54)
                {
                    int columns=small||live==3?1:2;
                    for(int i=0;i<columns;i++){
                        float side=columns==1?0:i*2-1;
                        Beam("Light tower",tower,new Vector3(side*.488f,5.57f,1.145f),
                            new Vector3(30.5f,side*14.5f,0),new Color(.903f,.967f,1),
                            columns==1?226:131,27,columns==1?52:35,columns==1?105:83,true);
                    }
                }
            }
            for(int i=live;i<lamps.Length;i++)if(lamps[i])lamps[i].enabled=false;
        }
    }
}
