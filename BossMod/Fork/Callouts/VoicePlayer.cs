using System.IO;

namespace BossMod.Fork;

// FORK: plays the pre-rendered callout clips from <plugin dir>/Voice/<CalloutId>.wav.
// Uses winmm PlaySound from memory: it is one of the oldest Windows sound APIs, Wine implements it on top of
// PulseAudio/PipeWire, and it needs no speech engine in the Wine prefix (SAPI under Wine usually has none).
// Volume is applied by scaling the 16-bit samples before playing. A new clip cuts off the previous one.
public sealed class VoicePlayer : IDisposable
{
    private const uint SND_ASYNC = 0x0001;
    private const uint SND_NODEFAULT = 0x0002;
    private const uint SND_MEMORY = 0x0004;

    [DllImport("winmm.dll", SetLastError = true)]
    private static extern bool PlaySound(IntPtr pszSound, IntPtr hmod, uint fdwSound);

    private readonly string _dir;
    private readonly Dictionary<CalloutId, byte[]?> _raw = [];
    private IntPtr _playing; // unmanaged copy of the clip being played; must stay alive while PlaySound reads it async
    private bool _failed;

    public VoicePlayer(string pluginDir)
    {
        _dir = Path.Combine(pluginDir, "Voice");
    }

    public bool HasClip(CalloutId id) => Load(id) != null;

    public void Play(CalloutId id, int volumePercent)
    {
        if (Load(id) is { } wav)
        {
            PlayWav(wav, volumePercent);
        }
    }

    // plays a whole .wav file held in memory (used for the synthesised chimes too)
    public void PlayWav(byte[] wav, int volumePercent)
    {
        if (_failed)
        {
            return;
        }
        try
        {
            var scaled = Scale(wav, Math.Clamp(volumePercent, 0, 100) / 100f);
            Stop();
            _playing = Marshal.AllocHGlobal(scaled.Length);
            Marshal.Copy(scaled, 0, _playing, scaled.Length);
            PlaySound(_playing, IntPtr.Zero, SND_ASYNC | SND_MEMORY | SND_NODEFAULT);
        }
        catch (Exception ex)
        {
            _failed = true; // don't spam the log every callout if sound is broken on this machine
            Service.Logger.Warning($"[Fork] voice playback failed, voice disabled until reload: {ex.Message}");
        }
    }

    public void Stop()
    {
        if (_playing != IntPtr.Zero)
        {
            try
            {
                PlaySound(IntPtr.Zero, IntPtr.Zero, 0); // stops the current sound
            }
            catch { }
            Marshal.FreeHGlobal(_playing);
            _playing = IntPtr.Zero;
        }
    }

    public void Dispose() => Stop();

    private byte[]? Load(CalloutId id)
    {
        if (!_raw.TryGetValue(id, out var data))
        {
            var path = Path.Combine(_dir, id + ".wav");
            try
            {
                data = File.Exists(path) ? File.ReadAllBytes(path) : null;
            }
            catch
            {
                data = null;
            }
            _raw[id] = data;
        }
        return data;
    }

    // Copy the wav and multiply every 16-bit PCM sample in its data chunk by gain.
    private static byte[] Scale(byte[] wav, float gain)
    {
        var copy = (byte[])wav.Clone();
        if (gain >= 0.999f)
        {
            return copy;
        }
        var (offset, length) = FindDataChunk(copy);
        for (var i = offset; i + 1 < offset + length && i + 1 < copy.Length; i += 2)
        {
            var sample = (short)(copy[i] | copy[i + 1] << 8);
            var v = (short)Math.Clamp(sample * gain, short.MinValue, short.MaxValue);
            copy[i] = (byte)v;
            copy[i + 1] = (byte)(v >> 8);
        }
        return copy;
    }

    private static (int offset, int length) FindDataChunk(byte[] wav)
    {
        var pos = 12; // after "RIFF....WAVE"
        while (pos + 8 <= wav.Length)
        {
            var len = BitConverter.ToInt32(wav, pos + 4);
            if (wav[pos] == 'd' && wav[pos + 1] == 'a' && wav[pos + 2] == 't' && wav[pos + 3] == 'a')
            {
                return (pos + 8, len);
            }
            pos += 8 + len + (len & 1);
        }
        return (wav.Length, 0);
    }
}
