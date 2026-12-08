// FORK: inert stand-ins for automation types that we deleted (AI/, ActionTweaks/, Framework/RSR.cs, Autorotation/MiscAI).
// Some kept upstream code (action definitions, hint builder, deep-dungeon and quest modules) still *reads* these.
// Keeping tiny stubs here means we don't have to edit those upstream files, which keeps merges easy.
// Every value is fixed at "off / nothing running". None of these have [PropertyDisplay], so none appear in settings.
// If an upstream update references a new member of one of these, add it here with an inert value.

namespace BossMod
{
    public sealed class ActionTweaksConfig : ConfigNode
    {
        public bool RemoveAnimationLockDelay;
        public int AnimationLockDelayMax = 20;
        public bool RemoveCooldownDelay;
        public bool PreventMovingWhileCasting;
        public bool CancelCastOnDeadTarget;
        public float PyreticThreshold;
        public float MisdirectionThreshold = 180f;
        public bool RestoreRotation;
        public bool PreferMouseover;
        public bool SmartTargeting;
        public bool UseManualQueue;
        public bool DashSafety = true;
        public bool DashSafetyExtra = true;
        public bool AutoAutos;
        public bool AutoDismount;
        public bool PreventForbiddenTargets = true;
        public bool ActivateAnticheat = true;
    }

    // per-job settings for the deleted action tweaks; only read by action definitions
    public sealed class PCTConfig : ConfigNode { public bool AlignDashToCamera; }
    public sealed class SCHConfig : ConfigNode { public bool ForbidEarlyBroil = true; }
    public sealed class WHMConfig : ConfigNode { public bool AlignDashToCamera; }
    public sealed class RPRConfig : ConfigNode { public bool ForbidEarlyHarpe = true; public bool AlignDashToCamera; }
    public sealed class DNCConfig : ConfigNode { public bool AlignDashToCamera; }
    public sealed class GNBConfig : ConfigNode { public bool ForbidEarlyLightningShot = true; }
    public sealed class WARConfig : ConfigNode { public bool HolmgangSelf = true; public bool ForbidEarlyTomahawk = true; }
    public sealed class DRGConfig : ConfigNode
    {
        public enum ElusiveJumpBehavior : uint { Default, CharacterForward, CameraForward, CameraBackward }
        public ElusiveJumpBehavior ElusiveJump = ElusiveJumpBehavior.Default;
    }
    public sealed class PLDConfig : ConfigNode
    {
        public enum WingsBehavior : uint { Default, CharacterForward, CameraBackward, CameraForward }
        public bool ForbidEarlyHolySpirit = true;
        public bool ForbidEarlyShieldLob = true;
        public WingsBehavior Wings = WingsBehavior.Default;
    }

    // Rotation Solver Reborn integration removed: we never talk to other plugins
    public sealed class RotationSolverRebornModule
    {
        public enum SpecialCommandType : byte { EndSpecial, HealArea, HealSingle, DefenseArea, DefenseSingle, DispelStancePositional, RaiseShirk, MoveForward, MoveBack, AntiKnockback, Burst, Speed, LimitBreak, NoCasting }
        public bool IsInstalled => false;
        public bool IsAutorotationActive => false;
        public Positional DesiredPositional => Positional.Any;
        public void TriggerSpecialStateWithDuration(SpecialCommandType specialCommand, float duration) { }
    }
}

namespace BossMod.AI
{
    public enum AIMovementMode { None, Pathfinding, Full }

    public sealed class AIConfig : ConfigNode
    {
        public bool Enabled;
        public int FollowSlot;
        public AIMovementMode MovementMode = AIMovementMode.None;
        public bool ForbidMovement = true;
        public bool ForbidActions = true;
        public bool ManualTarget = true;
        public bool DisableObstacleMaps;
        public float MaxDistanceToTarget = 2.6f;
        public float PreferredDistance;
        public double MoveDelay;
        public Positional DesiredPositional = Positional.Any;
        public string? AIAutorotPresetName;
    }

    // AI mode removed: there is never an AI manager or behaviour running
    public sealed class AIManager
    {
        public static AIManager? Instance => null;
        public object? Beh => null;
        public static readonly (string, string)[] Commands = [];
    }
}

namespace BossMod.Autorotation.MiscAI
{
    // automatic "normal movement" module removed
    public sealed class NormalMovement
    {
        public static NormalMovement? Instance => null;
    }
}

namespace BossMod
{
    // auto-dismount tweak removed; action queue entries are never executed in this fork anyway
    public static class AutoDismountTweak
    {
        public static bool IsMountPreventingAction(WorldState ws, ActionID action) => false;
    }

    // movement override (which moved the character) removed. Kept: read-only access to the game's "legacy movement" setting
    // and the forced-movement direction, which some modules and the world-state sync read.
    public sealed unsafe class MovementOverride
    {
        public static readonly float* ForcedMovementDirection = (float*)Service.SigScanner.GetStaticAddressFromSig("F3 0F 11 0D ?? ?? ?? ?? 48 85 DB");
        public static MovementOverride Instance { get; } = new();
        public bool LegacyMode => Service.GameConfig.UiControl.TryGetUInt("MoveMode", out var mode) && mode == 1;
    }

    // upstream debug helper that injected fake aoes into the AI hints; practice mode replaces it
    public static class FakeAoeTest
    {
        public static void Apply(WorldState ws, Actor player, AIHints hints) { }
    }
}

namespace BossMod.Autorotation
{
    // limit break action ids, previously part of the deleted per-job rotation utilities
    public static class ClassPLDUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(PLD.AID.LastBastion); }
    public static class ClassWARUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(WAR.AID.LandWaker); }
    public static class ClassDRKUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(DRK.AID.DarkForce); }
    public static class ClassGNBUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(GNB.AID.GunmetalSoul); }
    public static class ClassWHMUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(WHM.AID.PulseOfLife); }
    public static class ClassSCHUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(SCH.AID.AngelFeathers); }
    public static class ClassASTUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(AST.AID.AstralStasis); }
    public static class ClassSGEUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(SGE.AID.TechneMakre); }
    public static class ClassMNKUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(MNK.AID.FinalHeaven); }
    public static class ClassDRGUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(DRG.AID.DragonsongDive); }
    public static class ClassNINUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(NIN.AID.Chimatsuri); }
    public static class ClassSAMUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(SAM.AID.DoomOfTheLiving); }
    public static class ClassRPRUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(RPR.AID.TheEnd); }
    public static class ClassVPRUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(VPR.AID.WorldSwallower); }
    public static class ClassBLMUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(BLM.AID.Meteor); }
    public static class ClassSMNUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(SMN.AID.Teraflare); }
    public static class ClassRDMUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(RDM.AID.VermilionScourge); }
    public static class ClassPCTUtility { public static readonly ActionID IDLimitBreak3 = ActionID.MakeSpell(PCT.AID.ChromaticFantasy); }
}
