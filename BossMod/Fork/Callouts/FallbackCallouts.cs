namespace BossMod.Fork;

public readonly record struct FallbackCalloutEntry(ushort Zone, uint Id, bool HeadMarker, CalloutId Callout, bool OnlyMe);

// FORK: callouts for fights BossMod has no module for (or before its module starts).
// Watches boss casts and head markers in the current zone and looks them up in a table generated from Cactbot's
// trigger IDs (tools/gen-fallback-callouts.js). Only used while no BossMod module is running, so a real module always wins.
public sealed class FallbackCallouts : IDisposable
{
    private const double LookAheadSeconds = 6;
    private const double HeadMarkerSeconds = 5; // head markers carry no timing; most resolve about this long after appearing

    private static readonly ILookup<(ushort, uint, bool), FallbackCalloutEntry> _table =
        FallbackCalloutTable.Entries.ToLookup(e => (e.Zone, e.Id, e.HeadMarker));

    private readonly WorldState _ws;
    private readonly CalloutOverlay _overlay;
    private readonly Func<bool> _moduleRunning;
    private readonly CalloutConfig _config = Service.Config.Get<CalloutConfig>();
    private readonly EventSubscriptions _subscriptions;

    public static int TableSize => FallbackCalloutTable.Entries.Length;

    public FallbackCallouts(WorldState ws, CalloutOverlay overlay, Func<bool> moduleRunning)
    {
        _ws = ws;
        _overlay = overlay;
        _moduleRunning = moduleRunning;
        _subscriptions = new(
            ws.Actors.CastStarted.Subscribe(OnCastStarted),
            ws.Actors.IconAppeared.Subscribe(OnIcon)
        );
    }

    public void Dispose() => _subscriptions.Dispose();

    private bool Active => _config.Enabled && _config.FallbackCallouts switch
    {
        CalloutConfig.FallbackMode.Always => true,
        CalloutConfig.FallbackMode.WhenNoModule => !_moduleRunning(),
        _ => false,
    };

    private void OnCastStarted(Actor caster)
    {
        if (!Active || caster.CastInfo is not { } cast || caster.IsAlly || caster.Type == ActorType.Player)
        {
            return;
        }
        foreach (var e in _table[(_ws.CurrentZone, cast.Action.ID, false)])
        {
            var pc = _ws.Party.Player();
            if (pc == null || !Applies(e, pc, cast.TargetID))
            {
                continue;
            }
            var left = Math.Max(0.5, cast.TotalTime - cast.ElapsedTime + ActorCastInfo.NPCFinishDelay);
            Show(e.Callout, left, cast.TargetID == pc.InstanceID);
            break;
        }
    }

    private void OnIcon(Actor actor, uint iconID, ulong targetID)
    {
        if (!Active)
        {
            return;
        }
        var target = targetID != default ? targetID : actor.InstanceID;
        foreach (var e in _table[(_ws.CurrentZone, iconID, true)])
        {
            var pc = _ws.Party.Player();
            if (pc == null || !Applies(e, pc, target))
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
            _ => onMe || !e.OnlyMe,
        };
    }

    private void Show(CalloutId id, double secondsLeft, bool onMe)
    {
        if (id == CalloutId.Stack && onMe)
        {
            id = CalloutId.StackOnYou;
        }
        // appear only in the last few seconds, like module callouts
        var delay = Math.Max(0, secondsLeft - LookAheadSeconds);
        _overlay.Inject(new(id, null), _ws.CurrentTime, secondsLeft - delay, delay);
    }
}
