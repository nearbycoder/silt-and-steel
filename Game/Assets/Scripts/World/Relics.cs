using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public sealed partial class Valley
    {
        // Landmarks are surveyed in the same frame as the dig and wash plant.
        // The mouth of a building faces local +Z. A bearing of 180 looks
        // back down the active cut. Long spans have individual pier blocks.
        readonly struct Remnant
        {
            public readonly int site;
            public readonly string model;
            public readonly float u,v,yaw,w,d,h,offset;
            public Remnant(int site,string model,float u,float v,float bearing,float w,float d,float h,float offset=0){
                this.site=site;this.model=model;this.u=u;this.v=v;yaw=bearing;
                this.w=w;this.d=d;this.h=h;this.offset=offset;
            }
        }
        static readonly Remnant[] ruins={
            new(0,"GaugeHouse",20.91f,-7.52f,-89,4.183f,2.74f,3.334f),
            new(1,"OldCrib",7.182f,-34.97f,180,3.71f,11.239f,2.74f),
            new(2,"WaterGiant",14.821f,27.221f,222.7f,2.511f,4.258f,2.184f),
            new(3,"FreightBoat",24.116f,16.478f,148.2f,2.084f,6.58f,1.39f,-.145f),
            new(4,"StampMill",2.151f,29.588f,181.7f,7.817f,5.07f,8.19f),
            new(5,"SkidHoist",1.847f,29.471f,155,2.827f,5.351f,5.881f,-.053f),
            new(6,"SignalTower",18.759f,21.361f,202,4.141f,4.45f,10.46f),
            new(7,"DigLadder",2.823f,28.769f,171.2f,7.61f,2.291f,2.844f,-.098f),
            new(8,"Penstock",18.624f,24.52f,209,4.716f,4.729f,8.391f),
            new(9,"OreTram",3.261f,32.761f,177,13.084f,1.622f,1.914f,-.043f),
            new(10,"SealedDrift",-9.771f,30.219f,154,7.71f,5.578f,4.232f),
            new(11,"PondDredge",5.123f,40.169f,185,12.616f,5.603f,6.484f),
            new(12,"BoxFlume",6.522f,32.855f,179.8f,16.2f,3.231f,7.574f),
            new(13,"WeatherStation",1.623f,28.737f,166.5f,2.296f,1.83f,7.351f),
            new(14,"SkyTram",-1.46f,30.818f,180,32.11f,4.7f,11.21f),
            new(15,"CrownHead",1.79f,29.783f,175,6.74f,6.33f,15.77f)
        };
        // A cut terrace below each inland ruin keeps the main yard clear for
        // the service machine, stock and moving tailings. Fade into the slope
        // beyond the original foundation rather than flattening the valley.
        internal static float Terrace(int index,float u,float v)
        {
            if(v<18||v>43||Abs(u)>25)return 0;
            if(index!=4&&index!=5&&index!=7&&index!=9&&index!=12&&index!=13&&index!=14&&index!=15)return 0;
            var r=ruins[index];
            // Tram guy wires are tied off beyond the two piers.
            float allowance=index==14?3.86f:index==13?2.8f:index==5?1.39f:1.06f;
            float a=Max(Abs(u-r.u)-r.w*.5f-allowance,0);
            float b=Max(Abs(v-r.v)-r.d*.5f-allowance,0);
            return 1-SmoothStep(0,1,InverseLerp(.53f,7.21f,Sqrt(a*a+b*b)));
        }
        readonly Transform[] historic=new Transform[Sites.Length];
        // Offset from the main approach to avoid flags, stock and stream crossings.
        static readonly Vector2[] fieldPosts={
            new(17.623f,-3.637f),new(4.839f,-27.817f),new(11.056f,26.971f),new(20.077f,14.208f),
            new(-3.249f,29.287f),new(-1.597f,28.444f),new(15.12f,18.717f),new(-2.634f,28.921f),
            new(13.464f,26.557f),new(.679f,30.421f),new(-6.568f,25.231f),new(4.143f,31.646f),
            new(-3.874f,31.961f),new(5.471f,26.734f),new(.674f,27.573f),new(-3.448f,29.443f)
        };
        internal readonly Vector3[] cases=new Vector3[Sites.Length],stops=new Vector3[Sites.Length];
        internal Vector3 TramFoot(float x,float z)=>historic[14].TransformPoint(x,0,z);
        internal Vector3 Landmark(int site)=>site==14
            ?historic[site].TransformPoint(-2.273f,7.846f,2.19f)
            :historic[site].position+Vector3.up*ruins[site].h*.438f;
        readonly System.Collections.Generic.List<Block> clearings=new System.Collections.Generic.List<Block>();
        bool Occupied(float x,float z,float margin)
        {
            var p=new Vector2(x,z);
            foreach(var foundation in clearings)if(foundation.Hit(p,margin))return true;
            return false;
        }
        Rig gaugeMast;
        float reading,measured;
        void RecordWind(float seconds)
        {
            float dt=Max(0,seconds-measured);
            reading=Repeat(reading+dt*(.119f+.168f*Wind+.061f*Rain),1);
            measured=seconds;
            gaugeMast?.Play("forecast",reading);
        }
        internal void BuildRelics()
        {
            foreach(var r in ruins)
            {
                var site=Sites[r.site];
                var p=Local(r.site,r.v,-r.u);
                if(r.model=="SealedDrift"||r.model=="GaugeHouse"||r.model=="SkyTram")p.y=.399f;
                if(r.model=="PondDredge")p.y=0;
                p.y+=r.offset;
                float yaw=(site.X>River(site.Z)?90:-90)+r.yaw;
                Transform t;
                if(r.model=="WeatherStation"){
                    gaugeMast=art.Create(r.model,camps[r.site]);
                    t=gaugeMast.root;
                    t.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,0));
                }else t=art.Place(r.model,camps[r.site],p,yaw);
                historic[r.site]=t;
                var pin=fieldPosts[r.site];
                var box=cases[r.site]=Local(r.site,pin.y,-pin.x);
                var path=sites[r.site]-box;
                path.y=0;
                stops[r.site]=At(box+path.normalized*1.312f);
                var cabinet=art.Place("PlateBox",camps[r.site],box,Atan2(path.x,path.z)*Rad2Deg);
#if SILT_QA
                proofCase[r.site]=cabinet;
#endif
                var sign=new Block(cabinet,0,.074f,.605f,.371f,1.558f);
                structures.Add(sign);clearings.Add(sign);
                void Footing(float x,float z,float width,float depth,float h){
                    var block=new Block(t,x,z,width,depth,h);
                    structures.Add(block);clearings.Add(block);
                }
                if(r.model=="BoxFlume"){
                    for(int j=0;j<4;j++)Footing(-6.417f+j*4.278f,0,.641f,3.164f,5.8f);
                    Footing(-6.728f,1.619f,.652f,.199f,6.559f);
                }else if(r.model=="SkyTram"){
                    for(int s=-1;s<=1;s+=2){
                        Footing(s*14.092f,0,3.41f,3.981f,10.97f);
                        for(int a=-1;a<=1;a+=2)Footing(s*17.991f,a*2.19f,.662f,.68f,1.16f);
                    }
                }else Footing(0,0,r.w,r.d,r.h);
                if(r.model=="WeatherStation"){
                    Footing(1.647f,0,1.392f,.967f,1.78f);
                    for(int i=0;i<3;i++)Footing(2.515f*Cos(i*2*PI/3),2.515f*Sin(i*2*PI/3),.174f,.178f,.413f);
                }
                if(r.model=="PondDredge")Footing(7.847f,0,3.753f,1.797f,2.974f);
                if(r.model=="GaugeHouse")Footing(1.181f,1.782f,1.072f,.924f,.42f);
                if(r.model=="WaterGiant")Footing(-.148f,-3.581f,.871f,3.104f,1.06f);
                if(r.model=="StampMill")Footing(-2.841f,2.714f,.677f,.918f,4.32f);
            }
        }
#if SILT_QA
        readonly Transform[] proofCase=new Transform[Sites.Length];
        public Transform CasePost(int index)=>proofCase[index];
        public Transform Historic(int index)=>historic[index];
#endif
    }
}
