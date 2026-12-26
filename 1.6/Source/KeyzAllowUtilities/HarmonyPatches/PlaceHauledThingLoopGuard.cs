using HarmonyLib;
using Verse;
using Verse.AI;

namespace KeyzAllowUtilities.HarmonyPatches;

/// <summary>
/// Stops a vanilla stack overflow (issue #36). When a carried ingredient cannot be placed, the toil
/// jumps back to the toil that picks a cell. If every cell is full, that picks the same cell again,
/// and the two toils start each other until the stack runs out.
/// Not tied to any setting: ending a job changes game state, and settings can differ between
/// Multiplayer clients.
/// </summary>
[HarmonyPatch(typeof(Toils_Haul), nameof(Toils_Haul.PlaceHauledThingInCell))]
public static class PlaceHauledThingLoopGuard
{
    [HarmonyPostfix]
    public static void Postfix(Toil __result, TargetIndex cellInd)
    {
        if (__result == null) return;
        Toil toil = __result;
        PlaceAttemptTracker tracker = new();

        toil.AddPreInitAction(delegate
        {
            Thing carried = toil.actor?.carryTracker?.CarriedThing;
            if (carried == null) return;
            tracker.RecordAttempt(Find.TickManager.TicksGame, carried.thingIDNumber, carried.stackCount);
        });

        // Vanilla checks end conditions before it starts a toil, so the job ends before the next attempt.
        // Errored makes the pawn wait 250 ticks, which stops it taking the same job straight away.
        toil.AddEndCondition(delegate
        {
            Thing carried = toil.actor?.carryTracker?.CarriedThing;
            if (carried == null || !tracker.IsStuck(Find.TickManager.TicksGame, carried.thingIDNumber, carried.stackCount))
                return JobCondition.Ongoing;

            Job job = toil.actor.CurJob;
            Log.WarningOnce(
                $"[KeyzAllowUtilities] {toil.actor} could not place {carried} at {job?.GetTarget(cellInd)} after {PlaceAttemptTracker.MaxAttempts} tries in one tick. Ended job {job} to prevent a crash. The cells around the target are probably full.",
                toil.actor.thingIDNumber ^ 0x4B415536);
            return JobCondition.Errored;
        });
    }
}

/// <summary>Counts attempts to place the same stack in the same tick with nothing placed.</summary>
internal sealed class PlaceAttemptTracker
{
    internal const int MaxAttempts = 10;

    private int tick = -1;
    private int thingId = -1;
    private int stackCount = -1;
    private int attempts;

    internal void RecordAttempt(int currentTick, int currentThingId, int currentStackCount)
    {
        if (!Matches(currentTick, currentThingId, currentStackCount))
        {
            tick = currentTick;
            thingId = currentThingId;
            stackCount = currentStackCount;
            attempts = 0;
        }

        attempts++;
    }

    internal bool IsStuck(int currentTick, int currentThingId, int currentStackCount) =>
        attempts >= MaxAttempts && Matches(currentTick, currentThingId, currentStackCount);

    private bool Matches(int currentTick, int currentThingId, int currentStackCount) =>
        tick == currentTick && thingId == currentThingId && stackCount == currentStackCount;
}
