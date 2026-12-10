using System.Collections.Generic;

namespace BloomForge.Core
{
    /* SpinEvaluator looks at a finished grid and calculates what it pays; it checks all 10 paylines for matching 
     * symbols starting from reel 1, then keeps a count. 
     * Sun is a wild symbol which counts as a match for any symbol.
     * Fertilizers anywhere on the grid are for the scatter bonus.
     * It never picks random numbers, as the same grid always gives the same result. */
    public sealed class SpinEvaluator
    {
        // the paytable we ask for payouts; set once and never changed
        private readonly Paytable _paytable;

        public SpinEvaluator(Paytable paytable)
        {
            _paytable = paytable;
        }

        public SpinResult Evaluate(Symbol[,] grid, int lineBet)
        {
            // every payline is always active, so the total bet is the line bet times the number of lines
            int totalBet = lineBet * Paylines.All.Length;

            // collects every winning line so the game can show the player exactly what paid
            List<LineWin> lineWins = new List<LineWin>();

            // running total of credits won from paylines (the scatter is added separately at the end)
            int lineCredits = 0;

            // check each of the 10 paylines one at a time
            foreach (Payline line in Paylines.All)
            {
                // The symbol on reel 1 of this line sets what we're matching.
                Symbol first = grid[0, line.Rows[0]];

                // the first symbol already counts as 1 in a row
                int count = 1;

                // if this reel continues the run, count it, otherwise, stop the loop 
                for (int r = 1; r < Paylines.ReelCount; r++)
                {
                    Symbol s = grid[r, line.Rows[r]];

                    if (s == first || s == Symbol.Sun)
                    {
                        count += 1;
                    }
                    else
                    {
                        break;
                    }
                }

                // the paytable gives a multiple of the line bet; multiplying by lineBet turns it into credits
                int multiple = _paytable.GetLinePayout(first, count);
                int credits = multiple * lineBet;

                if (credits > 0)
                {
                    lineWins.Add(new LineWin(line, first, count, credits));
                    lineCredits += credits;
                }
            }

            // the scatter ignores paylines: count every fertilizer anywhere on the 5x3 grid
            int fertilizerCount = 0;

            for (int r = 0; r < Paylines.ReelCount; r++)
            {
                for (int row = 0; row < Paylines.RowCount; row++)
                {
                    if (grid[r, row] == Symbol.Fertilizer)
                    {
                        fertilizerCount += 1;
                    }
                }
            }

            // the scatter pays a multiple of the TOTAL bet (not the line bet)
            int scatterCredits = _paytable.GetScatterPayout(fertilizerCount) * totalBet;
            int freeSpins = _paytable.GetFreeSpinsAwarded(fertilizerCount);

            // combine everything the spin produced into one read-only result
            return new SpinResult(grid, lineWins, fertilizerCount, scatterCredits, freeSpins,
                                  lineCredits + scatterCredits);
        }
    }
}