using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        int cacheChoice=-1,mapScale;
        bool boxes;
        Route paperRoute;
        Vector3 paperStart,paperEnd;
        Pit paperWorkZone;
        bool paperMotor;
        Route SurveyRoute(Vector3 target)
        {
            bool motor=game.Ride>0&&Valley.Flat(pos,target)>16;
            if(paperRoute!=null&&paperStart==pos&&paperEnd==target&&paperWorkZone==pit&&paperMotor==motor)return paperRoute;
            paperStart=pos;paperEnd=target;paperWorkZone=pit;paperMotor=motor;
            valley.WorkZone(pit);
            return paperRoute=Access.Plan(valley,pos,target,motor);
        }
        static Vector2 Project(Vector3 p)=>new Vector2(.5f+.5f*p.x/HalfWidth,.5f+.5f*p.z/HalfLength);
        void MapPlate(float x,float y,float w,float h,Vector3 focus,int zoom)
        {
            if(atlas==null)atlas=Resources.Load<Texture2D>("Cartography/District");
            float d=1f/zoom;
            var center=Project(focus);
            float uw=d,uh=d;
            float aspect=w/h/(HalfWidth/HalfLength);
            if(aspect>1)uh/=aspect;else uw*=aspect;
            var uv=R(Clamp(center.x-uw*.5f,0,1-uw),Clamp(center.y-uh*.5f,0,1-uh),uw,uh);
            if(VulkanInk)BlitPrint(Pixel(R(x,y,w,h)),atlas,uv,Color.white);
            else GUI.DrawTextureWithTexCoords(Pixel(R(x,y,w,h)),atlas,uv);
        }
        void SelectMarker(int change)
        {
            if(!boxes){selected=(selected+Sites.Length+change)%Sites.Length;return;}
            int start=cacheChoice<0?0:cacheChoice;
            for(int i=1;i<=valley.caches.Length;i++)
            {
                int j=(start+valley.caches.Length+i*change)%valley.caches.Length;
                if((game.CacheBits&(1<<j))==0){cacheChoice=j;return;}
            }
        }
        void TogglePins()
        {
            if(boxes){boxes=false;cacheChoice=-1;return;}
            if(game.Finds>=24)return;
            boxes=true;
            float best=float.MaxValue;
            for(int i=0;i<valley.caches.Length;i++)
            {
                float d=Valley.Flat(pos,valley.caches[i]);
                if((game.CacheBits&(1<<i))==0 && d<best){best=d;cacheChoice=i;}
            }
        }
        void SurveyMap()
        {
            boxes=cacheChoice>=0;
            if(coreLog){DrawCoreLog();return;}
            if(album){FieldAlbum();return;}
            Steel(bx,by,bw,bh,true,true);
            float x=bx+26,y=by+24,h=bh-101,w=h*HalfWidth/HalfLength;
            float side=x+w+30,dw=bw-w-80;
            PageLeaf(x-10,y-10,w+20,h+20);
            Vector3 focus=boxes?valley.caches[cacheChoice]:valley.sites[selected];
            int zoom=1<<mapScale;
            MapPlate(x,y,w,h,focus,zoom);
            float d=1f/zoom;
            var center=Project(focus);
            float lo=Clamp(center.x-.5f*d,0,1-d),bot=Clamp(center.y-.5f*d,0,1-d);
            Vector2 Plot(Vector3 at)
            {
                var uv=Project(at);
                return new Vector2(x+w*((uv.x-lo)*zoom),y+h*(1-(uv.y-bot)*zoom));
            }
            bool Visible(Vector2 v,float margin)=>v.x>=x+margin&&v.x<x+w-margin&&v.y>=y+margin&&v.y<y+h-margin;
            Frame(x,y,w,h,A(lead,.74f),1.4f,0);
            Frame(x-4,y-4,w+8,h+8,A(pencil,.43f),1,0);
            Fill(x+w*.5f-2,y,3,h,A(lead,.076f));Fill(x+w*.5f+1,y,2,h,A(Color.white,.18f));
            Rule(x,y+h*.5f,w,A(lead,.095f),2);Rule(x,y+h*.5f+2,w,A(Color.white,.24f));
            Print("Compass",x+12,y+24,63,63,Color.white);
            Center("N",x+12,y+4,63,23,15,lead,serial);
            float scale=w*zoom*(zoom==1?1000:zoom==2?500:250)/(HalfWidth*2);
            Fill(x+9,y+h-53,scale+22,42,A(paper,.91f));
            Center(zoom==1?"1 km":zoom==2?"500 m":"250 m",x+16,y+h-50,scale+8,22,14,lead,serial);
            for(int j=0;j<4;j++)Fill(x+20+scale*j/4,y+h-26,scale*.25f,6,j%2==0?lead:paper);
            Frame(x+20,y+h-26,scale,6,lead,1,0);
            Txt("GANNET",x+w-116,y+12,101,30,24,lead,block,TextAnchor.MiddleRight);
            End("BASIN  /  01",x+w-127,y+42,111,22,13,lead,serial);
            var self=Plot(pos);var pin=Plot(focus);
            Vector2 delta=pin-self;
            Route route=SurveyRoute(focus);
            float interval=7.2f*(HalfWidth*2)/(w*zoom);
            float next=interval*.5f;
            for(int i=1;i<route.path.Length;i++){
                for(;next<route.distance[i];next+=interval){
                    var pt=Vector2.Lerp(route.path[i-1],route.path[i],InverseLerp(route.distance[i-1],route.distance[i],next));
                    var dot=Plot(new Vector3(pt.x,0,pt.y));
                    if(Visible(dot,3))Fill(dot.x-1.7f,dot.y-1.7f,3.5f,3.5f,oxidized,2);
                }
            }
            int size=boxes?24:Sites.Length;
            for(int k=0;k<=size;k++)
            {
                int id=k==size?(boxes?cacheChoice:selected):k;
                bool chosen=(boxes?cacheChoice:selected)==id;
                if((chosen&&k!=size)||(boxes&&(game.CacheBits&(1<<id))!=0))continue;
                Vector2 a=Plot(boxes?valley.caches[id]:valley.sites[id]);
                if(!Visible(a,12))continue;
                bool owned=!boxes&&id<=game.Lease;
                float radius=chosen?15:zoom==1?11.5f:14;
                if(chosen){
                    Frame(a.x-19,a.y-19,38,38,A(lead,.84f),1.7f,19);
                    Print("Thumbtack",a.x-19,a.y-19,38,38,Color.white);
                }else{
                    Fill(a.x-radius+1.3f,a.y-radius+2.4f,2*radius,2*radius,A(coal,.5f),boxes?3:radius);
                    Fill(a.x-radius,a.y-radius,2*radius,2*radius,boxes?olive:owned?stamp:india,boxes?3:radius);
                    Frame(a.x-radius,a.y-radius,2*radius,2*radius,owned?green:paper,1,boxes?3:radius);
                }
                Center((id+1).ToString(),a.x-radius,a.y-radius-1,2*radius,2*radius,chosen?16:14,chosen?india:paper,bold);
                HitBox(R(a.x-15,a.y-15,30,30),()=>{if(boxes)cacheChoice=id;else selected=id;});
            }
            if(Visible(self,7)){
                if(delta.magnitude>=15){
                    Fill(self.x-7,self.y-7,14,14,Color.white,7);
                    Fill(self.x-5,self.y-5,10,10,oxidized,5);
                }else Frame(pin.x-21,pin.y-21,42,42,oxidized,2.5f,21);
            }
            float controls=y+h+21;
            Icon("pin",x-2,controls+9,22,orange);
            Txt("Your position",x+27,controls,w-233,42,16,gray,demi);
            for(int i=0;i<3;i++){
                int z=i;
                Button(x+w-194+68*i,controls,62,41,(1<<i)+"×",()=>mapScale=z,null,false,mapScale==i,true,17);
            }
            float ry=by+13;
            float span=dw-74;
            Button(side,ry,span*.222f,45,"Claims",()=>{cacheChoice=-1;boxes=false;},"flagpole",false,!boxes);
            Button(side+span*.222f+7,ry,span*.302f,45,game.Finds==24?"All caches":"Caches  "+game.Finds+"/24",()=>{if(!boxes)TogglePins();},"supply",false,boxes,game.Finds<24);
            Button(side+span*.524f+14,ry,span*.246f,45,"Core log",()=>{cacheChoice=-1;boxes=false;coreLog=true;},"strata");
            Button(side+span*.77f+21,ry,span*.23f,45,"Album",()=>{cacheChoice=-1;boxes=false;album=true;},"plates");
            Dismiss();
            float sy=ry+57,sh=bh-88;
            PageLeaf(side,sy,dw,sh,true);
            float p=side+32,u=dw-51,q=sy+16,baseY=sy+sh-69;
            Scribe("SURVEY OFFICE   /   "+(boxes?"CACHE ":"CLAIM ")+((boxes?cacheChoice:selected)+1).ToString("00"),p,q,u-122,olive,14);
            Txt(boxes?"FIELD CACHE":Sites[selected].Name.ToUpperInvariant(),p,q+19,u-125,51,35,lead,block);
            Button(p+u-109,q+5,49,47,"",()=>SelectMarker(-1),"left");
            Button(p+u-51,q+5,49,47,"",()=>SelectMarker(1),"right");
            string coord=N(focus.x+HalfWidth,"0000")+" E   "+N(focus.z+HalfLength,"0000")+" N";
            float run=route.Length;
            Rule(p,q+75,u,A(olive,.68f),2);
            Scribe(coord,p,q+81,u*.65f,pencil,14);
            End("Route  "+Meters(run),p+u*.62f,q+81,u*.38f,22,16,olive,bold);
            if(boxes)
            {
                Chart("Cache",p+u*.48f,q+113,u*.53f,151,Color.white);
                Stamp("SEALED",p+12,q+149,169,72,oxidized,-7);
                Txt("SURVEY SUPPLIES",p,q+264,u,35,24,lead,block);
                Txt("Bring the sealed sample back to the wash line for eight rich loads and a little extra gold. Each box can be opened once.",p,q+308,u,86,18,pencil,demi,TextAnchor.UpperLeft,true);
                int id=cacheChoice;
                Button(p,baseY,u,52,"Route to cache  "+(id+1),()=>Navigate(valley.caches[id],"Cache "+(id+1),-1,-1,id),"pin",true);
                return;
            }
            int site=selected;Claim claim=Sites[site];
            Txt(claim.Ground+"    /    "+N(claim.Grade,"0.00")+" g/m³",p,q+110,u-126,31,19,lead,bold);
            End(site>game.Lease?"UNLICENSED":site==game.Face?"ACTIVE":"OWNED",p+u-125,q+112,125,26,15,site>game.Lease?oxidized:stamp,serial);
            Txt(claim.Story,p,q+147,u,57,17,pencil,demi,TextAnchor.UpperLeft,true);
            float lines=q+207;
            Rule(p,lines,u,A(pencil,.43f));
            Scribe("SAMPLE LINES",p,lines+5,153,olive,14);
            End("Survey the orange flags",p+153,lines+5,u-153,23,15,pencil,compact);
            float rowH=Clamp((baseY-lines-61)/3,47,62);
            for(int j=0;j<3;j++){
                int id=j; var line=(Line)j;
                bool sampled=game.Sampled(site,line),current=site==game.Face&&line==game.Line;
                float py=lines+36+rowH*j;
                if(current)Fill(p,py,u,rowH,A(stamp,.13f));
                Icon(sampled?"check":"flagpole",p+6,py+rowH*.5f-10,20,sampled?stamp:oxidized);
                Txt(Lines[j],p+34,py,u*.36f-31,rowH,17,lead,bold);
                Txt(sampled?N(game.GradeAt(site,line),"0.00")+" g/m³":"No core",p+u*.386f,py,u*.265f,rowH,15,sampled?stamp:pencil,serial);
                Button(p+u-135,py+(rowH-39)*.5f-1,135,39,!sampled?"Route to flag":current?"In use":game.Face==site?"Work here":"Logged",()=>{
                    if(!sampled)Navigate(valley.cores[site,id],Lines[id],site,id);
                    else if(site==game.Face){game.Line=line;Save();}
                },null,false,current,!sampled||site==game.Face,16);
                Broken(p,py+rowH,u,A(pencil,.48f));
            }
            if(site>game.Lease&&site==game.Lease+1&&game.Marks>=site*Benches)
            {
                Button(p,baseY,u*.54f,52,"Permit   "+Cash(claim.Permit),()=>Purchase(Fleet.Permit),"flag",true,false,game.Money>=claim.Permit);
                Button(p+u*.56f,baseY,u*.44f,52,"Scout",()=>Navigate(focus,claim.Name,site),"pin");
                return;
            }
            string order=site>game.Lease?"Scout area    /    Permit after cut "+site*Benches:site==game.Face?"Return to active cut":"Deploy crew here";
            if(site!=game.Face&&site<=game.Lease&&game.Material>.001)
                Center("Move leaves "+Volume(game.Material)+" of stock behind",p,baseY-31,u,25,15,oxidized,bold);
            Button(p,baseY,u,52,order,()=>Navigate(focus,claim.Name,site),"pin",true);
        }
    }
}
