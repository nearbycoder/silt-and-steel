#if SILT_QA
using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;
namespace Silt
{
    [Serializable] public class Slate : Rail
    {
        public string subject,scene,overlay;
        public float rate,speed,haulTime,stroke,iris,focus,mm,trim;
        public bool gear;
        public int claim,tool,plant,hands,ride,weather,beams;
        public float[] from,aim,platen;
        public float fov=44,light=.17f,phase=.34f,road,heading,progress=.31f;
        public bool hud;
    }
    [Serializable] public class Survey { public Slate[] views; }
    public partial class ClaimGame
    {
        Survey survey;
        int frameCounter;
        bool showScene;
        static Vector3 XYZ(float[] a)=>new Vector3(a[0],a[1],a[2]);
        readonly System.Collections.Generic.List<GameObject> setAside=new();
        void StageView(Slate set)
        {
            display.Visible(false);
            foreach(var o in setAside)if(o)o.SetActive(true);
            setAside.Clear();
            EnterField(0,true);
            game.Lease=game.Face=set.claim;
            game.Marks=set.claim*Benches;
            if(set.subject=="reclaim")game.Marks+=Benches;
            RefreshMarkers();
            game.Week=game.Marks+1;
            game.Tool=set.tool;game.Plant=set.plant;game.Hands=set.hands;
            for(int j=0;j<game.Hands;j++)game.Roles[j]=(int)Team[j].Rate;
            game.Tutorial=false; game.Ride=set.ride;game.Riding=set.ride>0;
            valley.headlights=(Valley.BeamMode)set.beams;
            if(set.gear)for(int j=0;j<game.Upgrades.Length;j++)game.Upgrades[j]=Min(3,Mods[j].Max);
            game.AutoWork=!game.Riding;
            game.CoverMoved=game.Cover;game.BenchVolume=game.Target*set.progress;
            game.Day=3;game.TimeOfDay=set.light*game.DayLength;
            game.Phase=0;game.Condition=1;
            game.Money=game.Marks*359.67;
            game.Material=game.IsDigging?game.StockLimit*.08:0;
            game.Cycles=game.IsDigging?36:13;
            game.WeekVolume=game.BenchVolume;
            pos=game.Tool==0&&game.Face==0?Valley.Point(game.X,game.Z):valley.sites[game.Face];
            heading=set.heading;
            if(set.subject=="cross"||set.subject=="deck"){
                pos=new Vector3(River(set.road)+set.stroke,Access.Deck,set.road);heading=90;
                Debug.Log($"[Road] {Access.Count} stations, {Access.Sections} links, {Access.Total:F0} m, steepest {Access.Steepest:P1}");
            }
            else if(set.scene=="arrive")pos=valley.sites[(game.Face+Sites.Length-1)%Sites.Length];
            else if(game.Riding)OnTrail(set.road);
            if(pit.Stale){pit.Dispose();pit=new Pit(art,game,fast);}
            valley.Stream(pos,true);
            Physics.SyncTransforms();
            if(game.IsDigging)pit.Aim=set.trim;
            WarmUp(set.phase);
            if(set.haulTime>0&&pit.haul!=null)
            {
                float skip=set.haulTime-pit.haul.Time;
                if(skip<0)skip+=40;
                pit.Visuals(skip);
            }
            seconds=4;
            showScene=!set.hud;
            markerVisible=false;toastAge=0;
            yaw=218;pitch=20;boomZoom=1.02f;
            Visuals(0,true);
            if(set.subject=="scale"){
                game.Day=1;game.TimeOfDay=0;game.Gold=game.BenchVolume=game.Phase=game.WeekVolume=0;game.Cycles=0;
                while(!game.Awaiting)
                {
                    if(game.Cycles%3!=0&&game.Phase>=game.BalancePoint-.04)game.Strike();
                    game.Advance(Step,true);
                }
                if(set.scene=="scaleTest")
                {
                    double factor=set.speed/Max(.00001f,(float)game.Gold);
                    for(int i=0;i<game.Daily.Length;i++)game.Daily[i]*=factor;
                    game.Gold=set.speed;
                }
                Report();
                titleClock=set.phase*2.62f;
                ReportScene(0);
            }
            if(set.scene=="map"){Open(Page.Map);selected=3;}
            if(set.scene=="outfit"){Open(Page.Market);}
            if(set.scene=="blueprint"){Open(Page.Market);tab=1;modPage=2;}
            if(set.scene=="portrait"){
                game.AutoWork=false;game.Service=300;
                pit.Arrange();miner.Visible(false);
                pit.Pose(set.stroke);
            }
            if(set.scene=="concentrate"){
                HandView();Mode();toastAge=0;
                for(int f=0;f<set.speed;f++){
                    if(!hand.Guiding&&hand.Stage<2)hand.Act();
                    hand.Step(Vector2.zero,Step);
                }
                Visuals(0,true);
            }
            if(set.scene=="sieve"){
                HandView();cameraMode=0;Mode();
                int before=-1;
                string note="";
                for(int i=0;i<set.speed;i++)
                {
                    if(hand.Stage!=before){
                        before=hand.Stage;
                        if(before<2&&set.rate==0 || before==2&&set.gear)hand.Act();
                    }
                    var grip=Vector2.zero;
                    if(set.rate!=0)
                        grip=hand.Stage==0?new Vector2(.92f*Sin(i*.101f),.018f*Cos(i*.07f)):
                            new Vector2(Sin(i*.089f)*.1f,set.rate);
                    hand.Step(grip,Step);
                }
                note=$"pose {hand.Grip} weight {hand.Kept:P1} stage {hand.Stage}";
                Debug.Log("[Sieve] "+note);
                Visuals(0,true);
            }
            if(set.scene=="stride"){
                game.AutoWork=false;OnTrail(set.road);
                moved=true;jog=Clamp01(set.rate);gait=set.phase;
                valley.Stream(pos,true);Visuals(0,true);
            }
            if(set.scene=="prints"){
                game.AutoWork=false;
                if(!game.Riding)OnTrail(set.road);
                heading+=set.heading;
                yaw=heading;
                for(int j=0;j<(int)set.speed;j++){
                    bool reverse=j>88;
                    motion=new Vector2(j>18&&j<65?set.rate:0,reverse?-1:1);
                    Travel(1/30f);
                    valley.LightAndSky(pos,game,seconds,set.light,set.weather);
                    Visuals(1/30f);
                }
                motion=Vector2.zero;
                valley.Stream(pos,true);
            }
            if(set.scene=="route"||set.scene=="cabRoute"||set.scene=="survey"||set.scene=="arrive"){
                bool approach=set.scene=="arrive";
                int next=approach?game.Face:(game.Face+1)%Sites.Length;
                Navigate(valley.sites[next],Sites[next].Name,next);
                if(set.scene=="survey"){
                    Open(Page.Map);selected=next;mapScale=RoundToInt(set.speed);
                }
                else{
                    if(set.scene=="cabRoute"||(approach&&set.stroke>0))cameraMode=2;
                    float target=Min(directions.Length-2.6f,approach?directions.Length-set.speed:set.speed);
                    if(approach&&target>55){
                        var p=directions.Move(target-55);
                        pos=Valley.Point(p.x,p.y);valley.Stream(pos,true);
                        var n=directions.Look(2);
                        heading=yaw=Atan2(n.x-pos.x,n.y-pos.z)*Rad2Deg;
                    }
                    int count=0;
                    while(routing&&directions.Length-directions.Remaining<target&&count++<4000){
                        Travel(.05f);
                        if(count%4==1)Visuals(.2f);
                    }
                    valley.Stream(pos,true);Visuals(0,true);
                }
            }
            if(set.scene=="boxVisit"){
                game.AutoWork=false;game.Riding=false;pos=valley.sites[game.Face];
                selected=game.Face;
                OpenPost(selected);
                int frames=0;
                while(routing&&frames++<4600){
                    Travel(1/45f);
                    if(frames%6==0)Visuals(6/45f);
                }
                if(game.Plates[selected]==0)throw new InvalidOperationException("Missing album entry");
                if(album){ClosePanel();ClosePanel();}
                Visuals(0,true);
            }
            if(set.scene=="crew"){Open(Page.Crew);crewPage=0;}
            if(set.scene=="valves")
            {
                Mode();
                if(rams==null)throw new InvalidOperationException("Unable to take control in "+set.name);
                toastAge=0;
                Physics.SyncTransforms();
                int ticks=0;
                for(;ticks<(int)set.stroke&&rams.Stage!=5;ticks++)
                {
                    if(!rams.Guiding)rams.Assist();
                    rams.Step(Vector2.zero,Vector2.zero,Step);
                    Physics.Simulate(Step);
                    if(rams.Stage==3&&pit.FeedOffset(true).sqrMagnitude>.0004f)
                        throw new InvalidOperationException("Uncalibrated tip pose on "+game.Tool);
                }
                Visuals(0,true);
            }
            if(set.scene=="cab"||set.scene=="valves")
            {
                cameraMode=2;PositionCamera(0,true);
                Vector3 offset=pit.FeedOffset(rams!=null);
                if(rams==null&&set.phase>=.63f&&set.phase<=.72f)
                {
                    if(Abs(set.trim)<.01f&&offset.magnitude>.03f)throw new InvalidOperationException("Reference drift "+game.Tool);
                    if(Abs(set.trim)>=8&&(Abs(offset.x)<.42f||Sign(set.trim)!=Sign(offset.x)))
                        throw new InvalidOperationException("Wrong guide side "+game.Tool);
                }
                Debug.Log($"[GS40] {set.name} {set.tool} stage {rams?.Stage} at {offset.ToString("F3")} t={set.stroke}");
            }
            if(set.scene=="play"||set.scene=="bank"){
                if(set.scene=="bank")pos=valley.sites[game.Face];
                HandView();Visuals(0,true);
                if(game.Tool==0)CheckHandCamera(set.name,set.scene=="bank");
            }
            if(game.Tool==0&&game.AutoWork)
                Debug.Log($"[Pan] {set.phase} gravel out {panCharge.Washed} / {panCharge.Total}");
            if(game.Tool>0&&!game.IsDigging&&game.AutoWork)
                Debug.Log($"[Scoop] deck {game.Plant} {set.phase} off {spadeLoad.Released} caught {spadeLoad.Delivered} / {spadeLoad.Total}");
            RefreshMarkers();
            if(set.scene=="plate"){
                // Photograph only the historical working. Take the modern camp,
                // crew, field gear and access markers out of this exposure.
                void Hide(Transform t){
                    if(t.gameObject.activeSelf){setAside.Add(t.gameObject);t.gameObject.SetActive(false);}
                }
                foreach(Transform child in valley.Camp(game.Face))if(child!=valley.Historic(game.Face))Hide(child);
                Hide(pit.root);Hide(miner.root);
            }
        }
        void CheckHandCamera(string shotName,bool tank)
        {
            var bowl=miner["Pan"];
            var brow=miner["Head"];
            float yTop=0,yBottom=1;
            float Y(Vector3 p)=>eye.WorldToViewportPoint(p).y;
            void Edge(Transform parent,Vector3 local)=>yBottom=Min(yBottom,Y(parent.TransformPoint(local)));
            for(int i=0;i<32;i++){
                var a=PI*i/16;
                if(tank)Edge(miner.root,new Vector3(.345f*Cos(a),.244f,.681f+.319f*Sin(a)));
                Edge(bowl,new Vector3(.224f*Cos(a),0,.224f*Sin(a)));
                yTop=Max(yTop,Y(brow.TransformPoint(.148f*Cos(a),.271f,.164f*Sin(a))));
            }
            float band=(Screen.height-(top+(H-194)*screenScale))/Screen.height;
            Debug.Log($"[Framing] {shotName} top={1-yTop:F3} lower={yBottom:F3} gap={yBottom-band:F3}");
        }
        void WarmUp(float phase)
        {
            if(game.IsDigging){
                for(float elapsed=0;elapsed<phase*game.CycleTime;elapsed+=Step){
                    game.Phase=elapsed/game.CycleTime;
                    pit.PhysicsStep(Step,true);Physics.Simulate(Step);
                }
            }
            game.Phase=phase;
            pit.Visuals(phase*(float)game.CycleTime);
        }
        void OnTrail(float z)
        {
            float x=Valley.Road(z);
            pos=Valley.Point(x,z);
            heading=Atan2(Valley.Road(z+2)-Valley.Road(z-2),4)*Rad2Deg;
            yaw=heading;
        }
        Transform Anchor(string subject)
        {
            if(subject!=null&&subject.StartsWith("staff")) return pit.Worker(int.Parse(subject.Substring(5)));
            if(subject!=null&&subject.StartsWith("aux")) return pit.root.Find(subject.Substring(3));
            return subject switch {
                "historic"=>valley.Historic(game.Face),"box"=>valley.CasePost(game.Face),"scale"=>display.root,"pan"=>miner.root,"bowl"=>miner["Pan"],"ride"=>vehicle.root,
                "bucket"=>pit.rig["Bucket"],"dig"=>pit.rig.root,"wash"=>pit.plant.root,
                "cut"=>pit.root,"sky"=>pit.root,"reclaim"=>pit.root,"truck"=>pit.haul.Carrier,_=>null
            };
        }
        Vector3 OnSet(string subject,Vector3 v)
        {
            var t=Anchor(subject);
            return t!=null?t.TransformPoint(v):pos+v;
        }
        void TakeFocus(Slate set,float measured=0)
        {
            if(set.iris<1){SetLens();return;}
            float focus=set.focus;
            if(focus<=0)focus=measured;
            if(focus<=0&&set.aim?.Length==3)
                focus=Vector3.Distance(eye.transform.position,OnSet(set.subject,XYZ(set.aim)));
            SetLens(focus,set.mm,set.iris);
        }
        void Seek(Slate set)
        {
            StageView(set);
            valley.ResetSweep(seconds);
            seconds+=set.stroke*1.56f;
            if(set.from!=null&&set.from.Length==3){
                eye.transform.position=OnSet(set.subject,XYZ(set.from));
                eye.transform.LookAt(OnSet(set.subject,XYZ(set.aim)));
                eye.fieldOfView=set.fov;
            }
            valley.LightAndSky(pos,game,seconds,set.light,set.weather);
            if(pit.rig!=null&&!game.Riding)weather?.Advance(.318f,valley,pit,game,null,0);
            TakeFocus(set);
        }
        bool ScoutFrame()
        {
            if(frameCounter%4==0){
                if(shot>=survey.views.Length){enabled=false;Application.Quit(0);return true;}
                var set=survey.views[shot];
                Seek(set);
            }
            if(frameCounter%4==2){
                CountSurfaces(survey.views[shot].name);
                ScreenCapture.CaptureScreenshot(Path.Combine(output,survey.views[shot++].name+".png"));
            }
            frameCounter++;return true;
        }
    }
}
#endif
