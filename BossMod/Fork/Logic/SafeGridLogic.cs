namespace BossMod.Fork.Logic;

// Pure "where is it safe to stand" logic. No Dalamud or game types, so it's unit tested directly.
//
// Input: a set of danger zones, each with "seconds until it hits". Zones whose hit times are within WaveGap of each other form one wave.
// Output, per grid cell around the player:
//   Unsafe – the next wave covers it
//   Safe   – the next wave doesn't cover it (green)
//   Best   – none of the next three waves cover it (bright green)
// plus the nearest Best cell to the player (where the arrow points).

public enum CellSafety : byte { Outside, Unsafe, Safe, Best }

public readonly record struct DangerZone(Func<Vector2, bool> Covers, double? SecondsUntil);

public readonly record struct SafeGridSettings(float Step, float Radius, float WaveGap, float Horizon, int BestWaves = 3)
{
    public static readonly SafeGridSettings Default = new(1f, 25f, 0.8f, 12f);
}

public sealed class SafeGridResult
{
    public Vector2 Origin;      // centre of cell (0,0)
    public float Step;
    public int HalfCells;       // grid is (2*HalfCells+1)^2 cells, centred on the player
    public CellSafety[] Cells = [];
    public int WaveCount;       // waves found within the horizon
    public double[] WaveTimes = [];
    public Vector2? BestTarget; // centre of the chosen bright-green cell
    public bool BestIsFallback; // true if there was no bright green cell and the target is only "safe for the next wave"
    public CellSafety PlayerCell;

    public int Size => 2 * HalfCells + 1;
    public Vector2 CellCenter(int ix, int iz) => Origin + new Vector2((ix - HalfCells) * Step, (iz - HalfCells) * Step);
    public CellSafety At(int ix, int iz) => Cells[iz * Size + ix];
}

public static class SafeGridLogic
{
    // Splits zones into waves. Zones with no time, or already due, belong to the first wave (they're active now).
    // Returns, for every zone, its wave index (or -1 if it's beyond the horizon), and the start time of each wave.
    public static (int[] waveOfZone, double[] waveTimes) AssignWaves(IReadOnlyList<DangerZone> zones, float waveGap, float horizon)
    {
        var order = Enumerable.Range(0, zones.Count).OrderBy(i => Math.Max(zones[i].SecondsUntil ?? 0, 0)).ToArray();
        var waveOf = new int[zones.Count];
        var times = new List<double>();
        var lastTime = double.NegativeInfinity;
        foreach (var i in order)
        {
            var t = Math.Max(zones[i].SecondsUntil ?? 0, 0);
            if (t > horizon)
            {
                waveOf[i] = -1;
                continue;
            }
            if (times.Count == 0 || t - lastTime > waveGap)
            {
                times.Add(t);
            }
            lastTime = t;
            waveOf[i] = times.Count - 1;
        }
        return (waveOf, times.ToArray());
    }

    public static SafeGridResult Compute(Vector2 player, IReadOnlyList<DangerZone> zones, Func<Vector2, bool> inArena, in SafeGridSettings s, Func<Vector2, float>? goal = null)
    {
        var step = Math.Max(s.Step, 0.25f);
        var half = Math.Max(1, (int)MathF.Ceiling(s.Radius / step));
        // snap the grid to world multiples of the step, so cells don't shimmer as the player moves
        var origin = new Vector2(MathF.Round(player.X / step) * step, MathF.Round(player.Y / step) * step);
        var res = new SafeGridResult { Origin = origin, Step = step, HalfCells = half };
        var size = res.Size;
        res.Cells = new CellSafety[size * size];

        var (waveOf, waveTimes) = AssignWaves(zones, s.WaveGap, s.Horizon);
        res.WaveCount = waveTimes.Length;
        res.WaveTimes = waveTimes;
        var bestWaves = Math.Max(1, s.BestWaves);
        var radiusSq = s.Radius * s.Radius;

        float bestScore = float.NegativeInfinity, bestDistSq = float.MaxValue;
        float safeDistSq = float.MaxValue;
        Vector2? bestTarget = null, safeTarget = null;

        for (var iz = 0; iz < size; ++iz)
        {
            for (var ix = 0; ix < size; ++ix)
            {
                var p = res.CellCenter(ix, iz);
                var idx = iz * size + ix;
                if ((p - player).LengthSquared() > radiusSq || !inArena(p))
                {
                    res.Cells[idx] = CellSafety.Outside;
                    continue;
                }

                var firstHit = int.MaxValue; // earliest wave that covers this cell
                for (var z = 0; z < zones.Count; ++z)
                {
                    var w = waveOf[z];
                    if (w >= 0 && w < firstHit && w < bestWaves && zones[z].Covers(p))
                    {
                        firstHit = w;
                        if (w == 0)
                        {
                            break;
                        }
                    }
                }

                var safety = firstHit == 0 ? CellSafety.Unsafe : firstHit < bestWaves ? CellSafety.Safe : CellSafety.Best;
                res.Cells[idx] = safety;
                if (safety == CellSafety.Unsafe)
                {
                    continue;
                }

                var distSq = (p - player).LengthSquared();
                if (distSq < safeDistSq)
                {
                    safeDistSq = distSq;
                    safeTarget = p;
                }
                if (safety == CellSafety.Best)
                {
                    // modules' own preferred spots (goal zones) win; otherwise the nearest bright cell
                    var score = goal?.Invoke(p) ?? 0;
                    if (score > bestScore + 1e-4f || MathF.Abs(score - bestScore) <= 1e-4f && distSq < bestDistSq)
                    {
                        bestScore = score;
                        bestDistSq = distSq;
                        bestTarget = p;
                    }
                }
            }
        }

        res.BestTarget = bestTarget ?? safeTarget;
        res.BestIsFallback = bestTarget == null && safeTarget != null;
        res.PlayerCell = Classify(player, zones, waveOf, bestWaves, inArena);
        return res;
    }

    // safety of an exact position (used for "am I standing somewhere bad?")
    public static CellSafety Classify(Vector2 p, IReadOnlyList<DangerZone> zones, int[] waveOf, int bestWaves, Func<Vector2, bool> inArena)
    {
        if (!inArena(p))
        {
            return CellSafety.Outside;
        }
        var firstHit = int.MaxValue;
        for (var z = 0; z < zones.Count; ++z)
        {
            var w = waveOf[z];
            if (w >= 0 && w < firstHit && zones[z].Covers(p))
            {
                firstHit = w;
            }
        }
        return firstHit == 0 ? CellSafety.Unsafe : firstHit < bestWaves ? CellSafety.Safe : CellSafety.Best;
    }

    // merges each row's consecutive cells of one kind into strips, so drawing is cheap: (row, firstColumn, lastColumn)
    public static IEnumerable<(int iz, int ix0, int ix1)> Runs(SafeGridResult r, CellSafety kind)
    {
        var size = r.Size;
        for (var iz = 0; iz < size; ++iz)
        {
            var start = -1;
            for (var ix = 0; ix <= size; ++ix)
            {
                var match = ix < size && r.Cells[iz * size + ix] == kind;
                if (match && start < 0)
                {
                    start = ix;
                }
                else if (!match && start >= 0)
                {
                    yield return (iz, start, ix - 1);
                    start = -1;
                }
            }
        }
    }
}
