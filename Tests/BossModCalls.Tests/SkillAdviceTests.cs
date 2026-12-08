using BossMod.Fork;
using Xunit;
using W = BossMod.Fork.SkillAdvice.Whm;

public class SkillAdviceTests
{
    private static readonly PartyHp[] Healthy = [new("Tank One", 1f, false), new("Me Healer", 1f, true)];
    private static Func<uint, bool> AllReady => _ => true;
    private static Func<uint, bool> AllBut(params Skill[] used) => id => !used.Any(s => s.ActionId == id);

    [Fact]
    public void NothingComingNothingSaid() => Assert.Null(W.Advise([], Healthy, 100, AllReady));

    [Fact]
    public void SingleRaidwideTemperanceFirst()
    {
        var s = W.Advise([new(IncomingKind.Raidwide, 4)], Healthy, 100, AllReady);
        Assert.Equal(W.Temperance.ActionId, s!.Value.ActionId);
        Assert.Equal(4, s.Value.SecondsLeft);
    }

    [Fact]
    public void SingleRaidwideFallsBackToPlenaryThenLiturgy()
    {
        Assert.Equal(W.PlenaryIndulgence.ActionId, W.Advise([new(IncomingKind.Raidwide, 4)], Healthy, 100, AllBut(W.Temperance))!.Value.ActionId);
        Assert.Equal(W.LiturgyOfTheBell.ActionId, W.Advise([new(IncomingKind.Raidwide, 4)], Healthy, 100, AllBut(W.Temperance, W.PlenaryIndulgence))!.Value.ActionId);
    }

    [Fact]
    public void MultiHitRaidwideIsLiturgy()
    {
        // known multi-hit cast
        Assert.Equal(W.LiturgyOfTheBell.ActionId, W.Advise([new(IncomingKind.Raidwide, 3, Hits: 5)], Healthy, 100, AllReady)!.Value.ActionId);
        // two raidwides close together
        Assert.Equal(W.LiturgyOfTheBell.ActionId, W.Advise([new(IncomingKind.Raidwide, 3), new(IncomingKind.Raidwide, 9)], Healthy, 100, AllReady)!.Value.ActionId);
        Assert.Equal("LITURGY OF THE BELL", W.Advise([new(IncomingKind.Raidwide, 3, Hits: 5)], Healthy, 100, AllReady)!.Value.Text);
    }

    [Fact]
    public void RaidwideTooFarAwayIsIgnored() => Assert.Null(W.Advise([new(IncomingKind.Raidwide, 12)], Healthy, 100, AllReady));

    [Fact]
    public void LevelGatesSkills()
    {
        // level 75: no Temperance (80) or Liturgy (90), Plenary (70) is next
        Assert.Equal(W.PlenaryIndulgence.ActionId, W.Advise([new(IncomingKind.Raidwide, 4)], Healthy, 75, AllReady)!.Value.ActionId);
        // level 60 multi-hit: Asylum
        Assert.Equal(W.Asylum.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, Hits: 3)], Healthy, 60, AllReady)!.Value.ActionId);
    }

    [Fact]
    public void TankbusterOnTankShieldsThem()
    {
        var s = W.Advise([new(IncomingKind.Tankbuster, 3, "Tank One")], Healthy, 100, AllReady);
        Assert.Equal(W.Aquaveil.ActionId, s!.Value.ActionId);
        Assert.Equal("AQUAVEIL ON TANK", s.Value.Text);
        Assert.Equal(W.DivineBenison.ActionId, W.Advise([new(IncomingKind.Tankbuster, 3, "Tank One")], Healthy, 100, AllBut(W.Aquaveil))!.Value.ActionId);
    }

    [Fact]
    public void TankbusterWithUnknownTargetOrOnMeSaysNothing()
    {
        Assert.Null(W.Advise([new(IncomingKind.Tankbuster, 3)], Healthy, 100, AllReady));
        Assert.Null(W.Advise([new(IncomingKind.Tankbuster, 3, "Me Healer", TargetIsMe: true)], Healthy, 100, AllReady));
    }

    [Fact]
    public void RaidwideBeatsTankbuster() =>
        Assert.Equal(W.Temperance.ActionId, W.Advise([new(IncomingKind.Tankbuster, 2, "Tank One"), new(IncomingKind.Raidwide, 5)], Healthy, 100, AllReady)!.Value.ActionId);

    [Fact]
    public void EmergencyHealsComeFirst()
    {
        PartyHp[] party = [new("Tank One", 0.2f, false), new("Me Healer", 1f, true)];
        var s = W.Advise([new(IncomingKind.Raidwide, 4)], party, 100, AllReady);
        Assert.Equal("BENEDICTION ON TANK", s!.Value.Text);
        Assert.Equal(W.Tetragrammaton.ActionId, W.Advise([], [new("Tank One", 0.4f, false)], 100, AllReady)!.Value.ActionId);
        Assert.Null(W.Advise([], [new("Tank One", 0.4f, false)], 100, AllReady, emergencyHeals: false));
        // dead players (0 HP) aren't "low"
        Assert.Null(W.Advise([], [new("Tank One", 0f, false)], 100, AllReady));
    }

    [Fact]
    public void RoyalBanishmentIsKnownMultiHit() => Assert.Equal(5, SkillAdvice.MultiHitCasts[0x8F24]);

    [Fact]
    public void PlainRaidwideSavesStrongCooldownsForABigOneSoon()
    {
        // big hit 40 s later: Temperance (120 s) and Liturgy (180 s) wait, Plenary goes now
        Assert.Equal(W.PlenaryIndulgence.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, NextBigIn: 40)], Healthy, 100, AllReady)!.Value.ActionId);
        // next big one is past Temperance's cooldown: use it
        Assert.Equal(W.Temperance.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, NextBigIn: 150)], Healthy, 100, AllReady)!.Value.ActionId);
        // nothing else ready: say nothing rather than burn Temperance
        Assert.Null(W.Advise([new(IncomingKind.Raidwide, 4, NextBigIn: 40)], Healthy, 100, AllBut(W.PlenaryIndulgence)));
    }

    [Fact]
    public void BigRaidwideUsesStrongCooldownsEvenWithMoreComing() =>
        Assert.Equal(W.Temperance.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, Big: true, NextBigIn: 40)], Healthy, 100, AllReady)!.Value.ActionId);

    [Fact]
    public void BleedRaidwideIsAsylum() =>
        Assert.Equal(W.Asylum.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, Bleed: true)], Healthy, 100, AllReady)!.Value.ActionId);

    [Fact]
    public void FightDataKnowsDawntrailRaidwides()
    {
        Assert.True(RaidwideProfile.Count > 300);
        Assert.Equal(5, RaidwideProfile.Find(0x8F24)!.Value.Hits); // Queen Eternal: Royal Banishment
        Assert.True(RaidwideProfile.Find(0x8EFC)!.Value.Hits > 1); // Queen Eternal: Aethertithe
        Assert.True(RaidwideProfile.Find(0x9370)!.Value.Big); // Zoraal Ja: Soul Overflow
        Assert.True(RaidwideProfile.Find(0x9130)!.Value.Bleed); // Strayborough Deadwalk: Malicious Mist
        Assert.False(RaidwideProfile.Find(0x8E23)!.Value.Big); // Alexandria: Cytolysis
        Assert.Null(RaidwideProfile.Find(0x1));
    }
}
