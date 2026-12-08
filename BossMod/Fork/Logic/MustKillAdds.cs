namespace BossMod.Fork;

// FORK: adds that wipe the party if they are still alive when a timer or gauge runs out. Checked by hand against fight
// guides (research/AUDIT.md). These always show KILL: NAME, even with the general KILL ADDS callout off.
// Keyed by the add's object ID (BNpcBase), which is unique across the game.
public static class MustKillAdds
{
    public static readonly IReadOnlyDictionary<uint, string> Oids = new Dictionary<uint, string>
    {
        [0x41D1] = "Alexandria, Eliminator: Lightning Generator (Holo Ark wipes the party when their gauge fills)",
    };

    public static bool Contains(uint oid) => Oids.ContainsKey(oid);

    // "KILL: LIGHTNING GENERATOR x6"
    public static string Text(string name, int count) => $"KILL: {CalloutLogic.Shorten(name, 22)}{(count > 1 ? $" x{count}" : "")}";
}
