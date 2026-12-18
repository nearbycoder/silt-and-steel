using System;

namespace Silt
{
    // Units are metres, loose cubic metres, grams and simulated dollars.
    public sealed class Claim
    {
        public readonly string Name, Ground, Story;
        public readonly float X, Z;
        public readonly double Grade, Cover, Clay, Target;
        public readonly int Permit;
        public Claim(string name, string ground, string story, int z, float bank, double grade, double cover,
                     double clay, double target, int permit)
        {
            Name = name; Ground = ground; Story = story; Z = z;
            X = Basin.River(z) + Math.Sign(bank) * (Basin.Width(z) + Math.Abs(bank));
            Grade = grade; Cover = cover; Clay = clay; Target = target; Permit = permit;
        }
    }

    public enum TaskRole { Cut, Wash, Survey, Shop }
    public enum Line { Bar, Channel, Shelf }
    public enum Feed { Careful, Steady, Push }
    public enum Sky { Fair, Rain, Heat, Fog, Frost, Wind }
    public enum Fleet { Dig, Plant, Ride, Crew, Permit }
    public enum Mod { Lip, Rake, Riffles, Pump, Teeth, Slew, Sieve, Hose, Tracks, Tires, Radar, Tents,
                      Tools, Fuel, Scales, Survey, Conveyor, Reclaim, Dispatch, Lamps, Shaker, Laboratory, Reserve, Fans }

    public readonly struct Item
    {
        public readonly string Name, Detail, Model;
        public readonly int Price, Unlock;
        public readonly double Rate;
        public Item(string name, string detail, string model, int price, double rate, int unlock = 0)
        { Name = name; Detail = detail; Model = model; Price = price; Rate = rate; Unlock = unlock; }
    }

    public readonly struct Kit
    {
        public readonly string Name, Detail;
        public readonly int Base, Max, Open;
        public readonly double Growth;
        public Kit(string name, string detail, int price, int max, double growth, int open = 0)
        { Name = name; Detail = detail; Base = price; Max = max; Open = open; Growth = growth; }
    }

#if UNITY_7000_0_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public static class Basin
    {
        public const int Benches = 4;
        public const double Oz = 31.1034768;
        public const float HalfWidth = 2100, HalfLength = 2480;
        public static float River(float z) => (float)(195 * Math.Sin(z * .0034) + 57 * Math.Sin(z * .009 + 1.15)
                                                    + 19 * Math.Sin(z * .0175));
        public static float Width(float z) => (float)(15 + 3.7 * Math.Sin(.022 * z) + 1.75 * Math.Cos(.011 * z));
        public static readonly Claim[] Sites = {
            new Claim("Alder Bend", "Creek gravel", "Fine flakes collect behind the alder roots. Start on the inside of the bend.", -2010, 2.6f, 9.2, 0, .04, 1.12, 0),
            new Claim("Split Timber", "Buried bar", "A spring flood laid bare the roots of the old timber crossing.", -1740, 34, 6.8, .10, .12, 2.8, 640),
            new Claim("Heron Flats", "Blue clay", "Blue clay rolls into balls in the drum. Give it plenty of water.", -1450, -58, 5.6, .17, .67, 5.3, 1350),
            new Claim("Ox Bow", "Point bar", "The creek left this horseshoe dry fifty winters ago. Check the narrow neck.", -1180, -144, 4.3, .13, .24, 9.5, 2500),
            new Claim("Copper Mill", "Mill tailings", "The old mill threw out fine gold. Clean riffles are worth the trouble here.", -875, 96, 3.05, .08, .52, 17, 4100),
            new Claim("Switchback", "Glacial till", "Big rounded cobbles guard the old channel below the moraine.", -645, 300, 2.94, .30, .18, 29, 6200),
            new Claim("Larkspur", "High bench", "The flowers mark a seam of ancient river sand above the modern creek.", -396, -195, 2.36, .21, .32, 49, 9700),
            new Claim("Cold Iron", "Black sand", "Magnetic sand fills the mats. Slow the feed for a cleaner run.", -125, 69, 2.18, .15, .72, 78, 13900),
            new Claim("Warden Gate", "Boulder fan", "A buried waterfall sits under a pile of broken granite.", 145, -460, 1.92, .37, .15, 118, 20200),
            new Claim("West Spur", "Hill wash", "Follow the rust line through the old spruce forest.", 574, -650, 1.64, .27, .48, 183, 28300),
            new Claim("Foxfire", "Cemented gravel", "The cream band sets like concrete after a frost. Keep the teeth sharp.", 437, 385, 1.51, .39, .44, 276, 39500),
            new Claim("Delta Nine", "Flood silt", "The channel forks nine ways under a thin skin of silt.", 818, 115, 1.29, .08, .82, 410, 56700),
            new Claim("Raven Stair", "Bedrock steps", "Coarse gold hides in the stair edges below the bluff.", 1180, -365, 1.26, .28, .29, 590, 79000),
            new Claim("Juniper Pass", "Frozen gravel", "Ice lenses cap a broad, deep run of pay.", 1540, 710, 1.18, .43, .38, 845, 109000),
            new Claim("The Narrows", "Canyon fill", "The tight canyon floor leaves little room for tailings.", 1790, -495, 1.12, .32, .61, 1190, 157000),
            new Claim("Crown Divide", "Ancient channel", "An entire fossil river runs below the divide. Close the last four cuts and restore the basin.", 2130, 325, 1.41, .46, .57, 1670, 232000)
        };

        public static readonly string[] Cuts = { "Discovery", "Lower cut", "Deep run", "Bedrock" };
        public static readonly string[] Seasons = { "Breakup", "High sun", "Fall run", "First frost" };
        public static readonly string[] Roles = { "Digging", "Washing", "Sampling", "Repairs" };
        public static readonly string[] Weather = { "Clear", "Rain", "Heat", "Mist", "Frost", "Wind" };
        public static readonly string[] Lines = { "Inside bar", "Old channel", "High shelf" };

        // Rate of production for one operator. Upstream and downstream can bottleneck independently.
        public static readonly Item[] Diggers = {
            new Item("Steel pan", "Wash by hand at the creek", "Miner", 0, .00255),
            new Item("Gravel shovel", "Shovel into a classifier", "Miner", 46, .0056),
            new Item("Power shovel", "A portable powered scoop", "Miner", 575, .0107, 1),
            new Item("Pika 16", "Compact crawler excavator", "Mini", 1470, .020, 4),
            new Item("Pika 28", "Wide bucket mini excavator", "Mini", 3200, .035, 8),
            new Item("Grouse 50", "Articulated wheel loader", "Loader", 5100, .058, 12),
            new Item("Grouse 90", "High lift bucket loader", "Loader", 7800, .093, 16),
            new Item("Wapiti 120", "Tracked hydraulic excavator", "Excavator", 11600, .145, 20),
            new Item("Wapiti 180", "Reinforced hydraulic arm", "Excavator", 18500, .222, 24),
            new Item("Bison 220", "Heavy aggregate loader", "Loader", 26800, .326, 28),
            new Item("Moraine 270", "Reinforced boom plates", "Excavator", 37900, .49, 32),
            new Item("Moraine 320", "Deep cut bucket", "Excavator", 52900, .708, 36),
            new Item("Atlas 430", "Twin-ram quarry boom", "Shovel", 75000, 1.03, 40),
            new Item("Atlas 560", "Heavy production shovel", "Shovel", 108000, 1.48, 44),
            new Item("Summit 700", "Armoured quarry crawler", "Shovel", 154000, 2.15, 48),
            new Item("Summit 900", "Extended rock bucket", "Shovel", 220000, 3.1, 52),
            new Item("Continental", "High-wall mining shovel", "Shovel", 315000, 4.5, 56)
        };
        public static readonly Item[] Plants = {
            new Item("Pan riffles", "One careful wash at a time", "Pan", 0, .0027),
            new Item("Stream sluice", "A cedar box with steel riffles", "Sluice", 67, .0062),
            new Item("Highbanker", "Raised screen and pump", "Banker", 460, .012, 1),
            new Item("Drift 4", "Compact wet screen", "Banker", 1260, .022, 4),
            new Item("Drift 8", "Double deck shaker", "Shaker", 2800, .039, 8),
            new Item("Drum 12", "Rotary drum and spray bars", "Trommel", 4200, .065, 12),
            new Item("Drum 18", "Twin mats and grizzly", "Trommel", 6950, .105, 16),
            new Item("Aurora 25", "High volume shaker deck", "Shaker", 10700, .166, 20),
            new Item("Aurora 40", "Wide screen and tail stacker", "Shaker", 15800, .253, 24),
            new Item("Cascade 55", "Long barrel scrubber", "Trommel", 23900, .370, 28),
            new Item("Cascade 80", "Split discharge trommel", "Trommel", 32800, .56, 32),
            new Item("Cathedral", "Dual scrubber and sluices", "Twin", 47600, .81, 36),
            new Item("Palisade", "Twin drum recovery train", "Twin", 69000, 1.19, 40),
            new Item("North Wall", "Four pass fines recovery", "Twin", 96000, 1.7, 44),
            new Item("Headwaters", "High pressure twin trommel", "Twin", 139000, 2.46, 48),
            new Item("Monarch", "Industrial scrubber line", "Twin", 191000, 3.6, 52),
            new Item("Meridian", "Parallel recovery circuits", "Twin", 275000, 5.15, 56)
        };
        public static readonly Item[] Rides = {
            new Item("Work boots", "Walk the valley", "Miner", 0, 3.9),
            new Item("Trail 250", "Four-wheel ATV", "Quad", 79, 14.5),
            new Item("Trail 500", "All-terrain quad", "Backtrail", 880, 19, 2),
            new Item("Scout 4x4", "Four-wheel drive pickup", "Pickup", 4900, 24, 10),
            new Item("Ridge V8", "Off-road crew cab", "Longbed", 23500, 31, 24),
            new Item("Rally Special", "Long travel suspension", "Racer", 89500, 39, 42)
        };
        public static readonly Item[] Team = {
            new Item("Mika Vale", "Sluice hand", "Miner", 210, 1, 1),
            new Item("Cal Soto", "Shovel operator", "Miner", 940, 0, 3),
            new Item("Bea Wynn", "Field geologist", "Miner", 2400, 2, 6),
            new Item("Ren Holt", "Diesel mechanic", "Miner", 5400, 3, 10),
            new Item("Ash Kaur", "Plant operator", "Miner", 10800, 1, 15),
            new Item("Kit Reed", "Loader driver", "Miner", 18600, 0, 20),
            new Item("Tess Bell", "Survey lead", "Miner", 32400, 2, 26),
            new Item("Indy Du", "Hydraulics tech", "Miner", 48500, 3, 32),
            new Item("Jo Mensah", "Dredge operator", "Miner", 74300, 0, 37),
            new Item("Pax Burns", "Metallurgist", "Miner", 96500, 1, 43),
            new Item("Ari Moss", "Grade control", "Miner", 137000, 2, 50),
            new Item("Luz Gale", "Shift engineer", "Miner", 199000, 3, 55)
        };
        public static readonly Kit[] Mods = {
            new Kit("Pan lip", "+3% fine gold recovery", 24, 5, 2.75),
            new Kit("Hard edge", "+5% digging speed", 35, 10, 2.55),
            new Kit("Riffle mats", "+2% gold recovery", 65, 7, 3.1, 1),
            new Kit("Intake pump", "+6% plant flow", 105, 10, 2.45, 1),
            new Kit("Bucket teeth", "+8% stripping speed", 340, 9, 2.4, 3),
            new Kit("Swing bearing", "+5% machine digging", 725, 8, 2.32, 4),
            new Kit("Grizzly bars", "+5% screened volume", 420, 9, 2.4, 3),
            new Kit("Spray bars", "Reduce clay losses by 12%", 850, 7, 2.5, 5),
            new Kit("Track shoes", "Reduce rain slowdown by 16%", 1200, 6, 2.9, 6),
            new Kit("Mud tires", "+5% vehicle speed", 280, 8, 2.6, 2),
            new Kit("Core drill", "+4% to sampled gold grade", 700, 8, 2.52, 4),
            new Kit("Bunkhouse", "+6% crew efficiency", 380, 10, 2.28, 2),
            new Kit("Field shop", "Reduce wear by 8%", 950, 8, 2.44, 5),
            new Kit("Fuel tanks", "Cut running costs by 7%", 1570, 8, 2.3, 7),
            new Kit("Refining table", "+2% sale price", 2300, 7, 2.3, 8),
            new Kit("Test pits", "+3% channel grade", 3450, 8, 2.13, 10),
            new Kit("Conveyor", "+6% stockpile processing", 5800, 8, 2, 14),
            new Kit("Dozer blade", "+5% cover removal", 6500, 8, 2, 16),
            new Kit("Dispatch radio", "+5% remote crew output", 7500, 7, 2.18, 18),
            new Kit("Floodlights", "+9% in mist or frost", 9200, 6, 2.4, 21),
            new Kit("Vibrating deck", "+4% all wash speeds", 16500, 7, 1.92, 27),
            new Kit("Assay lab", "+4% gold in rich pockets", 29000, 6, 1.97, 32),
            new Kit("Reserve fleet", "+4% excavator output", 48000, 6, 1.86, 38),
            new Kit("Heat exchangers", "Reduce heat losses by 18%", 69000, 5, 1.84, 44)
        };

        public static float MachineScale(string model) => model == "Mini" ? .81f : model == "Shovel" ? 1.125f : 1;
        public static double SecondsPerPass(int tool) => tool == 0 ? 3.15 : tool < 3 ? 3.6 : Diggers[tool].Model == "Loader" ? 8.3 : 8.8;
        public static Item[] Catalog(Fleet f) => f == Fleet.Dig ? Diggers : f == Fleet.Plant ? Plants :
                                               f == Fleet.Ride ? Rides : Team;
        public static double Limit(double x, double lo = 0, double hi = 1) => Math.Max(lo, Math.Min(x, hi));
        public static uint Hash(uint key)
        {
            unchecked {
                key ^= key >> 16; key *= 0x7feb352d; key ^= key >> 15; key *= 0x846ca68b; return key ^ (key >> 16);
            }
        }
        public static double Noise(int key) => Hash(unchecked((uint)key)) / (double)uint.MaxValue;
    }
}
