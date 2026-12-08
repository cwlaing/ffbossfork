namespace BossMod.Fork;

// FORK: short alert sounds for callouts, synthesised in code (no files needed).
// Each colour of callout gets its own pattern so you can tell them apart without looking.

public enum ChimeTone { Move, Stack, Spread, Special, Hit, Tick }

public static class ChimeSynth
{
    public const int SampleRate = 22050;

    // which sound a callout makes
    public static ChimeTone ToneFor(CalloutId id) => id == CalloutId.Hit ? ChimeTone.Hit : CalloutLogic.Kind(id) switch
    {
        CalloutKind.Stack => ChimeTone.Stack,
        CalloutKind.Spread => ChimeTone.Spread,
        CalloutKind.Special => ChimeTone.Special,
        _ => ChimeTone.Move,
    };

    // (frequency Hz, length s); frequency 0 = silence
    public static (float Freq, float Seconds)[] Notes(ChimeTone tone) => tone switch
    {
        ChimeTone.Move => [(1320, 0.07f), (0, 0.04f), (1320, 0.07f), (0, 0.04f), (1320, 0.07f)], // three fast high beeps: move now
        ChimeTone.Stack => [(523, 0.10f), (784, 0.16f)], // low, rising: come together
        ChimeTone.Spread => [(1047, 0.10f), (698, 0.16f)], // high, falling: split apart
        ChimeTone.Special => [(880, 0.09f), (1175, 0.09f), (880, 0.14f)], // up and back: look / knockback / buster
        ChimeTone.Hit => [(196, 0.22f)], // low buzz: you got hit
        ChimeTone.Tick => [(1568, 0.05f)], // one short click: countdown 3, 2, 1
        _ => [],
    };

    // Complete 16-bit mono PCM .wav file.
    public static byte[] Wav(ChimeTone tone)
    {
        var samples = new List<short>();
        foreach (var (freq, seconds) in Notes(tone))
        {
            var n = (int)(seconds * SampleRate);
            var fade = Math.Min(n / 2, SampleRate / 200); // 5 ms fade in/out to avoid clicks
            for (var i = 0; i < n; ++i)
            {
                if (freq <= 0)
                {
                    samples.Add(0);
                    continue;
                }
                var t = (double)i / SampleRate;
                var v = Math.Sin(2 * Math.PI * freq * t);
                if (tone == ChimeTone.Hit)
                {
                    v = Math.Clamp(v * 3, -1, 1); // squared-off wave for a buzz
                }
                var env = Math.Min(1.0, Math.Min((double)i / fade, (double)(n - 1 - i) / fade));
                samples.Add((short)(v * env * 0.6 * short.MaxValue));
            }
        }

        var dataLen = samples.Count * 2;
        var wav = new byte[44 + dataLen];
        void Str(int at, string s) { for (var i = 0; i < 4; ++i) wav[at + i] = (byte)s[i]; }
        void I32(int at, int v) => BitConverter.GetBytes(v).CopyTo(wav, at);
        void I16(int at, short v) => BitConverter.GetBytes(v).CopyTo(wav, at);
        Str(0, "RIFF"); I32(4, 36 + dataLen); Str(8, "WAVE");
        Str(12, "fmt "); I32(16, 16); I16(20, 1); I16(22, 1); I32(24, SampleRate); I32(28, SampleRate * 2); I16(32, 2); I16(34, 16);
        Str(36, "data"); I32(40, dataLen);
        for (var i = 0; i < samples.Count; ++i)
        {
            I16(44 + i * 2, samples[i]);
        }
        return wav;
    }
}
