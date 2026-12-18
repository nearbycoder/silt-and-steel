using UnityEngine;
using System.IO;
namespace Silt {
    public partial class ClaimGame {
#if SILT_QA
        string output;
        int shot;
        bool CaptureMode => output!=null;
        bool HideHud=>showScene;
        void BeginCapture(){
            output=Flag("-still")??Flag("-testPath")??Flag("-film");
            Application.runInBackground=CaptureMode;
            if(Flag("-film")!=null)LoadFilm();
            if(Flag("-testPath")!=null)StartTrial();
            if(Flag("-angles")!=null)survey=JsonUtility.FromJson<Survey>(File.ReadAllText(Flag("-angles")));
        }
        bool AdvanceCapture(ref float dt){
            if (!CaptureMode)return false;
            if(testTimer!=null){TrialFrame();return true;}
            if(Flag("-ending")!=null){FinalProof();return true;}
            if(negative!=null)return FilmFrame();
            if(survey!=null)return ScoutFrame();
            dt=1f/30;
            if(Time.frameCount%12==1){
                if(shot==0&&Flag("-depot")!=null)shot=36;
                if(shot==0&&Flag("-cores")!=null)shot=90;
                if(shot==0&&Flag("-mill")!=null)shot=112;
                if(shot==0&&Flag("-register")!=null)shot=126;
                if(shot==0&&Flag("-album")!=null)shot=151;
                if (shot==1)EnterField(0,true);
                if (shot==2)Act();
                if (shot==3){game.Tool=7;game.Plant=6;game.Hands=4;game.Marks=21;game.Day=4;game.Week=22;game.Phase=.28f;game.AutoWork=false;Act();}
                if (shot==4){game.Ride=1;SwitchRide();}
                if(shot==5){EnterField(0,true);game.Money=133;Open(Page.Market);}
                if(shot==6){tab=1;}
                if(shot==7){game.Hands=3;game.Money=4310;Open(Page.Crew);}
                if(shot==8){Open(Page.Map);}
                if(shot==9){Open(Page.Journal);}
                if(shot==10){Open(Page.Options);}
                if(shot==11){Open(Page.Guide);}
                if(shot==12){game.AutoWork=true;game.Tutorial=false;while(!game.Awaiting)game.Advance(.05,true);Report();titleClock=2.45f;}
                if(shot==13){Settle();Open(Page.Journal);ledgerTab=1;}
                if(shot==14){EnterTitle();Open(Page.Slots);}
                if(shot==15){EnterField(1,true);game.Money=37618;game.Hands=9;game.Tool=6;game.Plant=6;game.Marks=27;game.Lease=6;game.Ride=3;game.Face=6;game.Day=5;game.Week=29;
                    for(int j=0;j<game.Hands;j++){game.Roles[j]=(int)Basin.Team[j].Rate;game.Skills[j]=1.0-j*.11;}
                    Open(Page.Market);}
                if(shot==16){tab=1;modPage=1;for(int j=0;j<24;j++)game.Upgrades[j]=j%4+1;}
                if(shot==17){modPage=2;}
                if(shot==18){Open(Page.Crew);crewPage=1;assigning=6;}
                if(shot==19){assigning=-1;crewPage=2;}
                if(shot==20){Open(Page.Map);selected=7;mapScale=1;}
                if(shot==21){TogglePins();mapScale=0;}
                if(shot==22){boxes=false;cacheChoice=-1;selected=6;mapScale=2;game.Cores[6]=7;}
                if(shot==23){Open(Page.Journal);ledgerTab=0;}
                if(shot==24){Open(Page.Guide);guide=4;}
                if(shot==25){Open(Page.Guide);guide=2;}
                if(shot==26){game.Marks=64;game.Won=true;game.TotalGold=614759.21;game.Hours=12.81;game.Finds=18;page=Page.Complete;}
                if(shot==27){Open(Page.Guide);guide=chapters.Length-1;}
                if(shot==28){EnterTitle();Open(Page.Slots);fileChoice=1;askDelete=true;}
                if(shot==29){Open(Page.Options);}
                if(shot==30){EnterField(2,true);Open(Page.Guide);guide=1;}
                if(shot==31){Open(Page.Guide);guide=3;}
                if(shot==32){Open(Page.Guide);guide=5;}
                if(shot==33){Open(Page.Journal);game.Week=6;ledgerTab=0;}
                if(shot==34){game.Week=19;ledgerTab=1;
                    for(int i=7;i<19;i++)game.Journal[(i-1)%12]=new Ticket{Week=i,Claim=i%16,Net=1891123.24+i,Expenses=i*440.14,Wages=i*256.08,Grams=92210.56+i,Volume=3791.271,Bonus=i*724.55};
                }
                if(shot==35){game.Week=15;game.TimeOfDay=103.4;game.Day=7;game.AutoWork=true;game.Gold=12013.99;game.Daily[4]=12013.99;
                    while(!game.Awaiting)game.Advance(.05,true);Report();titleClock=2.5f;}
                if(shot==36){
                    EnterField(2,true);game.Money=73592;game.Tool=6;game.Plant=10;
                    game.Ride=2;game.Marks=31;game.Week=36;Open(Page.Market);
                }
                if(shot>=36&&shot<76){
                    int n=shot-36;
                    Inspect(n<17?Fleet.Dig:n<34?Fleet.Plant:Fleet.Ride,n<17?n:n<34?n-17:n-34);
                }
                if(shot==76){Inspect(Fleet.Dig,16);inspection.Toggle();}
                if(shot>=77&&shot<=84){
                    inspection.Step(.76f);
                    inspection.Orbit(new Vector2(19,0));
                }
                if(shot==85){inspection.Toggle();inspection.Magnify(2.33f);inspection.Move(new Vector2(77,-142),420);}
                if(shot==86){ClosePanel();}
                if(shot==87){Inspect(Fleet.Dig,7);Purchase(Fleet.Dig);}
                if(shot==88){ClosePanel();Open(Page.Map);selected=6;mapScale=1;}
                if(shot==89){ClosePanel();}
                if(shot==90){EnterField(1,true);Open(Page.Map);}
                if(shot==91){coreLog=true;}
                if(shot==92){game.Sample(0,Line.Channel);}
                if(shot==93){game.Sample(0,Line.Bar);game.Sample(0,Line.Shelf);}
                if(shot>=94&&shot<110){
                    selected=shot-94;
                    game.Marks=31;game.Lease=game.Face=7;game.Week=32;
                    for(int i=0;i<3;i++)game.Sample(selected,(Line)i);
                }
                if(shot==110){selected=7;ClosePanel();}
                if(shot==111){TogglePins();}
                if(shot==112){EnterField(0,true);OpenPlant();}
                if(shot==113){game.Tool=1;game.Plant=1;game.Tutorial=false;game.AutoWork=true;game.Valve=-7;game.Feed=Feed.Push;}
                if(shot==114){game.Week=13;game.Tool=6;game.Plant=4;game.Material=.51;game.Concentrate=1.76;game.Valve=7;game.Feed=Feed.Careful;}
                if(shot==115){game.Feed=Feed.Steady;game.AdjustValve(game.BalancedValve);}
                if(shot==116){ToggleStock();toastAge=0;}
                if(shot==117){OpenPlant();}
                if(shot==118){ToggleStock();toastAge=0;game.Phase=.63;}
                if(shot==119){OpenPlant();game.Material=1.98;ToggleStock();toastAge=0;}
                if(shot==120){OpenPlant();}
                if(shot==121){game.Tool=16;game.Plant=16;game.Feed=Feed.Push;game.Valve=-7;
                    game.Material=game.StockLimit;game.Lost=11323.708;
                    for(int i=0;i<Basin.Mods.Length;i++)game.Upgrades[i]=Basin.Mods[i].Max;}
                if(shot==122){game.Feed=Feed.Careful;game.Valve=7;}
                if(shot==123){Open(Page.Journal);}
                if(shot==124){Open(Page.Guide);guide=7;}
                if(shot==125){guide=chapters.Length-1;}
                if(shot==126&&Flag("-register")!=null){
                    EnterField(0,true);Open(Page.Journal);ledgerTab=3;PickFolio(0);
                }
                if(shot==127){
                    // Staged printing proof. Never reads or modifies career slots.
                    for(int i=0;i<29;i++)IssueProof(i);
                    PickFolio(0);slip=0;
                }
                if(shot>=128&&shot<144)PickFolio(shot-128);
                if(shot==144) {
                    for(int i=29;i<64;i++)IssueProof(i);
                    PickFolio(15);
                }
                if(shot==145){game.Register[61]=null;slip=1;}
                if(shot==146){game.Register[62].HasOutfit=false;slip=2;}
                if(shot==147)ledgerTab=0;
                if(shot==148)ledgerTab=1;
                if(shot==149)ledgerTab=2;
                if(shot==151){EnterField(0,true);Open(Page.Map);}
                if(shot>=152&&shot<184){
                    selected=(shot-152)%16;album=true;
                    if(shot>=168){game.Week++;game.Day=(shot+4)%7+1;game.FilePlate(selected);}
                }
                if(shot>=184&&shot<200){
                    selected=shot-184;
                }
                if(shot==126&&Flag("-register")==null||shot==150||shot==200){Application.Quit();enabled=false;return true;}
            }
            return false;
        }
        void IssueProof(int i)
        {
            game.Lease=game.Face=i/4;
            game.Hands=Mathf.Min(i/2,12);
            game.Tool=game.Plant=Mathf.Min(i,16);
            game.BenchVolume=game.Target*1.0511;
            game.Gold=game.Target*Basin.Sites[game.Current].Grade*1.47;
            game.WeekVolume=game.BenchVolume;game.Best=game.Gold*.0732;
            game.Cycles=24+i;game.CoverMoved=game.Cover;
            game.Awaiting=true;
            game.Settle();
        }
        void EndCapture(){
            if(CaptureMode&&Time.frameCount%12==0)ScreenCapture.CaptureScreenshot(Path.Combine(output,"view"+shot+++".png"));
        }
#else
        bool CaptureMode=>false;
        bool HideHud=>false;
        void BeginCapture(){}
        bool AdvanceCapture(ref float dt)=>false;
        void EndCapture(){}
#endif
    }
}
