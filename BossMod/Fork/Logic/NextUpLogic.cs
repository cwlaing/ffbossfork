namespace BossMod.Fork;

// FORK: the small "next up" line under the callouts: "Raidwide 8s · Stack 14s".
public static class NextUpLogic
{
    public static string Format(IReadOnlyList<(string Name, double Seconds)> upcoming, int maxItems, double window)
    {
        var parts = new List<string>();
        foreach (var (name, seconds) in upcoming)
        {
            if (parts.Count >= maxItems || seconds > window)
            {
                break;
            }
            if (string.IsNullOrWhiteSpace(name) || name.StartsWith('?') || seconds < 0)
            {
                continue;
            }
            parts.Add($"{name} {Math.Max(0, seconds):0}s");
        }
        return string.Join("  ·  ", parts);
    }
}
