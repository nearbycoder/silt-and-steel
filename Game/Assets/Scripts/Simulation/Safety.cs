using System;
using static Silt.Basin;

namespace Silt
{
    public static class Safety
    {
        static bool Amount(double amount)=>amount>=0 && amount<1e17;
        public static bool Valid(Operation s)
        {
            if (s == null || s.Format != 3 || s.Day < 1 || s.Day > 7 || s.Week < 1 || s.Week>10000000 || s.Seed<0 ||
                s.Marks < 0 || s.Marks > Sites.Length * Benches || s.Lease < 0 || s.Lease > s.Current ||
                s.Face < 0 || s.Face > s.Lease || s.Hands < 0 || s.Hands > Team.Length ||
                (uint)s.Tool >= Diggers.Length || (uint)s.Plant >= Plants.Length || (uint)s.Ride >= Rides.Length ||
                s.Upgrades?.Length != Mods.Length || s.Roles?.Length != Team.Length || s.Cores?.Length != Sites.Length ||
                s.Skills?.Length != Team.Length || s.Journal?.Length != 12 || s.Daily?.Length != 7 ||
                s.Register?.Length != Sites.Length*Benches || s.Plates?.Length!=Sites.Length ||
                s.Valve < -Operation.ValveTravel || s.Valve > Operation.ValveTravel ||
                (s.RunStock && (!s.AutoWork || s.Tool==0 || !s.HasValve || !(s.Material>0))) ||
                (uint)s.Feed > 2 || (uint)s.Line > 2 || (s.Awaiting && s.Day != 7)) return false;
            for (int i=0;i<s.Upgrades.Length;i++)
                if (s.Upgrades[i]<0 || s.Upgrades[i]>Mods[i].Max) return false;
            for(int i=0;i<Team.Length;i++)if((uint)s.Roles[i]>=4 || !Amount(s.Skills[i]) || s.Skills[i]>1)return false;
            foreach(int shift in s.Plates)if(shift<0||shift>s.Shifts+1)return false;
            foreach(int bits in s.Cores)if((uint)bits>=8)return false;
            foreach(double value in s.Daily)if(!Amount(value))return false;
            int lastWeek=0;
            for(int i=0;i<s.Register.Length;i++)
            {
                var c=s.Register[i];
                if(c==null||c.Week==0)continue;
                if(i>=s.Marks||c.Week<=lastWeek||c.Week>=s.Week||
                    (uint)c.Tool>=Diggers.Length||(uint)c.Plant>=Plants.Length||
                    (uint)c.Crew>Team.Length||c.Passes<0||c.Hits<0||
                    !Amount(c.Grams)||!Amount(c.Washed)||!Amount(c.Best)||!Amount(c.Net))return false;
                lastWeek=c.Week;
            }
            var roll=s.Signed;
            if(roll.Week!=0 && (!s.Won || roll.Week<=0 || roll.Week!=s.Register[s.Register.Length-1]?.Week ||
                !Amount(roll.TotalGold) || roll.TotalGold>s.TotalGold || !Amount(roll.Hours) || roll.Hours>s.Hours ||
                (uint)roll.Contracts>s.Contracts || (uint)roll.Finds>s.Finds))return false;
            foreach(var note in s.Journal)
            {
                if(note==null||note.Week==0)continue;
                if(note.Week<1||note.Week>=s.Week||(uint)note.Claim>=Sites.Length||(uint)note.Contract>=Operation.Jobs.Length||
                 !Amount(note.Volume)||!Amount(note.Grams)||!Amount(note.Net)||!Amount(note.Bonus)||!Amount(note.Wages)||!Amount(note.Expenses))return false;
            }
            if((uint)s.Finds>24 || (uint)s.CacheBits>0xffffff || s.LastCache < -1 || s.LastCache>=24||s.Won!=(s.Marks==Sites.Length*Benches)||s.TotalCycles<0 || s.Cycles<0 ||
                s.GoodToday<0 || s.Beats<0 || s.Samples<0 || s.Contracts<0 || s.DayWins<0)return false;
            if(!Amount(s.Hours)||!Amount(s.WeekVolume)||!Amount(s.Cost)||!Amount(s.BenchVolume)||!Amount(s.WeekCover)||
               !Amount(s.TotalGold)||!Amount(s.TotalVolume)||!Amount(s.Material)||!Amount(s.Concentrate)||!Amount(s.DayRun)||
               !Amount(s.DayGoal)||!Amount(s.DayWork)||!Amount(s.Lost)||!Amount(s.Largest)||!Amount(s.TimeWorking)||
               !Amount(s.Service)||!Amount(s.Rich)||!Amount(s.Discovery)||!Amount(s.Combo)||!Amount(s.Best)||
               !Amount(s.CoverMoved)||!Amount(s.Condition)||s.Condition>1||!(Math.Abs(s.Heading)<1e9)||!(Math.Abs(s.View)<1e9))return false;
            return Math.Abs(s.Aim)<=31 && Math.Abs(s.X)<=HalfWidth+2 && Math.Abs(s.Z)<=HalfLength+2 &&
                s.TimeOfDay>=0 && s.TimeOfDay<=s.DayLength && Amount(s.Money) &&
                Amount(s.Gold) && s.Phase>=0 && s.Phase<=1.001;
        }
    }
}
