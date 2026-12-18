using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // Input and assistance drive the same wrist poses and wet-gravel solver.
    // A wash is credited once, when concentrate leaves the pan for the jar.
    internal sealed class HandWash
    {
        readonly PanCharge bed;
        readonly Operation game;
        float assistTime,settling;
        int guide=-1;
        public float Seconds {get;private set;}
        public float Stirred {get;private set;}
        public float Washed=>bed.GravelOut;
        public float Kept=>bed.Retained;
        public Vector2 Grip {get;private set;}
        public bool Guiding=>guide>=0;
        public bool TooSteep=>Grip.y>.81f;
        public int Stage=>settling>0?3:Stirred<1?0:Washed<.92f || Seconds<2.65f?1:2;
        public HandWash(PanCharge bed,Operation game)
        {
            this.bed=bed;
            this.game=game;
            Refill();
        }
        void Refill()
        {
            Grip=Vector2.zero;
            Seconds=Stirred=settling=0;
            guide=-1;
            bed.StartHand(game.TotalCycles);
        }
        public bool Act()
        {
            switch(Stage)
            {
                case 0:case 1:
                    if(guide!=Stage){assistTime=0;guide=Stage;}
                    return false;
                case 2:
                    if(!game.FinishPan(Kept,Washed,Seconds))return false;
                    settling=1.02f;
                    guide=-1;
                    return true;
                default:return false;
            }
        }
        public void Step(Vector2 input,float dt)
        {
            if(game.Awaiting)return;
            if(settling>0){
                settling-=dt;
                if(settling<=0)Refill();
                return;
            }
            Seconds+=dt;
            if(input.sqrMagnitude>.014f)guide=-1;
            if(guide>=0&&Stage!=guide)guide=-1;
            if(guide>=0)
            {
                assistTime+=dt;
                if(guide==0)input=new Vector2(Sin(assistTime*6.3f)*.94f,-.043f);
                else input=new Vector2(.26f*Sin(assistTime*5.47f),.692f);
            }
            var before=Grip;
            Grip=new Vector2(MoveTowards(before.x,Clamp(input.x,-1,1),dt*5.3f),
                             MoveTowards(before.y,Clamp(input.y,-1,1),dt*2.92f));
            float travel=Grip.x-before.x;
            float rock=Abs(travel)*(1-.65f*Abs(Grip.y));
            Stirred=Clamp01(Stirred+rock/5.67f);
            float flow=SmoothStep(0,1,InverseLerp(.132f,.72f,Grip.y))*Stirred;
            bed.Grip(Grip,travel/dt,flow,dt);
        }
    }
}
