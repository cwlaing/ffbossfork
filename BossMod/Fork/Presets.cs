using Dalamud.Bindings.ImGui;
using System.IO;
using System.Text;
using System.Text.Json;

namespace BossMod.Fork;

// FORK: named presets of all BossMod Calls settings (AoE colours, safe ground, callouts, per-type styles).
// Saved as small JSON files; can also be copied to the clipboard as one line of text and pasted on another machine.
public static class PresetStore
{
    private const string ClipboardPrefix = "BMCPRESET1:";

    public static string DefaultFolder = "";

    private static readonly Type[] _nodes = [typeof(AoeTimingConfig), typeof(SafeGroundConfig), typeof(CalloutConfig), typeof(CalloutStyleConfig)];

    public static string Folder
    {
        get
        {
            var custom = Service.Config.Get<PresetConfig>().Folder;
            return string.IsNullOrWhiteSpace(custom) ? DefaultFolder : custom;
        }
    }

    public static string[] List()
    {
        try
        {
            return Directory.Exists(Folder) ? [.. Directory.GetFiles(Folder, "*.json").Select(Path.GetFileNameWithoutExtension).OfType<string>().Order()] : [];
        }
        catch
        {
            return [];
        }
    }

    public static string Export()
    {
        var ser = Serialization.BuildSerializationOptions();
        using var ms = new MemoryStream();
        using (var w = new Utf8JsonWriter(ms, new() { Indented = true }))
        {
            w.WriteStartObject();
            w.WriteNumber("BossModCallsPreset", 1);
            foreach (var t in _nodes)
            {
                w.WritePropertyName(t.Name);
                Service.Config.Get<ConfigNode>(t).Serialize(w, ser);
            }
            w.WriteEndObject();
        }
        return Encoding.UTF8.GetString(ms.ToArray());
    }

    // returns an error message, or null when it worked
    public static string? Import(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("BossModCallsPreset", out _))
            {
                return "that isn't a BossMod Calls preset";
            }
            var ser = Serialization.BuildSerializationOptions();
            foreach (var t in _nodes)
            {
                if (doc.RootElement.TryGetProperty(t.Name, out var j))
                {
                    var node = Service.Config.Get<ConfigNode>(t);
                    node.Deserialize(j, ser);
                    node.Modified.Fire();
                }
            }
            return null;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public static string? Save(string name)
    {
        if (!ValidName(name))
        {
            return "use letters, numbers, spaces, - or _ for the name";
        }
        try
        {
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Path.Combine(Folder, name + ".json"), Export());
            return null;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public static string? Load(string name)
    {
        var path = Path.Combine(Folder, name + ".json");
        if (!ValidName(name) || !File.Exists(path))
        {
            return $"no preset called '{name}'";
        }
        try
        {
            return Import(File.ReadAllText(path));
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    public static string? Delete(string name)
    {
        var path = Path.Combine(Folder, name + ".json");
        if (!ValidName(name) || !File.Exists(path))
        {
            return $"no preset called '{name}'";
        }
        try
        {
            File.Delete(path);
            return null;
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    // one line of text, safe to paste into chat apps or notes
    public static string ToClipboardText(string json) => ClipboardPrefix + Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

    public static string? FromClipboardText(string text)
    {
        text = text.Trim();
        if (text.StartsWith(ClipboardPrefix, StringComparison.Ordinal))
        {
            try
            {
                return Encoding.UTF8.GetString(Convert.FromBase64String(text[ClipboardPrefix.Length..]));
            }
            catch
            {
                return null;
            }
        }
        return text.StartsWith('{') ? text : null; // also accept a pasted .json file's contents
    }

    private static bool ValidName(string name) => name.Length is > 0 and <= 40 && name.All(c => char.IsLetterOrDigit(c) || c is ' ' or '-' or '_');
}

[ConfigDisplay(Name = "Presets", Order = -16)]
public sealed class PresetConfig : ConfigNode
{
    [PropertyDisplay("Preset folder (empty = the plugin's own config folder)", tooltip: "Point this at a folder you sync between machines (e.g. with Syncthing) to share presets automatically. Under Wine, Linux folders are reached through Z:\\ (e.g. Z:\\home\\<user>\\presets).")]
    public string Folder = "";

    private static string _name = "";
    private static string _status = "";

    public override void DrawCustom(UITree tree, WorldState ws)
    {
        ImGui.TextWrapped($"Folder: {PresetStore.Folder}");
        ImGui.Spacing();
        ImGui.SetNextItemWidth(200);
        ImGui.InputText("##presetname", ref _name, 40);
        ImGui.SameLine();
        if (ImGui.Button("Save current settings as preset"))
        {
            _status = PresetStore.Save(_name.Trim()) is { } err ? $"Couldn't save: {err}" : $"Saved '{_name.Trim()}'.";
        }
        ImGui.SameLine();
        if (ImGui.Button("Paste preset from clipboard"))
        {
            var json = PresetStore.FromClipboardText(ImGui.GetClipboardText());
            _status = json == null ? "The clipboard doesn't hold a preset." : PresetStore.Import(json) is { } err ? $"Couldn't load: {err}" : "Loaded the pasted preset. Save it under a name to keep it.";
        }

        foreach (var p in PresetStore.List())
        {
            ImGui.PushID(p);
            if (ImGui.SmallButton("Load"))
            {
                _status = PresetStore.Load(p) is { } err ? $"Couldn't load: {err}" : $"Loaded '{p}'.";
            }
            ImGui.SameLine();
            if (ImGui.SmallButton("Copy to clipboard"))
            {
                var path = Path.Combine(PresetStore.Folder, p + ".json");
                ImGui.SetClipboardText(PresetStore.ToClipboardText(File.ReadAllText(path)));
                _status = $"Copied '{p}'. Paste it on the other machine with 'Paste preset from clipboard'.";
            }
            ImGui.SameLine();
            if (ImGui.SmallButton("Delete") && ImGui.GetIO().KeyCtrl)
            {
                _status = PresetStore.Delete(p) is { } err ? $"Couldn't delete: {err}" : $"Deleted '{p}'.";
            }
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip("Hold Ctrl and click to delete");
            }
            ImGui.SameLine();
            ImGui.TextUnformatted(p);
            ImGui.PopID();
        }
        if (_status.Length > 0)
        {
            ImGui.TextWrapped(_status);
        }
    }
}
