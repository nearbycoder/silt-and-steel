using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        static readonly string[] chapters={"First pan","Seven shifts","The valley","Your crew","Heavy iron","Finishing","Hand panning","Wash plant","Controls"};
        static readonly string[] chapterIcons={"pan","weigh","map","crew","drill","flag","hand","valve","axes"};
        static readonly string[] manualPlates={"Pan","Scale","Quad","Crew00","Dig07","Wash09","Pan","Wash12","Dig06"};
        static readonly string[][] paragraphs={
            new[]{"Wash your first gravel","Tap Start panning or press Space at Alder Bend. The clock starts when you move or work. Let the pan run, or select Wash by hand for direct control.",
                "Catch the green band","Tap again as the white marker crosses the green band. A run of five perfect passes earns three rich loads. The daily dispatch in the log offers another bonus.",
                "Step away","The lower pause button or X stops work. The top pause button freezes the entire shift. Open the shift log to check today’s orders and see which machine is slowing you down."},
            new[]{"Open the jar","Your gold stays sealed until day seven ends. Review the weight, crew shares and expenses, then bank the proceeds. Use that money to buy equipment at the depot.",
                "Certify a cut","Meet the gravel target on your work order. On deeper sites, strip the barren cover first. The weekly assay certifies one cut. Unfinished work carries over.",
                "Watch the clock","The first shifts last 19 seconds each. Later shifts last 104 seconds. Menus pause the clock. Closing the game saves your work and stops production."},
            new[]{"Read the chart","Choose a numbered claim or cache, then zoom in on the map. Select a route to travel there. Steer or tap Stop route to take over. Your position is marked in red.",
                "Ride out","Buy a Trail 250 at the depot. Tap Drive or press V to call it. Use W and S for speed and A and D to steer. Tap the light switch or press L to change beams. Cross on the bridges.",
                "Survey the ground","Visit the orange flags. Open the map and compare grades in the core log. A new cut needs fresh samples. Each supply cache gives eight rich loads and a cleanup bonus."},
            new[]{"Hire a specialist","Hire in roster order. Each worker takes 1.6% of weekly sales. Your crew keeps the plant running at reduced capacity when you leave the cut.",
                "Assign a role","Choose digging, washing, sampling or repairs on a crew card. A star marks the worker’s specialty. Matching that job adds 30% to their contribution. Skills grow on shift.",
                "Balance production","Compare dig and wash capacity in the shift log. A bigger excavator can fill the stockpile faster than the plant can wash it. You lose any overflow."},
            new[]{"Hold a steady swing","A and D trim your swing. In the cab, center the bucket dot and the height bar in green. Direct control uses both sticks. Tap the gold button or press Space to learn each stroke.",
                "Manage the feed","Cycle feed with F or the water button. Careful saves fine gold. Push moves more material and wears the machine faster. Extra water helps wash clay.",
                "Look after your iron","Tap the machine panel or press R to service worn equipment. A worn machine stops for automatic service. Workshop upgrades stay with you at every claim."},
            new[]{"Move up the valley","Four certified cuts open a permit. Buy it, find the site on the map and deploy there. Moving leaves any unwashed stock behind. You can still return to older claims.",
                "Plan the week","Weather, dispatches and weekly contracts change what pays best. Read the forecast in the log before buying parts. The season changes every four weeks.",
                "Restore the basin","Finish 64 cuts to restore the valley. You can keep mining and exploring. Choose Album on the map to collect a photograph at each green plate box."},
            new[]{"Take the handles","Press G or tap Wash by hand at the creek. Rock the bowl from side to side by dragging across it or alternating A and D. Watch the heavy flakes settle.",
                "Wash off the gravel","Drag up into the green band or hold W. Level the rim by letting go. Pull back to gather the last flecks. Tipping into orange can spill gold.",
                "Seal your concentrate","Once the gravel clears, tap Seal the jar or press Space to finish. Space assists either earlier step. A new scoop follows. G returns to automatic washing."},
            new[]{"Read the gauges","Choose Wash plant in the shift log or press P. The last dial compares digging with washing. Above 100% the plant may fall behind and fill the stockpile.",
                "Balance the flow","Set the feed. With a sluice, aim for four parts water to one part gravel. Tap Balance to set the valve for this weather. Too much water carries gold past the mats.",
                "Clear the pile","While working an assisted cycle, choose Wash stockpile. Your crew finishes this pass, processes the stored gravel, then resumes digging. Keep the pile below capacity."}
        };
        void Guide()
        {
            float x=bx+14,y=by+14,w=bw-28,h=bh-28,spine=285;
            Print("Survey",bx,by,bw,bh,Color.white);
            Frame(bx+6,by+6,bw-12,bh-12,A(paper,.47f),1.4f,3);
            Fill(x+spine-7,y,10,h,A(coal,.73f));
            Icon("mark",x+20,y+18,39,Color.white);
            Scribe("G A N N E T    /    0 1",x+75,y+26,176,paper,12);
            Txt("FIELD MANUAL",x+20,y+66,242,65,40,sand,block);
            float start=y+153,step=(h-232)/chapters.Length;
            Rule(x+21,start-9,226,A(paper,.47f));
            for(int i=0;i<chapters.Length;i++)
            {
                int id=i;var r=R(x+12,start+i*step,249,step-2);
                bool active=i==guide,hot=!touch&&r.Contains(pointer);
                if(active)Print("Ivory",r.x,r.y,r.width+26,r.height,Color.white);
                else if(hot)Fill(r.x,r.y,r.width,r.height,A(sand,.08f));
                Icon(chapterIcons[i],r.x+10,r.y+r.height/2-11,22,active?stamp:paper);
                Txt(chapters[i],r.x+46,r.y,r.width-105,r.height,19,active?lead:paper,bold);
                End((i+1).ToString("00"),r.x+r.width-51,r.y,39,r.height,14,active?oxidized:gray,serial);
                HitBox(r,()=>guide=id);
            }
            Button(x+18,y+h-65,235,48,"Close manual",ClosePanel,"left");
            x+=spine;w-=spine;
            PageLeaf(x,y,w,h,true);
            float l=x+40,u=w-69;
            Print("Contours",l+u-259,y+7,251,120,A(olive,.22f));
            Chart(manualPlates[guide],l+u-211,y+11,149,104,Color.white);
            Scribe("OPERATING NOTES   /   "+(guide+1).ToString("00"),l,y+22,u-229,oxidized,14);
            Txt(chapters[guide].ToUpperInvariant(),l,y+46,u-227,61,42,lead,block);
            Rule(l,y+122,u,olive,2);
            Rule(l,y+126,u,A(olive,.53f));
            if(guide==chapters.Length-1)KeySheet(l,y+138,u,h-158);
            else
            {
                float box=(h-156)/3;
                string[] words=paragraphs[guide];
                for(int j=0;j<3;j++)
                {
                    float dy=y+142+j*box;
                    Txt((j+1).ToString("00"),l,dy+1,52,37,23,oxidized,serial);
                    Txt(words[2*j],l+55,dy,u-55,38,25,lead,bold);
                    Txt(words[2*j+1],l+55,dy+43,u-63,box-49,18,pencil,demi,TextAnchor.UpperLeft,true);
                    if(j<2)Broken(l,dy+box-7,u,A(pencil,.43f));
                }
            }
            Button(x+w-56,y+10,46,46,"",ClosePanel,"close");
        }
        void KeySheet(float x,float y,float w,float h)
        {
            string[,] inputs={
                {"Walk or drive","WASD  /  arrows","Left stick"},
                {"Orbit the view","Drag  /  Q","Drag scenery"},
                {"Mine or interact","Space  /  E","Gold button"},
                {"Stop working","X","Lower pause"},
                {"Vehicle / headlights","V  /  L","Drive / light switch"},
                {"Camera / zoom","Tab  /  scroll","Camera / pinch"},
                {"Hand panning","G   /   A D W","Wash by hand / drag"},
                {"Direct hydraulics","G","Direct control"},
                {"Lift and swing","WASD","Left stick"},
                {"Reach and curl","I K  /  J L","Right stick"},
                {"Change feed / service","F  /  R","Feed / machine"},
                {"Wash plant","P","Log / Wash plant"},
                {"Map / crew / depot","M  /  C  /  B","Lower toolbar"},
                {"Log / manual / pause","J  /  H  /  Esc","Week / help / pause"}
            };
            float row=h/(inputs.GetLength(0)+1);
            Fill(x,y,w,row,olive);
            string[] labels={"TASK","KEYBOARD","TOUCH"};
            for(int i=0;i<3;i++)Txt(labels[i],x+9+w*i/3,y,w/3-18,row,14,paper,serial);
            for(int i=0;i<inputs.GetLength(0);i++){
                float t=y+(i+1)*row;
                if(i%2==0)Fill(x,t,w,row,A(olive,.077f));
                for(int col=0;col<3;col++)Txt(inputs[i,col],x+9+w*col/3,t,w/3-18,row,col==1?15:17,col==1?olive:lead,col==1?serial:demi);
            }
        }
    }
}
