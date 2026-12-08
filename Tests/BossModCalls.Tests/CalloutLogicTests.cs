using BossMod.Fork;
using Xunit;

namespace BossModCalls.Tests;

public class CalloutLogicTests
{
    [Theory]
    [InlineData("GTFO from aoe!", CalloutId.GetOut)]
    [InlineData("Stack with party!", CalloutId.Stack)]
    [InlineData("Spread!", CalloutId.Spread)]
    [InlineData("Look away from boss!", CalloutId.LookAway)]
    [InlineData("Avoid gaze!", CalloutId.LookAway)]
    [InlineData("About to be knocked into danger!", CalloutId.Knockback)]
    [InlineData("Soak the tower!", CalloutId.Tower)]
    [InlineData("Go behind!", CalloutId.Behind)]
    public void MapsCommonHints(string hint, CalloutId expected)
    {
        Assert.Equal(expected, CalloutLogic.FromHint(hint, true)!.Value.Id);
    }

    [Fact]
    public void IgnoresNonRiskHints()
    {
        Assert.Null(CalloutLogic.FromHint("Stack!", false));
    }

    [Fact]
    public void UnknownRiskHintBecomesShortCustomText()
    {
        var s = CalloutLogic.FromHint("Pick up the orb before it explodes on everyone!", true)!.Value;
        Assert.Equal(CalloutId.Custom, s.Id);
        Assert.True(s.CustomText!.Length <= 24);
        Assert.StartsWith("PICK UP", s.CustomText);
    }

    [Fact]
    public void FourKindsCoverEveryId()
    {
        foreach (var id in Enum.GetValues<CalloutId>())
        {
            Assert.True(Enum.IsDefined(CalloutLogic.Kind(id)));
        }
    }

    [Fact]
    public void GetOutBeatsStackAndSoonerWinsTies()
    {
        var pick = CalloutLogic.Pick([new(CalloutId.Stack, 1), new(CalloutId.GetOut, 5)])!.Value;
        Assert.Equal(CalloutId.GetOut, pick.Id);

        var tie = CalloutLogic.Pick([new(CalloutId.Stack, 5), new(CalloutId.Tower, 3)])!.Value;
        Assert.Equal(CalloutId.Tower, tie.Id);
    }

    [Fact]
    public void PickOfNothingIsNull()
    {
        Assert.Null(CalloutLogic.Pick([]));
        Assert.Null(CalloutLogic.Pick([new(CalloutId.Custom, null, "")]));
    }

    [Fact]
    public void TrackerHoldsForMinimumTimeButLetsUrgentThrough()
    {
        var t = new CalloutTracker();
        var started = new List<CalloutId>();
        t.Started += c => started.Add(c.Id);

        var raidwide = CalloutLogic.ToCallout(new(CalloutId.Raidwide, 5));
        var stack = CalloutLogic.ToCallout(new(CalloutId.Stack, 5));
        var raidwide2 = CalloutLogic.ToCallout(new(CalloutId.Raidwide, 4));
        var getOut = CalloutLogic.ToCallout(new(CalloutId.GetOut, 3));

        t.Update(stack, 0, 1.5);
        t.Update(raidwide, 0.5, 1.5); // lower priority, too soon: keep stack
        Assert.Equal(CalloutId.Stack, t.Current!.Value.Id);
        t.Update(getOut, 0.6, 1.5); // higher priority: replace now
        Assert.Equal(CalloutId.GetOut, t.Current!.Value.Id);
        t.Update(null, 1.0, 1.5); // nothing wanted, but hold
        Assert.NotNull(t.Current);
        t.Update(null, 2.2, 1.5);
        Assert.Null(t.Current);
        t.Update(raidwide2, 3, 1.5);
        Assert.Equal([CalloutId.Stack, CalloutId.GetOut, CalloutId.Raidwide], started);
    }

    [Fact]
    public void SameCalloutRefreshesCountdownWithoutRestarting()
    {
        var t = new CalloutTracker();
        var n = 0;
        t.Started += _ => n++;
        t.Update(CalloutLogic.ToCallout(new(CalloutId.Spread, 5)), 0, 1.5);
        t.Update(CalloutLogic.ToCallout(new(CalloutId.Spread, 4)), 1, 1.5);
        Assert.Equal(1, n);
        Assert.Equal(4, t.Current!.Value.SecondsLeft);
    }
}
