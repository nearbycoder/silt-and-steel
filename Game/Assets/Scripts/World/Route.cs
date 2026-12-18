using System.Collections.Generic;
using UnityEngine;
using static Silt.Basin;
using static UnityEngine.Mathf;

namespace Silt
{
    public static partial class Access
    {
        static Station Nearest(Vector2 p)
        {
            float best=float.MaxValue;
            Station closest=null;
            bool crossing=OnDeck(p.x,p.y);
            float bank=Sign(p.x-River(p.y));
            foreach(var node in nodes)
            {
                float distance=(node.p-p).sqrMagnitude;
                if(distance>=best)continue;
                if(!crossing&&(bank*(node.p.x-River(node.p.y))<=0||OnDeck(node.p.x,node.p.y)))continue;
                closest=node;best=distance;
            }
            return closest;
        }
        // Dijkstra on a sparse graph. The extra cost keeps the through route
        // on the graded track when a branch of the road goes to a drill site.
        static List<Station> Connect(Station start,Station goal)
        {
            var distance=new float[nodes.Count];
            var previous=new Station[nodes.Count];
            for(int i=0;i<distance.Length;i++)distance[i]=float.MaxValue;
            var queue=new SortedSet<(float cost,int id)>();
            distance[start.key]=0;
            queue.Add((0,start.key));
            while(queue.Count>0){
                var current=queue.Min;queue.Remove(current);
                if(current.id==goal.key)break;
                var at=nodes[current.id];
                foreach(var link in at.ways){
                    var n=link.Other(at);
                    float grade=Abs(n.grade-at.grade);
                    float cost=current.cost+link.length*(link.type==Kind.Main?1:link.type==Kind.Spur?1.66f:1.12f)+grade;
                    if(cost>=distance[n.key])continue;
                    if(previous[n.key]!=null)queue.Remove((distance[n.key],n.key));
                    distance[n.key]=cost;
                    previous[n.key]=at;
                    queue.Add((cost,n.key));
                }
            }
            var path=new List<Station>();
            for(var n=goal;n!=null;n=previous[n.key])path.Add(n);
            path.Reverse();
            return path;
        }

        public static Route Plan(Valley valley,Vector3 from,Vector3 to,bool ride)
        {
            var a=new Vector2(from.x,from.z);
            var b=new Vector2(to.x,to.z);
            var line=new List<Vector2>{a};
            void Append(Vector2 p){
                if((line[line.Count-1]-p).sqrMagnitude>.09f)line.Add(p);
            }
            if((a-b).sqrMagnitude<32*32&&Sign(a.x-River(a.y))==Sign(b.x-River(b.y))){
                valley.Approach(a,b,Append);
            }
            else{
                Station first=Nearest(a),last=Nearest(b);
                valley.Approach(a,first.p,Append);
                var path=Connect(first,last);
                foreach(var n in path)Append(n.p);
                valley.Approach(last.p,b,Append);
            }
            return new Route(line,ride,valley);
        }
    }

    // Route points include the stopping curve for the bends ahead. Sampling
    // this same array for the paper map keeps its distance tied to actual travel.
    public sealed class Route
    {
        public readonly Vector2[] path;
        public readonly float[] distance;
        readonly float[] limit;
        int segment=1;
        float travelled;
        public float Length=>distance[distance.Length-1];
        public float Remaining=>Max(0,Length-travelled);
        public float Speed {
            get{
                if(segment>=path.Length)return 0;
                float u=InverseLerp(distance[segment-1],distance[segment],travelled);
                return Max(.411f,Lerp(limit[segment-1],limit[segment],u));
            }
        }
        internal Route(List<Vector2> line,bool ride,Valley valley)
        {
            var rounded=new List<Vector2>();
            void Add(Vector2 p){
                if(rounded.Count==0||(p-rounded[rounded.Count-1]).sqrMagnitude>.0001f)rounded.Add(p);
            }
            Add(line[0]);
            for(int i=1;i<line.Count-1;i++)
            {
                Vector2 corner=line[i],a=line[i-1]-corner,b=line[i+1]-corner;
                float severity=1+Vector2.Dot(a.normalized,b.normalized);
                if(severity<.024f){Add(corner);continue;}
                float h=Min(5.4f,Min(a.magnitude,b.magnitude)*.407f);
                if(!ride)h*=.351f;
                // A sharp approach around a log deck can have clear straight
                // legs while a smoothed bend still cuts across the obstruction.
                // Keep the widest radius the actual stockyard will permit.
                if(Stratigraphy.Nearest(corner.x,corner.y,70)>=0){
                    var left=a.normalized;var right=b.normalized;
                    for(int pass=0;pass<5;pass++){
                        bool fits=true;
                        int steps=Max(6,CeilToInt(2*h/.16f));
                        for(int j=0;j<=steps;j++){
                            float t=j/(float)steps;
                            if(!valley.Free(corner+h*(left*((1-t)*(1-t))+right*(t*t)),.558f)){
                                fits=false;break;
                            }
                        }
                        if(fits)break;
                        h*=.51f;
                    }
                }
                a=a.normalized*h;b=b.normalized*h;
                for(int j=0;j<=6;j++){
                    float t=j/6f;
                    Add(corner+a*((1-t)*(1-t))+b*(t*t));
                }
            }
            Add(line[line.Count-1]);
            path=rounded.ToArray();
            distance=new float[path.Length];
            limit=new float[path.Length];
            for(int i=0;i<path.Length;i++)
            {
                if(i>0)distance[i]=distance[i-1]+Vector2.Distance(path[i],path[i-1]);
                var s=Access.At(path[i].x,path[i].y);
                float v=!s.Near?7:s.type==Access.Kind.Spur?12:s.type==Access.Kind.Bridge?12.5f:46;
                if(i>0&&i<path.Length-1){
                    Vector2 f=path[i]-path[i-1],d=path[i+1]-path[i];
                    float turn=Vector2.Angle(f,d)*Deg2Rad;
                    if(turn>.002f)v=Min(v,Sqrt(5.61f*Vector2.Distance(path[i-1],path[i+1])/(2*turn)));
                }
                limit[i]=Max(2.267f,v);
            }
            limit[limit.Length-1]=0;
            for(int i=limit.Length-2;i>=0;i--){
                float next=limit[i+1];
                limit[i]=Min(limit[i],Sqrt(next*next+13.6f*(distance[i+1]-distance[i])));
            }
        }
        public Vector2 Look(float forward)
        {
            if(path.Length<2)return path[0];
            float at=travelled+forward;
            int i=Min(path.Length-1,segment);
            while(i<path.Length-1&&distance[i]<at)i++;
            return Vector2.Lerp(path[i-1],path[i],InverseLerp(distance[i-1],distance[i],at));
        }
        public Vector2 Move(float metres)
        {
            travelled=Min(Length,travelled+metres);
            while(segment<distance.Length&&distance[segment]<=travelled)segment++;
            return Look(0);
        }
    }
}
