using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
namespace Silt
{
    public partial class ClaimGame
    {
        UniversalAdditionalCameraData driverLens;
        UnityEngine.Rendering.Volume closeLens;
        DepthOfField optics;
        int detail;
        int detailWidth,detailHeight;
        void SetupOptics()
        {
            if(Application.isBatchMode)return;
            int level=Clamp(PlayerPrefs.GetInt("detailLevel",fast?1:2),0,2);
#if SILT_QA
            if(Flag("-film")!=null||Flag("-stillsHQ")!=null)level=4;
            if(int.TryParse(Flag("-look"),out int look))level=look;
#endif
            ApplyOptics(level);
        }
        void ApplyOptics(int level)
        {
            detail=level;
            detailWidth=Screen.width;detailHeight=Screen.height;
            eye.allowMSAA=true;
            var cameraData=driverLens=eye.GetUniversalAdditionalCameraData();
            cameraData.renderPostProcessing=level>=2;
            cameraData.antialiasing=level>=2&&level!=4?
                AntialiasingMode.SubpixelMorphologicalAntiAliasing:AntialiasingMode.None;
            cameraData.antialiasingQuality=AntialiasingQuality.High;
#if !UNITY_EDITOR
            if(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset pipeline){
                // Limit supersampling on already large desktop backbuffers.
                float fine=fast?1:Clamp(Sqrt(2937600f/Max(1,detailWidth*detailHeight)),1,1.39f);
                pipeline.renderScale=level==0?.731f:level==4?2:level>=2?fine:1;
                pipeline.msaaSampleCount=level==0?1:fast&&level==1?2:4;
            }
#endif
        }
        void SetLens(float distance=0,float focal=0,float aperture=0)
        {
            if(driverLens==null||detail<2||distance<.13f||focal<1||aperture<1)
            {
                if(closeLens&&closeLens.enabled){
                    closeLens.enabled=false;
                    if(driverLens!=null)driverLens.requiresDepthOption=CameraOverrideOption.UsePipelineSettings;
                }
                return;
            }
            if(!closeLens)
            {
                var t=ModelBank.Empty("Seven blade iris");
                closeLens=t.gameObject.AddComponent<UnityEngine.Rendering.Volume>();
                closeLens.isGlobal=true;
                closeLens.priority=17;
                closeLens.sharedProfile=Resources.Load<VolumeProfile>("Art/LongLens");
                closeLens.profile.TryGet(out optics);
            }
            if(!closeLens.enabled)closeLens.enabled=true;
            driverLens.requiresDepthTexture=true;
            optics.focusDistance.Override(distance);
            optics.focalLength.Override(focal);
            optics.aperture.Override(aperture);
        }
        void SetDetail(int level)
        {
            ApplyOptics(level);
            PlayerPrefs.SetInt("detailLevel",level);PlayerPrefs.Save();
        }
    }
}
