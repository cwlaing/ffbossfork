using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;

namespace BossMod.Fork;

// FORK: the callout list. Every callout grouped like BossMod's own config trees: tick to turn it on or off,
// open it to read what it means and what to do, and change its sound, size and colour.
// Shown in its own window ("/bmc calls") and on the "Callouts: each type" settings page.
public static class CalloutListUI
{
    private static string _filter = "";

    public static void Draw(CalloutStyleConfig cfg)
    {
        var main = Service.Config.Get<CalloutConfig>();
        if (!cfg.Enabled)
        {
            ImGui.TextWrapped("Per-type settings are off ('Use the settings below' on the Callouts: each type page). Everything uses the main settings.");
            return;
        }

        ImGui.TextWrapped("Tick a callout to turn it on or off. Each one says what it means and what to do. Open \"Sound, size and colour\" under it to change how it looks and sounds. Practice drills show the same what-to-do text under each callout.");
        ImGui.SetNextItemWidth(220);
        ImGui.InputTextWithHint("##filter", "Search...", ref _filter, 64);
        ImGui.SameLine();
        if (ImGui.Button("All on"))
        {
            SetAll(cfg, true);
        }
        ImGui.SameLine();
        if (ImGui.Button("All off"))
        {
            SetAll(cfg, false);
        }
        ImGui.SameLine();
        if (ImGui.Button("Reset all to defaults"))
        {
            cfg.Styles.Clear();
            cfg.Modified.Fire();
        }
        ImGui.Separator();

        var changed = false;
        foreach (var group in CalloutCatalog.Groups)
        {
            var items = CalloutCatalog.All.Where(i => i.Group == group && Matches(i)).ToList();
            if (items.Count == 0)
            {
                continue;
            }
            var on = items.Count(i => cfg.For(i.Id).Show);
            if (!ImGui.CollapsingHeader($"{group}  ({on}/{items.Count} on)###{group}", ImGuiTreeNodeFlags.DefaultOpen))
            {
                continue;
            }
            using var indent = ImRaii.PushIndent(8);
            foreach (var info in items)
            {
                changed |= DrawEntry(cfg, main, info);
            }
        }
        if (changed)
        {
            cfg.Modified.Fire();
        }
    }

    private static bool Matches(CalloutInfo i) => _filter.Length == 0
        || Label(i.Id).Contains(_filter, StringComparison.OrdinalIgnoreCase)
        || i.Summary.Contains(_filter, StringComparison.OrdinalIgnoreCase)
        || i.WhatToDo.Contains(_filter, StringComparison.OrdinalIgnoreCase);

    private static string Label(CalloutId id) => id == CalloutId.Custom ? "(other fight text)" : CalloutLogic.Text(id);

    private static void SetAll(CalloutStyleConfig cfg, bool on)
    {
        foreach (var i in CalloutCatalog.All)
        {
            cfg.Edit(i.Id).Show = on;
        }
        cfg.Modified.Fire();
    }

    private static bool DrawEntry(CalloutStyleConfig cfg, CalloutConfig main, CalloutInfo info)
    {
        var id = info.Id;
        using var pid = ImRaii.PushId(id.ToString());
        var s = cfg.For(id);
        var changed = false;

        var show = s.Show;
        if (ImGui.Checkbox("##show", ref show))
        {
            cfg.Edit(id).Show = show;
            changed = true;
        }
        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip(show ? "On: click to turn this callout off" : "Off: click to turn this callout on");
        }
        ImGui.SameLine();

        var colour = s.OwnColor ? s.Color : main.ColorFor(CalloutLogic.Kind(id)).ABGR;
        using (ImRaii.PushColor(ImGuiCol.Text, show ? colour : 0xFF808080))
        {
            ImGui.TextUnformatted(Label(id));
        }
        ImGui.SameLine();
        using (ImRaii.PushColor(ImGuiCol.Text, 0xFFB0B0B0))
        {
            ImGui.TextWrapped(info.Summary);
        }

        // what to do: always visible, so you can read up on everything here before a fight
        using (ImRaii.PushIndent(30))
        {
            using (ImRaii.PushColor(ImGuiCol.Text, 0xFF80FF80))
            {
                ImGui.TextUnformatted("What to do:");
            }
            ImGui.SameLine();
            ImGui.TextWrapped(info.WhatToDo);
        }

        using var indent = ImRaii.PushIndent(30);
        if (!ImGui.TreeNodeEx("Sound, size and colour###settings", ImGuiTreeNodeFlags.None))
        {
            ImGui.Spacing();
            return changed;
        }

        var sound = s.Sound;
        if (ImGui.Checkbox("Sound", ref sound))
        {
            cfg.Edit(id).Sound = sound;
            changed = true;
        }
        ImGui.SameLine();
        var vol = s.Volume;
        ImGui.SetNextItemWidth(120);
        if (ImGui.SliderInt("Volume %##vol", ref vol, 0, 100))
        {
            cfg.Edit(id).Volume = vol;
            changed = true;
        }
        ImGui.SameLine();
        var size = s.Size;
        ImGui.SetNextItemWidth(120);
        if (ImGui.SliderFloat("Size##size", ref size, 0.3f, 3f, "%.2fx"))
        {
            cfg.Edit(id).Size = size;
            changed = true;
        }

        var own = s.OwnColor;
        if (ImGui.Checkbox("Own colour", ref own))
        {
            var e = cfg.Edit(id);
            e.OwnColor = own;
            if (own && e.Color == 0xFFFFFFFF)
            {
                e.Color = main.ColorFor(CalloutLogic.Kind(id)).ABGR; // start from the group colour
            }
            changed = true;
        }
        if (s.OwnColor)
        {
            ImGui.SameLine();
            var col = new Color(s.Color).ToFloat4();
            if (ImGui.ColorEdit4("##col", ref col, ImGuiColorEditFlags.NoInputs | ImGuiColorEditFlags.PickerHueWheel))
            {
                cfg.Edit(id).Color = Color.FromFloat4(col).ABGR;
                changed = true;
            }
        }
        ImGui.SameLine();
        if (ImGui.Button("Test"))
        {
            CalloutStyleConfig.TestCallout?.Invoke(id);
        }
        if (!show)
        {
            ImGui.SameLine();
            ImGui.TextDisabled("(turned off, so Test shows nothing)");
        }
        ImGui.TreePop();
        ImGui.Spacing();
        return changed;
    }
}

public sealed class CalloutListWindow : UIWindow
{
    public CalloutListWindow() : base("BossMod Calls: callout list", true, new(760, 720)) { }

    public static void Open() => _ = new CalloutListWindow();

    public override void Draw() => CalloutListUI.Draw(Service.Config.Get<CalloutStyleConfig>());
}
