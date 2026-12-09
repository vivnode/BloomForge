using System;
using System.Collections.Generic;

namespace BloomForge.Core
{
    public sealed class Paytable
    {
        /* Payout for 3, 4 and 5 matching symbols in a row, as a multiple of the bet on that line. 
         * Rarer symbols pay more.
         * Sun (wild) and Fertilizer (scatter) are left out because they do not use line pays. */
        private readonly Dictionary<Symbol, int[]> _linePays = new Dictionary<Symbol, int[]>
        {
            { Symbol.Flower,    new[] { 20, 80, 400 } },
            { Symbol.Butterfly, new[] { 12, 40, 150 } },
            { Symbol.Mushroom,  new[] {  8, 25,  80 } },
            { Symbol.Acorn,     new[] {  5, 15,  40 } },
            { Symbol.Leaf,      new[] {  3, 10,  25 } },
        };

        /* Returns the payout for a run of matching symbols on one payline, as a multiple of the line bet. */
        public int GetLinePayout(Symbol symbol, int count)
        {
             // if count exceeds 5, report an error
            if (count > 5 || count < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(count), "A line count must be 1-5.");
            }
            // fewer than 3 in a row never pays
            if (count < 3)
            {
                return 0;
            }
            // sun and fertilizer have no line pays
            if (!_linePays.ContainsKey(symbol))
            {
                return 0;
            }
            // index 0, 1, 2 holds the payout for 3, 4, 5 of a kind 
            return _linePays[symbol][count - 3];
        }

        /* Returns the instant scatter win for fertilizers anywhere on the grid, as a multiple of the total bet. */
        public int GetScatterPayout(int fertilizerCount)
        {
            ValidateFertilizerCount(fertilizerCount);

            // rarer to get more fertilizer, so increase multiple by x5 
            if (fertilizerCount == 3)
            {
                return 2;
            }
            if (fertilizerCount == 4)
            {
                return 10;
            }
            if (fertilizerCount == 5)
            {
                return 50;
            } 
            // less than 3 fertilizers pay nothing
            return 0;
        }

        /* Returns how many Bloom Spins (free spins) the fertilizers award. */
        public int GetFreeSpinsAwarded(int fertilizerCount)
        {
            ValidateFertilizerCount(fertilizerCount);
            // bloom spins awarded for 3, 4 , or 5 fertilizers
            if (fertilizerCount == 3)
            {
                return 8;
            }
            if (fertilizerCount == 4)
            {
                return 12;
            }
            if (fertilizerCount == 5)
            {
                return 15;
            } 
            // fewer than 3 fertilizers does not trigger bloom spims
            return 0;
        }
        /* Each reel shows at most one fertilizer, so 0-5 is the only allowed range. */
        private static void ValidateFertilizerCount(int fertilizerCount)
        {
            if (fertilizerCount < 0 || fertilizerCount > 5)
            {
                throw new ArgumentOutOfRangeException(nameof(fertilizerCount), "Fertilizer count must be 0-5.");
            }
        }
    }
}