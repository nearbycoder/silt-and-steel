using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        float bx,by,bw,bh;
        bool AtDesk=>page==Page.Market||page==Page.Crew||page==Page.Map||page==Page.Journal||
                     page==Page.Guide||page==Page.Options||page==Page.Slots;
        readonly Texture2D[] offices=new Texture2D[3];
        void Table()
        {
            int table=page==Page.Market?2:page==Page.Map||page==Page.Guide?1:0;
            if(!offices[table])offices[table]=Resources.Load<Texture2D>(table switch {
                0=>"Office/Records",1=>"Office/Fieldwork",_=>"Office/Spares"});
            float overX=Max(left,Screen.width-left-W*screenScale)/screenScale;
            float overY=Max(top,Screen.height-top-H*screenScale)/screenScale;
            float k=Max(Max((W+overX*2+2)/1800,(H+overY*2+2)/1080),bw/1104);
            Image(offices[table],W*.5f-900*k,H*.5f-540*k,1800*k,1080*k,Color.white);
            Dim(Paint(0x0b1110,.24f));
            Print("Shadow",bx-25,by-15,bw+50,bh+43,A(Color.black,.86f));
        }
        void Modal()
        {
            bw=Min(1104,W-32);bh=Min(656,H-28);
            bx=(W-bw)*.5f;by=(H-bh)*.5f;
            Table();
            switch(page)
            {
                case Page.Market: Market();break;
                case Page.Crew: Crew();break;
                case Page.Map: SurveyMap();break;
                case Page.Journal: Journal();break;
                case Page.Guide: Guide();break;
                case Page.Options: Options();break;
                case Page.Slots: Slots();break;
            }
        }
        void DeskHeading(string text,string icon,string imprint="G A N N E T    /    B A S I N")
        {
            float x=bx+23,y=by+9;
            Icon(icon,x+3,y+11,41,yellow);
            Scribe(imprint,x+54,y-1,238,A(sand,.82f),11);
            Txt(text.ToUpperInvariant(),x+54,y+12,245,45,30,sand,block);
            Dismiss();
        }
        void Dismiss()
        {
            float x=bx+bw-67,y=by+13;
            bool hot=!touch&&R(x,y,48,46).Contains(pointer);
            MetalKey(x,y,48,46,false,hot,false,true);
            Icon("close",x+12,y+11,24,hot?yellow:sand);
            HitBox(R(x-3,y-4,54,54),ClosePanel);
        }
        void Till()
        {
            float x=bx+bw-295,y=by+12;
            Fill(x,y,213,47,Paint(0x0c1210));
            Frame(x,y,213,47,A(sand,.27f),1,.8f);
            Icon("money",x+11,y+12,24,green);
            End(MoneyExact(game.Money),x+45,y,156,45,21,sand,serial);
        }
        void StockTab(string copy,string sign,int number,float x,float y,float w)
        {
            bool active=tab==number;
            bool hot=!touch&&R(x,y,w,50).Contains(pointer);
            if(active||hot)Fill(x,y,w,50,A(yellow,active?.103f:.05f));
            if(active)Rule(x,y+47,w,yellow,4);
            Color c=active?yellow:hot?sand:gray;
            Icon(sign,x+16,y+13,23,c);
            Txt(copy,x+51,y,w-63,48,19,c,bold);
            HitBox(R(x,y,w,50),()=>{tab=number;});
        }
        void PageArrows(float x,float y,int current,int count,Action<int> set)
        {
            Button(x,y,54,42,"",()=>set((current+count-1)%count),"left");
            Center((current+1).ToString("00")+" / "+count.ToString("00"),x+54,y,107,42,17,sand,serial);
            Button(x+161,y,54,42,"",()=>set((current+1)%count),"right");
        }
        void Chart(string name,float x,float y,float w,float h,Color c)
        {
            if(!stock.TryGetValue(name,out var t))
            {
                t=Resources.Load<Texture2D>("Catalog/"+name);
                if(!t)return;
                stock[name]=t;
            }
            float aspect=name.StartsWith("Crew",StringComparison.Ordinal)?1f:600f/416;
            float th=Min(w/aspect,h),tw=th*aspect;
            Image(t,x+.5f*(w-tw),y+.5f*(h-th),tw,th,c);
        }
        void Stamp(string line,float x,float y,float w,float h,Color colour,float tilt=-4)
        {
            var m=GUI.matrix;
            var pt=Pixel(R(x+w*.5f,y+h*.5f,0,0)).position;
            GUIUtility.RotateAroundPivot(tilt,pt);
            Print("Imprint",x,y,w,h,colour);
            Center(line,x+11,y,w-22,h-2,h*.49f,colour,block);
            GUI.matrix=m;
        }
        void Segments(float x,float y,float w,float h,int n,int level,Color on,Color off,int gap=3)
        {
            float part=(w+gap)/n;
            for(int i=0;i<n;i++)Fill(x+i*part,y,part-gap,h,i<level?on:off);
        }
        void PrintLabel(string a,string b,float x,float y,float w,Color tint,float size=15)
        {
            Txt(a,x,y,w*.45f,26,size,tint,demi);
            End(b,x+w*.45f,y,w*.55f,26,size,tint,serial);
        }
    }
}
