using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;

namespace BossMod.RebornUI;

internal sealed partial class SettingsWindow
{
    private static readonly (string, string)[] _commands =
    [
        ( "", "Opens the settings." ),
        ( "practice 1-6", "Practice mode: fake mechanics to try the callouts on (5 = every callout type, 6 = typed mechanics)." ),
        ( "practice stop", "Stops practice mode." ),
        ( "calls", "The list of every callout: turn each on or off, and what to do for it." ),
        ( "callout test", "Shows one callout of each colour." ),
        ( "skill test", "Previews the cooldown suggestion line under a callout." ),
        ( "preset list", "Lists your saved setting presets." ),
        ( "preset save Name", "Saves your settings as a preset." ),
        ( "preset load Name", "Loads a saved preset." ),
        ( "radar", "Turns the radar on or off." ),
        ( "radar on/off", "Sets the radar on or off." ),
        ( "radar reset", "Moves the radar window back to the middle of the screen." ),
        ( "r", "Opens the replay window." ),
        ( "r on/off", "Starts or stops recording a replay." ),
        ( "resetcolors", "Resets every colour to its default." ),
        ( "cfg", "Lists all settings; /bmc cfg <config> <field> <value> changes one." ),
    ];

    private static void DrawCommands() => DrawCommandCard("cmd_general", "Commands", FontAwesomeIcon.Terminal, "/bmc", _commands, 0);

    private static void DrawCommandCard(string id, string title, FontAwesomeIcon icon, string prefix, (string, string)[] commands, int index)
    {
        using var card = M3Card.Begin(id, title, icon, M3.AccentFor(index), subtitle: $"Start with {prefix}");
        using var scope = ImRaii.PushId(id);
        var button = M3Widgets.IconButtonSize;
        foreach (var (args, description) in commands)
        {
            var command = args.Length > 0 ? $"{prefix} {args}" : prefix;
            var row = M3SettingRow.Begin(command, description, new(button, button), M3.Scheme.Primary);
            ImGui.SetCursorScreenPos(row.ControlPosition);
            _ = M3Widgets.CopyIconButton($"##{command}", command, snackbar: $"Copied {command}");
            M3SettingRow.End(row);
        }
    }
}
