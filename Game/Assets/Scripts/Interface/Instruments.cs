using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;
namespace Silt
{
    public partial class ClaimGame
    {
        // All headings are relative to the live camera. North on the strip matches
        // the survey map, including when the excavator house turns under the cab.
        static readonly string[] compass={"N","NE","E","SE","S","SW","W","NW"};
        void Bearings()
        {
            float mid=W*.5f;
            float amount=eye.transform.eulerAngles.y;
            int here=Nearest;
            string place=here>=0?Sites[here].Name:Valley.Bank(pos.x,pos.z)<0?"Gannet River":"Gannet Basin";
            float size=280;
            Image(fadeTop,mid-164,edgeY,328,80-edgeY,A(coal,.76f));
            for(int j=-4;j<=36;j++)
            {
                float d=j*11.25f-amount;
                if(Abs(d)>54)continue;
                float x=mid+d*2.56f;
                float alpha=Clamp01((57-Abs(d))*.08f);
                if(j%4==0)Center(compass[(j/4+8)%8],x-18,10,36,18,13,A(sand,alpha),serial);
                Fill(x,29,1.3f,j%4==0?8:4,A(sand,alpha*.86f));
            }
            Rule(mid-size*.5f,37,size,A(sand,.68f));
            Fill(mid-1.5f,26,3,17,yellow);
            Print("Tag",mid-105,43,210,35,Paint(0x171d1b,.86f));
            Center(place.ToUpperInvariant(),mid-96,42,192,35,17,sand,bold);
            HitBox(R(mid-112,10,224,71),()=>Open(Page.Map));
        }

        void WeekPlate()
        {
            float x=20,y=19;
            Steel(x,y,272,82,false,true);
            Icon(game.Weather==Sky.Fair||game.Weather==Sky.Heat?"shift":"cloud",x+15,y+9,27,yellow);
            Txt("WEEK "+game.Week.ToString("00"),x+50,y+5,100,31,20,sand,block);
            End("DAY "+game.Day+" / 7",x+150,y+7,107,28,16,yellow,serial);
            for(int i=0;i<7;i++)
            {
                float a=x+13+i*35.5f;
                bool now=game.Day==i+1,done=game.Day>i+1;
                Fill(a,y+42,32,28,now?yellow:done?Paint(0x52654d):Paint(0x34382f));
                if(done)Icon("check",a+6,y+46,20,paper);
                else Center((i+1).ToString(),a,y+42,32,26,15,now?coal:gray,serial);
                if(now)Fill(a,y+67,32*(float)game.DayFraction,3,Paint(0xffdb87));
                Rule(a,y+42,32,A(sand,.26f));
            }
            HitBox(R(x,y,272,82),()=>Open(Page.Journal));
        }
        void GoldPlate()
        {
            float x=W-386,y=19;
            Steel(x,y,300,70,false,true);
            Scribe("BANK",x+16,y+5,120,gray,13);
            Txt(Cash(game.Money),x+15,y+24,116,39,24,sand,block);
            Fill(x+142,y+10,1,50,cutline);
            Print("Seal",x+153,y+8,42,52,Color.white);
            Scribe("SEALED",x+204,y+9,88,yellow,15);
            Txt("Weigh day 7",x+204,y+31,89,26,16,sand,demi);
            HitBox(R(x,y,300,70),()=>Open(Page.Journal));
            Button(W-75,y,55,70,"",()=>Open(Page.Options),"pause");
        }

        void WorkOrder()
        {
            float x=20,y=114,w=272;
            if(panel){Button(x,y,142,44,"Work order",()=>panel=false,"contract");return;}
            bool need=game.Current>game.Lease,away=game.Face!=game.Current,cover=game.IsCover;
            string goal=game.Won?"Basin restored":game.Ready?"Ready for weigh-in":need?"Buy the next permit":away?"Move to "+Sites[game.Current].Name:cover?"Strip overburden":"Wash pay gravel";
            float h=H<670?119:142;
            PageLeaf(x,y,w,h);
            Fill(x+9,y+9,4,h-18,A(oxidized,.76f));
            Scribe(game.Won?"OPEN CLAIM":"CUT "+(game.Marks+1).ToString("00")+" OF 64",x+23,y+9,192,oxidized);
            Icon("down",x+234,y+10,19,lead);
            HitBox(R(x,y,w,40),()=>panel=true);
            Txt(goal,x+23,y+32,227,31,23,lead,bold);
            string work=game.Ready?"Extra gravel still earns gold":need||away?Sites[game.Current].Name+"   /   "+Cash(Sites[game.Current].Permit):
                cover?Volume(game.CoverMoved)+"  /  "+Volume(game.Cover):Volume(game.BenchVolume)+"  /  "+Volume(game.Target);
            Txt(work,x+23,y+65,235,24,15,pencil,mono);
            float fraction=game.Won?1:Clamp01((float)game.Progress);
            Fill(x+23,y+96,230,6,A(pencil,.32f));
            Fill(x+23,y+96,230*fraction,6,stamp);
            for(int i=1;i<10;i++)Fill(x+23+23*i,y+96,1.2f,6,paper);
            if(H>=670)
            {
                Txt(Weather[(int)game.Weather]+"  /  "+Seasons[game.Season],x+23,y+108,160,27,16,pencil,bold);
                End(CeilToInt(game.DayLength-(float)game.TimeOfDay)+" s",x+177,y+108,75,27,15,lead,serial);
            }
            HitBox(R(x,y+40,w,h-40),()=>Open(need?Page.Market:away?Page.Map:Page.Journal));
        }
        void Instrument(float x,float y,float d,float level,string caption,string label)
        {
            Print("Dial",x,y,d,d,Color.white);
            float a=PI*(.75f+1.5f*Clamp01(level));
            Fill(x+d*(.5f+Cos(a)*.289f)-3.5f,y+d*(.5f+Sin(a)*.289f)-3.5f,7,7,yellow,3.5f);
            Center(caption,x+d*.205f,y+d*.33f,d*.59f,d*.33f,d*.218f,sand,block);
            Center(label,x+d*.231f,y+d*.626f,d*.538f,d*.159f,d*.132f,gray,serial);
        }
        bool PinOn=>!game.TakingStock&&game.Service<=0&&
            (rams==null?cameraMode==2&&game.Phase>=.34&&game.Phase<.845:rams.Full&&rams.Stage>=1&&rams.Stage<=4);
        void PinSight(float x,float y)
        {
            Vector3 delta=pit.FeedOffset(rams!=null);
            var point=new Vector2(delta.x,-delta.z);
            bool over=point.magnitude<=.32f,level=Abs(delta.y)<=.32f;
            bool dumping=rams==null?game.Phase>=.689:rams.Unloading;
            string call;
            if(dumping)call="DISCHARGING";
            else if(rams==null&&game.Phase<.603f)call="APPROACH";
            else if(over&&level)call=rams==null?"ON TARGET":"ALIGNED   /   TIP";
            else if(rams==null)call=pit.Aim>0?"TRIM LEFT":"TRIM RIGHT";
            else if(rams!=null&&rams.Stage==1&&delta.y<-.32f)call="RAISE BOOM";
            else if(Abs(delta.x)>.27f)call=delta.x>0?"SWING LEFT":"SWING RIGHT";
            else if(!level)call=delta.y>0?"LOWER BOOM":"RAISE BOOM";
            else if(rams?.Loader==true)call="TRIM SWING";
            else call=delta.z>0?"REACH IN":"REACH OUT";
            Color bright=Paint(0xaaf2b1),mark=over&&level?bright:yellow;
            float px=x+10,py=y+11;
            Print("PinSight",px,py,92,91,Color.white);
            var d=Vector2.ClampMagnitude(point*22,26.5f);
            Fill(px+31+d.x,py+38+d.y,12,12,Paint(0x07140f),6);
            Fill(px+32.5f+d.x,py+39.5f+d.y,9,9,mark,4.5f);
            float h=py+44-Clamp(delta.y*20,-23,23);
            Fill(px+73,h-3.5f,15,7,Paint(0x0c130f),1);
            Fill(px+74,h-2,13,4,level?bright:yellow,1);
            Scribe("BIN GUIDE",x+112,y+9,125,yellow);
            Txt(N(pit.gravel.Payload)+" kg",x+112,y+31,129,35,24,sand,block);
            Txt(Percent(pit.Ratio)+" in bin",x+112,y+67,128,25,16,green,demi);
            Rule(x+13,y+108,227,cutline);
            Center(call,x+9,y+111,235,37,16,dumping?sand:mark,serial);
        }
        void MachinePlate()
        {
            if(game.Riding)
            {
                float value=Abs(speed)*3.6f;
                Instrument(W-138,104,117,value/Max(12,(float)Rides[game.Ride].Rate*3.6f),N(value),"KM/H");
                return;
            }
            if(!Operating&&game.Service<=0)return;
            float right=W-20,x=right-253,y=103;
            Steel(x,y,253,game.Service>0?104:156);
            if(!PinOn)Instrument(x+9,y+11,91,(float)game.Condition,Percent(game.Condition),"LIFE");
            if(game.Service>0)
            {
                Scribe("REPAIR",x+113,y+17,116,yellow);
                Txt(N(game.Service,"0.0")+" s",x+113,y+39,117,46,26,sand,block);
                return;
            }
            if(game.TakingStock)
            {
                Scribe("STOCKPILE",x+112,y+9,128,yellow);
                Txt(Volume(game.Material),x+112,y+31,129,35,23,sand,block);
                Txt("In wash",x+112,y+67,128,25,16,green,demi);
                Rule(x+13,y+108,227,cutline);
                Center("DIGGING PAUSED",x+8,y+113,237,36,15,gray,serial);
                Button(x,y+164,253,43,"Plant controls",OpenPlant,"valve");
                return;
            }
            if(PinOn)PinSight(x,y);
            else LoadPlate(x,y);
            HitBox(R(x,y,253,156),()=>{if(game.Repair())Notify("Servicing the rig");});
            if(game.RunStock)Button(x,y+164,253,43,"Cancel stockpile run",ToggleStock,"intake");
            else Button(x,y+164,253,43,(rams==null?"Direct control":"Assisted cycle")+(touch?"":"   [G]"),Mode,"hand",false,rams!=null,true,17);
        }
        void LoadPlate(float x,float y)
        {
            Scribe("BUCKET",x+112,y+9,123,yellow);
            Txt(N(pit.gravel.Payload)+" kg",x+112,y+31,129,35,24,sand,block);
            Txt(pit.gravel.Payload>0?Percent(pit.Ratio)+" in bin":"On approach",x+112,y+67,128,25,16,green,demi);
            Rule(x+13,y+108,227,cutline);
            Center(rams==null?"A  /  D     AIM  "+N(pit.Aim,"+0;-0;0")+"°":"SWING  "+N(rams.Yaw)+"°   LIFT  "+N(rams.Boom)+"°",
                x+11,y+111,231,37,15,sand,serial);
        }
        void ShiftBoard()
        {
            Image(fadeTop,edgeX,edgeY,fullW,108-edgeY,Paint(0x050806,.58f));
            WeekPlate();GoldPlate();Bearings();WorkOrder();MachinePlate();
        }
        void FirstShift()
        {
            float x=W*.5f-203,y=H-203;
            PageLeaf(x,y,406,83);
            Frame(x+9,y+9,61,65,A(oxidized,.66f),1.4f,0);
            Icon("pan",x+18,y+19,43,oxidized);
            Txt("YOUR FIRST PAN",x+85,y+7,239,36,21,lead,block);
            Txt("Sift the river gravel. Weigh your gold on day 7.",x+85,y+42,303,29,16,pencil,demi);
            Bolt(x+391,y+14,11);
            HitBox(R(x,y,406,83),Act);
        }
        void PassMeter()
        {
            float x=W*.5f-205,y=H-194;
            Steel(x,y,410,81,false,true);
            if(game.TakingStock){
                Txt("WASHING STOCKPILE",x+19,y+4,216,30,17,sand,bold);
                End(Volume(game.Material)+" left",x+221,y+5,171,28,15,yellow,serial);
                Meter(x+19,y+40,372,18,(float)(game.Material/game.StockLimit),green);
                HitBox(R(x,y,410,81),OpenPlant);
                return;
            }
            float phase=(float)game.Phase;
            float good=(float)game.BalancePoint,span=(float)game.Window;
            string how=game.IsDigging?game.IsCover?"STRIP":"FEED":game.Tool==0?"SWIRL":"TIP";
            string labelText=game.Service>0?"SERVICE":game.Boost?"PERFECT   ×"+N(game.Combo):game.Miss?"MISSED   /   NEXT PASS":how+"   /   TAP IN GREEN";
            Txt(labelText,x+19,y+4,250,30,17,game.Boost?green:game.Miss?orange:sand,bold);
            End(game.Rich>0?"RICH  ×"+N(game.Rich):N(game.Cycles)+(game.Cycles==1?" LOAD":" LOADS"),x+263,y+6,129,28,14,yellow,serial);
            Fill(x+18,y+40,374,26,Paint(0x0e1412));
            Fill(x+18,y+40,374*phase,26,A(yellow,.28f));
            Fill(x+18+374*(good-span),y+40,748*span,26,Paint(0x619968));
            Print("Ruler",x+14,y+27,382,39,Color.white);
            Fill(x+16+374*phase,y+36,4.2f,35,Paint(0xffedcb));
            Fill(x+12+374*phase,y+36,12,4,yellow);
            HitBox(R(x,y,410,81),Act);
        }
    }
}
