namespace BossMod.Fork;

// FORK: callouts for fights BossMod has no module for, plus the calls a fight's module is known to miss.
// Watches boss casts, finished abilities and head markers in the current zone and looks them up in a table generated from
// Cactbot's trigger IDs (tools/gen-fallback-callouts.js). While a BossMod module runs only FillsGap entries are used.
public sealed class FallbackCallouts : IDisposable
{
    private const double LookAheadSeconds = 6;
    private const double HeadMarkerSeconds = 5; // head markers carry no timing; most resolve about this long after appearing
    private const double AbilitySeconds = 5; // likewise for calls made after an ability

    private static readonly ILookup<(ushort, uint, FallbackTrigger), FallbackCalloutEntry> _table =
        FallbackCalloutTable.Entries.ToLookup(e => (e.Zone, e.Id, e.Trigger));

    private readonly WorldState _ws;
    private readonly CalloutOverlay _overlay;
    private readonly Func<bool> _moduleRunning;
    private readonly CalloutConfig _config = Service.Config.Get<CalloutConfig>();
    private readonly EventSubscriptions _subscriptions;
    private (uint Id, DateTime At) _lastAbility; // an ability hitting several targets sends one event per target

    public static int TableSize => FallbackCalloutTable.Entries.Length;
    public static int GapFillCount => FallbackCalloutTable.Entries.Count(e => e.FillsGap);

    public FallbackCallouts(WorldState ws, CalloutOverlay overlay, Func<bool> moduleRunning)
    {
        _ws = ws;
        _overlay = overlay;
        _moduleRunning = moduleRunning;
        _subscriptions = new(
            ws.Actors.CastStarted.Subscribe(OnCastStarted),
            ws.Actors.CastEvent.Subscribe(OnAbility),
            ws.Actors.IconAppeared.Subscribe(OnIcon)
        );
    }

    public void Dispose() => _subscriptions.Dispose();

    // which entries may fire right now
    private bool Allowed(FallbackCalloutEntry e) => _config.Enabled && _config.FallbackCallouts switch
    {
        CalloutConfig.FallbackMode.Always => true,
        CalloutConfig.FallbackMode.WhenNoModule => e.FillsGap || !_moduleRunning(),
        _ => false,
    };

    private void OnCastStarted(Actor caster)
    {
        if (caster.CastInfo is not { } cast || caster.IsAlly || caster.Type == ActorType.Player)
        {
            return;
        }
        foreach (var e in _table[(_ws.CurrentZone, cast.Action.ID, FallbackTrigger.Cast)])
        {
            var pc = _ws.Party.Player();
            if (pc == null || !Allowed(e) || !Applies(e, pc, cast.TargetID))
            {
                continue;
            }
            var left = Math.Max(0.5, cast.TotalTime - cast.ElapsedTime + ActorCastInfo.NPCFinishDelay);
            Show(e.Callout, left, cast.TargetID == pc.InstanceID);
            break;
        }
    }

    private void OnAbility(Actor caster, ActorCastEvent ev)
    {
        if (caster.IsAlly || caster.Type == ActorType.Player || ev.Action.Type != ActionType.Spell)
        {
            return;
        }
        var id = ev.Action.ID;
        if (_lastAbility.Id == id && (_ws.CurrentTime - _lastAbility.At).TotalSeconds < 2)
        {
            return;
        }
        foreach (var e in _table[(_ws.CurrentZone, id, FallbackTrigger.Ability)])
        {
            var pc = _ws.Party.Player();
            if (pc == null || !Allowed(e) || !Applies(e, pc, ev.MainTargetID))
            {
                continue;
            }
            _lastAbility = (id, _ws.CurrentTime);
            _overlay.Inject(new(Adjust(e.Callout, ev.MainTargetID == pc.InstanceID), null), _ws.CurrentTime, AbilitySeconds, e.Delay);
            break;
        }
    }

    private void OnIcon(Actor actor, uint iconID, ulong targetID)
    {
        var target = targetID != default ? targetID : actor.InstanceID;
        foreach (var e in _table[(_ws.CurrentZone, iconID, FallbackTrigger.HeadMarker)])
        {
            var pc = _ws.Party.Player();
            if (pc == null || !Allowed(e) || !Applies(e, pc, target))
            {
                continue;
            }
            Show(e.Callout, HeadMarkerSeconds, target == pc.InstanceID);
            break;
        }
    }

    private bool Applies(FallbackCalloutEntry e, Actor pc, ulong target)
    {
        var onMe = target == pc.InstanceID;
        var targetsSomeone = target != default && _ws.Actors.Find(target)?.Type == ActorType.Player;
        return e.Callout switch
        {
            // a tankbuster on a named player: call it if it's me, or for anyone if the healer setting is on
            CalloutId.Tankbuster => onMe || !targetsSomeone || _config.TankbustersOnOthers || pc.Role == Role.Tank,
            // a spread marker on another player says nothing about me
            CalloutId.Spread => onMe || !targetsSomeone && !e.OnlyMe,
            // a stack marker on anyone means "go stack"
            CalloutId.Stack => true,
            // only tanks and ranged physical jobs carry an interrupt
            CalloutId.Interrupt => CalloutOverlay.CanInterrupt(pc),
            _ => onMe || !e.OnlyMe,
        };
    }

    private static CalloutId Adjust(CalloutId id, bool onMe) => id == CalloutId.Stack && onMe ? CalloutId.StackOnYou : id;

    private void Show(CalloutId id, double secondsLeft, bool onMe)
    {
        // appear only in the last few seconds, like module callouts
        var delay = Math.Max(0, secondsLeft - LookAheadSeconds);
        _overlay.Inject(new(Adjust(id, onMe), null), _ws.CurrentTime, secondsLeft - delay, delay);
    }
}
