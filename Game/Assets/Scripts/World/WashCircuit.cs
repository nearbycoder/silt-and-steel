using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // Both undersize streams have independent travel times. Coarse rock crosses
    // the metering belt before the long stacker, then lands in the truck or pile.
    public sealed class WashCircuit
    {
        readonly Rig[] belt, meter, water, deck, barrel;
        readonly bool industrial;
        readonly Operation game;
        readonly int streams,drums;
        float travel, drainage, metering, waterTime, grading;
        public WashCircuit(ModelBank art,Operation g,Rig plant,bool small)
        {
            game=g;
            industrial=g.Plant>=4;
            var t=plant.root;
            belt=new Rig[industrial?(small?14:23):0];
            for(int i=0;i<belt.Length;i++)
            {
                belt[i]=art.Create("Belt",t);
                belt[i].root.localPosition=new Vector3(.046f*Sin(i*3.33f),0,.069f*Cos(i*8.34f));
            }
            meter=new Rig[industrial?(small?6:10):0];
            for(int i=0;i<meter.Length;i++)meter[i]=art.Create("Belt",t);
            var frame=plant["Screen"];
            deck=new Rig[frame!=null?(small?6:10):0];
            for(int i=0;i<deck.Length;i++)
            {
                deck[i]=art.Create("ScreenPass",frame);
                deck[i].root.localPosition=new Vector3(.106f*Sin(i*.75f),.013f*Sin(i*3.2f),0);
            }
            drums=plant["DrumB"]?2:plant["Drum"]?1:0;
            barrel=new Rig[drums*(small?8:13)];
            for(int i=0;i<barrel.Length;i++)
            {
                var charge=art.Create("Pulp",t);
                charge.root.localPosition=plant[drums==1||i%2==0?"Drum":"DrumB"].localPosition;
                if(drums>1&&i%2==1)charge.root.localScale=new Vector3(-1,1,1);
                barrel[i]=charge;
            }
            streams=industrial?2:1;
            int n=small?4:7;
            water=new Rig[n*streams];
            for(int i=0;i<water.Length;i++)
            {
                var r=art.Create("Rill",t);
                water[i]=r;
                r.root.localPosition=industrial?new Vector3((i/n==0?-1:1)*.597f,.727f,-4.777f):new Vector3(0,.458f,-.546f);
                r.root.localScale=new Vector3((industrial?1.18f:1)*((i&1)==1?-1:1),1,1);
            }
        }
        internal void Step(float dt,bool running,HaulCircuit haul)
        {
            if(!running)dt=0;
            float pump=Clamp((float)game.Water,.44f,2.35f);
            waterTime=Repeat(waterTime+dt*pump,340);
            Shader.SetGlobalVector("_Headwater",new Vector4(waterTime,running?pump:0,running?1:0,(float)Basin.Sites[game.Face].Clay));
            float sec=dt*(float)game.Throttle;
            if(haul==null||haul.Feeding)
            {
                travel=Repeat(travel+sec*24/(haul==null?125:104),1);
                metering=Repeat(metering+sec*24/58,1);
            }
            grading=Repeat(grading+sec*.378f,1);
            drainage=Repeat(drainage+dt*pump*(industrial?.398f:.633f),1);
            for(int i=0;i<belt.Length;i++)belt[i].Play("stacker",Repeat(travel+i/(float)belt.Length,1)*(haul==null?1:.832f));
            for(int i=0;i<meter.Length;i++)meter[i].Play("meter",Repeat(metering+i/(float)meter.Length,1));
            for(int i=0;i<deck.Length;i++)deck[i].Play("classify",Repeat(grading+i/(float)deck.Length,1));
            for(int i=0;i<barrel.Length;i++)
                barrel[i].Play("scrub",Repeat(grading+((i/drums)*drums+i%drums*.58f)/barrel.Length,1));
            int n=water.Length/streams;
            for(int i=0;i<water.Length;i++)
                water[i].Play(industrial?"currentWide":"current",Repeat(drainage+i/(float)n+i*.007f,1));
        }
    }
}
