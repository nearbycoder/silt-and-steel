#if SILT_QA
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        void Heaps()
        {
            // A rotated heap must support a contact on the same stone after
            // a change in the scale of the incoming stock or the whole plant.
            int points=0,states=0;
            float worst=0,hi=0,fall=0;
            foreach(int site in new[]{0,4,8,13,14,15}){
                int rig=site==0?5:site==4?7:16;
                game=new Operation{Face=site,Lease=site,Marks=site*4,Tool=rig,Plant=rig,Hands=3};
                pos=valley.sites[site];
                valley.Stream(pos,true);
                pit.Dispose();pit=new Pit(art,game,fast);
                valley.WorkZone(pit);
                var t=pit.pile;
                float last=0;
                foreach(float fill in new[]{.02f,.125f,.25f,.5f,1f,0}){
                    game.Material=game.StockLimit*fill;pit.Visuals(0);
                    states++;
                    Expect(t.gameObject.activeSelf==(fill>0),"inactive empty stock");
                    float peak=valley.GroundUnder(t.position)-valley.NativeGround(t.position);
                    if(fill==0){Expect(Abs(peak)<.0001f,"phantom stockyard");continue;}
                    Expect(peak>last,"height of stock at "+fill);
                    last=peak;hi=Max(hi,peak);
                    float s=t.localScale.x;
                    Expect(Abs(s*s*s/1.481544f-fill)<.001f,"volume scale");
                    for(int j=-21;j<=21;j++)for(int k=-21;k<=21;k++){
                        float a=j*.142f,b=k*.142f;
                        var at=t.TransformPoint(a,0,b);
                        float baseLevel=valley.NativeGround(at);
                        float expected=art.Stock.Height(a,b);
                        float actual=valley.GroundUnder(at);
                        if(expected>.02f){
                            float err=Abs(actual-Max(baseLevel,t.position.y+expected*s));
                            worst=Max(worst,err);
                        }
                        points++;
                        Expect(float.IsFinite(actual)&&actual>=baseLevel,"stockpile below ground");
                    }
                    var track=art.Create("Quad");
                    var wheels=new Chassis(art,track,true,valley);
                    float previous=0;
                    for(int j=-82;j<=82;j++){
                        var at=t.position+Vector3.right*(j*.06f);
                        wheels.Sit(at,90,3.6f,0,Step,j==-82);
                        float rise=track.root.position.y;
                        if(j>-82)fall=Max(fall,Abs(rise-previous));
                        previous=rise;
                    }
                    track.Remove();
                }
            }
            Debug.Log($"[Heaps] {points} samples, {states} fill states, crest {hi:F3} m. Maximum surface error {worst*1000:F2} mm. Largest chassis step {fall:F3} m.");
            Expect(worst<.0046f&&fall<.156f&&hi>1.51f,"stockpile support");
            Debug.Log("[Trial] PASS loose material, scale, support and tire travel.");
        }
        // Re-run after sculpting a terrace or adding a historic landmark.
        // Per-site coordinates are identical to those in the field cameras.
        void SurveyGround()
        {
            var watch=System.Diagnostics.Stopwatch.StartNew();
            using var marks=new StreamWriter(Path.Combine(output,"levels.csv"));
            marks.WriteLine("site,u,v,bank,height,render,lane,open,steep");
            int roadside=0,verges=0,pools=0,count=0;
            float patchMax=0,footingMax=0;
            int soleCount=0;
            for(int index=0;index<Sites.Length;index++){
                var start=watch.Elapsed.TotalSeconds;
                var site=valley.sites[index];
                valley.Stream(site,true);
                float patch=(float)(watch.Elapsed.TotalSeconds-start);
                patchMax=Max(patch,patchMax);
                float high=0,worst=0;
                // The complete work yard uses a common datum. Sample the
                // actual streamed triangles under both tracks, the plant,
                // the stockpile, the service machine and crew stations.
                var stations=new Vector2[]{new(-1.502f,9.55f),new(1.502f,9.55f),
                    new(-5.871f,10.423f),new(-6.87f,8.712f),new(-1.269f,23.275f),
                    new(7.041f,23.146f),new(7.235f,3.966f),new(7.385f,16.621f),
                    new(6.858f,10.378f),new(-13.791f,3.35f),new(-17.53f,10.19f),new(20.167f,4.049f)};
                foreach(var part in stations)for(int a=-1;a<=1;a++)for(int b=-1;b<=1;b++){
                    var point=Valley.Local(index,part.y+b*.632f,-part.x-a*.63f);
                    float gap=Abs(site.y-valley.NativeGround(point));
                    footingMax=Max(gap,footingMax);soleCount++;
                    if(gap>.034f)Debug.Log($"[Yard datum] {index} {part} corner {a},{b} offset {gap:F4}");
                }
                if(index==14){
                    foreach(int s in new[]{-1,1})foreach(int side in new[]{-1,1}){
                        foreach(float dx in new[]{-1.421f,1.421f,3.899f}){
                            var p=valley.TramFoot(s*(14.092f+dx),side*(dx>3?2.19f:1.713f));
                            float gap=Abs(p.y-valley.NativeGround(p));
                            footingMax=Max(gap,footingMax);soleCount++;
                            if(gap>.034f)Debug.Log($"[Tram datum] {p} offset {gap:F4}");
                        }
                    }
                }
                int tarn=0,total=0;
                for(int j=-60;j<=80;j++){
                    for(int i=-74;i<=74;i++){
                        var point=Valley.Local(index,j,-i);
                        float x=point.x,z=point.z,y=point.y;
                        float bank=Valley.Bank(x,z);
                        var lane=Access.At(x,z);
                        var cut=Stratigraphy.Read(x,z,lane.Distance,bank);
                        var ground=valley.NativeGround(point);
                        Expect(float.IsFinite(y)&&float.IsFinite(ground),"invalid height "+index);
                        count++;
                        if(lane.Distance<4.42f){
                            Expect(cut.crest==0&&cut.tarn==0,"road buried "+index);
                            roadside++;
                        }
                        if(i*i+j*j<=26*26){
                            Expect(cut.crest==0&&cut.tarn==0,"excavation pad changed "+index);
                            verges++;
                        }
                        if(bank>9&&y<-.005f){
                            Expect(Stratigraphy.Wetland(index),"unexpected pool "+index);
                            tarn++;
                        }
                        if(bank>3.1f&&!Access.OnDeck(x,z)){
                            high=Max(high,y);worst=Max(worst,Abs(y-ground));
                        }
                        if(cut.rock>.5f)total++;
                        float grade=Valley.Normal(x,z).y;
                        marks.WriteLine(System.FormattableString.Invariant($"{index},{i},{j},{bank:F2},{y:F3},{ground:F3},{lane.Distance:F2},{cut.Open:F2},{grade:F3}"));
                    }
                }
                if(Stratigraphy.Wetland(index)){
                    Expect(tarn>81,"dry pond "+index);pools++;
                }
                Debug.Log($"[Ground] {index} {Sites[index].Name}   wet {tarn}   rock {total}   high {high:F1} m   mesh deviation {worst:F2} m   stream {patch*1000:F0} ms");
            }
            Debug.Log($"[Ground] Measured {soleCount} supports. Largest offset {footingMax:F4} m.");
            Expect(footingMax<=.034f,"equipment above pad "+footingMax);
            Debug.Log($"[Ground] PASS {count} points, {verges} yards, {roadside} shoulders, {pools} wetlands. Peak full reload {patchMax*1000:F0} ms.");
        }
    }
}
#endif
