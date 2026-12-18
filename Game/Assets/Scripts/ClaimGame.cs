using System;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame : MonoBehaviour
    {
        enum Page { Title, Slots, Field, Market, Crew, Map, Report, Journal, Guide, Options, Complete }
        Page page, back=Page.Field;
        ModelBank art;
        Valley valley;
        Operation game;
        Camera eye;
        Rail opening;
        Light sun;
        Rig miner, vehicle, display;
        PanCharge panCharge;
        SpadeLoad spadeLoad;
        Chassis chassis;
        Impressions tracks;
        WeatherSheet weather;
        Pit pit;
        Hydraulics rams;
        Vector2 bucketStick;
        HandWash hand;
        bool CanHoldPan=>game.Tool==0&&OnSite&&!routing&&(game.Tutorial||game.AutoWork);
        void ChangePan()
        {
            if(!CanHoldPan)return;
            if(hand!=null){Release();HandView();return;}
            if(game.Tutorial)Act();
            if(!game.AutoWork)return;
            cameraMode=0;game.Phase=0;
            game.Boost=game.Miss=false;
            speed=0;motion=Vector2.zero;
            hand=new HandWash(panCharge,game);
        }
        void HandAction()
        {
            int stage=hand.Stage;
            if(hand.Act())
            {
                Effect(hand.Kept>.935f?"gold":"wash");
                flash=.41f;
                Save();
            }
            else if(stage<2)Effect(stage==0?"grit":"wash",.67f);
        }
        void Mode()
        {
            if(CanHoldPan){ChangePan();return;}
            if(!Operating)return;
            if(game.RunStock){Notify("Finish or cancel the stockpile run first");return;}
            if(rams==null)
            {
                rams=new Hydraulics(pit,game);
                game.Phase=0;game.Boost=game.Miss=false;
                Notify("Direct control   /   Space assists one stroke");
            }
            else Release();
        }
        void Release()
        {
            hand=null;
            if(rams==null)return;
            rams=null;game.Phase=0;
            pit.PhysicsStep(0,false);pit.gravel?.ResetControls();
        }
        float seconds, clock, gait, jog, roll, scan, flash, toastAge, lastSave, titleClock;
        float boomZoom=1.08f, pitch=18, distance=5.88f, speed, yaw=-55, steer;
        int cameraMode, slot, selected, guide, tab, modPage, crewPage, targetSite=-1, targetCache=-1, targetLine=-1;
        Vector3 pos, destination;
        Route directions;
        bool fast, title, activeSave, saveError, routing, panel, askDelete, moved;
        string toast, accent;
        Ticket last;
        Operation[] slots = new Operation[3];
        const float Step=1/60f;
        static string Flag(string name)
        {
#if UNITY_STANDALONE || UNITY_EDITOR
            var args=Environment.GetCommandLineArgs();
            int i=Array.IndexOf(args,name);
            return i>=0 && i+1<args.Length ? args[i+1] : null;
#else
            return null;
#endif
        }
        void Awake()
        {
            try { Boot(); }
            catch(Exception e){Debug.LogException(e);enabled=false;}
        }
        void Boot()
        {
            Application.targetFrameRate=Clamp(PlayerPrefs.GetInt("frameLimit",60),30,120);
            QualitySettings.vSyncCount=0;
            Physics.simulationMode=SimulationMode.Script;
            Time.fixedDeltaTime=Step;
            Application.runInBackground=CaptureMode;
            fast=Application.isMobilePlatform || Application.platform==RuntimePlatform.WebGLPlayer || Flag("-lite")=="1";
#if SILT_QA
            if(Flag("-portable")=="1")QualitySettings.SetQualityLevel(0,true);
#endif
            QualitySettings.antiAliasing=fast?2:4;
            var cam=ModelBank.Empty("Field camera");
            eye=cam.gameObject.AddComponent<Camera>();
            eye.cullingMask&=~(1<<Turntable.Layer);
            eye.tag="MainCamera"; eye.nearClipPlane=.13f; eye.farClipPlane=3500;
            eye.fieldOfView=48; eye.allowHDR=false; eye.backgroundColor=new Color(.64f,.79f,.83f);
            SetupOptics();
            eye.clearFlags=CameraClearFlags.SolidColor;
            cam.gameObject.AddComponent<AudioListener>();
            sun=ModelBank.Empty("Northern sun").gameObject.AddComponent<Light>();
            sun.type=LightType.Directional;
            sun.shadows=PlayerPrefs.GetInt("shadows",1)==1?LightShadows.Soft:LightShadows.None;
            sun.shadowBias=.03f; sun.shadowNormalBias=.25f;
            RenderSettings.sun=sun;
            art=new ModelBank();
            opening=JsonUtility.FromJson<Rail>(Resources.Load<TextAsset>("Art/Attract").text);
            slot=Clamp(PlayerPrefs.GetInt("activeCamp",0),0,2);
            for(int i=0;i<3;i++)slots[i]=LocalCamp.Load(i);
            game=new Operation();
            pos=Valley.Point(game.X,game.Z);
            valley=new Valley(art,pos,sun,fast);
            if(!Application.isBatchMode){tracks=new Impressions(fast);weather=new WeatherSheet(art,fast);}
            miner=art.Create("Miner");
            panCharge=new PanCharge(art,miner,fast);
            spadeLoad=new SpadeLoad(art,miner,fast);
            foreach(var part in miner.root.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer=ReflectionSubject;
            display=art.Create("Scale");display.root.localScale=Vector3.one*2.68f;display.Visible(false);
            SetupSigns(); SetupSound();
            EnterTitle();
            Debug.Log($"[Basin] Ready. {art.Count} models, {art.clips.Count} clips.");
            BeginCapture();
        }
        void EnterTitle()
        {
            Save();
            tracks?.Clear();
            weather?.Reset();
            if(activeSave)slots[slot]=game;
            activeSave=false;
            title=true; page=Page.Title; titleClock=0;
            game=new Operation{Marks=19,Week=20,Tool=7,Plant=6,Hands=1,AutoWork=true, Condition=1, Phase=.113};
            pos=valley.sites[0];valley.Stream(pos,true);
            Release();pit?.Dispose();pit=new Pit(art,game,fast);
            miner.Visible(false);vehicle?.Remove();vehicle=null;
            display.Visible(false);routing=false;
            markerVisible=false;
            valley.SetProgress(0);
            speed=0; clock=0;
        }
        void EnterField(int id,bool fresh=false)
        {
            tracks?.Clear();
            weather?.Reset();
            slot=id; title=false;
            valley.headlights=Valley.BeamMode.Auto;
            game=(fresh?null:slots[slot])??new Operation{Seed=1781+slot*937};
            game.Riding &= game.Ride>0;
            pos=Valley.Point(game.X,game.Z);
            valley.Stream(pos,true);
            Release();pit?.Dispose();pit=new Pit(art,game,fast);
            miner.Visible(true);
            vehicle?.Remove();vehicle=null;
            heading=game.Heading; yaw=game.View;
            steer=steeringView=0; pitch=17;distance=5.74f;
            if(game.Tutorial||(game.AutoWork&&!game.IsDigging&&!game.Riding))HandView();
            cameraMode=0;clock=0;speed=0;
            scan=0;last=null;toastAge=0;
            moved=false;gait=jog=0;routing=false;activeSave=true;titleClock=0;askDelete=false;
            page=game.Awaiting?Page.Report:Page.Field;
            selected=game.Current;
            if(game.Awaiting)Report();
            RefreshMarkers();Visuals(0,true);
            Save();
        }
        void RefreshMarkers()
        {
            valley.SetProgress(game.Marks);
            valley.ShowSupplies(game.CacheBits);
            for(int i=0;i<Sites.Length;i++)for(int k=0;k<3;k++)
                valley.flags[i,k].gameObject.SetActive(!game.Sampled(i,(Line)k));
        }
        void Save()
        {
            if(!activeSave || CaptureMode || title || game==null)return;
            game.X=pos.x;game.Z=pos.z;game.Heading=heading;game.View=yaw;
            saveError=!LocalCamp.Write(slot,game);
            lastSave=Time.unscaledTime;
        }
        void OnApplicationPause(bool pause){if(pause) Save();}
        void OnApplicationFocus(bool focus){if(!focus)Save();}
        void OnApplicationQuit(){Save();}
        void Notify(string text,string color="gold")
        {
            toast=text;accent=color;toastAge=3.4f;
        }
        void Open(Page target)
        {
            if(target!=page)OpenDesk(target);
            if(inspection!=null)EndInspection();
            depotSurvey=target==Page.Map&&page==Page.Market;
            if((target==Page.Guide||target==Page.Options||target==Page.Slots) && page!=target)
                back=page;
            if(target==Page.Map){
                selected=NearestSample();
                cacheChoice=-1;mapScale=0;coreLog=album=false;
            }
            if(target==Page.Market) {tab=0;modPage=0;Array.Clear(browsing,0,browsing.Length);}
            if(target==Page.Guide)guide=0;
            if(target==Page.Journal)ledgerTab=0;
            if(target==Page.Crew){crewPage=0;assigning=-1;}
            askDelete=false;fileChoice=readInto=-1;incoming=null;fileMessage=null;page=target;
            if(activeSave && page!=Page.Field)Save();
        }
        void ClosePanel()
        {
            if(Rolling){EndFilm();return;}
            if(inspection!=null){EndInspection();return;}
            if(page==Page.Map&&(coreLog||album)){coreLog=album=false;return;}
            if(page==Page.Map&&depotSurvey){page=Page.Market;depotSurvey=false;return;}
            if(page==Page.Slots&&CancelFile())return;
            if(page==Page.Crew&&assigning>=0){assigning=-1;return;}
            if(page==Page.Guide&&(back==Page.Crew||back==Page.Options)){page=back;back=Page.Field;return;}
            if(page==Page.Report || page==Page.Title)return;
            if(page==Page.Field){Open(Page.Options);return;}
            page=title?Page.Title:Page.Field;
        }
        int Nearest
        {
            get {
                int n=-1;float d=6.8f;
                for(int i=0;i<valley.sites.Length;i++){
                    float near=Valley.Flat(pos,valley.sites[i]);
                    if(near<d){n=i;d=near;}
                }
                return n;
            }
        }
        bool OnSite => Nearest==game.Face && !game.Riding;
        bool Operating => !title && game.IsDigging && OnSite && game.AutoWork;
        void Update()
        {
            if(!Application.isBatchMode&&(detailWidth!=Screen.width||detailHeight!=Screen.height))
                ApplyOptics(detail);
            float dt=Min(.12f,Time.unscaledDeltaTime);
            if(AdvanceCapture(ref dt))return;
            seconds+=dt;
            toastAge=Max(0,toastAge-dt);
            flash=Max(0,flash-dt);scan=Max(0,scan-dt);
            if(!CaptureMode)Controls(dt);
            if(pit.Stale){Release();pit.Dispose();pit=new Pit(art,game,fast);RefreshMarkers();}
            if(title&&!AtDesk)
            {
                titleClock+=dt;
                clock+=dt;
                while(clock>=Step){
                    game.Phase=(game.Phase+Step/game.CycleTime)%1;
                    pit.PhysicsStep(Step,true);Physics.Simulate(Step);clock-=Step;
                }
                pit.Visuals(dt);
                Footprint();
                TitleCamera();
                valley.LightAndSky(pos,game,seconds,.174f);
                weather?.Advance(dt,valley,pit,game,null,0);
            }
            else if(page==Page.Field)
            {
                Travel(dt);
                if(!game.Tutorial)
                {
                    clock+=dt;
                    while(clock>=Step && !game.Awaiting)
                    {
                        Tick();clock-=Step;
                    }
                }
                if(game.Awaiting) Report();
                else Visuals(dt);
                if(!CaptureMode && Time.unscaledTime-lastSave>=22)Save();
            }
            else if(page==Page.Report) ReportScene(dt);
            else if(page==Page.Complete)ClosingCamera(dt);
            else if(page==Page.Market)inspection?.Step(dt);
            Soundscape(dt);
            EndCapture();
        }
        void Tick()
        {
            bool here=OnSite;bool struck=game.Boost;
            bool before=game.Ready,fromStock=game.TakingStock,waiting=game.RunStock;
            int day=game.Day,wins=game.DayWins;
            bool working=game.Service<=0 && (here&&game.AutoWork || game.Hands>0);
            float captured=pit.Ratio;
            if(here&&working&&game.AutoWork&&game.Tool>0&&!game.IsDigging&&game.Phase+Step/game.CycleTime>=1)
                captured=spadeLoad.Acceptance(game.Plant,game.Cycles);
            if(game.Advance(Step,here,captured,rams!=null||hand!=null))
            {
                flash=.56f;
                if(here&&game.AutoWork)
                {
                    if(!game.IsDigging)Effect("wash");
                    if(struck||game.NewFind)Effect("gold");
                    if(game.NewFind)Notify("Rich pocket!   Three boosted loads","mint");
                }
            }
            if(waiting&&!game.RunStock){Notify("Stockpile clear   /   Digging resumed","mint");Effect("bell",.45f);}
            else if(!fromStock&&game.TakingStock)Notify("Washing the stockpile");
            if(hand!=null)
            {
                int prior=hand.Stage;
                hand.Step(motion,Step);
                if(hand.Stage!=prior&&hand.Stage==1)Effect("tick");
                if(hand.Stage!=prior&&hand.Stage==2)Effect("bell",.32f);
            }
            else if(rams!=null){
                int prior=rams.Stage;
                if(working && !game.Awaiting)rams.Step(motion,bucketStick,Step);
                if(prior==4 && rams.Stage==5)
                {
                    Notify(Percent(rams.LastCatch)+" caught   /   "+Volume(game.WeekVolume)+" washed",rams.LastCatch>.65f?"mint":"gold");
                    if(rams.LastCatch<.025f)Effect("grit",.785f);
                }
            }
            else pit.PhysicsStep(Step,working&&!game.TakingStock);
            if(game.IsDigging) Physics.Simulate(Step);
            if(!before && game.Ready)Notify("Cut complete   /   Certified at the weigh-in","mint");
            if(day!=game.Day)
            {
                Save();
                Effect("bell");
                Notify("Day "+game.Day+"   /   "+Weather[ (int)game.Weather]+(wins<game.DayWins?"   /   Dispatch bonus earned":""));
            }
        }
        void Report()
        {
            Release();page=Page.Report;
            game.Riding=false; routing=false; speed=0;
            titleClock=0; display.Visible(true);
            pour??=new AssayPour(art,display,fast);
            pour.Begin(game.Gold,game.Week);
            Effect("weigh");Save();
            ReportScene(0);
        }
        void ReportScene(float dt)
        {
            titleClock+=dt;
            var p=valley.sites[game.Face]+Vector3.up*32;
            display.root.position=p;
            display.Play("jar",Clamp01(titleClock*.45f));
            pour.Pose(titleClock);
            ShowReading();
            var ray=new Vector3(.207f,1.56f,1.123f);
            eye.fieldOfView=Min(68,2*Atan(Tan(22*Deg2Rad)*Max(1,1.78f/eye.aspect))*Rad2Deg);
            var q=Quaternion.LookRotation(-ray,Vector3.up);
            float half=Tan(eye.fieldOfView*.5f*Deg2Rad)*ray.magnitude;
            var center=p+Vector3.up*.188f+q*new Vector3(.506f*half*eye.aspect,-.078f*half,0);
            eye.transform.SetPositionAndRotation(center+ray,q);
            valley.LightAndSky(pos,game,seconds,.15f);
        }
        void Settle()
        {
            if(!game.Awaiting)return;
            bool wasWon=game.Won;
            last=game.Settle();
            if(last==null)return;
            display.Visible(false);
            Effect("stamp");Effect("paid",.84f);
            page=!wasWon&&game.Won?Page.Complete:Page.Field;
            Notify("Week "+last.Week+" banked   +"+MoneyExact(last.Net),"mint");
            selected=game.Current;
            RefreshMarkers();Visuals(0,true);
            Save();
            if(page==Page.Complete)RollEnding();
        }
        void Purchase(Fleet id)
        {
            var offer=game.Next(id);
            if(!offer.HasValue)return;
            if(game.Buy(id)){
                Effect("buy");Notify(offer.Value.Name+(id==Fleet.Crew?" joined your crew":" acquired"),"mint");
                if(id==Fleet.Ride){vehicle?.Remove();vehicle=null;}
                if(id==Fleet.Permit) selected=game.Lease;
                Save();
            }else Notify(game.Marks<offer.Value.Unlock?"Certify "+offer.Value.Unlock+" cuts first":"Bank "+Cash(offer.Value.Price-game.Money)+" more");
        }

        float heading,steeringView;
        Vector2 motion;
        Vector3 cameraPoint;
        int cachedRide;
        bool markerVisible;
        string markerName;
        Vector3 marker;
        void SwitchRide()
        {
            if(game.Ride==0){Open(Page.Market);return;}
            if(!game.Riding){
                valley.WorkZone(pit);
                if(!valley.CallRide(ref pos,ref heading,game.Ride>=3)){
                    Notify("No room to park here   /   Move onto open ground");return;
                }
            }
            Release();game.CancelPass();speed=0;
            game.Riding=!game.Riding;cameraMode=0;routing=false;
            game.Tutorial=false;
            if(game.Riding){yaw=heading;pitch=16;Effect("engine");}
            else { Notify(touch?"On foot   /   Tap Drive to call your vehicle":"On foot   /   Call your vehicle with V"); pitch=17; }
            Save();
        }
        void Navigate(Vector3 to,string name,int site=-1,int seam=-1,int cache=-1,int plate=-1)
        {
            Release();game.CancelPass();page=Page.Field;game.Tutorial=false;
            targetSite=site;targetLine=seam;targetCache=cache;targetPlate=plate;
            destination=to; speed=0;
            markerName=name;marker=to;
            valley.WorkZone(pit);
            game.Riding=game.Ride>0 && Valley.Flat(pos,to)>16;
            if(game.Riding&&Valley.Bank(pos.x,pos.z)<2.17f&&!Access.OnDeck(pos.x,pos.z))
                game.Riding=valley.CallRide(ref pos,ref heading,game.Ride>=3);
            directions=Access.Plan(valley,pos,to,game.Riding);
            var forward=directions.Look(1.73f);
            heading=yaw=Atan2(forward.x-pos.x,forward.y-pos.z)*Rad2Deg;pitch=14;
            cameraMode=0;steeringView=0;
            routing=markerVisible=true;Save();
        }
        void Arrive()
        {
            routing=markerVisible=false;speed=0;
            if(targetPlate>=0)RecoverPlate(targetPlate);
            else if(targetCache>=0)TakeCache(targetCache);
            else if(targetLine>=0)TakeSample(targetSite,targetLine);
            else if(targetSite>=0 && targetSite<=game.Lease)
            {
                game.Riding=false;
                game.SetFace(targetSite);
                Notify("Arrived at "+Sites[targetSite].Name+"   /   Ready to work","mint");
            }
            else if(targetSite>=0)
                Notify("Survey the flags or buy the permit at camp");
            Save();
        }
        void TakeCache(int id)
        {
            if(!game.Discover(id))return;
            Effect("gold");scan=1.8f;
            game.Riding=false;
            Notify("Field cache "+game.Finds+"/24   /   Eight bonus loads","mint");RefreshMarkers();Save();
        }
        void TakeSample(int site,int seam)
        {
            if(!game.Sample(site,(Line)seam))return;
            Effect("gold");scan=1.8f;
            game.Riding=false;
            Notify(Lines[seam]+"   /   "+N(game.GradeAt(site,(Line)seam),"0.00")+" g/m³   /   Map for core log","mint");
            RefreshMarkers();Save();
        }
        int NearbyCore(out int site)
        {
            for(int i=0;i<valley.sites.Length;i++){
                if(Valley.Flat(pos,valley.sites[i])>40)continue;
                for(int k=0;k<3;k++) if(!game.Sampled(i,(Line)k) && Valley.Flat(pos,valley.cores[i,k])<3.8f)
                    {site=i;return k;}
            }
            site=-1;return -1;
        }
        int NearbyCache()
        {
            for(int i=0;i<valley.caches.Length;i++)
                if((game.CacheBits & (1<<i))==0 && Valley.Flat(pos,valley.caches[i])<4.4f)return i;
            return -1;
        }
        void Act()
        {
            if(page!=Page.Field)return;
            if(routing){routing=markerVisible=false;speed=0;return;}
            if(hand!=null){HandAction();return;}
            int cache=NearbyCache(), core=NearbyCore(out int sampleSite);
            if(cache>=0){TakeCache(cache);return;}
            if(core>=0){TakeSample(sampleSite,core);return;}
            int post=NearbyPlate();
            if(post>=0){RecoverPlate(post);return;}
            if(game.Riding){SwitchRide();return;}
            int here=Nearest;
            if(here<0){Navigate(valley.sites[game.Face],Sites[game.Face].Name,game.Face);return;}
            if(here>game.Lease){Open(Page.Map);selected=here;return;}
            if(here!=game.Face)game.SetFace(here);
            if(game.Service>0)return;
            if(game.TakingStock){ToggleStock();return;}
            if(rams!=null){rams.Assist();return;}
            if(!game.AutoWork)
            {
                game.Tutorial=false;game.AutoWork=true;scan=0;speed=0;
                if(game.IsDigging){yaw=218;pitch=21;boomZoom=1.08f;}
                else HandView();
                Effect("start");Save();
                return;
            }
            if(game.Boost||game.Miss||game.Phase<.05)return;
            if(game.Strike()){Effect("tick");flash=.38f;}
            else Effect("miss");
        }
        void HandView()
        {
            if(game.Tool==0){
                // Keep the rolled lip of a dry-site tub above the timing band,
                // and leave room for the miner to straighten up on the rinse.
                heading=-61; yaw=170; pitch=23;
                distance=2.819f;
            }
            else {heading=pit.HandHeading; yaw=heading+224;pitch=19;distance=3.386f;}
        }
        void StopWork()
        {
            Release();game.RunStock=game.AutoWork=false; cameraMode=0; pitch=18; distance=6;
            if(game.IsDigging)Notify("On foot   /   Approach the claim to resume");
        }
        void Travel(float dt)
        {
            moved=false;
            if(hand!=null){speed=0;return;}
            bool moving=motion.sqrMagnitude>.04f;
            if(moving&&routing){routing=markerVisible=false;speed=0;}
            if(Operating)
            {
                if(rams!=null){speed=0;return;}
                float aim=motion.x;
                pit.Aim=Clamp(pit.Aim+aim*dt*18,-31,31);
                if(motion.y<-.79f)StopWork();
                else {speed=0;return;}
            }
            if(moving)
            {
                if(game.AutoWork)StopWork();
                game.Tutorial=false;
                scan=0;
            }
            valley.WorkZone(pit);
            Vector3 before=pos;
            float pace=(float)game.TravelSpeed;
            float wet=Access.OnDeck(pos.x,pos.z)?1:Valley.Bank(pos.x,pos.z);
            float incline=Valley.Normal(pos.x,pos.z).y;
            pace*=Lerp(.55f,1,Clamp01(incline*1.3f-.27f))*(wet<-.3f?.56f:1);
            if(routing)
            {
                float d=directions.Remaining;
                if(d<1.67f){Arrive();return;}
                if(game.Riding&&(targetLine>=0||targetPlate>=0)&&d<36){game.Riding=false;speed=Min(speed,3.1f);}
                var next=directions.Look(Clamp(speed*.221f,1.19f,5.41f));
                float toward=Atan2(next.x-pos.x,next.y-pos.z)*Rad2Deg;
                steer=MoveTowards(steer,Clamp(DeltaAngle(heading,toward)/45,-1,1),dt*3.3f);
                heading=MoveTowardsAngle(heading,toward,dt*195);
                yaw=LerpAngle(yaw,toward+steeringView,1-Exp(-dt*3));
                speed=MoveTowards(speed,Min(pace,directions.Speed),dt*(game.Riding?11:8));
                var nextPos=directions.Move(speed*dt);
                pos.x=nextPos.x;pos.z=nextPos.y;
            }
            else if(game.Riding)
            {
                speed=MoveTowards(speed,pace*(motion.y>=0?motion.y:motion.y*.48f),dt*(moving?10.25f:15));
                float wheelbase=game.Ride<3?1.3f:3.66f;
                float cap=Min(1,Atan(wheelbase*(game.Ride<3?9.2f:11.4f)/Max(speed*speed,1))*(Rad2Deg/27.5f));
                steer=MoveTowards(steer,Clamp(motion.x,-cap,cap),dt*4.55f);
                heading+=dt*Rad2Deg*speed*Tan(steer*27.5f*Deg2Rad)/wheelbase;
                pos+=Quaternion.Euler(0,heading,0)*Vector3.forward*(speed*dt);
                if(moving && steeringView<=0) yaw=LerpAngle(yaw,heading,1-Exp(-dt*3.7f));
                steeringView=Max(0,steeringView-dt);
            }
            else
            {
                var direction=Quaternion.Euler(0,yaw,0)*new Vector3(motion.x,0,motion.y);
                speed=MoveTowards(speed,moving?pace*Min(1,motion.magnitude):0,dt*18);
                if(moving)heading=MoveTowardsAngle(heading,Atan2(direction.x,direction.z)*Rad2Deg,dt*595);
                if(speed>.06f)pos+=(moving?direction.normalized:Quaternion.Euler(0,heading,0)*Vector3.forward)*dt*speed;
            }
            pos=valley.Move(before,pos,!game.Riding?.29f:game.Ride<3?.59f:1.02f,routing);
            pos.y=Max(pos.y,game.Riding?-.225f:-.39f);
            float walked=Valley.Flat(before,pos);
            if(!routing && game.Riding&&dt>.001f&&walked<Abs(speed)*dt*.85f)
                speed=Sign(speed)*Min(Abs(speed),walked/dt);
            if(!game.Riding){
                float rate=dt>.0001f?walked/dt:0;
                jog=MoveTowards(jog,SmoothStep(0,1,InverseLerp(1.65f,2.93f,rate)),dt*8.32f);
                gait=Repeat(gait+walked/Lerp(1.476f,2.38f,jog),1);
            }
            roll=Repeat(roll+Sign(speed)*walked/(2*PI*(game.Ride<3?.329f:game.Ride==5?.469f:.432f)),1);
            moved=walked>.001f;
            valley.Stream(pos);
            if(!routing && game.Lease==game.Current && game.Face!=game.Current)
            {
                marker=valley.sites[game.Current];markerName=Sites[game.Current].Name;
                markerVisible=true;
            }
        }
        void Visuals(float dt,bool snap=false)
        {
            bool quad=game.Ride<3;
            if(vehicle!=null && (!game.Riding || cachedRide!=game.Ride)){vehicle.Remove();vehicle=null;}
            if(game.Riding && vehicle==null){vehicle=art.Create(Rides[game.Ride].Model);cachedRide=game.Ride;chassis=new Chassis(art,vehicle,quad,valley);}
            if(vehicle!=null)
            {
                vehicle.Play("wheel",roll);
                chassis.Sit(pos,heading,speed,steer,dt,snap);
                tracks?.Wheel(chassis,quad,speed);
            }
            miner.Visible(!Operating);
            bool panning=!game.Riding&&OnSite&&!game.IsDigging&&(game.AutoWork||game.Tutorial);
            bool dipping=panning&&game.Tool==0;
            bool shovel=panning&&!dipping;
            if(shovel){pos=pit.Stand;heading=pit.HandHeading;}
            bool tub=pos.y>-.062f;
            miner.Prop("Pan",dipping);
            miner.Prop("Spade",shovel);
            miner.Prop("Ash",game.Tool==1);miner.Prop("Electric",game.Tool==2);
            if(game.Riding)
            {
                var b=vehicle.root;
                miner.root.SetPositionAndRotation(quad?b.TransformPoint(0,.874f,-.206f):b.TransformPoint(-.455f,.106f,.305f),b.rotation);
                miner.Play(quad?"ride":"drive",.5f+.5f*steer);
            }
            else
            {
                var foot=pos;
                if(dipping&&!tub)foot.y=-.206f;
                else if(!panning&&!Operating)foot.y=Max(-.39f,valley.GroundUnder(foot));
                miner.root.SetPositionAndRotation(foot,Quaternion.Euler(0,heading,0));
                if(hand!=null)miner.HoldPan(hand.Grip);
                else if(panning)miner.Play(dipping?"pan":game.Plant==2||game.Plant==3?"feedBank":"shovel",
                    game.Tutorial?.037f:(float)game.Phase);
                else if(scan>0)miner.Play("scan",1-scan/1.8f);
                else if(moved)miner.Stride(gait,jog);
                else miner.Play("rest",Repeat(seconds/2.8f,1));
                tracks?.Step(miner,gait,moved&&!Operating&&!panning&&scan<=0);
            }
            if(hand!=null)panCharge.ShowHand(tub,hand.Seconds,hand.Stage>=2);
            else panCharge.Update(dipping,tub,game.Tutorial?.037f:(float)game.Phase,game.Cycles,game.Boost);
            spadeLoad.Update(shovel,game.Plant,(float)game.Phase,game.Cycles);
            pit.Visuals(dt);
            PositionCamera(dt,snap);
            Footprint();
            weather?.Advance(dt,valley,pit,game,game.Riding?chassis:null,speed);
            valley.LightAndSky(pos,game,seconds,game.Tutorial?.17f:-1);
        }
        void Footprint()
        {
            valley.Connect(pit,vehicle);
            Shader.SetGlobalVector("_Boots",Operating?new Vector4(pos.x,pos.z,0,0):new Vector4(pos.x,pos.z,game.Riding?.78f:2.52f,game.Riding?.69f:2.52f));
            Shader.SetGlobalVector("_Frame",new Vector4(Sin(heading*Deg2Rad),Cos(heading*Deg2Rad),pos.y,game.Riding?game.Ride<3?1.32f:2.97f:.48f));
            var pan=miner["Pan"].position;
            float wave=!title&&!game.Riding&&game.AutoWork&&game.Tool==0?Clamp01(1-Abs(pan.y)*4.21f):0;
            float stir=(float)game.Phase;
            if(hand!=null){
                pan=miner["Pan"].TransformPoint(0,0,.228f);
                wave=pos.y>-.062f ? 0 : (.212f+.67f*Max(0,hand.Grip.y))*(1-hand.Washed*.67f);
                stir=hand.Seconds*.294f;
            }
            Shader.SetGlobalVector("_SamplePan",new Vector4(pan.x,pan.z,wave,stir));
            Shader.SetGlobalFloat("_HubShade",vehicle==null?0:game.Ride>=3?1:.69f);
            Vector4 Boot(string part){
                if(game.Riding||Operating)return Vector4.zero;
                Vector3 p=miner[part].TransformPoint(0,-.111f,.066f);
                return new Vector4(p.x,p.y,p.z,1);
            }
            Shader.SetGlobalVector("_HeelL",Boot("FootL"));
            Shader.SetGlobalVector("_HeelR",Boot("FootR"));
            pit.shade?.Bind();
            if(pit.haul==null)Shader.SetGlobalVector("_Runout",Vector4.zero);
            else pit.haul.HaulTracks(game.Cycles);
        }
        void CycleView()
        {
            cameraMode=(cameraMode+1)%3;
            if(Operating)
            {
                yaw=cameraMode==1?91:cameraMode==2?141:226;
                pitch=cameraMode==1?25:cameraMode==2?10:22;
            }
            else
            {
                pitch=cameraMode==1?48:cameraMode==2?12:17;
                distance=cameraMode==1?12:cameraMode==2?3.68f:5.74f;
                if(game.Riding)yaw=heading;
                else if(cameraMode==0&&OnSite&&!game.IsDigging&&(game.AutoWork||game.Tutorial))HandView();
            }
        }
        bool WalkingLens=>cameraMode==2&&!game.Riding&&!Operating&&hand==null&&
            !(OnSite&&!game.IsDigging&&(game.AutoWork||game.Tutorial));
        void PositionCamera(float dt,bool snap=false)
        {
            miner.FirstPerson(hand!=null||game.Riding&&cameraMode==2||WalkingLens,hand!=null);
            if(hand!=null){
                var shoulder=miner.root;
                eye.transform.position=shoulder.TransformPoint(0,1.023f,.45f);
                eye.transform.LookAt(shoulder.TransformPoint(0,.307f,.562f));
                eye.fieldOfView=58;
                return;
            }
            pit.driver?.FirstPerson(Operating&&cameraMode==2);
            if(WalkingLens){
                // An eye-level view for reading the weather mast and looking up
                // the face. Keep the horizon stable across the work boot stride.
                var root=miner.root;
                var rotation=Quaternion.Euler(pitch,yaw,0);
                var neck=miner["Head"].position.y-root.position.y;
                float height=1.652f+Clamp(neck-1.526f,-.13f,.12f)*.192f;
                eye.transform.SetPositionAndRotation(root.position+Vector3.up*height+
                    rotation*new Vector3(0,0,.105f),rotation);
                eye.fieldOfView=Clamp(66f+(distance-3.68f)*4.32f,48f,77f);
                return;
            }
            Vector3 target=miner.root.position+Vector3.up*1.118f;
            float zoom=distance;
            if(game.Riding){target=(vehicle!=null?vehicle.root.position:pos)+Vector3.up*(game.Ride>=3?1.65f:1.17f);zoom+=game.Ride>=3?4.95f:2.05f;}
            if(game.Riding&&cameraMode==2&&vehicle!=null)
            {
                var b=vehicle.root;
                bool quad=game.Ride<3;
                eye.transform.position=quad?b.TransformPoint(0,1.631f,.184f):b.TransformPoint(-.455f,1.642f,.125f);
                eye.transform.rotation=b.rotation*Quaternion.Euler(quad?14:11,steer*(quad?10:7),0);
                eye.fieldOfView=quad?71:76;
                return;
            }
            if(Operating)
            {
                target=pit.center;
                zoom=(cameraMode==0?16:cameraMode==1?13:7)*Max(.6f,boomZoom);
                if(cameraMode==2)
                {
                    var t=pit.rig["Station"];
                    var bucket=pit.rig["Bucket"];
                    var at=t.TransformPoint(0,1.341f,-.103f);
                    eye.transform.position=at;
                    eye.transform.LookAt(bucket.position+Vector3.down*.29f);
                    eye.fieldOfView=68;
                    return;
                }
            }
            bool handWash=OnSite&&(game.AutoWork||game.Tutorial)&&game.Tool==0;
            if(handWash){
                target=miner.root.TransformPoint(0,.388f,.426f);
                if(cameraMode==0)zoom*=1+.103f*Clamp01((708-H)/80);
            }
            if(OnSite&&game.AutoWork&&game.Tool>0&&!game.IsDigging)
            {
                target=miner.root.TransformPoint(-.344f,.825f,.528f);
                if(cameraMode==2)
                {
                    var blade=miner["Spade"].TransformPoint(0,-.62f,.904f);
                    eye.transform.position=miner.root.TransformPoint(.497f,1.795f,.668f);
                    eye.transform.LookAt(Vector3.Lerp(target,blade,.708f));
                    eye.fieldOfView=53;
                    return;
                }
            }
            if(cameraMode==2&&handWash)
            {
                Vector3 dish=miner["Pan"].position;
                eye.transform.position=dish+miner.root.TransformDirection(.133f,.732f,.364f);
                eye.transform.LookAt(dish+miner.root.TransformDirection(.015f,-.052f,.039f));
                eye.fieldOfView=52;
                return;
            }
            if(eye.aspect<1.43f)zoom*=Clamp(1.43f/eye.aspect,1,1.43f);
            float blend=snap?1:1-Exp(-dt*7.5f);
            cameraPoint=Vector3.Lerp(cameraPoint,target,blend);
            var to=cameraPoint+Quaternion.Euler(pitch,yaw,0)*Vector3.back*zoom;
            to.y=Max(to.y,valley.GroundUnder(to)+.46f);
            var desired=snap?to:Vector3.Lerp(eye.transform.position,to,1-Exp(-dt*12));
            var arm=desired-cameraPoint;
            float reach=arm.magnitude;
            if(reach>.75f){
                Vector3 look=arm/reach;
                float limited=valley.BoomRoom(cameraPoint,look,reach,Operating);
                // Give a truck room for its tailgate by lifting the boom
                // above low fences if pulling straight in would enter the bed.
                float clearance=game.Riding?(game.Ride<3?2.08f:4.01f):1.066f;
                if(limited<clearance&&limited<reach-.02f){
                    var high=Vector3.Slerp(look,Vector3.up,.66f);
                    float highRoom=valley.BoomRoom(cameraPoint,high,Min(reach,clearance*1.42f),Operating);
                    if(highRoom>limited+.1f){look=high;limited=highRoom;}
                }
                desired=cameraPoint+look*Max(.349f,limited);
                if(!game.Riding&&!Operating&&limited<.799f)miner.FirstPerson(true);
            }
            desired.y=Max(desired.y,valley.GroundUnder(desired)+.32f);
            eye.transform.position=desired;
            eye.transform.LookAt(cameraPoint);
            eye.fieldOfView=48;
        }
        void TitleCamera()
        {
            opening.Pose(Repeat(titleClock*24,opening.frames),out var at,out var look,out float lens);
            eye.transform.position=pit.root.TransformPoint(at);
            eye.transform.LookAt(pit.root.TransformPoint(look));
            eye.fieldOfView=lens*Clamp(1.69f/Max(.65f,eye.aspect),1,1.33f);
        }
    }
}
