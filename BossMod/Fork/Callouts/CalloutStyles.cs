using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace BossMod.Fork;

// FORK: per-callout-type look and sound. Stored by callout name so adding new types later keeps old settings.
public sealed class CalloutStyle
{
    public bool Show = true;
    public bool Sound = true;
    public int Volume = 100; // percent of the main volume
    public float Size = 1f; // times the main text size
    public bool OwnColor; // false = use the colour of its group (move / stack / spread / special)
    public uint Color = 0xFFFFFFFF; // ABGR
}

[ConfigDisplay(Name = "Callouts: each type", Order = -17)]
public sealed class CalloutStyleConfig : ConfigNode
{
    private static readonly CalloutStyle _defaultOn = new();
    private static readonly CalloutStyle _defaultOff = new() { Show = false };

    [PropertyDisplay("Use the settings below", tooltip: "Turn off to ignore all the per-type settings on this page (everything shown and heard with the main settings).")]
    public bool Enabled = true;

    public Dictionary<string, CalloutStyle> Styles = [];

    // set by the overlay so the Test buttons can show a callout
    internal static Action<CalloutId>? TestCallout;

    private static CalloutStyle DefaultFor(CalloutId id) => CalloutCatalog.OnByDefault(id) ? _defaultOn : _defaultOff;

    public CalloutStyle For(CalloutId id) => Enabled && Styles.TryGetValue(id.ToString(), out var s) ? s : DefaultFor(id);

    internal CalloutStyle Edit(CalloutId id)
    {
        if (!Styles.TryGetValue(id.ToString(), out var s))
        {
            Styles[id.ToString()] = s = new() { Show = CalloutCatalog.OnByDefault(id) };
        }
        return s;
    }

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        if (ImGui.Button("Open the callout list in its own window (/bmc calls)"))
        {
            CalloutListWindow.Open();
        }
        ImGui.Separator();
        CalloutListUI.Draw(this);
    }
}
