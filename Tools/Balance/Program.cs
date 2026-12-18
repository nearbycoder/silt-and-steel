using Silt;
using static Silt.Basin;
using static System.Math;
using System.Text.Json;
using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
static void Check(bool ok, string test) { if (!ok) throw new Exception(test); }

var run = new Operation { AutoWork = true };
var options = new JsonSerializerOptions { IncludeFields = true, IgnoreReadOnlyProperties = true };
Check(!run.Buy(Fleet.Ride) && !run.Buy(Fleet.Dig), "free equipment");
for (int day = 1; day <= 7; day++)
{
    Check(run.Day == day && !run.Awaiting, "bad calendar");
    Check(run.Settle() == null && run.Money == 0, "early payout");
    for (int t = 0; t < run.DayLength * 20; t++) run.Advance(.05, true);
}
Check(run.Awaiting && run.Day == 7 && run.Money == 0, "seven shifts");
double atEnd = run.Gold;
run.Advance(2, true);
Check(run.Gold == atEnd, "weigh-in must freeze simulation");
run = JsonSerializer.Deserialize<Operation>(JsonSerializer.Serialize(run, options),options);
var first = run.Settle();
Check(first != null && first.Net > 79 && run.Week == 2 && run.Day == 1 && run.Marks == 1, "first week too stingy");
Check(run.Settle() == null && run.Money == first.Net, "double spend");
Check(run.Register[0]?.Week==1 && run.Register[0].Grams==atEnd &&
    run.Register[0].Net==first.Net && run.Register[0].HasOutfit, "first certificate");
var legacy=JsonSerializer.Deserialize<Operation>(JsonSerializer.Serialize(run,options),options);
legacy.Register=null;legacy.RestoreRegister();
Check(Safety.Valid(legacy)&&legacy.Register[0].Grams==first.Grams&&!legacy.Register[0].HasOutfit,"legacy counterfoil");
legacy.Register[0].Tool=Diggers.Length;
Check(!Safety.Valid(legacy),"invalid certificate");
Check(run.Buy(Fleet.Ride) && run.Ride == 1 && !run.Buy(Fleet.Permit), "ATV / permit");
Check(!run.SetFace(1) && run.Sample(1, Line.Shelf) && !run.Sample(1, Line.Shelf), "claim / sample");
Check(run.Discover(0) && !run.Discover(0) && !run.Discover(24), "exploration");
Check(!run.Improve(-1) && !run.Improve(Mods.Length), "invalid purchase");
Check(new Operation{Feed=Feed.Careful}.Recovery > new Operation{Feed=Feed.Push}.Recovery, "feed tradeoff");
Check(new Operation { Tool = 3, Hands = 1 }.Remote > 0, "no crew");
var wrist = new Operation { AutoWork = true };
Check(!wrist.FinishPan(1,.9,4) && !wrist.FinishPan(double.NaN,1,4) &&
    !wrist.FinishPan(1,1,double.PositiveInfinity) && !wrist.FinishPan(1,1,2.64), "invalid wash");
Check(wrist.FinishPan(0,1,3) && wrist.Gold==0 && wrist.WeekVolume>0 && wrist.Money==0 &&
    Safety.Valid(wrist), "spilled gold returned to pan");
Check(wrist.FinishPan(1,1,4) && wrist.Gold>0 && wrist.Money==0 && wrist.Settle()==null &&
    Safety.Valid(wrist), "sealed wash");
var ahead = new Operation{ Marks=1, Week=2 };
Check(!ahead.Sample(1,(Line)3) && ahead.BestCore(1)==-1, "invalid sample");
foreach(Line l in Enum.GetValues<Line>()) ahead.Sample(1,l);
var survey=Enum.GetValues<Line>().Select(l=>ahead.GradeAt(1,l)).ToArray();
for(int m=2;m<=4;m++){
    ahead.Marks=m;
    Check(survey.SequenceEqual(Enum.GetValues<Line>().Select(l=>ahead.GradeAt(1,l))), "advance core changed grade");
}
ahead.Lease=1;
Check(ahead.SetFace(1) && ahead.Grade==survey.Max() && (int)ahead.Line==ahead.BestCore(1), "surveyed deployment");
ahead.Awaiting=true; ahead.Day=7; ahead.CoverMoved=ahead.Cover; ahead.BenchVolume=ahead.Target;
Check(ahead.Settle().Certified && ahead.BestCore(1)==-1 && ahead.BenchAt(1)==1, "new bench did not reset cores");
var circuit = new Operation {Plant=2,Tool=6,AutoWork=true,Material=1.7,Concentrate=11,Week=8,Day=2,Hands=1};
Check(!wrist.AdjustValve(1) && !circuit.AdjustValve(-8) && !circuit.AdjustValve(8), "valve limits");
for(int site=0;site<Sites.Length;site++)foreach(Feed feed in Enum.GetValues<Feed>()){
    circuit.Face=circuit.Lease=site;circuit.Marks=site*Benches;circuit.Feed=feed;
    for(int day=1;day<=7;day++){
        circuit.Day=day;
        circuit.AdjustValve(circuit.BalancedValve);
        double tuned=circuit.ScourLoss,lo=0;
        for(int valve=-7;valve<=7;valve++){
            Check(circuit.AdjustValve(valve) && circuit.ScourLoss>=tuned-.0000001 &&
                circuit.Recovery>0 && circuit.Recovery<1 && circuit.Flow>lo,"flow tuning");
            lo=circuit.Flow;
        }
    }
}
circuit.Feed=Feed.Steady;
circuit.Face=circuit.Lease=circuit.Marks=0;circuit.Day=1;
Check(circuit.AdjustValve(circuit.BalancedValve)&&circuit.SelectStock()&&Safety.Valid(circuit),"start stock");
double total=0,backlog=circuit.Material;
while(circuit.TakingStock){
    double mass=circuit.Concentrate,capture=circuit.Recovery;
    circuit.Advance(.05,true);
    total+=(mass-circuit.Concentrate)*capture;
    Check(circuit.Material<backlog && circuit.Money==0 && circuit.TotalCycles==0,"stock running");
    backlog=circuit.Material;
    if(!circuit.TakingStock || !(circuit.TimeOfDay>=3 && circuit.TimeOfDay<3.05))continue;
    circuit=JsonSerializer.Deserialize<Operation>(JsonSerializer.Serialize(circuit,options),options);
    Check(Safety.Valid(circuit),"stock resumption");
}
Check(Abs(circuit.Gold-total)<1e-9 && Abs(circuit.WeekVolume-1.7)<1e-9 && circuit.Concentrate==0 &&
    !circuit.SelectStock() && circuit.Phase==0,$"stock conservation {circuit.Gold} vs {total}, {circuit.WeekVolume} washed, {circuit.Concentrate} left");
for(int i=0;i<225;i++)circuit.Advance(.05,true);
Check(circuit.Cycles==1 && circuit.Phase>0 && circuit.SelectStock()&&!circuit.TakingStock,"finish the open pass");
for(int i=0;i<180&&!circuit.TakingStock;i++)circuit.Advance(.05,true);
Check(circuit.TakingStock&&circuit.Cycles==2&&circuit.SelectStock()&&!circuit.RunStock,"stock queued once");
Console.WriteLine("PASS   wash controls, 5,040 pressure settings, stock volume and sealed gold conservation");
Console.WriteLine($"PASS   first seven shifts pay ${first.Net:F0} for {first.Grams:F2} g, locked until day 7");
int levels = Mods.Sum(x => x.Max);
Console.WriteLine($"Catalog  {levels} kit levels, {Diggers.Length-1} dig upgrades, {Plants.Length-1} plants, {Rides.Length-1} rides, {Team.Length} hires, {Sites.Length} claims");
Console.WriteLine("profile,seed,weeks,simHours,grams,spent,wallet,contracts,tool,plant,crew,ride,kit");
string[] modes = {"skilled","steady","explorer","rushed"};
foreach (string mode in modes)
{
    foreach(int seed in new int[]{1781, 614, 5893})
    {
        var g = new Operation { Seed = seed };
        var signed=new List<Ticket>();
        double spent = 0;
        double travel = 0;
        while (!g.Won && g.Week < 180)
        {
            int before = g.Marks;
            double start = g.Money;
            g.Buy(Fleet.Permit);
            if (g.Ride == 0) g.Buy(Fleet.Ride);
            for (int i = 0; i < 4; ++i)
            {
                Fleet weak = g.CutRate < g.Flow ? Fleet.Dig : Fleet.Plant;
                if (!g.Buy(weak)) g.Buy(weak == Fleet.Dig ? Fleet.Plant : Fleet.Dig);
            }
            if (mode != "rushed" || (g.Week % 3) == 0) g.Buy(Fleet.Crew);
            if (g.Money > (g.Next(Fleet.Ride)?.Price ?? int.MaxValue) * 1.32) g.Buy(Fleet.Ride);
            int[] priority = {1,3,0,2,6,11,10,12,9,7,4,5,8,13,14,16,15,17,19,18,20,21,22,23};
            for (int n = 0; n < 7; n++)
            {
                var upgrades = priority.Where(i => g.Upgrades[i] < Mods[i].Max && g.Fee(i) < g.Money * .64
                                    && g.Marks >= Mods[i].Open).OrderBy(i => g.Fee(i)).ToArray();
                if (upgrades.Length == 0 || !g.Improve(upgrades[0])) break;
            }
            spent += start - g.Money;
            if (g.Face != g.Lease)
            {
                var a = Sites[g.Face]; var b = Sites[g.Lease]; g.Riding = g.Ride > 0;
                travel = (Sqrt(Pow(a.X - b.X,2) + Pow(a.Z - b.Z,2)) * 1.14 / g.TravelSpeed) + 6;
                g.SetFace(g.Lease);
            }
            if (mode == "explorer") travel += 109;
            if (mode == "skilled" || mode == "explorer")
            {
                foreach (Line line in Enum.GetValues<Line>()) g.Sample(g.Face,line);
                g.Line = Enum.GetValues<Line>().OrderByDescending(v => g.Seam(g.Face, v)).First();
                travel += 15;
            }
            g.Feed = mode == "rushed" ? Feed.Push : mode == "skilled" && g.Flow > g.CutRate ? Feed.Careful : Feed.Steady;
            g.AutoWork = true;
            while (!g.Awaiting)
            {
                if (mode == "skilled" && travel <= 0 && g.Phase >= g.BalancePoint - .035 && !g.Boost) g.Strike();
                g.Advance(.1,travel <= 0, g.IsDigging ? .71 : 1);
                travel -= .1;
            }
            var t = g.Settle();
            if(t.Certified)signed.Add(t);
            if(args.Contains("--verbose") && seed == 1781)
                Console.Error.WriteLine($"{mode,-9} W{t.Week,3} cut {g.Marks,2} ${g.Money,9:F0} net {t.Net,9:F0} dig {g.Tool,2} wash {g.Plant,2} crew {g.Hands,2} m3 {t.Volume,7:F1} {(g.Marks==before?"REPEAT":"")}");
            Check(g.Marks - before <= 1 && g.Money >= 0 && double.IsFinite(g.Money), "transition");
        }
        Console.WriteLine($"{mode},{g.Seed},{g.Week-1},{g.Hours:F3},{g.TotalGold:F0},{spent:F0},{g.Money:F0},{g.Contracts},{g.Tool},{g.Plant},{g.Hands},{g.Ride},{g.Upgrades.Sum()}");
        Check(g.Won && g.Hours >= 12 && g.Hours < 22 && g.Marks == 64, "campaign pacing");
        var saved=JsonSerializer.Deserialize<Operation>(JsonSerializer.Serialize(g,options),options);
        Check(Safety.Valid(saved)&&saved.Register.All(c=>c.Week>0&&c.HasOutfit)&&
             saved.Register.Select(c=>c.Week).Distinct().Count()==64,"all 64 signed cuts survive a reload");
        Check(saved.Register[0].Week==signed[0].Week && saved.Register[63].Week==g.Week-1 &&
            saved.Register.Sum(c=>c.Grams)<=g.TotalGold+1e-7, "first and last certificate");
        for(int i=0;i<signed.Count;i++)
            Check(saved.Register[i].Week==signed[i].Week&&saved.Register[i].Net==signed[i].Net&&
                saved.Register[i].Grams==signed[i].Grams, $"archived receipt {i+1}");
        var roll=saved.ClosingTotals;
        Check(roll.Week==g.Week-1 && roll.Hours==g.Hours && roll.TotalGold==g.TotalGold &&
            roll.Finds==g.Finds && roll.Contracts==g.Contracts && saved.ClosingCrew==g.Hands,"reclamation totals");
        saved.AutoWork=true;
        while(!saved.Awaiting)saved.Advance(.1,true);
        Check(!saved.Settle().Certified && saved.TotalGold>g.TotalGold && saved.Hours>g.Hours &&
              saved.ClosingTotals.Equals(roll) && Safety.Valid(saved),"free mining changed certificate");
        saved.Signed.TotalGold=double.NaN;
        Check(!Safety.Valid(saved),"invalid reclamation totals");
    }
}
