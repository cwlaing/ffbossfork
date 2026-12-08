using BossMod.Fork;
using Xunit;

public class SoundAndTimerTests
{
    [Theory]
    [InlineData(ChimeTone.Move)]
    [InlineData(ChimeTone.Stack)]
    [InlineData(ChimeTone.Spread)]
    [InlineData(ChimeTone.Special)]
    [InlineData(ChimeTone.Hit)]
    public void ChimeIsValidShortWav(ChimeTone tone)
    {
        var wav = ChimeSynth.Wav(tone);
        Assert.Equal("RIFF", System.Text.Encoding.ASCII.GetString(wav, 0, 4));
        Assert.Equal("WAVE", System.Text.Encoding.ASCII.GetString(wav, 8, 4));
        Assert.Equal("data", System.Text.Encoding.ASCII.GetString(wav, 36, 4));
        var dataLen = BitConverter.ToInt32(wav, 40);
        Assert.Equal(wav.Length - 44, dataLen);
        var seconds = dataLen / 2.0 / ChimeSynth.SampleRate;
        Assert.InRange(seconds, 0.1, 0.5);
    }

    [Fact]
    public void EachColourHasItsOwnSound()
    {
        Assert.Equal(ChimeTone.Move, ChimeSynth.ToneFor(CalloutId.GetOut));
        Assert.Equal(ChimeTone.Stack, ChimeSynth.ToneFor(CalloutId.Stack));
        Assert.Equal(ChimeTone.Spread, ChimeSynth.ToneFor(CalloutId.Spread));
        Assert.Equal(ChimeTone.Special, ChimeSynth.ToneFor(CalloutId.LookAway));
        Assert.Equal(ChimeTone.Hit, ChimeSynth.ToneFor(CalloutId.Hit));
        var all = Enum.GetValues<ChimeTone>().Select(t => Convert.ToBase64String(ChimeSynth.Wav(t))).ToHashSet();
        Assert.Equal(Enum.GetValues<ChimeTone>().Length, all.Count); // every tone sounds different
    }

    [Fact]
    public void PlaceholderEnrageIsHidden()
    {
        Assert.False(TimerFilter.ShouldShow(10000, 9999, false, 30));
        Assert.False(TimerFilter.ShouldShow(10000, 5, true, 30));
    }

    [Fact]
    public void FarMechanicsHiddenOnlyWhenAsked()
    {
        Assert.True(TimerFilter.ShouldShow(12, 8, true, 30));
        Assert.False(TimerFilter.ShouldShow(60, 45, true, 30));
        Assert.True(TimerFilter.ShouldShow(60, 45, false, 30));
    }
}

public class HintMappingFromCactbotReview
{
    [Theory]
    [InlineData("GTFO from stack!", CalloutId.GetOut)]
    [InlineData("GTFO from other stacks!", CalloutId.GetOut)]
    [InlineData("GTFO from spreads!", CalloutId.GetOut)]
    [InlineData("GTFO from forbidden stacks!", CalloutId.GetOut)]
    [InlineData("Bait away from raid!", CalloutId.BaitAway)]
    [InlineData("Stack!", CalloutId.Stack)]
    [InlineData("Spread!", CalloutId.Spread)]
    public void ComponentHintsMapToTheRightCallout(string hint, CalloutId expected)
    {
        Assert.Equal(expected, CalloutLogic.FromHint(hint, true)!.Value.Id);
    }

    [Fact]
    public void BaitAwayLooksLikeSpread()
    {
        Assert.Equal(CalloutKind.Spread, CalloutLogic.Kind(CalloutId.BaitAway));
        Assert.Equal("AWAY FROM PARTY", CalloutLogic.Text(CalloutId.BaitAway));
    }
}
