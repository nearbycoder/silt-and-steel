#if SILT_QA
using UnityEngine;
using static Silt.Basin;

namespace Silt
{
    // Second campaign path. Use the same actions as the player to pan,
    // sample, route, operate hydraulics, adjust the sluice and drain stock.
    // Like Trial.cs, this entire script is excluded from release builds.
    public partial class ClaimGame
    {
        bool tour;
        int lastShift=-1,lastDirect=-1,stockWeek=-1,cacheWeek=-1,startCycle;
        int pans,hydraulicCycles,tests,stockRuns,stations,leased;
        int timeOnRoad,held,visitedMask;
        double kilometres;
        void TourStep()
        {
            if(page==Page.Map&&album){
                Expect(game.Plates[selected]>0,"exposure missing on arrival");
                ClosePanel();ClosePanel();
                Expect(page==Page.Field,"resume from survey");
            }
            if(lastShift!=game.Shifts){
                lastShift=game.Shifts;
                if(game.HasValve){
                    game.Feed=game.Day==6?Feed.Push:game.Day==4?Feed.Careful:Feed.Steady;
                    SetBypass(game.BalancedValve);
                    if(game.Day==2&&game.Week%4==2)SetBypass(-5);
                }
            }
            if(routing){
                Vector3 here=pos;
                Travel(Step);
                kilometres+=Valley.Flat(pos,here)*.001;
                Expect(++timeOnRoad<60*305,"route stalled");
                return;
            }
            timeOnRoad=0;
            if(!game.AutoWork)
            {
                int site=game.Lease;
                if(game.Face!=site){
                    leased++; Navigate(valley.sites[site],Sites[site].Name,site);return;
                }
                if(game.Plates[site]==0){
                    Open(Page.Map);album=true;selected=site;
                    OpenPost(site);return;
                }
                if(game.Hands>0&&game.Ride>0&&cacheWeek!=game.Week&&game.Week%2==0){
                    cacheWeek=game.Week;
                    float max=game.Ride>2?1440:465;
                    int next=-1;
                    for(int i=0;i<valley.caches.Length;i++){
                        float d=Valley.Flat(valley.caches[i],pos);
                        if((game.CacheBits&1<<i)!=0||d>=max)continue;
                        max=d;next=i;
                    }
                    if(next>=0){Navigate(valley.caches[next],"Cache",cache:next);return;}
                }
                for(int j=0;j<3;j++)if(!game.Sampled(site,(Line)j)){
                    tests++;Navigate(valley.cores[site,j],Lines[j],site,j);return;
                }
                if(!OnSite||game.Riding){Navigate(valley.sites[site],Sites[site].Name,site);return;}
                if(game.Service>0)return;
                Expect(++held<150,"could not start work on site");
                Expect(game.BestCore(site)==(int)game.Line,"survey grade did not follow deployment");
                Act();return;
            }
            held=0;
            if(hand!=null){
                if(!hand.Guiding&&hand.Stage<3){
                    int old=game.Cycles;
                    Act();
                    if(game.Cycles>old)pans++;
                }
                return;
            }
            if(game.Service>0)return;
            if(game.IsDigging&&lastDirect!=game.Week&&!game.RunStock){
                lastDirect=game.Week;startCycle=game.Cycles;
                Mode();Expect(rams!=null,"hydraulic station");
            }
            if(rams!=null){
                if(rams.Stage==0&&game.Cycles>startCycle){
                    Expect(rams.LastCatch>.53f,"tour missed hopper");
                    visitedMask|=1<<game.Tool;
                    hydraulicCycles++;Mode();
                }
                else if(!rams.Guiding&&!rams.Unloading)Act();
                return;
            }
            if(!game.RunStock&&stockWeek!=game.Week&&game.StockAvailable&&game.Material>game.StockLimit*.21){
                ToggleStock();Expect(game.RunStock,"stock command");
                stockWeek=game.Week;stockRuns++;return;
            }
            if(!game.TakingStock&&!game.Boost&&!game.Miss&&game.Phase>=game.BalancePoint-.023&&game.TotalCycles%3!=1)Act();
        }
        void TourCheck()
        {
            Expect(Safety.Valid(game)&&game.Week==lastShift/7+1,"profile at assay");
            if(game.Week!=1&&game.AssayMask(game.Lease)==7)stations++;
            Debug.Log($"[Tour] {game.Week}: {pans} pans, {tests} stakes, {game.Prints} plates, {game.Finds} caches, {kilometres:F1} km, {hydraulicCycles} direct loads, {stockRuns} stockpile runs");
            Release();game.Riding=routing=false;
        }
        void TourEnd()
        {
            Expect(pans>=12&&leased==Sites.Length-1&&stations>=50&&kilometres>6,"tour coverage");
            Expect(hydraulicCycles>40&&stockRuns>0&&game.Finds>=4,"tour production");
            Expect(game.Prints==Sites.Length,"unvisited survey boxes");
            Debug.Log($"[Tour] PASS {game.Prints} plates, {stations} complete sample sets, {game.Finds} caches, {kilometres:F3} km, tool bitset {visitedMask:X}");
        }
    }
}
#endif
