using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        [System.Serializable] sealed class Roll {public Rail[] takes;}
        Roll closing;
        Pit portrait;
        Renderer[] liveYard;
        int cutAway;
        float frameAt,leader;
        bool Rolling=>portrait!=null;

        // Replay is a camera-only interlude. Even a half-finished direct
        // bucket load and a player's position on the far bank must survive it.
        void RollEnding()
        {
            if(!game.Won||Rolling)return;
            if(closing==null)
            {
                var data=Resources.Load<TextAsset>("Art/Closing");
                closing=JsonUtility.FromJson<Roll>(data.text);
                Resources.UnloadAsset(data);
            }
            Save();
            page=Page.Complete;toastAge=0;leader=frameAt=0;
            weather?.Reset();
            // Leave the rigid bodies active while the simulation is paused.
            // Deactivating the hierarchy would reset their contact manifolds.
            liveYard=pit.root.GetComponentsInChildren<Renderer>(true);
            foreach(var part in liveYard)part.forceRenderingOff=true;
            vehicle?.Visible(false);
            var site=JsonUtility.FromJson<Operation>(JsonUtility.ToJson(game));
            site.Face=Sites.Length-1;site.Phase=site.Aim=0;
            site.Riding=site.RunStock=site.AutoWork=false;site.Service=300;
            var last=site.Register[site.Register.Length-1];
            if(last?.HasOutfit==true){site.Hands=last.Crew;site.Tool=last.Tool;site.Plant=last.Plant;}
            portrait=new Pit(art,site,fast);
            portrait.Arrange();
            valley.Connect(portrait,null);
            // A manually held pan can only re-enter the film after a replay.
            // Leave its live charge alone, and open on the grove in that case.
            SwitchTake(hand==null?0:1);
            if(music!=null&&audioStarted)
            {
                music.Stop();music.clip=Clip("returning");songQueued=true;
            }
            ClosingCamera(0);
        }
        void SwitchTake(int number)
        {
            cutAway=number;frameAt=0;
            if(number>=closing.takes.Length){EndFilm();return;}
            if(number==0){
                var at=valley.sites[0]+Vector3.left*2.86f;
                at.y=-.206f;
                valley.Stream(at,true);
                miner.Visible(true);
                miner.FirstPerson(false);
                miner.Prop("Pan",true);miner.Prop("Spade",false);
                miner.root.SetPositionAndRotation(at,Quaternion.Euler(0,-48,0));
            }
            else if(number==1)
            {
                miner.Visible(false);
                valley.Stream(portrait.root.position,true);
                Shader.SetGlobalVector("_SamplePan",Vector4.zero);
            }
            Shader.SetGlobalVector("_Boots",Vector4.zero);
            Shader.SetGlobalVector("_Frame",Vector4.zero);
            Shader.SetGlobalVector("_HeelL",Vector4.zero);
            Shader.SetGlobalVector("_HeelR",Vector4.zero);
            Shader.SetGlobalFloat("_HubShade",0);
            Shader.SetGlobalVector("_Runout",Vector4.zero);
        }
        void ClosingCamera(float dt)
        {
            if(!Rolling)return;
            frameAt+=dt*24;
            var shot=closing.takes[cutAway];
            if(frameAt>=shot.frames)
            {
                SwitchTake(cutAway+1);
                if(!Rolling)return;
                shot=closing.takes[cutAway];
            }
            float t=Clamp01(frameAt/shot.frames);
            if(cutAway==0)
            {
                float phase=Lerp(.094f,.968f,t);
                miner.Play("pan",phase);
                panCharge.Update(true,false,phase,0,true);
                var dish=miner["Pan"].position;
                Shader.SetGlobalVector("_SamplePan",new Vector4(dish.x,dish.z,Clamp01(1-Abs(dish.y)*4.21f),phase));
            }
            if(cutAway>=2)portrait.Pose(cutAway==2?frameAt/24:7.25f);
            portrait.shade?.Bind();
            shot.Pose(frameAt,out var at,out var focus,out float lens);
            var root=cutAway==0?miner.root:portrait.root;
            var origin=root.TransformPoint(at);
            var target=root.TransformPoint(focus);
            var camera=eye.transform;
            camera.position=origin;
            camera.LookAt(target);
            float needs=Max(1,1.62f/eye.aspect);
            eye.fieldOfView=2*Atan(Tan(lens*.5f*Deg2Rad)*needs)*Rad2Deg;
            float light=cutAway switch{0=>.216f,1=>.151f,2=>.654f,_=>Lerp(.75f,.947f,t)};
            valley.LightAndSky(root.position,game,seconds,light,0);
            float range=Vector3.Distance(origin,target);
            if(cutAway==0)SetLens(range,31,4.4f);
            else if(cutAway==1)SetLens(range,49,3);
            else if(cutAway==2)SetLens(range,47,3.4f);
            else SetLens();
            leader=shot.alpha!=null?shot.alpha[Min(shot.frames-1,(int)frameAt)]:1;
        }
        void EndFilm()
        {
            if(!Rolling)return;
            SetLens();
            portrait.Dispose();portrait=null;
            foreach(var part in liveYard)if(part)part.forceRenderingOff=false;
            liveYard=null;
            vehicle?.Visible(true);
            valley.Stream(pos,true);
            miner.Visible(true);
            Visuals(0,true);
            toastAge=0;
        }
    }
}
