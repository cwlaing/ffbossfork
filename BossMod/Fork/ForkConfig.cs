namespace BossMod.Fork;

// Colours are ABGR (0xAABBGGRR), same as the rest of BossMod.

[ConfigDisplay(Name = "AoE timing colours", Order = -20)]
public sealed class AoeTimingConfig : ConfigNode
{
    [PropertyDisplay("Colour AoEs by time left", tooltip: "Each AoE changes colour as its timer runs down. Only affects AoEs whose module didn't pick a special colour.")]
    public bool Enabled = true;

    [PropertyDisplay("Also recolour AoEs a module marked as 'next'", tooltip: "Many modules paint the next AoE in the danger colour. With this on, those follow the timer colours too, so every AoE uses the same scheme.", depends: nameof(Enabled))]
    public bool RecolourModuleHighlights = true;

    [PropertyDisplay("Smooth fade instead of steps", tooltip: "Blend gradually between the colours instead of jumping at each threshold.", depends: nameof(Enabled))]
    public bool SmoothFade = false;

    [PropertyDisplay("Flash just before impact", depends: nameof(Enabled))]
    public bool FlashBeforeImpact = true;

    [PropertyDisplay("Flash window (seconds before impact)", depends: nameof(FlashBeforeImpact))]
    [PropertySlider(0.1f, 2f, Speed = 0.01f)]
    public float FlashWindow = 0.6f;

    [PropertyDisplay("Far: more than this many seconds = faint grey outline", depends: nameof(Enabled))]
    [PropertySlider(1f, 20f, Speed = 0.05f)]
    public float FarThreshold = 6f;

    [PropertyDisplay("Warning: yellow until this many seconds, then orange", depends: nameof(Enabled))]
    [PropertySlider(0.5f, 20f, Speed = 0.05f)]
    public float SoonThreshold = 4f;

    [PropertyDisplay("Imminent: red under this many seconds", depends: nameof(Enabled))]
    [PropertySlider(0.2f, 20f, Speed = 0.05f)]
    public float ImminentThreshold = 2f;

    [PropertyDisplay("Colour: far (outline)")]
    public Color ColorFar = new(0x90B0B0B0);

    [PropertyDisplay("Colour: warning (yellow)")]
    public Color ColorWarning = new(0x7000FFFF);

    [PropertyDisplay("Colour: soon (orange)")]
    public Color ColorSoon = new(0x80008CFF);

    [PropertyDisplay("Colour: imminent (red)")]
    public Color ColorImminent = new(0x900000FF);

    [PropertyDisplay("Colour: flash")]
    public Color ColorFlash = new(0xC0FFFFFF);

    [PropertyDisplay("Colour: AoE with unknown timing", tooltip: "Used when a module doesn't say when the AoE hits.")]
    public Color ColorUnknown = new(0x80008080);
}

[ConfigDisplay(Name = "Where to go", Order = -19)]
public sealed class SafeGroundConfig : ConfigNode
{
    [PropertyDisplay("Show safe ground (green)", tooltip: "Ground the next wave of AoEs won't touch.")]
    public bool ShowSafeGround = true;

    [PropertyDisplay("Show best ground (bright green)", tooltip: "Ground that also stays safe through the following two waves.")]
    public bool ShowBestGround = true;

    [PropertyDisplay("Show arrow to the nearest best spot")]
    public bool ShowArrow = true;

    [PropertyDisplay("Only when I'm standing in danger", tooltip: "Hide the arrow while you're already somewhere safe.", depends: nameof(ShowArrow))]
    public bool ArrowOnlyWhenUnsafe = false;

    [PropertyDisplay("Also draw a big arrow on the floor in the game world", tooltip: "Works even if the radar isn't projected into the world.", depends: nameof(ShowArrow))]
    public bool WorldArrow = true;

    [PropertyDisplay("Arrow thickness", depends: nameof(ShowArrow))]
    [PropertySlider(1f, 12f, Speed = 0.1f)]
    public float ArrowThickness = 5f;

    [PropertyDisplay("Grid size (yalms)", tooltip: "Smaller is more precise but costs more CPU. 1.0 is a good default.")]
    [PropertySlider(0.5f, 3f, Speed = 0.05f)]
    public float GridStep = 1f;

    [PropertyDisplay("Search radius around me (yalms)")]
    [PropertySlider(5f, 40f, Speed = 0.1f)]
    public float SearchRadius = 25f;

    [PropertyDisplay("AoEs within this many seconds of each other count as one wave")]
    [PropertySlider(0.1f, 3f, Speed = 0.01f)]
    public float WaveGap = 0.8f;

    [PropertyDisplay("Ignore AoEs further away than this (seconds)", tooltip: "Waves that resolve later than this aren't used for green ground.")]
    [PropertySlider(3f, 30f, Speed = 0.1f)]
    public float Horizon = 12f;

    [PropertyDisplay("Colour: safe ground")]
    public Color ColorSafe = new(0x3000C000);

    [PropertyDisplay("Colour: best ground")]
    public Color ColorBest = new(0x6040FF40);

    [PropertyDisplay("Colour: arrow")]
    public Color ColorArrow = new(0xFF40FF40);
}

[ConfigDisplay(Name = "Callouts", Order = -18)]
public sealed class CalloutConfig : ConfigNode
{
    [PropertyDisplay("Show big callouts in the middle of the screen")]
    public bool Enabled = true;

    [PropertyDisplay("Text size", depends: nameof(Enabled))]
    [PropertySlider(20f, 200f, Speed = 0.5f)]
    public float FontSize = 64f;

    [PropertyDisplay("Horizontal position (0 = left, 1 = right)", depends: nameof(Enabled))]
    [PropertySlider(0f, 1f, Speed = 0.005f)]
    public float PositionX = 0.5f;

    [PropertyDisplay("Vertical position (0 = top, 1 = bottom)", depends: nameof(Enabled))]
    [PropertySlider(0f, 1f, Speed = 0.005f)]
    public float PositionY = 0.3f;

    [PropertyDisplay("Keep a callout on screen for at least (seconds)", depends: nameof(Enabled))]
    [PropertySlider(0.5f, 5f, Speed = 0.05f)]
    public float MinDisplayTime = 1.5f;

    [PropertyDisplay("Show countdown under the callout", depends: nameof(Enabled))]
    public bool ShowCountdown = true;

    [PropertyDisplay("Colour: move / get out")]
    public Color ColorMove = new(0xFF3C3CFF);

    [PropertyDisplay("Colour: stack / pile in")]
    public Color ColorStack = new(0xFF50E650);

    [PropertyDisplay("Colour: spread")]
    public Color ColorSpread = new(0xFF00D7FF);

    [PropertyDisplay("Colour: look away / special")]
    public Color ColorSpecial = new(0xFFFF78C8);

    public Color ColorFor(CalloutKind kind) => kind switch
    {
        CalloutKind.Stack => ColorStack,
        CalloutKind.Spread => ColorSpread,
        CalloutKind.Special => ColorSpecial,
        _ => ColorMove,
    };

    [PropertyDisplay("Say which way to go (GO BEHIND / GO TO SIDES / GET IN / GET OUT)", tooltip: "When you're standing in something, look at where the nearest safe ground is compared to the boss and say that, like Cactbot does. Off = always just GET OUT.", separator: true, depends: nameof(Enabled))]
    public bool DirectionWords = true;

    [PropertyDisplay("Esuna callout when a party member gets a debuff you can cleanse", tooltip: "Shows ESUNA: NAME. Only on jobs that can cleanse (healers, and Bard's Warden's Paean).", depends: nameof(Enabled))]
    public bool EsunaCallout = true;

    [PropertyDisplay("Also when the debuff is on me", depends: nameof(EsunaCallout))]
    public bool EsunaOnSelf = true;

    [PropertyDisplay("Show a 'next up' line (e.g. Raidwide 8s  ·  Stack 14s)", tooltip: "The next mechanics from the fight's timeline, under the big callout. Only fights with a timeline have this.", separator: true)]
    public bool ShowNextUp = true;

    [PropertyDisplay("Next up: how many mechanics", depends: nameof(ShowNextUp))]
    [PropertySlider(1, 5)]
    public int NextUpCount = 2;

    [PropertyDisplay("Next up: only mechanics within (seconds)", depends: nameof(ShowNextUp))]
    [PropertySlider(5f, 60f, Speed = 0.5f)]
    public float NextUpWindow = 20f;

    [PropertyDisplay("Next up: text size", depends: nameof(ShowNextUp))]
    [PropertySlider(12f, 100f, Speed = 0.5f)]
    public float NextUpFontSize = 28f;

    [PropertyDisplay("Next up: vertical position (0 = top, 1 = bottom)", depends: nameof(ShowNextUp))]
    [PropertySlider(0f, 1f, Speed = 0.005f)]
    public float NextUpPositionY = 0.42f;

    [PropertyDisplay("Next up: colour", depends: nameof(ShowNextUp))]
    public Color NextUpColor = new(0xFFE0E0E0);

    public enum SoundMode
    {
        [PropertyDisplay("Off")]
        Off,
        [PropertyDisplay("Alert sound (different per colour)")]
        Chime,
        [PropertyDisplay("Spoken words")]
        Voice,
    }

    [PropertyDisplay("Extra callouts from a built-in list", tooltip: "Call raidwides, tankbusters, spreads, stacks, knockbacks, look-aways, towers and in/out/behind from a built-in list of boss abilities (taken from Cactbot's trigger IDs). Used for fights BossMod doesn't cover, and for the calls an audit found BossMod's own fight module misses. No AoE drawing or safe ground for these, just the text and sound.", depends: nameof(Enabled))]
    public FallbackMode FallbackCallouts = FallbackMode.WhenNoModule;

    public enum FallbackMode
    {
        [PropertyDisplay("Off")]
        Off,
        [PropertyDisplay("Fights without a BossMod module, plus calls a module is known to miss")]
        WhenNoModule,
        [PropertyDisplay("Always, also on top of BossMod fight modules (more calls, may double up)")]
        Always,
    }

    [PropertyDisplay("Call tankbusters on other players too", tooltip: "Handy as a healer: TANKBUSTER shows whoever it's on, so you can get a shield or mitigation ready.", depends: nameof(Enabled))]
    public bool TankbustersOnOthers = true;

    [PropertyDisplay("Call RAIDWIDE for", tooltip: "Raidwides hit everyone and you can't dodge them, so the call is mostly for healers and tanks (mitigation and shields). DPS can turn it on too.", depends: nameof(Enabled))]
    public RaidwideMode RaidwideCalls = RaidwideMode.HealersAndTanks;

    public enum RaidwideMode
    {
        [PropertyDisplay("Healers and tanks")]
        HealersAndTanks,
        [PropertyDisplay("Everyone")]
        Everyone,
        [PropertyDisplay("Nobody")]
        Off,
    }

    [PropertyDisplay("Suggest my job's big cooldowns (White Mage for now)", tooltip: "A second line right under the big callout, with the skill's icon: LITURGY OF THE BELL before multi-hit raidwides, TEMPERANCE before big ones, AQUAVEIL ON NAME before a tankbuster, BENEDICTION when someone is about to die. Only skills that are ready and that your level has.", separator: true, depends: nameof(Enabled))]
    public bool SkillSuggestions = true;

    [PropertyDisplay("Also suggest emergency heals (Benediction, Tetragrammaton)", depends: nameof(SkillSuggestions))]
    public bool SkillSuggestionEmergency = true;

    [PropertyDisplay("Show the skill's icon", depends: nameof(SkillSuggestions))]
    public bool SkillSuggestionIcon = true;

    [PropertyDisplay("Skill suggestion size (times the callout size)", depends: nameof(SkillSuggestions))]
    [PropertySlider(0.2f, 1.2f, Speed = 0.01f)]
    public float SkillSuggestionSize = 0.75f;

    [PropertyDisplay("Warn about STOP EVERYTHING / DON'T MOVE / MOVE debuffs this early (seconds)", tooltip: "Pyretic, acceleration bombs, freezing and the like. The callout shows this long before the debuff goes off, with a countdown, and stays up while it's active.", depends: nameof(Enabled))]
    [PropertySlider(1, 15, Speed = 0.1f)]
    public float StopMoveWarnSeconds = 6;

    [PropertyDisplay("Tick for the last 3 seconds of STOP / MOVE countdowns", depends: nameof(Enabled))]
    public bool StopMoveTicks = true;

    [PropertyDisplay("Mechanic timer: hide the 'Enrage in 9999s' placeholder and far-off mechanics", tooltip: "The 'Cur: ... in Ns' line in the hints window. Fights without a real timeline only have a fake 'Enrage' timer; that is always hidden while this is on.", separator: true)]
    public bool HideFarTimers = true;

    [PropertyDisplay("Only show the mechanic timer when the next mechanic is within (seconds)", depends: nameof(HideFarTimers))]
    [PropertySlider(5f, 120f, Speed = 0.5f)]
    public float FarTimerSeconds = 30f;

    [PropertyDisplay("Sound when a callout appears", tooltip: "Alert sound: three fast beeps = move, low rising = stack, high falling = spread, up-and-back = look away / knockback / tankbuster, low buzz = you got hit.\nSpoken words: short pre-recorded clips (the plugin's Voice folder); callouts without a clip use the alert sound.\nBoth use an old Windows sound call that works under Wine without a speech engine.", separator: true)]
    public SoundMode Sound = SoundMode.Chime;

    [PropertyDisplay("Volume")]
    [PropertySlider(0, 100)]
    public int VoiceVolume = 80;
}

// FORK: which settings pages to add, and which leftover upstream settings to hide
internal static class ForkSettingsPages
{
    public static void Add(Action<Type, string> addNodePage, string section)
    {
        addNodePage(typeof(AoeTimingConfig), section);
        addNodePage(typeof(SafeGroundConfig), section);
        addNodePage(typeof(CalloutConfig), section);
        addNodePage(typeof(CalloutStyleConfig), section);
        addNodePage(typeof(PresetConfig), section);
    }
}

internal static class ForkSettingsFilter
{
    // upstream settings that only matter for automation we removed
    private static readonly HashSet<(Type, string)> _hiddenFields =
    [
        (typeof(BossModuleConfig), nameof(BossModuleConfig.AllowAutomaticActions)),
        (typeof(ZoneModuleConfig), nameof(ZoneModuleConfig.EnableQuestBattles)),
        (typeof(ZoneModuleConfig), nameof(ZoneModuleConfig.UseDash)),
    ];

    // whole upstream settings pages for automation; kept as code only because other kept code reads them
    private static readonly HashSet<Type> _hiddenNodes =
    [
        typeof(Autorotation.AutorotationConfig),
        typeof(ClassShared.SharedActionsConfig),
    ];

    public static ConfigFieldMetadata[] Visible(Type type, ConfigFieldMetadata[] fields)
    {
        var any = false;
        foreach (var f in fields)
        {
            any |= _hiddenFields.Contains((type, f.Name));
        }
        return any ? [.. fields.Where(f => !_hiddenFields.Contains((type, f.Name)))] : fields;
    }

    public static bool ShowNode(ConfigNode? node)
    {
        if (node == null)
        {
            return true;
        }
        var type = node.GetType();
        return !_hiddenNodes.Contains(type) && GeneratedConfigMetadata.Get(type).DisplayFields.Length > 0;
    }
}

// FORK: hook for StateMachine.Draw (the hints window's mechanic timer line)
internal static class ForkTimerLine
{
    private static CalloutConfig? _config;

    public static bool Show(float duration, float timeLeft)
    {
        _config ??= Service.Config.Get<CalloutConfig>();
        return !_config.HideFarTimers || TimerFilter.ShouldShow(duration, timeLeft, true, _config.FarTimerSeconds);
    }
}
