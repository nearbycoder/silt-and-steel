using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // Pressing the action key completes the next stroke. Both sets of valves can be
    // interrupted and feathered. Nothing attaches a stone to the cup or the bin.
    public sealed class Hydraulics
    {
        public float Yaw, Boom, Stick, Curl;
        public int Stage {get; private set;}
        public string ActionName => steps[Stage];
        public bool Guiding {get;private set;}
        public bool Full => pit.gravel.Count>0;
        public bool Loader {get;private set;}
        public float Seconds {get;private set;}
        public float LastCatch {get;private set;}
        public bool Unloading => Stage==4;
        static readonly string[] steps={"CURL BUCKET","RAISE BOOM","SWING TO BIN","TIP BUCKET","DUMPING","RETURN TO CUT"};
        readonly Pit pit;
        readonly Operation game;
        float dump, slewRate;
        public Hydraulics(Pit pit,Operation game)
        {
            this.pit=pit;this.game=game;Loader=pit.rig["Lift"]!=null;
            SetStart();
        }
        void SetStart()
        {
            Yaw=0;Boom=Loader?-9:26;Stick=-86;Curl=-7;
            Stage=0;Guiding=false;dump=Seconds=slewRate=0;
            Pose();pit.gravel.ResetControls(true);
        }
        void Pose()=>pit.rig.Valves(Loader,Yaw,Boom,Stick,Curl);
        public void Assist()
        {
            if(Stage==4)return;
            Guiding=true;
            if(Stage==0 && (Abs(Yaw)>12 || Boom>(Loader?-5:32) || (!Loader&&Stick> -71)))Stage=5;
        }
        public void Step(Vector2 left,Vector2 right,float dt)
        {
            Seconds+=dt;
            bool input=left.sqrMagnitude+right.sqrMagnitude>.023f;
            if(input&&Stage!=4){Guiding=false;slewRate=0;}
            float high=Loader?42:61;
            if(Guiding)
            {
                switch(Stage)
                {
                    case 0:
                        Curl=MoveTowards(Curl,-33,81*dt);
                        if(Curl<=-32 && Full){Stage=1;Guiding=false;}
                        break;
                    case 1:
                        Boom=MoveTowards(Boom,high,39*dt);
                        Curl=MoveTowards(Curl,-26,62*dt);
                        Stick=MoveTowards(Stick,-42,39*dt);
                        if(Boom==high&&(Stick==-42||Loader)){Stage=2;Guiding=false;}
                        break;
                    case 2:
                        float end=Loader?87:79;
                        float cap=Loader?44:56;
                        float brake=Sqrt(2*106*Abs(end-Yaw));
                        slewRate=MoveTowards(slewRate,Min(cap,brake),dt*106);
                        Yaw=MoveTowards(Yaw,end,slewRate*dt);
                        if(Yaw==end){Stage=3;Guiding=false;}
                        break;
                    case 3:
                        Curl=MoveTowards(Curl,87,99*dt);
                        if(Curl>=84) {Stage=4; Guiding=false;}
                        break;
                    case 5:
                        Yaw=MoveTowards(Yaw,0,67*dt);
                        Curl=MoveTowards(Curl,-7,98*dt);
                        if(Abs(Yaw)<36){
                            Boom=MoveTowards(Boom,Loader?-9:26,36*dt);
                            Stick=MoveTowards(Stick,-86,51*dt);
                        }
                        if(Yaw==0 && AlmostHome && Curl== -7 && (Loader||Stick== -86))SetStart();
                        break;
                }
            }
            else if(Stage!=4)
            {
                Yaw=Clamp(Yaw-left.x*57*dt,-24,108);
                Boom=Clamp(Boom+left.y*31*dt,Loader?-10:25,Loader?44:66);
                Stick=Clamp(Stick+right.y*39*dt,-102,-36);
                Curl=Clamp(Curl+right.x*101*dt,-43,87);
                if(Full && Stage!=5)
                {
                    if(Curl>=72)Stage=4;
                    else if(Yaw>68&&Boom>high-12)Stage=3;
                    else if(Boom>high-5)Stage=2;
                    else Stage=1;
                }
                if(Stage==5 && Abs(Yaw)<7 && AlmostHome && Abs(Curl+7)<12)SetStart();
            }
            Pose();
            if(Stage==0 && !Full && Curl<=-10 && Abs(Yaw)<14 && Boom<(Loader?-4:32) && (Loader||Stick< -65))
                pit.gravel.Gather();
            pit.gravel.Tick(Stage==5?1:.55f,dt,true);
            if(Stage==4)
            {
                dump+=dt;
                if(dump>1.06f)
                {
                    LastCatch=pit.gravel.Yield;
                    game.OperatorLoad(LastCatch,Seconds);
                    Stage=5;dump=0;
                }
            }
        }
        bool AlmostHome=>Abs(Boom-(Loader?-9:26))<.7f;
    }
}
