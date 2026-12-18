using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        int ledgerTab,historyPage;
        static readonly string[] forecasts={"sun","rain","heat","mist","frost","wind"};
        void Journal()
        {
            Print("Canvas",bx,by,bw,bh,Color.white);
            Frame(bx+8,by+7,bw-16,bh-15,A(paper,.47f),1.5f,3);
            Steel(bx+2,by+1,bw-4,71,false,true);
            DeskHeading("Shift log","book","F O R E M A N");
            StockTabLedger(0,"This week","clock");
            StockTabLedger(1,"Weigh-ins","slip");
            StockTabLedger(2,"Wash plant","valve");
            StockTabLedger(3,"Claim book","badge");
            Till();
            float x=bx+19,w=bw-38,y=by+81,h=bh-101;
            if(ledgerTab==1){History(x,y,w,h);return;}
            if(ledgerTab==2){Switchboard(x,y,w,h);return;}
            if(ledgerTab==3){ClaimBook(x,y,w,h);return;}
            float side=(w-10)*.5f,fold=x+side;
            PageLeaf(x,y,side,h);PageLeaf(fold+10,y,side,h);
            for(int j=0;j<7;j++){
                float py=y+h*(j+.5f)/7;
                for(int k=-1;k<=1;k+=2)Fill(fold+k*21+1,py-5,9,10,A(lead,.86f),5);
                for(int i=-1;i<=1;i+=2){
                    Fill(fold-17,py+i*2,44,3,india,1);
                    Rule(fold-16,py+i*2,42,paper,1.5f);
                }
            }
            WeekNotes(x+21,y+15,side-58,h-30);
            Readings(fold+47,y+15,side-58,h-30);
        }
        void StockTabLedger(int index,string line,string icon)
        {
            float width=(bw-506)/4;
            var r=R(bx+201+index*width,by+11,width-3,48);
            bool on=ledgerTab==index,hot=!touch&&r.Contains(pointer);
            if(on)Print("File",r.x,r.y,r.width,r.height+6,Color.white);
            else if(hot)Fill(r.x,r.y,r.width,r.height+6,A(sand,.08f));
            if(on)Rule(r.x,r.y,r.width,brass,4);
            Icon(icon,r.x+10,r.y+14,22,on?lead:gray);
            Txt(line,r.x+40,r.y+2,r.width-47,r.height,19,on?lead:sand,bold);
            HitBox(r,()=>{
                if(index==3&&ledgerTab!=3)PickFolio(Min(Sites.Length-1,Max(0,game.Marks-1)/Benches));
                ledgerTab=index;historyPage=0;
            });
        }
        void WeekNotes(float x,float y,float w,float h)
        {
            Scribe("WEEK  "+game.Week.ToString("00")+"    /    "+Seasons[game.Season].ToUpperInvariant(),x,y,w-100,olive,15);
            End("DAY "+game.Day+" OF 7",x+w-101,y,101,22,14,oxidized,serial);
            Txt("WEIGH-IN ON DAY 7",x,y+24,w-135,47,30,lead,block);
            End(N((1-game.WeekFraction)*game.DayLength*7/60,"0.0")+" min left",x+w-147,y+31,147,34,19,olive,bold);
            Rule(x,y+77,w,olive,2);
            for(int i=0;i<7;i++)
            {
                float col=w/7,tx=x+i*col;
                var sky=game.Forecast(i+1-game.Day);
                bool today=game.Day==i+1;
                var c=today?paper:lead;
                if(today)Fill(tx,y+82,col,89,olive);
                else if(i>0)Fill(tx,y+83,1,84,A(olive,.24f));
                Center("D"+(i+1),tx,y+85,col,20,14,c,serial);
                Icon(forecasts[(int)sky],tx+(col-27)/2,y+108,27,today?yellow:olive);
                Center(Weather[(int)sky],tx+3,y+138,col-6,28,15,c,demi);
            }
            Rule(x,y+175,w,A(olive,.57f));
            float contract=y+194,dispatch=contract+(h-206)*.51f;
            Scribe("WEEKLY CONTRACT",x,contract,w*.61f,olive,14);
            End("+ "+Cash(game.ContractPrize),x+w*.61f,contract,w*.39f,23,15,olive,serial);
            Txt(Operation.Jobs[game.Contract],x,contract+25,w*.44f,33,22,lead,bold);
            End(JobProgress(),x+w*.44f,contract+25,w*.56f,33,16,pencil,serial);
            if(game.Contract==5)
            {
                Icon("lock",x,contract+68,17,oxidized);
                Txt("Result sealed until the weigh-in",x+26,contract+63,w-32,25,16,oxidized,demi);
            }else
            {
                Segments(x,contract+72,w,9,34,FloorToInt(34*Clamp01((float)(game.ContractValue/game.ContractTarget))),stamp,A(pencil,.2f),2);
            }
            Broken(x,dispatch-19,w,A(pencil,.68f));
            Scribe("DAILY DISPATCH",x,dispatch,w*.51f,olive,14);
            End("+4 RICH LOADS",x+w*.51f,dispatch,w*.49f,22,14,olive,serial);
            Txt(Operation.Briefs[game.Brief],x,dispatch+25,w*.58f,33,22,lead,bold);
            End(game.BriefMet?"COMPLETE":Percent(Math.Min(1,game.BriefValue/game.BriefTarget)),x+w*.58f,dispatch+24,w*.42f,33,16,game.BriefMet?stamp:oxidized,serial);
            string[] help={"Time "+N(game.BriefTarget)+" passes inside the green band.","Work "+CeilToInt((float)game.BriefTarget)+" s at 72% condition or better on steady or careful feed.",
                "Wash "+Volume(game.BriefTarget)+" of pay gravel today.","Sample a flag or open a cache today."};
            Txt(help[game.Brief],x,dispatch+62,w,54,17,pencil,demi,TextAnchor.UpperLeft,true);
            Segments(x,y+h-11,w,9,34,FloorToInt(34*Clamp01((float)(game.BriefValue/game.BriefTarget))),stamp,A(pencil,.2f),2);
        }
        void Readings(float x,float y,float w,float h)
        {
            Scribe("PLANT READINGS",x,y,224,olive,14);
            Txt(Sites[game.Face].Name.ToUpperInvariant(),x,y+23,w-130,48,32,lead,block);
            Stamp("CUT  "+Min(game.Marks+1,64).ToString("00"),x+w-107,y+9,106,46,oxidized,-6);
            Rule(x,y+77,w,olive,2);
            var rows=new (string name,string value)[]{
                ("Current task",game.IsCover?"Stripping cover":game.Flow<game.CutRate?"Wash limited":"Dig limited"),
                ("Dig capacity",Volume(game.CutRate*game.Throttle*60)+"/min"),
                ("Wash capacity",Volume(game.Flow*game.Throttle*60)+"/min"),
                ("Recovery",Percent(game.Recovery)),
                ("Stockpile",Volume(game.Material)),
                ("Spilled or left behind",Volume(game.Lost)),
                ("Washed this week",Volume(game.WeekVolume)),
                ("Equipment condition",Percent(game.Condition)),
                ("Gold price",MoneyExact(game.Price)+" / g"),
                ("Lifetime recovery",Mass(game.TotalGold)),
                ("Certified cuts",game.Marks+" / 64")
            };
            float line=(h-85)/rows.Length;
            for(int i=0;i<rows.Length;i++)
            {
                float at=y+85+line*i;
                if(i%2==0)Fill(x,at,w,line,A(olive,.051f));
                Txt(rows[i].name,x+6,at,w*.48f-6,line,18,pencil,demi);
                End(rows[i].value,x+w*.479f,at,w*.521f-6,line,16,i==0?oxidized:lead,serial);
                Rule(x,at+line,w,A(olive,.27f));
            }
        }
        string JobProgress()
        {
            if(game.Contract==2)return Volume(game.ContractValue)+" / "+Volume(game.ContractTarget);
            if(game.Contract==5)return "Goal   "+Mass(game.ContractTarget);
            return N(Floor((float)game.ContractValue))+" / "+N(Ceil((float)game.ContractTarget))+(game.Contract==1?" s":"");
        }
        void History(float x,float y,float w,float h)
        {
            int count=Min(game.Journal.Length,game.Week-1),pages=Max(1,(count+5)/6);
            historyPage=Clamp(historyPage,0,pages-1);
            PageLeaf(x,y,w,h,true);
            x+=36;w-=57;y+=15;
            Scribe("GANNET  /  ASSAY LEDGER",x,y,335,olive,15);
            End("LAST "+game.Journal.Length+" WEEKS   /   "+N(game.Hours,"0.0")+" HRS   /   "+game.Contracts+" CONTRACTS",x+w-551,y,551,23,14,pencil,serial);
            string[] keys={"WK","CLAIM","PAY GRAVEL","GOLD","COSTS","BONUS","BANKED"};
            float[] stops={0,.064f,.24f,.385f,.51f,.676f,.793f,1};
            Fill(x,y+42,w,35,olive);
            float line=(h-178)/6;
            for(int col=0;col<keys.Length;col++){
                float a=x+stops[col]*w,ww=(stops[col+1]-stops[col])*w;
                Txt(keys[col],a+9,y+42,ww-18,35,14,paper,serial,col<2?TextAnchor.MiddleLeft:TextAnchor.MiddleRight);
                if(col>0)Fill(a,y+77,1,line*6,A(olive,.34f));
            }
            for(int i=0;i<6;i++)
            {
                int backIndex=historyPage*6+i;
                float ry=y+77+i*line;
                if(i%2==0)Fill(x,ry,w,line,A(olive,.064f));
                Rule(x,ry+line,w,A(olive,.34f));
                if(backIndex>=count)continue;
                Ticket entry=game.Journal[(game.Week-backIndex-2)%game.Journal.Length];
                if(entry==null||entry.Week==0)continue;
                string[] cells={entry.Week.ToString("00"),Sites[entry.Claim].Name,Volume(entry.Volume),Mass(entry.Grams),
                    MoneyExact(entry.Wages+entry.Expenses),MoneyExact(entry.Bonus),MoneyExact(entry.Net)};
                for(int j=0;j<cells.Length;j++){
                    float a=x+stops[j]*w,ww=(stops[j+1]-stops[j])*w;
                    Txt(cells[j],a+9,ry,ww-18,line,j==1?18:16,j==3?oxidized:j==6?stamp:lead,j==1?bold:serial,j<2?TextAnchor.MiddleLeft:TextAnchor.MiddleRight);
                }
            }
            if(count==0)
            {
                Fill(x+w*.19f,y+100+line,w*.62f,line*2,A(paper,.99f));
                Center("Your first receipt posts after day 7.",x+w*.19f,y+100+line,w*.62f,line*2,23,olive,bold);
            }
            float b=y+h-85;
            Scribe("GOLD SOLD   "+Mass(game.TotalGold),x,b+12,w*.51f,olive,16);
            if(pages>1){
                Fill(x+w-233,b-2,233,56,lead);
                PageArrows(x+w-224,b+3,historyPage,pages,v=>historyPage=v);
            }else Stamp("FILED",x+w-118,b+2,105,42,olive);
        }
    }
}
