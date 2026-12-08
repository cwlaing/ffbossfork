using BossMod.Fork;
using Xunit;

public class MustKillAddsTests
{
    [Fact]
    public void LightningGeneratorsAreListed() => Assert.True(MustKillAdds.Contains(0x41D1));

    [Theory]
    [InlineData("Lightning Generator", 6, "KILL: LIGHTNING GENERATOR x6")]
    [InlineData("Lightning Generator", 1, "KILL: LIGHTNING GENERATOR")]
    public void TextShowsNameAndCount(string name, int count, string expected) => Assert.Equal(expected, MustKillAdds.Text(name, count));

    [Fact]
    public void OnByDefaultAndBeatsTankbustersAndRaidwides()
    {
        Assert.True(CalloutCatalog.OnByDefault(CalloutId.KillNow));
        Assert.False(CalloutCatalog.OnByDefault(CalloutId.KillAdds));
        Assert.True(CalloutLogic.BasePriority(CalloutId.KillNow) > CalloutLogic.BasePriority(CalloutId.Tankbuster));
        Assert.True(CalloutLogic.BasePriority(CalloutId.KillNow) > CalloutLogic.BasePriority(CalloutId.KillAdds));
    }
}
