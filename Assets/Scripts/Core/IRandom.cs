namespace BloomForge.Core
{
    /* This is Bloom Forge's "dice roller," where the game asks for a random number whenever it needs one, like 
     * deciding where each reel stops. 
     * The engine depends on this description, rather than one specific generator, so real play can 
     * use a true random roller and tests can use a predictable one to check that a specific spin 
     * pays the correct amount.*/
    public interface IRandom
    {
        // picks a random whole number from 0 up to, but not including, the number given
        int Next(int maxExclusive);
    }
}