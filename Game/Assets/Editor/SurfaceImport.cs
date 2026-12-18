using UnityEditor;
using UnityEngine;

// Keep colour maps in sRGB. The normal maps are sampled directly as xyz, without
// a platform-specific two-channel swizzle, on desktop, WebGL and mobile.
public class SurfaceImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(!assetPath.Contains("/Resources/Surfaces/"))return;
        var t=(TextureImporter)assetImporter;
        bool foliage=assetPath.Contains("Boreal")||assetPath.Contains("Thicket");
        t.textureType=TextureImporterType.Default;
        t.sRGBTexture=!assetPath.Contains("_nor_")&&!assetPath.Contains("_noise");
        t.isReadable=false;
        t.maxTextureSize=assetPath.Contains("puresky")?4096:foliage?2048:1024;
        t.mipmapEnabled=true;
        t.wrapMode=TextureWrapMode.Repeat;
        t.filterMode=FilterMode.Trilinear;
        t.anisoLevel=4;
        t.textureCompression=TextureImporterCompression.Compressed;
        if(foliage) {
            t.alphaIsTransparency=true;t.mipMapsPreserveCoverage=true;t.alphaTestReferenceValue=.38f;
        }
        foreach(string platform in new[]{"WebGL","iPhone","Android"}){
            var settings=t.GetPlatformTextureSettings(platform);
            settings.overridden=true;
            settings.maxTextureSize=assetPath.Contains("puresky")||foliage?2048:1024;
            settings.format=platform=="WebGL"?TextureImporterFormat.Automatic:TextureImporterFormat.ASTC_6x6;
            t.SetPlatformTextureSettings(settings);
        }
    }
}
