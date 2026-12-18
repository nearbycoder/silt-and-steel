using System;
using static Silt.Basin;

namespace Silt
{
    [Serializable]
    public class Ticket
    {
        public int Week, Marks, Claim, Beats, Contract;
        public double Grams, Gross, Expenses, Wages, Bonus, Volume, Stripped, Net, Best;
        public bool Certified, Met;
    }

    // One immutable snapshot per issued cut. The figures refer to its
    // certification week, even when a cut took multiple weeks to clear.
    [Serializable]
    public class Certificate
    {
        public int Week, Tool, Plant, Crew, Passes, Hits;
        public double Grams, Washed, Best, Net;
        public bool HasOutfit;
        public static Certificate From(Ticket ticket) => new Certificate{
            Week=ticket.Week, Grams=ticket.Grams, Washed=ticket.Volume,
            Best=ticket.Best, Net=ticket.Net, Hits=ticket.Beats
        };
    }

    // The basin can stay productive for years after the last restoration.
    // Keep the land office's signed totals independent of the live ledger.
    [Serializable]
    public struct FinalStatement
    {
        public int Week, Contracts, Finds;
        public double Hours, TotalGold;
    }

    [Serializable]
    public class Operation
    {
        public int Format = 3, Seed = 1781;
        public int Week = 1, Day = 1, Marks, Lease, Face, Tool, Plant, Ride, Hands, Beats, Cycles, TotalCycles, Samples;
        // One-based shift of first recovery for each survey plate. A zero
        // denotes an empty mount. The photographic album never sells gold.
        public int[] Plates=new int[Sites.Length];
        public int Prints {
            get {int n=0;foreach(int shift in Plates)if(shift>0)n++;return n;}
        }
        public bool FilePlate(int site)
        {
            if((uint)site>=Plates.Length||Awaiting||Plates[site]!=0)return false;
            Plates[site]=Shifts+1;
            return true;
        }
        public int[] Upgrades = new int[Mods.Length], Roles = new int[Team.Length], Cores = new int[Sites.Length];
        public double[] Skills = new double[Team.Length], Daily = new double[7];
        public Ticket[] Journal = new Ticket[12];
        public Certificate[] Register=new Certificate[Sites.Length*Benches];
        public FinalStatement Signed;
        FinalStatement Statement(int week)=>new FinalStatement {
            Week=week, Contracts=Contracts, Finds=Finds, Hours=Hours, TotalGold=TotalGold
        };
        public FinalStatement ClosingTotals=>Signed.Week>0?Signed:Statement(Math.Max(1,Week-1));
        public int ClosingCrew { get {
            var last=Register[Register.Length-1];
            return last?.HasOutfit==true?last.Crew:Hands;
        }}
        public void RestoreRegister()
        {
            if(Plates==null||Plates.Length==0)Plates=new int[Sites.Length];
            if(Register==null||Register.Length==0)Register=new Certificate[Sites.Length*Benches];
            // Careers that predate the register may still have a signed
            // copy in the last twelve settlements. Never invent lost totals.
            if(Journal==null||Register.Length!=Sites.Length*Benches)return;
            foreach(var note in Journal)
                if(note!=null&&note.Certified&&(uint)note.Marks<Register.Length&&note.Marks<Marks&&
                    (Register[note.Marks]?.Week??0)==0)
                    Register[note.Marks]=Certificate.From(note);
        }
        public float X = Sites[0].X - 2.86f, Z = Sites[0].Z, Heading, View = 36, Aim;
        public bool Riding, Awaiting, Won, Tutorial = true, AutoWork, Boost, Miss, NewFind;
        public Line Line;
        public Feed Feed = Feed.Steady;
        public int Valve;
        public bool RunStock;
        public bool TakingStock => RunStock && Phase==0;
        public double Money, TimeOfDay, Hours, Phase, Gold, TotalGold, WeekVolume, TotalVolume, CoverMoved,
                      WeekCover, Material, Concentrate, BenchVolume, Condition = 1, Service, Cost, Best, Rich, Largest,
                      Lost, Discovery, Combo, TimeWorking;
        public int Contracts, Finds, CacheBits, LastCache = -1, CareerBeats;
        public int DayWins, GoodToday;
        public double DayWork, DayRun, DayGoal;
        public int Shifts => (Week - 1) * 7 + Day - 1;
        public int Season => (Week - 1) / 4 % 4;
        public int Current => Math.Min(Marks / Benches, Sites.Length - 1);
        public int Cut => Math.Min(Marks, Sites.Length * Benches - 1) % Benches;
        public int DayLength => Week == 1 ? 19 : Week == 2 ? 39 : Week == 3 ? 64 : Week == 4 ? 83 : 104;
        public double DayFraction => Limit(TimeOfDay / DayLength);
        public double WeekFraction => Awaiting ? 1 : (Day - 1 + DayFraction) / 7;
        public double Price => (81 + 7 * Math.Sin(Week * .53) + Noise(Week * 31 + Seed) * 5) * (1 + .02 * Level(Mod.Scales));
        public double WageRate => .016 * Hands;
        public static double Cents(double dollars) => Math.Round(dollars, 2, MidpointRounding.AwayFromZero);
        public double Gross => Cents(Gold * Price);
        public double Wages => Cents(Gross * WageRate);
        public double Expenses => Cents(Cost);
        public double Payable => Cents(Math.Max(0, Gross - Wages - Expenses));
        public double Target => Sites[Current].Target * (Marks == 0 ? .145 : Marks == 1 ? .455 :
                                Marks == 2 ? 1.32 : Marks == 3 ? 2.5 : 2.35 + .037 * Current)
                              * (1 + .13 * Cut);
        public double Cover => Target * Sites[Current].Cover * (.72 + Cut * .17);
        public double Remaining => Math.Max(0, Cover - CoverMoved);
        public double Progress => Limit((CoverMoved + BenchVolume) / Math.Max(.01, Target + Cover));
        public bool Ready => !Won && Lease == Current && BenchVolume >= Target && Remaining <= .000001;
        public int Level(Mod id) => Upgrades[(int)id];
        public bool IsDigging => Tool >= 3;
        public bool IsCover => Face == Current && Remaining > .000001;
        public double CycleTime => SecondsPerPass(Tool);
        public double TravelSpeed => Riding ? Rides[Ride].Rate * (1 + .05 * Level(Mod.Tires)) : Rides[0].Rate;
        public double Remote => Hands == 0 ? 0 : Math.Min(.93, (.35 + .035 * Hands) * (1 + .05 * Level(Mod.Dispatch)));
        public int Contract => (Week - 1) % 6;
        public double ContractTarget => (Contract == 0 ? (Week == 1 ? 3 : 13) : Contract == 1 ? .82 * DayLength * 7 :
             Contract == 2 ? 1.52 * Sites[Lease].Target : Contract == 3 ? 18 : Contract == 4 ? 1 : 1.1 * Sites[Lease].Target * Sites[Lease].Grade);
        public double ContractValue => Contract == 0 ? Beats : Contract == 1 ? TimeWorking : Contract == 2 ? WeekVolume :
            Contract == 3 ? Largest : Contract == 4 ? Samples : Gold;
        public bool ContractMet => ContractValue >= ContractTarget;
        public static readonly string[] Jobs = { "Perfect passes", "Full shift", "Move gravel", "Hot streak", "Field survey", "Rich run" };
        public double ContractPrize => Math.Round((Week == 1 ? 24 : 38 + Sites[Lease].Target * Sites[Lease].Grade * 9) * (1 + .015 * Math.Min(20, Contracts)));
        public double BalancePoint => .66 + .10 * Math.Sin((TotalCycles + Seed) * 1.84);
        public double Window => .085 + .004 * Math.Min(9, Combo) + (Tool < 3 ? .024 : 0);
        public double Tailings => Math.Max(0, WeekVolume - Gold / 19300000);
        public int AssayMask(int site) => Cores[site];
        public bool Sampled(int site, Line line) => (Cores[site] & 1 << (int)line) != 0;
        // An advance survey belongs to the discovery cut of that particular
        // claim. Only a certificate on that claim can expose the next bench.
        public int BenchAt(int site) => site > Current ? 0 : site < Current ? Benches - 1 : Cut;
        public int Quality(int site, Line line) => ((int)line + (int)(Hash((uint)(Seed + site * 123 + BenchAt(site) * 11)) % 3)) % 3;
        public double Seam(int site, Line line) => !Sampled(site,line) ? 1 : (.95 + Quality(site,line) * .18) * (1 + .04 * Level(Mod.Radar));
        public double GradeAt(int site, Line line) => Sites[site].Grade * Seam(site,line) *
                (line == Line.Channel ? 1 + .03 * Level(Mod.Survey) : 1) *
                (site < Current ? .91 : 1 + .075 * BenchAt(site));
        public int BestCore(int site)
        {
            int best=-1;
            for (int i=0;i<Lines.Length;i++)
                if (Sampled(site,(Line)i) && (best<0 || GradeAt(site,(Line)i)>GradeAt(site,(Line)best)))
                    best=i;
            return best;
        }
        public Sky Forecast(int shiftOffset = 0)
        {
            int index = Shifts + shiftOffset;
            if (index < 2) return Sky.Fair;
            int season = index / 28 % 4;
            double p = Noise(Seed + index * 109);
            if (p < .33) return Sky.Fair;
            if (p < .61) return season == 0 ? Sky.Rain : season == 1 ? Sky.Heat : season == 2 ? Sky.Wind : Sky.Frost;
            return (Sky)(1 + (Hash((uint)(index + Seed * 71)) % 5));
        }
        public Sky Weather => Forecast();
        public double Staffing(TaskRole task)
        {
            double sum = 0;
            for (int i = 0; i < Hands; ++i)
                if (Roles[i] == (int)task)
                    sum += (Team[i].Rate == Roles[i] ? 1.3 : 1) * (1 + Skills[i] * .35);
            return Math.Sqrt(sum) * (1 + .06 * Level(Mod.Tents));
        }
        // Daily dispatches are optional. The player may switch the priority as conditions change.
        public static readonly string[] Briefs = { "Hit the pocket", "Run clean", "Push volume", "Walk the line" };
        public int Brief => (Shifts + (Seed % 3)) % 4;
        public double BriefTarget => Brief == 0 ? Math.Min(6, DayLength / 6) : Brief == 1 ? DayLength * .65 :
                                     Brief == 2 ? DayLength * Math.Min(Diggers[Tool].Rate, Plants[Plant].Rate) * .92 : 1;
        public double BriefValue => Brief == 0 ? GoodToday : Brief == 1 ? DayWork : Brief == 2 ? DayRun : DayGoal;
        public bool BriefMet => BriefValue >= BriefTarget;
        public double Supply => Weather == Sky.Heat ? .72 + .05 * Level(Mod.Fans) : Weather == Sky.Rain ? 1.1 :
                                Weather == Sky.Frost ? .84 : 1;
        public const int ValveTravel = 7;
        public bool HasValve => Plant > 0;
        public double Gate => HasValve ? 1 + Valve * .05 : 1;
        public double Water => Supply * Gate * (1 + .06 * Level(Mod.Pump));
        // A tuning model for the current mat. The larger pump adds capacity
        // across more channels. The bypass adjusts water per channel.
        double Sticky => Sites[Face].Clay * (1 - .12 * Level(Mod.Hose));
        public double WaterDemand => .965 + .14 * Sticky + (Feed == Feed.Push ? .17 : Feed == Feed.Careful ? -.10 : 0);
        public double Slurry => 4 * Supply * Gate / WaterDemand;
        public int BalancedValve => (int)Limit(Math.Round((WaterDemand/Supply-1)*20),-ValveTravel,ValveTravel);
        public double ScourLoss
        {
            get {
                if(!HasValve)return 0;
                double delta=Slurry*.25-1;
                double edge=Math.Max(0,Math.Abs(delta)-.055);
                return Math.Min(.37,edge*edge*(delta>0?1.21:.98+Sticky*.21));
            }
        }
        public double RunningRate => (.004 * Tool + .0025 * Plant + (Plant>=2?.049*Math.Max(0,Gate-1):0)) *
                                    (1 - .07 * Level(Mod.Fuel));
        public double CutRate => Diggers[Tool].Rate * (1 + .05 * Level(Mod.Rake) +
                                   (IsDigging ? .05 * Level(Mod.Slew) + .04 * Level(Mod.Reserve) : 0))
                                * (1 + .157 * Staffing(TaskRole.Cut)) * (.7 + .30 * Condition)
                                * (Weather == Sky.Rain ? .79 + .033 * Level(Mod.Tracks) : 1)
                                * ((Weather == Sky.Frost || Weather == Sky.Fog) ? .85 + .09 * Level(Mod.Lamps) : 1);
        public double Flow => Plants[Plant].Rate * Water * (1 + .05 * Level(Mod.Sieve) + .04 * Level(Mod.Shaker))
                              * (1 + .157 * Staffing(TaskRole.Wash)) * (.78 + .22 * Condition)
                              * (Material > 0 ? 1 + .06 * Level(Mod.Conveyor) : 1);
        public double Throttle => Feed == Feed.Careful ? .82 : Feed == Feed.Push ? 1.33 : 1;
        public double Recovery
        {
            get
            {
                double clay = Sticky;
                double speed = Feed == Feed.Careful ? .105 : Feed == Feed.Push ? -.135 - .2 * clay : 0;
                double capture=Limit(.677 + .03 * Level(Mod.Lip) + .02 * Level(Mod.Riffles) + .006 * Plant
                                + speed - .17 * clay / Math.Max(.4, Water) + .024 * Staffing(TaskRole.Survey), .25, .985);
                return capture*(1-ScourLoss);
            }
        }
        public double Grade => GradeAt(Face,Line);
        public double StockLimit => Math.Max(.01, Diggers[Tool].Rate * 40);
        public double Hourly => Math.Min(Flow, CutRate) * Throttle * 3600;
        public double Wear => (Tool < 2 ? 0 : (Feed == Feed.Push ? .0018 : Feed == Feed.Careful ? .00065 : .0011)
                            * (1 - .08 * Level(Mod.Tools)) / (1 + .40 * Staffing(TaskRole.Shop)));

        public int Owned(Fleet id) => id == Fleet.Dig ? Tool : id == Fleet.Plant ? Plant :
                                      id == Fleet.Ride ? Ride : id == Fleet.Crew ? Hands - 1 : Lease;
        public Item? Next(Fleet id)
        {
            int index = Owned(id) + 1;
            if (id == Fleet.Permit)
            {
                if (index >= Sites.Length) return null;
                Claim site = Sites[index];
                return new Item(site.Name, site.Ground, "Stake", site.Permit, site.Grade, index * Benches);
            }
            var list = Catalog(id);
            return index < list.Length ? list[index] : (Item?)null;
        }
        public bool Buy(Fleet id)
        {
            var item = Next(id);
            if (Awaiting || !item.HasValue || Marks < item.Value.Unlock || Money < item.Value.Price) return false;
            switch (id)
            {
                case Fleet.Dig: Tool++; Condition = 1; CancelPass(); break;
                case Fleet.Plant: Plant++; break;
                case Fleet.Ride: Ride++; break;
                case Fleet.Crew: Roles[Hands++] = (int)item.Value.Rate; break;
                case Fleet.Permit: Lease++; break;
                default: return false;
            }
            Money = Cents(Money - item.Value.Price);
            return true;
        }
        public int Fee(int index)
        {
            Kit kit = Mods[index];
            return (int)Math.Round(kit.Base * Math.Pow(kit.Growth, Upgrades[index]));
        }
        public bool Improve(int index)
        {
            if (Awaiting || index < 0 || index >= Mods.Length || Marks < Mods[index].Open ||
                Upgrades[index] >= Mods[index].Max || Money < Fee(index)) return false;
            Money = Cents(Money - Fee(index));
            Upgrades[index]++;
            return true;
        }
        public void CancelPass() { Phase = 0; RunStock = Boost = Miss = false; AutoWork = false; }
        public bool AdjustValve(int value)
        {
            if(Awaiting || !HasValve || value < -ValveTravel || value > ValveTravel)return false;
            Valve=value;
            return true;
        }
        public bool StockAvailable => Material>1e-8 && !Awaiting && Tool>0 && HasValve && AutoWork && Service<=0;
        public bool SelectStock()
        {
            if(!RunStock && !StockAvailable)return false;
            RunStock=!RunStock;
            return true;
        }
        public bool SetFace(int index)
        {
            if (Awaiting || index > Lease || index < 0 || Face == index) return false;
            // A cross-valley move cannot smuggle old high-grade stock onto a new certificate.
            Lost += Material; Material = Concentrate = 0;
            Face = index; Line = (Line)Math.Max(0,BestCore(index)); CancelPass(); return true;
        }
        public bool Sample(int site, Line line)
        {
            if (Awaiting || site < 0 || site >= Sites.Length || (uint)line >= Lines.Length || Sampled(site,line)) return false;
            Cores[site] |= 1 << (int)line;
            Samples++; DayGoal++; Rich += 3;
            if (site == Face) Line = (Line)BestCore(site);
            return true;
        }
        public bool Discover(int id)
        {
            if (id < 0 || id >= 24 || (CacheBits & 1 << id) != 0 || Awaiting) return false;
            CacheBits |= 1 << id; LastCache = id; Finds++; DayGoal++;
            Discovery += Sites[Lease].Grade * Sites[Lease].Target * .075;
            Rich += 8;
            return true;
        }
        public bool Strike()
        {
            if (Boost || Miss || !AutoWork || Awaiting || Service > 0 || Phase < .05) return false;
            if (Math.Abs(Phase - BalancePoint) <= Window)
            {
                Boost = true; GoodToday++; Combo += 1; Beats++; CareerBeats++; Largest = Math.Max(Combo, Largest);
                if ((int)Combo % 5 == 0) Rich += 3;
                return true;
            }
            Miss = true; Combo = 0;
            return false;
        }
        public bool Repair()
        {
            if (Awaiting || Service > 0 || Condition > .98 || Tool < 2) return false;
            Service = 11 / (1 + .31 * Staffing(TaskRole.Shop));
            return true;
        }

        // Fixed-time steps, no wall-clock or offline currency. Return true for a completed load.
        public bool Advance(double seconds, bool present, double caught = 1, bool hydraulic = false)
        {
            if (Awaiting || seconds <= 0) return false;
            double dt = Math.Min(seconds, DayLength - TimeOfDay);
            TimeOfDay += dt; Hours += dt / 3600;
            bool load = false;
            double effort = present && AutoWork ? 1 : Remote;
            if (Service > 0)
            {
                Service = Math.Max(0, Service - dt);
                if (Service == 0) Condition = 1;
            }
            else if (effort > 0)
            {
                TimeWorking += dt;
                if (Feed != Feed.Push && Condition >= .72) DayWork += dt;
                Condition = Limit(Condition - Wear * dt * effort);
                if (Condition <= .08) Repair();
                for (int i = 0; i < Hands; i++) Skills[i] = Limit(Skills[i] + dt / 8100);
                if(TakingStock){
                    // No new digging, strike bonus, prospecting rolls or cover
                    // removal while the wash crew clears an existing pile.
                    Wash(Flow * Throttle * dt * effort,1);
                    if(Material<=0)RunStock=false;
                }
                else if(!hydraulic)Phase += dt * effort / CycleTime;
                if (Phase >= 1)
                {
                    Phase -= 1;
                    CompleteLoad(effort == 1 ? Limit(caught) : 1);
                    if(RunStock){Phase=0;RunStock=Material>0;}
                    load = true;
                }
            }
            if (TimeOfDay + 1e-7 >= DayLength)
            {
                if (BriefMet)
                {
                    DayWins++; Rich += 4; Condition = Limit(Condition + .17);
                }
                if (Day < 7)
                {
                    ResetBrief();
                    Day++; TimeOfDay = 0;
                }
                else
                {
                    Awaiting = true; TimeOfDay = DayLength;
                }
            }
            return load;
        }

        void ResetBrief()
        {
            DayRun = DayGoal = DayWork = 0;
            GoodToday = 0;
        }

        public bool OperatorLoad(double caught, double duration)
        {
            if (!IsDigging || !AutoWork || Awaiting || RunStock || !(caught > 0 && caught <= 1) ||
                !(duration >= 2 && duration < double.PositiveInfinity)) return false;
            // Credit up to three cycle equivalents, strictly proportional to material landed.
            // This compensates for the longer hand-operated pass.
            double loads = Limit(duration / CycleTime, 1.24, 3.0);
            Boost = caught >= .8;
            if(Boost){Beats++; CareerBeats++; GoodToday++; Combo++; Largest=Math.Max(Combo,Largest);}
            CompleteLoad(1, Limit(caught)*loads);
            return true;
        }
        public bool FinishPan(double retained, double clear, double duration)
        {
            if (Tool != 0 || !AutoWork || Awaiting || !(duration >= 2.65 && duration < double.PositiveInfinity) ||
                !(retained >= 0 && retained <= 1) || !(clear >= .92 && clear <= 1)) return false;
            // Keep the same calendar and stock accounting. A longer wash has a
            // cap, so pausing over one scoop cannot fill the jar indefinitely.
            double loads = Limit(duration / CycleTime, .84, 3);
            Boost = retained >= .935 && clear >= .965;
            if (Boost) { Beats++; CareerBeats++; GoodToday++; Combo++; Largest=Math.Max(Combo,Largest); }
            CompleteLoad(1,loads,retained*clear);
            return true;
        }
        void CompleteLoad(double caught, double quantity = 1, double inPan = 1)
        {
            NewFind = false;
            double perf = quantity * (Boost ? 1.29 + .015 * Math.Min(Combo, 8) : Miss ? .90 : 1);
            if (!Boost) Combo = 0;
            double gravel = CutRate * Throttle * CycleTime * perf;
            if (IsCover)
            {
                double stripRate = 1 + Level(Mod.Teeth) * .08 + Level(Mod.Reclaim) * .05;
                double strip = Math.Min(Remaining, gravel * stripRate);
                CoverMoved += strip; WeekCover += strip;
                gravel -= strip / stripRate;
            }
            gravel = Math.Max(0, gravel);
            // Both size fractions are weighed at the intake. Spilled material
            // stays outside the stockpile, even on a completely missed pass.
            double accepted = Math.Min(gravel * caught, Math.Max(0, StockLimit - Material));
            Lost += gravel - accepted;
            double pocket = Noise(Seed + TotalCycles * 17 + Face * 237);
            if (pocket > .971 && accepted > 0)
            {
                Rich += 3; NewFind = true;
            }
            double rich = Rich > 0 ? 1.64 + .04 * Level(Mod.Laboratory) : 1;
            if (Rich > 0 && accepted > 0) Rich--;
            Concentrate += accepted * Grade * (.65 + .68 * pocket) * rich;
            Material += accepted;
            Wash(Flow * Throttle * CycleTime * perf,inPan);
            Cycles++; TotalCycles++;
            Boost = Miss = false;
        }
        void Wash(double capacity,double inPan)
        {
            double washed = Math.Min(Material, capacity);
            double fraction = Material > 0 ? washed / Material : 0;
            double grams = Concentrate * fraction * Recovery * inPan;
            Material = Math.Max(0, Material - washed);
            Concentrate *= 1 - fraction;
            if (Material < 1e-10) Material = Concentrate = 0;
            if (Face == Current) BenchVolume += washed;
            TotalVolume += washed; WeekVolume += washed; DayRun += washed;
            if (Discovery > 0 && washed > 0) { grams += Discovery; Discovery = 0; }
            Daily[Day - 1] += grams;
            Gold += grams;
            Best = Math.Max(Best, grams);
            Cost += grams * Price * RunningRate;
        }

        // Sole entry point for crediting the wallet. Idempotent across double taps and save reloads.
        public Ticket Settle()
        {
            if (!Awaiting) return null;
            var note = new Ticket {
                Week = Week, Marks = Marks, Claim = Face, Beats = Beats, Grams = Gold, Best = Best, Volume = WeekVolume,
                Stripped = WeekCover, Gross = Gross, Wages = Wages, Expenses = Expenses,
                Net = Payable, Certified = Ready, Contract = Contract, Met = ContractMet
            };
            if (note.Met) { note.Bonus = ContractPrize; note.Net += note.Bonus; Contracts++; }
            note.Net = Cents(note.Net);
            Money = Cents(Money + note.Net);
            TotalGold += Gold;
            if (note.Certified)
            {
                int finished = Current;
                var copy=Certificate.From(note);
                copy.Tool=Tool;copy.Plant=Plant;copy.Crew=Hands;copy.Passes=Cycles;
                copy.HasOutfit=true;
                Register[Marks]=copy;
                Marks++; CoverMoved = BenchVolume = 0;
                // A survey on the next lease remains valuable when it opens.
                Cores[finished] = 0;
                if (Marks == Sites.Length * Benches) { Won = true; Signed=Statement(Week); }
            }
            Journal[(Week - 1) % Journal.Length] = note;
            ResetBrief();
            Week++; Day = 1; TimeOfDay = 0; Awaiting = false;
            Array.Clear(Daily, 0, Daily.Length);
            Gold = WeekVolume = WeekCover = Cost = Lost = Best = Largest = TimeWorking = 0;
            Cycles = Samples = Beats = 0;
            Condition = Math.Min(1, Condition + .35);
            CancelPass();
            return note;
        }
    }
}
