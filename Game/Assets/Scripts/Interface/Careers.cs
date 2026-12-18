using System;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        int fileChoice=-1,readInto=-1;
        string fileMessage;
        Operation incoming;
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SiltBackup(string data,int id);
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SiltOpenBackup();
        const string shareLabel="Download file",restoreLabel="Load backup";
#else
        const string shareLabel="Copy save code",restoreLabel="Paste save code";
#endif
        void ExportCareer(int i)
        {
            if(slots[i]==null)return;
            string code=LocalCamp.Portable(slots[i]);
#if UNITY_WEBGL && !UNITY_EDITOR
            SiltBackup(code,i+1);
            fileMessage="Backup requested. Keep the .silt file somewhere safe.";
#else
            GUIUtility.systemCopyBuffer=code;
            fileMessage="Save code copied. Paste it into a text file for safekeeping.";
#endif
        }
        void ImportCareer(int i)
        {
            if(slots[i]!=null)return;
            fileMessage=null;readInto=i;
#if UNITY_WEBGL && !UNITY_EDITOR
            SiltOpenBackup();
#else
            ReceiveBackup(GUIUtility.systemCopyBuffer);
#endif
        }
        // A file picker in the web build and the clipboard button elsewhere both end here.
        [UnityEngine.Scripting.Preserve]
        public void ReceiveBackup(string data)
        {
            int i=readInto;readInto=-1;
            if(page!=Page.Slots||i<0||i>=slots.Length||slots[i]!=null)return;
            if(LocalCamp.Decode(data,out var op)){
                fileChoice=i;incoming=op;fileMessage=null;
            }else fileMessage="No valid Silt & Steel save found. Your career files are unchanged.";
        }
        bool CancelFile()
        {
            if(!askDelete&&incoming==null)return false;
            askDelete=false;fileChoice=-1;incoming=null;return true;
        }
        void Slots()
        {
            Steel(bx,by,bw,bh,true,true);
            DeskHeading("Career files","file","G A N N E T    /    R E C O R D S");
            End("LOCAL ARCHIVE   /   03 FILES",bx+bw-437,by+14,340,45,15,gray,serial);
            Rule(bx+17,by+71,bw-34,cutline);
            float x=bx+22,y=by+91,w=bw-44,h=bh-163;
            float col=(w+17)/3;
            for(int j=0;j<3;j++)FileCover(x+col*j,y,col-17,h,j);
            Icon("info",x+2,y+h+21,21,yellow);
            Txt(fileMessage??"Saves live on this device. Make a backup before clearing browser data or uninstalling.",x+36,y+h+9,w-77,48,17,sand,demi);
        }
        void FileCover(float x,float y,float w,float h,int id)
        {
            bool chosen=fileChoice==id,verify=chosen&&incoming!=null,erase=chosen&&askDelete;
            Operation data=verify?incoming:slots[id];
            bool blank=data==null;
            Color stripe=erase?oxidized:blank?Paint(0x705437):olive;
            Fill(x+3,y+35,w,h-30,A(coal,.57f));
            Print("File",x,y,w*.58f,45,Color.white);
            Scribe("CAREER   0"+(id+1),x+17,y+6,w*.51f,lead,14);
            if(!blank)Print("Serial",x+w-99,y+9,88,16,A(paper,.66f));
            Print("File",x,y+31,w,h-31,Color.white);
            float l=x+12,u=w-24;
            Print("Pulp",l,y+45,u,h-58,Color.white);
            Print("Graph",l,y+45,u,119,A(pencil,.28f));
            if(blank){
                Print("Contours",l,y+45,u,120,A(olive,.58f));
                Icon("flagpole",x+w*.5f-29,y+71,58,olive);
            }else{
                var claim=Sites[data.Face];
                MapPlate(l,y+45,u,119,new Vector3(claim.X,0,claim.Z),2);
                Icon("pin",x+w*.5f-17,y+80,34,oxidized);
                if(!verify&&slot==id)Stamp("ACTIVE",l+u-104,y+113,93,37,olive);
            }
            Fill(l,y+164,u,49,stripe);
            Txt(blank?"NEW OPERATION":Sites[data.Face].Name.ToUpperInvariant(),l+13,y+165,u-25,46,23,paper,block);
            float b=y+h-128;
            if(erase||verify)
            {
                Txt(erase?"Erase this career?":"Restore this backup?",l+12,y+227,u-24,32,21,erase?oxidized:olive,bold);
                Txt(erase?"This erases both local copies. Export a backup first to keep your progress.":"Week "+data.Week+"   /   Day "+data.Day+"   /   "+MoneyExact(data.Money),l+12,y+265,u-24,59,16,pencil,demi,TextAnchor.UpperLeft,true);
                Button(l+11,b,u-22,43,"Cancel",()=>CancelFile(),"left");
                Button(l+11,b+53,u-22,49,erase?"Erase both copies":"Restore career",()=>{
                    if(erase){
                        LocalCamp.Delete(id);slots[id]=null;fileMessage="Career "+(id+1)+" erased.";
                    }else if(incoming!=null&&slots[id]==null&&LocalCamp.Write(id,incoming)){
                        slots[id]=incoming;slot=id;fileMessage="Career "+(id+1)+" restored.";
                    }else fileMessage="Could not restore this file. Check available storage.";
                    CancelFile();
                },erase?"close":"save",verify);
                return;
            }
            if(blank){
                Txt("Alder Bend",l+13,y+226,u-25,32,21,lead,bold);
                Txt("Start at the creek with a steel pan and an empty jar.",l+13,y+264,u-26,54,17,pencil,demi,TextAnchor.UpperLeft,true);
                Button(l+11,b,u-22,44,restoreLabel,()=>ImportCareer(id),"putin");
            }else{
                PrintLabel("Week / Day",data.Week+" / "+data.Day,l+14,y+222,u-28,lead,16);
                PrintLabel("Certified",data.Marks+" / 64",l+14,y+250,u-28,lead,16);
                PrintLabel("Bank",Cash(data.Money),l+14,y+278,u-28,olive,16);
                if(b>y+339)PrintLabel("Time mining",N(data.Hours,"0.00")+" h",l+14,y+306,u-28,pencil,16);
                float sw=u-111;
                Button(l+11,b,sw,43,shareLabel,()=>ExportCareer(id),"takeout",false,false,true,16);
                Button(l+20+sw,b,80,43,"Erase",()=>{fileChoice=id;askDelete=true;incoming=null;fileMessage=null;},null,false,false,true,16);
            }
            Button(l+11,b+53,u-22,49,blank?"Start mining":data.Awaiting?"Open weigh-in":"Continue",()=>EnterField(id),"play",!blank||slots[slot]==null);
        }
    }
}
