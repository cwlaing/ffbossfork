namespace BossMod.Fork;

// FORK: "stop everything" / "don't move" / "move" debuffs (pyretic, acceleration bomb, freezing...).
// Pure logic so it is unit tested; the overlay feeds it the module's Components.StayMove state.
public static class StayMoveLogic
{
    public enum Need { None, StopEverything, DontMove, Move }

    public static CalloutId IdFor(Need need) => need switch
    {
        Need.StopEverything => CalloutId.StopEverything,
        Need.DontMove => CalloutId.DontMove,
        Need.Move => CalloutId.Move,
        _ => CalloutId.None,
    };

    public static bool IsStayMove(CalloutId id) => id is CalloutId.StopEverything or CalloutId.DontMove or CalloutId.Move;

    // untilActive: seconds until the debuff goes off (negative = already going off).
    // untilFinish: seconds until it stops mattering, if the module knows; null otherwise.
    // Warns `warnSeconds` early with a countdown, then keeps calling it (no countdown) while it's active.
    public static CalloutSignal? Signal(Need need, double untilActive, double? untilFinish, double warnSeconds)
    {
        var id = IdFor(need);
        if (id == CalloutId.None)
        {
            return null;
        }
        if (untilActive > 0)
        {
            return untilActive <= Math.Max(warnSeconds, 0.1) ? new(id, untilActive) : null;
        }
        if (untilFinish is { } f)
        {
            return f > 0 ? new(id, null) : null;
        }
        return untilActive > -1.5 ? new(id, null) : null; // no known end: keep it up briefly after it goes off
    }

    // Countdown ticks for the last three seconds. `lastTick` is the whole second ticked last (start it at Ceiling of the
    // first countdown seen, so a callout that appears at 2.7s doesn't tick on top of its own voice line).
    // Returns the second to tick now (3, 2 or 1), or 0.
    public static int Tick(double? secondsLeft, ref int lastTick)
    {
        if (secondsLeft is not { } t || t <= 0)
        {
            return 0;
        }
        var k = (int)Math.Ceiling(t);
        if (k is >= 1 and <= 3 && k < lastTick)
        {
            lastTick = k;
            return k;
        }
        return 0;
    }
}
