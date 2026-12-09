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
    public void BigRaidwideWithBleedIsTemperanceThenAsylum()
    {
        Assert.Equal(W.Temperance.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, Big: true, Bleed: true)], Healthy, 100, AllReady)!.Value.ActionId);
        Assert.Equal(W.Asylum.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, Big: true, Bleed: true)], Healthy, 100, AllBut(W.Temperance))!.Value.ActionId);
    }

    // Dawntrail, checked against the Console Games Wiki (research/RAIDWIDES-DAWNTRAIL.md); IDs are the casts the overlay sees
    [Theory]
    [InlineData(0x8FB6u, true, false, 1)] // Alexandria, Eliminator: Holo Ark, high damage
    [InlineData(0xAB15u, false, false, 1)] // Meso Terminal: Sensory Deprivation
    [InlineData(0x8D41u, false, true, 1)] // Valigarmanda: Skyruin leaves a DoT
    [InlineData(0x8D4Au, false, false, 4)] // Valigarmanda: Hail of Feathers, 4 hits
    [InlineData(0x8D65u, true, true, 3)] // Valigarmanda: Tulidisaster, 3 hits + DoT
    [InlineData(0x9A6Bu, false, false, 5)] // Queen Eternal: Absolute Authority pulses
    [InlineData(0xA83Eu, false, false, 3)] // Zelenia: Valorous Ascension, 3 hits
    [InlineData(0xAB5Du, false, true, 3)] // Guardian Arkveld: Forged Fury, 3 hits + Guardian Will DoT
    [InlineData(0xB246u, true, false, 1)] // Doomtrain: Runaway Train, high damage
    [InlineData(0xC327u, true, false, 6)] // Enuo: Lightless World, six massive hits
    [InlineData(0x9008u, true, true, 3)] // Valigarmanda Ex: Tulidisaster
    [InlineData(0xA04Au, true, false, 1)] // Queen Eternal Ex: Authority Eternal, high damage
    [InlineData(0xA8C6u, false, false, 3)] // Zelenia Ex: Valorous Ascension
    [InlineData(0xAB9Eu, false, true, 3)] // Guardian Arkveld Ex: Forged Fury
    [InlineData(0xC36Du, true, false, 6)] // Enuo Ex: Lightless World
    public void DawntrailRaidwidesAreClassified(uint id, bool big, bool bleed, int hits)
    {
        var p = RaidwideProfile.Find(id);
        Assert.NotNull(p);
        Assert.Equal(big, p.Value.Big);
        Assert.Equal(bleed, p.Value.Bleed);
        Assert.Equal(hits, p.Value.Hits);
    }

    [Fact]
    public void HpToOneMeansHealAfterNotMitigate()
    {
        // Kokytos / Abyssal Nox: Temperance's mitigation can't help, Plenary for the heals right after
        Assert.Equal(W.PlenaryIndulgence.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, HpTo1: true)], Healthy, 90, AllReady)!.Value.ActionId);
        // and it's never "saved" for a bigger raidwide
        Assert.Equal(W.PlenaryIndulgence.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, HpTo1: true, NextBigIn: 30)], Healthy, 90, AllReady)!.Value.ActionId);
        Assert.Equal(W.Temperance.ActionId, W.Advise([new(IncomingKind.Raidwide, 4, HpTo1: true)], Healthy, 90, AllBut(W.PlenaryIndulgence))!.Value.ActionId);
    }

    // Endwalker, checked against the Console Games Wiki (research/RAIDWIDES-ENDWALKER.md)
    [Theory]
    [InlineData(0x7625u, false, false, 8, false)] // Fell Court of Troia: Corruptor's Pitch, 7 weak + 1 strong
    [InlineData(0x7631u, false, true, 1, false)] // Fell Court of Troia: Cursed Echo bleeds
    [InlineData(0x6C27u, false, false, 1, true)] // Zodiark: Kokytos, HP to 1
    [InlineData(0x65BBu, true, false, 1, false)] // Hydaelyn: Exodus
    [InlineData(0x6B59u, true, false, 1, false)] // Endsinger: Ultimate Fate
    [InlineData(0x7597u, true, false, 10, false)] // Barbariccia: Knuckle Drum
    [InlineData(0x7CD2u, true, true, 1, false)] // Rubicante: Blazing Rapture + Burns
    [InlineData(0x8AF7u, false, false, 1, true)] // Zeromus: Abyssal Nox, HP to 1
    [InlineData(0x8B1Au, true, false, 7, false)] // Zeromus: Nostalgia, 7 hits
    [InlineData(0x67F0u, true, true, 1, false)] // Zodiark Ex: Phobos, heavy + bleed
    [InlineData(0x6C60u, false, false, 1, true)] // Zodiark Ex: Kokytos
    [InlineData(0x72C3u, false, true, 5, false)] // Endsinger Ex: Telomania, 5 hits, bleed on the last
    [InlineData(0x8B4Cu, true, true, 1, false)] // Zeromus Ex: Big Bang
    public void EndwalkerRaidwidesAreClassified(uint id, bool big, bool bleed, int hits, bool hpTo1)
    {
        var p = RaidwideProfile.Find(id);
        Assert.NotNull(p);
        Assert.Equal(big, p.Value.Big);
        Assert.Equal(bleed, p.Value.Bleed);
        Assert.Equal(hits, p.Value.Hits);
        Assert.Equal(hpTo1, p.Value.HpTo1);
    }

    // Shadowbringers, checked against the Console Games Wiki (research/RAIDWIDES-SHADOWBRINGERS.md)
    [Theory]
    [InlineData(0x358Cu, false, true, 1, false)] // Dohn Mheg: Virtuosic Capriccio bleeds
    [InlineData(0x4B6Au, false, true, 1, false)] // Anamnesis Anyder: Inscrutability, incurable bleed
    [InlineData(0x5B57u, true, false, 1, false)] // Paglth'an: Gigaflare, high damage
    [InlineData(0x4F27u, false, false, 1, true)] // Warrior of Light: Terror Unleashed, HP to 1
    [InlineData(0x4F29u, true, false, 1, false)] // Warrior of Light: Elddragon Dive, high damage
    [InlineData(0x4AAEu, true, false, 1, false)] // Ruby Weapon: Dalamud Impact
    [InlineData(0x47C8u, true, false, 1, false)] // Hades Ex: Universal Manipulation, extreme damage
    [InlineData(0x47CCu, false, false, 1, false)] // Hades Ex: Blight raises damage taken; not a DoT
    [InlineData(0x47F4u, false, true, 2, false)] // Hades Ex: Quadrastrike, 2 hits then a 30 s bleed
    [InlineData(0x4F09u, false, false, 1, true)] // Warrior of Light Ex: Terror Unleashed
    public void ShadowbringersRaidwidesAreClassified(uint id, bool big, bool bleed, int hits, bool hpTo1)
    {
        var p = RaidwideProfile.Find(id);
        Assert.NotNull(p);
        Assert.Equal(big, p.Value.Big);
        Assert.Equal(bleed, p.Value.Bleed);
        Assert.Equal(hits, p.Value.Hits);
        Assert.Equal(hpTo1, p.Value.HpTo1);
    }

    // Stormblood, checked against the Console Games Wiki (research/RAIDWIDES-STORMBLOOD.md)
    [Theory]
    [InlineData(0x206Du, true, false, false)] // Ala Mhigo: Concentrativity, high damage
    [InlineData(0x314Bu, true, false, false)] // The Burn: Rime Wreath, high damage
    [InlineData(0x3844u, false, false, true)] // Yojimbo: Zanma Zanmai drops everyone to 1 HP
    [InlineData(0x2147u, true, true, false)] // Lakshmi Ex: Stotram, high damage and Bleeding
    [InlineData(0x25DBu, true, true, false)] // Shinryu Ex: Hellfire, extreme damage and Burns
    [InlineData(0x25DCu, true, false, false)] // Shinryu Ex: Judgment Bolt
    [InlineData(0x2BCCu, true, false, false)] // Tsukuyomi Ex: Dispersivity
    [InlineData(0x27EAu, true, false, false)] // Byakko Ex: Vacuum Blade
    [InlineData(0x37C9u, true, false, false)] // Seiryu: Strength of Spirit, heavy damage
    public void StormbloodRaidwidesAreClassified(uint id, bool big, bool bleed, bool hpTo1)
    {
        var p = RaidwideProfile.Find(id);
        Assert.NotNull(p);
        Assert.Equal(big, p.Value.Big);
        Assert.Equal(bleed, p.Value.Bleed);
        Assert.Equal(hpTo1, p.Value.HpTo1);
    }

    // Heavensward, checked against the Console Games Wiki (research/RAIDWIDES-HEAVENSWARD.md)
    [Theory]
    [InlineData(0x7C9Cu, false, true, 1)] // Aetherochemical Research Facility: Universal Manipulation bleeds
    [InlineData(0x8100u, true, false, 1)] // Aetherochemical Research Facility: Annihilation, heavy damage
    [InlineData(0x17F9u, true, false, 1)] // Hullbreaker Isle (Hard): Bullet Hell
    [InlineData(0xEB5u, true, false, 1)] // Ravana Ex: Chandrahas
    [InlineData(0x1571u, true, false, 1)] // Sephirot Ex: Ein Sof Ohr, massive damage
    [InlineData(0x17AAu, true, false, 1)] // Nidhogg Ex: Final Chorus
    [InlineData(0x1AE1u, true, false, 1)] // Sophia Ex: The Scales of Wisdom
    [InlineData(0x19C5u, false, false, 2)] // Sophia Ex: Cintamani, back-to-back casts
    [InlineData(0x1C60u, true, false, 1)] // Zurvan Ex: Ahura Mazda
    public void HeavenswardRaidwidesAreClassified(uint id, bool big, bool bleed, int hits)
    {
        var p = RaidwideProfile.Find(id);
        Assert.NotNull(p);
        Assert.Equal(big, p.Value.Big);
        Assert.Equal(bleed, p.Value.Bleed);
        Assert.Equal(hits, p.Value.Hits);
    }

    // A Realm Reborn, checked against the Console Games Wiki (research/RAIDWIDES-REALMREBORN.md)
    [Theory]
    [InlineData(0xB09Eu, false, true, 1)] // Aurum Vale: Gold Rush, stacking damage over time on everyone
    [InlineData(0x7255u, false, false, 3)] // Castrum Meridianum: Incendiary Support, 3 hits
    [InlineData(0x72A9u, false, false, 4)] // Castrum Meridianum: boosted Artificial Plasma, 4 hits
    [InlineData(0x715Eu, true, false, 1)] // Porta Decumana: Tank Purge, heavy damage
    [InlineData(0x54Du, true, false, 1)] // Ifrit (Hard): Hellfire
    [InlineData(0x569u, true, false, 1)] // Garuda (Hard): Aerial Blast, massive damage
    [InlineData(0x7221u, true, false, 1)] // Thornmarch (Hard): Memento Moogle
    public void RealmRebornRaidwidesAreClassified(uint id, bool big, bool bleed, int hits)
    {
        var p = RaidwideProfile.Find(id);
        Assert.NotNull(p);
        Assert.Equal(big, p.Value.Big);
        Assert.Equal(bleed, p.Value.Bleed);
        Assert.Equal(hits, p.Value.Hits);
    }

    [Fact]
    public void BarbaricciaUpbraidIsNotARaidwide() => Assert.Null(RaidwideProfile.Find(0x75A8)); // a pair stack next to Knuckle Drum on the timeline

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
