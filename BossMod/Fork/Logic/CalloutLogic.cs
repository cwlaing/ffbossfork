namespace BossMod.Fork;

// FORK: pure logic for the big on-screen callouts. No Dalamud or game types here, so it is unit tested.

// At most four colours, by what the player has to do.
public enum CalloutKind { Move, Stack, Spread, Special }

// Fixed vocabulary. Every id has a pre-rendered voice clip named <id>.wav (see Fork/Voice).
public enum CalloutId
{
    None,
    GetOut,
    GetIn,
    Stack,
    StackOnYou,
    Spread,
    LookAway,
    LookAt,
    Knockback,
    Tower,
    Tankbuster,
    Raidwide,
    Behind,
    Front,
    Sides,
    Move,
    Hit,
    BaitAway, // a baited AoE is on you: take it away from the party
    StopEverything, // pyretic-style debuff: no moving, casting or attacking when it goes off
    DontMove, // don't move when it goes off (attacking is fine)
    GrabTether, // take a tether onto yourself
    StretchTether, // move away from the tether's other end until it's safe
    PassTether, // give your tether to someone else
    BreakTether, // move far enough apart to snap it
    Interrupt, // an interruptible cast that should be stopped (only for jobs that have an interrupt)
    Provoke, // tank swap: provoke the boss
    PassAggro, // tank swap: let the other tank take it (Shirk)
    HealToFull, // Doom and similar: you (or someone) must be at full HP before it runs out
    CleanseYourself, // a debuff you have to get cleansed
    KillAdds, // a priority target is up (text carries its name); off by default
    KillNow, // an add that wipes the party if it lives (text carries its name and count); on by default
    Hide, // line of sight: get behind something
    Kite, // something chases you: keep moving and lead it away
    Esuna, // a party member has a debuff you can cleanse (text carries their name)
    Custom, // free text from a module hint we couldn't map; shown but not spoken
}

// Something the live fight (or practice) says is about to happen to the player.
public readonly record struct CalloutSignal(CalloutId Id, double? SecondsLeft, string? CustomText = null);

public readonly record struct Callout(CalloutId Id, string Text, CalloutKind Kind, double? SecondsLeft, int Priority);

public static class CalloutLogic
{
    // Short, shouty wording in the Cactbot style (Cactbot is Apache-2.0; these are our own phrasings of common calls).
    public static string Text(CalloutId id) => id switch
    {
        CalloutId.GetOut => "GET OUT",
        CalloutId.GetIn => "GET IN",
        CalloutId.Stack => "STACK",
        CalloutId.StackOnYou => "STACK ON YOU",
        CalloutId.Spread => "SPREAD",
        CalloutId.LookAway => "LOOK AWAY",
        CalloutId.LookAt => "LOOK AT IT",
        CalloutId.Knockback => "KNOCKBACK",
        CalloutId.Tower => "TAKE TOWER",
        CalloutId.Tankbuster => "TANKBUSTER",
        CalloutId.Raidwide => "RAIDWIDE",
        CalloutId.Behind => "GO BEHIND",
        CalloutId.Front => "GO FRONT",
        CalloutId.Sides => "GO TO SIDES",
        CalloutId.Move => "MOVE",
        CalloutId.StopEverything => "STOP EVERYTHING",
        CalloutId.DontMove => "DON'T MOVE",
        CalloutId.Hit => "HIT!",
        CalloutId.BaitAway => "AWAY FROM PARTY",
        CalloutId.Esuna => "ESUNA",
        CalloutId.GrabTether => "GRAB TETHER",
        CalloutId.StretchTether => "STRETCH TETHER",
        CalloutId.PassTether => "PASS TETHER",
        CalloutId.BreakTether => "BREAK TETHER",
        CalloutId.Interrupt => "INTERRUPT",
        CalloutId.Provoke => "PROVOKE",
        CalloutId.PassAggro => "PASS AGGRO",
        CalloutId.HealToFull => "HEAL TO FULL",
        CalloutId.CleanseYourself => "CLEANSE YOURSELF",
        CalloutId.KillAdds => "KILL ADDS",
        CalloutId.KillNow => "KILL ADDS NOW",
        CalloutId.Hide => "HIDE",
        CalloutId.Kite => "KITE",
        _ => "",
    };

    public static CalloutKind Kind(CalloutId id) => id switch
    {
        CalloutId.Stack or CalloutId.StackOnYou or CalloutId.GetIn or CalloutId.Tower => CalloutKind.Stack,
        CalloutId.Spread or CalloutId.BaitAway => CalloutKind.Spread,
        CalloutId.LookAway or CalloutId.LookAt or CalloutId.StopEverything or CalloutId.DontMove or CalloutId.Esuna or CalloutId.GrabTether or CalloutId.StretchTether or CalloutId.PassTether or CalloutId.BreakTether or CalloutId.Interrupt or CalloutId.Provoke or CalloutId.PassAggro or CalloutId.HealToFull or CalloutId.CleanseYourself or CalloutId.KillAdds or CalloutId.KillNow or CalloutId.Knockback or CalloutId.Tankbuster or CalloutId.Raidwide => CalloutKind.Special,
        _ => CalloutKind.Move,
    };

    // Higher wins. Standing in something that's about to go off beats everything else.
    public static int BasePriority(CalloutId id) => id switch
    {
        CalloutId.Hit => 100,
        CalloutId.GetOut => 90,
        CalloutId.StopEverything or CalloutId.DontMove or CalloutId.Move => 85, // getting these wrong usually kills you
        CalloutId.LookAway or CalloutId.LookAt => 80,
        CalloutId.Hide => 78, // line of sight mechanics usually kill
        CalloutId.KillNow => 76, // the party wipes if these live
        CalloutId.Knockback => 75,
        CalloutId.Behind or CalloutId.Front or CalloutId.Sides or CalloutId.GetIn => 70,
        CalloutId.Kite => 70,
        CalloutId.GrabTether or CalloutId.StretchTether or CalloutId.PassTether or CalloutId.BreakTether => 68,
        CalloutId.Provoke or CalloutId.PassAggro => 66,
        CalloutId.Spread or CalloutId.StackOnYou or CalloutId.BaitAway => 65,
        CalloutId.HealToFull or CalloutId.CleanseYourself => 62,
        CalloutId.Stack or CalloutId.Tower => 60,
        CalloutId.Interrupt => 56,
        CalloutId.Esuna => 55,
        CalloutId.Custom => 50,
        CalloutId.KillAdds => 45,
        CalloutId.Tankbuster => 40,
        CalloutId.Raidwide => 30,
        _ => 0,
    };

    // Map a module's risk hint text ("GTFO from aoe!", "Stack with party!") onto our vocabulary.
    // Order matters: the first matching rule wins.
    private static readonly (string[] Words, CalloutId Id)[] _rules =
    [
        // "GTFO from spreads/stacks/baited aoe!" means get out of someone else's, so it must win over the words after it
        (["gtfo"], CalloutId.GetOut),
        (["stop everything", "stop moving", "stop casting", "stop all", "pyretic", "heatstroke", "boiling"], CalloutId.StopEverything),
        (["don't move", "dont move", "do not move", "stand still", "stay still"], CalloutId.DontMove),
        (["keep moving", "move!", "freezing", "cold sweats"], CalloutId.Move),
        (["grab the tether", "grab tether", "take the tether", "take tether", "go far to bait tether"], CalloutId.GrabTether),
        (["stretch", "further apart"], CalloutId.StretchTether),
        (["pass tether", "pass the tether", "give tether", "give the tether"], CalloutId.PassTether),
        (["break tether", "break the tether", "break the chain", "break chain", "aim to break"], CalloutId.BreakTether),
        (["bait away"], CalloutId.BaitAway), // "Bait away or interrupt!": the bait is the part everyone must do
        (["interrupt"], CalloutId.Interrupt),
        (["provoke", "taunt"], CalloutId.Provoke),
        (["pass aggro", "shirk"], CalloutId.PassAggro),
        (["heal to full", "healed to full", "heal yourself to full", "(doom)"], CalloutId.HealToFull),
        (["cleanse yourself", "get cleansed", "use esuna on yourself"], CalloutId.CleanseYourself),
        (["use esuna on", "cleanse "], CalloutId.Esuna),
        (["hide behind", "hide "], CalloutId.Hide),
        (["kite"], CalloutId.Kite),
        (["target ", "swap target", "focus on", "kill "], CalloutId.KillAdds),
        (["bait away", "away from raid", "away from party"], CalloutId.BaitAway),
        (["look away", "gaze", "face away", "turn away", "don't look", "dont look"], CalloutId.LookAway),
        (["look at", "face the", "face boss"], CalloutId.LookAt),
        (["knockback", "knock back", "knocked"], CalloutId.Knockback),
        (["tower", "soak"], CalloutId.Tower),
        (["spread"], CalloutId.Spread),
        (["stack", "share damage", "share the"], CalloutId.Stack),
        (["go behind", "get behind", "behind boss", "move behind"], CalloutId.Behind),
        (["go front", "get in front", "in front of boss"], CalloutId.Front),
        (["go to sides", "go sides", "to the side", "flank"], CalloutId.Sides),
        (["get in", "go in", "go closer", "move closer", "get closer", "under boss", "go under"], CalloutId.GetIn),
        (["gtfo", "get out", "go out", "leave", "aoe", "avoid", "dodge", "move away", "away from", "out of"], CalloutId.GetOut),
        (["tankbuster", "tank buster"], CalloutId.Tankbuster),
        (["raidwide"], CalloutId.Raidwide),
    ];

    public static CalloutSignal? FromHint(string hint, bool isRisk)
    {
        if (string.IsNullOrWhiteSpace(hint) || !isRisk)
        {
            return null; // non-risk hints are "you're doing it right" confirmations: nothing to shout
        }
        var lower = hint.ToLowerInvariant();
        foreach (var (words, id) in _rules)
        {
            foreach (var w in words)
            {
                if (lower.Contains(w, StringComparison.Ordinal))
                {
                    return new(id, null, id is CalloutId.KillAdds or CalloutId.Esuna ? Shorten(hint) : null);
                }
            }
        }
        return new(CalloutId.Custom, null, Shorten(hint));
    }

    // Uppercase, drop trailing punctuation, cap the length so it fits on screen.
    public static string Shorten(string hint, int maxChars = 24)
    {
        var s = hint.Trim().TrimEnd('!', '.', ' ').ToUpperInvariant();
        return s.Length <= maxChars ? s : s[..(maxChars - 1)].TrimEnd() + "…";
    }

    public static Callout ToCallout(in CalloutSignal s)
    {
        var text = s.CustomText ?? (s.Id == CalloutId.Custom ? "" : Text(s.Id));
        var prio = BasePriority(s.Id);
        // something resolving in under 2s jumps ahead of other things of the same tier
        if (s.SecondsLeft is { } t && t < 2)
        {
            prio += 5;
        }
        return new(s.Id, text, Kind(s.Id), s.SecondsLeft, prio);
    }

    // Choose what to show: highest priority, then soonest. Signals without timing count as "now-ish".
    public static Callout? Pick(IEnumerable<CalloutSignal> signals)
    {
        Callout? best = null;
        foreach (var s in signals)
        {
            if (s.Id == CalloutId.None || s.Id == CalloutId.Custom && string.IsNullOrEmpty(s.CustomText))
            {
                continue;
            }
            var c = ToCallout(s);
            if (best is not { } b || c.Priority > b.Priority || c.Priority == b.Priority && (c.SecondsLeft ?? 99) < (b.SecondsLeft ?? 99))
            {
                best = c;
            }
        }
        return best;
    }
}

// Keeps the shown callout steady: a new callout replaces the current one at once if it's more urgent,
// otherwise the current one stays for at least MinDisplay seconds so the text doesn't flicker.
public sealed class CalloutTracker
{
    public Callout? Current { get; private set; }
    public double ShownAt { get; private set; }

    // Fires once each time a different callout appears (used for voice).
    public event Action<Callout>? Started;

    public void Update(Callout? wanted, double now, double minDisplay)
    {
        if (wanted is { } w)
        {
            if (Current is not { } cur || cur.Id != w.Id || cur.Text != w.Text)
            {
                var canReplace = Current is not { } c2 || w.Priority > c2.Priority || now - ShownAt >= minDisplay;
                if (canReplace)
                {
                    Current = w;
                    ShownAt = now;
                    Started?.Invoke(w);
                }
            }
            else
            {
                Current = w; // same callout, refresh its countdown
            }
        }
        else if (Current != null && now - ShownAt >= minDisplay)
        {
            Current = null;
        }
    }

    public void Reset() => Current = null;
}
