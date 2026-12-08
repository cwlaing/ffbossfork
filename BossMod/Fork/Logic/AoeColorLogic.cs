namespace BossMod.Fork.Logic;

// Pure colour logic for "AoEs coloured by time left". No Dalamud or game types, so it's unit tested directly.
// Colours are ABGR (0xAABBGGRR) like everywhere else in BossMod.

public enum AoeStage { Unknown, Far, Warning, Soon, Imminent }

public readonly record struct AoeStyle(uint Color, bool OutlineOnly, AoeStage Stage, bool Flashing);

public readonly record struct AoeColorSettings(
    bool SmoothFade,
    bool Flash,
    float FlashWindow,
    float FarThreshold,
    float SoonThreshold,
    float ImminentThreshold,
    uint ColorFar,
    uint ColorWarning,
    uint ColorSoon,
    uint ColorImminent,
    uint ColorFlash,
    uint ColorUnknown)
{
    public const float FlashHz = 6f;

    // defaults: >6s grey outline, 4-6 yellow, 2-4 orange, <2 red, flash in the last 0.6s
    public static readonly AoeColorSettings Default = new(false, true, 0.6f, 6f, 4f, 2f, 0x90B0B0B0, 0x7000FFFF, 0x80008CFF, 0x900000FF, 0xC0FFFFFF, 0x80008080);
}

public static class AoeColorLogic
{
    // secondsLeft: time until the AoE resolves; null = the module didn't give a time.
    // clockSeconds: any steadily increasing clock, only used to time the flash.
    public static AoeStyle Evaluate(double? secondsLeft, in AoeColorSettings s, double clockSeconds = 0)
    {
        if (secondsLeft is not { } t)
        {
            return new(s.ColorUnknown, false, AoeStage.Unknown, false);
        }

        // keep thresholds sane even if the user drags them out of order
        var far = Math.Max(s.FarThreshold, 0f);
        var soon = Math.Clamp(s.SoonThreshold, 0f, far);
        var imminent = Math.Clamp(s.ImminentThreshold, 0f, soon);

        if (t > far)
        {
            return new(s.ColorFar, true, AoeStage.Far, false);
        }

        var stage = t > soon ? AoeStage.Warning : t > imminent ? AoeStage.Soon : AoeStage.Imminent;
        uint color;
        if (!s.SmoothFade)
        {
            color = stage switch
            {
                AoeStage.Warning => s.ColorWarning,
                AoeStage.Soon => s.ColorSoon,
                _ => s.ColorImminent,
            };
        }
        else
        {
            // anchors: yellow at the far threshold, orange at the soon threshold, red at the imminent threshold
            color = t > soon ? Lerp(s.ColorSoon, s.ColorWarning, Fraction(t, soon, far))
                : t > imminent ? Lerp(s.ColorImminent, s.ColorSoon, Fraction(t, imminent, soon))
                : s.ColorImminent;
        }

        var flashing = false;
        if (s.Flash && t <= s.FlashWindow)
        {
            // square wave; t <= 0 (late) keeps flashing until the module removes the AoE
            var phase = clockSeconds * AoeColorSettings.FlashHz;
            flashing = phase - Math.Floor(phase) < 0.5;
            if (flashing)
            {
                color = s.ColorFlash;
            }
        }
        return new(color, false, stage, flashing);
    }

    // 0 at lo, 1 at hi
    private static float Fraction(double t, float lo, float hi) => hi > lo ? (float)Math.Clamp((t - lo) / (hi - lo), 0, 1) : 1f;

    // linear blend of two ABGR colours, per channel; f=0 → a, f=1 → b
    public static uint Lerp(uint a, uint b, float f)
    {
        f = Math.Clamp(f, 0f, 1f);
        uint result = 0;
        for (var shift = 0; shift < 32; shift += 8)
        {
            var ca = (a >> shift) & 0xFF;
            var cb = (b >> shift) & 0xFF;
            var c = (uint)Math.Round(ca + (cb - (float)ca) * f);
            result |= Math.Min(c, 255u) << shift;
        }
        return result;
    }
}
