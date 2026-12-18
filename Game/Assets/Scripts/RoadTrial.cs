#if SILT_QA
using System;
using UnityEngine;
using static Silt.Basin;
using static UnityEngine.Mathf;

namespace Silt
{
    public partial class ClaimGame
    {
        void RoadTest()
        {
            title=false;page=Page.Field;
            var start=new Operation();
            float pool=Valley.Height(start.X,start.Z);
            Expect(pool<-.125f&&pool>-.411f,"river shelf "+pool);
            valley.WorkZone(pit);
            for(int j=0;j<24;j++){
                bool pickup=j%2==1;
                var point=Valley.Point(start.X,start.Z);
                float angle=j/2*30;
                Expect(valley.CallRide(ref point,ref angle,pickup),"call vehicle at creek "+j);
                var along=Quaternion.Euler(0,angle,0)*Vector3.forward;
                foreach(var end in new[]{-1f,1f}){
                    foreach(var side in new[]{-1f,1f}){
                        var hub=point+along*end*(pickup?1.83f:.65f)+Vector3.Cross(Vector3.up,along)*side*(pickup?.892f:.474f);
                        Expect(Valley.Height(hub.x,hub.z)>.107f,"tyre in creek "+j);
                    }
                }
            }
            Debug.Log("[Road] All 96 tyre contacts dry across two vehicles and 12 bearings each.");
            int runs=0,blocked=0,crossings=0;
            float km=0;
            void Check(string name,Vector3 from,Vector3 to,bool motor=true)
            {
                runs++;
                var journey=Access.Plan(valley,from,to,motor);
                float length=journey.Length;
                km+=length*.001f;
                if(length+.31f<Valley.Flat(from,to))throw new Exception("short route "+name);
                bool onDeck=false;
                for(float k=0;k<length-1.4f;k+=.616f){
                    var p=journey.Move(.616f);
                    var lane=Access.At(p.x,p.y);
                    bool crossing=Access.OnDeck(p.x,p.y);
                    if(crossing&&!onDeck)crossings++;
                    onDeck=crossing;
                    if(k<1.25f||valley.Free(p,.41f))continue;
                    Debug.Log($"[Road] {name} at {p} {k:F1} of {length:F1} m, {lane.type} {lane.Distance:F2} off road, bank {Valley.Bank(p.x,p.y):F2}, deck {crossing}");
                    string segment="";
                    foreach(var q in journey.path)if((q-p).sqrMagnitude<18)segment+=" "+q.ToString("F2");
                    Debug.Log("[Road] Nearby bends"+segment);
                    blocked++;break;
                }
            }
            Debug.Log($"[Road] {Access.Count} junctions and bends, {Access.Sections} links, {Access.Total:F1} m, gradient {Access.Steepest:P1}.");
            valley.WorkZone(null);
            int n=Sites.Length;
            for(int i=0;i<n;i++)
                for(int j=0;j<n;j++)
                    if(i!=j)Check($"claim {i} to {j}",valley.sites[i],valley.sites[j]);
            for(int i=0;i<n;i++)
            {
                pit.Dispose();
                game=new Operation{Face=i,Lease=i,Tool=16,Plant=16,Hands=12,Ride=5,Marks=i*Benches};
                for(int q=0;q<Mods.Length;q++)game.Upgrades[q]=Min(2,Mods[q].Max);
                pit=new Pit(art,game,fast);
                valley.WorkZone(pit);
                var here=valley.sites[i];
                valley.Stream(here,true);
                for(int q=i;q<valley.caches.Length;q+=n){
                    Check($"cache {q}",here,valley.caches[q]);
                    Check($"back {q}",valley.caches[q],here);
                }
                Check($"plate {i}",here,valley.stops[i]);
                Check($"filed {i}",valley.stops[i],here);
                Check($"approach plate {i}",valley.sites[(i+1)%n],valley.stops[i]);
                if(!valley.Free(new Vector2(valley.stops[i].x,valley.stops[i].z),.32f)){blocked++; Debug.Log("[Road] obstructed stop at survey post "+i);}
                Check($"move {i}",here,valley.sites[(i+1)%n]);
                Check($"previous {i}",valley.sites[(i+1)%n],here);
                for(int j=0;j<3;j++){
                    var flag=valley.cores[i,j];
                    Check($"sample {i}-{j}",here,flag,false);
                    Check($"return {i}-{j}",flag,here,false);
                    Check($"plate to flag {i}-{j}",valley.stops[i],flag,false);
                    Check($"next {i}-{j}",flag,valley.cores[i,(j+1)%3],false);
                }
            }
            Debug.Log($"[Road] {runs} routes, {km:F2} km, {crossings} bridges, {blocked} blocked.");
            // Check arrival conditions in the actual driver, including dismount,
            // save protection and one of each destination type.
            pos=valley.sites[15];
            void Go(Vector3 to,int id=-1,int line=-1,int box=-1){
                Navigate(to,"Test",id,line,box);
                float total=0;
                int frames=0;
                while(routing&&frames++<36000){
                    var p=pos;
                    Travel(1/30f);
                    total+=Valley.Flat(p,pos);
                    Expect(Valley.Bank(pos.x,pos.z)>=-.85f||Access.OnDeck(pos.x,pos.z),"approach river");
                }
                Debug.Log($"[Road] Driver {total:F2} m in {frames/30f:F2} s, finish {Valley.Flat(pos,to):F3} from target.");
                Expect(!routing&&Valley.Flat(pos,to)<1.745f,"driver destination");
            }
            Go(valley.cores[15,2],15,2);
            Expect(game.Sampled(15,(Line)2),"flag on route");
            Go(valley.caches[15],-1,-1,15);
            Expect(game.Finds==1,"cache on route");
            Go(valley.sites[14],14);
            Expect(game.Face==14&&!game.Riding,"transfer at destination");
            int prints=game.Prints;
            for(int i=0;i<n;i++){
                pos=valley.sites[i];
                valley.Stream(pos,true);
                game.Face=i;
                double trapped=game.Gold,held=game.Money;
                Navigate(valley.stops[i],"Plate",plate:i);
                int frames=0;
                while(routing&&frames++<3000)Travel(1/30f);
                Expect(game.Prints==++prints&&album&&page==Page.Map&&!game.Riding,"print filed "+i);
                Expect(!game.FilePlate(i)&&game.Gold==trapped&&game.Money==held,"unchanged purse "+i);
                ClosePanel();ClosePanel();
            }
            Expect(LocalCamp.Decode(LocalCamp.Portable(game),out var copy)&&copy.Prints==n,"album recovery");
            Debug.Log("[Road] "+n+" photographic plates filed, no duplicate recoveries, portable copy verified.");
            Expect(blocked==0,"blocked path count "+blocked);
            Debug.Log("[Trial] PASS road and bridge access.");
        }
    }
}
#endif
