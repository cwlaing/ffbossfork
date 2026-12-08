namespace BossMod.Fork;

// FORK: one row of the built-in callout list (FallbackCalloutTable.g.cs, made by tools/gen-fallback-callouts.js).
public enum FallbackTrigger : byte { Cast, HeadMarker, Ability }

// FillsGap: the audit (tools/audit-callouts.js) found that BossMod's own module for this fight misses this call or makes a
// different one, or it was checked by hand, so the entry also runs while that module is active.
// Delay: seconds after an ability before calling.
public readonly record struct FallbackCalloutEntry(ushort Zone, uint Id, FallbackTrigger Trigger, CalloutId Callout, bool OnlyMe, bool FillsGap = false, float Delay = 0);
