using Dalamud.Bindings.ImGui;

namespace BossMod.Fork;

// FORK: big Cactbot-style text in the middle of the screen ("GET OUT", "STACK", "LOOK AWAY"...).
// Reads the live boss module (the same one the radar draws) and the AI hints computed for the player; never IINACT/ACT.
// Practice mode and "/bmc callout test" feed extra signals through Inject().
public sealed class CalloutOverlay : IDisposable
{
    private readonly CalloutConfig _config = Service.Config.Get<CalloutConfig>();
    private readonly CalloutStyleConfig _styles = Service.Config.Get<CalloutStyleConfig>();
    private string _nextUp = "";
    private readonly CalloutTracker _tracker = new();
    private readonly VoicePlayer _voice;
    private readonly Dictionary<ChimeTone, byte[]> _chimes = [];
    private readonly List<(CalloutSignal Signal, DateTime Start, DateTime Expire)> _injected = [];
    private readonly List<CalloutSignal> _signals = [];
    private readonly BossComponent.TextHints _hintScratch = [];
    private DateTime _now;
    private int _lastTick; // stop/move countdown: last whole second we ticked
    private SkillSuggestion? _advice; // job cooldown suggestion, drawn under the big callout
    private readonly List<IncomingHit> _hits = [];
    private readonly List<PartyHp> _party = [];

    // how far ahead we start calling things out; anything later is ignored
    private const double LookAheadSeconds = 6;

    public CalloutOverlay(string pluginDir)
    {
        _voice = new(pluginDir);
        _tracker.Started += OnStarted;
        CalloutStyleConfig.TestCallout = id => Inject(new(id, null, id switch
        {
            CalloutId.Esuna => "ESUNA: TEST",
            CalloutId.Custom => "OTHER TEXT",
            _ => null,
        }), _now, 2.5);
    }

    public void Dispose() => _voice.Dispose();

    public Callout? Current => _tracker.Current;

    // shows a signal for `seconds` (used by practice mode and the test command)
    public void Inject(CalloutSignal signal, DateTime now, double seconds, double delay = 0) => _injected.Add((signal, now.AddSeconds(delay), now.AddSeconds(delay + seconds)));

    public void ClearInjected() => _injected.Clear();

    public void Update(WorldState ws, BossModule? module, AIHints hints)
    {
        _now = ws.CurrentTime;
        _signals.Clear();
        _injected.RemoveAll(i => i.Expire <= _now);
        foreach (var (s, start, expire) in _injected)
        {
            if (start > _now)
            {
                continue;
            }
            // injected signals count down to their own expiry unless they carry their own timing
            _signals.Add(s with { SecondsLeft = s.SecondsLeft ?? (expire - _now).TotalSeconds });
        }

        var pc = ws.Party.Player();
        if (_config.Enabled && module != null && pc != null && !pc.IsDead)
        {
            try
            {
                Gather(module, hints, pc);
            }
            catch (Exception ex)
            {
                Service.Logger.Warning($"[Fork] callouts: {ex.Message}"); // a buggy module shouldn't break the overlay
            }
        }

        if (_config.Enabled && pc != null && !pc.IsDead && _config.EsunaCallout)
        {
            GatherEsuna(ws, pc);
        }
        _nextUp = _config.ShowNextUp && module?.StateMachine.ActivePhase != null ? BuildNextUp(module.StateMachine) : "";

        // job cooldown suggestion: worked out before RAIDWIDE is dropped for roles that don't want it
        _advice = null;
        if (_config.Enabled && _config.SkillSuggestions && pc != null && !pc.IsDead && pc.Class == Class.WHM)
        {
            try
            {
                _advice = BuildAdvice(ws, hints, pc);
            }
            catch (Exception ex)
            {
                Service.Logger.Warning($"[Fork] skill suggestion: {ex.Message}");
            }
        }
        _skillTests.RemoveAll(x => x.End <= _now);
        if (_advice == null && _config.Enabled)
        {
            foreach (var (adv, start, end) in _skillTests)
            {
                if (start <= _now)
                {
                    _advice = adv with { SecondsLeft = (end - _now).TotalSeconds };
                    break;
                }
            }
        }

        if (pc == null || !RaidwideWanted(pc))
        {
            _signals.RemoveAll(s => s.Id == CalloutId.Raidwide);
        }
        _signals.RemoveAll(s => !_styles.For(s.Id).Show);
        var wanted = _config.Enabled ? CalloutLogic.Pick(_signals) : null;
        _tracker.Update(wanted, (_now - DateTime.UnixEpoch).TotalSeconds, _config.MinDisplayTime);

        // 3-2-1 ticks under STOP EVERYTHING / DON'T MOVE / MOVE
        if (_tracker.Current is { } cur && StayMoveLogic.IsStayMove(cur.Id) && _config.StopMoveTicks && StayMoveLogic.Tick(cur.SecondsLeft, ref _lastTick) > 0)
        {
            PlayTone(ChimeTone.Tick, cur.Id);
        }
    }

    private bool RaidwideWanted(Actor pc) => _config.RaidwideCalls switch
    {
        CalloutConfig.RaidwideMode.Everyone => true,
        CalloutConfig.RaidwideMode.HealersAndTanks => pc.Role is Role.Healer or Role.Tank,
        _ => false,
    };

    private SkillSuggestion? BuildAdvice(WorldState ws, AIHints hints, Actor pc)
    {
        // what the boss is casting, from the fight data: big, bleed, several hits, and when the next big one comes
        int multi = 1;
        bool big = false, bleed = false, hp1 = false;
        float nextBig = 0;
        double? castLeft = null;
        foreach (var a in ws.Actors)
        {
            if (a.IsAlly || a.CastInfo is not { } ci)
            {
                continue;
            }
            if (SkillAdvice.MultiHitCasts.TryGetValue(ci.Action.ID, out var n))
            {
                multi = Math.Max(multi, n);
            }
            if (RaidwideProfile.Find(ci.Action.ID) is { } p)
            {
                multi = Math.Max(multi, p.Hits);
                big |= p.Big;
                hp1 |= p.HpTo1;
                bleed |= p.Bleed;
                if (p.NextBigIn > 0 && (nextBig == 0 || p.NextBigIn < nextBig))
                {
                    nextBig = p.NextBigIn;
                }
                var left = (double)ci.NPCRemainingTime;
                castLeft = castLeft is { } c ? Math.Min(c, left) : left;
            }
        }

        _hits.Clear();
        // raidwides from every source (module, timeline, built-in list) are already in the signals
        foreach (var s in _signals)
        {
            if (s.Id == CalloutId.Raidwide && s.SecondsLeft is { } t)
            {
                _hits.Add(new(IncomingKind.Raidwide, t, Hits: multi, Big: big, Bleed: bleed, NextBigIn: nextBig, HpTo1: hp1));
            }
        }
        // a raidwide cast nothing else warned about
        if (castLeft is { } cl && !_hits.Any(h => h.Kind == IncomingKind.Raidwide))
        {
            _hits.Add(new(IncomingKind.Raidwide, cl, Hits: multi, Big: big, Bleed: bleed, NextBigIn: nextBig, HpTo1: hp1));
        }
        // tankbusters with a known target
        foreach (var p in hints.PredictedDamage)
        {
            if (p.Type != AIHints.PredictedDamageType.Tankbuster || SecondsUntil(p.Activation) is not { } t)
            {
                continue;
            }
            foreach (var (slot, member) in ws.Party.WithSlot())
            {
                if (p.Players[slot])
                {
                    _hits.Add(new(IncomingKind.Tankbuster, t, member.Name, member.InstanceID == pc.InstanceID));
                }
            }
        }

        _party.Clear();
        if (pc.InCombat)
        {
            foreach (var (_, member) in ws.Party.WithSlot())
            {
                if (!member.IsDead && member.HPMP.MaxHP > 0)
                {
                    _party.Add(new(member.Name, member.HPRatio, member.InstanceID == pc.InstanceID));
                }
            }
        }

        bool Ready(uint id)
        {
            var def = ActionDefinitions.Instance[new ActionID(ActionType.Spell, id)];
            return def != null && def.ReadyIn(ws.Client.Cooldowns, ws.Client.DutyActions) <= 0.5f;
        }
        return SkillAdvice.Whm.Advise(_hits, _party, pc.Level, Ready, _config.SkillSuggestionEmergency);
    }

    private double? SecondsUntil(DateTime activation) => activation == default || activation == DateTime.MinValue || activation == DateTime.MaxValue ? null : (activation - _now).TotalSeconds;

    private bool Relevant(double? t) => t is not { } s || s is > -0.5 and < LookAheadSeconds;

    // like Add, but a missing time (DateTime.MaxValue = none coming) means "not now" instead of "unknown"
    private void AddTimed(CalloutId id, DateTime activation)
    {
        if (SecondsUntil(activation) is { } t && Relevant(t))
        {
            _signals.Add(new(id, t));
        }
    }

    private void Add(CalloutId id, DateTime activation)
    {
        var t = SecondsUntil(activation);
        if (Relevant(t))
        {
            _signals.Add(new(id, t));
        }
    }

    private void Gather(BossModule module, AIHints hints, Actor pc)
    {
        var slot = module.WorldState.Party.FindSlot(pc.InstanceID);

        // standing in a forbidden zone that goes off soon
        foreach (var (shape, activation, _) in hints.ForbiddenZones)
        {
            var t = SecondsUntil(activation);
            if (t is { } s && s is > -0.5 and < LookAheadSeconds && shape.Contains(pc.Position))
            {
                _signals.Add(new(_config.DirectionWords ? WhichWay(module, pc) : CalloutId.GetOut, s));
                break; // one GET OUT is enough
            }
        }

        // tankbusters and raidwides the module predicts
        foreach (var p in hints.PredictedDamage)
        {
            if (p.Type == AIHints.PredictedDamageType.Tankbuster && (slot >= 0 && p.Players[slot] || _config.TankbustersOnOthers && p.Players.Any()))
            {
                Add(CalloutId.Tankbuster, p.Activation);
            }
            else if (p.Type == AIHints.PredictedDamageType.Raidwide && p.Players.NumSetBits() > 1)
            {
                Add(CalloutId.Raidwide, p.Activation);
            }
        }

        // fights with a timeline (Savage, Extreme, Ultimate...) mark raidwides and tankbusters on the timeline instead of with a component
        if (module.StateMachine.ActivePhase != null)
        {
            AddTimed(CalloutId.Raidwide, module.StateMachine.NextTransitionWithFlag(StateMachine.StateHint.Raidwide));
            if (_config.TankbustersOnOthers || pc.Role == Role.Tank)
            {
                AddTimed(CalloutId.Tankbuster, module.StateMachine.NextTransitionWithFlag(StateMachine.StateHint.Tankbuster));
            }
        }

        // casts the module wants interrupted, for jobs that have an interrupt (tanks: Interject; Bard/Machinist/Dancer: Head Graze)
        if (CanInterrupt(pc))
        {
            foreach (var e in hints.PotentialTargets)
            {
                if (e.ShouldBeInterrupted && e.Actor.CastInfo is { Interruptible: true } cast && !e.Actor.IsDead && e.Actor.IsTargetable)
                {
                    _signals.Add(new(CalloutId.Interrupt, cast.NPCRemainingTime));
                    break;
                }
            }
        }

        // a priority add the module wants killed first (higher priority than the boss), unless you're already on it
        AIHints.Enemy? kill = null;
        foreach (var e in hints.PotentialTargets)
        {
            if (e.Priority > 0 && e.Actor != module.PrimaryActor && !e.Actor.IsDead && e.Actor.IsTargetable && (kill == null || e.Priority > kill.Priority))
            {
                kill = e;
            }
        }
        if (kill != null && pc.TargetID != kill.Actor.InstanceID)
        {
            _signals.Add(new(CalloutId.KillAdds, null, $"KILL: {CalloutLogic.Shorten(kill.Actor.Name, 18)}"));
        }

        // adds that wipe the party if they live: always called while any are up, even if you're already hitting one
        Actor? mustKill = null;
        var mustKillCount = 0;
        foreach (var a in module.WorldState.Actors)
        {
            if (MustKillAdds.Contains(a.OID) && !a.IsDead && a.IsTargetable && !a.IsAlly)
            {
                mustKill ??= a;
                ++mustKillCount;
            }
        }
        if (mustKill != null)
        {
            _signals.Add(new(CalloutId.KillNow, null, MustKillAdds.Text(mustKill.Name, mustKillCount)));
        }

        var slotOrZero = slot < 0 ? 0 : slot;
        foreach (var c in module.Components)
        {
            // module hint text ("Go behind!", "GTFO from puddle!"), except components we read as typed data below
            if (c is not Components.GenericStackSpread and not Components.GenericGaze and not Components.GenericKnockback and not Components.GenericTowers and not Components.StayMove)
            {
                _hintScratch.Clear();
                c.AddHints(slotOrZero, pc, _hintScratch);
                foreach (var (text, isRisk) in _hintScratch)
                {
                    // the generic "you are standing in an AoE" text: handled by the timed GET OUT check instead
                    if (c is Components.GenericAOEs aoes && text == aoes.WarningText)
                    {
                        continue;
                    }
                    if (CalloutLogic.FromHint(text, isRisk) is { } s)
                    {
                        _signals.Add(s);
                    }
                }
            }

            // cast hints ("Stack together", "Stand still!", "Soak the towers!") show at the top of BossMod's hint window
            // while the boss casts; raidwide/tankbuster/interrupt casts are already read above from the AI hints
            if (c is Components.CastHint { Active: true } ch && ch.Hint.Length > 0 && c is not (Components.RaidwideCast or Components.SingleTargetCast or Components.CastInterruptHint)
                && CalloutLogic.FromHint(ch.Hint, true) is { Id: not (CalloutId.Custom or CalloutId.None) } gs
                && (gs.Id != CalloutId.Tankbuster || _config.TankbustersOnOthers || pc.Role == Role.Tank)
                && (gs.Id != CalloutId.Interrupt || CanInterrupt(pc)))
            {
                _signals.Add(gs with { SecondsLeft = ch.Casters[0].CastInfo?.NPCRemainingTime });
            }

            switch (c)
            {
                case Components.GenericStackSpread ss:
                    foreach (var sp in ss.ActiveSpreads)
                    {
                        if (sp.Target == pc)
                        {
                            Add(CalloutId.Spread, sp.Activation);
                        }
                    }
                    var stacks = ss.ActiveStacks;
                    foreach (var st in stacks)
                    {
                        if (!ss.IsSpreadTarget(pc) && !st.ForbiddenPlayers[slot < 0 ? 0 : slot])
                        {
                            Add(st.Target == pc ? CalloutId.StackOnYou : CalloutId.Stack, st.Activation);
                            break;
                        }
                    }
                    break;
                case Components.GenericGaze gz when slot >= 0:
                    foreach (var eye in gz.ActiveEyes(slot, pc))
                    {
                        Add(eye.Inverted ? CalloutId.LookAt : CalloutId.LookAway, eye.Activation);
                        break;
                    }
                    break;
                case Components.GenericKnockback kb when slot >= 0:
                    foreach (var k in kb.ActiveKnockbacks(slot, pc))
                    {
                        if (!kb.IsImmune(slot, k.Activation))
                        {
                            Add(CalloutId.Knockback, k.Activation);
                            break;
                        }
                    }
                    break;
                // line stacks and other "bait stacks" are baits in code but you stack in them: never AWAY FROM PARTY
                case Components.GenericBaitStack bs:
                    if (slot >= 0 && !bs.ForbiddenPlayers[slot] && bs.ActiveBaits.Count > 0)
                    {
                        var onMe = bs.ActiveBaits.FindIndex(b => b.Target == pc);
                        var bait = bs.ActiveBaits[onMe >= 0 ? onMe : 0];
                        Add(onMe >= 0 ? CalloutId.StackOnYou : CalloutId.Stack, bait.Activation);
                    }
                    break;
                case Components.GenericBaitAway ba:
                    if (slot >= 0 && !ba.ForbiddenPlayers[slot])
                    {
                        foreach (var b in ba.ActiveBaitsOn(pc))
                        {
                            Add(CalloutId.BaitAway, b.Activation);
                            break;
                        }
                    }
                    // baits that only ever land on tanks are tank cleaves/busters, even when the module doesn't flag them as such
                    if (_config.TankbustersOnOthers || pc.Role == Role.Tank)
                    {
                        var baits = ba.ActiveBaits;
                        if (baits.Count > 0 && baits.TrueForAll(b => b.Target.Role == Role.Tank))
                        {
                            Add(CalloutId.Tankbuster, baits[0].Activation);
                        }
                    }
                    break;
                case Components.StayMove sm when slot >= 0:
                    ref readonly var st2 = ref sm.PlayerStates[slot];
                    var need = st2.Requirement switch
                    {
                        Components.StayMove.Requirement.Stay => StayMoveLogic.Need.StopEverything,
                        Components.StayMove.Requirement.Stay2 => StayMoveLogic.Need.DontMove,
                        Components.StayMove.Requirement.Move => StayMoveLogic.Need.Move,
                        _ => StayMoveLogic.Need.None,
                    };
                    var untilActive = st2.Activation == default ? 0 : (st2.Activation - _now).TotalSeconds;
                    double? untilFinish = st2.Finish == default ? null : (st2.Finish - _now).TotalSeconds;
                    if (StayMoveLogic.Signal(need, untilActive, untilFinish, _config.StopMoveWarnSeconds) is { } sig)
                    {
                        _signals.Add(sig);
                    }
                    break;
                case Components.GenericTowers tw:
                    foreach (var tower in tw.Towers)
                    {
                        if (!tower.ForbiddenSoakers[slot < 0 ? 0 : slot])
                        {
                            Add(CalloutId.Tower, tower.Activation);
                            break;
                        }
                    }
                    break;
            }
        }
    }

    private void OnStarted(Callout c)
    {
        _lastTick = c.SecondsLeft is { } t0 && StayMoveLogic.IsStayMove(c.Id) ? (int)Math.Ceiling(t0) : 0;
        var style = _styles.For(c.Id);
        if (c.Id == CalloutId.None || _config.Sound == CalloutConfig.SoundMode.Off || !style.Sound)
        {
            return;
        }
        var volume = _config.VoiceVolume * Math.Clamp(style.Volume, 0, 100) / 100;
        if (_config.Sound == CalloutConfig.SoundMode.Voice && c.Id != CalloutId.Custom && _voice.HasClip(c.Id))
        {
            _voice.Play(c.Id, volume);
            return;
        }
        PlayTone(ChimeSynth.ToneFor(c.Id), c.Id);
    }

    private void PlayTone(ChimeTone tone, CalloutId forId)
    {
        var style = _styles.For(forId);
        if (_config.Sound == CalloutConfig.SoundMode.Off || !style.Sound)
        {
            return;
        }
        if (!_chimes.TryGetValue(tone, out var wav))
        {
            _chimes[tone] = wav = ChimeSynth.Wav(tone);
        }
        _voice.PlayWav(wav, _config.VoiceVolume * Math.Clamp(style.Volume, 0, 100) / 100);
    }

    // GO BEHIND / GO TO SIDES / GET IN / GET OUT, from where the nearest safe ground is compared to the boss
    private static CalloutId WhichWay(BossModule module, Actor pc)
    {
        var boss = module.PrimaryActor;
        if (boss.IsDestroyed || SafeGroundOverlay.Current(module, pc)?.BestTarget is not { } target)
        {
            return CalloutId.GetOut;
        }
        var bossPos = new Vector2(boss.Position.X, boss.Position.Z);
        var facing = boss.Rotation.ToDirection();
        return DirectionLogic.Classify(new(pc.Position.X, pc.Position.Z), new(target.X, target.Y), bossPos, new(facing.X, facing.Z), boss.HitboxRadius);
    }

    private static bool CanCleanse(Actor pc) => pc.Role == Role.Healer || pc.Class == Class.BRD;

    // tanks have Interject; Bard, Machinist and Dancer have Head Graze
    internal static bool CanInterrupt(Actor pc) => pc.Role == Role.Tank || pc.Class.GetClassCategory() == ClassCategory.PhysRanged;

    private void GatherEsuna(WorldState ws, Actor pc)
    {
        if (!CanCleanse(pc))
        {
            return;
        }
        foreach (var member in ws.Party.WithoutSlot(excludeAlliance: true))
        {
            if (member == pc && !_config.EsunaOnSelf || member.IsDead)
            {
                continue;
            }
            foreach (var st in member.Statuses)
            {
                if (st.ID != 0 && Utils.StatusIsRemovable(st.ID))
                {
                    var name = member == pc ? "ME" : member.Name.Split(' ')[0].ToUpperInvariant();
                    _signals.Add(new(CalloutId.Esuna, null, $"ESUNA: {name}"));
                    return; // one at a time
                }
            }
        }
    }

    private static readonly List<(string, double)> _upcoming = [];

    private string BuildNextUp(StateMachine sm)
    {
        _upcoming.Clear();
        var state = sm.ActiveState;
        var t = state != null ? state.Duration - sm.TimeSinceTransition : 0;
        for (var i = 0; state != null && i < 30 && _upcoming.Count < 5; ++i)
        {
            if (state.Duration >= TimerFilter.PlaceholderDuration)
            {
                break;
            }
            if (state.Name.Length > 0)
            {
                _upcoming.Add((state.Name, t));
            }
            state = state.NextStates?.Length == 1 ? state.NextStates[0] : null;
            t += state?.Duration ?? 0;
        }
        return NextUpLogic.Format(_upcoming, _config.NextUpCount, _config.NextUpWindow);
    }

    private Color ColorOf(Callout c)
    {
        var st = _styles.For(c.Id);
        return st.OwnColor ? new(st.Color) : _config.ColorFor(c.Kind);
    }

    public void Draw()
    {
        if (_nextUp.Length > 0 && _config.Enabled)
        {
            var d = ImGui.GetIO().DisplaySize;
            DrawCentered(ImGui.GetForegroundDrawList(), ImGui.GetFont(), _config.NextUpFontSize, new(d.X * _config.PositionX, d.Y * _config.NextUpPositionY), _nextUp, _config.NextUpColor.ABGR);
        }
        if (_advice is { } adv)
        {
            DrawAdvice(adv);
        }
        if (_tracker.Current is not { } c || string.IsNullOrEmpty(c.Text))
        {
            return;
        }
        var dl = ImGui.GetForegroundDrawList();
        var display = ImGui.GetIO().DisplaySize;
        var font = ImGui.GetFont();
        var center = new Vector2(display.X * _config.PositionX, display.Y * _config.PositionY);
        var size = _config.FontSize * _styles.For(c.Id).Size;
        var y = DrawCentered(dl, font, size, center, c.Text, ColorOf(c).ABGR);

        if (_config.ShowCountdown && c.SecondsLeft is { } t && t > 0)
        {
            DrawCentered(dl, font, size * 0.5f, new(center.X, y + size * 0.3f), t.ToString("0.0"), 0xFFFFFFFF);
        }
    }

    // the skill suggestion: its own line at a fixed spot right under the big callout (and its countdown), icon on the left
    private void DrawAdvice(SkillSuggestion adv)
    {
        var dl = ImGui.GetForegroundDrawList();
        var display = ImGui.GetIO().DisplaySize;
        var font = ImGui.GetFont();
        var size = _config.FontSize * _config.SkillSuggestionSize;
        var top = new Vector2(display.X * _config.PositionX, display.Y * _config.PositionY + _config.FontSize * 1.95f + size * 0.45f); // clear of the countdown, panel included
        var text = adv.SecondsLeft is { } t && t > 0 ? $"{adv.Text}  {t:0.0}" : adv.Text;
        const uint color = 0xFFFFD080; // light blue: "do this", apart from the move/stack/spread colours

        var icon = _config.SkillSuggestionIcon ? IconFor(adv.ActionId) : null;
        var textSize = ImGui.CalcTextSizeA(font, size, float.MaxValue, float.MaxValue, text, out _);
        var iconSize = icon != null ? size * 1.5f : 0f;
        var gap = icon != null ? size * 0.35f : 0f;
        var width = iconSize + gap + textSize.X;
        var height = MathF.Max(iconSize, textSize.Y);
        var left = top.X - width * 0.5f;
        var midY = top.Y + textSize.Y * 0.5f;

        // the panel: dark, rounded, outlined in the suggestion colour
        var pad = new Vector2(size * 0.35f, size * 0.2f);
        var panelMin = new Vector2(left, midY - height * 0.5f) - pad;
        var panelMax = new Vector2(left + width, midY + height * 0.5f) + pad;
        var rounding = size * 0.25f;
        dl.AddRectFilled(panelMin, panelMax, 0xB0000000, rounding);
        dl.AddRect(panelMin, panelMax, color, rounding, ImDrawFlags.None, MathF.Max(2f, size / 18f));

        if (icon != null)
        {
            var iconMin = new Vector2(left, midY - iconSize * 0.5f);
            dl.AddImage(icon.Handle, iconMin, iconMin + new Vector2(iconSize));
        }
        DrawCentered(dl, font, size, new(left + iconSize + gap + textSize.X * 0.5f, top.Y), text, color);
    }

    private static Dalamud.Interface.Textures.TextureWraps.IDalamudTextureWrap? IconFor(uint actionId)
    {
        var row = Service.LuminaRow<Lumina.Excel.Sheets.Action>(actionId);
        if (row == null || row.Value.Icon == 0 || !Service.Texture.TryGetFromGameIcon((uint)row.Value.Icon, out var tex))
        {
            return null;
        }
        return tex.GetWrapOrDefault();
    }

    // draws text centred horizontally on `top.X` with its top at `top.Y` and a black outline; returns the bottom y
    private static float DrawCentered(ImDrawListPtr dl, ImFontPtr font, float size, Vector2 top, string text, uint color)
    {
        var sz = ImGui.CalcTextSizeA(font, size, float.MaxValue, float.MaxValue, text, out _);
        var pos = new Vector2(top.X - sz.X * 0.5f, top.Y);
        var outline = Math.Max(2f, size / 24f);
        const uint black = 0xC0000000;
        for (var dx = -1; dx <= 1; ++dx)
        {
            for (var dy = -1; dy <= 1; ++dy)
            {
                if (dx != 0 || dy != 0)
                {
                    dl.AddText(font, size, pos + new Vector2(dx, dy) * outline, black, text);
                }
            }
        }
        dl.AddText(font, size, pos, color, text);
        return pos.Y + sz.Y;
    }

    // "/bmc skill test": the suggestion line under a RAIDWIDE, then under a TANKBUSTER
    private readonly List<(SkillSuggestion Advice, DateTime Start, DateTime End)> _skillTests = [];

    public void RunSkillTest(DateTime now)
    {
        _skillTests.Clear();
        Inject(new(CalloutId.Raidwide, null), now, 4);
        _skillTests.Add((new(SkillAdvice.Whm.LiturgyOfTheBell.ActionId, SkillAdvice.Whm.LiturgyOfTheBell.Name, null), now, now.AddSeconds(4)));
        Inject(new(CalloutId.Tankbuster, null), now, 4, 4.5);
        _skillTests.Add((new(SkillAdvice.Whm.Aquaveil.ActionId, $"{SkillAdvice.Whm.Aquaveil.Name} ON TANK", null), now.AddSeconds(4.5), now.AddSeconds(8.5)));
    }

    // "/bmc callout test": one of each colour, two seconds apart
    public void RunTest(DateTime now)
    {
        CalloutId[] ids = [CalloutId.GetOut, CalloutId.Stack, CalloutId.Spread, CalloutId.LookAway];
        for (var i = 0; i < ids.Length; ++i)
        {
            Inject(new(ids[i], null), now, 2, 2.5 * i);
        }
    }
}
