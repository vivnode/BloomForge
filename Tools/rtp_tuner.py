"""
Bloom Forge RTP tuner
=====================

Builds Bloom Forge's reel strips from per-reel symbol counts, simulates millions
of spins with the same rules as the C# engine, and prints the measured RTP
(return to player) plus the strips as C# code for ReelStrips.cs.

Made with AI assistance (Claude) as a math-tuning aid. The C# RTP simulator in
the Unity project is the final check: its numbers should match this script's.

Usage (from the project folder, in a terminal):
    pip install numpy
    python Tools/rtp_tuner.py              # 5 million spins
    python Tools/rtp_tuner.py 20000000     # more spins = more precise

To tune: change COUNTS below, run again, and repeat until RTP hits your target.
More Leaves -> big symbols get rarer -> RTP goes down. More Flowers -> RTP goes up.

Game rules mirrored here (must match the C# engine):
- 5 reels x 3 rows. A reel stopped at position s shows strip[s], strip[s+1],
  strip[s+2] from top to bottom, wrapping to the start of the strip.
- 10 fixed paylines, paid left to right from reel 1, 3+ in a row,
  as multiples of the line bet.
- Sun (wild) appears only on reels 2-4, substitutes for any paying symbol,
  never for Fertilizer, and pays nothing itself.
- Fertilizer (scatter) anywhere on screen: 3 / 4 / 5 pay 2x / 10x / 50x the
  total bet and award 8 / 12 / 15 Bloom Spins.
- Bloom Spins: all wins x2, and 3+ Fertilizers award more spins.
"""
import sys
import numpy as np

# ---------------------------------------------------------------------------
# Symbols (same order as the C# Symbol enum)
# ---------------------------------------------------------------------------
SUN, FERTILIZER, FLOWER, BUTTERFLY, MUSHROOM, ACORN, LEAF = range(7)
NAMES = ["Sun", "Fertilizer", "Flower", "Butterfly", "Mushroom", "Acorn", "Leaf"]

# ---------------------------------------------------------------------------
# Game rules
# ---------------------------------------------------------------------------
# Row on reels 1-5 for each payline (0 = top, 1 = middle, 2 = bottom).
PAYLINES = [
    [0, 0, 0, 0, 0],  # Top
    [1, 1, 1, 1, 1],  # Middle
    [2, 2, 2, 2, 2],  # Bottom
    [0, 1, 2, 1, 0],  # V
    [2, 1, 0, 1, 2],  # Inverted V
    [0, 0, 1, 2, 2],  # Slide Down
    [2, 2, 1, 0, 0],  # Slide Up
    [1, 2, 2, 2, 1],  # Dip Down
    [1, 0, 0, 0, 1],  # Dip Up
    [1, 2, 1, 0, 1],  # Zigzag
]
LINES = len(PAYLINES)

# Line pays for 3, 4, 5 of a kind, as multiples of the line bet.
LINE_PAYS = {
    FLOWER:    (20, 80, 400),
    BUTTERFLY: (12, 40, 150),
    MUSHROOM:  (8, 25, 80),
    ACORN:     (5, 15, 40),
    LEAF:      (3, 10, 25),
}
SCATTER_PAYS = {3: 2, 4: 10, 5: 50}      # multiples of the total bet
BLOOM_SPINS_AWARDED = {3: 8, 4: 12, 5: 15}
BLOOM_SPIN_MULTIPLIER = 2

# ---------------------------------------------------------------------------
# What you tune: how many of each symbol on each reel
# ---------------------------------------------------------------------------
BASE_COUNTS = {FLOWER: 2, BUTTERFLY: 3, MUSHROOM: 5, ACORN: 6, LEAF: 10, FERTILIZER: 1}
SUNS_ON_MIDDLE_REELS = 1


def reel_counts():
    """Symbol counts for each of the 5 reels. Sun goes on reels 2-4 only."""
    counts = []
    for reel in range(5):
        c = dict(BASE_COUNTS)
        if 1 <= reel <= 3:
            c[SUN] = SUNS_ON_MIDDLE_REELS
        counts.append(c)
    return counts


# ---------------------------------------------------------------------------
# Building strips
# ---------------------------------------------------------------------------
def build_strip(counts):
    """Spread each symbol evenly around the strip (smooth weighted round-robin),
    so the same symbol rarely bunches up."""
    total = sum(counts.values())
    current = {s: 0 for s in counts}
    strip = []
    for _ in range(total):
        for s in counts:
            current[s] += counts[s]
        best = max(current, key=lambda s: (current[s], -s))
        current[best] -= total
        strip.append(best)
    return strip


def build_strips():
    strips = []
    for reel, counts in enumerate(reel_counts()):
        strip = build_strip(counts)
        # Start each reel at a different point so the reels don't look identical.
        # (Rotating a strip doesn't change any odds.)
        shift = (reel * 7) % len(strip)
        strips.append(strip[shift:] + strip[:shift])
    check_fertilizer_spacing(strips)
    return strips


def check_fertilizer_spacing(strips):
    """Fertilizers must be 3+ positions apart so a reel never shows two at once."""
    for reel, strip in enumerate(strips):
        spots = [i for i, s in enumerate(strip) if s == FERTILIZER]
        n = len(strip)
        for a in spots:
            for b in spots:
                if a != b and min((a - b) % n, (b - a) % n) < 3:
                    raise ValueError(f"Reel {reel + 1}: two Fertilizers could show at once")


# ---------------------------------------------------------------------------
# Simulation
# ---------------------------------------------------------------------------
def make_grids(strips, stops):
    """stops: (spins, 5) stop positions -> grids: (spins, 5 reels, 3 rows)."""
    grids = np.empty((stops.shape[0], 5, 3), dtype=np.int8)
    for reel, strip in enumerate(strips):
        arr = np.array(strip, dtype=np.int8)
        for row in range(3):
            grids[:, reel, row] = arr[(stops[:, reel] + row) % len(arr)]
    return grids


def evaluate(grids):
    """Returns (line win in line bets, Fertilizer count) for every spin."""
    spins = grids.shape[0]
    pay_table = np.zeros((7, 6), dtype=np.int64)   # [symbol, count] -> pay
    for symbol, pays in LINE_PAYS.items():
        pay_table[symbol, 3:6] = pays

    line_win = np.zeros(spins, dtype=np.int64)
    for line in PAYLINES:
        symbols = np.stack([grids[:, reel, line[reel]] for reel in range(5)], axis=1)
        first = symbols[:, 0]                       # reel 1 sets the symbol (never Sun)
        still_matching = np.ones(spins, dtype=bool)
        count = np.ones(spins, dtype=np.int64)
        for reel in range(1, 5):
            matches = (symbols[:, reel] == first) | (symbols[:, reel] == SUN)
            still_matching &= matches               # stop at the first mismatch
            count += still_matching
        line_win += pay_table[first, count]         # Fertilizer rows are all zero

    fertilizers = (grids == FERTILIZER).sum(axis=(1, 2))
    return line_win, fertilizers


def lookup(table, counts):
    return np.array([table.get(int(c), 0) for c in counts], dtype=np.int64)


def simulate(strips, spins, seed=1):
    rng = np.random.default_rng(seed)
    lengths = np.array([len(s) for s in strips])
    total_bet = LINES                               # 1 credit per line
    batch = 1_000_000

    def play(n):
        stops = (rng.random((n, 5)) * lengths).astype(np.int64)
        line_win, fertilizers = evaluate(make_grids(strips, stops))
        win = line_win + lookup(SCATTER_PAYS, fertilizers) * total_bet
        return win, fertilizers

    base_win = bloom_win = hits = triggers = pending = played = 0
    done = 0
    while done < spins:
        n = min(batch, spins - done)
        win, fertilizers = play(n)
        base_win += int(win.sum())
        hits += int((win > 0).sum())
        triggers += int((fertilizers >= 3).sum())
        pending += int(lookup(BLOOM_SPINS_AWARDED, fertilizers).sum())
        done += n

    while pending > 0:                              # play out Bloom Spins, with retriggers
        n = min(batch, pending)
        win, fertilizers = play(n)
        bloom_win += int(win.sum()) * BLOOM_SPIN_MULTIPLIER
        pending += int(lookup(BLOOM_SPINS_AWARDED, fertilizers).sum()) - n
        played += n

    wagered = spins * total_bet
    return {
        "RTP": (base_win + bloom_win) / wagered,
        "RTP from base game": base_win / wagered,
        "RTP from Bloom Spins": bloom_win / wagered,
        "Hit frequency": hits / spins,
        "Bloom Spins trigger 1 in": spins / max(triggers, 1),
    }


# ---------------------------------------------------------------------------
# Output
# ---------------------------------------------------------------------------
def print_csharp(strips):
    print("\n// Paste into ReelStrips.cs")
    for reel, strip in enumerate(strips):
        print(f"// Reel {reel + 1} ({len(strip)} symbols)")
        names = [f"Symbol.{NAMES[s]}" for s in strip]
        print("new[] {")
        for i in range(0, len(names), 6):
            print("    " + ", ".join(names[i:i + 6]) + ",")
        print("},")


if __name__ == "__main__":
    spins = int(sys.argv[1]) if len(sys.argv) > 1 else 5_000_000
    strips = build_strips()
    print(f"Simulating {spins:,} spins...")
    for name, value in simulate(strips, spins).items():
        if name.startswith("Bloom Spins trigger"):
            print(f"{name}: {value:,.0f} spins")
        else:
            print(f"{name}: {value:.2%}")
    print_csharp(strips)
