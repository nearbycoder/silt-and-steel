using System;
using System.Collections.Generic;
using UnityEngine;
using static Silt.Basin;
using static UnityEngine.Mathf;

namespace Silt
{
    // Each road has one centre line in survey coordinates. Both the surface
    // profile and the routing graph are built from this immutable survey.
#if UNITY_7000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static partial class Access
    {
        public const float Deck=1.462f, Shoulder=2.579f;
        public enum Kind { Main, Lease, Spur, Bridge }
        public static readonly int[] Crossings={-2300,-1616,-1018,-453,74,343,710,1064,1368,1680,1989,2231};
        public static float Span(float z)=>Width(z)+6.21f;
        public static float East(float z)
        {
            float bank=River(z)+Width(z);
            float x=bank+24+6*Sin(.037f*z);
            // Run outside the bunkhouse at Alder Bend and on the creek side
            // of Split Timber. Keep the road out of both active digging faces.
            float a=z-Sites[0].Z,b=z-Sites[1].Z;
            x=Lerp(x,Sites[0].X+37+.037f*a,1-SmoothStep(0,1,InverseLerp(37,118,Abs(a))));
            return Max(bank+7.216f,Lerp(x,Sites[1].X-13.49f+.233f*b,1-SmoothStep(0,1,InverseLerp(22,71,Abs(b)))));
        }
        public static float West(float z)=>River(z)-Width(z)-31+8*Sin(.024f*z);
        public static Vector2 Cache(int i)
        {
            var site=Sites[i%Sites.Length];
            float s=Sign(site.X-River(site.Z));
            float x=i<16?site.X+(109+56*(i%4))*s:(i%2==0?-1:1)*(1035+(i-16)*90);
            float z=site.Z+(i%2==0?81:-95);
            return new Vector2(x,z);
        }
        public static bool Crossing(float x,float z,out Vector2 center)
        {
            foreach(int at in Crossings){
                if(Abs(z-at)>3.5f)continue;
                float u=River(at);
                if(Abs(u-x)<Span(at)+.07f){
                    center=new Vector2(u,at);return true;
                }
            }
            center=default;return false;
        }
        public static bool OnDeck(float x,float z)=>Crossing(x,z,out var mid)&&Abs(z-mid.y)<=Shoulder+.27f;
        sealed class Station {
            public readonly int key;
            public readonly Vector2 p;
            public float grade,raw;
            public bool lockGrade;
            public readonly List<Link> ways=new List<Link>(3);
            public Station(int id,Vector2 point){key=id;p=point;grade=raw=Valley.BaseHeight(p.x,p.y);}
        }
        sealed class Link {
            public Station a,b;
            public Vector2 dir;
            public float length,chain;
            public Kind type;
            public Station Other(Station here)=>a==here?b:a;
        }
        public struct Sample
        {
            public Kind type;
            public float across,chain,level;
            public float Distance=>Abs(across);
            public float WidthScale=>type==Kind.Spur?.714f:type==Kind.Lease?.894f:1;
            public bool Near=>Distance<8.76f;
        }
        static readonly List<Station> nodes=new List<Station>();
        static readonly List<Link> lines=new List<Link>();
        static readonly Dictionary<int,List<Link>> bins=new Dictionary<int,List<Link>>();
        static readonly Dictionary<int,Station> east=new Dictionary<int,Station>(),west=new Dictionary<int,Station>();
        const int Bin=16;
        static int Cell(int x,int z)=>x+z*1024;
        static int Block(float t)=>FloorToInt(t/Bin);
        static Station Node(Vector2 p){
            var node=new Station(nodes.Count,p);
            nodes.Add(node);return node;
        }
        static Station Join(Station a,Station b,Kind type,ref float chain)
        {
            var difference=b.p-a.p;
            float length=difference.magnitude;
            if(length<.0001f)throw new InvalidOperationException("Zero length road section");
            var way=new Link{a=a,b=b,length=length,dir=difference/length,type=type,chain=chain};
            a.ways.Add(way);b.ways.Add(way);lines.Add(way);
            chain+=length;
            int x0=Block(Min(a.p.x,b.p.x)-14),x1=Block(Max(a.p.x,b.p.x)+14);
            int z0=Block(Min(a.p.y,b.p.y)-14),z1=Block(Max(a.p.y,b.p.y)+14);
            for(int z=z0;z<=z1;z++)for(int x=x0;x<=x1;x++){
                var k=Cell(x,z);
                if(!bins.TryGetValue(k,out var group))bins[k]=group=new List<Link>(12);
                group.Add(way);
            }
            return b;
        }
        static Station Stretch(Station a,Vector2 to,Kind type,ref float chain,float wobble=0,Station end=null)
        {
            Vector2 d=to-a.p, origin=a.p;
            int pieces=Max(1,CeilToInt(d.magnitude/9));
            var normal=new Vector2(-d.y,d.x).normalized;
            // Tangents return to the survey line at both ends of the bend.
            for(int i=1;i<=pieces;i++){
                float t=i/(float)pieces;
                float s=Sin(t*PI);
                float offset=wobble*s*s*(Sin(2*PI*t+.802f)+.31f*Sin(PI*5*t));
                var target=i==pieces&&end!=null?end:Node(origin+d*t+normal*offset);
                a=Join(a,target,type,ref chain);
            }
            return a;
        }
        static void Trunk(int side,SortedSet<int> stations)
        {
            Station previous=null;
            var lookup=side>0?east:west;
            float chain=0;
            foreach(int z in stations){
                Station at=Node(new Vector2(side>0?East(z):West(z),z));
                lookup[z]=at;
                if(previous!=null)Join(previous,at,Kind.Main,ref chain);
                previous=at;
            }
        }
        static void RoadToCut(int id)
        {
            var s=Sites[id];int z=(int)s.Z;
            var goal=new Vector2(s.X,s.Z);
            float chain=0;
            Station start;
            if(id==0){
                start=east[z-32];
                start=Stretch(start,goal+new Vector2(27,-32),Kind.Lease,ref chain);
                start=Stretch(start,goal+new Vector2(9,-32),Kind.Lease,ref chain);
                start=Stretch(start,goal+new Vector2(.3f,-27),Kind.Lease,ref chain);
                start=Stretch(start,goal+new Vector2(-1.36f,-17),Kind.Lease,ref chain);
                start=Stretch(start,goal+new Vector2(-1.26f,-7),Kind.Lease,ref chain);
            }
            else start=(s.X>River(s.Z)?east:west)[z];
            float distance=Vector2.Distance(start.p,goal);
            float length=Clamp(distance-32,0,130)*.189f;
            if(distance>58){
                int side=s.X>start.p.x?1:-1;
                start=Stretch(start,goal-Vector2.right*(side*29),Kind.Lease,ref chain,(id%2==0?1:-1)*length);
            }
            var apron=Stretch(start,goal,Kind.Lease,ref chain);
            // Machines, crew and the sluice share the surveyed elevation of
            // the work pad. Never average the uphill approach into this datum.
            apron.lockGrade=true;
        }
        static void CrossingRoad(int z)
        {
            float radius=Span(z),mid=River(z),chain=0;
            var start=Stretch(west[z],new Vector2(mid-radius,z),Kind.Lease,ref chain);
            Station last=start;
            for(int i=0;i<=10;i++){
                if(i>0)last=Join(last,Node(new Vector2(mid-radius+i*radius*.2f,z)),Kind.Bridge,ref chain);
                last.grade=last.raw=Deck;last.lockGrade=true;
            }
            Stretch(last,east[z].p,Kind.Lease,ref chain,0,east[z]);
        }
        static void ToCache(int id)
        {
            Vector2 target=Cache(id);
            int z=RoundToInt(target.y), side=target.x>River(z)?1:-1;
            var a=(side>0?east:west)[z];
            float chain=0;
            // Remote drill traces are a pair of lighter ruts through the timber.
            if(id>=16&&Sign(Cache(id-16).x-River(z))==side){
                Station best=null;float distance=float.MaxValue;
                foreach(var n in nodes){
                    float d=(n.p-Cache(id-16)).sqrMagnitude;
                    if(d<distance){distance=d;best=n;}
                }
                a=best;
            }
            float total=Abs(target.x-a.p.x);
            int folds=Max(1,RoundToInt(total/318));
            var origin=a.p;
            for(int j=1;j<=folds;j++){
                var to=Vector2.Lerp(origin,target,j/(float)folds);
                float amplitude=Min((to-a.p).magnitude*.087f,22);
                float sign=(j+id)%2==0?1:-1;
                a=Stretch(a,to,Kind.Spur,ref chain,amplitude*sign);
            }
        }
        static Access()
        {
            var stations=new SortedSet<int>(Crossings);
            for(int z=-2496;z<=2496;z+=8)stations.Add(z);
            for(int i=0;i<Sites.Length;i++)stations.Add((int)Sites[i].Z);
            for(int i=0;i<24;i++)stations.Add((int)Cache(i).y);
            stations.Add((int)Sites[0].Z-32);
            Trunk(-1,stations);Trunk(1,stations);
            foreach(int z in Crossings)CrossingRoad(z);
            for(int i=0;i<Sites.Length;i++)RoadToCut(i);
            for(int i=0;i<24;i++)ToCache(i);
            foreach(var n in nodes){
                var at=Stratigraphy.Nearest(n.p.x,n.p.y,13.5f);
                if(at<0||n.lockGrade)continue;
                // Preserve the flat start of the apron. Grading toward the
                // high road and the bridge resumes beyond the yard.
                n.lockGrade=true;
            }
            // Smooth the longitudinal profile and balance cuts and fills.
            // Untouched terrain still determines the shoulders outside 8 m.
            var h=new float[nodes.Count];
            for(int pass=0;pass<10;pass++){
                foreach(var n in nodes){
                    float sum=0,weights=0;
                    foreach(var e in n.ways){
                        float w=1/e.length;
                        weights+=w;sum+=w*e.Other(n).grade;
                    }
                    h[n.key]=Lerp(n.grade,sum/weights,.514f);
                }
                foreach(var n in nodes)if(!n.lockGrade)n.grade=h[n.key];
            }
            for(int pass=0;pass<190;pass++)
                foreach(var e in lines){
                    float gradient=e.b.grade-e.a.grade;
                    float amount=Abs(gradient)-e.length*(e.type==Kind.Spur?.238f:.154f);
                    if(amount<=0)continue;
                    amount*=Sign(gradient);
                    if(!e.a.lockGrade)e.a.grade+=amount*(e.b.lockGrade?1:.5f);
                    if(!e.b.lockGrade)e.b.grade-=amount*(e.a.lockGrade?1:.5f);
                }
        }
        public static Sample At(float x,float z)
        {
            var pick=new Sample{across=80,chain=z};
            if(!bins.TryGetValue(Cell(Block(x),Block(z)),out var group))return pick;
            float best=14*14;
            Link road=null;
            float along=0,sign=1;
            foreach(var way in group)
            {
                float a=x-way.a.p.x,b=z-way.a.p.y;
                float u=Clamp(a*way.dir.x+b*way.dir.y,0,way.length);
                float dx=a-way.dir.x*u,dz=b-way.dir.y*u;
                float d=dx*dx+dz*dz;
                if(d>=best)continue;
                best=d;road=way;along=u;
                sign=way.dir.y*a-way.dir.x*b;
            }
            if(road==null)return pick;
            pick.type=road.type;
            pick.across=Sign(sign)*Sqrt(best);
            pick.chain=road.chain+along;
            pick.level=Lerp(road.a.grade,road.b.grade,along/road.length);
            return pick;
        }
        internal static float Elevation(float x,float z,float raw,Sample lane,out Stratigraphy.Exposure cut)
        {
            cut=Stratigraphy.Read(x,z,lane.Distance,Valley.Bank(x,z));
            raw=cut.Height(raw);
            if(!lane.Near)return raw;
            float d=lane.Distance/lane.WidthScale;
            float crown=.047f*Max(0,1-d*.389f);
            if(cut.index>=0){
                var site=Sites[cut.index];
                float dx=x-site.X,dz=z-site.Z;
                crown*=SmoothStep(0,1,InverseLerp(49,207,dx*dx+dz*dz));
            }
            float bed=lane.level+crown;
            if(lane.type==Kind.Bridge)
            {
                // Keep the gravel bed, water plane and timber deck separate.
                float shore=Abs(x-River(z))-Width(z);
                if(shore<1.79f)return raw;
                bed=Lerp(raw,Deck-.049f,SmoothStep(0,1,InverseLerp(1.79f,5.36f,shore)));
            }
            float shoulder=SmoothStep(0,1,InverseLerp(2.83f,8.713f,d));
            if(lane.type!=Kind.Bridge){
                // Stop the fill at the high water line. The first pan at Alder
                // Bend must stay in water even when the haul road reaches camp.
                float bank=Valley.Bank(x,z);
                shoulder=Max(shoulder,1-SmoothStep(0,1,InverseLerp(.146f,2.383f,bank)));
            }
            return Lerp(bed,raw,shoulder);
        }
        public static float Surface(float x,float z)
        {
            float bed=Valley.BaseHeight(x,z);
            return Elevation(x,z,bed,At(x,z),out _);
        }
#if SILT_QA
        public static int Count=>nodes.Count;
        public static int Sections=>lines.Count;
        public static float Total {
            get{float d=0;foreach(var arc in lines)d+=arc.length;return d;}
        }
        public static float Steepest {
            get{float d=0;foreach(var arc in lines)d=Max(d,Abs(arc.a.grade-arc.b.grade)/arc.length);return d;}
        }
#endif
    }
}
