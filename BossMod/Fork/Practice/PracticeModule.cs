namespace BossMod.Fork;

// FORK: "/bmc practice N". A real BossModule (so it goes through the radar, the time colours, green ground, the arrow
// and the callouts exactly like a fight) centred where the player stands, with fake AoE waves that nobody casts.
// Nothing here touches the game: the waves exist only inside the plugin.
public sealed class PracticeModule : BossModule
{
    public const float ArenaRadius = 20f;

    public readonly int Scenario;
    public readonly PracticeAOEs Waves;
    public readonly PracticeStackSpread StackSpread;
    public readonly PracticeBaits Baits;
    public readonly PracticeGaze Gaze;
    public readonly PracticeKnockback Knockbacks;
    public readonly PracticeTowers Towers;
    public readonly PracticeDamage Damage;
    public readonly PracticeStayMove StayMove;
    public readonly List<(DateTime From, DateTime To, string Text)> Captions = []; // "what is being tested right now"
    public bool Finished { get; private set; }

    public PracticeModule(WorldState ws, int scenario, WPos center, CalloutOverlay callouts)
        : base(ws, FakeActor(ws), center, new ArenaBoundsCircle(ArenaRadius))
    {
        Scenario = scenario;
        // one never-ending state so the module counts as "in a fight" (AI hints, timers, priority over idle modules)
        StateMachine.Phases.Add(new(new StateMachine.State { ID = 1, Name = $"Practice {scenario}", Duration = 999f }, "Practice"));
        Waves = new(this, callouts);
        Components.Add(Waves);
        Components.Add(StackSpread = new(this));
        Components.Add(Baits = new(this));
        Components.Add(Gaze = new(this));
        Components.Add(Knockbacks = new(this));
        Components.Add(Towers = new(this));
        Components.Add(Damage = new(this));
        Components.Add(StayMove = new(this));
        PracticeScenarios.Build(scenario, this, Waves, callouts, ws.CurrentTime, new Random());
    }

    // same trick as the demo module: SpawnIndex -99 means "not a real actor", so the manager never unloads it for distance
    private static Actor FakeActor(WorldState ws) => new(default, default, -99, default, "Practice", default, default, default, default, ws.Party.Player()?.PosRot ?? default);

    protected override bool CheckPull() => !Finished;

    public string? CaptionAt(DateTime now)
    {
        foreach (var (from, to, text) in Captions)
        {
            if (now >= from && now < to)
            {
                return text;
            }
        }
        return null;
    }

    // puts the fake boss somewhere relative to the drill centre (used for direction drills: behind / sides / in / out)
    public void PlaceBoss(WDir offset, Angle facing)
    {
        var p = Center + offset;
        PrimaryActor.PosRot = new(p.X, PrimaryActor.PosRot.Y, p.Z, facing.Rad);
        PrimaryActor.PrevPosRot = PrimaryActor.PosRot;
    }

    public void Finish()
    {
        if (!Finished)
        {
            Finished = true;
            StateMachine.Reset();
            PrimaryActor.IsDestroyed = true; // the manager unloads a module whose actor is gone, even if this happens between its updates
        }
    }

    protected override void UpdateModule()
    {
        if (Waves.AllDone(WorldState.CurrentTime))
        {
            Finish();
        }
    }
}

// The scripted AoE list. Each AoE is shown from its ShowAt time until it goes off; when it goes off we check if the
// player was inside and flash HIT!.
public sealed class PracticeAOEs(BossModule module, CalloutOverlay callouts) : Components.GenericAOEs(module)
{
    public readonly record struct Scripted(AOEInstance Aoe, DateTime ShowAt);

    public readonly List<Scripted> Script = [];
    private readonly List<AOEInstance> _active = [];
    private int _resolved;
    public int Hits { get; private set; }
    public int Waves { get; private set; } // distinct activation times that already resolved
    private DateTime _lastResolvedActivation;

    public void Add(AOEShape shape, WPos origin, Angle rotation, DateTime showAt, DateTime activation)
        => Script.Add(new(new(shape, origin, rotation, activation, shapeDistance: shape.Distance(origin, rotation)), showAt));

    public DateTime EndAt; // set by the scenario; the module finishes after this

    public bool AllDone(DateTime now) => _resolved >= Script.Count && now > EndAt;

    public override ReadOnlySpan<AOEInstance> ActiveAOEs(int slot, Actor actor) => CollectionsMarshal.AsSpan(_active);

    public override void Update()
    {
        var now = WorldState.CurrentTime;
        var pc = Raid.Player();

        // resolve everything whose time has come, in order
        Script.Sort(static (a, b) => a.Aoe.Activation.CompareTo(b.Aoe.Activation));
        var hitThisFrame = false;
        while (_resolved < Script.Count && Script[_resolved].Aoe.Activation <= now)
        {
            var a = Script[_resolved].Aoe;
            if (a.Activation != _lastResolvedActivation)
            {
                _lastResolvedActivation = a.Activation;
                ++Waves;
            }
            if (pc != null && !pc.IsDead && a.Shape.Check(pc.Position, a.Origin, a.Rotation))
            {
                hitThisFrame = true;
            }
            ++_resolved;
        }
        if (hitThisFrame)
        {
            ++Hits;
            callouts.Inject(new(CalloutId.Hit, null), now, 1.2);
        }

        _active.Clear();
        for (var i = _resolved; i < Script.Count; ++i)
        {
            if (Script[i].ShowAt <= now)
            {
                _active.Add(Script[i].Aoe);
            }
        }
    }
}
