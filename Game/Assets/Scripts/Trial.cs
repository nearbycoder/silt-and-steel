#if SILT_QA
using System;
using System.IO;
using UnityEngine;
using static Silt.Basin;
using static UnityEngine.Mathf;
namespace Silt
{
    public partial class ClaimGame
    {
        // Standalone real-clock or accelerated regression. This code is absent from shipped builds.
        System.Diagnostics.Stopwatch testTimer;
        double simulated;
        int lastHour,passes;
        bool realClock;
        string logFile;
        static void Expect(bool result,string name)
        {
            if(!result)throw new InvalidOperationException("Trial failed: "+name);
        }
        void StartTrial()
        {
            Directory.CreateDirectory(output);
            logFile=Path.Combine(output,"trial.csv");
            tour=Flag("-clock")=="tour"||Flag("-clock")=="realtour";
            realClock=Flag("-clock")=="real"||Flag("-clock")=="realtour";
            File.WriteAllText(logFile,"week,seconds,realSeconds,certificates,tool,plant,crew,ride,passes,washed,gold,net,balance\n");
            Application.targetFrameRate=realClock?5:300;
            try{
                // A test player can evaluate a new Baku take without rebuilding all resources.
                string file=Flag("-curves");
                if(!string.IsNullOrEmpty(file))
                    foreach(var replacement in JsonUtility.FromJson<MotionLibrary>(File.ReadAllText(file)).clips)
                        art.clips[replacement.name]=replacement;
                if(Flag("-clock")=="tune"){
                    ValveTest(true);enabled=false;Application.Quit(0);return;
                }
                if(Flag("-clock")=="heaps"){Heaps();enabled=false;Application.Quit(0);return;}
                if(Flag("-clock")=="ground"){SurveyGround();enabled=false;Application.Quit(0);return;}
                if(Flag("-clock")=="roads"){RoadTest();enabled=false;Application.Quit(0);return;}
                if(Flag("-clock")=="yard"){YardTest();enabled=false;Application.Quit(0);return;}
                if(Flag("-clock")=="slew"){SlewTest();enabled=false;Application.Quit(0);return;}
                if(Flag("-clock")=="pans"){WashTest();enabled=false;Application.Quit(0);return;}
                RecordTest();
                WashTest();
                if(Flag("-clock")=="hands"){enabled=false;Application.Quit(0);return;}
                ValveTest();
                RebuildTest();
                if(Flag("-clock")=="valves"||Flag("-clock")=="detail"||Flag("-clock")=="bucket"){
                    Debug.Log("[Trial] PASS direct and assisted controls.");
                    enabled=false;Application.Quit(0);return;
                }
                EnterField(0,true);Act();
                Expect(game.AutoWork && !game.Tutorial,"pan failed to start");
                if(tour)Mode();
                testTimer=System.Diagnostics.Stopwatch.StartNew();
            }
            catch(Exception ex){Debug.LogException(ex);Application.Quit(3);}
        }
        void RecordTest()
        {
            // The QA keys never address a player's three careers or their active slot.
            const int test=9604;
            string key="gannet.v3."+test+".";
            try{
                LocalCamp.Delete(test);
                var a=new Operation{AutoWork=true};
                for(int n=0;n<67;n++)a.Advance(.05,true);
                Expect(LocalCamp.Write(test,a),"save first unweighed load");
                var text=LocalCamp.Portable(a);
                Expect(LocalCamp.Decode(text+"\n",out var b)&&b.Cycles==a.Cycles&&b.Week==1&&b.Day==1,"restore portable");
                Expect(!LocalCamp.Decode(text.Substring(0,text.Length-3),out _),"truncated backup");
                Expect(!LocalCamp.Decode("SILT-3-00000000-"+text.Substring(16),out _),"bad check");
                Expect(!LocalCamp.Decode("not a career",out _),"non-game file");
                b.Upgrades[0]=Mods[0].Max+1;
                Expect(!LocalCamp.Decode(LocalCamp.Portable(b),out _),"invalid level");
                while(!a.Awaiting)a.Advance(.25,true);
                Expect(LocalCamp.Write(test,a),"save week");
                Expect(LocalCamp.Load(test)?.Awaiting==true,"recover weigh-in");
                var t=a.Settle();
                Expect(LocalCamp.Decode(LocalCamp.Portable(a),out var paid)&&paid.Money==t.Net&&paid.Settle()==null,"banked journal");
                Expect(paid.Register[0]?.Week==1&&paid.Register[0].HasOutfit,"register round trip");
                paid.Register=null;
                Expect(LocalCamp.Decode(LocalCamp.Portable(paid),out var older)&&older.Register[0]?.Week==1&&
                    !older.Register[0].HasOutfit,"historical receipt recovery");
                PlayerPrefs.SetString(key+"0","{}");
                var recovered=LocalCamp.Load(test);
                Expect(recovered!=null&&recovered.Cycles==1&&!recovered.Awaiting,"previous generation");
                Debug.Log("[Trial] PASS career backup, locked totals and damaged-copy recovery.");
            }finally{
                LocalCamp.Delete(test);
            }
        }
        void HandTest()
        {
            for(int cycle=0;cycle<4;cycle++)
            {
                panCharge.Update(true,false,.14f,cycle,false);
                int early=panCharge.Washed;
                panCharge.Update(true,false,.495f,cycle,false);
                int middle=panCharge.Washed;
                panCharge.Update(true,false,.78f,cycle,false);
                int late=panCharge.Washed,total=panCharge.Total;
                Debug.Log($"[Trial] Pan cycle {cycle} gravel out {early}, {middle}, {late} of {total}, gold retained {panCharge.Retained:P1}");
                Expect(panCharge.Retained>.9f,"automatic pan lost heavy fraction");
                Expect(early<total*.03f&&late>total*.80f&&middle>early&&middle<late,"pan tilt");
            }
            panCharge.Update(false,false,0,0,false);
            for(int type=0;type<=2;type++)
            {
                for(int cycle=0;cycle<5;cycle++)
                {
                    spadeLoad.Update(true,type,.512f,cycle);
                    int spills=spadeLoad.Released;
                    spadeLoad.Update(true,type,.946f,cycle);
                    int outflow=spadeLoad.Released,kept=spadeLoad.Delivered;
                    Debug.Log($"[Trial] Scoop {type} cycle {cycle} early {spills}, out {outflow}, caught {kept} of {spadeLoad.Total}");
                    float mass=spadeLoad.Acceptance(type,cycle);
                    Expect(spills<=spadeLoad.Total*.06f&&outflow>=spadeLoad.Total*.92f,"shovel release");
                    Expect(mass>(type==0?.69f:.904f)&&mass<=1,"shovel delivery");
                    spadeLoad.Update(true,type,.323f,cycle);
                    Expect(Abs(spadeLoad.Acceptance(type,cycle)-mass)<.0001f,"repeat scoop");
                }
            }
            spadeLoad.Update(false,0,0,0);
        }
        void ValveTest(bool tune=false)
        {
            for(int tool=3;tool<Diggers.Length;tool++)
            {
                if(Flag("-clock")!="bucket" && tool!=3&&tool!=5&&tool!=7&&tool!=12)continue;
                pit.Dispose();
                game=new Operation{Tool=tool,Plant=tool,AutoWork=true};
                pit=new Pit(art,game,fast);
                var direct=new Hydraulics(pit,game);
                Physics.SyncTransforms();
                for(int i=0;i<1800&&direct.Stage!=5;i++)
                {
                    if(!direct.Guiding)direct.Assist();
                    direct.Step(Vector2.zero,Vector2.zero,Step);
                    Physics.Simulate(Step);
                    if((tune||Flag("-clock")=="detail"&&tool==5)&&i%15==0)Debug.Log($"[Motion] {i} stage={direct.Stage} curl={direct.Curl:F1} {pit.gravel.Readout()}");
                }
                Debug.Log($"[Trial] Direct {tool} stage {direct.Stage} caught {pit.gravel.Caught} of {pit.gravel.Count} ({direct.LastCatch:P1})");
                if(!tune)Expect(direct.Stage==5&&game.Cycles==1&&direct.LastCatch>.70,"direct control delivery "+tool);
                for(int i=0;i<150 && direct.Stage!=0;i++){
                    if(!direct.Guiding)direct.Assist();direct.Step(Vector2.zero,Vector2.zero,Step);Physics.Simulate(Step);
                }
                if(!tune)Expect(direct.Stage==0,"direct return "+tool);
                for(int test=0;test<2;test++)
                {
                    pit.Aim=test==0?0:31;
                    pit.gravel.ResetControls();
                    for(int i=0;i<game.CycleTime*60;i++)
                    {
                        game.Phase=i/(game.CycleTime*60);
                        pit.PhysicsStep(Step,true);
                        Physics.Simulate(Step);
                        if((tune||Flag("-clock")=="detail"&&tool==5)&&test==0&&i%8==0)Debug.Log($"[Sieve] {tool} {game.Phase:F3} {pit.gravel.Readout()}");
                    }
                    Debug.Log($"[Trial] {tool} aim {pit.Aim} delivered {pit.Ratio:P1}, stone {pit.gravel.Coarse:P1}, fine {pit.gravel.Sand:P1}, {pit.gravel.Payload:0} kg");
                    if(!tune)Expect(test==0?pit.Ratio>.70:pit.Ratio<.38,"assisted alignment "+tool);
                }
            }
        }
        void RebuildTest()
        {
            foreach(int machine in new[]{5,7}){
                pit.Dispose();
                game=new Operation{Tool=machine,Plant=machine,AutoWork=true,Phase=.421,TimeOfDay=9.6,Condition=.88};
                pit=new Pit(art,game,fast);
                Expect(game.Phase==.421&&game.TimeOfDay==9.6&&game.Condition==.88&&game.Cycles==0&&game.Money==0,
                    "restoring the bucket advanced the shift");
                Expect(pit.gravel.Count>0&&pit.gravel.CurrentInBucket>0,"empty bucket after resuming "+machine);
                while(game.Phase<.989){
                    game.Phase+=Step/game.CycleTime;
                    pit.PhysicsStep(Step,true);
                    Physics.Simulate(Step);
                }
                Expect(pit.Ratio>.65,"resumed bucket delivery "+machine);
            }
            Debug.Log("[Trial] PASS restored loads without advancing the shift.");
            var waste=pit.haul;
            Expect(waste.VerifyHoist(),"haul driver or tipping cylinder alignment");
            waste.Advance(19f);
            Debug.Log($"[Trial] Hauler departing {waste.Held} / {waste.Pieces} aboard");
            waste.Advance(4.85f);
            Debug.Log($"[Trial] Hauler at dump {waste.Held} / {waste.Pieces} aboard");
            Expect(waste.Held>=waste.Pieces*.91,"excessive loss during transit");
            waste.Advance(9);
            Debug.Log($"[Trial] Hauler returned {waste.Settled} / {waste.Pieces} settled, {waste.Held} aboard");
            Debug.Log($"[Haul] {waste.FirstContacts} landed, {waste.Rebounds} rebounds and {waste.Rolls} rolling. Outer apron {waste.Deepest:F3} m.");
            Expect(waste.FirstContacts>=waste.Pieces*.96&&waste.Rebounds>0&&waste.Rolls>0,"spoil impact response");
            Expect(waste.Settled>=waste.Pieces*.96&&waste.Held<=waste.Pieces*.04,"load hung up in truck");
        }
        void TrialFrame()
        {
            try{
                double due=realClock?testTimer.Elapsed.TotalSeconds:simulated+12;
                int budget=1000;
                while(simulated+Step<=due && budget-->0)
                {
                    double bank=game.Money;
                    if(!tour){
                        if(routing)Travel(Step);
                        else if(!game.AutoWork)Act();
                    }
                    if(pit.Stale){pit.Dispose();pit=new Pit(art,game,fast);}
                    if(tour)TourStep();
                    else if(game.Week%4==0 && game.Phase>=game.BalancePoint-.025 && !game.Boost&&game.AutoWork)game.Strike();
                    Tick();
                    if(!game.Awaiting)Expect(bank==game.Money,"premature pay");
                    simulated+=Step;
                    if(game.Awaiting)
                    {
                        if(tour)TourCheck();
                        Expect(game.Day==7,"short week");
                        string save=JsonUtility.ToJson(game);
                        var loaded=JsonUtility.FromJson<Operation>(save);
                        Expect(Safety.Valid(loaded)&&loaded.Awaiting,"sealed save state");
                        // JSON decimal conversion may differ by a machine epsilon. The payable amount must be exact.
                        Expect(Math.Abs(loaded.Gold-game.Gold)<1e-11*Math.Max(1,game.Gold),$"sealed mass {loaded.Gold:R} vs {game.Gold:R}");
                        var copy=loaded.Settle();
                        Expect(loaded.Settle()==null,"double sale");
                        passes+=game.Cycles;
                        var t=game.Settle();
                        Expect(copy.Net==t.Net && game.Money==loaded.Money,"settlement drift");
                        if(t.Certified)Expect(loaded.Register[t.Marks].Week==t.Week&&game.Register[t.Marks].Net==t.Net,"cut record");
                        if(game.Won) {
                            var backup=LocalCamp.Portable(game);
                            Expect(LocalCamp.Decode(backup,out var complete)&&complete.Won,"portable ending");
                            for(int i=0;i<game.Marks;i++)Expect(complete.Register[i]?.Week==game.Register[i].Week,"missing certificate "+i);
                            Debug.Log("[Trial] All certificates in "+backup.Length+" character export.");
                        }
                        var line=FormattableString.Invariant($"{t.Week},{simulated:F2},{testTimer.Elapsed.TotalSeconds:F2},{game.Marks},{game.Tool},{game.Plant},{game.Hands},{game.Ride},{passes},{t.Volume:F3},{t.Grams:F3},{t.Net:F2},{game.Money:F2}");
                        File.AppendAllText(logFile,line+"\n");
                        Debug.Log("[Trial] "+line);
                        if(game.Won)
                        {
                            if(tour)TourEnd();
                            Expect(game.Marks==64 && game.Hours>=12 && game.Hours<22,"duration or marks");
                            Debug.Log($"[Trial] PASS {game.Hours:F3} game hours, {testTimer.Elapsed.TotalHours:F3} real hours, {passes} passes.");
                            Application.Quit(0);enabled=false;return;
                        }
                        Expect(game.Week<131,"stalled");
                        Equip();
                        File.WriteAllText(Path.Combine(output,"latest.json"),JsonUtility.ToJson(game));
                    }
                }
                if(realClock && FloorToInt((float)simulated/300)>lastHour){
                    lastHour++;Debug.Log("[Trial] "+Math.Round(simulated)+" s, day "+game.Day+", week "+game.Week);
                }
            }catch(Exception ex){Debug.LogException(ex);enabled=false;Application.Quit(4);}
        }
        void Equip()
        {
            game.Buy(Fleet.Permit);
            if(game.Ride==0)game.Buy(Fleet.Ride);
            for(int i=0;i<4;i++)
            {
                var f=game.CutRate<game.Flow?Fleet.Dig:Fleet.Plant;
                if(!game.Buy(f))game.Buy(f==Fleet.Dig?Fleet.Plant:Fleet.Dig);
            }
            game.Buy(Fleet.Crew);
            if(game.Money>(game.Next(Fleet.Ride)?.Price??int.MaxValue)*1.32)game.Buy(Fleet.Ride);
            for(int count=0;count<6;count++){
                int cheapest=-1;
                for(int i=0;i<Mods.Length;i++)
                    if(game.Marks>=Mods[i].Open&&game.Upgrades[i]<Mods[i].Max && game.Fee(i)<game.Money*.60 &&
                       (cheapest<0||game.Fee(i)<game.Fee(cheapest)))cheapest=i;
                if(cheapest<0)break;
                game.Improve(cheapest);
            }
            if(tour)return;
            if(game.Face!=game.Lease)Navigate(valley.sites[game.Lease],Sites[game.Lease].Name,game.Lease);
            else Act();
        }
    }
}
#endif
