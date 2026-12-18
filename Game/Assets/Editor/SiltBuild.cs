using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Silt;

public static class SiltBuild
{
    const string Level = "Assets/Scenes/Gannet.unity";
    [MenuItem("Silt/Prepare the camera profile")]
    public static void Lenses()
    {
        const string resource="Assets/Resources/Art/LongLens.asset";
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(resource);
        if(profile)return;
        profile=ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile,resource);
        // Unity strips unused post-processing features at build time. Keep
        // the close lens in an asset, then set the focus on a runtime copy.
        var focus=profile.Add<DepthOfField>();
        focus.name="Close focus";
        focus.mode.Override(DepthOfFieldMode.Bokeh);
        focus.aperture.Override(3.2f);
        focus.bladeCount.Override(7);
        focus.bladeCurvature.Override(.697f);
        focus.focalLength.Override(50);
        focus.focusDistance.Override(1);
        AssetDatabase.AddObjectToAsset(focus,profile);
        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Silt/Set up the valley")]
    public static void Setup()
    {
        Lenses();
        Directory.CreateDirectory("Assets/Scenes");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Gannet Basin").AddComponent<ClaimGame>();
        EditorSceneManager.SaveScene(scene,Level);
        EditorBuildSettings.scenes=new[] {new EditorBuildSettingsScene(Level,true)};
        PlayerSettings.companyName="Nearby";
        PlayerSettings.productName="Silt & Steel";
        PlayerSettings.bundleVersion="0.9.0";
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.defaultScreenWidth=1440;
        PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.allowedAutorotateToPortrait=false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.WebGL.dataCaching=true;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        foreach(var t in new[]{NamedBuildTarget.Standalone,NamedBuildTarget.WebGL,NamedBuildTarget.Android,NamedBuildTarget.iOS})
            PlayerSettings.SetApplicationIdentifier(t,"com.nearbycoder.siltandsteel");
        var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icon.png");
        if(icon!=null) PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Silt/Build active target")]
    public static void Player()
    {
        if(!File.Exists(Level))Setup();
        var target=EditorUserBuildSettings.activeBuildTarget;
        bool sim=Environment.GetEnvironmentVariable("SILT_SIM")=="1";
        string destination=target switch {
            BuildTarget.StandaloneOSX=>"macOS/Silt and Steel.app",
            BuildTarget.StandaloneLinux64=>"Linux/SiltAndSteel.x86_64",
            BuildTarget.StandaloneWindows64=>"Windows/SiltAndSteel.exe",
            BuildTarget.WebGL=>"Web",
            BuildTarget.Android=>"Android/SiltAndSteel.apk",
            BuildTarget.iOS=>sim?"iOS-Simulator":"iOS",
            _=>throw new Exception("Unexpected target "+target)
        };
        if(target==BuildTarget.iOS){
            PlayerSettings.iOS.sdkVersion=sim?iOSSdkVersion.SimulatorSDK:iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.appleEnableAutomaticSigning=false;
        }
        if(target==BuildTarget.Android) EditorUserBuildSettings.buildAppBundle=false;
        if(target==BuildTarget.StandaloneWindows64){
            // Retain both Direct3D paths and ship Vulkan variants for the
            // -force-vulkan switch on machines with a different driver stack.
            PlayerSettings.SetUseDefaultGraphicsAPIs(target,false);
            PlayerSettings.SetGraphicsAPIs(target,new[]{GraphicsDeviceType.Direct3D11,
                GraphicsDeviceType.Direct3D12,GraphicsDeviceType.Vulkan});
        }
        string folder=Environment.GetEnvironmentVariable("SILT_OUTPUT")??"../Builds";
        var path=Path.GetFullPath(Path.Combine(folder,destination));
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        Debug.Log("[Basin] Building "+target+" to "+path);
        var opts=BuildOptions.None;
        if(Environment.GetEnvironmentVariable("SILT_FAST")=="1")opts|=BuildOptions.Development;
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {
            scenes=new[]{Level},locationPathName=path,
            target=target, options=opts,
            extraScriptingDefines=Environment.GetEnvironmentVariable("SILT_QA")=="1"?new[]{"SILT_QA"}:Array.Empty<string>()
        });
        Debug.Log($"[Basin] {report.summary.result} {target} {report.summary.totalSize} bytes {report.summary.totalTime}");
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception("Build failed for "+target);
    }
}
