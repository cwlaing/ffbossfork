using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
using CSActionType = FFXIVClientStructs.FFXIV.Client.Game.ActionType;

namespace BossMod;

// FORK: replaces upstream Framework/ActionManagerEx.cs (deleted).
// Upstream's version executes queued actions, turns the character, toggles auto-attacks, dismounts, blocks movement and
// rewrites animation locks / cooldowns. This version only OBSERVES: it reads cooldowns and cast state, and reports the
// player's own action requests and action effects to the world state. It never calls UseAction, never changes facing,
// and never writes to game memory.
public sealed unsafe class ActionManagerEx : IDisposable
{
    public ActionID CastSpell => new(ActionType.Spell, _inst->CastSpellId);
    public ActionID CastAction => new((ActionType)_inst->CastActionType, _inst->CastActionId);
    public float CastTimeRemaining => _inst->CastSpellId != 0 ? _inst->CastTimeTotal - _inst->CastTimeElapsed : 0;
    public float ComboTimeLeft => _inst->Combo.Timer;
    public uint ComboLastMove => _inst->Combo.Action;
    public ActionID QueuedAction => new((ActionType)_inst->QueuedActionType, _inst->QueuedActionId);
    public float EffectiveAnimationLock => _inst->AnimationLock + CastTimeRemaining;

    public Event<ClientActionRequest> ActionRequestExecuted = new();
    public Event<ulong, ActorCastEvent> ActionEffectReceived = new();

    public static ActionManagerEx? Instance;
    public readonly CastTracker CastTracker = new();

    private readonly ActionManager* _inst = ActionManager.Instance();
    private readonly HookAddress<ActionManager.Delegates.UseActionLocation> _useActionLocationHook;
    private readonly HookAddress<ActionEffectHandler.Delegates.Receive> _processPacketActionEffectHook;

    public ActionManagerEx()
    {
        Instance = this;
        Service.Log($"[AMEx] observe-only; ActionManager singleton address = 0x{(ulong)_inst:X}");
        _useActionLocationHook = new(ActionManager.Addresses.UseActionLocation, UseActionLocationDetour);
        _processPacketActionEffectHook = new(ActionEffectHandler.Addresses.Receive, ProcessPacketActionEffectDetour);
    }

    public void Dispose()
    {
        Instance = null;
        _processPacketActionEffectHook.Dispose();
        _useActionLocationHook.Dispose();
    }

    public void GetCooldown(ref Cooldown result, RecastDetail* data)
    {
        if (data->IsActive)
        {
            result.Elapsed = data->Elapsed;
            result.Total = data->Total;
        }
        else
        {
            result.Elapsed = result.Total = 0;
        }
    }

    public void GetCooldowns(Span<Cooldown> cooldowns)
    {
        // [0, 80) are in ActionManager
        var rg = _inst->GetRecastGroupDetail(0);
        var i = 0;
        for (; i < 80; ++i)
        {
            GetCooldown(ref cooldowns[i], rg++);
        }

        // 80, 81 are in DutyActionManager; [82,87) are in MassivePcContentDirector
        FillGroup(cooldowns, ref i, 80, 82);
        FillGroup(cooldowns, ref i, 82, 87);
    }

    private void FillGroup(Span<Cooldown> cooldowns, ref int i, int first, int end)
    {
        var rg = _inst->GetRecastGroupDetail(first);
        for (; i < end; ++i)
        {
            if (rg != null)
            {
                GetCooldown(ref cooldowns[i], rg++);
            }
            else
            {
                cooldowns[i] = default;
            }
        }
    }

    public float GCD()
    {
        var gcd = _inst->GetRecastGroupDetail(ActionDefinitions.GCDGroup);
        return gcd->Total - gcd->Elapsed;
    }

    public ClientState.DutyAction GetDutyAction(ushort slot)
    {
        var dm = DutyActionManager.GetInstanceIfReady();
        if (dm == null || !dm->ActionActive[0] || slot >= dm->NumValidSlots)
        {
            return default;
        }
        var (cur, max) = slot < 2 ? (dm->CurCharges[slot], dm->MaxCharges[slot]) : default;
        return new(new(ActionType.Spell, dm->ActionId[slot]), cur, max);
    }

    public void GetDutyActions(Span<ClientState.DutyAction> dest)
    {
        var len = dest.Length;
        for (var i = 0; i < len; ++i)
        {
            dest[i] = GetDutyAction((ushort)i);
        }
    }

    public ClientState.DutyAction[] GetDutyActions() => [GetDutyAction(0), GetDutyAction(1), GetDutyAction(2), GetDutyAction(3), GetDutyAction(4)];

    public uint GetAdjustedActionID(uint actionID) => _inst->GetAdjustedActionId(actionID);
    public uint GetSpellIdForAction(ActionID action) => ActionManager.GetSpellIdForAction((CSActionType)action.Type, action.ID);
    public int GetAdjustedCastTime(ActionID action, bool applyProcs = true, ActionManager.CastTimeProc* outOptProc = null)
        => ActionManager.GetAdjustedCastTime((CSActionType)action.Type, action.ID, applyProcs, outOptProc);
    public int GetAdjustedRecastTime(ActionID action, bool applyClassMechanics = true) => ActionManager.GetAdjustedRecastTime((CSActionType)action.Type, action.ID, applyClassMechanics);
    public bool IsRecastTimerActive(ActionID action) => _inst->IsRecastTimerActive((CSActionType)action.Type, action.ID);
    public int GetRecastGroup(ActionID action) => _inst->GetRecastGroup((int)action.Type, action.ID);

    // pass-through: the game handles the request exactly as it would without us; we only record that it happened
    private bool UseActionLocationDetour(ActionManager* self, CSActionType actionType, uint actionId, ulong targetId, Vector3* location, uint extraParam, byte a7)
    {
        var prevSeq = _inst->LastUsedActionSequence;
        var ret = _useActionLocationHook.Original(self, actionType, actionId, targetId, location, extraParam, a7);
        var currSeq = _inst->LastUsedActionSequence;
        if (currSeq != prevSeq)
        {
            RecordActionRequest(new((ActionType)actionType, actionId), currSeq, targetId, *location);
        }
        return ret;
    }

    private void ProcessPacketActionEffectDetour(uint casterID, Character* casterObj, Vector3* targetPos, ActionEffectHandler.Header* header, ActionEffectHandler.TargetEffects* effects, GameObjectId* targets)
    {
        var info = new ActorCastEvent(new((ActionType)header->ActionType, header->ActionId), header->AnimationTargetId, header->AnimationLock, header->NumTargets, *targetPos,
            header->GlobalSequence, header->SourceSequence, Network.PacketDecoder.IntToFloatAngle(header->RotationInt));
        var rawEffects = (ulong*)effects;
        for (var i = 0; i < header->NumTargets; ++i)
        {
            var targetEffects = new ActionEffects();
            for (var j = 0; j < ActionEffects.MaxCount; ++j)
            {
                targetEffects[j] = rawEffects[i * 8 + j];
            }
            info.Targets.Add(new(targets[i], targetEffects));
        }
        ActionEffectReceived.Fire(casterID, info);

        _processPacketActionEffectHook.Original(casterID, casterObj, targetPos, header, effects, targets);

        if (casterID == UIState.Instance()->PlayerState.EntityId && header->SourceSequence != 0)
        {
            CastTracker.OnEffect(header->SourceSequence);
        }
    }

    private void RecordActionRequest(ActionID action, uint seq, ulong targetID, Vector3 targetPos)
    {
        if (CastTimeRemaining > 0)
        {
            var playerObj = GameObjectManager.Instance()->Objects.IndexSorted[0].Value;
            CastTracker.OnCastStart(action, seq, playerObj != null ? new(playerObj->Position.X, playerObj->Position.Z) : default, CastTimeRemaining);
        }
        var recast = _inst->GetRecastGroupDetail(GetRecastGroup(action));
        var (castElapsed, castTotal) = _inst->CastSpellId != 0 ? (_inst->CastTimeElapsed, _inst->CastTimeTotal) : (0, 0);
        var (recastElapsed, recastTotal) = recast != null ? (recast->Elapsed, recast->Total) : (0, 0);
        ActionRequestExecuted.Fire(new(action, targetID, targetPos, seq, _inst->AnimationLock, castElapsed, castTotal, recastElapsed, recastTotal));
    }
}
