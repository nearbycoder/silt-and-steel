using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        readonly int[] browsing=new int[5];
        void Market()
        {
            Steel(bx,by,bw,bh,true,true);
            if(inspection!=null){InspectionCard();return;}
            DeskHeading("Supply depot","supply","G A N N E T    /    T R A D I N G   C O.");
            Till();
            StockTab("Equipment","drill",0,bx+330,by+13,166);
            StockTab("Workshop","wrench",1,bx+501,by+13,166);
            Rule(bx+16,by+70,bw-32,cutline);
            float x=bx+16,y=by+81,w=bw-32,h=bh-146;
            if(tab==0)
            {
                PageLeaf(x,y,w,h);
                float section=w/4;
                for(int i=1;i<=3;i++){
                    float pos=x+section*i;
                    Fill(pos-2,y,2,h,A(pencil,.116f));
                    Fill(pos,y,1,h,A(lead,.24f));
                    Fill(pos+2,y,1,h,A(Color.white,.39f));
                }
                Offer(x,y,section,h,Fleet.Dig,"drill","EXCAVATION");
                Offer(x+section,y,section,h,Fleet.Plant,"plant","RECOVERY");
                Offer(x+section*2,y,section,h,Fleet.Ride,"truck","TRANSPORT");
                Offer(x+section*3,y,section,h,Fleet.Permit,"flagpole","LAND OFFICE");
                Icon("info",x+8,y+h+21,20,yellow);
                Txt("Select equipment to inspect it. Use the arrows to browse each line.",x+39,y+h+8,w-356,44,17,gray,demi);
                End("CUTS CERTIFIED    "+game.Marks.ToString("00")+" / 64",x+w-297,y+h+9,285,42,15,yellow,serial);
                return;
            }
            Workshop(x,y,w,h);
        }
        Item Listing(Fleet id,int index)
        {
            if(id!=Fleet.Permit)return Catalog(id)[index];
            Claim site=Sites[index];
            return new Item(site.Name,site.Ground,"Stake",site.Permit,site.Grade,index*Benches);
        }
        void BrowseButton(float x,float y,string arrow,bool live,Action click)
        {
            var r=R(x,y,44,45);
            var hot=!touch&&live&&r.Contains(pointer);
            if(hot)Fill(x+1,y+1,42,43,A(pencil,.12f));
            Icon(arrow,x+10,y+10,24,live?lead:A(pencil,.32f));
            if(live)HitBox(r,click);
        }
        void Offer(float x,float y,float w,float h,Fleet id,string icon,string category)
        {
            bool land=id==Fleet.Permit;
            int count=land?Sites.Length:Catalog(id).Length;
            int index=game.Owned(id),key=(int)id;
            int i=Clamp(index+1+browsing[key],0,count-1);
            bool owned=i<=index,future=i>index+1;
            Item item=Listing(id,i),equipped=Listing(id,index);
            float l=x+16,r=x+w-16,u=w-32;
            Color accentColor=land?oxidized:olive;
            Icon(icon,l,y+14,23,accentColor);
            Scribe(category,l+32,y+15,u-84,accentColor,14);
            End((i+1).ToString("00")+"/"+count,l+u-55,y+15,55,22,13,pencil,mono);
            Rule(l,y+46,u,A(olive,.55f),1.6f);
            Rule(l,y+49,u,A(olive,.38f));
            float drawing=h-308;
            Print("Graph",l,y+58,u,drawing,A(olive,.34f));
            if(land)
            {
                MapPlate(l,y+61,u,drawing-6,valley.sites[i],4);
                Rule(l,y+60,u,olive);Rule(l,y+drawing+55,u,olive);
                Icon("pin",l+u*.5f-16,y+drawing*.5f+38,33,oxidized);
                Fill(l+9,y+3+drawing,110,45,A(paper,.76f));
                Stamp("LOT  "+(i+1).ToString("00"),l+11,y+5+drawing,106,42,olive,-8);
            }
            else
            {
                Print("Shadow",l,y+61,u,drawing,A(lead,.61f));
                string model=id switch {
                    Fleet.Dig=>i switch {0=>"Pan",1=>"Spade",2=>"Boost",_=>"Dig"+i.ToString("00")},
                    Fleet.Ride when i==0=>"Boots",
                    Fleet.Plant when i>=2=>"Wash"+i.ToString("00"),
                    _=>item.Model
                };
                // Reserve the upper line on shallow phone panels. Otherwise the
                // inspection tab can obscure the cab roof or the ATV rack.
                float clearance=Clamp(182-drawing,0,26);
                Chart(model,l-1,y+61+clearance,u+2,drawing-6-clearance,Color.white);
            }
            float a=y+59+drawing;
            var plate=R(l,y+58,u,drawing);
            bool hot=!touch&&plate.Contains(pointer);
            if(hot)Frame(l,y+59,u,drawing,olive,2,0);
            float tag=land?89:105;
            Fill(r-tag-5,y+66,tag,27,A(hot?india:olive,hot?.99f:.89f),1);
            Icon(land?"map":"bench",r-tag+1,y+71,17,hot?yellow:paper);
            Center(land?"SURVEY":"INSPECT",r-tag+20,y+66,tag-27,26,14,hot?yellow:paper,serial);
            HitBox(plate,()=>{
                if(land){Open(Page.Map);selected=i;mapScale=1;}
                else Inspect(id,i);
            });
            Rule(l,a,u,A(olive,.36f));
            BrowseButton(x+2,a+6,"left",i>0,()=>browsing[key]=i-2-index);
            BrowseButton(x+w-46,a+6,"right",i+1<count,()=>browsing[key]=i-index);
            Center(item.Name.ToUpperInvariant(),x+38,a+5,w-76,43,24,lead,block);
            Center(item.Detail,l-5,a+44,u+10,26,17,pencil,demi);
            string rate=land?N(item.Rate,"0.00")+" g/m³":Rating(id,item.Rate);
            string labelText=land?"Grade":id==Fleet.Ride?"Speed":"Capacity";
            Broken(l,a+80,u,A(pencil,.56f));
            PrintLabel(labelText,rate,l,a+85,u,olive,16);
            Txt(land?"Last permit":"In use",l,a+112,u*.35f,24,15,pencil,demi);
            End(equipped.Name,l+u*.31f,a+112,u*.69f,24,16,lead,bold);
            Rule(l,a+145,u,A(pencil,.36f));
            bool unlocked=game.Marks>=item.Unlock,afford=game.Money>=item.Price;
            bool live=!owned&&!future&&unlocked&&afford;
            string status=owned?(i==index?"In service":"Already acquired"):!unlocked?"Opens at cut "+item.Unlock:
                future?"Buy "+Listing(id,i-1).Name+" first":!afford?"Need "+MoneyExact(item.Price-game.Money)+" more":land?"Permit available":"Ready to deploy";
            Center(status,l,a+150,u,28,16,live||owned?stamp:oxidized,demi);
            if(owned)
            {
                Stamp(land?"ISSUED":"OWNED",x+w*.5f-64,a+187,128,43,olive);
                return;
            }
            string action=live?(land?"Permit   ":"Buy   "):future||!unlocked?"":"Price   ";
            Button(l,a+182,u,48,action+Cash(item.Price),()=>{
                Purchase(id);
                browsing[key]=0;
            },future||!unlocked?"lock":live?"playon":null,live,false,live,20);
        }
        void Workshop(float x,float y,float w,float h)
        {
            Print("Blueprint",x,y,w,h,Color.white);
            for(int i=0;i<4;i++)Print("Graph",x+(i%2)*w/2,y+(i/2)*h/2,w/2,h/2,Paint(0xcde6ea,.149f));
            Frame(x+7,y+7,w-14,h-14,Paint(0xa8cfd3,.53f),1,0);
            int total=0,possible=0;
            for(int i=0;i<Mods.Length;i++){total+=game.Upgrades[i];possible+=Mods[i].Max;}
            float rh=(h-24)/4,cw=(w-24)*.5f;
            Color light=Paint(0xe8efea),wash=Paint(0xbfdbdf);
            Fill(x+w*.5f,y+7,1,h-14,A(wash,.51f));
            for(int j=0;j<8;j++)
            {
                int id=modPage*8+j;
                if(id>=Mods.Length)break;
                float rx=x+12+(j%2)*cw,ry=y+12+(j/2)*rh;
                if(j>=2)Rule(rx+6,ry,cw-12,A(wash,.46f));
                Kit item=Mods[id];
                int level=game.Upgrades[id];
                bool limit=level>=item.Max,open=game.Marks>=item.Open;
                int cost=game.Fee(id);
                bool buy=open&&!limit&&game.Money>=cost;
                float s=Min(rh-26,81),ty=ry+rh*.5f;
                Print("Part"+id,rx+11,ty-s*.5f,s,s,limit?green:light);
                float tx=rx+107,tw=cw-260;
                Scribe("FIG. "+(id+1).ToString("00"),tx,ty-48,84,wash,12);
                End(level+" / "+item.Max,tx+tw-79,ty-48,79,21,13,limit?green:light,serial);
                Txt(item.Name,tx,ty-30,tw,30,23,light,bold);
                Txt(item.Detail,tx,ty+2,tw,23,16,wash,compact);
                Segments(tx,ty+34,tw,6,item.Max,level,yellow,A(wash,.3f));
                if(limit){Stamp("FITTED",rx+cw-132,ty-22,115,45,green);continue;}
                Button(rx+cw-137,ty-24,122,46,open?Cash(cost):"Cut "+item.Open,()=>{
                    if(game.Improve(id)){Effect("buy");Save();Notify(item.Name+"   /   Level "+game.Upgrades[id],"mint");}
                },!open?"lock":null,buy,false,buy,18);
            }
            Icon("wrench",x+9,y+h+19,23,yellow);
            Txt(total+" / "+possible+" levels fitted    /    Upgrades follow your crew to every claim.",x+47,y+h+9,w-332,42,17,sand,compact);
            PageArrows(x+w-7-215,y+h+10,modPage,3,v=>modPage=v);
        }
    }
}
