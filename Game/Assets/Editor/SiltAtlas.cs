using System.IO;
using UnityEditor;
using UnityEngine;
using Silt;
using static Silt.Basin;
using static UnityEngine.Mathf;

// Print a survey plate in metres from the final terrain function. Bake the expensive
// hillshade and contours once. The live overlays use the same projection on all devices.
public static class SiltAtlas
{
    const int WidthPx=1470,HeightPx=1736;
    static Color Paper(int hex)=>new Color((hex>>16)/255f,(hex>>8&255)/255f,(hex&255)/255f);
    [MenuItem("Silt/Print topographic survey")]
    public static void Export()
    {
        int w=WidthPx,h=HeightPx;
        float mx=2*HalfWidth/w,mz=2*HalfLength/h;
        var field=new float[w*h];
        var pixels=new Color32[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)
            field[x+y*w]=Valley.Height((x+.5f)*mx-HalfWidth,(y+.5f)*mz-HalfLength);
        float Alt(int x,int y)=>field[Clamp(x,0,w-1)+Clamp(y,0,h-1)*w];
        Color sage=Paper(0x98b597),flat=Paper(0xe7d7ad),upper=Paper(0xe9d9b6),pine=Paper(0x769b79),
              water=Paper(0x428493),blue=Paper(0x195a69),red=Paper(0xa75230),umber=Paper(0x93623a),
              cream=Paper(0xfff0cc),grid=Paper(0x3c5346);
        for(int y=0;y<h;y++)
        {
            float z=(y+.5f)*mz-HalfLength;
            float r=River(z),waterWidth=Width(z);
            for(int x=0;x<w;x++)
            {
                float gx=(x+.5f)*mx-HalfWidth,alt=Alt(x,y);
                float near=Abs(gx-r)-waterWidth;
                float a=(Alt(x-2,y)-Alt(x+2,y))/(4*mx),b=(Alt(x,y+2)-Alt(x,y-2))/(4*mz);
                float slope=Sqrt(a*a+b*b);
                float shade=Clamp(.47f*(a+b),-.31f,.23f);
                float trees=PerlinNoise(53+gx*.002f,216+z*.0038f)+.21f*PerlinNoise(83+gx*.034f,624+z*.025f);
                float high=SmoothStep(0,1,InverseLerp(40,143,alt));
                Color color=Color.Lerp(flat,Color.Lerp(sage,pine,InverseLerp(.51f,.91f,trees)),SmoothStep(0,1,InverseLerp(1,8,alt)));
                color=Color.Lerp(color,upper,high)*(.98f+shade+.056f*PerlinNoise(x*.07f,y*.06f));
                if(alt>8.6f)
                {
                    float step=alt<48?8:12;
                    int level=RoundToInt(alt/step);
                    float width=Max(.13f,slope*mx);
                    float dist=Abs(alt-level*step)/width;
                    color=Color.Lerp(color,umber,(level%4==0?.75f:.39f)*(1-SmoothStep(0,1,InverseLerp(.28f,1.2f,dist))));
                }
                if(near<6)color=Color.Lerp(color,near<=0?water:blue,1-Clamp01(near/6));
                if(near<0)color=Color.Lerp(water,blue,Clamp01(1+near*.18f));
                var lane=Access.At(gx,z);
                float road=lane.Distance/lane.WidthScale;
                if(road<8.1f)color=Color.Lerp(color,cream,1-Clamp01((road-5.6f)/2.5f));
                bool minor=lane.type==Access.Kind.Spur;
                if(road<4.8f && (!minor||FloorToInt(lane.chain/18)%2==0))
                    color=Color.Lerp(color,lane.type==Access.Kind.Bridge?grid:minor?umber:red,
                        (1-Clamp01((road-2.5f)/2.3f))*(minor?.54f:.907f));
                float dx=Abs(Repeat(gx+250,500)-250),dy=Abs(Repeat(z+250,500)-250);
                if(Min(dx,dy)<2)color=Color.Lerp(color,grid,Min(dx,dy)<.94f?.39f:.19f);
                if(Min(dx,dy)<1.5f&&Max(dx,dy)<15)color=Color.Lerp(color,grid,.66f);
                float grain=((Hash((uint)(y*w+x))&255)/255f-.5f)*.054f;
                color+=new Color(grain,grain,grain,0);color.a=1;
                pixels[x+y*w]=color;
            }
        }
        var texture=new Texture2D(w,h,TextureFormat.RGB24,false);
        texture.SetPixels32(pixels);texture.Apply();
        const string dest="Assets/Resources/Cartography";
        Directory.CreateDirectory(dest);
        File.WriteAllBytes(dest+"/District.png",texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.Refresh();
        Debug.Log("[Basin] Survey plate printed.");
    }
}
