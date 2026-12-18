using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        int folio, slip;
        void PickFolio(int claim)
        {
            folio=Clamp(claim,0,Sites.Length-1);
            slip=Clamp(game.Marks-1-Benches*folio,0,Benches-1);
        }

        void Emboss(float x,float y,float d,Color color,float angle=-9)
        {
            var held=GUI.matrix;
            GUIUtility.RotateAroundPivot(angle,Pixel(R(x+d/2,y+d/2,0,0)).position);
            Print("LandOffice",x+.8f,y+1.2f,d,d,A(paper,.53f));
            Print("LandOffice",x,y,d,d,color);
            GUI.matrix=held;
        }

        void ClaimBook(float x,float y,float w,float h)
        {
            const float index=346;
            Print("Survey",x,y,index,h,Color.white);
            Frame(x+6,y+6,index-12,h-12,A(sand,.39f),1,0);
            Scribe("CLAIM INDEX",x+18,y+15,141,yellow,15);
            End(game.Marks+" / 64 CUTS",x+158,y+15,index-176,22,15,sand,serial);
            float row=(h-(game.Won?112:80))/8;
            for(int i=0;i<Sites.Length;i++)
            {
                int id=i,n=Clamp(game.Marks-i*Benches,0,Benches);
                float px=x+10+(i/8)*(index-18)/2,py=y+46+i%8*row;
                var slot=R(px,py,(index-24)/2,row-2);
                bool active=i==folio,hover=!touch&&slot.Contains(pointer);
                var text=active?lead:i<=game.Lease?paper:gray;
                if(active)Print("File",px,py,slot.width,slot.height,Color.white);
                else if(hover)Fill(px,py,slot.width,slot.height,A(sand,.14f));
                else if(i%2==0)Fill(px,py,slot.width,slot.height,A(lead,.178f));
                Txt((i+1).ToString("00"),px+8,py+3,25,row-19,15,active?oxidized:i<=game.Lease?yellow:gray,serial);
                Txt(Sites[i].Name,px+36,py+3,slot.width-40,row-19,18,text,demi);
                for(int j=0;j<Benches;j++)
                    Fill(px+38+j*27,py+row-13,23,3.1f,j<n?(active?stamp:green):A(text,.247f));
                HitBox(slot,()=>PickFolio(id));
            }
            if(game.Won)Button(x+16,y+h-61,index-32,47,"Replay the last shift",RollEnding,"playon",true);
            else Center("ONE BAR PER CERTIFIED CUT",x+12,y+h-34,index-24,26,12,A(paper,.79f),serial);

            x+=index+7;w-=index+7;
            PageLeaf(x,y,w,h,true);
            float l=x+28,u=w-45;
            var site=Sites[folio];
            int start=folio*Benches;
            bool complete=game.Marks>=start+Benches;
            var color=complete?stamp:oxidized;
            Print("Contours",l,y+9,u,131,A(olive,.183f));
            Scribe("LAND OFFICE   /   C–"+(folio+1).ToString("00"),l+2,y+17,u-293,olive,14);
            Txt(site.Name.ToUpperInvariant(),l+1,y+42,u-309,54,40,lead,block);
            Txt(site.Ground+"    /    "+N(site.Grade,"0.00")+" g/m³",l+2,y+94,u-290,31,19,pencil,demi);
            Print("Plate"+folio,l+u-271,y+16,271,108,Color.white);
            if(complete)Emboss(l+u-330,y+44,97,A(color,.94f));
            else Stamp(folio>game.Lease?"UNISSUED":"OPEN",l+u-122,y+85,109,38,folio>game.Lease?oxidized:olive,-6);

            float head=y+140,band=(h-298)/Benches;
            Fill(l,head,u,33,olive);
            float a=u*.283f,b=u*.375f,d=u*.574f,e=u*.761f;
            Txt("CUT",l+12,head,a-12,33,14,paper,serial);
            Center("WK",l+a,head,b-a,33,14,paper,serial);
            End("WASHED",l+b,head,d-b-9,33,14,paper,serial);
            End("GOLD",l+d,head,e-d-9,33,14,paper,serial);
            End("NET PAY",l+e,head,u-e-10,33,14,paper,serial);
            for(int i=0;i<Benches;i++)
            {
                int at=start+i,id=i;
                var receipt=game.Register[at];
                bool issued=game.Marks>at,live=game.Marks==at&&game.Lease==folio;
                var r=R(l,head+33+i*band,u,band);
                bool current=slip==i,hot=!touch&&r.Contains(pointer);
                Color tint=issued?stamp:live?oxidized:pencil;
                Fill(l,r.y,u,band,A(current?brass:olive,current?.211f:hot?.117f:i%2==0?.061f:.004f));
                if(current)Fill(l,r.y,4,band,oxidized);
                Rule(l,r.yMax-1,u,A(olive,.32f));
                Icon(issued?"badge":live?"pick":"flag",l+11,r.y+(band-23)/2,23,tint);
                Txt(Cuts[i],l+42,r.y,a-46,band,18,issued?lead:tint,bold);
                if(issued&&receipt!=null&&receipt.Week>0)
                {
                    Center(N(receipt.Week,"00"),l+a,r.y,b-a,band,16,pencil,serial);
                    End(Volume(receipt.Washed),l+b,r.y,d-b-9,band,16,lead,serial);
                    End(Mass(receipt.Grams),l+d,r.y,e-d-9,band,16,oxidized,serial);
                    End(MoneyExact(receipt.Net),l+e,r.y,u-e-10,band,16,stamp,serial);
                }
                else
                {
                    string state=issued?"Certified   /   No receipt on file":live?
                        game.Ready?"Weigh-in pending":Percent(game.Progress)+" complete":at==game.Marks?"Permit required":"Unworked";
                    End(state,l+a+6,r.y,u-a-16,band,16,tint,serial);
                }
                HitBox(r,()=>slip=id);
            }
            float bottom=y+h-123;
            Rule(l,bottom,u,olive,1.88f);
            var entry=game.Register[start+slip];
            if(game.Marks>start+slip&&entry!=null&&entry.Week>0)
            {
                Scribe("CERTIFICATE  "+(start+slip+1).ToString("00")+"    /    WEEK  "+entry.Week,l+1,bottom+10,u-168,olive,15);
                string team=entry.HasOutfit?Diggers[entry.Tool].Name+"    /    "+Plants[entry.Plant].Name:
                    "Filed from an earlier settlement";
                Txt(team,l+1,bottom+34,u-162,34,22,lead,bold);
                string details=entry.HasOutfit?entry.Crew+" crew    /    "+entry.Passes+" loads    /    ":"";
                Txt(details+"Best pass  "+Mass(entry.Best),l+2,bottom+70,u-162,34,18,pencil,demi);
                if(entry.HasOutfit)
                {
                    string rig=entry.Tool switch{0=>"Pan",1=>"Spade",2=>"Boost",_=>"Dig"+entry.Tool.ToString("00")};
                    Chart(rig,l+u-152,bottom+6,146,104,Color.white);
                }
                else Emboss(l+u-115,bottom+12,91,A(olive,.83f));
            }
            else
            {
                Scribe("CUT  "+(start+slip+1).ToString("00")+"    /    "+Cuts[slip].ToUpperInvariant(),l,bottom+13,u-165,olive,15);
                Txt(site.Story,l,bottom+39,u-166,61,18,lead,demi,TextAnchor.UpperLeft,true);
                Button(l+u-149,bottom+32,146,54,"Find on map",()=>{Open(Page.Map);selected=folio;mapScale=1;},"map",false,true,true,17);
            }
        }
    }
}
