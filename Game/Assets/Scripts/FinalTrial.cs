#if SILT_QA
using System;
using System.IO;
using UnityEngine;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        string sealedWeek,afterFilm,archiveFile;
        int stillHold,replayFrame;
        void PrepareLastShift()
        {
            EnterField(1,true);
            pit.Dispose();
            game=JsonUtility.FromJson<Operation>(File.ReadAllText(Flag("-ending")));
            Expect(game.Marks==63&&game.Lease==15,"penultimate save");
            game.RestoreRegister();
            game.Riding=false;game.AutoWork=true;game.Face=15;game.Tutorial=false;
            if(int.TryParse(Flag("-hires"),out int count))game.Hands=count;
            pos=valley.sites[game.Face];
            game.X=pos.x;game.Z=pos.z;
            valley.Stream(pos,true);
            pit=new Pit(art,game,fast);
            RefreshMarkers();
            while(!game.Awaiting){
                if(!game.Boost&&game.Phase>game.BalancePoint-.029)game.Strike();
                game.Advance(Step,true,.96);
            }
            Expect(game.Ready&&game.Awaiting,"eligible for final weigh-in");
            Report();
            sealedWeek=JsonUtility.ToJson(game);
            archiveFile=Path.Combine(output,"register.json");
            File.WriteAllText(Path.Combine(output,"before.json"),sealedWeek);
        }
        void CaptureMoment()
        {
            string name="s"+(shot++).ToString("00")+".png";
            ScreenCapture.CaptureScreenshot(Path.Combine(output,name));
        }
        void ReplayLoad()
        {
            ClosePanel();
            game.AutoWork=true;
            Mode();
            Expect(rams!=null,"live on-site valves");
            void Drive(int until){
                for(int i=0;i<1900&&rams.Stage<until;i++){
                    if(!rams.Guiding)rams.Assist();
                    rams.Step(Vector2.zero,Vector2.zero,Step);Physics.Simulate(Step);
                }
                Expect(rams.Stage==until,"replay assist "+until);
            }
            Drive(2);
            var at=pos;
            var control=rams;
            string money=JsonUtility.ToJson(game);
            int load=pit.gravel.CurrentInBucket;
            Expect(load>0,"direct load before roll");
            RollEnding();
            for(int i=0;i<122;i++)ClosingCamera(.104f);
            ClosePanel();ClosePanel();
            Expect(at==pos&&rams==control&&!Rolling&&page==Page.Field&&
                JsonUtility.ToJson(game)==money&&pit.gravel.CurrentInBucket==load,"interrupted film changed load");
            Drive(5);
            Expect(rams.LastCatch>.70,"replay resumed empty");
            Debug.Log($"[Closing] PASS field and valves unchanged, {load} particles held, {rams.LastCatch:P1} delivered");
        }
        void FinalProof()
        {
            try{
                if(frameCounter==0)PrepareLastShift();
                if(page==Page.Report)
                {
                    ReportScene(1/15f);
                    if(frameCounter%6==1)CaptureMoment();
                    Expect(sealedWeek==JsonUtility.ToJson(game),"weighing mutated week");
                    if(frameCounter==33){
                        Expect(Balanced&&game.Awaiting,"final report");
                        Settle();
                        Expect(Rolling&&game.Won,"missed end film");
                        afterFilm=JsonUtility.ToJson(game);
                        File.WriteAllText(archiveFile,afterFilm);
                    }
                }
                else if(Rolling)
                {
                    seconds+=1/18f;
                    ClosingCamera(1/18f);
                    if(Rolling&&frameCounter%13==4)CaptureMoment();
                }
                else if(stillHold++<9){
                    if(stillHold==4)CaptureMoment();
                    Expect(afterFilm==JsonUtility.ToJson(game),"film changed wallet or shift");
                }
                else if(replayFrame++==0){
                    Open(Page.Journal);ledgerTab=3;PickFolio(15);
                }
                else if(replayFrame==4)CaptureMoment();
                else if(replayFrame==7){PickFolio(0);slip=0;}
                else if(replayFrame==10)CaptureMoment();
                else if(replayFrame==13){ReplayLoad();}
                else if(replayFrame>22){
                    Debug.Log("[Closing] PASS "+shot+" samples, certificate and replay");
                    enabled=false;Application.Quit(0);
                }
                frameCounter++;
            }catch(Exception ex){Debug.LogException(ex);enabled=false;Application.Quit(16);}
        }
    }
}
#endif
