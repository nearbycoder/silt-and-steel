using UnityEngine;
using static UnityEngine.Mathf;
namespace Silt
{
    public partial class ClaimGame
    {
        void WashBoard()
        {
            int step=hand.Stage;
            bool spill=hand.TooSteep&&step!=3;
            Image(fadeTop,edgeX,edgeY,fullW,123-edgeY,Paint(0x050806,.61f));
            WeekPlate();GoldPlate();
            Print("Tag",W*.5f-117,20,234,47,Paint(0x111a18,.86f));
            Icon("pan",W*.5f-94,29,29,yellow);
            Center("HAND PANNING",W*.5f-59,21,154,42,22,sand,block);

            float x=21,y=121,w=255;
            PageLeaf(x,y,w,264);
            Scribe("WASH   /   "+(Min(2,step)+1).ToString("00")+" OF 03",x+18,y+11,204,oxidized,14);
            Bolt(x+w-17,y+17);
            Rule(x+17,y+39,w-34,A(lead,.5f));
            string title=step==0?"LOOSEN GRAVEL":step==1?"WASH OFF GRAVEL":step==2?"CHECK THE GOLD":"JAR SEALED";
            Txt(title,x+17,y+43,w-31,42,26,lead,block);
            Print("Wash"+Min(2,step),x+18,y+88,219,87,Color.white);
            string line1=step switch {
                0=>touch?"Drag across the pan.":"Drag sideways or use A and D.",
                1=>touch?"Slide up to tip the pan.":"Slide up or hold W to tip.",
                2=>"Keep the rim level.",
                _=>"Concentrate stays sealed"
            };
            string line2=step switch {
                0=>"Rock left and right.",
                1=>"Hold the needle in green.",
                2=>"Seal this pan for day seven.",
                _=>"until the weekly weigh-in."
            };
            Txt(line1,x+17,y+183,221,25,18,lead,bold);
            Txt(line2,x+17,y+207,221,25,17,pencil,demi);
            float progress=step==0?hand.Stirred:step==1?hand.Washed:1;
            Fill(x+17,y+242,221,6,A(lead,.21f));
            Fill(x+17,y+242,221*progress,6,stamp);
            for(int k=1;k<10;k++)Fill(x+17+k*22.1f,y+241,1,8,paper);

            x=W-246;y=110;w=225;
            Steel(x,y,w,236,true);
            Center("RIM ANGLE",x+13,y+10,w-26,23,14,gray,serial);
            float push=Clamp01(hand.Grip.y);
            int angle=RoundToInt(5+push*22+Min(0,hand.Grip.y)*17);
            Print("TiltDial",x+55,y+30,115,115,Color.white);
            var before=GUI.matrix;
            var origin=Pixel(R(x+112.5f,y+87.5f,0,0)).position;
            GUIUtility.RotateAroundPivot(Lerp(-128,128,(angle+12)/39f),origin);
            Print("TiltHand",x+55,y+30,115,115,Color.white);
            GUI.matrix=before;
            Center(angle+"°",x+76,y+95,73,31,22,spill?orange:sand,block);
            Fill(x+18,y+148,189,9,A(sand,.2f));
            Fill(x+96,y+148,74,9,green);
            Fill(x+171,y+148,36,9,orange);
            Fill(x+16+189*push,y+144,4,17,sand);
            Row("Gravel out",Percent(hand.Washed),x+19,y+168,187,green,17);
            Row("Gold kept",Percent(hand.Kept),x+19,y+195,187,hand.Kept>.9f?yellow:orange,17);
            if(spill)
            {
                Print("Tag",x,y+246,w,46,Paint(0xac411f));
                Center("LEVEL THE PAN",x,y+247,w,43,20,sand,block);
            }
            float mid=W*.5f;
            string help=hand.Guiding?"Assisting   /   Move to take over":step==2?"Ready for the jar":
                step==3?"Taking another scoop":touch?"Tap below to assist this step":"Press Space to assist this step";
            CenterHint(help,H-148);
            BottomBar();
        }
    }
}
