using BossMod.Fork;
using Xunit;

// The built-in callout table, including the gap-fill rows that also run on top of BossMod's own fight modules.
public class FallbackTableTests
{
    private static readonly FallbackCalloutEntry[] Table = FallbackCalloutTable.Entries;

    [Fact]
    public void RowsAreUnique()
    {
        Assert.Equal(Table.Length, Table.Select(e => (e.Zone, e.Id, e.Trigger)).Distinct().Count());
    }

    [Fact]
    public void EveryRowNamesARealCallout()
    {
        Assert.All(Table, e => Assert.True(e.Callout is not (CalloutId.None or CalloutId.Custom) && CalloutCatalog.Get(e.Callout) != null, $"{e}"));
    }

    [Fact]
    public void DelaysOnlyOnAbilities()
    {
        Assert.All(Table.Where(e => e.Delay != 0), e => Assert.Equal(FallbackTrigger.Ability, e.Trigger));
        Assert.All(Table, e => Assert.InRange(e.Delay, 0, 30));
    }

    [Fact]
    public void HasGapFillRows()
    {
        Assert.Contains(Table, e => e.FillsGap);
        Assert.Contains(Table, e => e.Trigger == FallbackTrigger.Ability);
    }

    // audited by hand: BossMod's modules have nothing for these
    [Theory]
    [InlineData(1199, 0x8FB5, FallbackTrigger.Ability, CalloutId.Raidwide)] // Alexandria, Eliminator: Holo Ark (no cast bar)
    [InlineData(1208, 0x988F, FallbackTrigger.Cast, CalloutId.Knockback)] // Origenics, Ambrose: Psychokinetic Charge
    [InlineData(1257, 0xA770, FallbackTrigger.Cast, CalloutId.Raidwide)] // R5S: Let's Pose
    [InlineData(1082, 0x784A, FallbackTrigger.Cast, CalloutId.Tankbuster)] // P5S: Toxic Crunch (hand-added)
    [InlineData(1202, 0x8F24, FallbackTrigger.Cast, CalloutId.Raidwide)] // Interphos: Royal Banishment (hand-added)
    [InlineData(1199, 0x8FBB, FallbackTrigger.Cast, CalloutId.Raidwide)] // Alexandria, Eliminator: Elimination (hand-added)
    public void KnownGapsAreFilled(int zone, int id, FallbackTrigger trigger, CalloutId callout)
    {
        var row = Table.SingleOrDefault(e => e.Zone == zone && e.Id == id && e.Trigger == trigger);
        Assert.True(row.FillsGap, $"{zone}/{id:X} is not a gap-fill row");
        Assert.Equal(callout, row.Callout);
    }

    [Fact]
    public void HoloArkWaitsForTheWindUp()
    {
        // Cactbot: the visual comes ~10s before the hit; call it 5s after the visual
        var row = Table.Single(e => e.Zone == 1199 && e.Id == 0x8FB5 && e.Trigger == FallbackTrigger.Ability);
        Assert.Equal(5f, row.Delay);
    }
}
