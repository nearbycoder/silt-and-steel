using UnityEditor;
using UnityEngine;

public class PrintImport : AssetPostprocessor
{
    public override uint GetVersion() => 3;
    void OnPreprocessTexture()
    {
        bool office=assetPath.Contains("/Resources/Office/");
        bool negative=assetPath.Contains("/Resources/Archive/");
        bool proof=assetPath.Contains("/Resources/Catalog/")||negative||office;
        bool drawing=assetPath.Contains("/Resources/Parts/");
        if(!proof&&!drawing&&!assetPath.Contains("/Resources/Cartography/")&&!assetPath.Contains("/Resources/Print/")&&!assetPath.Contains("/Resources/Signs/"))return;
        var t=(TextureImporter)assetImporter;
        t.textureType=TextureImporterType.Default;
        t.sRGBTexture=true;
        t.isReadable=false;
        t.mipmapEnabled=true;
        t.alphaIsTransparency=true;
        t.wrapMode=TextureWrapMode.Clamp;
        t.filterMode=FilterMode.Trilinear;
        // Keep the fine line work, scales and lettering pixel-exact. The
        // large continuous-tone photos and paper use block compression.
        bool paper=assetPath.EndsWith("/Buckram.png") || assetPath.EndsWith("/Glassine.png") ||
            assetPath.EndsWith("/Contours.png") || assetPath.EndsWith("/Canvas.png") ||
            assetPath.Contains("/Parts/Section") || assetPath.Contains("/Parts/Core") ||
            assetPath.EndsWith("/Ivory.png") || assetPath.EndsWith("/Pulp.png") ||
            assetPath.EndsWith("/File.png") || assetPath.EndsWith("/Blueprint.png");
        bool district=assetPath.Contains("/Resources/Cartography/");
        // Block-compressed WebGL mip chains require power-of-two sources.
        // The draw code retains the aspect of the original camera plates.
        t.npotScale=district?TextureImporterNPOTScale.ToLarger:
            proof||paper?TextureImporterNPOTScale.ToNearest:TextureImporterNPOTScale.None;
        bool compress=proof||paper||district;
        t.textureCompression=compress?TextureImporterCompression.CompressedHQ:TextureImporterCompression.Uncompressed;
        if(compress)
        {
            t.compressionQuality=92;
            var web=t.GetPlatformTextureSettings("WebGL");
            web.overridden=true;
            web.maxTextureSize=proof&&!office?1024:2048;
            web.textureCompression=TextureImporterCompression.CompressedHQ;
            web.format=district||negative||office?TextureImporterFormat.DXT1Crunched:TextureImporterFormat.DXT5Crunched;
            web.compressionQuality=92;
            web.crunchedCompression=true;
            t.SetPlatformTextureSettings(web);
        }
        if(office){
            foreach(var platform in new[]{"iPhone","Android"}){
                var mobile=t.GetPlatformTextureSettings(platform);
                mobile.overridden=true;
                mobile.maxTextureSize=2048;
                mobile.format=TextureImporterFormat.ASTC_6x6;
                t.SetPlatformTextureSettings(mobile);
            }
        }
        t.maxTextureSize=office?4096:proof?1024:2048;
    }
}
