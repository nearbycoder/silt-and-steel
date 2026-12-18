using UnityEngine;
using UnityEngine.Rendering.Universal;
using static UnityEngine.Mathf;
namespace Silt
{
    public partial class ClaimGame
    {
        const int ReflectionSubject=26;
        Camera reflection,lookBack;
        bool fullRiver,emptyDesk;
        int worldLayers;
        readonly Plane[] riverView=new Plane[6];
        RenderTexture mirror,rear;
        void CabView()
        {
            bool pickup=vehicle!=null&&game.Riding&&game.Ride>=3;
            if(pickup)
            {
                var center=Project(pos);
                Shader.SetGlobalVector("_CabFix",new Vector4(center.x,center.y,Sin(heading*Deg2Rad),Cos(heading*Deg2Rad)));
            }
            bool on=pickup&&cameraMode==2&&page==Page.Field;
            Shader.SetGlobalFloat("_LiveMirrors",on?1:0);
            if(!on){
                if(lookBack)lookBack.enabled=false;
                return;
            }
            bool first=!lookBack;
            if(first)
            {
                lookBack=ModelBank.Empty("Rear view").gameObject.AddComponent<Camera>();
                lookBack.depth=eye.depth-1;
                lookBack.GetUniversalAdditionalCameraData().renderShadows=!fast;
                lookBack.allowMSAA=lookBack.allowHDR=false;
                lookBack.clearFlags=CameraClearFlags.SolidColor;
                lookBack.backgroundColor=eye.backgroundColor;
                lookBack.cullingMask=eye.cullingMask&~(1<<27);
                lookBack.nearClipPlane=.19f;lookBack.farClipPlane=eye.farClipPlane;
                lookBack.fieldOfView=52;
                rear=new RenderTexture(fast?288:432,fast?112:168,16,RenderTextureFormat.ARGB32);
                rear.name="Tailgate camera";rear.wrapMode=TextureWrapMode.Clamp;
                rear.Create();
                lookBack.targetTexture=rear;
                Shader.SetGlobalTexture("_RearScreen",rear);
            }
            var frame=vehicle.root;
            lookBack.transform.SetPositionAndRotation(frame.TransformPoint(0,1.46f,-3.069f),frame.rotation*Quaternion.Euler(7,180,0));
            lookBack.enabled=first||!fast||Time.frameCount%3==0;
#if SILT_QA
            if(first)Debug.Log($"[Basin] Cab frame {frame.position}, mirror {lookBack.transform.position}, camera {lookBack.transform.forward}");
#endif
        }
        // A second, shallow-buffer camera under the river. It is an ordinary URP
        // base camera rendered before the player. Water is the only excluded layer.
        void LateUpdate()
        {
            if(!eye||Application.isBatchMode)return;
            // The opaque office photograph fills the screen behind the
            // books. Leave the separate inspection camera free to orbit.
            if(AtDesk&&!HideHud)
            {
                if(!emptyDesk){
                    emptyDesk=true;
                    worldLayers=eye.cullingMask;
                    eye.cullingMask=0;
                    if(reflection)reflection.enabled=false;
                    if(lookBack)lookBack.enabled=false;
                }
                if(driverLens!=null)driverLens.renderPostProcessing=false;
                return;
            }
            if(emptyDesk){
                emptyDesk=false;
                eye.cullingMask=worldLayers;
                if(driverLens!=null)driverLens.renderPostProcessing=detail>=2;
            }
            if(page==Page.Field)tracks?.Render(pos);
            weather?.Render(eye,valley,seconds,page==Page.Field||page==Page.Title,
                cameraMode==2&&(game.Riding||Operating),Quaternion.Euler(0,heading,0)*Vector3.forward*speed);
            CabView();
            // Only a driver looking through wet glass needs an opaque color
            // resolve. Portable quality keeps the highlights without a copy.
            bool wet=page==Page.Field&&cameraMode==2&&(Operating||game.Riding&&game.Ride>=3)
                     &&valley.Rain>.01f&&!fast&&detail>0;
            if(driverLens&&driverLens.requiresColorTexture!=wet)driverLens.requiresColorTexture=wet;
            Shader.SetGlobalFloat("_WetOptics",wet?1:0);
            Vector3 at=eye.transform.position;
            float coverage=detail>=4?10000f:Clamp(.57735f/Tan(eye.fieldOfView*Deg2Rad*.5f),.59f,3.74f)*
                (detail==0?.736f:detail==1?1:fast?1.248f:1.6f);
            art.SelectDistance(at,coverage);
            valley.SelectTerrain(at,coverage);
            // Native portable quality has a separate reflection of the
            // prospector and the pan. The valley itself uses the sky probe.
            bool full=!fast||detail>=2;
            bool close=!title&&!game.Riding&&page==Page.Field&&detail>0&&miner.root.position.y<.36f&&
                       (miner.root.position-at).sqrMagnitude<15*15;
            bool visible=(full||close)&&(Abs(Valley.Bank(at.x,at.z))<95||
                Stratigraphy.Wetland(Stratigraphy.Nearest(at.x,at.z,125)))&&at.y>.08f&&at.y<74;
            if(visible){
                GeometryUtility.CalculateFrustumPlanes(eye,riverView);
                visible=valley.Reflects(riverView);
            }
            Shader.SetGlobalFloat("_HasMirror",visible?(full?1:2):0);
            if(!visible)
            {
                if(reflection)reflection.enabled=false;
                return;
            }
            if(!reflection)
            {
                reflection=ModelBank.Empty("River reflection").gameObject.AddComponent<Camera>();
                reflection.depth=eye.depth-2;
                reflection.allowHDR=false;reflection.allowMSAA=false;
                reflection.clearFlags=CameraClearFlags.SolidColor;
                reflection.nearClipPlane=.11f;
            }
            if(!mirror||fullRiver!=full){
                if(mirror){
                    reflection.targetTexture=null;
                    mirror.Release();Destroy(mirror);
                }
                fullRiver=full;
                reflection.GetUniversalAdditionalCameraData().renderShadows=!fast&&detail>0;
                reflection.backgroundColor=full?new Color(.323f,.409f,.417f):Color.clear;
                reflection.farClipPlane=full?eye.farClipPlane:24;
                reflection.cullingMask=full?eye.cullingMask&~(1<<4):1<<ReflectionSubject;
                int w=full?(fast?512:960):336;
                mirror=new RenderTexture(w,w*9/16,full?24:16,RenderTextureFormat.ARGB32);
                mirror.name="Reflected bank";
                mirror.wrapMode=TextureWrapMode.Clamp;
                mirror.filterMode=FilterMode.Bilinear;
                mirror.Create();
                reflection.targetTexture=mirror;
                Shader.SetGlobalTexture("_BankReflection",mirror);
            }
            reflection.enabled=true;
            var flip=new Vector3(1,-1,1);
            Vector3 face=Vector3.Scale(eye.transform.forward,flip), up=-Vector3.Scale(eye.transform.up,flip);
            reflection.transform.SetPositionAndRotation(Vector3.Scale(at,flip),Quaternion.LookRotation(face,up));
            reflection.fieldOfView=eye.fieldOfView;
            reflection.aspect=eye.aspect;
            // Reflecting both the camera and its up vector preserves the right vector.
            // The river shader reverses the vertical texture coordinate once.
        }
        void OnDestroy()
        {
            inspection?.Dispose();
            if(pressInk)Destroy(pressInk);
            tracks?.Dispose();
            weather?.Dispose();
            if(mirror){mirror.Release();Destroy(mirror);}
            if(reflection)Destroy(reflection.gameObject);
            if(rear){rear.Release();Destroy(rear);}
            if(lookBack)Destroy(lookBack.gameObject);
        }
    }
}
