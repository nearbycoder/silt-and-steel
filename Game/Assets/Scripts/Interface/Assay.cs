using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        static readonly int[] digits={63,6,91,79,102,109,125,7,127,111};
        AssayPour pour;
        float ReadFraction=>pour.Reading;
        bool Balanced=>titleClock>=2.04f&&ReadFraction==1;
        bool Kilos=>game.Gold>=9999.995;
        int Places=>Kilos&&game.Gold<999999.5?3:2;
        int ScaleNumber=>(int)Math.Round(ReadFraction*game.Gold*(Kilos?Places==3?1:.1:100),MidpointRounding.AwayFromZero);
        void ShowReading()
        {
            display.Prop("Kilo",Kilos);
            display.Prop("Milli",Places==3);
            display.Prop("Decimal",Places==2);
            int value=ScaleNumber;
            for(int i=5;i>=0;i--)
            {
                int code=i<5-Places&&value==0?0:digits[value%10];
                for(int b=0;b<7;b++)display.Prop("LED"+i+b,(code&(1<<b))!=0);
                value/=10;
            }
        }
        void ReceiptLine(string labelText,string value,float x,float y,float w,Color c)
        {
            Txt(labelText,x,y,w*.57f,27,17,pencil,demi);
            End(value,x+w*.57f,y,w*.43f,27,17,c,serial);
        }
        void Weigh()
        {
            float height=Min(651,H-30),y=(H-height)*.5f;
            float x=W*.506f,w=Min(W*.466f,602);
            float fraction=ReadFraction;
            bool done=Balanced;
            double grams=game.Gold*fraction;
            Image(fadeDown,edgeX,edgeY+fullH*.59f,fullW,fullH*.41f,Paint(0x03090a,.956f));
            Image(fadeDown,edgeX,edgeY+fullH*.45f,fullW,fullH*.55f,Paint(0x0b1110,.58f));
            var saved=GUI.matrix;
            GUIUtility.RotateAroundPivot(180,Pixel(R(W*.5f,H*.5f,0,0)).position);
            Image(fadeDown,edgeX,edgeY+fullH*.56f,fullW,fullH*.44f,Paint(0x0a110f,.92f));
            GUI.matrix=saved;
            float sx=W*.049f;
            float right=W*.463f;
            Icon("mark",right-351,y+7,35,Color.white);
            End("WEEK  "+game.Week.ToString("00")+"   /   7 SHIFTS COMPLETE",right-316,y+8,316,35,16,yellow,serial);
            End("THE WEIGH-IN",right-397,y+43,397,79,61,sand,block);
            string reading=Places==3?N(ScaleNumber/1000d,"#,##0.000"):N(ScaleNumber/100d,"#,##0.00");
            Txt(reading+(Kilos?" kg":" g"),sx,y+height-117,W*.424f,65,56,yellow,block);
            Txt(N(grams/Oz,"#,##0.000")+" troy oz   /   "+Sites[game.Face].Name,sx,y+height-48,W*.413f,38,21,sand,bold);

            // Carbon copy, clipped to the same scale ticket the player files in the ledger.
            Steel(x,y,w,height,true,true);
            float topY=y+22,leftX=x+17,inner=w-34,paperH=height-118;
            Fill(leftX-6,topY-7,inner+12,12,Paint(0x030706),4);
            Print("Pulp",leftX,topY,inner,paperH,Color.white);
            Print("Pinked",leftX,topY+paperH-2,inner,12,Paint(0xe4dece));
            float l=leftX+22,u=inner-44;
            Scribe("GANNET ASSAY OFFICE",l,topY+9,u*.58f,olive,15);
            End("WK-"+game.Week.ToString("0000")+"   /   C"+(game.Face+1).ToString("00"),l+u*.58f,topY+9,u*.42f,21,13,pencil,serial);
            Txt("SETTLEMENT",l,topY+29,u*.62f,49,31,lead,block);
            Print("Serial",l+u-116,topY+40,116,28,lead);
            Rule(l,topY+81,u,lead,2);
            Scribe("DAILY GOLD",l,topY+88,u*.47f,pencil,13);
            End(Volume(game.WeekVolume)+" washed",l+u*.47f,topY+88,u*.53f,21,15,pencil,demi);
            double peak=.00001;
            foreach(double n in game.Daily)peak=Math.Max(peak,n);
            float bottom=topY+paperH-306;
            float available=bottom-topY-127;
            for(int i=0;i<7;i++)
            {
                float col=u/7,px=l+i*col;
                float bar=(float)(game.Daily[i]/peak)*available*fraction;
                Fill(px+6,bottom-available,col-12,available,A(pencil,.108f));
                Fill(px+6,bottom-bar,col-12,bar,brass);
                Rule(px+6,bottom-bar,col-12,oxidized,1.6f);
                Center("D"+(i+1),px,bottom+2,col,22,13,pencil,serial);
            }
            Rule(l,bottom,u,pencil);
            Broken(l,bottom+32,u,A(pencil,.74f));
            ReceiptLine("Gold    /    "+MoneyExact(game.Price)+" per g",MoneyExact(game.Gross*fraction),l,bottom+41,u,lead);
            ReceiptLine("Crew shares",(game.Wages>0?"− ":"")+MoneyExact(game.Wages*fraction),l,bottom+74,u,oxidized);
            ReceiptLine("Fuel and parts",(game.Expenses>0?"− ":"")+MoneyExact(game.Expenses*fraction),l,bottom+107,u,oxidized);
            ReceiptLine(Operation.Jobs[game.Contract]+" bonus",game.ContractMet?"+ "+Cash(game.ContractPrize):"Unmet",l,bottom+140,u,game.ContractMet?stamp:pencil);
            Rule(l,bottom+178,u,lead,2);Rule(l,bottom+182,u,A(pencil,.67f));
            Txt("TAKE HOME",l,bottom+189,149,49,25,lead,block);
            End(MoneyExact((game.Payable+(game.ContractMet?game.ContractPrize:0))*fraction),l+146,bottom+183,u-146,58,36,stamp,block);
            string status=game.Won?"Free mining":game.Ready?"Cut "+(game.Marks+1)+" certified   /   "+Cuts[game.Cut]:game.Lease<game.Current?"Buy the "+Sites[game.Current].Name+" permit":"Cut carries over   /   "+Percent(game.Progress)+" complete";
            Fill(l,bottom+246,u,39,A(game.Ready?stamp:brass,.142f));
            Icon(game.Ready?"badge":"flag",l+9,bottom+254,21,game.Ready?stamp:oxidized);
            Txt(status,l+42,bottom+245,u-53,39,17,lead,bold);
            Button(leftX,y+height-73,inner,54,done?"BANK THE GOLD":"WEIGHING…",Settle,"weigh",true,false,done,21);
        }
        void Credits()
        {
            float x=Max(42,W*.06f),border=Max(0,(fullH-fullW/2.27f)*.5f);
            Fill(edgeX,edgeY,fullW,border,coal);
            Fill(edgeX,edgeY+fullH-border,fullW,border,coal);
            float low=Min(H-18,edgeY+fullH-border-20);
            Image(fadeDown,edgeX,low-208,fullW,229,A(coal,.846f));
            Image(fadeDown,edgeX,low-134,fullW,153,A(coal,.643f));
            var first=game.Register[0];
            var signed=game.ClosingTotals;
            string title,eyebrow,line;
            int people=game.ClosingCrew;
            switch(cutAway)
            {
                case 0:
                    title="ALDER BEND";eyebrow="01    /    THE FIRST PAN";
                    line=first!=null&&first.Week>0?"First certificate   /   Week "+first.Week+"    •    "+Mass(first.Grams)+" of gold":
                        "The inside bend of the Gannet River";
                    break;
                case 1:
                    title="CROWN DIVIDE";eyebrow="02    /    THE LAST CUT";
                    line="64 cuts restored across all 16 claims";break;
                case 2:
                    title=people==0?"THE PROSPECTOR":"THE GANNET CREW";
                    eyebrow="03    /    END OF SHIFT";
                    line=people==0?"One miner, from the creek to the divide":people+(people==1?" hire":" hires")+"    /    "+signed.Contracts+(signed.Contracts==1?" contract fulfilled":" contracts fulfilled");
                    break;
                default:
                    title="BASIN RESTORED";eyebrow="04    /    FINAL WEIGH-IN";
                    line=Mass(signed.TotalGold)+" recovered    /    "+N(signed.Hours,"0.00")+" hours at the claim";break;
            }
            float alpha=Clamp01(leader*1.23f);
            Rule(x,low-133,46,A(yellow,alpha),3);
            Scribe(eyebrow,x,low-122,462,A(yellow,alpha),16);
            Txt(title,x-2,low-104,571,74,56,A(sand,alpha),block);
            Txt(line,x,low-38,634,37,21,A(sand,alpha),demi);
            Dim(A(Paint(0x0a0f0e),1-leader));
            Button(W-x-157,low-48,157,48,"Skip film",EndFilm,"playon",false,false,true,18);
        }
        void Win()
        {
            if(Rolling){Credits();return;}
            Dim(A(coal,.73f));
            float w=Min(985,W-63),h=Min(524,H-104),x=(W-w)*.5f,y=(H-h-74)*.5f;
            Fill(x+5,y+5,w,h,A(coal,.38f));
            PageLeaf(x,y,w,h);
            Print("Contours",x+1,y+1,w-2,h-2,A(olive,.196f));
            Print("BankBorder",x+9,y+8,w-18,h-16,A(olive,.97f));
            float l=x+64,u=w-128,r=x+w-64;
            float col=u-295;
            Icon("mark",l+1,y+61,47,Color.white);
            Scribe("G A N N E T   /   L A N D   O F F I C E",l+64,y+58,col-79,olive,15);
            Scribe("CERTIFICATE OF RECLAMATION",l+64,y+84,col-79,pencil,14);
            Txt("BASIN RESTORED",l-2,y+122,col,86,69,lead,block);
            Rule(l,y+218,col-21,olive,2.1f);Rule(l,y+222,col-21,A(olive,.7f));
            Txt("All 64 cuts certified across 16 claims.",l,y+237,col-20,37,26,olive,bold);
            Txt("From Alder Bend to Crown Divide",l,y+276,col-20,33,21,pencil,demi);
            var signed=game.ClosingTotals;
            var lastRecord=game.Register[game.Register.Length-1];
            int week=lastRecord!=null&&lastRecord.Week>0?lastRecord.Week:Max(1,game.Week-1);
            End("REG.  GB–"+game.Seed+"   /   WEEK "+week,r-271,y+58,271,27,14,olive,serial);
            Print("Plate15",r-263,y+98,261,104,Color.white);
            Print("Serial",r-253,y+234,81,26,A(lead,.77f));
            Scribe("LOT  16",r-245,y+267,95,olive,13);
            Emboss(r-155,y+189,144,A(oxidized,.893f),-13);
            float bottom=y+h-183;
            Rule(l,bottom,u,A(olive,.78f),1.5f);
            string[] fields={"GOLD SOLD","HOURS","CREW","CONTRACTS","CACHES"};
            string[] amounts={Mass(signed.TotalGold),N(signed.Hours,"0.00"),N(game.ClosingCrew),N(signed.Contracts),signed.Finds+" / 24"};
            float[] stops={0,.298f,.508f,.631f,.822f,1};
            for(int i=0;i<fields.Length;i++)
            {
                float px=l+stops[i]*u,width=u*(stops[i+1]-stops[i]);
                if(i!=0)Fill(px-15,bottom+14,1.2f,64,A(olive,.32f));
                Scribe(fields[i],px,bottom+11,width-19,pencil,14);
                Txt(amounts[i],px,bottom+32,width-19,49,32,lead,block);
            }
            Rule(l,bottom+88,u,A(olive,.63f));
            Txt("Your claims stay open for free mining.",l,bottom+92,u,39,19,olive,demi);
            float key=y+h+17;
            Button(x,key,237,54,"Replay film",RollEnding,"playon");
            Button(x+248,key,244,54,"Claim book",()=>{Open(Page.Journal);ledgerTab=3;PickFolio(Sites.Length-1);},"book");
            Button(x+w-325,key,325,54,"KEEP MINING",ClosePanel,"pick",true,false,true,22);
        }
    }
}
