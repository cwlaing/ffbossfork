using System.Numerics;
using BossMod.Fork;
using Xunit;

public class DirectionAndNextUpTests
{
    // boss at the origin facing south (+Y here); the player stands 8 in front of it
    private static readonly Vector2 Boss = Vector2.Zero, Facing = new(0, 1), Player = new(0, 8);

    [Fact]
    public void SafeSpotBehindBossSaysGoBehind() => Assert.Equal(CalloutId.Behind, DirectionLogic.Classify(Player, new(0, -3), Boss, Facing, 3));

    [Fact]
    public void SafeSpotToTheSideSaysSides() => Assert.Equal(CalloutId.Sides, DirectionLogic.Classify(Player, new(8, 1), Boss, Facing, 3));

    [Fact]
    public void SafeSpotUnderBossSaysGetIn() => Assert.Equal(CalloutId.GetIn, DirectionLogic.Classify(Player, new(0, 3), Boss, Facing, 3));

    [Fact]
    public void SafeSpotFurtherAwaySaysGetOut() => Assert.Equal(CalloutId.GetOut, DirectionLogic.Classify(Player, new(0, 14), Boss, Facing, 3));

    [Fact]
    public void FromBehindToFrontSaysGoFront() => Assert.Equal(CalloutId.Front, DirectionLogic.Classify(new(0, -8), new(0, 4), Boss, Facing, 3));

    [Fact]
    public void TinyStepIsJustGetOut() => Assert.Equal(CalloutId.GetOut, DirectionLogic.Classify(Player, new(1, 8), Boss, Facing, 3));

    [Fact]
    public void NextUpShowsOnlyNearItems()
    {
        var s = NextUpLogic.Format([("Raidwide", 8.2), ("Stack", 14), ("Enrage", 300)], 3, 20);
        Assert.Equal("Raidwide 8s  ·  Stack 14s", s);
    }

    [Fact]
    public void NextUpRespectsCount() => Assert.Equal("A 1s", NextUpLogic.Format([("A", 1), ("B", 2)], 1, 20));

    [Fact]
    public void NewCalloutTypesHaveText()
    {
        Assert.Equal("ESUNA", CalloutLogic.Text(CalloutId.Esuna));
        Assert.Equal("ESUNA: BOB", CalloutLogic.ToCallout(new(CalloutId.Esuna, null, "ESUNA: BOB")).Text);
    }
}
