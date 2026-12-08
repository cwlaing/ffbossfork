using BossMod.Fork.Logic;
using Xunit;

namespace BossModCalls.Tests;

public class AoeColorLogicTests
{
    private static readonly AoeColorSettings S = AoeColorSettings.Default with { Flash = false };

    [Theory]
    [InlineData(10.0, AoeStage.Far)]
    [InlineData(6.01, AoeStage.Far)]
    [InlineData(6.0, AoeStage.Warning)]
    [InlineData(4.5, AoeStage.Warning)]
    [InlineData(4.0, AoeStage.Soon)]
    [InlineData(2.5, AoeStage.Soon)]
    [InlineData(2.0, AoeStage.Imminent)]
    [InlineData(0.1, AoeStage.Imminent)]
    [InlineData(-0.5, AoeStage.Imminent)]
    public void StagesFollowTheBriefsTable(double secondsLeft, AoeStage expected)
        => Assert.Equal(expected, AoeColorLogic.Evaluate(secondsLeft, S).Stage);

    [Fact]
    public void FarIsGreyOutlineOnly()
    {
        var style = AoeColorLogic.Evaluate(8, S);
        Assert.True(style.OutlineOnly);
        Assert.Equal(S.ColorFar, style.Color);
    }

    [Fact]
    public void SteppedColoursMatchStage()
    {
        Assert.Equal(S.ColorWarning, AoeColorLogic.Evaluate(5, S).Color);
        Assert.Equal(S.ColorSoon, AoeColorLogic.Evaluate(3, S).Color);
        Assert.Equal(S.ColorImminent, AoeColorLogic.Evaluate(1, S).Color);
        Assert.False(AoeColorLogic.Evaluate(1, S).OutlineOnly);
    }

    [Fact]
    public void UnknownTimingUsesFallbackColour()
    {
        var style = AoeColorLogic.Evaluate(null, S);
        Assert.Equal(AoeStage.Unknown, style.Stage);
        Assert.Equal(S.ColorUnknown, style.Color);
        Assert.False(style.OutlineOnly);
    }

    [Fact]
    public void SmoothFadeHitsAnchorsAndBlendsBetween()
    {
        var smooth = S with { SmoothFade = true };
        Assert.Equal(S.ColorWarning, AoeColorLogic.Evaluate(6, smooth).Color);
        Assert.Equal(S.ColorSoon, AoeColorLogic.Evaluate(4, smooth).Color);
        Assert.Equal(S.ColorImminent, AoeColorLogic.Evaluate(2, smooth).Color);
        Assert.Equal(S.ColorImminent, AoeColorLogic.Evaluate(0.5, smooth).Color);
        var mid = AoeColorLogic.Evaluate(5, smooth).Color;
        Assert.NotEqual(S.ColorWarning, mid);
        Assert.NotEqual(S.ColorSoon, mid);
    }

    [Fact]
    public void FlashAlternatesOnlyInsideWindow()
    {
        var flash = S with { Flash = true, FlashWindow = 0.6f };
        Assert.False(AoeColorLogic.Evaluate(1.0, flash, 0.0).Flashing);
        // 6 Hz square wave: on for the first half of each 1/6 s period
        Assert.True(AoeColorLogic.Evaluate(0.3, flash, 0.0).Flashing);
        Assert.Equal(flash.ColorFlash, AoeColorLogic.Evaluate(0.3, flash, 0.0).Color);
        Assert.False(AoeColorLogic.Evaluate(0.3, flash, 0.1).Flashing);
        Assert.Equal(flash.ColorImminent, AoeColorLogic.Evaluate(0.3, flash, 0.1).Color);
    }

    [Fact]
    public void OutOfOrderThresholdsDontBreak()
    {
        var weird = S with { FarThreshold = 3, SoonThreshold = 5, ImminentThreshold = 8 };
        Assert.Equal(AoeStage.Far, AoeColorLogic.Evaluate(4, weird).Stage);
        Assert.Equal(AoeStage.Imminent, AoeColorLogic.Evaluate(2, weird).Stage);
    }

    [Fact]
    public void ManyAoesAreIndependent()
    {
        // any number of AoEs: each one only depends on its own timer
        var times = Enumerable.Range(0, 50).Select(i => i * 0.25).ToArray();
        var stages = times.Select(t => AoeColorLogic.Evaluate(t, S).Stage).ToArray();
        for (var i = 1; i < stages.Length; ++i)
            Assert.True(stages[i] <= stages[i - 1] || stages[i - 1] == AoeStage.Unknown, "stage must not get more urgent as time left grows");
    }

    [Fact]
    public void LerpEndpointsAndMidpoint()
    {
        Assert.Equal(0xFF000000u, AoeColorLogic.Lerp(0xFF000000, 0xFFFFFFFF, 0));
        Assert.Equal(0xFFFFFFFFu, AoeColorLogic.Lerp(0xFF000000, 0xFFFFFFFF, 1));
        Assert.Equal(0xFF808080u, AoeColorLogic.Lerp(0xFF000000, 0xFFFFFFFF, 0.5f));
    }
}
