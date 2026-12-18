using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using static Silt.Basin;

// Render the survey photographs from the original Unity scene. The darkroom
// works on the supersampled 3:2 negative, before GPU texture compression.
// Only the finished mounts are included in the player.
public static class SiltArchive
{
    const int w=768,h=512;
    static float Luma(Color32 p)=>(p.r*.263f+p.g*.647f+p.b*.09f)/255;
    static byte Ink(float x)=>(byte)Clamp(RoundToInt(x),0,255);
    [MenuItem("Silt/Develop survey negatives")]
    public static void Develop()
    {
        var source=Environment.GetEnvironmentVariable("SILT_NEGATIVES");
        if(string.IsNullOrEmpty(source))source=EditorUtility.OpenFolderPanel("Folder of 3:2 negatives","","");
        if(string.IsNullOrEmpty(source))throw new ArgumentException("Provide a folder of Unity exposures.");
        var dir=Path.Combine(Application.dataPath,"Resources","Archive");
        Directory.CreateDirectory(dir);
        var tex=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
        var print=new Texture2D(w,h,TextureFormat.RGB24,false,true);
        var pixels=new Color32[w*h];
        var field=new float[w*h];
        var hist=new int[256];
        for(int i=0;i<Sites.Length;i++)
        {
            var seed=new System.Random(24401+i*219);
            float R()=>(float)seed.NextDouble();
            var file=Path.Combine(source,"s"+i.ToString("00")+".png");
            if(!tex.LoadImage(File.ReadAllBytes(file))||tex.width!=w*2||tex.height!=h*2)
                throw new ArgumentException("Expected 1536 × 1024 render at "+file);
            var pair=tex.GetPixels32();
            Array.Clear(hist,0,256);
            for(int j=0;j<h;j++)for(int k=0;k<w;k++){
                int a=j*4*w+k*2;
                float m=(Luma(pair[a])+Luma(pair[a+1])+Luma(pair[a+2*w])+Luma(pair[a+2*w+1]))*.25f;
                field[j*w+k]=m;
                hist[Ink(m*255)]++;
            }
            float Cutoff(float fraction)
            {
                int sum=0;
                for(int j=0;j<hist.Length;j++){
                    sum+=hist[j];
                    if(sum>=w*h*fraction)return j/255f;
                }
                return 1;
            }
            float low=Cutoff(.007f)*.86f,high=Cutoff(.993f);
            float contrast=1/Max(.226f,high-low);
            float fade=R()*8.2f;
            for(int y=0;y<h;y++)for(int x=0;x<w;x++){
                int a=y*w+x;
                float v=field[a];
                float edge=Min(Min(x,w-x-1),Min(y,h-y-1));
                if(edge>2)
                    v+=(v-.25f*(field[a-2]+field[a+2]+field[a-w]+field[a+w]))*.32f;
                float u=(x+.5f)/w-.489f,t=(y+.5f)/h-.51f;
                float distance=u*u+t*t;
                float value=Clamp01((v-low)*contrast);
                value=(value*.7f+.3f*SmoothStep(0,1,value));
                value=Pow(value,.811f)*(1-.799f*distance*distance);
                float dust=(R()+R()+R()-1.5f)*9.8f;
                if(R()<.0013f)dust+=R()*116;
                float blot=PerlinNoise(27+i+x*.018f,74+y*.018f)-.5f;
                float p=value*203+22+fade+dust+blot*8.9f;
                if(edge<2+blot*5+R()*3)p=Lerp(p,219+blot*43,R()*.95f);
                float bias=6.4f+Sin(value*PI)*9.7f;
                pixels[a]=new Color32(Ink(p+bias),Ink(p+1),Ink(p-bias*.95f),255);
            }
            print.SetPixels32(pixels);print.Apply();
            File.WriteAllBytes(Path.Combine(dir,"Silver"+i.ToString("00")+".jpg"),print.EncodeToJPG(91));
        }
        UnityEngine.Object.DestroyImmediate(tex);UnityEngine.Object.DestroyImmediate(print);
        AssetDatabase.Refresh();
        Debug.Log("[Survey] Printed "+Sites.Length+" silver plates.");
    }
}
