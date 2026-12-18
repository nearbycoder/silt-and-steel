using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        void Title()=>StartScreen();

        void Field()
        {
            if(hand!=null){WashBoard();return;}
            float mid=W*.5f;
            ShiftBoard();
            if(CanHoldPan)
                Button(W-237,104,217,49,touch?"Wash by hand":"Wash by hand    [G]",Mode,"hand",false,false,true,18);
            WorldSigns();
            if(game.Tutorial)FirstShift();
            else if(!game.AutoWork && !routing && !game.Riding && !touch)
            {
                CenterHint("WASD   Move      /      Drag   Look      /      TAB   View",H-176);
            }
            if(game.AutoWork && OnSite && !routing){
                if(rams==null)PassMeter();
                else {
                    Card(mid-216,H-194,432,81,shade);
                    Center(touch?"LEFT   Swing & lift      /      RIGHT   Curl & reach":"W S   Lift     A D   Swing     J L   Curl     I K   Reach",mid-206,H-187,412,32,16,sand,bold);
                    Center(rams.Guiding?"Moving hydraulics…":"Stroke "+(rams.Stage+1)+" / 6    ·    Tap to assist",mid-205,H-155,410,31,16,green,compact);
                }
            }
            BottomBar();
        }
        void CenterHint(string text,float y)
        {
            Fill(W*.5f-199,y,398,38,A(coal,.81f),6);
            Center(text,W*.5f-193,y,386,36,15,sand,compact);
        }
        string Verb()
        {
            if(hand!=null)return hand.Stage==0?"ROCK THE PAN":hand.Stage==1?"RINSE GRAVEL":hand.Stage==2?"SEAL THE JAR":"NEXT SCOOP";
            if(routing)return "STOP ROUTE";
            if(NearbyCache()>=0)return "OPEN CACHE";
            if(NearbyCore(out _)>=0)return "TAKE SAMPLE";
            if(NearbyPlate()>=0)return "FILE PLATE";
            if(game.Riding)return "DISMOUNT";
            if(Nearest<0)return "RETURN TO CUT";
            if(Nearest>game.Lease)return "VIEW PERMIT";
            if(game.Service>0)return "SERVICING";
            if(game.TakingStock)return "RESUME DIGGING";
            if(rams!=null)return rams.ActionName;
            if(!game.AutoWork)return game.IsDigging?"START RIG":game.Tool==0?"START PANNING":"TAKE SHOVEL";
            if(game.Boost)return "PERFECT PASS";
            if(game.Miss)return "NEXT PASS";
            return game.IsDigging?"TIME THE LOAD":game.Tool==0?"SWIRL PAN":game.Plant==0?"FILL SIEVE":game.Plant==1?"FEED SLUICE":"FEED SCREEN";
        }
        void BottomBar()
        {
            float y=H-89,mid=W/2;
            float cell=Min(82,(W/2-219)/4);
            Steel(21,y-5,4*cell,74);
            void Tool(int i,string icon,string name,Page destination)
            {
                float x=21+i*cell;
                var r=R(x,y-5,cell,74);
                if(r.Contains(pointer)&&!touch)Fill(x+3,y-2,cell-6,68,A(yellow,.18f));
                if(i>0)Fill(x,y+9,1,43,cutline);
                Icon(icon,x+cell/2-13,y+5,26,paper);
                Center(name.ToUpperInvariant(),x+3,y+34,cell-6,25,15,sand,bold);
                HitBox(r,()=>Open(destination));
            }
            Tool(0,"supply","Supply",Page.Market);Tool(1,"helmet","Crew",Page.Crew);Tool(2,"map","Map",Page.Map);Tool(3,"book","Log",Page.Journal);
            if(game.Money>=46&&game.Tool==0)Fill(21+cell*.70f,y+5,8,8,yellow,4);
            string verb=Verb();
            bool good=game.Boost&&game.AutoWork&&rams==null;
            bool over=!touch&&R(mid-155,y-5,310,75).Contains(pointer);
            Print("ShiftKey",mid-155,y+1,310,70,Paint(0x77491a));
            Print("ShiftKey",mid-155,y-4,310,70,over?Color.white:Paint(0xf8f6ee));
            if(good)Print("Tag",mid-155,y-5,310,73,green);
            Icon(routing?"pause":game.Riding?"truck":game.IsDigging?"quarry":game.Tool==0?"pan":"shovel",mid-136,y+14,32,coal);
            Txt(verb,mid-91,y-6,touch?211:158,71,23,coal,block);
            if(!touch){Fill(mid+74,y+13,60,32,A(coal,.89f),2);Center("SPACE",mid+74,y+13,60,32,14,sand,serial);}
            HitBox(R(mid-155,y-5,310,75),Act);
            float right=W-22;
            if(hand!=null)
            {
                Button(right-282,y,212,61,touch?"Automatic wash":"Automatic wash   [G]",Mode,"pan");
                Button(right-60,y,60,61,"",StopWork,"pause");
                return;
            }
            if(game.AutoWork&&OnSite)
            {
                Button(right-283,y,143,61,game.Feed.ToString(),SetFeed,"water");
                Button(right-130,y,60,61,"",CycleView,"view");
                Button(right-60,y,60,61,"",StopWork,"pause");
            }
            else
            {
                if(game.Riding)BeamSelector(right-274,y);
                else Button(right-274,y,136,61,game.Ride>0?"Drive":"Vehicles",SwitchRide,"truck");
                Button(right-128,y,59,61,"",CycleView,"view");
                Button(right-59,y,59,61,"",()=>Open(Page.Guide),"info");
            }
            if(touch)
            {
                if(rams!=null){
                    Print("Gimbal",W-169,H-258,140,140,Color.white);
                    Fill(W-124+bucketStick.x*43,H-213-bucketStick.y*43,50,50,A(sand,.89f),25);
                }
                float x=stickBase.x,b=stickBase.y;
                Print("Gimbal",x-70,b-70,140,140,Color.white);
                Fill(x-25+stick.x*43,b-25-stick.y*43,50,50,A(sand,.89f),25);
            }
        }
        void CycleLamps()
        {
            valley.headlights=(Valley.BeamMode)(((int)valley.headlights+1)%4);
            Effect("tick");
            Notify(valley.headlights switch{
                Valley.BeamMode.Auto=>"Headlights   /   Automatic",
                Valley.BeamMode.Low=>"Headlights   /   Low beam",
                Valley.BeamMode.High=>"Headlights   /   High beam",
                _=>"Headlights off"});
        }
        void BeamSelector(float x,float y)
        {
            var area=R(x,y,136,61);
            bool high=valley.headlights==Valley.BeamMode.High;
            string symbol=high?"mainbeam":valley.headlights==Valley.BeamMode.Off?"unlit":"dipped";
            Color light=valley.LightsOn?(high?Paint(0x77c9ff):green):paper;
            MetalKey(x,y,136,61,false,!touch&&area.Contains(pointer),false,true);
            Icon(symbol,x+10,y+14,31,light);
            string legend=valley.headlights.ToString().ToUpperInvariant();
            Txt(legend,x+49,y+7,72,28,18,light,bold);
            for(int i=0;i<4;i++)
                Fill(x+49+i*18,y+39,14,4,(int)valley.headlights==i?light:slate,.5f);
            HitBox(area,CycleLamps);
        }
        void Directions()
        {
            float w=326,x=W*.5f-w*.5f,y=84;
            float left=directions.Remaining;
            var lane=Access.At(pos.x,pos.z);
            bool deck=Access.OnDeck(pos.x,pos.z);
            var point=directions.Look(Clamp(Abs(speed)*1.93f,6.8f,48));
            var current=new Vector2(pos.x,pos.z);
            float bearing=Atan2(point.x-current.x,point.y-current.y)*Rad2Deg;
            float turn=DeltaAngle(eye.transform.eulerAngles.y,bearing);
            string road=left<10?"ARRIVING":deck?"TIMBER BRIDGE":!lane.Near?"CROSS COUNTRY":
                lane.type==Access.Kind.Spur?"DRILL TRACK":lane.type==Access.Kind.Lease?"CLAIM ACCESS":
                lane.type==Access.Kind.Bridge?"BRIDGE APPROACH":pos.x<River(pos.z)?"WEST BANK RD":"EAST BANK RD";
            if(!game.Riding&&left<36)road="ON FOOT";
            Print("Guideboard",x+1,y+3,w,76,Paint(0x020704,.43f));
            Print("Guideboard",x,y,w,76,Color.white);
            var saved=GUI.matrix;
            GUIUtility.RotateAroundPivot(turn,Pixel(R(x+36,y+38,0,0)).position);
            Print("Bearing",x+14,y+16,44,44,sand);
            GUI.matrix=saved;
            Scribe(road,x+77,y+8,152,Paint(0xf7d077),13);
            Txt(markerName,x+77,y+27,155,35,21,sand,bold);
            Center(Meters(left),x+240,y+16,75,38,18,sand,bold);
            float p=1-Clamp01(left/Max(.1f,directions.Length));
            Fill(x+248,y+52,58,3,A(sand,.26f));
            Fill(x+248,y+52,p*58,3,yellow);
            HitBox(R(x,y,w,76),()=>{
                Open(Page.Map);
                if(targetPlate>=0){album=true;selected=targetPlate;}
                else if(targetCache>=0)cacheChoice=targetCache;
                else if(targetSite>=0)selected=targetSite;
            });
        }
        void WorldSigns()
        {
            if(routing){Directions();return;}
            if(markerVisible)
            {
                float d=Valley.Flat(pos,marker);
                Vector3 dest=eye.WorldToViewportPoint(marker+Vector3.up*2);
                float x=Clamp(dest.x*W,168,W-168),y=Clamp((1-dest.y)*H,148,H-273);
                if(dest.z<0 || d>134){x=W/2;y=116;}
                Card(x-137,y-21,274,47,shade,23);
                Icon("pin",x-122,y-10,24,yellow);
                Txt(markerName,x-89,y-19,137,40,17,sand,bold);
                End(Meters(d),x+49,y-19,68,40,16,yellow,bold);
                return;
            }
            if(game.Tutorial||Operating||game.AutoWork)return;
            void Draw(Vector3 p,string text,Color c)
            {
                float d=Valley.Flat(pos,p);
                if(d<3.5f||d>59)return;
                var v=eye.WorldToViewportPoint(p+Vector3.up*2.19f);
                if(v.z<0||v.x<.05f||v.x>.95f||v.y<.26f||v.y>.8f)return;
                float x=v.x*W,y=H*(1-v.y);
                Fill(x-65,y-13,130,28,shade,14);
                Center(text+"   "+Meters(d),x-60,y-13,120,27,14,c,bold);
            }
            for(int i=0;i<Sites.Length;i++)
            {
                if(Valley.Flat(valley.sites[i],pos)>73)continue;
                Draw(valley.sites[i],Sites[i].Name,yellow);
                if(game.Plates[i]==0&&Valley.Flat(pos,valley.cases[i])<17)Draw(valley.cases[i],"Plate box",Paint(0xd4c696));
                for(int j=0;j<3;j++)if(!game.Sampled(i,(Line)j))Draw(valley.cores[i,j],"Sample",sand);
            }
            for(int i=0;i<24;i++)if((game.CacheBits & 1<<i)==0)Draw(valley.caches[i],"Cache",green);
        }
    }
}
