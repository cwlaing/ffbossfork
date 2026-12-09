using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;
using System.Diagnostics;
using System.IO;

namespace BossMod.RebornUI;

// FORK: the home page is BossMod Calls' own: buttons to try every feature, then a shortcut to each of its settings pages.
internal sealed class HomePage(DirectoryInfo? replayDir, Action<string> navigate)
{
    public const string GitHubUrl = "https://github.com/cwlaing/ffbossfork";
    public const string UpstreamUrl = "https://github.com/FFXIV-CombatReborn/BossmodReborn"; // the plugin this is a fork of

    private readonly record struct Shortcut(string Title, FontAwesomeIcon Icon, string Page, string What);

    private static readonly Shortcut[] _shortcuts =
    [
        new("Callouts", FontAwesomeIcon.Bullhorn, nameof(Fork.CalloutConfig), "The big text: size, position, who gets which calls, and the cooldown suggestion line under it."),
        new("Callouts: each type", FontAwesomeIcon.ListUl, nameof(Fork.CalloutStyleConfig), "Turn single callouts on or off and change their colour or size."),
        new("Where to go", FontAwesomeIcon.MapMarkerAlt, nameof(Fork.SafeGroundConfig), "The green safe ground and the arrow that points to it."),
        new("AoE timing colours", FontAwesomeIcon.Palette, nameof(Fork.AoeTimingConfig), "Ground AoEs change colour as they're about to go off."),
        new("Radar", FontAwesomeIcon.Bullseye, nameof(BossModuleConfig), "The mini-map of the arena, and drawing its shapes on the floor."),
        new("Supported fights", FontAwesomeIcon.Dungeon, SettingsWindow.FightsPage, "Every fight BossMod Calls knows, with settings per fight."),
        new("Presets", FontAwesomeIcon.Save, nameof(Fork.PresetConfig), "Save your settings under a name and load them again."),
        new("Slash commands", FontAwesomeIcon.Terminal, SettingsWindow.CommandsPage, "Everything /bmc can do from chat."),
    ];

    // practice drills, as "/bmc practice N"
    private static readonly (int N, string Label)[] _drills =
    [
        (5, "Every callout type"),
        (6, "Follow the calls: boss cleaves"),
        (1, "Circle waves"),
        (2, "Line, donut, then cones"),
        (3, "Step into the spot that just went off"),
        (4, "Callouts only"),
    ];

    public void Draw()
    {
        var s = M3.Scheme;
        using (M3Card.Begin("home_intro", "BossMod Calls", FontAwesomeIcon.None, s.Primary, M3CardStyle.Elevated))
        {
            var logoSize = 64f * M3.Scale;
            ImGui.Dummy(new(logoSize));
            RebornFoldWindow.DrawLogo(ImGui.GetWindowDrawList(), ImGui.GetItemRectMin(), logoSize);
            ImGui.SameLine(0f, M3.Space3);
            using (ImRaii.Group())
            {
                M3Text.Draw("Tells you what to do in a fight: big callouts, the safe ground with an arrow to it, ground AoE timing, a radar and which cooldown to press. It never presses buttons or moves your character for you.", M3TextStyle.Body, true);
            }
        }

        DrawTryIt();
        DrawShortcuts();
        DrawLinks();
    }

    private static void DrawTryIt()
    {
        using var card = M3Card.Begin("home_try", "Try it", FontAwesomeIcon.Play, M3.AccentFor(0), subtitle: "Works anywhere, no fight needed");
        M3Text.Draw("Previews", M3TextStyle.Muted);
        var flow = new M3Flow();
        TestButton(ref flow, "##try_callouts", "Callout test", FontAwesomeIcon.Bullhorn, "callout test", "One callout of each colour: GET OUT, STACK, SPREAD, LOOK AWAY.", M3ButtonStyle.Filled);
        TestButton(ref flow, "##try_skill", "Cooldown suggestion test", FontAwesomeIcon.Lightbulb, "skill test", "A RAIDWIDE with LITURGY OF THE BELL under it, then AQUAVEIL ON a tank.", M3ButtonStyle.Filled);
        TestButton(ref flow, "##try_list", "List of every callout", FontAwesomeIcon.ListUl, "calls", "Turn each callout on or off, and what to do for it.", M3ButtonStyle.Tonal);

        ImGui.Dummy(new(0f, M3.Space1));
        M3Text.Draw("Practice: fake mechanics around you, to get used to dodging with the callouts", M3TextStyle.Muted);
        flow = new M3Flow();
        foreach (var (n, label) in _drills)
        {
            TestButton(ref flow, $"##try_practice_{n}", label, FontAwesomeIcon.Running, $"practice {n}", $"/bmc practice {n}", M3ButtonStyle.Tonal);
        }
        TestButton(ref flow, "##try_practice_stop", "Stop practice", FontAwesomeIcon.Stop, "practice stop", "/bmc practice stop", M3ButtonStyle.Outlined);
    }

    private static void TestButton(ref M3Flow flow, string id, string label, FontAwesomeIcon icon, string args, string tooltip, M3ButtonStyle style)
    {
        flow.Next(M3Widgets.ButtonWidth(icon, label));
        if (M3Widgets.Button(id, label, style, icon, tooltip: tooltip))
        {
            Service.CommandManager.ProcessCommand($"{Plugin.Command} {args}");
        }
    }

    private void DrawShortcuts()
    {
        var columns = ImGui.GetContentRegionAvail().X >= 620f * M3.Scale ? 2 : 1;
        using var table = ImRaii.Table("##home_shortcuts", columns, ImGuiTableFlags.SizingStretchSame);
        if (!table)
        {
            return;
        }

        for (var i = 0; i < _shortcuts.Length; ++i)
        {
            ImGui.TableNextColumn();
            ref readonly var sc = ref _shortcuts[i];
            using var card = M3Card.Begin($"home_shortcut_{i}", sc.Title, sc.Icon, M3.AccentFor(i + 1));
            M3Text.Draw(sc.What, M3TextStyle.Muted, true);
            ImGui.Dummy(new(0f, M3.Space1));
            if (M3Widgets.Button($"##home_open_{i}", "Open", M3ButtonStyle.Tonal, FontAwesomeIcon.ArrowRight))
            {
                navigate(sc.Page);
            }
        }
    }

    private void DrawLinks()
    {
        using var card = M3Card.Begin("home_links", "Links", FontAwesomeIcon.Link, M3.Scheme.Secondary);
        var error = "";
        var flow = new M3Flow();

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.CodeBranch, "BossMod Calls on GitHub"));
        if (M3Widgets.Button("##home_github", "BossMod Calls on GitHub", M3ButtonStyle.Filled, FontAwesomeIcon.CodeBranch))
        {
            error = OpenLink(GitHubUrl);
        }

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.Book, "BossMod Reborn (original)"));
        if (M3Widgets.Button("##home_upstream", "BossMod Reborn (original)", M3ButtonStyle.Tonal, FontAwesomeIcon.Book))
        {
            error = OpenLink(UpstreamUrl);
        }

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.FolderOpen, "Open replay folder"));
        if (M3Widgets.Button("##home_replays", "Open replay folder", M3ButtonStyle.Outlined, FontAwesomeIcon.FolderOpen, enabled: replayDir != null, tooltip: replayDir?.FullName))
        {
            error = OpenDirectory(replayDir!);
        }

        if (error.Length > 0)
        {
            M3Snackbar.Show(error, severity: M3Severity.Error);
        }
    }

    public static string OpenLink(string link)
    {
        try
        {
            Process.Start(new ProcessStartInfo(link) { UseShellExecute = true });
            return "";
        }
        catch (Exception e)
        {
            Service.Log($"Error opening link {link}: {e}");
            return $"Failed to open link '{link}', open it manually in the browser.";
        }
    }

    private static string OpenDirectory(DirectoryInfo dir)
    {
        if (!dir.Exists)
        {
            return $"Directory '{dir}' not found.";
        }

        try
        {
            Process.Start(new ProcessStartInfo(dir.FullName) { UseShellExecute = true });
            return "";
        }
        catch (Exception e)
        {
            Service.Log($"Error opening directory {dir}: {e}");
            return $"Failed to open folder '{dir}', open it manually.";
        }
    }
}
