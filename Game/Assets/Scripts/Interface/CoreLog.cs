using UnityEngine;
using static Silt.Basin;
using static UnityEngine.Mathf;

namespace Silt
{
    public partial class ClaimGame
    {
        bool coreLog;
        // Opening the survey beside a stake should recall the claim that
        // was just sampled, including a claim beyond the active lease.
        int NearestSample()
        {
            for(int i=0;i<Sites.Length;i++){
                if(game.AssayMask(i)==0||Valley.Flat(pos,valley.sites[i])>41)continue;
                for(int j=0;j<Lines.Length;j++)
                    if(game.Sampled(i,(Line)j)&&Valley.Flat(pos,valley.cores[i,j])<5.25f)return i;
            }
            return game.Current;
        }
        void DrawCoreLog()
        {
            int site=selected,bench=game.BenchAt(site),best=game.BestCore(site);
            Claim lease=Sites[site];
            bool active=game.Face==site,owned=site<=game.Lease;
            int found=0;
            for(int j=0;j<Lines.Length;j++)if(game.Sampled(site,(Line)j))found++;
            Steel(bx,by,bw,bh,true,true);
            DeskHeading("Core log","strata","G A N N E T    /    S U R V E Y");
            float topY=by+13;
            Button(bx+310,topY,53,45,"",()=>SelectMarker(-1),"left");
            Scribe("CLAIM  "+(site+1).ToString("00")+" / 16",bx+389,topY+12,155,sand,15);
            Button(bx+539,topY,53,45,"",()=>SelectMarker(1),"right");
            Button(bx+bw-264,topY,182,45,"Back to map",ClosePanel,"map");
            float x=bx+18,y=by+76,h=bh-96,w=(bw-49)*.58f;
            PageLeaf(x,y,w,h,true);
            float p=x+33,a=w-52,t=y+14;
            Scribe("SECTION SKETCH    /    "+Cuts[bench].ToUpperInvariant(),p,t,a-155,olive);
            End("NOT TO SCALE",p+a-146,t,146,22,14,pencil,serial);
            Txt(lease.Name.ToUpperInvariant(),p,t+23,a-185,48,35,lead,block);
            End(lease.Ground,p+a-192,t+29,192,38,20,olive,bold);
            Rule(p,t+75,a,olive,2);
            int layer=lease.Cover==0?0:lease.Cover<.19?1:lease.Cover<.35?2:3;
            float plot=t+85,depth=Min(a*.416f,h*.39f);
            Print("Section"+layer,p,plot,a,depth,Color.white);
            for(int j=0;j<3;j++)
            {
                bool present=game.Sampled(site,(Line)j);
                float fx=p+a*(j==0?.168f:j==1?.6f:.882f),fy=plot+depth*(j==0?.836f:j==1?.69f:.754f);
                Color ink=present?olive:oxidized;
                Fill(fx-2,plot+21,4,fy-plot-21,A(paper,.91f));
                for(float n=plot+21;n<fy-2;n+=6.7f)Fill(fx-1.03f,n,2.06f,4.5f,ink);
                Fill(fx-5,fy-5,10,10,ink,5);Fill(fx-2.3f,fy-2.3f,4.6f,4.6f,paper,3);
                Fill(fx-17,plot,34,25,ink,1);
                Center(((char)('A'+j)).ToString(),fx-17,plot,34,25,16,paper,serial);
            }
            float tag=plot+depth+6,third=a/3;
            void Key(int j,string name,int colour)
            {
                float u=p+j*third;
                Fill(u,tag+6,19,14,Paint(colour));
                Frame(u,tag+6,19,14,A(lead,.56f),1,0);
                Txt(name,u+27,tag,third-29,24,16,pencil,bold);
            }
            Key(0,layer==0?"No cover":"Overburden",layer==0?0xe4ddbd:0xb28a64);
            Key(1,"Pay gravel",0xd09a4c);Key(2,"Bedrock",0x737b6e);
            float band=tag+37;
            Broken(p,band,a,A(olive,.66f));
            double cover=lease.Cover*(.72+bench*.17);
            void Reading(int k,string name,string value)
            {
                float u=p+third*k;
                Scribe(name,u,band+8,third-3,olive,13);
                Txt(value,u,band+28,third-4,36,21,lead,bold);
            }
            Reading(0,"BASE GRADE",N(lease.Grade,"0.00")+" g/m³");
            Reading(1,"CLAY INDEX",Percent(lease.Clay));
            Reading(2,"COVER / PAY",Percent(cover));
            float note=band+74;
            Rule(p,note,a,olive,1.7f);
            string recommendation=best<0?"Route to an orange flag to take the first core.":
                "Best sample     "+Lines[best]+"    /    "+N(game.GradeAt(site,(Line)best),"0.00")+" g/m³";
            Txt(recommendation,p,note+6,a,34,20,best<0?oxidized:stamp,bold);
            string hint=site<game.Current?"This claim is reclaimed. Its remaining gravel yields less gold.":
                site>game.Current?"These samples will still be here when this claim opens.":
                best<0?"Each sample gives three rich loads. The next cut needs new cores.":
                "Grades include your survey upgrades. Each new cut needs fresh cores.";
            Txt(hint,p,note+41,a,h-(note-y)-46,16,pencil,demi,TextAnchor.UpperLeft,true);

            float r=x+w+17,rw=bx+bw-r-21,baseY=y+h-50;
            Scribe("SAMPLE TRAY     /     "+found+" OF 3",r+5,y+1,rw-150,sand,15);
            End(active?"ACTIVE CUT":owned?"LEASED":"PROSPECT",r+rw-152,y+1,147,23,14,active?green:yellow,serial);
            float row=(baseY-y-38)/3;
            for(int j=0;j<3;j++)
            {
                int id=j;
                Line line=(Line)j;
                bool sampled=game.Sampled(site,line),usingLine=active&&game.Line==line;
                float ry=y+29+j*row,rx=r+14,b=rw-28;
                Print("Machine",r,ry,rw,row-8,Color.white);
                Frame(r,ry,rw,row-8,A(usingLine?green:sand,usingLine?.86f:.27f),1.25f,1);
                Fill(rx,ry+9,26,24,sampled?green:yellow);
                Center(((char)('A'+j)).ToString(),rx,ry+9,26,24,16,coal,serial);
                Txt(Lines[j],rx+36,ry+4,b-171,33,21,sand,bold);
                End(sampled?N(game.GradeAt(site,line),"0.00")+" g/m³":"NO SAMPLE",rx+b-166,ry+5,166,30,17,sampled?green:gray,serial);
                int soil=layer==0?0:lease.Clay>.45?2:layer==3?3:1;
                Print(sampled?"Core"+soil+j:"CoreEmpty",rx,ry+39,b,row-103,Color.white);
                var point=valley.cores[site,j];
                string location=N(point.x+HalfWidth,"0000")+" E   "+N(point.z+HalfLength,"0000")+" N";
                Scribe(location,rx,ry+row-45,b-143,gray,14);
                Button(rx+b-144,ry+row-57,144,39,!sampled?"Route to flag":!active?"Logged":usingLine?"In use":"Work here",()=>{
                    if(!sampled)Navigate(point,Lines[id],site,id);
                    else if(active){game.Line=line;Save();}
                },!sampled?"flagpole":usingLine?"check":null,false,usingLine,!sampled||active,16);
            }
            if(owned){
                bool left=site!=game.Face&&game.Material>.001;
                string order=active?"Return to active cut":left?"Move   /   Leave "+Volume(game.Material)+" behind":"Deploy crew here";
                Button(r,baseY,rw,50,order,()=>Navigate(valley.sites[site],lease.Name,site),"pin",true);
            }else Button(r,baseY,rw,50,"View claim on map",ClosePanel,"map",true);
        }
    }
}
