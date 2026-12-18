#if SILT_QA
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        Survey negative;
        Slate cineShot;
        int strip,frame,exposed,stillCount,fromStrip,untilStrip,tail;
        bool plates;
        void LoadFilm()
        {
            Directory.CreateDirectory(output);
            negative=JsonUtility.FromJson<Survey>(File.ReadAllText(Flag("-reel")));
            int.TryParse(Flag("-proof"),out stillCount);
            int.TryParse(Flag("-firstShot"),out fromStrip);
            if(!int.TryParse(Flag("-endShot"),out untilStrip))untilStrip=negative.views.Length;
            strip=fromStrip;
            plates=Flag("-clean")=="1";
            Application.targetFrameRate=120;
            Time.captureFramerate=24;
        }
        bool FilmFrame()
        {
            if(strip>=untilStrip)
            {
                if(++tail>6){Debug.Log("[Film] Captured "+exposed+" frames");enabled=false;Application.Quit();}
                return true;
            }
            if(frame==0)
            {
                cineShot=negative.views[strip];
                StageView(cineShot);
                valley.ResetSweep(seconds);
                Debug.Log("[Film] "+cineShot.name+"   "+cineShot.start+"  "+cineShot.frames);
            }
            float dt=frame==0?0:cineShot.rate/24f;
            seconds+=dt;
            toastAge=Max(0,toastAge-dt);
            flash=Max(0,flash-dt);
            if(page==Page.Report)ReportScene(dt);
            if(cineShot.scene=="portrait")pit.Pose(cineShot.stroke+frame*cineShot.rate/24f);
            else if(page==Page.Field)
            {
                if(game.Riding){
                    float travel=cineShot.speed*cineShot.rate*frame/24f;
                    if(cineShot.subject=="cross"){
                        pos.x=River(cineShot.road)+cineShot.stroke+travel;
                        heading=yaw=90;
                    }else OnTrail(cineShot.road+travel);
                    speed=cineShot.speed;
                    float circumference=PI*2*(game.Ride<3?.329f:.442f);
                    roll=Repeat(roll+speed*dt/circumference,1);
                    valley.Stream(pos);
                }
                clock+=dt;
                while(clock>=Step)
                {
                    if(hand!=null){
                        if(hand.Stage<2&&!hand.Guiding)hand.Act();
                    }
                    else if(game.AutoWork && game.Phase>game.BalancePoint-.021 && !game.Boost)game.Strike();
                    Tick();clock-=Step;
                }
                Visuals(dt);
            }
            float measured=0;
            if(cineShot.path!=null&&cineShot.path.Length>0)
            {
                cineShot.Pose(frame,out var at,out var focus,out float lens);
                eye.transform.position=OnSet(cineShot.subject,at);
                var target=OnSet(cineShot.subject,focus);
                eye.transform.LookAt(target);
                measured=Vector3.Distance(eye.transform.position,target);
                eye.fieldOfView=lens;
            }
            valley.LightAndSky(pos,game,seconds,cineShot.light,cineShot.weather);
            TakeFocus(cineShot,measured);
            bool print=stillCount<=0;
            for(int i=0;i<stillCount;i++)if(frame==(int)(cineShot.frames*(i+.5f)/stillCount))print=true;
            if(print){
                string file=stillCount>0?"s"+exposed.ToString("000"):"frame_"+(cineShot.start+frame+1).ToString("0000");
                ScreenCapture.CaptureScreenshot(Path.Combine(output,file+".png"));
                exposed++;
            }
            frameCounter=frame;
            if(++frame==cineShot.frames){frame=0;strip++;}
            return true;
        }
        void FilmType()
        {
            if(cineShot==null||plates)return;
            float u=cineShot.alpha!=null&&cineShot.alpha.Length>frameCounter?cineShot.alpha[frameCounter]:1;
            float x=W*.074f-24*(1-u);
            var white=A(sand,u);var amber=A(yellow,u);
            void Head(string a,string b,float y,float size=68)
            {
                Image(fade,0,0,W*.639f,H,A(coal,u*.66f));
                float len=size*1.04f;
                Fill(x+4,y-16,52,5,amber);
                Txt(a,x+2,y+4,W*.477f,len,size,A(coal,u*.7f),displayFont);
                Txt(b,x,y+size*.89f+4,W*.477f,len,size,A(coal,u*.7f),displayFont);
                Txt(a,x,y,W*.477f,len,size,white,displayFont);
                Txt(b,x-2,y+size*.89f,W*.477f,len,size,amber,displayFont);
            }
            switch(cineShot.overlay)
            {
                case "place":
                    Image(fadeDown,0,H*.44f,W,H*.56f,A(coal,.72f*u));
                    Icon("mark",x-5,H-139,44,A(Color.white,u));
                    Txt("G A N N E T    B A S I N",x+55,H-140,452,44,23,white,bold);
                    Fill(x+326,H-120,69,2,amber);break;
                case "pan":Head("ONE","PAN.",H*.39f,89);break;
                case "land":Head("20 KM²","TO EXPLORE",H*.65f,61);break;
                case "crew":Head("HIRE","YOUR CREW",H*.61f,59);break;
                case "iron":Head("BRING IN","THE IRON",H*.587f,67);break;
                case "cuts":Head("16 CLAIMS","64 CUTS",H*.165f,63);break;
                case "pay":
                    Image(fadeDown,0,H*.434f,W,H*.566f,A(coal,.97f*u));
                    Center("SEVEN DAYS.  ONE WEIGH-IN.",0,H-131,W,81,53,white,displayFont);
                    break;
                case "end":
                    Image(fade,0,0,W*.822f,H,A(coal,.979f*u));
                    Print("Contours",edgeX,edgeY,fullH,fullH,Paint(0xe0d4ba,.184f*u));
                    float y=H*.5f-216;
                    Icon("mark",x-2,y,44,A(Color.white,u));
                    Txt("G A N N E T    B A S I N",x+56,y,300,46,18,white,demi);
                    Fill(x+287,y+22,119,2,A(yellow,u*.73f));
                    Brand(x-5,y+58,461);
                    Print("Ochre",x,y+329,288,55,A(Color.white,u));
                    Center("PLAY FREE IN YOUR BROWSER",x,y+329,288,55,23,A(coal,u),compressed);
                    Txt("nearbycoder.github.io/silt-and-steel",x,y+391,603,49,23,white,serial);
                    Dim(A(Paint(0x07151b),1-u));break;
            }
        }
    }
}
#endif
