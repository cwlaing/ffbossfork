using BossMod.Fork.Logic;

namespace BossMod.Fork;

// Draws an AoE with a colour based on time left. Called from Components/GenericAOEs.cs (one FORK line).
public static class AoeTimeColors
{
    private static readonly AoeTimingConfig _config = Service.Config.Get<AoeTimingConfig>();

    public static AoeColorSettings Settings => new(_config.SmoothFade, _config.FlashBeforeImpact, _config.FlashWindow,
        _config.FarThreshold, _config.SoonThreshold, _config.ImminentThreshold,
        _config.ColorFar.ABGR, _config.ColorWarning.ABGR, _config.ColorSoon.ABGR, _config.ColorImminent.ABGR, _config.ColorFlash.ABGR, _config.ColorUnknown.ABGR);

    public static double? SecondsLeft(DateTime activation, DateTime now) => activation == default ? null : (activation - now).TotalSeconds;

    // plain "aoe" and "danger/next" colours get the timer colours; special colours (safe zones, highlights) are kept
    public static bool IsReplaceable(uint moduleColor) => moduleColor == default || _config.RecolourModuleHighlights && (moduleColor == Colors.AOE || moduleColor == Colors.Danger);

    public static void Draw(MiniArena arena, AOEShape shape, WPos origin, Angle rotation, DateTime activation, uint moduleColor, DateTime now)
    {
        if (!_config.Enabled || !IsReplaceable(moduleColor))
        {
            shape.Draw(arena, origin, rotation, moduleColor);
            return;
        }

        var style = AoeColorLogic.Evaluate(SecondsLeft(activation, now), Settings, now.Ticks / (double)TimeSpan.TicksPerSecond);
        if (style.OutlineOnly)
        {
            shape.Outline(arena, origin, rotation, style.Color, 2f);
        }
        else
        {
            shape.Draw(arena, origin, rotation, style.Color);
        }
    }
}
