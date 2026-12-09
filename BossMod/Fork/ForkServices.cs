using Dalamud.Plugin;

namespace BossMod.Fork;

// fork-only settings that aren't shown in the UI
public sealed class ForkStateConfig : ConfigNode
{
    public int FirstRunVersion; // bumped when we want to apply new fork defaults once
}

// Owns everything the fork adds on top of upstream. Created once by Plugin.
public sealed class ForkServices : IDisposable
{
    private const int CurrentFirstRunVersion = 2;

    private readonly WorldState _ws;
    private readonly BossModuleManager _bossmod;
    private readonly AIHints _hints;
    private readonly CalloutOverlay _callouts;
    private readonly PracticeController _practice;
    private readonly FallbackCallouts _fallback;

    public ForkServices(WorldState ws, BossModuleManager bossmod, AIHints hints, IDalamudPluginInterface dalamud)
    {
        _ws = ws;
        _bossmod = bossmod;
        _hints = hints;
        _callouts = new(dalamud.AssemblyLocation.DirectoryName!);
        PresetStore.DefaultFolder = System.IO.Path.Combine(dalamud.ConfigDirectory.FullName, "presets");
        _practice = new(ws, bossmod, _callouts);
        _fallback = new(ws, _callouts, () => _bossmod.ActiveModule?.StateMachine.ActivePhase != null);
        SafeGroundOverlay.LiveHints = hints;
        SafeGroundOverlay.LiveModule = () => _bossmod.ActiveModule;
        ApplyFirstRunDefaults();
    }

    public void Dispose()
    {
        _practice.Stop(silent: true);
        _fallback.Dispose();
        SafeGroundOverlay.LiveHints = null;
        SafeGroundOverlay.LiveModule = null;
        _callouts.Dispose();
    }

    // show the radar's shapes (AoE colours, green ground) on the floor by default
    private static void ApplyFirstRunDefaults()
    {
        var state = Service.Config.Get<ForkStateConfig>();
        if (state.FirstRunVersion >= CurrentFirstRunVersion)
        {
            return;
        }
        if (state.FirstRunVersion < 1)
        {
            var bmc = Service.Config.Get<BossModuleConfig>();
            bmc.ProjectRadarInto3DWorld = true;
            bmc.Modified.Fire();
        }
        // v2: the cooldown suggestion line got bigger; raise it for anyone still on the old 0.5 default
        var callouts = Service.Config.Get<CalloutConfig>();
        if (callouts.SkillSuggestionSize <= 0.5f)
        {
            callouts.SkillSuggestionSize = 0.75f;
            callouts.Modified.Fire();
        }
        state.FirstRunVersion = CurrentFirstRunVersion;
        state.Modified.Fire();
    }

    public void Update()
    {
        if (_practice.Update() is { } done)
        {
            Print(done);
        }
        _callouts.Update(_ws, _bossmod.ActiveModule, _hints);
    }

    public void DrawOverlay()
    {
        var pc = _ws.Party.Player();
        SafeGroundOverlay.DrawWorldArrow(_bossmod.ActiveModule, pc);
        _practice.Draw();
        _callouts.Draw();
    }

    // "/bmc callout test" and "/bmc practice ..."; returns false if the command isn't ours
    public bool HandleCommand(string[] args)
    {
        if (args.Length == 0)
        {
            return false;
        }
        switch (args[0].ToLowerInvariant())
        {
            case "callout" or "callouts" when args.Length > 1 && args[1].Equals("test", StringComparison.OrdinalIgnoreCase):
                _callouts.RunTest(_ws.CurrentTime);
                Print("Callout test: GET OUT, STACK, SPREAD, LOOK AWAY.");
                return true;
            case "skill" or "skills" when args.Length > 1 && args[1].Equals("test", StringComparison.OrdinalIgnoreCase):
                _callouts.RunSkillTest(_ws.CurrentTime);
                Print("Skill suggestion test: RAIDWIDE with LITURGY OF THE BELL under it, then AQUAVEIL ON a tank.");
                return true;
            case "calls" or "list" or "callout" or "callouts":
                CalloutListWindow.Open();
                return true;
            case "preset" or "presets":
                var verb = args.Length > 1 ? args[1].ToLowerInvariant() : "list";
                var name = string.Join(' ', args.Skip(2));
                Print(verb switch
                {
                    "save" => PresetStore.Save(name) is { } e1 ? $"Couldn't save: {e1}" : $"Saved preset '{name}'.",
                    "load" => PresetStore.Load(name) is { } e2 ? $"Couldn't load: {e2}" : $"Loaded preset '{name}'.",
                    _ => PresetStore.List() is { Length: > 0 } l ? "Presets: " + string.Join(", ", l) : "No presets yet. '/bmc preset save <name>' makes one.",
                });
                return true;
            case "practice":
                var arg = args.Length > 1 ? args[1].ToLowerInvariant() : "";
                Print(arg is "stop" or "off" ? _practice.Stop() : _practice.Start(int.TryParse(arg, out var n) ? n : 0));
                return true;
        }
        return false;
    }

    private static void Print(string msg)
    {
        if (msg.Length > 0)
        {
            Service.ChatGui.Print($"[BossMod Calls] {msg}");
        }
    }
}
