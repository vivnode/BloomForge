using System.Collections.Generic;

namespace BloomForge.Core
{
    /* SpinResult holds everything one spin produced (the grid, each line win, the scatter result, and the total).
     * SpinEvaluator builds this and the game reads it to update the balance and the screen. 
     * Keeping the whole result together means the game never has to recalculate the data, and a spin can
     * be logged and reproduced later.
     * Read-only once created. */
    public sealed class SpinResult
    {   
        // the 5x3 grid of symbols the player saw: Grid[reel, row]
        public Symbol[,] Grid { get; }

        // every payline that won on this spin (empty if none did)
        public IReadOnlyList<LineWin> LineWins { get; }

        // how many Fertilizers appeared anywhere on the grid (range is 0-5)
        public int FertilizerCount { get; }

        // the instant scatter win in credits (scatter multiple times the total bet)
        public int ScatterCredits { get; }
        
        // how many Bloom Spins this spin awarded (0, 8, 12 or 15)
        public int FreeSpinsAwarded { get; }

        // all line wins plus the scatter win in credits
        public int TotalCredits { get; }

        public SpinResult(Symbol[,] grid, List<LineWin> lineWins, int fertilizerCount,
                          int scatterCredits, int freeSpinsAwarded, int totalCredits)
        {
            Grid = grid;
            LineWins = lineWins;
            FertilizerCount = fertilizerCount;
            ScatterCredits = scatterCredits;
            FreeSpinsAwarded = freeSpinsAwarded;
            TotalCredits = totalCredits;
        }
    }
}