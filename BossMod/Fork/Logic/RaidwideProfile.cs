namespace BossMod.Fork;

// FORK: what kind of raidwide an ability is (from tools/gen-raidwide-profiles.js, table in RaidwideProfileTable.g.cs).
// NextBigIn: seconds until the next big or multi-hit raidwide in the same fight, 0 = none within a couple of minutes.
public readonly record struct RaidwideProfile(uint ActionId, bool Big, bool Bleed, int Hits, float NextBigIn)
{
    private static readonly Dictionary<uint, RaidwideProfile> _byId = RaidwideProfileTable.Entries.ToDictionary(e => e.ActionId);

    public static RaidwideProfile? Find(uint actionId) => _byId.TryGetValue(actionId, out var p) ? p : null;
    public static int Count => _byId.Count;
}
