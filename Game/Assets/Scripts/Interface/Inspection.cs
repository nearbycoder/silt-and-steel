using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        Turntable inspection;
        Rect inspectionWindow;
        bool depotSurvey;
        void Inspect(Fleet type,int index)
        {
            inspection??=new Turntable(art,fast);
            inspection.Exhibit(type,index);
            browsing[(int)type]=index-game.Owned(type)-1;
            pinch=0;
        }
        void EndInspection()
        {
            inspection?.Dispose();
            inspection=null;
            pinch=0;
        }
        void BrowseInspection(int direction)
        {
            var type=inspection.Type;
            int n=inspection.Number+direction;
            if(n>=0 && n<Catalog(type).Length)Inspect(type,n);
        }
        // These are the same unmodified rates used by the site and the till.
        static string Rating(Fleet type,double rate)
            =>type==Fleet.Ride?N(rate*3.6,"0.#")+" km/h":N(rate*60,"0.###")+" m³/min";
        static string ScaleUnit(float metres)
            =>metres>=1?N(metres,"0.##")+" m":N(metres*100,"0.#")+" cm";

        void InspectionCard()
        {
            DeskHeading("Inspection bay","bench","G A N N E T    /    T R A D I N G   C O.");
            Till();
            Button(bx+334,by+13,191,46,"Back to depot",ClosePanel,"left");
            Rule(bx+16,by+70,bw-32,cutline);
            Fleet type=inspection.Type;
            int number=inspection.Number;
            float x=bx+16,y=by+82,h=bh-99;
            float w=Min((bw-32)*.626f,(h-59)*Turntable.Aspect);
            float viewH=w/Turntable.Aspect;
            float sty=y+(h-viewH-57)*.5f;
            inspectionWindow=R(x,sty,w,viewH);
            Print("Blueprint",x,y,w,h-57,Color.white);
            Image(inspection.plate,x,sty,w,viewH,Color.white);
            InspectionScale(x,y,w,h-57);
            float baseY=y+h-46;
            Button(x,baseY,49,44,"",()=>inspection.Magnify(.802f),"reduce",false,false,inspection.Zoom>.721f);
            Center(N(inspection.Zoom,"0.0")+"×",x+48,baseY,67,44,16,sand,serial);
            Button(x+114,baseY,49,44,"",()=>inspection.Magnify(1.247f),"enlarge",false,false,inspection.Zoom<3.599f);
            Button(x+175,baseY,114,44,"Reset",inspection.Reset,"radius");
            if(inspection.Animated)
            {
                Button(x+w-167,baseY,167,44,inspection.Running?"Pause demo":"Run demo",inspection.Toggle,
                     inspection.Running?"pause":"play",false,inspection.Running);
            }
            string cue=touch?"Drag to rotate   /   Pinch to zoom":"Drag to rotate   /   Scroll to zoom";
            if(inspection.Zoom>1.2f)cue=touch?"Pan with two fingers":"Right drag to pan";
            Center(cue,x+295,baseY,(inspection.Animated?w-468:w-303),44,16,gray,demi);
            Specification(x+w+14,y,bw-46-w,h,type,number);
        }

        void InspectionScale(float x,float y,float w,float h)
        {
            var light=Paint(0xc1dfe0);
            var ruling=A(light,.51f);
            Frame(x,y,w,h,ruling,1,0);
            for(int i=0;i<4;i++){
                float dx=i%2==0?x+10:x+w-10,dy=i<2?y+10:y+h-10;
                Rule(dx-(i%2)*17,dy,18,light,1.5f);
                Fill(dx,dy-(i/2)*17,1.5f,18,light);
            }
            for(int i=1;i<24;i++){
                float tx=x+w*i/24;
                int len=i%6==0?11:i%3==0?7:3;
                Fill(tx,y+1,1.2f,len,ruling);
                Fill(tx,y+h-len-1,1.2f,len,ruling);
            }
            for(int i=1;i<16;i++){
                float ty=y+h*i/16;
                int len=i%4==0?11:i%2==0?7:3;
                Rule(x+1,ty,len,ruling);
                Rule(x+w-1-len,ty,len,ruling);
            }
            bool live=inspection.Running;
            Fill(x+22,y+24,8,8,live?yellow:light,4);
            Scribe(live?"IN MOTION":"BENCH VIEW",x+39,y+16,133,live?yellow:light,14);
            End("AZ "+N(inspection.Angle,"000")+"°   EL "+N(inspection.Height,"00")+"°",x+w-197,y+16,174,22,14,light,mono);
            float units=inspection.Grid,px=inspectionWindow.height*units/inspection.Span;
            while(px<72){units*=2;px*=2;}
            while(px>166){units*=.5f;px*=.5f;}
            float ry=y+h-27,start=x+25;
            for(int i=0;i<6;i++)Fill(start+i*px/6,ry,px/6,6,i%2==0?light:A(coal,.58f));
            Frame(start,ry,px,6,light,1,0);
            Scribe(ScaleUnit(units),start+px+11,ry-9,112,light,14);
            if(inspection.Animated){
                End(N(inspection.Phase*100,"000")+"%",x+w-207,ry-9,64,23,14,light,mono);
                Fill(x+w-135,ry,111,6,A(light,.23f));
                Fill(x+w-135,ry,111*inspection.Phase,6,live?yellow:light);
            }
            else End("GRID  "+ScaleUnit(inspection.Grid),x+w-169,ry-9,145,23,14,light,mono);
        }
        void Specification(float x,float y,float w,float h,Fleet type,int n)
        {
            int usingNow=game.Owned(type);
            var items=Catalog(type);
            var offered=items[n];
            var own=items[usingNow];
            bool ride=type==Fleet.Ride,dig=type==Fleet.Dig;
            bool fitted=n==usingNow,owned=n<=usingNow;
            PageLeaf(x,y,w,h,true);
            float l=x+30,u=w-48;
            string heading=ride?"TRANSPORT":dig?"EXCAVATION":"RECOVERY";
            Scribe(heading+"     /     "+(n+1).ToString("00")+" OF "+items.Length.ToString("00"),l,y+14,u-89,olive,14);
            Print("Serial",l+u-83,y+14,83,19,A(lead,.72f));
            Rule(l,y+43,u,A(olive,.65f),2);
            Txt(offered.Name.ToUpperInvariant(),l,y+47,u-107,48,34,lead,block);
            Button(l+u-99,y+53,44,43,"",()=>BrowseInspection(-1),"left",false,false,n>0);
            Button(l+u-49,y+53,44,43,"",()=>BrowseInspection(1),"right",false,false,n+1<items.Length);
            Txt(offered.Detail,l,y+93,u,27,18,pencil,demi);
            float extra=Max(0,h-501);
            float r=y+129+extra*.216f;
            string spec=ride?"Road speed":dig?"Dig capacity":"Wash capacity";
            double max=System.Math.Max(offered.Rate,own.Rate);
            void Bar(string labelText,double rate,float b,Color tint)
            {
                PrintLabel(labelText,Rating(type,rate),l,b,u,tint,17);
                Fill(l,b+30,u,7,A(pencil,.19f));
                Fill(l,b+30,u*(float)(rate/max),7,tint);
            }
            Bar(spec,offered.Rate,r,olive);
            Bar(own.Name,own.Rate,r+48+extra*.132f,oxidized);
            float t=r+99+extra*.23f;
            Broken(l,t,u,A(pencil,.63f));
            bool faster=offered.Rate>own.Rate;
            string change=fitted?"In service":(faster?"+":"")+N((offered.Rate/own.Rate-1)*100,"0.#")+"%";
            PrintLabel(ride?"Speed change":"Capacity change",change,l,t+6,u,faster||fitted?stamp:oxidized,17);
            var d=inspection.Dimensions;
            if(dig){
                PrintLabel("Cycle",N(SecondsPerPass(n),"0.##")+" s",l,t+36,u,lead,17);
                PrintLabel(n>=3?"Cutting width":n==0?"Rim diameter":"Blade width",
                    ScaleUnit(n>=3?inspection.Width:n==0?d.x:inspection.Blade),l,t+65,u,lead,17);
            }else if(ride){
                int sec=RoundToInt((float)(1000/offered.Rate));
                PrintLabel("1 km at speed",sec/60+"m "+N(sec%60,"00")+"s",l,t+36,u,lead,17);
                PrintLabel(n>0?"Body length":"Sole length",ScaleUnit(d.z),l,t+65,u,lead,17);
            }else{
                PrintLabel("Deck footprint",N(d.x,"0.00")+" × "+N(d.z,"0.00")+" m",l,t+36,u,lead,16);
                PrintLabel("Overall height",ScaleUnit(d.y),l,t+65,u,lead,17);
            }
            float lower=y+h-149;
            Txt("Base figures before workshop and crew bonuses.",l,t+91,u,lower-t-91,15,pencil,demi);
            Rule(l,lower,u,A(pencil,.44f));
            PrintLabel("List price",offered.Price==0?"Issued":MoneyExact(offered.Price),l,lower+6,u,lead,17);
            PrintLabel("Cuts required",offered.Unlock==0?"None":offered.Unlock+" / 64",l,lower+34,u,
                       game.Marks>=offered.Unlock?olive:oxidized,17);
            bool open=game.Marks>=offered.Unlock;
            bool ready=game.Money>=offered.Price;
            bool live=!owned&&n==usingNow+1&&open&&ready;
            if(owned)
            {
                Stamp(fitted?"IN SERVICE":"ACQUIRED",l+u*.5f-89,lower+77,178,49,olive,-5);
                return;
            }
            int missing=offered.Unlock-game.Marks;
            string note=!open?"Certify "+missing+(missing==1?" more cut":" more cuts"):
                n!=usingNow+1?"Acquire "+items[n-1].Name+" first":
                !ready?"Need "+MoneyExact(offered.Price-game.Money)+" more":"Ready to deploy";
            Center(note,l,lower+60,u,27,16,live?stamp:oxidized,demi);
            Button(l,lower+91,u,46,(live?"Buy    ":"Price    ")+Cash(offered.Price),()=>{
                Purchase(type);
                browsing[(int)type]=n-game.Owned(type)-1;
            },live?"playon":"lock",live,false,live,20);
        }
    }
}
