using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        void OpenPlant(){Open(Page.Journal);ledgerTab=2;}
        bool CanDrawStock => game.RunStock || (game.StockAvailable && OnSite && !routing && rams==null && hand==null);
        void ToggleStock()
        {
            if(!CanDrawStock||!game.SelectStock())return;
            if(page==Page.Journal)ClosePanel();
            Notify(!game.RunStock?"Digging resumed":game.TakingStock?"Washing the stockpile":"Finishing this pass before washing stock");
            Save();
        }
        void SetBypass(int value)
        {
            if(game.AdjustValve(value)){Effect("ratchet");Save();}
        }
        void DialFace(int index,float leftX,float topY,float width,float size,double fraction,string value,string title,bool covered=false)
        {
            float x=leftX+(width-size)*.5f;
            Print("Gauge"+index,x,topY,size,size,Color.white);
            var before=GUI.matrix;
            var center=Pixel(R(x+.5f*size,topY+.5f*size,0,0)).position;
            GUIUtility.RotateAroundPivot(Lerp(-129.6f,129.6f,(float)fraction),center);
            Print("GaugeNeedle",x,topY,size,size,Color.white);
            GUI.matrix=before;
            Print("GaugeGlass",x,topY,size,size,Color.white);
            if(covered)
            {
                Fill(x+.065f*size,topY+.065f*size,.87f*size,.87f*size,Paint(0x181d1b,.98f),size*.45f);
                Icon("pan",x+size*.34f,topY+size*.24f,size*.32f,gray);
                Center("HAND PAN",x,topY+.56f*size,size,33,18,gray,block);
            }
            float below=topY+size+5;
            Fill(leftX+6,below,width-12,53,Paint(0x101412),2);
            Frame(leftX+6,below,width-12,53,A(sand,.21f),1,1);
            Center(value,leftX+9,below+1,width-18,29,20,covered?gray:green,serial);
            Center(title,leftX+8,below+27,width-16,22,14,gray,compact);
        }
        void Switchboard(float x,float y,float w,float h)
        {
            float leftW=w*.587f,inside=x+18,span=leftW-36;
            Steel(x,y,leftW,h,true);
            var plant=Plants[game.Plant];
            bool valve=game.HasValve;
            Icon("dial",inside+2,y+11,30,yellow);
            Txt(plant.Name.ToUpperInvariant(),inside+42,y+5,span-214,43,25,sand,block);
            Icon(forecasts[(int)game.Weather],x+leftW-170,y+14,22,sand);
            Scribe(Weather[(int)game.Weather].ToUpperInvariant(),x+leftW-138,y+14,88,sand,15);
            Fill(x+leftW-53,y+15,18,18,coal,9);
            Fill(x+leftW-50,y+18,12,12,!game.AutoWork&&game.Hands==0?dim:game.Service>0?orange:green,7);
            Rule(inside,y+49,span,cutline);
            double ratio=game.CutRate/game.Flow;
            float d=Min(span/3-6,h-352);
            float a=y+58;
            DialFace(0,inside,a,span/3,d,game.Slurry/8,valve?N(game.Slurry,"0.0")+" : 1":"Manual","Water / gravel",!valve);
            DialFace(1,inside+span/3,a,span/3,d,game.Recovery,Percent(game.Recovery),"Gold recovery");
            DialFace(2,inside+span*2/3,a,span/3,d,ratio*.5,Percent(ratio),"Dig / wash capacity");
            float b=a+d+73,k=inside+104,u=span-104,cell=u/3;
            Scribe("FEED",inside+7,b+9,87,sand);
            for(int i=0;i<3;i++){
                var mode=(Feed)i;
                Button(k+cell*i,b,cell-6,41,mode.ToString(),()=>{game.Feed=mode;Save();},
                    null,false,mode==game.Feed,true,18);
            }
            b+=56;
            Scribe("WATER",inside+7,b+10,87,sand);
            Button(k,b,51,43,"−",()=>SetBypass(game.Valve-1),null,false,false,valve&&game.Valve> -Operation.ValveTravel,25);
            float bar=u-252;
            Fill(k+58,b,bar,45,coal);
            if(valve){
                int travel=Operation.ValveTravel;
                float step=(bar-22)/(2*travel);
                for(int i=-travel;i<=travel;i++){
                    float tick=k+69+(i+travel)*step;
                    Fill(tick-1.1f,b+26,2.2f,i==0?14:7,i==game.BalancedValve?green:gray);
                    if(i==game.Valve)Fill(tick-2.4f,b+23,4.8f,18,yellow);
                }
                Center(Percent(game.Gate),k+58,b,bar,24,17,sand,serial);
            }else Center("No valve",k+58,b,bar,43,17,gray,demi);
            Button(k+bar+65,b,51,43,"+",()=>SetBypass(game.Valve+1),null,false,false,valve&&game.Valve<Operation.ValveTravel,24);
            Button(k+bar+124,b,122,43,"Balance",()=>SetBypass(game.BalancedValve),"valve",false,false,valve,17);
            float caption=b+62,baseline=y+h-63;
            Rule(inside,caption-7,span,cutline);
            bool high=game.Slurry>4.42,low=game.Slurry<3.58;
            string tip=!valve?"Fit a stream sluice to adjust water flow.":
                high?"Water is carrying fine gold past the mats. Ease the valve back.":
                low?"Gravel is packing the mats. Add water or slow the feed.":
                "Flow is balanced. Check again when the weather or feed changes.";
            Icon(!valve?"lock":high||low?"beacon":"check",inside+5,caption+5,22,!valve?gray:high||low?orange:green);
            Txt(tip,inside+38,caption,span-44,baseline-caption-2,17,sand,demi,TextAnchor.MiddleLeft,true);
            Button(inside+4,baseline,span-8,46,"Return to shift",ClosePanel,"left",true);

            float rx=x+leftW+16,rw=w-leftW-16;
            PageLeaf(rx,y,rw,h,true);
            float l=rx+34,t=y+14,body=rw-52;
            Scribe("WASH LINE    /    "+(game.Plant+1).ToString("00"),l,t,body-88,olive,14);
            End("D"+game.Day+" / 7",l+body-98,t,98,22,14,pencil,serial);
            string label=game.TakingStock?"RUNNING STOCK":game.RunStock?"DRAIN QUEUED":game.IsCover?"STRIPPING COVER":
                ratio>1?"PLANT LIMITED":"DIG LIMITED";
            Txt(label,l,t+25,body-129,44,27,game.RunStock?stamp:ratio>1?oxidized:lead,block);
            Chart(game.Plant<2?plant.Model:"Wash"+game.Plant.ToString("00"),l+body-121,t+20,123,65,Color.white);
            float rows=t+87,rowHeight=(h-317)/4;
            Rule(l,rows,body,olive,2);
            void Reading(int row,string text,string value)
            {
                float y1=rows+row*rowHeight;
                if(row%2==0)Fill(l,y1+1,body,rowHeight,A(olive,.053f));
                Txt(text,l+5,y1,body*.44f,rowHeight,17,pencil,bold);
                End(value,l+body*.44f,y1,body*.56f-6,rowHeight,16,lead,serial);
                Rule(l,y1+rowHeight,body,A(olive,.36f));
            }
            Reading(0,"Dig capacity",Volume(game.CutRate*game.Throttle*60)+"/min");
            Reading(1,"Wash capacity",Volume(game.Flow*game.Throttle*60)+"/min");
            Reading(2,"Running cost",N(100*game.RunningRate,"0.0")+"% of sales");
            Reading(3,"Spilled / left",Volume(game.Lost));
            float q=rows+rowHeight*4+17;
            Scribe("STOCKPILE",l,q,121,olive);
            End(Volume(game.Material)+" / "+Volume(game.StockLimit),l+113,q,body-113,23,15,lead,serial);
            Segments(l,q+32,body,13,35,FloorToInt(35*Clamp01((float)(game.Material/game.StockLimit))),ratio>1?oxidized:stamp,A(pencil,.21f),2);
            string help=game.RunStock?"The plant will work through the pile. Digging restarts when it is clear.":
                !valve||game.Tool==0?"Fit a shovel and a sluice to work through a stockpile.":
                game.Material<1e-8?"Extra gravel collects here when the wash plant falls behind.":
                rams!=null?"Switch to the assisted cycle before running stock.":
                !game.AutoWork||!OnSite?"Start work at this cut to run the stockpile.":
                game.Service>0?"Wait for the repair to finish before running stock.":
                "Finish this pass, then wash the pile. Moving to another claim leaves it behind.";
            Txt(help,l,q+58,body,baseline-q-62,17,pencil,demi,TextAnchor.UpperLeft,true);
            Button(l,baseline,body,46,game.RunStock?"Cancel stockpile run":"Wash stockpile",ToggleStock,"intake",false,game.RunStock,CanDrawStock,18);
        }
    }
}
