using Dalamud.Common;
using Dalamud.Game.ClientState.Conditions;
using Dalamud.Game.Command;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using System.IO;
using System.Reflection;
using System.Threading;

[module: SkipLocalsInit]
namespace BossMod;

// FORK: replaces upstream Framework/Plugin.cs (deleted).
// Differences from upstream:
// - no AI manager, autorotation, movement override, IPC, RSR, multibox or server-bar entries
// - no ExecuteHints: we never target, jump, interact, cancel statuses/casts, leave duty or level sync
// - ActionManagerEx is the observe-only fork version
// - own command (/bmc) and fork features (callouts, practice mode)
public sealed class Plugin : IAsyncDalamudPlugin
{
    public static string Name => "BossMod Calls";
    public const string Command = "/bmc";

    private readonly IDalamudPluginInterface _dalamud;
    private readonly ICommandManager CommandManager;
    private readonly string _gameVersion = "unknown";

    private Autorotation.RotationDatabase _rotationDB = null!; // kept only because the replay viewer and cooldown planner read it
    private WorldState _ws = null!;
    private AIHints _hints = null!;
    private BossModuleManager _bossmod = null!;
    private ZoneModuleManager _zonemod = null!;
    private AIHintsBuilder _hintsBuilder = null!;
    private ActionManagerEx _amex = null!;
    private WorldStateGameSync _wsSync = null!;
    private PartyRolesManager _partyRoles = null!;
    private TimeSpan _prevUpdateTime;
    private WorldOverlayNode? _worldOverlayNode;
    private ContentsFinderIndicator? _contentsFinderIndicator;
    private Fork.ForkServices _fork = null!;

    // windows
    private ConfigUI _configUI = null!;
    private BossModuleMainWindow _wndBossmod = null!;
    private BossModuleHintsWindow _wndBossmodHints = null!;
    private BossModulePrePullHintsWindow _wndBossmodPrePullHints = null!;
    private ZoneModuleWindow _wndZone = null!;
    private ReplayManagementWindow _wndReplay = null!;
    // debug window removed (it had action/teleport/interact buttons)

    public Plugin(IDalamudPluginInterface dalamud, ICommandManager commandManager, ISigScanner sigScanner, IDataManager dataManager)
    {
        _dalamud = dalamud;
        CommandManager = commandManager;

        if (!dalamud.ConfigDirectory.Exists)
        {
            dalamud.ConfigDirectory.Create();
        }
        var type = dalamud.GetType().Assembly;
        var dalamudRoot = type.
                GetType("Dalamud.Service`1", true)!.MakeGenericType(type.GetType("Dalamud.Dalamud", true)!).
                GetMethod("Get")!.Invoke(null, BindingFlags.Default, null, [], null);
        var dalamudStartInfo = dalamudRoot?.GetType().GetProperty("StartInfo", BindingFlags.NonPublic | BindingFlags.Instance)?.GetValue(dalamudRoot) as DalamudStartInfo;
        _gameVersion = dalamudStartInfo?.GameVersion?.ToString() ?? "unknown";

        InteropGenerator.Runtime.Resolver.GetInstance.Setup(sigScanner.SearchBase, _gameVersion, new(dalamud.ConfigDirectory.FullName + "/cs.json"));
        FFXIVClientStructs.Interop.Generated.Addresses.Register();
        Dx11ArenaRenderer.Initialize(_dalamud.UiBuilder.DeviceHandle);
        dalamud.Create<Service>();
        Service.LogHandlerDebug = msg => Service.Logger.Debug(msg);
        Service.LogHandlerVerbose = msg => Service.Logger.Verbose(msg);
        Service.LuminaGameData = dataManager.GameData;
        Service.WindowSystem = new("bmc");
    }

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        await Task.Run(InteropGenerator.Runtime.Resolver.GetInstance.Resolve, cancellationToken);
        await Task.Run(() =>
        {
            Service.Config.Initialize();
            Service.Config.LoadFromFile(_dalamud.ConfigFile);
            var emptyPresets = new FileInfo(_dalamud.AssemblyLocation.DirectoryName! + "/EmptyPresets.json");
            _rotationDB = new(new(_dalamud.ConfigDirectory.FullName + "/autorot"), emptyPresets, emptyPresets);
        }, cancellationToken);
        await Service.Framework.RunOnFrameworkThread(InitOnFrameworkThread);
    }

    private unsafe void InitOnFrameworkThread()
    {
        Camera.Instance = new();
        _worldOverlayNode = new();
        Dx11ArenaRenderer.SetWorldOverlayNode(_worldOverlayNode);
        _contentsFinderIndicator = new();

        Service.Config.Modified.Subscribe(() => Task.Run(() => Service.Config.SaveToFile(_dalamud.ConfigFile)));

        CommandManager.AddHandler(Command, new CommandInfo(OnCommand) { HelpMessage = "Open BossMod Calls settings. '/bmc practice' for practice mode, '/bmc calls' for the callout list, '/bmc help' for all commands." });

        var qpf = (ulong)FFXIVClientStructs.FFXIV.Client.System.Framework.Framework.Instance()->PerformanceCounterFrequency;
        _ws = new(qpf, _gameVersion);
        _hints = new();
        _bossmod = new(_ws);
        _zonemod = new(_ws);
        _hintsBuilder = new(_ws, _bossmod, _zonemod, null);
        _amex = new();
        _wsSync = new(_ws, _amex);
        _partyRoles = new(_ws);
        _fork = new(_ws, _bossmod, _hints, _dalamud);
        _wndBossmod = new(_bossmod, _zonemod);
        Service.BossModWindow = _wndBossmod;
        _wndBossmodHints = new(_bossmod, _zonemod);
        _wndBossmodPrePullHints = new(_bossmod);
        _wndZone = new(_zonemod);
        var config = Service.Config.Get<ReplayManagementConfig>();
        var defaultReplayDir = new DirectoryInfo(_dalamud.ConfigDirectory.FullName + "/replays");
        var replayDir = string.IsNullOrEmpty(config.ReplayFolder) ? defaultReplayDir.FullName : config.ReplayFolder;
        _wndReplay = new ReplayManagementWindow(_ws, _bossmod, _rotationDB, defaultReplayDir);
        _configUI = new(Service.Config, _ws, new DirectoryInfo(replayDir), _rotationDB);
        RebornUI.MaterialUI.Start(_dalamud, _ws, _rotationDB, new DirectoryInfo(replayDir));

        _dalamud.UiBuilder.DisableAutomaticUiHide = true;
        _dalamud.UiBuilder.Draw += DrawUI;
        _dalamud.UiBuilder.OpenMainUi += () => OpenConfigUI();
        _dalamud.UiBuilder.OpenConfigUi += () => OpenConfigUI();
    }

    public async ValueTask DisposeAsync()
    {
        await Service.Framework.RunOnFrameworkThread(() =>
        {
            _dalamud.UiBuilder.Draw -= DrawUI;
            _wndBossmod.Dispose();
            Dx11ArenaRenderer.SetWorldOverlayNode(null);
            _worldOverlayNode?.Dispose();
            _worldOverlayNode = null;
            _contentsFinderIndicator?.Dispose();
            _contentsFinderIndicator = null;
            Dx11ArenaRenderer.Shutdown();
            RebornUI.MaterialUI.Stop();
        });
        ReplayVisualization.GaugeVisualizer.Dispose();
        _fork.Dispose();

        _wndReplay.Dispose();
        _wndZone.Dispose();
        _wndBossmodPrePullHints.Dispose();
        _wndBossmodHints.Dispose();
        _configUI.Dispose();
        _partyRoles.Dispose();
        _wsSync.Dispose();
        _amex.Dispose();
        _hintsBuilder.Dispose();
        _zonemod.Dispose();
        _bossmod.Dispose();
        CommandManager.RemoveHandler(Command);
        GarbageCollection();
    }

    private void OnCommand(string cmd, string args)
    {
        var split = args.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (split.Length == 0)
        {
            OpenConfigUI();
            return;
        }

        switch (split[0].ToUpperInvariant())
        {
            case "CFG":
                foreach (var msg in Service.Config.ConsoleCommand(new ArraySegment<string>(split, 1, split.Length - 1)))
                {
                    Service.ChatGui.Print(msg);
                }
                break;
            case "GC":
                GarbageCollection();
                break;
            case "R":
                HandleReplayCommand(split);
                break;
            case "RESETCOLORS":
                ResetColors();
                break;
            case "RADAR":
                ToggleRadar(split);
                break;
            default:
                if (!_fork.HandleCommand(split))
                {
                    PrintHelp();
                }
                break;
        }
    }

    private static void PrintHelp()
    {
        Service.ChatGui.Print($"[BMC] {Command}: settings | {Command} practice [1-6|stop]: practice mode (5 = every callout type, 6 = typed mechanics) | {Command} calls: list of every callout (turn on/off, what to do) | {Command} callout test: one callout of each colour | {Command} skill test: preview the cooldown suggestion line | {Command} preset [list|save|load] <name> | {Command} radar [on|off|reset] | {Command} r [on|off]: replays | {Command} resetcolors");
    }

    private void HandleReplayCommand(string[] messageData)
    {
        if (messageData.Length == 1)
        {
            _wndReplay.SetVisible(!_wndReplay.IsOpen);
            return;
        }
        switch (messageData[1].ToUpperInvariant())
        {
            case "ON":
                _wndReplay.StartRecording("", true);
                break;
            case "OFF":
                _wndReplay.StopRecording();
                break;
            default:
                Service.ChatGui.Print($"[BMC] Unknown replay command: {messageData[1]}");
                break;
        }
    }

    private static void ResetColors()
    {
        var defaultConfig = ColorConfig.DefaultConfig;
        var currentConfig = Service.Config.Get<ColorConfig>();
        foreach (var field in GeneratedConfigMetadata.Get<ColorConfig>().Fields)
        {
            var value = field.Getter(defaultConfig);
            if (value is Color or Color[])
            {
                field.Setter(currentConfig, value);
            }
        }
        currentConfig.Modified.Fire();
        Service.Log("Colors have been reset to default values.");
    }

    private void OpenConfigUI(string showTab = "")
    {
        if (RebornUI.MaterialUI.OpenSettings(showTab))
        {
            return;
        }
        _configUI.ShowTab(showTab);
        _ = new UISimpleWindow("BossModCalls", _configUI.Draw, true, new(300, 300));
    }

    private void DrawUI()
    {
        var tsStart = DateTime.Now;

        Camera.Instance?.Update();
        _wsSync.Update(_prevUpdateTime);
        _partyRoles.Update();
        _bossmod.Update();
        _zonemod.ActiveModule?.Update();
        // hints are pure data here (where not to stand, safe spots); nothing executes them
        _hintsBuilder.Update(_hints, PartyState.PlayerSlot, false);
        _fork.Update();

        var uiHidden = Service.GameGui.GameUiHidden || Service.Condition[ConditionFlag.OccupiedInCutSceneEvent] || Service.Condition[ConditionFlag.WatchingCutscene78] || Service.Condition[ConditionFlag.WatchingCutscene];
        UpdateScreenRiskBorder(uiHidden);
        if (!uiHidden)
        {
            Service.WindowSystem?.Draw();
            _fork.DrawOverlay();
        }

        Camera.Instance?.DrawWorldPrimitives();
        _prevUpdateTime = DateTime.Now - tsStart;
    }

    private void UpdateScreenRiskBorder(bool uiHidden)
    {
        var config = BossModuleManager.Config;
        var module = _bossmod.ActiveModule;
        var pc = _ws.Party[PartyState.PlayerSlot];
        var enabled = config.ShowScreenRiskBorder && !uiHidden && module != null && pc != null && !pc.IsDead;
        var haveRisks = enabled && config.ScreenRiskBorderIntensity > 0f && module!.HasRiskHintsForPlayer(PartyState.PlayerSlot, pc!);
        Camera.Instance?.UpdateScreenRiskBorder(enabled, haveRisks, Colors.Enemy, config.ScreenRiskBorderIntensity);
    }

    public static void GarbageCollection()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    private static void ToggleRadar(string[] messageData)
    {
        var config = MiniArena.Config;
        if (messageData.Length == 1)
        {
            config.EnableRadar = !config.EnableRadar;
        }
        else
        {
            switch (messageData[1].ToUpperInvariant())
            {
                case "ON":
                    config.EnableRadar = true;
                    break;
                case "OFF":
                    config.EnableRadar = false;
                    break;
                case "RESET":
                    Service.BossModWindow?.RecenterWindow();
                    break;
                default:
                    Service.ChatGui.Print($"[BMC] Unknown radar command: {messageData[1]}");
                    return;
            }
        }
        config.Modified.Fire();
        Service.Log($"Radar is now {(config.EnableRadar ? "enabled" : "disabled")}");
    }
}
