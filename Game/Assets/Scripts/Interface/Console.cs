using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        float musicLevel=.56f,effectLevel=.8f;
        float lastMusic=.55f,lastEffects=.8f;
        bool pinnedSticks;
        int fader;
        float audioLeft,audioWidth;
        void ChangeVolume(int which,float value,bool save)
        {
            value=Round(Clamp01(value)*100)*.01f;
            string key=which==1?"score":"sounds";
            if(which==1)musicLevel=value;else effectLevel=value;
            if(value>0){
                if(which==1)lastMusic=value;else lastEffects=value;
            }
            if(save){PlayerPrefs.SetFloat(key,value);PlayerPrefs.Save();}
        }
        void ConsoleInput(bool began,bool ended,bool cancelled)
        {
            if(page!=Page.Options){fader=0;return;}
            if(began&&pointer.x>=audioLeft-14&&pointer.x<=audioLeft+audioWidth+14)
            {
                if(Abs(pointer.y-by-194)<30)fader=1;
                if(Abs(pointer.y-by-282)<30)fader=2;
            }
            if(fader>0){
                ChangeVolume(fader,(pointer.x-audioLeft)/Max(1,audioWidth),ended||cancelled);
                if(ended||cancelled)fader=0;
            }
        }
        void Mixer(int number,string name,float x,float y,float w)
        {
            float value=number==1?musicLevel:effectLevel;
            Scribe("0"+number,x,y,37,yellow,14);
            Txt(name,x+38,y-3,201,27,19,sand,bold);
            float leftEnd=x+w-142;
            Fill(leftEnd-81,y-4,81,30,coal);
            Center(Percent(value),leftEnd-81,y-4,81,29,15,green,serial);
            audioLeft=x+13;audioWidth=w-169;
            float slider=y+48;
            Fill(audioLeft-10,slider-7,audioWidth+20,15,coal,5);
            Frame(audioLeft-10,slider-7,audioWidth+20,15,A(sand,.26f),1.2f,5);
            for(int i=0;i<=40;i++)
            {
                float px=audioLeft+audioWidth*i/40;
                float h=i%10==0?12:i%5==0?8:4;
                Fill(px,slider+14,1.35f,h,A(gray,i%5==0?.92f:.42f));
                if(i<40)Fill(px,slider-3,audioWidth/40-1.8f,7,(i+.5f)/40<=value?(i>35?orange:yellow):slate,1);
            }
            float pos=audioLeft+audioWidth*value;
            Fill(pos-12,slider-14,28,40,A(coal,.65f),3);
            Print("Machine",pos-13,slider-16,26,35,Color.white);
            Frame(pos-13,slider-16,26,35,A(paper,.58f),1.2f,2);
            Fill(pos-2,slider-13,4,28,sand);
            Button(leftEnd+24,slider-34,116,49,value>0?"Mute":"Unmute",()=>{
                ChangeVolume(number,value>0?0:number==1?lastMusic:lastEffects,true);
            },value>0?"volume":"soundoff",false,value==0,true,17);
        }
        void Toggle(float x,float y,float w,string line,string tag,bool on,Action click)
        {
            var r=R(x,y,w,78);
            bool hot=!touch&&r.Contains(pointer);
            Print("Machine",x,y,w,78,hot?Color.white:Paint(0xd4d5d1));
            Frame(x,y,w,78,A(gray,.42f),1,1);
            Txt(line,x+13,y+7,w-81,29,18,sand,bold);
            Txt(tag,x+13,y+36,w-81,26,14,on?green:dim,serial);
            float rx=x+w-63;
            Fill(rx,y+19,50,39,coal,4);Frame(rx,y+19,50,39,A(paper,.33f),1,4);
            Fill(rx+4,y+22,42,33,on?olive:Paint(0x252825),3);
            Fill(rx+(on?23:4),y+22,23,33,on?yellow:dim,1.5f);
            for(int k=0;k<3;k++)Fill(rx+(on?30:11)+k*4,y+29,1.2f,18,A(coal,.43f));
            HitBox(r,click);
        }
        void Options()
        {
            float x=bx+19,y=by+84,w=bw-38,h=bh-104,rw=333;
            Steel(bx,by,bw,bh,true,true);
            DeskHeading("Control panel","gear","G A N N E T    /    S E R V I C E");
            End(title?"MAIN MENU":"SHIFT PAUSED",bx+bw-326,by+13,226,46,18,title?gray:yellow,serial);
            Rule(x,y-13,w,cutline);
            float mixer=w-rw-18;
            Steel(x,y,mixer,h,true);
            float l=x+26,u=mixer-52;
            Icon("radio",l,y+18,28,yellow);
            Txt("FIELD AUDIO",l+43,y+8,181,49,24,sand,block);
            for(int j=0;j<22;j++){
                Fill(l+u-183+j*8,y+23,3,19,coal,1);
                Fill(l+u-183+j*8,y+42,3,1,A(sand,.36f));
            }
            Rule(l,y+53,u,cutline);
            Mixer(1,"Music",l,y+62,u);Mixer(2,"Sound effects",l,y+150,u);
            Rule(l,y+236,u,cutline);
            Icon("layers",l,y+251,28,yellow);
            Txt("DISPLAY & INPUT",l+43,y+241,258,46,24,sand,block);
            float control=(u-14)/2;
            bool shadows=sun.shadows!=LightShadows.None;
            Toggle(l,y+292,control,"Cast shadows",shadows?"ON":"OFF",shadows,()=>{
                sun.shadows=shadows?LightShadows.None:LightShadows.Soft;
                PlayerPrefs.SetInt("shadows",shadows?0:1);PlayerPrefs.Save();
            });
            Toggle(l+control+14,y+292,control,"Touch controls",pinnedSticks?"ALWAYS ON":"AUTOMATIC",pinnedSticks,()=>{
                pinnedSticks=!pinnedSticks;touch=pinnedSticks||Application.isMobilePlatform;
                PlayerPrefs.SetInt("sticks",pinnedSticks?1:0);PlayerPrefs.Save();
            });
            float rr=y+h-60;
            float displayY=(rr+y+332)*.5f;
            Txt("Rendering",l,displayY,u-295,42,18,sand,bold);
            for(int i=0;i<3;i++){
                int quality=i;
                Button(l+u-295+i*103,displayY,89,40,i==0?"Fast":i==1?"Native":"Fine",()=>SetDetail(quality),
                    null,false,detail==i,true,16);
            }
            Txt("Frame limit",l,rr,u-255,42,18,sand,bold);
            int[] fps={30,60,120};
            for(int i=0;i<3;i++){
                int value=fps[i];
                Button(l+u-295+i*103,rr,89,40,value+" fps",()=>{
                    Application.targetFrameRate=value;PlayerPrefs.SetInt("frameLimit",value);PlayerPrefs.Save();
                },null,false,Application.targetFrameRate==value,true,16);
            }
            float right=x+w-rw,b=right+21,inside=rw-42;
            PageLeaf(right,y+8,rw,h-8);Print("Clip",right+rw/2-49,y-11,98,48,Color.white);
            Scribe(title?"OPERATOR NOTES":"CAREER FILE  0"+(slot+1),b,y+49,inside,olive,14);
            Txt(title?"SILT & STEEL":Sites[game.Face].Name.ToUpperInvariant(),b,y+78,inside,53,32,lead,block);
            Rule(b,y+131,inside,A(olive,.77f),2);
            if(title){
                PrintLabel("Edition","v"+Application.version,b,y+139,inside,lead);
                PrintLabel("District","Gannet Basin",b,y+168,inside,lead);
                PrintLabel("Career files","3",b,y+197,inside,lead);
            }else{
                PrintLabel("Week / Day",game.Week+" / "+game.Day,b,y+139,inside,lead);
                PrintLabel("Bank",MoneyExact(game.Money),b,y+168,inside,lead);
                PrintLabel("Time worked",N(game.Hours,"0.00")+" h",b,y+197,inside,lead);
            }
            Broken(b,y+232,inside,A(pencil,.76f));
            string copy=title?"Choose a career file to start a separate operation or back up your work.":saveError?
                "Save failed. Free up storage and try again.":"Saved on this device. Work and costs are paused.";
            Txt(copy,b,y+242,inside,68,16,saveError&&!title?oxidized:pencil,demi,TextAnchor.UpperLeft,true);
            float baseline=y+h-74;
            if(!title){
                Button(b,baseline-115,inside,45,"Save and exit",()=>{Save();if(!saveError)EnterTitle();},"save");
            }
            Button(b,baseline-59,inside,46,"Field manual",()=>Open(Page.Guide),"book");
            Button(b,baseline,inside,52,title?"Back to title":"Resume shift",ClosePanel,"play",true,false,true,20);
        }
    }
}
