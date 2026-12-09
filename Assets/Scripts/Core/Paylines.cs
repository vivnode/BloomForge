namespace BloomForge.Core
{
    /* These are the 10 fixed paylines that Bloom Forge checks on every spin, starting from left to right.
     * The grid size is defined as 5 reels by 3 rows. */
    public static class Paylines
    {
        // grid size 
        public const int ReelCount = 5; 
        public const int RowCount = 3; 

        // each row list gives this payline's row on reels 1-5 
        public static readonly Payline[] All =
        {
            new Payline("Top", new [] {0, 0, 0, 0, 0}),
            new Payline("Middle", new [] {1, 1, 1, 1, 1}),
            new Payline("Bottom", new [] {2, 2, 2, 2, 2}),
            new Payline("V", new [] {0, 1, 2, 1, 0}),
            new Payline("Inverted V", new [] {2, 1, 0, 1, 2}),
            new Payline("Slide Down", new [] {0, 0, 1, 2, 2}),
            new Payline("Slide Up", new [] {2, 2, 1, 0, 0}),
            new Payline("Dip Down", new [] {1, 2, 2, 2, 1}),
            new Payline("Dip Up", new [] {1, 0, 0, 0, 1}),
            new Payline("Zigzag", new [] {1, 2, 1, 0, 1})  
        };
    }
}
