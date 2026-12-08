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
    private static readonly CalloutStyle _default = new();

    [PropertyDisplay("Use the settings below", tooltip: "Turn off to ignore all the per-type settings on this page (everything shown and heard with the main settings).")]
    public bool Enabled = true;

    public Dictionary<string, CalloutStyle> Styles = [];

    // set by the overlay so the Test buttons can show a callout
    internal static Action<CalloutId>? TestCallout;

    // callout types listed on the page, with a short note for each
    public static readonly (CalloutId Id, string Note)[] Types =
    [
        (CalloutId.GetOut, "standing in an AoE"),
        (CalloutId.GetIn, "get in / under"),
        (CalloutId.Behind, "go behind the boss"),
        (CalloutId.Front, "go in front of the boss"),
        (CalloutId.Sides, "go to the boss's sides"),
        (CalloutId.Stack, "stack with the marked player"),
        (CalloutId.StackOnYou, "the stack is on you"),
        (CalloutId.Spread, "spread marker on you"),
        (CalloutId.BaitAway, "a bait is on you"),
        (CalloutId.LookAway, "gaze: turn away"),
        (CalloutId.LookAt, "gaze: look at it"),
        (CalloutId.Knockback, "knockback"),
        (CalloutId.Tower, "take a tower"),
        (CalloutId.Tankbuster, "tankbuster"),
        (CalloutId.Raidwide, "raidwide"),
        (CalloutId.Esuna, "cleansable debuff"),
        (CalloutId.StopEverything, "stop everything (pyretic / acceleration bomb)"),
        (CalloutId.DontMove, "don't move (attacking is fine)"),
        (CalloutId.Move, "keep moving (freezing debuffs)"),
        (CalloutId.Hit, "practice: you got hit"),
        (CalloutId.Custom, "other text from the fight"),
    ];

    public CalloutStyle For(CalloutId id) => Enabled && Styles.TryGetValue(id.ToString(), out var s) ? s : _default;

    private CalloutStyle Edit(CalloutId id)
    {
        if (!Styles.TryGetValue(id.ToString(), out var s))
        {
            Styles[id.ToString()] = s = new();
        }
        return s;
    }

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        if (!Enabled)
        {
            return;
        }
        var main = Service.Config.Get<CalloutConfig>();
        ImGui.TextWrapped("Size is times the main text size. Volume is a percentage of the main volume. 'Own colour' replaces the group colour from the Callouts page.");
        using var table = ImRaii.Table("calloutstyles", 8, ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.RowBg);
        if (!table)
        {
            return;
        }
        ImGui.TableSetupColumn("Callout");
        ImGui.TableSetupColumn("Show");
        ImGui.TableSetupColumn("Sound");
        ImGui.TableSetupColumn("Volume");
        ImGui.TableSetupColumn("Size");
        ImGui.TableSetupColumn("Own colour");
        ImGui.TableSetupColumn("");
        ImGui.TableSetupColumn("");
        ImGui.TableHeadersRow();

        var changed = false;
        foreach (var (id, note) in Types)
        {
            using var rowId = ImRaii.PushId(id.ToString());
            var s = Styles.GetValueOrDefault(id.ToString()) ?? _default;
            ImGui.TableNextRow();

            ImGui.TableNextColumn();
            ImGui.TextUnformatted(id == CalloutId.Custom ? "(other)" : CalloutLogic.Text(id));
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip(note);
            }

            ImGui.TableNextColumn();
            var show = s.Show;
            if (ImGui.Checkbox("##show", ref show))
            {
                Edit(id).Show = show;
                changed = true;
            }

            ImGui.TableNextColumn();
            var sound = s.Sound;
            if (ImGui.Checkbox("##sound", ref sound))
            {
                Edit(id).Sound = sound;
                changed = true;
            }

            ImGui.TableNextColumn();
            var vol = s.Volume;
            ImGui.SetNextItemWidth(90);
            if (ImGui.SliderInt("##vol", ref vol, 0, 100))
            {
                Edit(id).Volume = vol;
                changed = true;
            }

            ImGui.TableNextColumn();
            var size = s.Size;
            ImGui.SetNextItemWidth(90);
            if (ImGui.SliderFloat("##size", ref size, 0.3f, 3f, "%.2fx"))
            {
                Edit(id).Size = size;
                changed = true;
            }

            ImGui.TableNextColumn();
            var own = s.OwnColor;
            if (ImGui.Checkbox("##owncol", ref own))
            {
                var e = Edit(id);
                e.OwnColor = own;
                if (own && e.Color == 0xFFFFFFFF)
                {
                    e.Color = main.ColorFor(CalloutLogic.Kind(id)).ABGR; // start from the group colour
                }
                changed = true;
            }

            ImGui.TableNextColumn();
            if (s.OwnColor)
            {
                var col = new Color(s.Color).ToFloat4();
                if (ImGui.ColorEdit4("##col", ref col, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.PickerHueWheel))
                {
                    Edit(id).Color = Color.FromFloat4(col).ABGR;
                    changed = true;
                }
            }

            ImGui.TableNextColumn();
            if (ImGui.SmallButton("Test"))
            {
                TestCallout?.Invoke(id);
            }
        }

        if (changed)
        {
            Modified.Fire();
        }
    }
}
