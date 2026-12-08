using Dalamud.Bindings.ImGui;

namespace BossMod.Fork;

// FORK: starts/stops practice drills and reports the result in chat.
public sealed class PracticeController(WorldState ws, BossModuleManager bossmod, CalloutOverlay callouts)
{
    private PracticeModule? _current;

    public bool Running => _current != null;

    public string Start(int scenario)
    {
        if (scenario < 1 || scenario >= PracticeScenarios.Names.Length)
        {
            return "Practice drills: 1 = circle waves, 2 = line + donut then cones, 3 = full cover, 4 = callouts only, 5 = every callout type (stand still), 6 = follow the calls (boss cleaves). /bmc practice stop ends one.";
        }
        var pc = ws.Party.Player();
        if (pc == null)
        {
            return "Can't start practice: no player.";
        }
        if (bossmod.ActiveModule is { } m && m is not PracticeModule && m.StateMachine.ActiveState != null)
        {
            return "Can't start practice during a real fight.";
        }
        Stop(silent: true);
        callouts.ClearInjected();
        _current = new PracticeModule(ws, scenario, pc.Position, callouts);
        bossmod.LoadedModules.Add(_current);
        bossmod.ActiveModule = _current;
        return $"Practice {scenario}: {PracticeScenarios.Names[scenario]}. Stand still to start, dodge when the shapes turn red.";
    }

    public string Stop(bool silent = false)
    {
        if (_current == null)
        {
            return silent ? "" : "No practice running.";
        }
        var msg = Summary(_current, true);
        _current.Finish();
        _current = null;
        callouts.ClearInjected();
        return msg;
    }

    // call every frame: notices when the drill ended by itself (or the module got unloaded by a zone change)
    public string? Update()
    {
        if (_current == null)
        {
            return null;
        }
        if (_current.Finished || !bossmod.LoadedModules.Contains(_current))
        {
            var msg = Summary(_current, false);
            _current.Finish();
            _current = null;
            return msg;
        }
        return null;
    }

    private static string Summary(PracticeModule m, bool stopped)
    {
        if (m.Scenario is 4 or 5)
        {
            return stopped ? "Practice stopped." : "Practice 4 done.";
        }
        var w = m.Waves;
        var verdict = w.Hits == 0 ? "clean!" : $"hit {w.Hits} time{(w.Hits == 1 ? "" : "s")}";
        return $"Practice {m.Scenario} {(stopped ? "stopped" : "done")}: {w.Waves} wave{(w.Waves == 1 ? "" : "s")}, {verdict}";
    }

    // small status line at the top of the screen while a drill runs
    public void Draw()
    {
        if (_current == null)
        {
            return;
        }
        var w = _current.Waves;
        var text = _current.Scenario is 4 or 5
            ? $"PRACTICE {_current.Scenario}: {PracticeScenarios.Names[_current.Scenario]}"
            : $"PRACTICE {_current.Scenario}: {PracticeScenarios.Names[_current.Scenario]}   waves {w.Waves}   hits {w.Hits}";
        var dl = ImGui.GetForegroundDrawList();
        var font = ImGui.GetFont();
        const float size = 24f;
        var sz = ImGui.CalcTextSizeA(font, size, float.MaxValue, float.MaxValue, text, out _);
        var pos = new Vector2((ImGui.GetIO().DisplaySize.X - sz.X) * 0.5f, 40f);
        dl.AddRectFilled(pos - new Vector2(8, 4), pos + sz + new Vector2(8, 4), 0xA0000000, 6f);
        dl.AddText(font, size, pos, 0xFFFFFFFF, text);

        var y = pos.Y + sz.Y + 14f;

        // what drill 5 is testing right now
        if (_current.CaptionAt(ws.CurrentTime) is { } caption)
        {
            y = DrawBox(dl, font, 30f, y, caption, 0xFF80FFFF) + 12f;
        }

        // practice only: what to do for the callout on screen, so you learn it before a real fight
        if (callouts.Current is { } c && CalloutCatalog.Get(c.Id) is { } info && c.Id != CalloutId.Custom)
        {
            DrawBox(dl, font, 24f, y, "What to do: " + string.Join("\n", CalloutCatalog.Wrap(info.WhatToDo, 70)), 0xFFFFFFFF);
        }
    }

    // text block centred horizontally on a dark box; returns the bottom y
    private static float DrawBox(ImDrawListPtr dl, ImFontPtr font, float size, float top, string text, uint color)
    {
        var tsz = ImGui.CalcTextSizeA(font, size, float.MaxValue, float.MaxValue, text, out _);
        var tpos = new Vector2((ImGui.GetIO().DisplaySize.X - tsz.X) * 0.5f, top);
        dl.AddRectFilled(tpos - new Vector2(10, 5), tpos + tsz + new Vector2(10, 5), 0xC0000000, 6f);
        dl.AddText(font, size, tpos, color, text);
        return tpos.Y + tsz.Y + 5f;
    }
}
