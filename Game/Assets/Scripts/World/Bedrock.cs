using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;
using Random=System.Random;

namespace Silt
{
    public sealed partial class Valley
    {
        static readonly int[][] stoneSeries={
            new[]{6},new[]{7,1},new[]{6},new[]{7},new[]{5,1},new[]{4,6},
            new[]{2,7},new[]{3,0},new[]{4,6,4},new[]{1,5},new[]{2,2,7},
            new[]{6},new[]{0,3,0},new[]{4,2,6},new[]{5,1,3},new[]{1,0,7}
        };
        static readonly int[] debris={5,5,0,5,1,4,2,3,4,1,2,5,3,4,5,5};
        static readonly float[] ribs={0,0,0,0,.106f,.46f,.184f,.1f,.692f,.321f,.348f,0,.664f,.619f,.873f,.421f};
        static readonly string[] bluffs={"Bluff0","Bluff1","Bluff2","Bluff3","Bluff4","Bluff5","Bluff6","Bluff7"};
        static readonly string[] talus={"Talus0","Talus1","Talus2","Talus3","Talus4","Talus5"};

        void Bedrock(Patch tile,int x0,int z0,List<CombineInstance> batch)
        {
            if(Stratigraphy.Nearest(x0+30,z0+30,136)<0)return;
            Random r=new Random(unchecked(x0*7397+z0*18289+9817));
            var soil=tile.soil;
            void Add(string model,Vector3 p,Vector3 scale,Quaternion q)
            {
                var m=Matrix4x4.TRS(p,q,scale);
                batch.Add(new CombineInstance{mesh=art.MeshOf(model),transform=m});
            }
            // Sample a stable, jittered grid. Both quality presets have the
            // same large solid rocks. The optional fine scree has no collider.
            for(int pass=0;pass<2;pass++)
            {
                int n=pass==0?14:small?12:19;
                float interval=Size/(float)n;
                for(int j=0;j<n*n;j++)
                {
                    float x=x0+(j%n+Rand(r,.061f,.939f))*interval;
                    float z=z0+(j/n+Rand(r,.061f,.939f))*interval;
                    float road=Access.At(x,z).Distance;
                    if(road<5.03f)continue;
                    var bank=Stratigraphy.Read(x,z,road,Bank(x,z));
                    int index=bank.index;
                    if(index<1||bank.tarn>.24f)continue;
                    float strength=Max(bank.rock,bank.spoil);
                    if(strength<.29f)continue;
                    float distance=Flat(sites[index],new Vector3(x,0,z));
                    if(distance<(pass==0?33.74f:26.9f)||distance>84||Occupied(x,z,pass==0?3.89f:1.58f))continue;
                    var p=soil.At(x,z);
                    Vector3 down=Normal(x,z);
                    Vector3 outward=new Vector3(down.x,0,down.z);
                    float grade=outward.magnitude;
                    if(grade<.014f)outward=Vector3.forward;
                    float scatter=Noise(x*.109f,z*.103f);
                    float density=grade*.92f+.71f*scatter-.16f;
                    var facing=Quaternion.LookRotation(outward);
                    if(pass==0)
                    {
                        if((index==5||index==8)&&Rand(r,0,1)<.489f*strength){
                            float size=Rand(r,.418f,1.361f);
                            Add(outcrops[r.Next(6)],p-Vector3.up*size*.427f,Vector3.one*size,facing);
                            tile.solid.Add(new Circle(p,1.13f*size));
                            continue;
                        }
                        if(road<9.14f||bank.crest<.86f||Rand(r,0,1)>ribs[index]*strength*density)continue;
                        int[] kinds=stoneSeries[index];
                        int k=kinds[r.Next(kinds.Length)];
                        float bulk=Rand(r,.69f,1.3f)*Lerp(.67f,1.119f,grade);
                        if(index==14||index==8)bulk*=1.219f;
                        if(index==5||index==7||index==4)bulk*=.694f;
                        float wide=bulk*Rand(r,.691f,1.256f),high=bulk*Rand(r,.63f,1.17f);
                        float tilt=Rand(r,2,27);
                        Quaternion turn=facing*Quaternion.Euler(tilt,Rand(r,-28,28),Rand(r,-18,12));
                        p.y-=high*Rand(r,1.05f,1.64f);
                        p-=outward.normalized*(bulk*grade*.55f);
                        Add(bluffs[k],p,new Vector3(wide,high,bulk),turn);
                        // Three circles preserve the voids between blocks.
                        for(int step=-1;step<=1;step++)
                            tile.solid.Add(new Circle(p+turn*Vector3.right*(step*wide*1.304f),1.24f*bulk));
                    }
                    else
                    {
                        float fall=1-.67f*grade;
                        if(Rand(r,0,1)>strength*(fall+.39f*scatter))continue;
                        int type=debris[index];

                        float q=Rand(r,.531f,1.319f);
                        var basis=Quaternion.FromToRotation(Vector3.up,down)*facing*Quaternion.Euler(0,Rand(r,-19,21),0);
                        Add(talus[type],p-Vector3.up*.031f,new Vector3(q,q*.914f,q),basis);
                    }
                }
            }
        }
    }
}
