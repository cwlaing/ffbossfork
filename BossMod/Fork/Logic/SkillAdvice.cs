namespace BossMod.Fork;

// FORK: job-specific "use this skill now" suggestions, shown on a second line under the big callout with the skill's icon.
// Pure logic: the overlay feeds in what's coming, your level and which skills are ready.

public enum IncomingKind { Raidwide, Tankbuster }

// TargetName: who a tankbuster is on (null = unknown or everyone). Hits: how many hits in a row (1 = single).
// Big / Bleed / NextBigIn come from the fight data (RaidwideProfile): NextBigIn = seconds until the next big or multi-hit raidwide, 0 = none known.
public readonly record struct IncomingHit(IncomingKind Kind, double SecondsLeft, string? TargetName = null, bool TargetIsMe = false, int Hits = 1, bool Big = false, bool Bleed = false, float NextBigIn = 0, bool HpTo1 = false);

public readonly record struct PartyHp(string Name, float HpFraction, bool IsMe);

public readonly record struct SkillSuggestion(uint ActionId, string Text, double? SecondsLeft);

// Cooldown: seconds; Strong: worth saving for a big or multi-hit raidwide
public readonly record struct Skill(uint ActionId, string Name, int MinLevel, float Cooldown = 0, bool Strong = false);

public static class SkillAdvice
{
    public const double LeadSeconds = 6; // start suggesting this long before the hit
    public const double MultiHitWindow = 12; // raidwides this close together count as one multi-hit

    public static class Whm
    {
        public static readonly Skill Benediction = new(140, "BENEDICTION", 50);
        public static readonly Skill Asylum = new(3569, "ASYLUM", 52, 90);
        public static readonly Skill Tetragrammaton = new(3570, "TETRAGRAMMATON", 60);
        public static readonly Skill DivineBenison = new(7432, "DIVINE BENISON", 66);
        public static readonly Skill PlenaryIndulgence = new(7433, "PLENARY INDULGENCE", 70, 60);
        public static readonly Skill Temperance = new(16536, "TEMPERANCE", 80, 120, Strong: true);
        public static readonly Skill Aquaveil = new(25861, "AQUAVEIL", 86);
        public static readonly Skill LiturgyOfTheBell = new(25862, "LITURGY OF THE BELL", 90, 180, Strong: true);

        public static readonly Skill[] All = [Benediction, Asylum, Tetragrammaton, DivineBenison, PlenaryIndulgence, Temperance, Aquaveil, LiturgyOfTheBell];

        // Order matters: the first ready skill wins.
        // Several hits: Liturgy heals on every hit you take, so it's made for these; Asylum keeps healing between hits.
        private static readonly Skill[] MultiHit = [LiturgyOfTheBell, Temperance, Asylum, PlenaryIndulgence];
        // One hit: Temperance (less damage taken, more healing), then Plenary Indulgence (bonus on your next heals).
        private static readonly Skill[] SingleHit = [Temperance, PlenaryIndulgence, LiturgyOfTheBell];
        // Raidwide that leaves a bleed: healing over time first (bleed ticks don't set off Liturgy).
        private static readonly Skill[] Bleed = [Asylum, Temperance, PlenaryIndulgence];
        // Big hit that also leaves a bleed: soften the hit first, then heal through the DoT.
        private static readonly Skill[] BigBleed = [Temperance, Asylum, PlenaryIndulgence];
        // Everyone drops to 1 HP whatever their mitigation: get the big heals ready instead (Plenary, then Temperance's healing bonus).
        private static readonly Skill[] HealAfter = [PlenaryIndulgence, Temperance, Asylum];
        // Tankbuster on another player: shields and mitigation on them.
        private static readonly Skill[] Buster = [Aquaveil, DivineBenison];

        public const float BenedictionBelow = 0.25f, TetragrammatonBelow = 0.45f;

        // ready(actionId) => true if the skill can be used now
        public static SkillSuggestion? Advise(IReadOnlyList<IncomingHit> hits, IReadOnlyList<PartyHp> party, int level, Func<uint, bool> ready, bool emergencyHeals = true)
        {
            bool Usable(Skill s) => level >= s.MinLevel && ready(s.ActionId);

            // someone is about to die: that beats planning for the next mechanic
            if (emergencyHeals)
            {
                PartyHp? lowest = null;
                foreach (var p in party)
                {
                    if (p.HpFraction > 0 && (lowest == null || p.HpFraction < lowest.Value.HpFraction))
                    {
                        lowest = p;
                    }
                }
                if (lowest is { } low)
                {
                    if (low.HpFraction < BenedictionBelow && Usable(Benediction))
                    {
                        return new(Benediction.ActionId, On(Benediction, low.Name, low.IsMe), null);
                    }
                    if (low.HpFraction < TetragrammatonBelow && Usable(Tetragrammaton))
                    {
                        return new(Tetragrammaton.ActionId, On(Tetragrammaton, low.Name, low.IsMe), null);
                    }
                }
            }

            // the next raidwide within the lead time, and whether more follow soon after
            IncomingHit? raidwide = null;
            var raidwideHits = 0;
            foreach (var h in hits)
            {
                if (h.Kind == IncomingKind.Raidwide && h.SecondsLeft is >= -0.5 and <= LeadSeconds && (raidwide == null || h.SecondsLeft < raidwide.Value.SecondsLeft))
                {
                    raidwide = h;
                }
            }
            if (raidwide is { } rw)
            {
                bool big = false, bleed = false;
                foreach (var h in hits)
                {
                    if (h.Kind == IncomingKind.Raidwide && h.SecondsLeft >= rw.SecondsLeft - 0.5 && h.SecondsLeft <= rw.SecondsLeft + MultiHitWindow)
                    {
                        raidwideHits += Math.Max(1, h.Hits);
                        big |= h.Big;
                        bleed |= h.Bleed;
                    }
                }
                var heavy = big || raidwideHits > 1;
                // a plain raidwide with a big or multi-hit one coming before a strong cooldown would be back: save it
                bool Saved(Skill s) => s.Strong && !heavy && !rw.HpTo1 && rw.NextBigIn > 0 && rw.NextBigIn < s.Cooldown;
                var order = rw.HpTo1 ? HealAfter : raidwideHits > 1 ? MultiHit : bleed ? (big ? BigBleed : Bleed) : SingleHit;
                foreach (var s in order)
                {
                    if (Usable(s) && !Saved(s))
                    {
                        return new(s.ActionId, s.Name, rw.SecondsLeft);
                    }
                }
            }

            // the next tankbuster on someone else whose name we know (your own mitigation is the tank's job)
            IncomingHit? buster = null;
            foreach (var h in hits)
            {
                if (h.Kind == IncomingKind.Tankbuster && h.TargetName != null && !h.TargetIsMe && h.SecondsLeft is >= -0.5 and <= LeadSeconds && (buster == null || h.SecondsLeft < buster.Value.SecondsLeft))
                {
                    buster = h;
                }
            }
            if (buster is { } tb)
            {
                foreach (var s in Buster)
                {
                    if (Usable(s))
                    {
                        return new(s.ActionId, On(s, tb.TargetName!, false), tb.SecondsLeft);
                    }
                }
            }
            return null;
        }

        private static string On(Skill s, string name, bool isMe) => $"{s.Name} ON {(isMe ? "ME" : FirstName(name))}";
    }

    // Boss casts that start a raidwide hitting several times in a row (BossMod usually only predicts the first hit).
    // Checked by hand; keyed by the cast's action ID.
    public static readonly IReadOnlyDictionary<uint, int> MultiHitCasts = new Dictionary<uint, int>
    {
        [0x8F24] = 5, // The Interphos, Queen Eternal: Royal Banishment
    };

    public static string FirstName(string name) => name.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.ToUpperInvariant() ?? "";
}
