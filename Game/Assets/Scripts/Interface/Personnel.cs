using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        int assigning=-1;
        static readonly string[] roleSign={"drill","water","markers","spanner"};
        void Crew()
        {
            Steel(bx,by,bw,bh,true,true);
            DeskHeading("Crew board","crew","G A N N E T    /    P E R S O N N E L");
            Till();
            float x=bx+16,w=bw-32,y=by+130,h=bh-192;
            Button(bx+340,by+14,171,43,"Crew manual",()=>{Open(Page.Guide);guide=3;},"book");
            End("SHIFT   "+game.Day.ToString("00")+"    /    WEEK   "+game.Week.ToString("00"),bx+534,by+15,bw-850,43,15,gray,serial);
            Print("Canvas",x,by+72,w,bh-133,Color.white);
            Rule(x,by+72,w,coal,4);
            Fill(x,by+76,w,38,Paint(0x1e2724,.93f));
            Print("Machine",x,y-12,w,23,Color.white);
            Bolt(x+14,y,10);Bolt(x+w-14,y,10);
            Scribe("PAYROLL   "+game.Hands.ToString("00")+" / 12",x+20,y-46,227,sand,15);
            Center("CREW SHARE   "+N(game.WageRate*100,"0.#")+"%",x+235,y-52,w-526,34,15,sand,serial);
            End("AWAY OUTPUT   "+Percent(game.Remote),x+w-287,y-52,263,34,15,green,serial);
            float col=(w-22)/4;
            for(int j=0;j<4;j++)CrewPass(x+17+col*j,y+13,col-12,h-28,crewPage*4+j);
            Icon("star",x+8,y+h+19,22,yellow);
            Txt("Specialist match     +30% skill    /    Each hire takes 1.6% of weekly sales.",x+42,y+h+10,w-299,41,17,gray,demi);
            PageArrows(x+w-222,y+h+8,crewPage,3,v=>{crewPage=v;assigning=-1;});
        }
        void CrewPass(float x,float y,float w,float h,int id)
        {
            var mate=Team[id];
            bool owned=game.Hands>id,next=game.Hands==id,open=game.Marks>=mate.Unlock;
            int job=(int)mate.Rate,role=owned?game.Roles[id]:job;
            Color dye=owned?olive:Paint(0x694533);
            Fill(x+3,y+4,w+1,h+2,A(coal,.68f));
            Print("Pulp",x,y,w,h,Color.white);
            Fill(x,y,w,38,dye);
            Print("Clip",x+w/2-41,y-22,82,40,Color.white);
            Scribe("GB-"+(341+id),x+12,y+11,75,paper,12);
            End(owned?"ON CREW":"FILE",x+w-82,y+11,71,22,12,paper,serial);
            float portrait=h-257,l=x+13,u=w-26;
            Print("Backdrop",l,y+46,u,portrait,Color.white);
            Print("Serial",l+6,y+52,48,11,A(coal,.7f));
            Chart("Crew"+id.ToString("00"),l,y+46,u,portrait,Color.white);
            Frame(l,y+46,u,portrait,A(lead,.35f),1,0);
            if(owned)
            {
                Fill(l,y+46,4,portrait,stamp);
                Fill(l+u-28,y+46,28,27,stamp);
                Icon("check",l+u-24,y+50,20,sand);
            }
            float t=y+portrait+48;
            Txt(mate.Name.ToUpperInvariant(),l,t,u,40,24,lead,block);
            Txt(mate.Detail,l,t+35,u-29,23,17,pencil,demi);
            Icon(roleSign[job],l+u-23,t+33,22,dye);
            Rule(l,t+65,u,A(pencil,.41f));
            Scribe(owned?"ASSIGNMENT":"SPECIALTY",l,t+71,u*.51f,pencil,13);
            End(Roles[role],l+u*.51f,t+69,u*.49f,26,17,olive,bold);
            if(owned)
            {
                if(role==job)Icon("star",l+u*.51f-1,t+74,17,brass);
                Scribe("EXPERIENCE",l,t+98,u*.63f,pencil,12);
                End(Percent(game.Skills[id]),l+u*.63f,t+98,u*.37f,22,14,pencil,serial);
                Segments(l,t+123,u,6,12,RoundToInt((float)game.Skills[id]*12),stamp,A(pencil,.19f),2);
                Button(l,t+146,u,46,"Assign role",()=>assigning=assigning==id?-1:id,"turn",false,true);
                if(assigning==id)
                {
                    float q=t-57;
                    Steel(l-5,q-4,u+10,206,false,true);
                    for(int k=0;k<4;k++){
                        int c=k;
                        Button(l,q+k*50,u,45,Roles[k],()=>{
                            game.Roles[id]=c;assigning=-1;
                            Notify(mate.Name+"   /   "+Roles[c],"mint");Save();
                        },roleSign[k],false,k==role);
                        if(k==job)Icon("star",l+u-29,q+k*50+12,19,yellow);
                    }
                }
                return;
            }
            bool live=open&&next&&game.Money>=mate.Price;
            string state=!open?"Certify "+mate.Unlock+" cuts to hire":!next?"Hire "+Team[id-1].Name+" first":
                live?"Ready to start":"Need "+MoneyExact(mate.Price-game.Money)+" more";
            Txt(state,l,t+102,u,25,16,live?olive:oxidized,demi);
            Button(l,t+146,u,46,"Hire   "+Cash(mate.Price),()=>Purchase(Fleet.Crew),live?"playon":"lock",live,false,live,18);
        }
    }
}
