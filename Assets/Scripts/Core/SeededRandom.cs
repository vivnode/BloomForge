using System; 

namespace BloomForge.Core
{
    /* This is Bloom Forge's "dice roller" that can be replayed. It keeps track of the seed and uses it to start 
     * C#'s built-in random generator, so the same seed always produces the same sequence of random numbers. 
     * The game records the seed so any spin can be reproduced exactly. */
    public sealed class SeededRandom : IRandom
    {
        // C#'s generator does the work
        private readonly Random _random;

        // the starting number is saved so a spin can be reproduced later 
        public int Seed {get; }

        public SeededRandom(int seed)
        {
            Seed = seed;
            // the same seed always produces the same sequence of numbers
            _random = new Random(seed);
        }

        // picks a whole number from 0 up to, but not including, the upper limit of the random number
        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxExclusive), "Must be greater than 0.");
            }
            return _random.Next(maxExclusive);
        }
    }
}

