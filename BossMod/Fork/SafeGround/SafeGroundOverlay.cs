using BossMod.Fork.Logic;

namespace BossMod.Fork;

// "Show me where to go": green ground, bright green ground and an arrow, drawn on the radar (and on the floor in the
// game world when "project radar into 3D world" is on). Fed by AIHints.ForbiddenZones, which every boss module fills
// with its timed "don't stand here" shapes. Called from BossModule.DrawArena (two FORK lines).
public static class SafeGroundOverlay
{
    private static readonly SafeGroundConfig _config = Service.Config.Get<SafeGroundConfig>();
    private static SafeGridResult? _cached;
    private static uint _cachedFrame = uint.MaxValue;
    private static BossModule? _cachedModule;

    // set by ForkServices: the hints computed for the local player this frame, and which module they belong to
    internal static AIHints? LiveHints;
    internal static Func<BossModule?>? LiveModule;

    private static bool AnyEnabled => _config.ShowSafeGround || _config.ShowBestGround || _config.ShowArrow;

    public static SafeGridResult? Current(BossModule module, Actor pc)
    {
        if (!AnyEnabled || LiveHints == null || LiveModule?.Invoke() != module || pc.IsDead)
        {
            return null; // e.g. replay viewer or a module that isn't the live one: our hints don't describe it
        }

        var frame = module.WorldState.Frame.Index;
        if (_cachedFrame == frame && ReferenceEquals(_cachedModule, module))
        {
            return _cached;
        }

        _cachedFrame = frame;
        _cachedModule = module;
        _cached = Compute(module, pc, LiveHints);
        return _cached;
    }

    private static SafeGridResult? Compute(BossModule module, Actor pc, AIHints hints)
    {
        var now = module.WorldState.CurrentTime;
        var zones = new List<DangerZone>(hints.ForbiddenZones.Count);
        foreach (var (shape, activation, _) in hints.ForbiddenZones)
        {
            var sd = shape;
            zones.Add(new(p => sd.Contains(new WPos(p.X, p.Y)), activation == default || activation == DateTime.MinValue ? null : (activation - now).TotalSeconds));
        }
        if (zones.Count == 0)
        {
            return null; // nothing dangerous: no green carpet, no arrow
        }

        Func<Vector2, float>? goal = null;
        if (hints.GoalZonesEnabled && hints.GoalZones.Count > 0)
        {
            var goals = hints.GoalZones.ToArray();
            goal = p =>
            {
                var w = new WPos(p.X, p.Y);
                var sum = 0f;
                foreach (var g in goals)
                {
                    sum += g(w);
                }
                return sum;
            };
        }

        var arena = module.Arena;
        var settings = new SafeGridSettings(_config.GridStep, _config.SearchRadius, _config.WaveGap, _config.Horizon);
        return SafeGridLogic.Compute(pc.Position.ToVec2(), zones, p => arena.InBounds(new WPos(p.X, p.Y)), settings, goal);
    }

    // under the AoEs, so AoE colours stay on top
    public static void DrawBackground(BossModule module, Actor pc)
    {
        if (!_config.ShowSafeGround && !_config.ShowBestGround)
        {
            return;
        }
        var r = Current(module, pc);
        if (r == null)
        {
            return;
        }

        var half = r.Step * 0.5f;
        if (_config.ShowSafeGround)
        {
            DrawRuns(module.Arena, r, CellSafety.Safe, _config.ColorSafe.ABGR, half);
            if (!_config.ShowBestGround)
            {
                DrawRuns(module.Arena, r, CellSafety.Best, _config.ColorSafe.ABGR, half);
            }
        }
        if (_config.ShowBestGround)
        {
            DrawRuns(module.Arena, r, CellSafety.Best, _config.ColorBest.ABGR, half);
        }
    }

    private static void DrawRuns(MiniArena arena, SafeGridResult r, CellSafety kind, uint color, float half)
    {
        foreach (var (iz, ix0, ix1) in SafeGridLogic.Runs(r, kind))
        {
            var a = r.CellCenter(ix0, iz);
            var b = r.CellCenter(ix1, iz);
            arena.ZoneRect(new WPos(a.X - half, a.Y), new WPos(b.X + half, b.Y), half, color);
        }
    }

    // on top of everything: arrow from the player to the best spot
    public static void DrawForeground(BossModule module, Actor pc)
    {
        if (!_config.ShowArrow)
        {
            return;
        }
        var r = Current(module, pc);
        if (r?.BestTarget is not { } target)
        {
            return;
        }
        if (_config.ArrowOnlyWhenUnsafe && r.PlayerCell != CellSafety.Unsafe)
        {
            return;
        }

        var from = pc.Position;
        var to = new WPos(target.X, target.Y);
        var delta = to - from;
        if (delta.LengthSq() < r.Step * r.Step)
        {
            return; // already standing there
        }

        var color = _config.ColorArrow.ABGR;
        var arena = module.Arena;
        arena.AddLine(from, to, color, _config.ArrowThickness);
        var dir = delta.Normalized();
        var head = MathF.Min(2f, delta.Length() * 0.5f);
        arena.AddLine(to, to - dir.Rotate(25f.Degrees()) * head, color, _config.ArrowThickness);
        arena.AddLine(to, to - dir.Rotate(-25f.Degrees()) * head, color, _config.ArrowThickness);
        arena.AddCircleUnfilled(to, 0.6f, color, _config.ArrowThickness * 0.6f);
    }

    // big filled arrow on the floor in the game world, independent of the radar (easy to see on a TV)
    public static void DrawWorldArrow(BossModule? module, Actor? pc)
    {
        if (!_config.ShowArrow || !_config.WorldArrow || module == null || pc == null || Camera.Instance == null)
        {
            return;
        }
        var r = Current(module, pc);
        if (r?.BestTarget is not { } target || _config.ArrowOnlyWhenUnsafe && r.PlayerCell != CellSafety.Unsafe)
        {
            return;
        }
        var start = pc.PosRot.XYZ();
        var end = new Vector3(target.X, start.Y, target.Y);
        if ((end - start).LengthSquared() < r.Step * r.Step)
        {
            return;
        }
        Camera.Instance.DrawWorldArrow(start, end, _config.ColorArrow.ABGR, shaftWidth: 0.5f, headLength: 1.4f, headWidth: 1.6f);
    }
}
