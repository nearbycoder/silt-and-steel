using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        Font mono,serial,block,demi;
        readonly Dictionary<string,Texture2D> stock=new Dictionary<string,Texture2D>();
        static readonly Color paper=Paint(0xf2e5c7),lead=Paint(0x232924),pencil=Paint(0x555445),olive=Paint(0x355248),
            india=Paint(0x19211f),oxidized=Paint(0xa64725),stamp=Paint(0x325e4a),brass=Paint(0xc98c34);
        void LoadPress()
        {
            mono=Resources.Load<Font>("Fonts/IBMPlexMono-Medium");
            serial=Resources.Load<Font>("Fonts/IBMPlexMono-SemiBold");
            block=Resources.Load<Font>("Fonts/Anton-Regular");
            demi=Resources.Load<Font>("Fonts/IBMPlexSansCondensed-SemiBold");
            regular=Resources.Load<Font>("Fonts/IBMPlexSansCondensed-Medium");
            bold=Resources.Load<Font>("Fonts/IBMPlexSansCondensed-Bold");
            compressed=block;compact=demi;
            foreach(var t in Resources.LoadAll<Texture2D>("Print"))stock[t.name]=t;
            foreach(var t in Resources.LoadAll<Texture2D>("Parts"))stock[t.name]=t;
        }
        void Print(string name,float x,float y,float w,float h,Color tint)
        {
            if(w>0&&h>0&&stock.TryGetValue(name,out var t))Image(t,x,y,w,h,tint);
        }
        void Rule(float x,float y,float w,Color tint,float thickness=1)=>Fill(x,y,w,thickness,tint);
        void Broken(float x,float y,float w,Color tint,float size=5)
        {
            for(float i=0;i<w;i+=size+3)Rule(x+i,y,Min(size,w-i),tint);
        }
        void Bolt(float x,float y,float d=12)=>Print("Rivet",x-d*.5f,y-d*.5f,d,d,Color.white);
        void Steel(float x,float y,float w,float h,bool bolts=false,bool inset=false)
        {
            Fill(x,y+3,w,h,A(coal,.48f),3);
            Print(inset?"Smoke":"Machine",x,y,w,h,Paint(0xffffff,.984f));
            Frame(x,y,w,h,Paint(0x040707,.86f),1.1f,1.5f);
            Frame(x+1,y+1,w-2,h-2,A(paper,.2f),1,1.5f);
            Rule(x+3,y+2,w-6,A(paper,.13f));
            if(bolts)
            {
                Bolt(x+10,y+10);Bolt(x+w-10,y+10);Bolt(x+10,y+h-10);Bolt(x+w-10,y+h-10);
            }
        }
        void PageLeaf(float x,float y,float w,float h,bool holes=false)
        {
            Fill(x+3,y+4,w,h,A(coal,.59f));
            Print("Ivory",x+3,y+2,w,h,Paint(0xbfae87));
            Print("Ivory",x,y,w,h,Color.white);
            Rule(x+1,y+h-1,w-1,A(pencil,.57f));
            if(holes)for(int i=0;i<7;i++){
                Fill(x+8,y+(i+.45f)*(h/7),9,9,A(lead,.5f),5);
                Fill(x+8,y+1+(i+.45f)*(h/7),8,8,coal,5);
            }
        }
        void Scribe(string line,float x,float y,float w,Color tint,float px=14)
            =>Txt(line,x,y,w,22,px,tint,serial);
        void MetalKey(float x,float y,float w,float h,bool gold,bool hot,bool active,bool live)
        {
            Fill(x,y+3,w,h,Paint(gold?0x6b4011:0x090f0f),2);
            Print(gold?"Ochre":active?"Survey":"Machine",x,y,w,h,live?Color.white:Paint(0xa6a7a3));
            if(hot)Fill(x,y,w,h,A(gold?Color.white:yellow,gold?.18f:.09f));
            if(active)Fill(x,y,4,h,green);
            Frame(x,y,w,h,hot?A(sand,.9f):gold?Paint(0xffcc74):active?A(green,.7f):A(paper,.28f),1,1);
            Rule(x+1,y+1,w-2,A(paper,hot?.34f:.15f));
        }
        void Brand(float x,float y,float w)
        {
            float h=w*(234f/455);
            Print("Wordmark",x+1.5f,y+4,w,h,Paint(0x030806,.74f));
            Print("Wordmark",x,y,w,h,Color.white);
        }
        void StartScreen()
        {
            Print("Glass",edgeX,edgeY,fullW,fullH,Color.white);
            Image(fade,edgeX,edgeY,Max(W*.65f,760)-edgeX,fullH,Paint(0x0d100e,.99f));
            Image(fade,edgeX,edgeY,Max(W*.442f,527)-edgeX,fullH,Paint(0x151916,.79f));
            Print("Contours",edgeX,edgeY,fullH*.91f,fullH,Paint(0xf0e4ba,.23f));
            Image(fadeDown,edgeX,edgeY+fullH-142,fullW,142,Paint(0x090c0c,.85f));
            var saved=slots[slot];
            float x=Clamp(W*.065f,61,118),y=H*.5f-264;
            float w=371;
            Icon("mark",x+2,y-2,40,Color.white);
            Scribe("G A N N E T    B A S I N",x+55,y+6,247,sand,15);
            Rule(x+283,y+16,w-282,A(yellow,.84f),2);
            Brand(x-3,y+52,w+8);
            string field=saved==null?"One pan. Seven days to payday.":Sites[saved.Face].Name+"   /   Week "+saved.Week+"   /   "+Cash(saved.Money);
            Txt(field,x+3,y+261,w,31,22,sand,demi);
            float key=y+323;
            bool hot=R(x,key,w,63).Contains(pointer)&&!touch;
            Print("ShiftKey",x,key+4,w,65,Paint(0x6a3c11));
            Print("ShiftKey",x,key,w,65,hot?Color.white:Paint(0xfbf6ee));
            if(hot)Print("ShiftKey",x,key,w,65,Paint(0xffefca,.23f));
            Txt(saved==null?"START MINING":"CONTINUE SHIFT",x+23,key-2,w-106,65,26,coal,block);
            Icon("playon",x+w-65+(hot?5:0),key+13,39,coal);
            HitBox(R(x,key,w,66),()=>EnterField(slot));
            void TextKey(int row,string icon,string line,Page destination)
            {
                float v=key+79+row*48;
                var rect=R(x,v,w,48);
                bool over=!touch&&rect.Contains(pointer);
                if(over)Image(fade,x,v,w,48,A(yellow,.17f));
                if(row>0)Rule(x,v,w,A(sand,.22f));
                Icon(icon,x+6,v+11,24,over?yellow:paper);
                Txt(line,x+47,v-2,w-104,48,21,over?yellow:sand,bold);
                Icon("right",x+w-27+(over?3:0),v+15,18,over?yellow:A(sand,.64f));
                HitBox(rect,()=>Open(destination));
            }
            TextKey(0,"file","Career files",Page.Slots);
            TextKey(1,"book","Field manual",Page.Guide);
            TextKey(2,"gear","Settings",Page.Options);
            if(H>667){
                Scribe("V"+Application.version+"   /   SAVE "+(slot+1).ToString("00"),x,H-43,w,A(sand,.77f),13);
            }
            float right=W-46;
            End("ALDER BEND",right-271,H-78,271,36,23,sand,block);
            End("CLAIM 01    /    GANNET RIVER",right-295,H-41,295,21,13,yellow,serial);
            Fill(right+12,H-71,3,50,yellow);
        }
    }
}
