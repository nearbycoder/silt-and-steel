using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        bool album;
        int targetPlate=-1;
        int NearbyPlate()
        {
            for(int i=0;i<Sites.Length;i++)
                if(game.Plates[i]==0&&Valley.Flat(pos,valley.cases[i])<3.96f)return i;
            return -1;
        }
        void RecoverPlate(int site)
        {
            if(Valley.Flat(pos,valley.cases[site])>=3.96f)return;
            game.Riding=false;speed=0;
            cameraMode=2;distance=3.68f;
            var v=valley.Landmark(site)-(pos+Vector3.up*1.652f);
            heading=yaw=Atan2(v.x,v.z)*Rad2Deg;
            pitch=Clamp(-Atan2(v.y,Max(.2f,new Vector2(v.x,v.z).magnitude))*Rad2Deg,-58,22);
            if(game.FilePlate(site)){
                Effect("bell");
                Open(Page.Map);selected=site;album=true;toastAge=0;
            }else Notify(Sites[site].Name+"    /    Plate on file","mint");
            Save();
        }
        readonly struct FieldNote
        {
            public readonly string name,year,clue,entry;
            public FieldNote(string name,string year,string clue,string entry)
            {this.name=name;this.year=year;this.clue=clue;this.entry=entry;}
        }
        static readonly FieldNote[] collection={
            new("The gauge house","1951",
                "Follow the riverbank to the green cabin on stilts. The first green plate box stands just inland of the water gauge.",
                "The gauge tender read the river at dawn and wired the level to Split Timber. The last page of the log bears a single entry. “Water up to the bottom step. Moving the books.”"),
            new("The washed crossing","1951",
                "Find the broken timber deck where the track reaches the river. The box sits on the approach, clear of the water.",
                "The centre span went out on the same morning the gauge tender moved the books. Six planks turned up at the feed store. They had been nailed together as a raft."),
            new("The water giant","1923",
                "Look for a long green iron nozzle at the edge of the gravel bar. The plate box sits between the nozzle and the claim yard.",
                "Water came down a wooden pipe from the ridge. The crew swung the nozzle by its long handle and washed the bank into a ditch. A brass ring is all that remains of the hose."),
            new("The freight boat","1949",
                "Look past the supply tent for a narrow wooden boat stranded at the old bend. Its plate box stands on dry ground nearby.",
                "The boat carried flour, lamp oil and spare teeth for the dredge. When the river cut a shorter course, the deckhand came back on foot to collect his good boots."),
            new("Five stamps","1912",
                "The tallest timber building holds a row of iron stamps. Search the edge of the terrace beside the old mill.",
                "The stamps crushed ore around the clock. A child who lived down the hill remembered waking up one night because the whole house had gone quiet. The drive belt had parted."),
            new("The skid hoist","1927",
                "Find the tall boiler on wooden runners at the foot of the slope. Its plate box stands near the cable drum.",
                "The boiler, hoist and cable drum shared a pair of log skids. As work moved uphill, the operator could fasten the cable to a tree and pull the whole outfit after it."),
            new("Lark Station No. 6","1934",
                "Follow the red and white signal above the yard. The box stands on the near side of the survey tower.",
                "The survey party occupied this tower for eleven days. Their notebook lists two days of clear sight across the valley and nine devoted to repairing a single leaky tent."),
            new("The dig ladder","1946",
                "A row of iron buckets lies on the gravel above camp. Look for a plate box a few steps beyond the end of the chain.",
                "The bucket line came ashore for new pins. In the spring the dredge moved on with its spare line. The crew left the old one here with a note to pick it up after freeze-up."),
            new("The stave tank","1931",
                "Look for a round wooden tank on trestles. There is a green box between the tank and the old sample line.",
                "A carpenter cut the tank staves from local spruce. The first fill leaked so badly that the cook carried up a pail to help. By evening the swollen wood held every drop."),
            new("Three cars left","1918",
                "Find a short length of rail at the back of the cut. The plate box stands on the yard side of the ore cars.",
                "A brakeman pencilled the weight of each load on the back of a tobacco tin. The tin was found under the last car, with one full shift still waiting to be entered."),
            new("Foxfire No. 3","1960",
                "Look for the barred timber entrance in the pale bank. Stay in the open yard. The box is well outside the gate.",
                "The iron gate went up when the last underground crew came out. Someone remembered to take the brass bell from the landing. It rang for breakfast in the cookhouse for another decade."),
            new("The pond dredge","1947",
                "Find the green dredge in a flooded channel. The plate box is on the near bank, between the yard and the pond.",
                "The bucket chain fed gravel through a screen inside the hull. A machinist who lived aboard kept a canary by the window. On idle Sundays it sang the squeak of the chain."),
            new("The box flume","1921",
                "Several tall timber frames carry a wooden water channel. Look near the end of the run for the green plate box.",
                "A ditch walker followed the flume every morning with a hammer and a roll of canvas. His pay book lists a second pair of boots each summer, charged to the water account."),
            new("The pass recorder","2009",
                "Look for the instrument mast on the open saddle. The green plate box stands on the low side of the weather station.",
                "The first observer read the wind by watching strips of wool. The automatic station came much later. On the first day of each season the survey crew still hung out a strip to check it."),
            new("The aerial tram","1916",
                "Follow the two lines of cable between the steel towers. The plate box is beneath the span on the valley floor.",
                "Loaded skips rolled down one rope and helped haul the empties back. The last watchman stopped the line with one bucket still full. You can see the rock above the rim."),
            new("Crown No. 2","1939",
                "The headframe rises above the final yard. Find the green plate box at the edge of its timber foundations.",
                "The last cage carried up a toolbox, two empty lunch tins and the shift ledger. On the back cover, in a different hand, someone had drawn a section of the old river under the divide.")
        };
        void OpenPost(int i)
        {
            if(Valley.Flat(pos,valley.cases[i])<3.96f && game.Plates[i]==0){
                routing=markerVisible=false;RecoverPlate(i);return;
            }
            Navigate(valley.stops[i],"Plate "+(i+1).ToString("00"),plate:i);
        }
        void FieldAlbum()
        {
            int id=selected,number=game.Plates[id],count=game.Prints;
            bool found=number>0;
            var note=collection[id];
            string index=(id+1).ToString("00");
            float x=bx+17,y=by+73,h=bh-93,leftWidth=bw*.493f-21;
            float spine=x+leftWidth+5,right=spine+11,rw=bx+bw-19-right;
            Steel(bx,by,bw,bh,true,true);
            Button(bx+17,by+13,139,45,"Map",ClosePanel,"left");
            Icon("plates",bx+178,by+17,35,yellow);
            Txt("FIELD ALBUM",bx+226,by+10,206,49,31,sand,block);
            Scribe("GANNET  /  HISTORICAL SURVEY",bx+441,by+24,275,gray,14);
            End(count==Sites.Length?"COLLECTION COMPLETE":count+"  /  16  ON FILE",bx+bw-332,by+14,248,42,17,count==16?green:sand,serial);
            Dismiss();

            // Dark buckram, brass binding, and the daily date slip beneath each print.
            Fill(x-2,y+4,leftWidth+4,h,A(coal,.78f));
            Print("Buckram",x,y,leftWidth,h,Color.white);
            var foil=Paint(0xd4b676);
            Frame(x+9,y+8,leftWidth-18,h-16,A(foil,.49f),1.3f,1);
            Frame(x+13,y+12,leftWidth-26,h-24,A(foil,.31f),.9f,0);
            float mid=x+leftWidth/2;
            Scribe("PLATE   "+index,x+29,y+24,leftWidth*.42f,foil,16);
            End("NEG.   G"+index+"  /  "+note.year,x+leftWidth*.44f,y+24,leftWidth*.56f-31,22,15,sand,mono);
            float w=Min(leftWidth-75,(h-186)*1.5f),vh=w/1.5f;
            float px=mid-w*.5f,py=y+59+(h-179-vh)*.5f;
            var old=GUI.matrix;
            GUIUtility.RotateAroundPivot(found?-1.1f:1.34f,Pixel(R(mid,py+vh*.5f,0,0)).position);
            Fill(px-8,py-4,w+22,vh+24,Paint(0x090e0c,.56f));
            Print("Ivory",px-10,py-10,w+20,vh+20,found?Color.white:Paint(0xb19664));
            if(found){
                string key="Silver"+id.ToString("00");
                if(!stock.TryGetValue(key,out var plate))stock[key]=plate=Resources.Load<Texture2D>("Archive/"+key);
                if(plate)Image(plate,px,py,w,vh,Color.white);
                Frame(px-1,py-1,w+2,vh+2,A(lead,.85f),1.27f,0);
            }else Print("Glassine",px,py,w,vh,Color.white);
            var mounting=GUI.matrix;
            for(int j=0;j<4;j++){
                float u=j==0||j==3?px-18:px+w+18,v=j<2?py-18:py+vh+18;
                GUIUtility.RotateAroundPivot(90*j,Pixel(R(u,v,0,0)).position);
                Print("PhotoCorner",u,v,53,53,Color.white);
                GUI.matrix=mounting;
            }
            GUI.matrix=old;
            float labelY=y+h-102;
            Center(Sites[id].Name.ToUpperInvariant(),x+51,labelY,leftWidth-102,38,29,sand,block);
            Rule(x+67,labelY+44,leftWidth-134,A(foil,.47f));
            Center(found?"FILED   /   WEEK "+((number-1)/7+1).ToString("00")+"   /   DAY "+((number-1)%7+1):
                "MISSING   /   VISIT THE PLATE BOX",x+29,labelY+52,leftWidth-58,25,15,foil,serial);

            PageLeaf(right,y,rw,h);
            for(int j=0;j<5;j++)Print("BrassLoop",spine-34,y+42+(h-111)*j/4f,69,45,Color.white);
            float l=right+39,u2=rw-62,buttons=y+h-72,grid=buttons-123,kicker=grid-35;
            Scribe(found?"ARCHIVE NOTES":"FIELD DIRECTIONS",l,y+18,u2-89,olive,15);
            End(note.year,l+u2-99,y+15,99,28,19,oxidized,serial);
            Txt(note.name.ToUpperInvariant(),l,y+41,u2,54,35,lead,block);
            Rule(l,y+99,u2,A(olive,.74f),2);
            Txt(found?note.entry:note.clue,l,y+111,u2,kicker-y-146,20,lead,regular,TextAnchor.UpperLeft,true);
            Vector3 dest=valley.cases[id];
            string position=N(dest.x+HalfWidth,"0000")+" E     "+N(dest.z+HalfLength,"0000")+" N";
            Scribe(position,l,kicker-35,u2-89,pencil,15);
            End(found?"ON FILE":"UNFILED",l+u2-88,kicker-35,88,22,15,found?olive:oxidized,serial);
            Rule(l,kicker-4,u2,A(pencil,.62f),1.3f);
            Scribe("PLATE INDEX",l,kicker+2,u2*.4f,olive,14);
            End("Choose a numbered plate",l+u2*.37f,kicker+2,u2*.63f,22,15,pencil,demi);
            float gap=6,fw=(u2+gap)/8;
            for(int j=0;j<Sites.Length;j++){
                int k=j;
                float xx=l+(j%8)*fw,yy=grid+54*(j/8);
                bool filed=game.Plates[j]!=0,current=j==id;
                bool hot=!touch&&R(xx,yy,fw-gap,48).Contains(pointer);
                if(current||filed)Print(current?"Ochre":"Survey",xx,yy,fw-gap,48,Color.white);
                else Fill(xx,yy,fw-gap,48,A(olive,hot?.21f:.06f));
                Frame(xx,yy,fw-gap,48,current?lead:A(olive,.71f),hot||current?2:1.2f,1);
                Center((j+1).ToString("00"),xx+2,yy,fw-gap-4,44,19,filed&&!current?sand:lead,serial);
                if(filed)Rule(xx+9,yy+37,fw-gap-18,A(current?lead:paper,.87f),1.9f);
                HitBox(R(xx-2,yy-2,fw-2,52),()=>selected=k);
            }
            float run=SurveyRoute(valley.stops[id]).Length;
            string action=!found&&Valley.Flat(pos,dest)<3.96f?"File plate "+index:
                (found?"Revisit site":"Route to plate box")+"      /      "+Meters(run);
            Button(l,buttons,u2,52,action,()=>OpenPost(id),"pin",true);
        }
    }
}
