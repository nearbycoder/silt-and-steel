using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // A common wet-aggregate representation for the bucket and the haul circuit.
    // Each cell chains the grains already visited by this solver pass.
    abstract class GranularBed
    {
        protected struct Grain
        {
            public Vector3 position,velocity,previous,local,spin;
            public Quaternion attitude;
            public float radius,mass;
            public int next;
            public bool spent,arrived;
        }
        protected readonly Grain[] grains;
        readonly int[] cells;
        readonly int stride,nx,ny,nz;
        readonly float invCell,drawScale;
        readonly Vector3 origin;
        readonly Mesh mesh;
        readonly Vector3[] points,seed,normals,rest;
        readonly bool kinetic;
        protected bool dirty;

        protected GranularBed(ModelBank bank,Transform root,string label,int count,
            Vector3 region,Vector3 lower,float diameter,float scale,bool small,bool waste=false,int heavy=0)
        {
            grains=new Grain[count];
            kinetic=waste||this is Fines;
            drawScale=scale;
            origin=lower;
            invCell=1/(diameter*1.23f);
            nx=CeilToInt(region.x*invCell)+4;
            ny=CeilToInt(region.y*invCell)+4;
            nz=CeilToInt(region.z*invCell)+4;
            cells=new int[nx*ny*nz];
            // Several differently graded fragments share the motion of one parcel.
            // A single dynamic draw is enough for the whole load.
            int pieces=small?2:3;
            stride=pieces*12;
            points=new Vector3[grains.Length*stride];seed=new Vector3[points.Length];
            mesh=new Mesh{name=label};
            mesh.MarkDynamic();
            var topology=new int[grains.Length*60*pieces];
            var rock=new Color32[points.Length];
            var normal=rest=new Vector3[points.Length];
            normals=kinetic?new Vector3[points.Length]:rest;
            var coordinate=new Vector2[points.Length];
            int[] swatches=waste?new[]{0x656260,0x47494b,0x9a8268,0x3c3c3a,0x62564c,0x746e68,0xa2a096,0x565458,0x615e51,0x8f8575,0x525054,0x52463b}:new[]{0x6a5440,0x4d4c41,0x5d4b3a,0x725946,0x876549,0x675a49,0x877564,0x69635a};
            var shape=new System.Random(9308);
            float Rand(float lo,float hi)=>lo+(hi-lo)*(float)shape.NextDouble();
            int[] gilt={0xffca59,0xf2b43f,0xf6c259,0xd8992a,0xf7b748,0xf4c673};
            int k=0;
            for(int i=0;i<grains.Length*pieces;i++){
                bool core=i%pieces==0;
                float width=core?Rand(.819f,1.216f):Rand(.178f,.447f);
                if(waste)width*=1.183f;
                float squash=Rand(.582f,.912f);
                var tilt=Quaternion.Euler(Rand(0,180),Rand(0,180),Rand(0,180));
                var offset=core?Vector3.zero:tilt*Vector3.up*Rand(.96f,1.49f);
                var color=Valley.C(swatches[shape.Next(swatches.Length)],32);
                if(i>=(grains.Length-heavy)*pieces)
                {
                    // Flatten the heavy fraction into worn flakes. Several
                    // chips travel with a larger nucleus in a single parcel.
                    tilt=Quaternion.Euler(Rand(-15,15),Rand(0,360),Rand(-14,14));
                    squash=Rand(.17f,.46f);
                    width*=1.16f;
                    offset=core?Vector3.zero:tilt*Vector3.right*Rand(-1.39f,1.39f);
                    color=Valley.C(gilt[shape.Next(gilt.Length)],112);
                }
                int b=i*12;
                var band=new Vector2(.54f+(i*71%257)*.017f,.77f+(i*106%283)*.013f);
                void Corner(int index,Vector3 p){
                    normal[b+index]=tilt*p.normalized;
                    p.y*=squash;
                    seed[b+index]=offset+tilt*p*(width*Rand(.833f,1.185f));
                    if(kinetic){
                        // Preserve mineral markings in the original stone frame.
                        coordinate[b+index]=band+new Vector2(p.x+p.y*.471f,p.z-.262f*p.y)*(width*.193f);
                        float value=.908f+.183f*(1+Sin(i*46.347f+index*14.984f))*.5f;
                        rock[b+index]=new Color32((byte)(color.r*value),(byte)(color.g*value),(byte)(color.b*value),31);
                    }
                    else rock[b+index]=color;
                }
                void Face(int v,int w,int x){
                    topology[k++]=b+v;topology[k++]=b+w;topology[k++]=b+x;
                }
                Corner(0,Vector3.up);Corner(1,Vector3.down);
                for(int j=0;j<5;j++){
                    float a=2*PI*j/5;
                    Corner(j+2,new Vector3(Sin(a),Rand(.29f,.58f),Cos(a)));
                    Corner(j+7,new Vector3(Sin(a+.57f),Rand(-.59f,-.28f),Cos(a+.57f)));
                    int next=(j+1)%5;
                    Face(0,2+j,2+next);Face(1,7+next,7+j);
                    Face(j+2,7+j,next+2);Face(7+j,next+7,next+2);
                }
            }
            mesh.vertices=points;mesh.normals=normal;mesh.colors32=rock;mesh.triangles=topology;
            mesh.bounds=new Bounds(new Vector3(-2,2,1),new Vector3(44,20,56));
            if(kinetic)mesh.uv=coordinate;
            ModelBank.Show(ModelBank.Empty(label,root),mesh,bank.paint,!small);
        }


        // Tangential impulse spins a stone about the contact, with a
        // rolling-speed ceiling. In free flight retain its angular momentum.
        protected static void Spin(ref Grain a,Vector3 contact,Vector3 relative,float dt,float grip)
        {
            if(grip>0&&contact.sqrMagnitude>1e-10f){
                Vector3 angular=Vector3.Cross(contact.normalized,relative)/Max(.022f,a.radius);
                a.spin=Vector3.Lerp(a.spin,Vector3.ClampMagnitude(angular,23.1f),grip);
            }
            a.spin*=Max(0,1-.372f*dt);
            if(a.spin.sqrMagnitude<.002f)return;
            Vector3 change=a.spin*(.5f*dt);
            var turn=new Quaternion(change.x,change.y,change.z,1);
            a.attitude=Quaternion.Normalize(turn*a.attitude);
        }
        protected void ResetGrid()=>System.Array.Clear(cells,0,cells.Length);
        // A single symmetric position projection per neighbouring pair. There
        // are no allocations or physics queries inside this loop.
        protected void Separate(int i)
        {
            ref var a=ref grains[i];
            var p=a.local-origin;
            int x=(int)(p.x*invCell)+1;
            int y=(int)(p.y*invCell)+1;
            int z=(int)(p.z*invCell)+1;
            if(x<1||y<1||z<1||x>=nx-1||y>=ny-1||z>=nz-1)return;
            int index=x+nx*(y+ny*z);
            for(int dz=-1;dz<=1;dz++)
                for(int dy=-1;dy<=1;dy++)
                {
                    int start=index+nx*(dy+ny*dz);
                    for(int c=start-1;c<=start+1;c++)
                    for(int id=cells[c];id>0;id=grains[id-1].next){
                        ref var b=ref grains[id-1];
                        var delta=a.local-b.local;
                        float d2=delta.sqrMagnitude,r=a.radius+b.radius;
                        if(d2>=r*r||d2<1e-9f)continue;
                        var push=delta*((r/Sqrt(d2)-1)*.858f);
                        float inv=1/(a.mass+b.mass);
                        a.local+=push*(b.mass*inv);
                        b.local-=push*(a.mass*inv);
                    }
                }
            a.next=cells[index];cells[index]=i+1;
        }
        public void Render()
        {
            if(!dirty||Application.isBatchMode)return;
            for(int i=0;i<grains.Length;i++){
                ref var p=ref grains[i];
                float r=(p.spent&&p.arrived)?0:p.radius*drawScale;
                int start=i*stride,end=start+stride;
                if(kinetic){
                    var rotation=Matrix4x4.Rotate(p.attitude);
                    for(int v=start;v<end;v++){
                        points[v]=p.position+rotation.MultiplyVector(seed[v])*r;
                        normals[v]=rotation.MultiplyVector(rest[v]);
                    }
                }else for(int v=start;v<end;v++)points[v]=p.position+seed[v]*r;
            }
            mesh.vertices=points;
            if(kinetic)mesh.normals=normals;
            dirty=false;
        }
        public void Clear()=>Object.Destroy(mesh);
    }
}
