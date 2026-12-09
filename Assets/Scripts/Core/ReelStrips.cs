namespace BloomForge.Core
{
    /// <summary>
    /// The symbols on each reel, in order, for the ~94% RTP version.
    /// Rarer symbols appear fewer times. Sun (wild) appears only on reels 2-4.
    /// Each reel has one Fertilizer, spaced so only one can show at a time.
    /// </summary>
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