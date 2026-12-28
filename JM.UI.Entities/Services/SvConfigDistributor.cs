using System;
using System.Collections.Generic;
using System.Linq;

namespace JM.UI.Entities.Services
{
    /// <summary>
    /// Pure daily split logic for SV Config. Operates in whole paisa (integers)
    /// so the daily amounts always sum exactly to the total.
    /// </summary>
    public static class SvConfigDistributor
    {
        public static int[] Distribute(long totalPaisa, int days, Random rng)
        {
            if (days <= 0) throw new ArgumentOutOfRangeException(nameof(days));
            if (totalPaisa < 0) throw new ArgumentOutOfRangeException(nameof(totalPaisa));
            if (rng == null) rng = new Random();

            // Build level multipliers (day 1 = 1.0).
            var levels = new double[days];
            levels[0] = 1.0;
            double level = 1.0;
            for (int i = 1; i < days; i++)
            {
                int pct = rng.Next(7, 13); // 7..12
                bool forceFall = level > 1.2;
                bool forceRise = level < 0.85;
                bool rise;
                if (forceFall) rise = false;
                else if (forceRise) rise = true;
                else rise = rng.Next(2) == 0;

                double factor = rise ? (1.0 + pct / 100.0) : (1.0 - pct / 100.0);
                level *= factor;
                levels[i] = level;
            }

            // Largest-remainder allocation in paisa.
            double sumLevels = levels.Sum();
            if (sumLevels == 0) sumLevels = 1;
            var result = new int[days];
            var remainders = new double[days];
            long allocated = 0;
            for (int i = 0; i < days; i++)
            {
                double exact = totalPaisa * levels[i] / sumLevels;
                int whole = (int)Math.Floor(exact);
                result[i] = whole;
                allocated += whole;
                remainders[i] = exact - whole;
            }
            long leftover = totalPaisa - allocated;
            // Give 1 paisa at a time to days with largest remainder.
            var order = Enumerable.Range(0, days).OrderByDescending(i => remainders[i]).ToList();
            int idx = 0;
            while (leftover > 0 && days > 0)
            {
                result[order[idx % order.Count]] += 1;
                leftover--;
                idx++;
            }
            // guard negatives
            for (int i = 0; i < days; i++) if (result[i] < 0) result[i] = 0;
            return result;
        }
    }
}
