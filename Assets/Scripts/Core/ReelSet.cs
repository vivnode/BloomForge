using System;

namespace BloomForge.Core
{
    /* There are five spinning reels in Bloom Forge. Each reel is a strip, which is a fixed loop of symbols in order.
     * On every spin, the game uses PickStops, which uses the random number source to choose where each reel stops,
     * and GetGrid, which reads the stopped symbol plus the next two on each reel. 
     * Each reel strip wraps past the end to build the 5x3 grid the player sees.
     * How often each symbol appears on a strip controls how often it lands (the higher the pay, the rarer the symbol),
     * which, together with the paytable, sets the game's RTP. */
    public sealed class ReelSet
    {
        private readonly Symbol[][] _strips;

        public ReelSet(Symbol[][] strips)
        {
            // one strip per reel, each long enough to fill the 3 visible rows
            if (strips == null || strips.Length != Paylines.ReelCount)
            {
                throw new ArgumentException("Need exactly one strip per reel.", nameof(strips));
            }
            foreach (Symbol[] strip in strips)
            {
                if (strip == null || strip.Length < Paylines.RowCount)
                {
                    throw new ArgumentException("Each strip needs at least 3 symbols.", nameof(strips));
                }
            }
            _strips = strips;
        }

        // picks a random stop position on each reel
        public int[] PickStops(IRandom random)
        {
            int[] stops = new int[Paylines.ReelCount];
            for (int r = 0; r < Paylines.ReelCount; r++)
            {
                // each reel can stop anywhere on its strip
                stops[r] = random.Next(_strips[r].Length);
            }
            return stops;
        }

        // builds the 5x3 grid: grid[reel, row]; the stop is the top row; the next two follow it
        public Symbol[,] GetGrid(int[] stops)
        {
            // each reel needs one stop position
            if (stops == null || stops.Length != Paylines.ReelCount)
            {
                throw new ArgumentException("Need exactly one stop per reel.", nameof(stops));
            }
            // each stop must be a real position on its reel's strip.
            for (int r = 0; r < Paylines.ReelCount; r++)
            {
                if (stops[r] < 0 || stops[r] >= _strips[r].Length)
                {
                    throw new ArgumentOutOfRangeException(nameof(stops), $"Reel {r + 1} stop must be 0 to {_strips[r].Length - 1}.");
                }
            }
            // create an empty 5x3 grid, then fill it one reel at a time
            Symbol[,] grid = new Symbol[Paylines.ReelCount, Paylines.RowCount];
            for (int r = 0; r < Paylines.ReelCount; r++)
            {
                Symbol[] strip = _strips[r];
                for (int row = 0; row < Paylines.RowCount; row++)
                {
                    // wrap past the end of the strip
                    grid[r, row] = strip[(stops[r] + row) % strip.Length];
                }
            }
            return grid;
        }
    }
}