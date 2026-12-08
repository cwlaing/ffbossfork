using BossMod.Fork;
using Xunit;

public class StayMoveTests
{
    private static readonly StayMoveLogic.Need Stop = StayMoveLogic.Need.StopEverything;

    [Fact]
    public void WordsAreSpelledOut()
    {
        Assert.Equal("STOP EVERYTHING", CalloutLogic.Text(CalloutId.StopEverything));
        Assert.Equal("DON'T MOVE", CalloutLogic.Text(CalloutId.DontMove));
        Assert.Equal("MOVE", CalloutLogic.Text(CalloutId.Move));
    }

    [Fact]
    public void NothingBeforeTheWarningWindow() => Assert.Null(StayMoveLogic.Signal(Stop, 9, null, 6));

    [Fact]
    public void WarnsEarlyWithCountdown()
    {
        var s = StayMoveLogic.Signal(Stop, 5.2, null, 6);
        Assert.Equal(CalloutId.StopEverything, s?.Id);
        Assert.Equal(5.2, s?.SecondsLeft);
    }

    [Fact]
    public void StaysUpWhileActiveUntilFinish()
    {
        Assert.Equal(CalloutId.DontMove, StayMoveLogic.Signal(StayMoveLogic.Need.DontMove, -1, 2, 6)?.Id);
        Assert.Null(StayMoveLogic.Signal(StayMoveLogic.Need.DontMove, -3, -0.1, 6)?.Id);
    }

    [Fact]
    public void WithoutAKnownEndItDropsShortlyAfter()
    {
        Assert.NotNull(StayMoveLogic.Signal(StayMoveLogic.Need.Move, -1, null, 6));
        Assert.Null(StayMoveLogic.Signal(StayMoveLogic.Need.Move, -2, null, 6));
    }

    [Fact]
    public void BeatsStackAndSpreadButNotStandingInAnAoe()
    {
        Assert.True(CalloutLogic.BasePriority(CalloutId.StopEverything) > CalloutLogic.BasePriority(CalloutId.Spread));
        Assert.True(CalloutLogic.BasePriority(CalloutId.GetOut) > CalloutLogic.BasePriority(CalloutId.StopEverything));
    }

    [Fact]
    public void TicksThreeTwoOneOnce()
    {
        var last = (int)Math.Ceiling(5.5);
        var ticks = new List<int>();
        for (var t = 5.5; t > -0.5; t -= 0.1)
        {
            if (StayMoveLogic.Tick(t, ref last) is var k and > 0)
            {
                ticks.Add(k);
            }
        }
        Assert.Equal([3, 2, 1], ticks);
    }

    [Fact]
    public void NoTickOnTopOfTheVoiceWhenItAppearsLate()
    {
        var last = (int)Math.Ceiling(2.7);
        Assert.Equal(0, StayMoveLogic.Tick(2.6, ref last));
        Assert.Equal(2, StayMoveLogic.Tick(1.95, ref last));
    }

    [Theory]
    [InlineData("Stop everything!", CalloutId.StopEverything)]
    [InlineData("Don't move!", CalloutId.DontMove)]
    [InlineData("Move!", CalloutId.Move)]
    [InlineData("Move away from boss!", CalloutId.GetOut)]
    public void HintTextFromOtherComponents(string hint, CalloutId expected) => Assert.Equal(expected, CalloutLogic.FromHint(hint, true)?.Id);
}
