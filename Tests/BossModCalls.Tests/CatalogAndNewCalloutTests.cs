using BossMod.Fork;
using Xunit;

public class CatalogAndNewCalloutTests
{
    [Fact]
    public void EveryCalloutIsInTheListWithWhatToDo()
    {
        foreach (var id in Enum.GetValues<CalloutId>())
        {
            if (id == CalloutId.None)
            {
                continue;
            }
            var info = CalloutCatalog.Get(id);
            Assert.True(info != null, $"{id} missing from the callout list");
            Assert.False(string.IsNullOrWhiteSpace(info!.Summary));
            Assert.False(string.IsNullOrWhiteSpace(info.WhatToDo));
        }
        Assert.Equal(CalloutCatalog.All.Length, CalloutCatalog.All.Select(i => i.Id).Distinct().Count());
    }

    [Fact]
    public void EverySpokenCalloutHasAVoiceClip()
    {
        var dir = FindVoiceDir();
        foreach (var id in Enum.GetValues<CalloutId>())
        {
            if (id is CalloutId.None or CalloutId.Custom)
            {
                continue;
            }
            Assert.True(File.Exists(Path.Combine(dir, id + ".wav")), $"no clip for {id}");
        }
    }

    [Fact]
    public void KillAddsIsOffByDefaultEverythingElseOn()
    {
        Assert.False(CalloutCatalog.OnByDefault(CalloutId.KillAdds));
        Assert.All(CalloutCatalog.All.Where(i => i.Id != CalloutId.KillAdds), i => Assert.True(i.OnByDefault));
    }

    [Theory]
    [InlineData("Grab the tether!", CalloutId.GrabTether)]
    [InlineData("Stretch the tether!", CalloutId.StretchTether)]
    [InlineData("Pull A & B further apart!", CalloutId.StretchTether)]
    [InlineData("Pass tether to tank!", CalloutId.PassTether)]
    [InlineData("Give tether away!", CalloutId.PassTether)]
    [InlineData("Break the chains!", CalloutId.BreakTether)]
    [InlineData("Interrupt donut caster!", CalloutId.Interrupt)]
    [InlineData("Taunt!", CalloutId.Provoke)]
    [InlineData("Provoke!", CalloutId.Provoke)]
    [InlineData("Pass aggro to co-tank!", CalloutId.PassAggro)]
    [InlineData("You were doomed! Get healed to full fast.", CalloutId.HealToFull)]
    [InlineData("Heal yourself to full! (Doom).", CalloutId.HealToFull)]
    [InlineData("Cleanse yourself! (Bleed).", CalloutId.CleanseYourself)]
    [InlineData("Cleanse Alice!", CalloutId.Esuna)]
    [InlineData("Hide behind crystal!", CalloutId.Hide)]
    [InlineData("Kite the orb!", CalloutId.Kite)]
    [InlineData("Target Bomb!", CalloutId.KillAdds)]
    [InlineData("Kill the Bombs!", CalloutId.KillAdds)]
    [InlineData("Share damage inside wildcharge!", CalloutId.Stack)]
    [InlineData("Heatstroke on you in 3s. (Pyretic!)", CalloutId.StopEverything)]
    [InlineData("Cold Sweats on you in 3s. (Freezing!)", CalloutId.Move)]
    [InlineData("GTFO from stack!", CalloutId.GetOut)]
    public void FightTextMapsToTheRightCallout(string hint, CalloutId expected) => Assert.Equal(expected, CalloutLogic.FromHint(hint, true)?.Id);

    [Fact]
    public void KillAddsKeepsTheNameFromTheFight() => Assert.Equal("TARGET BOMB", CalloutLogic.FromHint("Target Bomb!", true)?.CustomText);

    [Fact]
    public void NewWordsAreSpelledOut()
    {
        Assert.Equal("GRAB TETHER", CalloutLogic.Text(CalloutId.GrabTether));
        Assert.Equal("PASS AGGRO", CalloutLogic.Text(CalloutId.PassAggro));
        Assert.Equal("HEAL TO FULL", CalloutLogic.Text(CalloutId.HealToFull));
        Assert.Equal("INTERRUPT", CalloutLogic.Text(CalloutId.Interrupt));
    }

    private static string FindVoiceDir()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var p = Path.Combine(d.FullName, "BossMod", "Fork", "Voice");
            if (Directory.Exists(p))
            {
                return p;
            }
        }
        throw new DirectoryNotFoundException("BossMod/Fork/Voice");
    }
}

public class WrapTests
{
    [Fact]
    public void WrapsAtSpacesWithinWidth()
    {
        var lines = CalloutCatalog.Wrap("Walk out of the coloured shape before the countdown ends.", 20);
        Assert.All(lines, l => Assert.True(l.Length <= 20, l));
        Assert.Equal("Walk out of the coloured shape before the countdown ends.", string.Join(" ", lines));
    }
}
