using BossMod.Autorotation;
using Dalamud.Interface;
using Dalamud.Plugin;
using RebornMaterial;
using System.IO;

namespace BossMod.RebornUI;

internal static class MaterialUI
{
    private static IDalamudPluginInterface? _dalamud;
    private static SettingsWindow? _settings;
    private static readonly List<FoldHost> _folds = [];
    private static bool _frameFailed;

    public static void Start(IDalamudPluginInterface dalamud, WorldState ws, RotationDatabase rotationDB, DirectoryInfo replayDir) // FORK: no autorotation / AI windows
    {
        try
        {
            StartCore(dalamud, ws, rotationDB, replayDir);
        }
        catch (Exception ex)
        {
            Service.Logger.Error(ex, "[RebornUI] Failed to start; using the classic interface instead");
            Stop();
        }
    }

    private static void StartCore(IDalamudPluginInterface dalamud, WorldState ws, RotationDatabase rotationDB, DirectoryInfo replayDir)
    {
        M3.ElementBaseline = 0.75f;
        M3.Initialize(dalamud, Service.Config.Get<InterfaceConfig>());
        _dalamud = dalamud;

        dalamud.UiBuilder.Draw += BeginFrame;

        _settings = new(Service.Config, ws, replayDir, rotationDB);

        // FORK: "Autorotation" and "Automovement" fold windows removed
    }

    public static bool OpenSettings(string page = "")
    {
        if (_settings == null)
        {
            return false;
        }

        _settings.Open(SettingsWindow.PageForClassicTab(page));
        return true;
    }

    public static bool OpenEncounterSettings(BossModuleRegistry.Info info, WorldState ws)
    {
        if (_settings == null)
        {
            return false;
        }

        _ = new EncounterSettingsWindow(info, ws);
        return true;
    }

    public static void Stop()
    {
        if (_dalamud == null)
        {
            return;
        }

        _dalamud.UiBuilder.Draw -= BeginFrame;
        foreach (var fold in _folds)
        {
            Try(fold.Dispose);
        }
        _folds.Clear();
        if (_settings != null)
        {
            Try(_settings.Dispose);
            _settings = null;
        }
        Try(M3.Dispose);
        RebornFoldWindow.ResetLogoCache();
        ModuleViewer.ResetIconCache();
        _dalamud = null;
        _frameFailed = false;
    }

    private static void Try(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Service.Logger.Error(ex, "[RebornUI] Cleanup failed");
        }
    }

    private static void BeginFrame()
    {
        if (_frameFailed)
        {
            return;
        }

        try
        {
            M3.BeginFrame();
        }
        catch (Exception ex)
        {
            _frameFailed = true;
            Service.Logger.Error(ex, "[RebornUI] Per-frame update failed; it's off until the plugin reloads");
        }
    }

    // FORK: RotationStatus / AIStatus removed
}
