using UnityEngine;
using static Silt.Basin;
using static UnityEngine.Mathf;

namespace Silt
{
    // Basin coordinates are in metres. The opening of each working faces its
    // access road, with u across the yard and v into the bank. Travel, soil,
    // vegetation, water and distant camera shots use the same section here.
    internal static class Stratigraphy
    {
        internal struct Exposure
        {
            public int index;
            public float apron,crest,rock,spoil,tarn,plain,silt,terrace;
            public Vector4 pigment;
            public float Height(float baseLevel)
            {
                if(plain>0)baseLevel=Lerp(baseLevel,Min(baseLevel,silt),plain);
                if(tarn>0)return Lerp(baseLevel+crest,-.231f,tarn);
                return terrace>0?Lerp(baseLevel+crest,.399f,terrace):baseLevel+crest;
            }
            public float Open=>Max(apron,Max(Max(spoil,rock),tarn));
        }
        // RGB scales for the soil, not a second copy of the texture set.
        // Alpha specifies the fraction of undisturbed material seen on a face.
        static readonly Vector3[] tints={
            new(.918f,1.012f,1.059f),new(1.149f,1.048f,.948f),new(.552f,.893f,1.389f),new(.868f,.924f,.668f),
            new(1.097f,.927f,.766f),new(.937f,1.064f,1.278f),new(1.154f,1.194f,1.024f),new(.432f,.538f,.61f),
            new(1.143f,1.18f,1.277f),new(1.143f,.871f,.636f),new(1.306f,1.339f,1.271f),new(.867f,.985f,.858f),
            new(.672f,.723f,.849f),new(1.016f,1.244f,1.507f),new(.883f,.88f,.697f),new(1.196f,1.031f,.792f)
        };
        public static Vector3 Till(int i)=>tints[i];
        static readonly float[] sides=Directions();
        static float[] Directions()
        {
            var result=new float[Sites.Length];
            for(int i=0;i<result.Length;i++)result[i]=Sign(Sites[i].X-River(Sites[i].Z));
            return result;
        }
        public static int Nearest(float x,float z,float r=101)
        {
            for(int i=0;i<Sites.Length;i++){
                var site=Sites[i];
                float dz=z-site.Z;
                if(Abs(dz)>r)continue;
                float dx=x-site.X;
                if(dx*dx+dz*dz<r*r)return i;
            }
            return -1;
        }
        public static bool Wetland(int index)=>index==2||index==3||index==7||index==11;
        static float Blend(float a,float b,float t)=>SmoothStep(0,1,InverseLerp(a,b,t));
        static float Knoll(float cross,float along,float width,float length){
            float a=cross/width,b=along/length;
            return Blend(1,0,a*a+b*b);
        }

        // Different levels of an abandoned channel. Edges are tied to the
        // deposit rather than world height so the stratum traverses a hillside.
        static float Steps(float d,float slope,float start,float width,float rise)
        {
            float t=(d-start)/width;
            return rise*(Blend(0,.68f,t)+.86f*Blend(1,1.61f,t)+.627f*Blend(2,2.624f,t))+
                   Max(0,t-2.65f)*slope;
        }
        static float NoiseAcross(float x,float z)=>Valley.Noise(.221f*x,.242f*z)-.478f;
        public static Exposure Read(float x,float z,float road,float bank)
        {
            int index=Nearest(x,z);
            Exposure cut=new Exposure{index=index};
            if(index<0||bank<-.25f)return cut;
            float u=(Sites[index].Z-z)*sides[index], v=(x-Sites[index].X)*sides[index];
            float r=Sqrt(u*u+v*v);
            float fade=Blend(101,73,r)*Blend(-.25f,4,bank);
            float broad=Valley.Noise(x*.0423f,z*.0393f)-.47f;
            float grain=Valley.Noise(z*.119f,x*.137f)-.51f;
            float warp=broad*7.42f+grain*2.76f;
            // Haul apron, service pullout and original trail into the pit.
            // More room extends along the working than out toward the river.
            float edge=Max(Abs(u-1.3f+Sin(v*.19f)*1.45f)-14.7f,Abs(v-8.8f)-12.78f);
            float lot=Blend(7.2f,-.6f,edge+warp);
            lot=Max(lot,Blend(10,4,Abs(u-4.6f+.2f*v)+warp*.47f)*Blend(-27,-8,v)*Blend(12,1,v));
            float rise=0,face=0,gravel=0,tarn=0;
            // Leave the measured road crown, work surface, bridge and test
            // flags untouched. A broad falloff lets banks meet their verges.
            float earth=fade*Blend(4.46f,13.93f,road)*Blend(27.3f,35,r);
            float d=v+warp+.0064f*u*u;
            float rim=r+warp*.84f;
            float lateral=Abs(u+.129f*v+warp);
            switch(index)
            {
                case 0: // low bar, with a drowned shelf at the first pan
                    lot*=.657f;
                    gravel=Blend(9.7f,2.1f,bank+warp*.49f)*Blend(43,17,Abs(u));
                    rise=1.57f*Knoll(u-14,v-40+warp,31,18);
                    break;
                case 1: // alternate banks either side of the old timber crib
                    rise=3.69f*Knoll(u-5,v-37,37,18)+1.94f*Knoll(u+32,v-17,18,29);
                    gravel=Blend(43,16,Abs(u+8))*Blend(52,13,v+warp)*Blend(6,19,v);
                    break;
                case 2: // blue-grey lacustrine clays and a pair of scour pools
                    tarn=Max(Knoll(u+7,v-45+warp*.768f,44,13),Knoll(u-35+warp*.611f,v-11+warp*.741f,13,29));
                    rise=2.14f*Knoll(u+4,v-62,46,13);
                    gravel=Blend(58,25,rim)*.81f;
                    break;
                case 3: // one long blind end of the abandoned meander
                    float loop=Sqrt((v-4)*(v-4)*.67f+(u+3)*(u+3));
                    tarn=Blend(13.6f,1.1f,Abs(loop-38+warp*.573f+Sin(u*.179f)*1.61f))*Blend(-23,-2,v+u*.16f);
                    rise=1.86f*Knoll(u+13,v-40,20,13);
                    gravel=Blend(17,6,Abs(loop-37+warp*.59f))*.888f;break;
                case 4: // piles spread from a single source below the mill
                    float arc=Sqrt((u+12)*(u+12)+(v-49)*(v-49))+warp*.552f;
                    gravel=Blend(43,28,arc)*Blend(11,21,v);
                    rise=gravel*(2.51f+1.63f*Sin(arc*.8f+grain*2.77f))+
                         4.66f*Knoll(u-17,v-64+warp,41,28);
                    face=.774f*gravel;break;
                case 5: // till ridge running obliquely through the timber
                    float moraine=v-.46f*u+warp;
                    rise=9.74f*Blend(28,49,moraine)*Blend(73,48,moraine)+3.5f*Knoll(u+29,v-37,27,27);
                    gravel=Blend(25,9,Abs(moraine-37))*Blend(-1,21,v);
                    face=gravel*.835f;break;
                case 6: // pale sand ledge above an open slope
                    rise=Steps(d-.147f*u,1.3f,29,14.51f,3.71f)*Blend(67,29,Abs(u+1));
                    gravel=Blend(16,33,v)*Blend(55,26,Abs(u));
                    face=.644f*Blend(18,6,Abs(d-34));break;
                case 7: // staggered black sand rows, pond on the return side
                    float row=v+4*Sin(u*.083f)+.26f*u+warp*.38f;
                    gravel=Blend(11,27,v)*Blend(67,48,v)*Blend(52,23,Abs(u+11));
                    rise=gravel*(2.86f+1.92f*Sin(row*.77f+broad*1.731f));
                    tarn=Knoll(u-32+warp*.27f,v-25,11,26);
                    face=.63f*gravel;break;
                case 8: // granite fall and two shoulders of a relict fan
                    float gate=d-.067f*u-5.1f*Knoll(u-1,v-46,8,25);
                    rise=Steps(gate,1.62f,34,13.6f,6.6f)*Blend(64,28,Abs(u+11));
                    gravel=Blend(12,32,v+warp)*Blend(67,34,Abs(u+6));
                    face=Max(.712f*gravel,Blend(28,43,gate)*Blend(69,54,gate));break;
                case 9: // iron stain on the west flank
                    float rust=v+.61f*u+warp;
                    rise=Steps(rust,1,34,11.3f,4.42f)*Blend(59,21,Abs(u-13));
                    gravel=Blend(24,9,Abs(rust-32));face=.679f*Blend(23,8,Abs(rust-39));break;
                case 10: // pale cemented scarp
                    float cement=d-.4f*u;
                    rise=9.17f*Blend(30,39,cement)*Blend(71,45,cement)+2.12f*Knoll(u-16,v-58,24,19);
                    face=Blend(21,5,Abs(cement-34));gravel=.76f*Blend(35,16,Abs(cement-31));break;
                case 11: // shallow distributaries in silty low ground
                    float channel=v+warp*.546f+Sin(u*.141f)*3.18f;
                    tarn=Max(Blend(9,2,Abs(channel-40-.21f*u))*Blend(65,27,Abs(u)),
                        Blend(8,1.4f,Abs(channel-52+.36f*u))*Blend(54,29,Abs(u-11)));
                    tarn=Max(tarn,Knoll(u+38+warp*.34f,v-22,11,34));
                    gravel=.75f*Blend(76,42,rim);break;
                case 12: // staggered bedrock descending in three distinct lifts
                    float stage=v-.196f*u+.032f*u*u+warp*.69f;
                    rise=Steps(stage,0,31,10.66f,5.531f)*Blend(58,29,Abs(u));
                    face=Blend(22,35,stage)*Blend(76,57,stage);
                    gravel=Blend(14,31,stage)*Blend(89,45,stage);break;
                case 13: // shattered lens of permafrost under an open saddle
                    float shelf=d+.287f*u;
                    rise=Steps(shelf,1.44f,37,14,5.8f)*(1-.92f*Knoll(u-10,v-42,19,42));
                    face=Blend(29,11,Abs(shelf-45));gravel=.8f*Blend(72,18,rim);
                    break;
                case 14: // paired walls keep the valley floor narrow
                    float gouge=Abs(u+Sin(v*.071f)*5.84f+warp*.473f)+Max(0,v-21)*.154f;
                    face=Blend(17,28,gouge)*Blend(51,41,gouge);
                    rise=(15.72f+5.1f*Sin(v*.08f+u*.21f)+1.97f*grain)*Blend(20,29,gouge)*
                         Blend(64,38,gouge)*Blend(-39,1,v);
                    gravel=Blend(54,17,lateral);break;
                case 15: // arcuate gravel terraces of the final channel
                    float crown=Max(v+.017f*u*u,lateral-.47f*v)+warp;
                    rise=Steps(crown,1.691f,31,13.68f,6.19f)*Blend(-24,1,v);
                    face=Blend(19,39,crown)*Blend(83,54,crown);
                    gravel=Blend(10,28,rim)*Blend(83,49,rim);break;
            }
            cut.terrace=Valley.Terrace(index,u,v)*Blend(4.46f,10.24f,road);
            if(cut.terrace>0)lot=Max(lot,cut.terrace*.883f);
            cut.apron=lot*(.917f+.083f*Clamp01(broad+grain+.5f));
            float gullies=NoiseAcross(x,z)+.65f*grain;
            float scallop=Max(face,.83f*gravel)*(.136f+Min(1,rise*.17f))*gullies;
            cut.crest=Max(0,rise*Clamp(1+broad*.38f+grain*.114f,.77f,1.27f)+1.56f*scallop)*earth;
            if(Wetland(index)){
                // Flatten the abandoned flood plain before cutting narrow
                // pools. Otherwise a metre-wide bank can slice a high hill
                // straight to the water table, leaving a spurious cliff.
                cut.silt=.53f+.46f*broad+.195f*grain;
                cut.plain=Blend(26.5f,33,r)*Blend(101,76,r)*Blend(4.46f,13.93f,road)*fade;
                cut.tarn=Clamp01(tarn*earth*1.94f);
            }
            cut.rock=Clamp01(face*earth)*(1-cut.tarn)*(1-cut.terrace);
            cut.spoil=Clamp01(gravel*fade)*Blend(2.6f,8.6f,road);
            float weight=Max(lot*.87f,Max(cut.rock,cut.spoil));
            var color=Vector3.Lerp(Vector3.one,tints[index],weight*fade);
            cut.pigment=new Vector4(color.x-1,color.y-1,color.z-1,cut.rock);
            return cut;
        }
    }
}
