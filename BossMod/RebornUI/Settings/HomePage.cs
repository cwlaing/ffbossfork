using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using RebornMaterial;
using System.Diagnostics;
using System.IO;

namespace BossMod.RebornUI;

internal sealed class HomePage(DirectoryInfo? replayDir, Action<string> navigate)
{
    public const string GitHubUrl = "https://github.com/cwlaing/ffbossfork";
    public const string UpstreamUrl = "https://github.com/FFXIV-CombatReborn/BossmodReborn"; // the plugin this is a fork of

    private readonly record struct Feature(string Title, FontAwesomeIcon Icon, string Page, string Action, string[] Points);

    private readonly Feature[] _features =
    [
        new("Callouts", FontAwesomeIcon.Bullhorn, nameof(Fork.CalloutConfig), "Callout settings",
        [
            "Big text in the middle of the screen telling you what to do: GET OUT, STACK, SPREAD, LOOK AWAY and more.",
            "Each callout type can be turned on or off; '/bmc calls' lists them all with what to do.",
        ]),
        new("Cooldown suggestions", FontAwesomeIcon.Lightbulb, nameof(Fork.CalloutConfig), "Callout settings",
        [
            "A line under the callout naming the skill to press, with its icon (White Mage for now).",
            "Knows which raidwides are big, multi-hit or leave a bleed in every dungeon and trial. You press the button yourself.",
        ]),
        new("Radar", FontAwesomeIcon.Bullseye, nameof(BossModuleConfig), "Radar settings",
        [
            "An on-screen mini-map of the arena showing players, bosses, imminent AOEs and other mechanics.",
            "Works in every fight listed under Supported fights.",
        ]),
        new("Where to go", FontAwesomeIcon.MapMarkerAlt, nameof(Fork.SafeGroundConfig), "Safe ground settings",
        [
            "Marks the safe ground in the world and points an arrow at it.",
            "It only shows you; it never moves your character.",
        ]),
        new("Practice mode", FontAwesomeIcon.GraduationCap, SettingsWindow.CommandsPage, "Slash commands",
        [
            "'/bmc practice 1' to '/bmc practice 6' play fake mechanics anywhere, to get used to the callouts.",
        ]),
        new("Replays", FontAwesomeIcon.Film, nameof(ReplayManagementConfig), "Replay settings",
        [
            "Records fights so a problem with a callout can be looked at later.",
            "Replays contain your character's name unless anonymised.",
        ]),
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
                M3Text.Draw("BossMod Calls tells you what to do in a fight: callouts, a radar, safe ground and cooldown suggestions. It never presses buttons or moves your character for you. Each feature can be turned on and off on its own.", M3TextStyle.Body, true);
            }
            ImGui.Dummy(new(0f, M3.Space1));
            M3Widgets.Banner("##home_fork", "This is a fork of BossMod Reborn with all automation taken out. Ask about it on its own GitHub, not the Combat Reborn Discord, and don't load it together with BossMod Reborn or VBM.",
                M3Severity.Warning, FontAwesomeIcon.ExclamationTriangle);
        }

        DrawFeatures();
        DrawLinks();
    }

    private void DrawFeatures()
    {
        var columns = ImGui.GetContentRegionAvail().X >= 620f * M3.Scale ? 2 : 1;
        using var table = ImRaii.Table("##home_features", columns, ImGuiTableFlags.SizingStretchSame);
        if (!table)
        {
            return;
        }

        for (var i = 0; i < _features.Length; ++i)
        {
            ImGui.TableNextColumn();
            ref readonly var feature = ref _features[i];
            using var card = M3Card.Begin($"home_feature_{i}", feature.Title, feature.Icon, M3.AccentFor(i));
            foreach (var point in feature.Points)
            {
                M3Text.Bullet(point, M3TextStyle.Muted, dot: M3.AccentFor(i));
            }

            ImGui.Dummy(new(0f, M3.Space1));
            if (M3Widgets.Button($"##home_open_{i}", feature.Action, M3ButtonStyle.Tonal, FontAwesomeIcon.ArrowRight))
            {
                navigate(feature.Page);
            }
        }
    }

    private void DrawLinks()
    {
        using var card = M3Card.Begin("home_links", "Links", FontAwesomeIcon.Link, M3.Scheme.Secondary);
        var error = "";
        var flow = new M3Flow();

        flow.Next(M3Widgets.ButtonWidth(FontAwesomeIcon.CodeBranch, "GitHub"));
        if (M3Widgets.Button("##home_github", "GitHub", M3ButtonStyle.Filled, FontAwesomeIcon.CodeBranch))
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
