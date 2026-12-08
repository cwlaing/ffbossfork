namespace BossMod.Fork;

// FORK: fake mechanics for practice drills, built on the same BossMod component types real fights use, so the
// radar drawing and the callouts go through the real code paths. Nothing here touches the game.
public readonly record struct PracticeTimed(DateTime Show, DateTime At)
{
    public bool Visible(DateTime now) => now >= Show && now < At;
}

public sealed class PracticeStackSpread(BossModule module) : Components.GenericStackSpread(module, raidwideOnResolve: false)
{
    public readonly List<PracticeTimed> SpreadsOnMe = [];
    public readonly List<PracticeTimed> StacksOnMe = [];

    public override void Update()
    {
        Spreads.Clear();
        Stacks.Clear();
        if (Raid.Player() is not { } pc)
        {
            return;
        }
        var now = WorldState.CurrentTime;
        foreach (var t in SpreadsOnMe)
        {
            if (t.Visible(now))
            {
                Spreads.Add(new(pc, 6f, t.At));
            }
        }
        foreach (var t in StacksOnMe)
        {
            if (t.Visible(now))
            {
                Stacks.Add(new(pc, 6f, 1, 8, t.At));
            }
        }
    }
}

public sealed class PracticeBaits(BossModule module) : Components.GenericBaitAway(module)
{
    public readonly List<PracticeTimed> OnMe = [];

    public override void Update()
    {
        CurrentBaits.Clear();
        if (Raid.Player() is not { } pc)
        {
            return;
        }
        foreach (var t in OnMe)
        {
            if (t.Visible(WorldState.CurrentTime))
            {
                CurrentBaits.Add(new(Module.PrimaryActor, pc, new AOEShapeCircle(6f), t.At));
            }
        }
    }
}

public sealed class PracticeGaze(BossModule module) : Components.GenericGaze(module)
{
    public readonly List<PracticeTimed> Eyes = [];
    private readonly List<Eye> _active = [];

    public override ReadOnlySpan<Eye> ActiveEyes(int slot, Actor actor)
    {
        _active.Clear();
        foreach (var t in Eyes)
        {
            if (t.Visible(WorldState.CurrentTime))
            {
                _active.Add(new(Module.PrimaryActor.Position, t.At));
            }
        }
        return CollectionsMarshal.AsSpan(_active);
    }
}

public sealed class PracticeKnockback(BossModule module) : Components.GenericKnockback(module)
{
    public readonly List<PracticeTimed> Pushes = [];
    private readonly List<Knockback> _active = [];

    public override ReadOnlySpan<Knockback> ActiveKnockbacks(int slot, Actor actor)
    {
        _active.Clear();
        foreach (var t in Pushes)
        {
            if (t.Visible(WorldState.CurrentTime))
            {
                _active.Add(new(Module.PrimaryActor.Position, 10f, t.At));
            }
        }
        return CollectionsMarshal.AsSpan(_active);
    }
}

public sealed class PracticeTowers(BossModule module) : Components.GenericTowers(module)
{
    public readonly List<(PracticeTimed Time, WPos Position)> Script = [];

    public override void Update()
    {
        Towers.Clear();
        foreach (var (t, pos) in Script)
        {
            if (t.Visible(WorldState.CurrentTime))
            {
                Towers.Add(new(pos, 3f, 1, 1, default, t.At));
            }
        }
    }
}

// raidwides and tankbusters, the way modules announce them to the AI hints
public sealed class PracticeDamage(BossModule module) : BossComponent(module)
{
    public readonly List<PracticeTimed> Raidwides = [];
    public readonly List<PracticeTimed> TankbustersOnMe = [];

    public override void AddAIHints(int slot, Actor actor, PartyRolesConfig.Assignment assignment, AIHints hints)
    {
        var now = WorldState.CurrentTime;
        foreach (var t in Raidwides)
        {
            if (t.Visible(now))
            {
                hints.AddPredictedDamage(new BitMask(0xFF), t.At); // pretend there's a full party
            }
        }
        foreach (var t in TankbustersOnMe)
        {
            if (t.Visible(now))
            {
                hints.AddPredictedDamage(new BitMask().WithBit(slot), t.At, AIHints.PredictedDamageType.Tankbuster);
            }
        }
    }
}

// stop everything / don't move / move debuffs on you; the callout warns early and counts down to `At`, then holds briefly
public sealed class PracticeStayMove(BossModule module) : Components.StayMove(module)
{
    public readonly List<(Requirement Need, PracticeTimed Time)> OnMe = [];

    public override void Update()
    {
        var slot = Raid.Player() is { } pc ? Raid.FindSlot(pc.InstanceID) : -1;
        if (slot < 0)
        {
            return;
        }
        var now = WorldState.CurrentTime;
        PlayerStates[slot] = default;
        foreach (var (need, t) in OnMe)
        {
            var finish = t.At.AddSeconds(0.8);
            if (now >= t.Show && now < finish)
            {
                PlayerStates[slot] = new(need, t.At, 0, finish);
            }
        }
    }
}
