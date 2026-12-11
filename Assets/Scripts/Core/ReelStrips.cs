namespace BloomForge.Core
{
    /* Disclaimer: I used Claude to create a Python script to tune the RTP toward 94%.
     * I plan to verify it with my own C# simulator, built on ReelSet, as a next step. *
     * The symbols on each reel, in order, for ~94% RTP.
     * Rarer symbols appear fewer times and sun (wild) only appears on reels 2-4.
     * Each reel has at most, one fertilizer (scatter). */
    public static class ReelStrips
    {
        public static readonly Symbol[][] Rtp94 =
        {
            // Reel 1 (27 symbols)
            new[] {
                Symbol.Leaf, Symbol.Acorn, Symbol.Mushroom, Symbol.Leaf, Symbol.Butterfly, Symbol.Flower,
                Symbol.Leaf, Symbol.Acorn, Symbol.Mushroom, Symbol.Leaf, Symbol.Acorn, Symbol.Fertilizer,
                Symbol.Leaf, Symbol.Mushroom, Symbol.Butterfly, Symbol.Leaf, Symbol.Acorn, Symbol.Leaf,
                Symbol.Mushroom, Symbol.Flower, Symbol.Leaf, Symbol.Acorn, Symbol.Butterfly, Symbol.Leaf,
                Symbol.Mushroom, Symbol.Acorn, Symbol.Leaf,
            },
            // Reel 2 (28 symbols)
            new[] {
                Symbol.Leaf, Symbol.Mushroom, Symbol.Leaf, Symbol.Sun, Symbol.Acorn, Symbol.Leaf,
                Symbol.Fertilizer, Symbol.Mushroom, Symbol.Butterfly, Symbol.Leaf, Symbol.Acorn, Symbol.Leaf,
                Symbol.Mushroom, Symbol.Flower, Symbol.Leaf, Symbol.Acorn, Symbol.Butterfly, Symbol.Leaf,
                Symbol.Mushroom, Symbol.Acorn, Symbol.Leaf, Symbol.Leaf, Symbol.Acorn, Symbol.Mushroom,
                Symbol.Butterfly, Symbol.Leaf, Symbol.Flower, Symbol.Acorn,
            },
            // Reel 3 (28 symbols)
            new[] {
                Symbol.Mushroom, Symbol.Butterfly, Symbol.Leaf, Symbol.Acorn, Symbol.Leaf, Symbol.Mushroom,
                Symbol.Flower, Symbol.Leaf, Symbol.Acorn, Symbol.Butterfly, Symbol.Leaf, Symbol.Mushroom,
                Symbol.Acorn, Symbol.Leaf, Symbol.Leaf, Symbol.Acorn, Symbol.Mushroom, Symbol.Butterfly,
                Symbol.Leaf, Symbol.Flower, Symbol.Acorn, Symbol.Leaf, Symbol.Mushroom, Symbol.Leaf,
                Symbol.Sun, Symbol.Acorn, Symbol.Leaf, Symbol.Fertilizer,
            },
            // Reel 4 (28 symbols)
            new[] {
                Symbol.Leaf, Symbol.Acorn, Symbol.Butterfly, Symbol.Leaf, Symbol.Mushroom, Symbol.Acorn,
                Symbol.Leaf, Symbol.Leaf, Symbol.Acorn, Symbol.Mushroom, Symbol.Butterfly, Symbol.Leaf,
                Symbol.Flower, Symbol.Acorn, Symbol.Leaf, Symbol.Mushroom, Symbol.Leaf, Symbol.Sun,
                Symbol.Acorn, Symbol.Leaf, Symbol.Fertilizer, Symbol.Mushroom, Symbol.Butterfly, Symbol.Leaf,
                Symbol.Acorn, Symbol.Leaf, Symbol.Mushroom, Symbol.Flower,
            },
            // Reel 5 (27 symbols)
            new[] {
                Symbol.Acorn, Symbol.Mushroom, Symbol.Leaf, Symbol.Butterfly, Symbol.Flower, Symbol.Leaf,
                Symbol.Acorn, Symbol.Mushroom, Symbol.Leaf, Symbol.Acorn, Symbol.Fertilizer, Symbol.Leaf,
                Symbol.Mushroom, Symbol.Butterfly, Symbol.Leaf, Symbol.Acorn, Symbol.Leaf, Symbol.Mushroom,
                Symbol.Flower, Symbol.Leaf, Symbol.Acorn, Symbol.Butterfly, Symbol.Leaf, Symbol.Mushroom,
                Symbol.Acorn, Symbol.Leaf, Symbol.Leaf,
            },
        };
    }
}