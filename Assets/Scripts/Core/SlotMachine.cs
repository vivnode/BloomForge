using System;

namespace BloomForge.Core
{
    /* SlotMachine runs one game from the player's side; it owns the balance and the current bet, and plays a spin 
     * from start to finish by asking ReelSet for a grid and SpinEvaluator for the payout.
     * It contains no Unity code, so it can be tested without opening the game. */
    public sealed class SlotMachine
    {
        // the bet levels a player can choose, in credits per line
        public static readonly int[] LineBetLevels = { 1, 2, 3, 5, 10 };

        // the three parts SlotMachine depends on; set once and never changed
        private readonly ReelSet _reelSet;
        private readonly SpinEvaluator _evaluator;
        private readonly IRandom _random;

        // anyone can read the balance and bet, but only SlotMachine can change them
        public int Balance {get; private set; }
        public int LineBet {get; private set; }

        // the whole bet for one spin; every payline is always active
        public int TotalBet => LineBet * Paylines.All.Length;

        public SlotMachine(ReelSet reelSet, SpinEvaluator evaluator, IRandom random, int startingBalance)
        {
            // cannot start with negative balance, so reject immediately
            if (startingBalance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startingBalance), "Starting balance cannot be negative.");
            }

            // the values are passed in rather than created here, so a test can swap in a seeded random
            _reelSet = reelSet;
            _evaluator = evaluator;
            _random = random;

            // start at the lowest bet level
            Balance = startingBalance;
            LineBet = LineBetLevels[0];
        }

        // true when the player can afford the current bet; the UI uses this to enable the Spin button
        public bool CanSpin => Balance >= TotalBet;

        public void SetLineBet(int lineBet)
        {
            // IndexOf gives -1 when the value isn't in the list, so only the listed bets are allowed
            if (Array.IndexOf(LineBetLevels, lineBet) < 0)
            {
                throw new ArgumentException("Bet levels must be 1, 2, 3, 5, or 10.");
            }

            LineBet = lineBet;
        }

        public SpinResult Spin()
        {
            // the bet was valid but the machine can't spin right now, so this is a state error
            if (!CanSpin)
            {
                throw new InvalidOperationException("Insufficient balance to spin.");
            }
            
            // the bet is paid before the reels stop, like a real slot machine
            Balance -= TotalBet;

            // the random numbers choose where each reel stops, then the stops become the 5x3 grid
            int[] stops = _reelSet.PickStops(_random);
            Symbol[,] grid = _reelSet.GetGrid(stops);

            // outcome is decided here before any animation; the screen only shows it after the fact
            SpinResult result = _evaluator.Evaluate(grid, LineBet);

            // winnings are added after the bet was taken, so the balance always shows the true total
            Balance += result.TotalCredits;
            return result;
        }
    }
}