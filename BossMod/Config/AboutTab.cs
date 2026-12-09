using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility.Raii;
using System.Diagnostics;
using System.IO;

namespace BossMod;

public sealed class AboutTab(DirectoryInfo? replayDir)
{
    private static readonly Color TitleColor = Color.FromComponents(255u, 165u, default);
    private static readonly Color SectionBgColor = Color.FromComponents(38u, 38u, 38u);
    private static readonly Color BorderColor = Color.FromComponents(178u, 178u, 178u, 204u);

    private string _lastErrorMessage = "";

    public void Draw()
    {
        using var wrap = ImRaii.TextWrapPos(0);

        ImGui.TextUnformatted("BossMod Calls tells you what to do in a fight: callouts, a radar, safe ground and cooldown suggestions. It never presses buttons or moves your character for you.");
        ImGui.TextUnformatted("This is a fork of BossMod Reborn with all automation taken out. Ask about it on its own GitHub, not the Combat Reborn Discord, and don't load it together with BossMod Reborn or VBM.");
        ImGui.Spacing();
        DrawSection("Callouts",
        [
            "Big text in the middle of the screen telling you what to do: GET OUT, STACK, SPREAD, LOOK AWAY and more.",
            "'/bmc calls' lists every callout type, to turn each on or off.",
        ]);
        ImGui.Spacing();
        DrawSection("Cooldown suggestions",
        [
            "A line under the callout naming the skill to press, with its icon (White Mage for now). You press it yourself.",
        ]);
        ImGui.Spacing();
        DrawSection("Radar",
        [
            "An on-screen mini-map of the arena showing players, bosses, imminent AOEs and other mechanics.",
            "Enabled for supported bosses, visible in the \"Supported fights\" tab.",
        ]);
        ImGui.Spacing();
        DrawSection("Replays",
        [
            "Records fights so a problem with a callout can be looked at later.",
            "When asking for help, make sure to provide a replay! Please note that replays will contain your player name!",
            $"Files are located in '{replayDir}'.",
        ]);
        ImGui.Spacing();
        ImGui.Spacing();

        if (ImGui.Button("BossMod Calls GitHub", new(220, 0)))
        {
            _lastErrorMessage = OpenLink("https://github.com/cwlaing/ffbossfork");
        }

        ImGui.SameLine();
        if (ImGui.Button("BossMod Reborn (original)", new(220, 0)))
        {
            _lastErrorMessage = OpenLink("https://github.com/FFXIV-CombatReborn/BossmodReborn");
        }

        ImGui.SameLine();
        if (ImGui.Button("Open replay folder", new(180, 0)) && replayDir != null)
        {
            _lastErrorMessage = OpenDirectory(replayDir);
        }

        if (_lastErrorMessage.Length > 0)
        {
            using var color = ImRaii.PushColor(ImGuiCol.Text, Colors.TextColor3);
            ImGui.TextUnformatted(_lastErrorMessage);
        }
    }

    private static void DrawSection(string title, string[] bulletPoints)
    {
        using var colorBackground = ImRaii.PushColor(ImGuiCol.ChildBg, SectionBgColor.ABGR);
        using var colorBorder = ImRaii.PushColor(ImGuiCol.Border, BorderColor.ABGR);
        var height = ImGui.GetTextLineHeightWithSpacing() * (bulletPoints.Length + 2);
        using var section = ImRaii.Child(title, new(0, height), false, ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.AlwaysUseWindowPadding);

        if (!section)
        {
            return;
        }

        using (ImRaii.PushColor(ImGuiCol.Text, TitleColor.ABGR))
        {
            ImGui.TextUnformatted(title);
        }

        ImGui.Separator();
        ImGui.PushTextWrapPos();
        foreach (var point in bulletPoints)
        {
            ImGui.Bullet();
            ImGui.SameLine();
            ImGui.TextUnformatted(point);
        }
        ImGui.PopTextWrapPos();
    }

    private static string OpenLink(string link)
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
