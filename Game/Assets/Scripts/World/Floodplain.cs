using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Silt.Basin;
using Random=System.Random;

namespace Silt
{
    public sealed partial class Valley
    {
        // R, G, B and A mix water-worn stones, compacted soil, forest floor and rock.
        // Track distance in UV0 keeps the tyre grooves aligned through the bends.
        // Use the exact triangle under each root so a tussock does not float
        // above a coarser terrain polygon on a phone.
        sealed class Soil
        {
            readonly Vector3[] vertices;
            readonly int stride;
            readonly float step;
            public Soil shelf;
            public Soil(Vector3[] mesh,int stride,float step)
            {
                vertices=mesh;this.stride=stride;this.step=step;
            }
            public Vector3 At(float x,float z)
            {
                if(shelf!=null){
                    var min=shelf.vertices[0];var max=shelf.vertices[shelf.vertices.Length-1];
                    if(x>=min.x&&z>=min.z&&x<=max.x&&z<=max.z)return shelf.At(x,z);
                }
                float u=Clamp((x-vertices[0].x)/step,0,stride-1);
                float v=Clamp((z-vertices[0].z)/step,0,stride-1);
                int a=Min((int)u,stride-2),b=Min((int)v,stride-2);
                int i=b*stride+a;
                float dx=u-a,dz=v-b;
                float y=vertices[i].y*(1-Max(dx,dz))+vertices[i+1+stride].y*Min(dx,dz)+
                    vertices[i+(dx>dz?1:stride)].y*Abs(dx-dz);
                return new Vector3(x,y,z);
            }
        }
        static bool Detailed(int x0,int z0)=>
            Abs(x0+30-River(z0+30))<88||Stratigraphy.Nearest(x0+30,z0+30,97)>=0;
        Soil Ground(Patch tile,int x0,int z0)
        {
            int baseGrid=small?18:30;
            bool detail=Detailed(x0,z0);
            bool west=detail&&!Detailed(x0-Size,z0),east=detail&&!Detailed(x0+Size,z0);
            bool north=detail&&!Detailed(x0,z0+Size),south=detail&&!Detailed(x0,z0-Size);
            int segments=detail?baseGrid*2:baseGrid;
            float interval=Size/(float)segments;
            // A square of ten metres around the panning eddy gets its own
            // shore profile. No extra vertices along the remaining river.
            int span=Square(sites[0])==new Vector2Int(x0/Size,z0/Size)?segments/6:0;
            int sx=RoundToInt((sites[0].x-2.86f-x0-5)/interval);
            int sz=RoundToInt((sites[0].z-z0-5)/interval);
            var ground=Layer(x0,z0,segments,interval,null);
            if(span>0){
                const int refine=10;
                ground.shelf=Layer(x0+sx*interval,z0+sz*interval,span*refine,interval/refine,ground);
            }
            return ground;

            Soil Layer(float left,float back,int n,float step,Soil baseSoil)
            {
                bool high=baseSoil!=null;
                int stride=n+1;
                var vertices=new Vector3[stride*stride];
                var mineral=new List<Vector4>(vertices.Length);
                var pools=new Soup();
                var weights=new Color32[vertices.Length];
                var trails=new Vector2[vertices.Length];var edge=new Vector2[vertices.Length];var triangles=new int[6*n*n];
                int skip=high?0:span;
                int k=0;
                for(int j=0;j<=n;j++)
                {
                    float z=back+j*step,channel=River(z),width=Width(z);
                    for(int i=0;i<=n;i++)
                    {
                        int v=i+stride*j;
                        float x=left+i*step;
                        float bank=Abs(x-channel)-width;
                        var lane=Access.At(x,z);
                        float h=Access.Elevation(x,z,BaseHeight(x,z),lane,out var cut);
                        mineral.Add(cut.pigment);
                        // Match every second boundary sample to the coarser grid beside it.
                        if(!high&&((i==0&&west)||(i==n&&east))&&(j&1)==1)
                            h=.5f*(Access.Surface(x,z-step)+Access.Surface(x,z+step));
                        if(!high&&((j==0&&south)||(j==n&&north))&&(i&1)==1)
                            h=.5f*(Access.Surface(x-step,z)+Access.Surface(x+step,z));
                        if(high){
                            // The inner shelf meets the edges of the coarse grid exactly.
                            float border=Min(Min(i,j),Min(n-i,n-j))*step;
                            float gravelBand=1-SmoothStep(0,1,InverseLerp(.137f,.35f,Abs(h)));
                            h+=gravelBand*(Noise(x*4.5f,z*4.5f)-.5f)*.069f;
                            if(border<.9f)h=Lerp(baseSoil.At(x,z).y,h,SmoothStep(0,1,border/.9f));
                        }
                        float pocket=Noise(x*.107f,z*.091f),bend=Noise(x*.022f,z*.028f);
                        float beach=1-SmoothStep(0,1,InverseLerp(1.7f,6.1f,bank-2.2f*bend));
                        float yard=Max(cut.apron,Max(.74f*cut.spoil,cut.tarn));
                        float rock=Max(cut.rock,InverseLerp(42,131,h+8*bend)*.86f);
                        float gravel=Max(Max(beach,cut.spoil*(.64f+.39f*pocket)),(.22f+pocket*.49f)*yard);
                        float mud=Max(.86f*yard,.36f*pocket)*(1-.94f*beach);
                        float grass=(1-Max(yard,beach))*(.68f+pocket*.32f)*(1-rock);
                        weights[v]=new Color(gravel,mud,grass,rock);
                        trails[v]=new Vector2(lane.across,lane.chain);
                        edge[v]=new Vector2(lane.Distance/lane.WidthScale,lane.type==Access.Kind.Spur?1:0);
                        vertices[v]=new Vector3(x,h,z);
                        if(i>0&&j>0&&Stratigraphy.Wetland(cut.index)&&bank>4) {
                            float bottom=Min(Min(h,vertices[v-1].y),Min(vertices[v-stride].y,vertices[v-stride-1].y));
                            if(bottom<0){
                                var a=new Vector3(x-step,0,z-step);
                                pools.Quad(a,a+Vector3.forward*step,new Vector3(x,0,z),a+Vector3.right*step,C(0x657365,22));
                            }
                        }
                        if(i<n&&j<n&&!(i>=sx&&i<sx+skip&&j>=sz&&j<sz+skip))
                        {
                            triangles[k++]=v;triangles[k++]=v+stride;triangles[k++]=v+stride+1;
                            triangles[k++]=v;triangles[k++]=v+stride+1;triangles[k++]=v+1;
                        }
                    }
                }
                if(k<triangles.Length)Array.Resize(ref triangles,k);
                var m=new Mesh {name=high?"Shingle shelf":"Alluvium",vertices=vertices,uv=trails,uv2=edge,triangles=triangles,colors32=weights};
                m.SetUVs(2,mineral);
                m.RecalculateNormals();
                m.UploadMeshData(true);
                var tarn=pools.Object(tile.node,"Slough",art.water,false);
                if(tarn){
                    tile.made.Add(tarn);
                    var pool=tile.node.GetChild(tile.node.childCount-1);
                    pool.gameObject.layer=4;
                    tile.slough=pool.GetComponent<MeshRenderer>();
                }
                ModelBank.Show(ModelBank.Empty(high?"Creek shelf":"Floodplain",tile.node),m,art.earth,detail&&!small);
                tile.made.Add(m);
                return new Soil(vertices,stride,step);
            }
        }
        sealed class Canopy
        {
            public Canopy distant;
            readonly List<Vector3> pts=new List<Vector3>(),normals=new List<Vector3>();
            readonly List<int> indices=new List<int>();
            readonly List<Vector2> uv=new List<Vector2>();
            readonly List<Color32> tint=new List<Color32>();
            // A branch grows in the direction of tip. Trunk ends get less skylight.
            public void Leaf(int cell,Vector3 stem,Vector3 tip,Vector3 wide,Color32 color,float light=.75f)
            {
                // Copy the same silhouettes at the same roots. Grass shorter than
                // a few pixels is represented by the ground cover texture.
                if(distant!=null&&(cell<12||tip.y-stem.y>.422f))
                    distant.Leaf(cell,stem,tip,wide,color,light);
                float u=(cell%4)*.25f, v=cell<4?1:cell<8?.5f:.25f;
                if(cell>=12)v=3-.25f*((cell-12)/4);
                float left=u+.0016f,right=u+.2484f,top=v-.0016f,bottom=v-(cell<4?.4984f:.2484f);
                int i=pts.Count;
                pts.Add(stem-wide);pts.Add(stem+wide);pts.Add(tip+wide);pts.Add(tip-wide);
                var n=Vector3.Cross(wide,tip-stem).normalized;
                if(cell>=12)n=(n+.343f*Vector3.up).normalized;
                normals.Add(n);normals.Add(n);normals.Add(n);normals.Add(n);
                uv.Add(new Vector2(left,bottom));uv.Add(new Vector2(right,bottom));
                uv.Add(new Vector2(right,top));uv.Add(new Vector2(left,top));
                Color32 deep=Shade(color,light,130);
                tint.Add(deep);tint.Add(deep);tint.Add(color);tint.Add(color);
                indices.Add(i);indices.Add(i+1);indices.Add(i+2);
                indices.Add(i+2);indices.Add(i+3);indices.Add(i);
            }
            // Tapered three-dimensional stems share a draw with the foliage.
            // Alpha zero distinguishes solid bark. V measures actual metres.
            public void Limb(Vector3 p,Vector3 q,float radius,float tip,Color32 pigment,int sides=7,float low=0)
            {
                var axis=(q-p).normalized;
                var tangent=CrossUp(axis);
                var right=Vector3.Cross(tangent,axis);
                int first=pts.Count;
                float run=(q-p).magnitude;
                if(distant!=null&&radius>.053f&&run>.53f)
                    distant.Limb(p,q,radius,tip,pigment,4,low);
                float turns=Max(.37f,PI*(radius+tip)*.815f);
                for(int i=0;i<=sides;i++)
                {
                    float a=i*(2*PI/sides);
                    var n=tangent*Cos(a)+right*Sin(a);
                    float extent=1+.067f*Cos(3*a);
                    pts.Add(p+n*(extent*radius));pts.Add(q+n*(extent*tip));
                    normals.Add(n);normals.Add(n);
                    tint.Add(pigment);tint.Add(pigment);
                    float u=i*turns/sides;
                    uv.Add(new Vector2(u,low*.79f));uv.Add(new Vector2(u,(low+run)*.79f));
                    if(i==sides)break;
                    int v=first+i*2;
                    indices.Add(v);indices.Add(v+1);indices.Add(v+2);
                    indices.Add(v+2);indices.Add(v+1);indices.Add(v+3);
                }
            }
            static Vector3 CrossUp(Vector3 a)=>Vector3.Cross(a,Abs(a.y)>.876f?Vector3.right:Vector3.up).normalized;
            // A drooping limb bends along its rib. The two halves fan out
            // and down from the stem, preserving its volume when edge on.
            public void Fan(int cell,Vector3 p,Vector3 middle,Vector3 tip,Vector3 breadth,Vector3 droop,Color32 c,bool crease)
            {
                if(distant!=null&&middle!=default&&breadth.sqrMagnitude>.0331f)
                    distant.Fan(cell,p,default,tip,breadth,Vector3.zero,c,false);
                float u=(cell%4)*.25f;
                float left=u+.0024f,right=u+.2476f;
                int first=pts.Count;
                var dir=(tip-p).normalized;
                Vector3 normal=Vector3.Cross(dir,breadth).normalized;
                if(normal.y<0)normal=-normal;
                int steps=crease?2:1;
                for(int j=0;j<=steps;j++)
                {
                    float f=j/(float)steps;
                    var rib=f==0?p:f==1?tip:middle;
                    float light=Lerp(.497f,1.15f,f);
                    for(int k=-1;k<=1;k+=2/steps)
                    {
                        pts.Add(rib+breadth*k+Abs(k)*droop);
                        normals.Add((normal+.521f*k*breadth.normalized+.208f*dir).normalized);
                        uv.Add(new Vector2(Lerp(left,right,.5f+.5f*k),.252f+f*.246f));
                        tint.Add(Shade(c,light-.083f*Abs(k),(byte)(130+125*f)));
                    }
                }
                for(int j=0;j<steps;j++)for(int k=0;k<steps;k++)
                {
                    int i=first+j*(steps+1)+k,b=i+steps+1;
                    indices.Add(i);indices.Add(i+1);indices.Add(b);
                    indices.Add(i+1);indices.Add(b+1);indices.Add(b);
                }
            }
            static Color32 Shade(Color32 c,float amount,byte weight)=>
                new Color32((byte)Min(255,c.r*amount),(byte)Min(255,c.g*amount),(byte)Min(255,c.b*amount),weight);
            Mesh Bundle(Patch patch,string label)
            {
                if(pts.Count==0)return null;
                var mesh=new Mesh{name=label};
                if(pts.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(pts);mesh.SetNormals(normals);mesh.SetColors(tint);
                mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.UploadMeshData(true);
                patch.made.Add(mesh);
                return mesh;
            }
            public void Finish(Patch patch,Material m)
            {
                var mesh=Bundle(patch,"Limb clusters");
                if(!mesh)return;
                var node=ModelBank.Empty("Needles and sedges",patch.node);
                var render=ModelBank.Show(node,mesh,m);
                render.shadowCastingMode=ShadowCastingMode.TwoSided;
                if(distant!=null)
                    patch.brush=new Patch.Detail(render,mesh,distant.Bundle(patch,"Tree crowns"));
            }
        }

        static Vector3 Radial(float a)=>new Vector3(Cos(a),0,Sin(a));
        void Tree(Canopy leaves,Random rng,Vector3 p,float mult,int kind)
        {
            // Every tree consumes one seed so that mesh detail has no effect
            // on where the next tree or the next collision object is placed.
            var r=new Random(rng.Next());
            bool deciduous=kind>1;
            float a=Rand(r,0,2*PI);
            float high=Rand(r,deciduous?7:9,deciduous?13.7f:20.7f)*mult;
            float extent=high*Rand(r,deciduous?.173f:.104f,deciduous?.311f:.198f);
            var end=p+Vector3.up*high+Radial(a)*Rand(r,-.141f,.057f)*high;
            int lum=r.Next(148,243);
            var tone=new Color32((byte)lum,(byte)Min(255,lum+r.Next(-9,13)),(byte)Min(255,lum+r.Next(-23,12)),255);
            float lane=Access.At(p.x,p.z).Distance;
            bool close=NearSite(p.x,p.z,small?53:68)||lane<(small?10:15)||Abs(Bank(p.x,p.z))<10;
            bool middle=NearSite(p.x,p.z,small?78:102)||lane<26||Abs(Bank(p.x,p.z))<21;
            float girth=Clamp(high*Rand(r,.0083f,.0134f),.069f,.304f);
            if(!close)
            {
                int spokes=middle?3:2;
                for(int i=0;i<spokes;i++)
                    leaves.Leaf(kind,p,end,Radial(a+i*(PI/spokes))*extent*Rand(r,1.29f,1.68f),tone,.591f);
                if(middle)leaves.Limb(p,end,girth,girth*.14f,C(0xcdbda8),5);
                return;
            }
            // A cylindrical trunk with buttress roots and a shifting live
            // crown. Low broken limbs and the occasional fork stay visible
            // through gaps in the needles.
            var bark=deciduous?C(0xffefd3):C(0xcec5b9);
            float bare=deciduous?Rand(r,.268f,.488f):kind==0?Rand(r,.07f,.211f):Rand(r,.171f,.373f);
            float collar=Min(.87f,high*.093f);
            Vector3 run=end-p;
            leaves.Limb(p,Vector3.Lerp(p,end,collar/high),girth*1.52f,girth,bark,9);
            leaves.Limb(Vector3.Lerp(p,end,collar/high),end,girth,.023f,bark,9,collar);
            for(int i=0;i<(small?7:14);i++)
            {
                var direction=Radial(a+i*2.399f);
                float t=bare*Rand(r,.21f,.929f);
                Vector3 start=p+run*t;
                var finish=start+direction*Rand(r,girth+.139f,extent*.481f+.17f)+Vector3.up*Rand(r,-.21f,.318f);
                leaves.Limb(start,finish,girth*Rand(r,.116f,.227f),.007f,C(0x928271),3);
                if(!small&&i<5){
                    // Low, asymmetric root flares turn into the gravel.
                    float r0=girth*(1.46f+.227f*Cos(7.34f*i+a));
                    var c=p+Vector3.up*(.167f+girth*.5f)+direction*r0;
                    leaves.Limb(p+Vector3.up*(.211f+girth*1.38f),c,girth*.559f,girth*.402f,bark,5);
                    leaves.Limb(c,c+direction*girth*1.247f-Vector3.up*.181f,girth*.402f,.018f,bark,4);
                }
            }
            int layers=deciduous?(small?8:12):small?13:19;
            float angle=a;
            for(int j=0;j<layers;j++)
            {
                float u=j/(float)layers;
                float f=Lerp(bare,.996f,u);
                float crown=deciduous?Pow(Max(.003f,Sin((.12f+u*.88f)*PI)),.49f):.087f+Pow(1-u,.799f);
                int count=r.Next(small?3:4,small?6:8);
                angle+=Rand(r,1.083f,2.621f);
                for(int k=0;k<count;k++)
                {
                    float yaw=angle+k*(2*PI/count)+Rand(r,-.142f,.142f);
                    Vector3 direction=Radial(yaw);
                    Vector3 span=Radial(yaw+PI*.5f);
                    float t=Clamp01(f+Rand(r,-.017f,.018f));
                    Vector3 at=p+run*t;
                    float size=extent*crown*Rand(r,.754f,1.168f);
                    float slope=deciduous?Rand(r,.341f,1.347f):
                        Rand(r,-.457f,-.071f)+u*.572f+Pow(u,7);
                    var tip=at+size*(direction+Vector3.up*slope);
                    var middlePoint=Vector3.Lerp(at,tip,.486f)-Vector3.up*(size*Rand(r,.032f,.212f));
                    middlePoint+=span*(size*Rand(r,-.134f,.113f));
                    float wide=size*Rand(r,.307f,.466f);
                    var lift=Vector3.up*Rand(r,-.658f,.655f);
                    var breadth=(span+lift).normalized*wide;
                    var droop=Vector3.down*(size*Rand(r,.017f,.266f));
                    bool detail=!small&&size>1.176f&&(j<6||(k+j)%3!=1);
                    if(!detail)droop=Vector3.zero;
                    leaves.Fan(kind+4,at,middlePoint,tip,breadth,droop,tone,detail);
                    if(size>1.401f&&(!small||k%2==0)){
                        leaves.Limb(at,detail?middlePoint:Vector3.Lerp(at,tip,.61f),
                            girth*.169f,.011f,bark,3);
                        var off=direction+span*(k%2==1?.379f:-.416f);
                        var bottom=Vector3.Lerp(at,middlePoint,.501f);
                        var lower=bottom+off*(size*.637f)+Vector3.up*(size*(slope*.442f-.181f));
                        leaves.Fan(kind+4,bottom,default,lower,Vector3.up*wide*.618f+span*wide*.211f,Vector3.zero,tone,false);
                    }
                }
            }
            for(int i=0;i<3;i++)
                leaves.Leaf(kind+4,p+run*.854f,end+Vector3.up*(high*.0347f),
                    Radial(a+i*PI/3)*extent*.318f,tone,.624f);
        }
        void Understory(Canopy leaves,Random r,Soil soil,int x0,int z0)
        {
            // Clumping depends on the local understory rather than independent
            // seeds in each cell. A species band continues across patch seams.
            bool village=NearSite(x0+30,z0+30,87);
            bool stream=Abs(x0+30-River(z0+30))<91;
            bool handy=village||stream||Access.At(x0+30,z0+30).Near;
            int count=handy?(small?461:825):(small?152:328);
            const float edge=.069f;
            void Grow(int species,Vector3 at,float h,float wide,float lean,float angle,Color32 tone,int sheets)
            {
                var slope=Radial(angle+1.097f)*lean;
                var end=at+h*(Vector3.up+slope);
                for(int k=0;k<sheets;k++){
                    var v=Radial(angle+PI*k/sheets);
                    Vector3 foot=at-Vector3.up*Max(.018f,h*.071f);
                    var drift=v*(h*Rand(r,-.116f,.139f));
                    leaves.Leaf(species+12,foot+drift*.326f,end+drift+Vector3.up*(h*Rand(r,-.05f,.11f)),
                        v*wide,tone,species<8?.773f:.698f);
                }
            }
            for(int j=0;j<count;j++)
            {
                float x=x0+Rand(r,edge,Size-edge),z=z0+Rand(r,edge,Size-edge);
                float b=Bank(x,z);
                if(b<-.69f)continue;
                var lane=Access.At(x,z);
                float furrow=lane.Distance/lane.WidthScale;
                if(furrow<2.29f||NearSite(x,z,19.65f)||Occupied(x,z,.623f))continue;
                var body=Stratigraphy.Read(x,z,lane.Distance,b);
                if(body.rock>.67f||body.spoil>.7f||body.tarn>.84f)continue;
                bool shoal=b<3.56f||body.tarn>.3f;
                bool verge=furrow<6.6f;
                float vigor=Noise(x*.082f,z*.062f);
                float stand=Noise(x*.0347f,z*.0374f);
                if(!verge&&!shoal&&vigor<.296f)continue;
                var p=soil.At(x,z);
                int n=handy?r.Next(small?2:4,small?6:10):r.Next(1,4);
                float phi=Rand(r,0,2*PI);
                bool willows=!verge&&(stand>.607f||shoal)&&vigor>.39f;
                bool heavy=willows||vigor>.69f;
                int tall=r.Next(100);
                if(!village||!NearSite(x,z,23))
                {
                    if(!verge&&p.y>-.132f&&tall<(willows?37:heavy?26:5)){
                        int shrub=shoal?r.Next(14,16):r.Next(11,16);
                        float high=Rand(r,.974f,willows?2.935f:1.774f);
                        byte light=(byte)r.Next(151,242);
                        var hue=new Color32(light,light,(byte)(light*.961f),255);
                        Grow(shrub,p,high,high*Rand(r,.491f,.694f),Rand(r,-.21f,.237f),phi,hue,small?3:5);
                        if(!small)for(int i=0;i<4;i++){
                            var tip=p+Radial(phi+i*1.67f)*high*.274f+Vector3.up*(.611f*high);
                            leaves.Limb(p,tip,.029f*high,.003f,C(0xae9e87),4);
                        }
                    }
                    else if(!shoal&&tall>94&&furrow>3.71f){
                        float brush=Rand(r,.671f,1.372f);
                        Grow(r.Next(9,12),p,brush,brush*.641f,Rand(r,-.31f,.234f),phi,
                            new Color32(187,182,176,255),3);
                    }
                }
                for(int k=0;k<n;k++){
                    float rad=Rand(r,0,1)*(heavy?2.56f:verge?1.371f:1.91f);
                    var d=Radial(phi+k*2.399f)*rad;
                    float a=x+d.x,c=z+d.z;
                    if(a<x0+edge||a>x0+Size-edge||c<z0+edge||c>z0+Size-edge)continue;
                    if(furrow<7.58f){
                        var ground=Access.At(a,c);
                        float clear=ground.Distance/ground.WidthScale;
                        if(clear<Rand(r,2.25f,2.823f))continue;
                    }
                    var root=soil.At(a,c);
                    if(root.y<-.23f)continue;
                    float side=2.399f*k+phi;
                    int plant;
                    float size;
                    if(shoal&&b<2.53f){
                        plant=b<1.62f?(k%3==1?4:6):k%4==0?7:1;
                        size=Rand(r,.51f,1.21f);
                    }
                    else if(heavy&&!verge&&k%4==1){
                        plant=r.Next(8,11);
                        size=Rand(r,.396f,.973f);
                    }
                    else{
                        plant=stand>.407f?(tall%18==0?5:tall%4==1?2:0):(k%3==0?1:3);
                        if(tall==4&&k%2==1)plant=7;
                        size=Rand(r,.281f,.687f)*(heavy?1.147f:verge?.966f:.837f);
                    }
                    float breadth=size*Rand(r,.523f,.937f);
                    byte g=(byte)r.Next(158,254);
                    var tone=new Color32((byte)(g*Rand(r,.931f,.999f)),g,(byte)(g*Rand(r,.84f,.989f)),255);
                    Grow(plant,root,size,breadth,Rand(r,-.286f,.262f),side,tone,handy?2:1);
                }
            }
            if(!handy)return;
            // Deadfall, windthrow and broken limbs stop above the water table.
            int stems=small?6:14;
            for(int j=0;j<stems;j++){
                float x=x0+Rand(r,4,Size-5),z=z0+Rand(r,4,Size-5),angle=Rand(r,0,2*PI);
                float radius=Rand(r,.059f,.186f);
                Vector3 along=Radial(angle),e=along*Rand(r,1.374f,5.716f);
                if(Bank(x,z)<-1.7f||NearSite(x,z,27)||Occupied(x,z,3.5f)||Access.At(x,z).Distance<4.08f||
                    Access.At(x+e.x,z+e.z).Distance<3.88f)continue;
                if(Stratigraphy.Read(x,z,Access.At(x,z).Distance,Bank(x,z)).Open>.417f||
                    Stratigraphy.Read(x+e.x,z+e.z,Access.At(x+e.x,z+e.z).Distance,Bank(x+e.x,z+e.z)).Open>.417f)continue;
                var a=soil.At(x,z)+Vector3.up*radius*.57f;
                var b=soil.At(x+e.x,z+e.z)+Vector3.up*radius*.79f;
                var mid=Vector3.Lerp(a,b,.5f);
                if(a.y<-.29f||b.y<-.21f||Abs(a.y-b.y)>e.magnitude*.5f||
                   mid.y-soil.At(mid.x,mid.z).y>.3f+radius)continue;
                var wood=j%3==0?C(0xc5b99f):C(0xaca592);
                leaves.Limb(a,b,radius,radius*.591f,wood,7);
                for(int i=0;i<r.Next(4,8);i++){
                    var v=Vector3.Lerp(a,b,Rand(r,.119f,.931f));
                    var twig=Radial(angle+(i%2==0?-1:1)*Rand(r,.733f,1.885f));
                    leaves.Limb(v,v+(twig+Vector3.up*Rand(r,.13f,1.061f))*Rand(r,.207f,.63f),radius*.272f,.011f,wood,4);
                }
            }
        }
    }
}
