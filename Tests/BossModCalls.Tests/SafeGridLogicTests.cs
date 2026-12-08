using BossMod.Fork.Logic;
using Xunit;

namespace BossModCalls.Tests;

public class SafeGridLogicTests
{
    private static DangerZone Circle(float x, float z, float r, double? t) => new(p => (p - new Vector2(x, z)).LengthSquared() <= r * r, t);
    private static readonly Func<Vector2, bool> Everywhere = _ => true;
    private static readonly SafeGridSettings S = SafeGridSettings.Default with { Radius = 15 };

    [Fact]
    public void WavesGroupByGap()
    {
        var zones = new[] { Circle(0, 0, 1, 1.0), Circle(0, 0, 1, 1.5), Circle(0, 0, 1, 3.0), Circle(0, 0, 1, 3.2), Circle(0, 0, 1, 20) };
        var (waveOf, times) = SafeGridLogic.AssignWaves(zones, 0.8f, 12f);
        Assert.Equal(new[] { 0, 0, 1, 1, -1 }, waveOf);
        Assert.Equal(2, times.Length);
    }

    [Fact]
    public void UntimedAndOverdueZonesAreFirstWave()
    {
        var zones = new[] { Circle(0, 0, 1, null), Circle(0, 0, 1, -2), Circle(0, 0, 1, 5) };
        var (waveOf, _) = SafeGridLogic.AssignWaves(zones, 0.8f, 12f);
        Assert.Equal(0, waveOf[0]);
        Assert.Equal(0, waveOf[1]);
        Assert.Equal(1, waveOf[2]);
    }

    [Fact]
    public void PlayerInsideCircleGetsArrowOut()
    {
        var r = SafeGridLogic.Compute(Vector2.Zero, [Circle(0, 0, 5, 2)], Everywhere, S);
        Assert.Equal(CellSafety.Unsafe, r.PlayerCell);
        Assert.NotNull(r.BestTarget);
        var d = r.BestTarget!.Value.Length();
        Assert.InRange(d, 5f, 6.5f); // just outside the circle, as close as possible
        Assert.False(r.BestIsFallback);
    }

    [Fact]
    public void BestGroundAvoidsLaterWaves()
    {
        // wave 1 covers the player; wave 2 covers the east side; best spot must be outside both
        var zones = new[] { Circle(0, 0, 4, 1), Circle(6, 0, 4, 3) };
        var r = SafeGridLogic.Compute(Vector2.Zero, zones, Everywhere, S);
        var t = r.BestTarget!.Value;
        Assert.True(t.Length() > 4f);
        Assert.True((t - new Vector2(6, 0)).Length() > 4f);
        // there are cells that are only "safe" (outside wave 1, inside wave 2)
        Assert.Contains(CellSafety.Safe, r.Cells);
        Assert.Contains(CellSafety.Best, r.Cells);
    }

    [Fact]
    public void FullCoverFallsBackToSafeForNextWave()
    {
        // "full cover": wave 1 = ring around the player's spot, wave 2 = the player's spot itself.
        // nothing is safe through both waves, so the arrow points at the nearest spot that's safe for wave 1.
        var ring = new DangerZone(p => p.Length() is > 2 and < 30, 1.0);
        var middle = Circle(0, 0, 2, 3.0);
        var r = SafeGridLogic.Compute(new Vector2(5, 0), [ring, middle], Everywhere, S);
        Assert.True(r.BestIsFallback);
        Assert.NotNull(r.BestTarget);
        Assert.True(r.BestTarget!.Value.Length() <= 2f);
    }

    [Fact]
    public void ArenaBoundsAreRespected()
    {
        var r = SafeGridLogic.Compute(Vector2.Zero, [Circle(0, 0, 3, 1)], p => p.X <= 0, S);
        Assert.True(r.BestTarget!.Value.X <= 0);
        Assert.Contains(CellSafety.Outside, r.Cells);
    }

    [Fact]
    public void GoalZonesBeatDistance()
    {
        // module says "go west"; both sides are safe, west wins even though east is the same distance
        var r = SafeGridLogic.Compute(Vector2.Zero, [Circle(0, 0, 3, 1)], Everywhere, S, p => p.X < -2 ? 1 : 0);
        Assert.True(r.BestTarget!.Value.X < -2);
    }

    [Fact]
    public void RunsCoverEveryMatchingCellOnce()
    {
        var r = SafeGridLogic.Compute(Vector2.Zero, [Circle(0, 0, 4, 1)], Everywhere, S with { Radius = 6 });
        var counted = SafeGridLogic.Runs(r, CellSafety.Best).Sum(run => run.ix1 - run.ix0 + 1);
        Assert.Equal(r.Cells.Count(c => c == CellSafety.Best), counted);
    }

    [Fact]
    public void NoZonesMeansEverythingBest()
    {
        var r = SafeGridLogic.Compute(Vector2.Zero, [], Everywhere, S);
        Assert.Equal(CellSafety.Best, r.PlayerCell);
        Assert.Equal(0, r.WaveCount);
    }
}
