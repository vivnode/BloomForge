using System;
using System.Collections.Generic;

namespace BloomForge.Core
{
    /* One payline: a name and the row it passes through on each reel that a winning run must follow.
     * Stores a name shown to the player and the row it uses on each reel.
     * Rows: 0 = top, 1 = middle, 2 = bottom; a payline cannot be changed once created. */
    public sealed class Payline
    {
        public string Name {get; }

        // read-only, so no code outside of this class can change a line
        public IReadOnlyList<int> Rows {get; }
        public Payline(string name, int[] rows)
        {
            // a payline must give one valid row for every reel
            if (rows == null || rows.Length != Paylines.ReelCount)
            {
                throw new ArgumentException("A payline needs exactly one row per reel.", nameof(rows));
            }
            // every row must be within the 0-2 range
            foreach (int row in rows)
            {
                if (row < 0 || row >= Paylines.RowCount)
                {
                    throw new ArgumentOutOfRangeException(nameof(rows), "Each row must be 0, 1, or 2.");
                }
            }
            Name = name;

            // store our own copy so the caller's array can't change this payline later 
            Rows = (int[])rows.Clone();
        }
    }
}

