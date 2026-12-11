namespace BloomForge.Core
{
    /* Symbol is the fixed list of everything that can land on a reel: Sun (wild), Fertilizer (scatter), and the
     * paying symbols Flower, Butterfly, Mushroom, Acorn and Leaf.
     * It is an enum, so the rest of the code uses these names instead of typed text, and a misspelling is caught
     * as an error right away. It holds no payouts or logic; Paytable decides what each symbol pays. */
    public enum Symbol
   {
       Sun,         // Wild
        Fertilizer,  // Scatter: triggers Bloom Spins
        Flower,      // highest pay
        Butterfly,   // high pay
        Mushroom,    // mid pay
        Acorn,       // low pay 
        Leaf         // lowest pay
    }
}