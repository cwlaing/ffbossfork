namespace BossMod.Fork;

// FORK: every callout the overlay can show, grouped, with what it means and what to do.
// Drives the callout list (window and settings page) and the practice captions. Pure data, unit tested.
public sealed record CalloutInfo(CalloutId Id, string Group, string Summary, string WhatToDo, bool OnByDefault = true);

public static class CalloutCatalog
{
    public static readonly CalloutInfo[] All =
    [
        // where to stand
        new(CalloutId.GetOut, "Where to stand", "You're standing in an AoE that goes off soon.",
            "Walk out of the coloured shape before the countdown ends. The bright green ground and arrow show the nearest safe spot."),
        new(CalloutId.GetIn, "Where to stand", "The safe spot is close to or under the boss (donut AoEs).",
            "Run in towards the boss's centre, inside the ring, before it goes off."),
        new(CalloutId.Behind, "Where to stand", "The boss is about to hit its front. Safe spot: behind it.",
            "Run around to the boss's back. Stay close so you don't drift into other AoEs."),
        new(CalloutId.Front, "Where to stand", "The boss is about to hit its back. Safe spot: in front.",
            "Move to the boss's front. If you're not the tank, stand a little to the side of the tank."),
        new(CalloutId.Sides, "Where to stand", "The boss is about to hit front and back. Safe spot: its sides.",
            "Move to the boss's left or right flank."),
        new(CalloutId.Hide, "Where to stand", "Line of sight: something will hit everyone it can see.",
            "Get behind the object the fight names (a tank, crystal, boulder or wall) so it blocks the boss's view of you."),
        new(CalloutId.Kite, "Where to stand", "Something is chasing you (an add, orb or puddles that follow you).",
            "Keep moving and lead it away from the party. Walk in a wide circle around the edge so you don't run out of room."),

        // stack and spread
        new(CalloutId.Stack, "Stack and spread", "A shared hit is coming on a marked player.",
            "Stand on top of the marked player so the damage is split between you. More people = less damage each."),
        new(CalloutId.StackOnYou, "Stack and spread", "The shared hit is on you.",
            "Stay still or move towards the party so they can stack on you. Don't run away from them."),
        new(CalloutId.Spread, "Stack and spread", "A hit will land on you and anyone near you.",
            "Move away from everyone so nobody else takes it. Go to your spread spot if the group has one."),
        new(CalloutId.BaitAway, "Stack and spread", "A baited AoE (cone, line or puddle) is aimed at you.",
            "Take it away from the party, usually to the edge of the arena, and point it where nobody is standing."),
        new(CalloutId.Tower, "Stack and spread", "A tower is about to go off.",
            "Stand inside a tower. Each tower needs the right number of people in it, or everyone takes damage."),

        // mechanics
        new(CalloutId.LookAway, "Mechanics", "A gaze attack is coming.",
            "Turn your character to face away from the eye or the caster before it goes off. Look at the arrow on the radar."),
        new(CalloutId.LookAt, "Mechanics", "An inverted gaze: you must face it.",
            "Turn your character to face the caster before it goes off."),
        new(CalloutId.Knockback, "Mechanics", "You're about to be knocked back.",
            "Use Arm's Length or Surecast, or stand where the push won't throw you out of the arena or into an AoE."),
        new(CalloutId.StopEverything, "Mechanics", "Pyretic or an acceleration bomb is about to go off on you.",
            "When the countdown ends: don't move, don't cast, don't attack and don't turn. Let go of the controls until it's over."),
        new(CalloutId.DontMove, "Mechanics", "A debuff punishes moving when it goes off.",
            "Stand still when the countdown ends. Attacking and casting are fine."),
        new(CalloutId.Move, "Mechanics", "A debuff punishes standing still when it goes off (freezing and the like).",
            "Be walking when the countdown ends, even just a small circle."),

        // tethers
        new(CalloutId.GrabTether, "Tethers", "A tether needs someone to take it.",
            "Walk through the tether line (or stand where the fight says) so it attaches to you instead of someone else."),
        new(CalloutId.StretchTether, "Tethers", "Your tether hurts more when it's short.",
            "Move away from whatever it's attached to until the line changes colour or the hint goes away."),
        new(CalloutId.PassTether, "Tethers", "You need to give your tether to someone else.",
            "Walk next to the player who should take it (often the other tank) so it jumps to them."),
        new(CalloutId.BreakTether, "Tethers", "Your tether breaks if you get far enough apart.",
            "Move away from your partner (or the add) until the tether snaps."),

        // damage
        new(CalloutId.Tankbuster, "Damage", "A very big hit on a tank.",
            "Tank: use a mitigation cooldown. Healer: shield or heal the tank first. Everyone else: stay away from the tank."),
        new(CalloutId.Raidwide, "Damage", "Damage to the whole party.",
            "Healers and tanks: use party mitigation or shields now. Everyone: be at full HP."),

        // tanks
        new(CalloutId.Provoke, "Tanks", "Tank swap: it's your turn to take the boss.",
            "Use Provoke on the boss now. You'll get its attention straight away."),
        new(CalloutId.PassAggro, "Tanks", "Tank swap: the other tank should take the boss.",
            "Use Shirk on the other tank (or wait for them to Provoke) and move away from the boss's front."),

        // job roles
        new(CalloutId.Interrupt, "Job roles", "A cast that should be stopped. Only shown to jobs with an interrupt.",
            "Tanks: Interject. Bard, Machinist, Dancer: Head Graze. Target the caster and press it before the cast bar finishes."),
        new(CalloutId.Esuna, "Job roles", "A party member has a debuff you can remove. Healers and Bard only.",
            "Use Esuna (healers) or The Warden's Paean (Bard) on the player named."),
        new(CalloutId.HealToFull, "Job roles", "Doom or a similar debuff: you die when it runs out unless you're at full HP.",
            "Get healed to 100% HP (or heal yourself) before the debuff timer ends. Healers: top up the named player first."),
        new(CalloutId.CleanseYourself, "Job roles", "You have a debuff that must be cleansed.",
            "Ask for Esuna, or cleanse yourself if your job can. Some fights give you a special cleansing spot instead."),
        new(CalloutId.KillNow, "Mechanics", "Adds that wipe the party if they are still alive when a timer or gauge runs out (shows the name and how many are left).",
            "Everyone switches to the named adds and kills them all, then goes back to the boss. This one is on even though KILL ADDS is off."),
        new(CalloutId.KillAdds, "Job roles", "A priority target is up (shows its name). Off by default because it can be noisy.",
            "Switch your target to the named add and kill it before going back to the boss.", OnByDefault: false),

        // other
        new(CalloutId.Hit, "Other", "Practice only: you were still in the AoE when it went off.",
            "Nothing to do in real fights. In practice it means you were a bit late."),
        new(CalloutId.Custom, "Other", "Any other fight text we couldn't put a word to.",
            "Read the text. It's the fight module's own instruction, shortened. Shown in red, no voice."),
    ];

    private static readonly Dictionary<CalloutId, CalloutInfo> _byId = All.ToDictionary(i => i.Id);

    public static CalloutInfo? Get(CalloutId id) => _byId.GetValueOrDefault(id);

    public static bool OnByDefault(CalloutId id) => Get(id)?.OnByDefault ?? true;

    public static IEnumerable<string> Groups => All.Select(i => i.Group).Distinct();

    // splits text into lines of at most `width` characters, breaking at spaces
    public static List<string> Wrap(string text, int width)
    {
        var lines = new List<string>();
        var line = "";
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + 1 + word.Length > width)
            {
                lines.Add(line);
                line = word;
            }
            else
            {
                line = line.Length == 0 ? word : line + " " + word;
            }
        }
        if (line.Length > 0)
        {
            lines.Add(line);
        }
        return lines;
    }
}
