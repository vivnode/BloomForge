namespace BloomForge.Core
{
    /* LineWin holds the results of one winning payline (the line, the symbol, how many in a row, and the credits won).
     * SpinEvaluator will create a LineWin for every line that wins, so the game can show the player what exactly 
     * happened.
     * LineWin is read-only. */
    public sealed class LineWin
    {
        // the winning payline, including its name and shape
        public Payline Line { get; }

        // the matching symbol from reel 1
        public Symbol Symbol { get; }

        // how many reels matched consecutively starting from reel 1 (range is 3-5)
        public int Count { get; }

        // what this line paid in credits (paytable multiple times the line bet)
        public int Credits { get; }

        public LineWin(Payline line, Symbol symbol, int count, int credits)
        {
            Line = line;
            Symbol = symbol;
            Count = count;
            Credits = credits;
        }
    }
}