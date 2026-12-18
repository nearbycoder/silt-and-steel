using System;
using System.Collections.Generic;
using UnityEngine;
using static Silt.Basin;
using static UnityEngine.Mathf;
namespace Silt
{
    public sealed partial class Valley
    {
        // A footprint may describe just one wall or one bench. Leaving gaps
        // between them lets the operator walk into the service bay.
        struct Block
        {
            public Vector2 center,u,v;
            public float w,h,ground,top;
            public Block(Transform t,float x,float z,float width,float length,float height=1.72f)
            {
                var p=t.TransformPoint(x,0,z);
                center=new Vector2(p.x,p.z);
                ground=p.y-.26f;top=p.y+t.lossyScale.y*height;
                u=new Vector2(t.right.x,t.right.z);
                v=new Vector2(t.forward.x,t.forward.z);
                w=t.lossyScale.x*width*.5f;h=t.lossyScale.z*length*.5f;
            }
            public bool Hit(Vector2 p,float margin)
            {
                p-=center;
                if(Abs(p.x)>w+h+1.415f*margin||Abs(p.y)>w+h+1.415f*margin)return false;
                return Abs(Vector2.Dot(p,u))<w+margin&&Abs(Vector2.Dot(p,v))<h+margin;
            }
            public void Push(ref Vector3 p,float size)
            {
                var offset=new Vector2(p.x,p.z)-center;
                if(Abs(offset.x)>w+h+1.415f*size||Abs(offset.y)>w+h+1.415f*size)return;
                float a=Vector2.Dot(offset,u),b=Vector2.Dot(offset,v);
                float x=w+size-Abs(a),z=h+size-Abs(b);
                if(x<=0||z<=0)return;
                var r=x<z?u*(x*Sign(a)):v*(z*Sign(b));
                p.x+=r.x;p.z+=r.y;
            }
            static bool Axis(float p,float d,float low,float high,ref float start,ref float end)
            {
                if(Abs(d)<.00001f)return p>low&&p<high;
                float a=(low-p)/d,b=(high-p)/d;
                start=Max(start,Min(a,b));end=Min(end,Max(a,b));
                return start<end;
            }
            // Ray in the object's own frame, inflated by the near clipping plane.
            public void Shorten(Vector3 focus,Vector3 direction,ref float limit)
            {
                var p=new Vector2(focus.x,focus.z)-center;
                if(Abs(p.x)>limit+w+h+.4f||Abs(p.y)>limit+w+h+.4f)return;
                var d=new Vector2(direction.x,direction.z);
                float near=0,far=limit;
                if(!Axis(focus.y,direction.y,ground,top+.22f,ref near,ref far) ||
                   !Axis(Vector2.Dot(p,u),Vector2.Dot(d,u),-w-.2f,w+.2f,ref near,ref far) ||
                   !Axis(Vector2.Dot(p,v),Vector2.Dot(d,v),-h-.2f,h+.2f,ref near,ref far))return;
                if(near>.08f)limit=Min(limit,near);
            }
        }
        readonly List<Block> structures=new List<Block>(),equipment=new List<Block>();
        Pit installed;
        void Register(Transform t,float size)
        {
            void Solid(float x,float z,float w,float h,float high=1.41f)=>structures.Add(new Block(t,x,z,w,h,high));
            switch(t.name){
                case "Lodge":Solid(0,.609f,6.47f,6.768f,4.22f);Solid(-.09f,4.39f,1.897f,.944f,.66f);break;
                case "Shop":
                    Solid(-2.51f,0,2.821f,6.56f,4.47f);Solid(3.409f,0,.989f,6.56f,4.47f);
                    Solid(.892f,-2.591f,4.157f,1.293f,4.47f);Solid(2.655f,2.208f,.836f,.733f);break;
                case "Tent":Solid(0,0,4.08f,4.914f,2.82f);break;
                case "Stake":Solid(0,.071f,1.643f,.15f,2.024f);break;
                case "Fence":Solid(0,.04f,2.934f,.136f);break;
                case "Logs":Solid(0,0,2.075f,3.656f);break;
                case "Crate":Solid(0,0,1.2f,.932f,.914f);break;
                default:if(size>0)obstacles.Add(new Circle(t.position,size*t.lossyScale.x));break;
            }
        }
        public float BoomRoom(Vector3 focus, Vector3 direction, float reach,bool operating)
        {
            float limit=reach;
            foreach(var block in structures)block.Shorten(focus,direction,ref limit);
            if(!operating)foreach(var block in equipment)block.Shorten(focus,direction,ref limit);
            var key=Square(focus);
            for(int x=-1;x<2;x++)for(int z=-1;z<2;z++){
                if(!active.TryGetValue(key+new Vector2Int(x,z),out var patch))continue;
                foreach(var obj in patch.solid)
                {
                    var v=obj.p-focus;
                    float r=obj.r+.19f;
                    if(Abs(v.x)>limit+r || Abs(v.z)>limit+r)continue;
                    float along=(v.x*direction.x+v.z*direction.z)/Max(.004f,1-direction.y*direction.y);
                    if(along<=r||along>limit+r)continue;
                    float dx=v.x-direction.x*along,dz=v.z-direction.z*along;
                    float chord=r*r-dx*dx-dz*dz;
                    if(chord<=0||direction.y*along-v.y>(obj.r>.4f?obj.r*1.427f:10f))continue;
                    limit=Min(limit,along-Sqrt(chord));
                }
            }
            return Max(.01f,limit);
        }
        public void WorkZone(Pit pit)
        {
            if(installed==pit)return;
            installed=pit;equipment.Clear();
            if(pit==null)return;
            void Slot(Transform t,float x,float z,float w,float h)=>equipment.Add(new Block(t,x,z,w,h));
            if(pit.rig!=null){
                Slot(pit.rig.root,0,0,3.43f,5.44f);
                Slot(pit.rig.root,0,5.7f,8.65f,6.86f);
                Slot(pit.plant.root,0,-.778f,3.826f,5.92f);
                if(pit.plant["Screen"]||pit.plant["Drum"])
                    Slot(pit.plant.root,-3.511f,-2.741f,8.61f,7.76f);
                if(pit.haul!=null)Slot(pit.plant.root,-11.693f,.68f,4.174f,13.174f);
            }
            else if(pit.plant!=null){
                if(pit.plant.root.name=="Sluice"||pit.plant.root.name=="Banker")
                    Slot(pit.plant.root,0,-.26f,1.071f,3.438f);
                else Slot(pit.plant.root,-1,-.5f,5,7);
            }
            foreach(Transform prop in pit.root){
                if(prop.name.StartsWith("Crew",StringComparison.Ordinal))Slot(prop,0,.18f,.738f,.834f);
                else switch(prop.name){
                    case "Tank":Slot(prop,0,.069f,2.02f,3.985f);break;
                    case "LightTower":Slot(prop,0,0,2.44f,2.17f);Slot(prop,0,-1.823f,.426f,1.443f);break;
                    case "AssayDesk":Slot(prop,0,0,2.7f,1.221f);break;
                    case "Tent":Slot(prop,0,0,4.232f,4.917f);break;
                    case "FieldPump":Slot(prop,0,0,1.62f,1.17f);break;
                    case "Classifier":Slot(prop,0,0,.67f,.67f);break;
                    case "Crate":Slot(prop,0,0,1.2f,.912f);break;
                    case "Mini":if(prop!=pit.rig?.root)Slot(prop,0,1.151f,3.134f,7.535f);break;
                }
            }
        }
        public bool Free(Vector2 p,float reach)
        {
            if(Bank(p.x,p.y)<-.77f&&!Access.OnDeck(p.x,p.y))return false;
            foreach(var shape in structures)if(shape.Hit(p,reach))return false;
            foreach(var shape in equipment)if(shape.Hit(p,reach))return false;
            bool Hit(Circle obj){
                float r=reach+obj.r;
                return (new Vector2(obj.p.x,obj.p.z)-p).sqrMagnitude<r*r;
            }
            foreach(var obj in obstacles)if(Hit(obj))return false;
            if(active.TryGetValue(Square(new Vector3(p.x,0,p.y)),out var patch))
                foreach(var obj in patch.solid)if(Hit(obj))return false;
            return true;
        }
        // Find room for the actual vehicle before calling it off the road.
        // A pan can be in the water, or tucked between two work benches.
        // Neither is a legal starting position for a long wheelbase pickup.
        internal bool CallRide(ref Vector3 at,ref float facing,bool pickup)
        {
            var start=new Vector2(at.x,at.z);
            float side=Sign(start.x-River(start.y));
            float reach=pickup?1.042f:.601f;
            float spread=pickup?1.924f:.672f;
            bool Dry(Vector2 p)=>Access.OnDeck(p.x,p.y)||
                (Bank(p.x,p.y)>.964f&&Height(p.x,p.y)>.184f);
            bool Safe(Vector2 p)=>Abs(p.x)<=HalfWidth-reach&&Abs(p.y)<=HalfLength-reach&&Dry(p)&&Free(p,reach);
            bool Fits(Vector2 p,float direction)
            {
                var along=new Vector2(Sin(direction*Deg2Rad),Cos(direction*Deg2Rad));
                var across=new Vector2(along.y,-along.x)*(pickup?1.012f:.574f);
                var axle=along*spread;
                if(!Safe(p+axle)||!Safe(p-axle)||!Dry(p+axle+across)||!Dry(p-axle+across)||
                    !Dry(p+axle-across)||!Dry(p-axle-across))return false;
                return !pickup||(Safe(p+axle*.5f)&&Safe(p-axle*.5f));
            }
            if(Safe(start)&&Fits(start,facing))return true;
            // Try the path back away from the shore first. A short walk to
            // the seat may not jump a fence or put us on the opposite bank.
            float angle=side*90;
            for(int ring=1;ring<=14;ring++)
            {
                int n=ring*5+4;
                for(int k=0;k<n;k++){
                    float yaw=(angle+(k%2==0?1:-1)*((k+1)/2)*(360f/n))*Deg2Rad;
                    var spot=start+new Vector2(Sin(yaw),Cos(yaw))*(.52f*ring);
                    if(!Safe(spot)||Sign(spot.x-River(spot.y))!=side||!ClearPath(start,spot,.271f))continue;
                    for(int j=0;j<8;j++){
                        float turn=facing+(j%2==0?1:-1)*((j+1)/2)*22.5f;
                        if(!Fits(spot,turn))continue;
                        if(Bank(spot.x,spot.y)<4&&Sin(turn*Deg2Rad)*side<-.15f)turn+=180;
                        at=Point(spot.x,spot.y);facing=Repeat(turn,360);
                        return true;
                    }
                }
            }
            return false;
        }
        bool ClearPath(Vector2 a,Vector2 b,float reach)
        {
            float d=(a-b).magnitude;
            int count=CeilToInt(d/.21f);
            for(int j=1;j<count;j++)
                if(!Free(Vector2.Lerp(a,b,j/(float)count),reach))return false;
            return true;
        }
        // Local A* only runs at route selection, for the last part off the
        // network. Stands, pump skids, traffic and active cuts are considered.
        internal void Approach(Vector2 a,Vector2 b,Action<Vector2> add)
        {
            float dx=Vector2.Distance(a,b);
            if(dx<.37f||ClearPath(a,b,.654f)){add(b);return;}
            float spacing=Clamp(dx/86,.681f,2.53f);
            int w=CeilToInt((Abs(b.x-a.x)+34)/spacing)+1,h=CeilToInt((Abs(b.y-a.y)+34)/spacing)+1;
            Vector2 low=Vector2.Min(a,b)-Vector2.one*17;
            int Cell(Vector2 p)=>RoundToInt((p.x-low.x)/spacing)+RoundToInt((p.y-low.y)/spacing)*w;
            Vector2 Point(int id)=>low+spacing*new Vector2(id%w,id/w);
            int start=Cell(a),goal=Cell(b);
            var previous=new int[w*h];
            var length=new float[w*h];
            var visited=new bool[w*h];
            var open=new SortedSet<(float cost,int id)>();
            for(int pass=0;pass<2;pass++)
            {
                float clearance=pass==0?.794f:.536f;
                Array.Clear(visited,0,visited.Length);
                for(int j=0;j<length.Length;j++)length[j]=float.MaxValue;
                length[start]=0;previous[start]=-1;
                open.Clear();open.Add((dx,start));
                while(open.Count>0){
                    int k=open.Min.id;open.Remove(open.Min);
                    if(visited[k])continue;
                    visited[k]=true;
                    if(k==goal)break;
                    for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){
                        if(x==0&&y==0||k%w+x<0||k%w+x>=w)continue;
                        int next=k+x+y*w;
                        if(next<0||next>=length.Length||visited[next])continue;
                        float cost=length[k]+(x*y==0?1:1.414214f)*spacing;
                        if(cost>=length[next])continue;
                        var q=next==goal?b:Point(next);
                        if(next!=goal&&!Free(q,clearance)){visited[next]=true;continue;}
                        // Skip diagonal shortcuts through the corner of a parked
                        // machine. Only storing free endpoints is insufficient.
                        if((x*y!=0||spacing>.86f||next==goal)&&k!=start&&
                            !ClearPath(Point(k),q,clearance))continue;
                        length[next]=cost;previous[next]=k;
                        open.Add((cost+Vector2.Distance(b,q),next));
                    }
                }
                if(!visited[goal])continue;
                var path=new List<Vector2>();
                for(int k=goal;k>=0;k=previous[k])path.Add(k==goal?b:Point(k));
                int index=path.Count-1;
                while(index>0){
                    int pick=0;
                    while(pick<index-1&&!ClearPath(index==path.Count-1?a:path[index],path[pick],clearance))pick++;
                    add(path[pick]);
                    index=pick;
                }
                return;
            }
            // If a changed layout surrounds a saved start, do not strand
            // the player inside it. Rejoin at the first clear point.
            add(b);
        }
    }
}
