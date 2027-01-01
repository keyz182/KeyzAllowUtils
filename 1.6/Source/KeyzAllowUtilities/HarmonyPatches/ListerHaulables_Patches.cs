using HarmonyLib;
using RimWorld;
using Verse;

namespace KeyzAllowUtilities.HarmonyPatches;

/// <summary>
/// Lists urgent chunks as haulable, so hauling mods that search <see cref="ListerHaulables"/>
/// (Pick Up And Haul) find them.
///
/// Vanilla only lists things that are not always haulable (chunks) while they carry the vanilla
/// Haul designation. Haul Urgently does not add that designation (issue #24), so a pawn hauling
/// one urgent chunk could not see the others.
///
/// Not tied to any setting: the list is game state, and settings can differ between Multiplayer
/// clients.
/// </summary>
[HarmonyPatch(typeof(ListerHaulables), "ShouldBeHaulable")]
public static class ListerHaulables_ShouldBeHaulable_Patch
{
    [HarmonyPostfix]
    public static void Postfix(Thing t, Map ___map, ref bool __result)
    {
        // Only the missing Haul designation is overridden. Always-haulable things never need one.
        if (__result || t.def.alwaysHaulable || !t.def.EverHaulable) return;
        if (___map.designationManager.DesignationOn(t, KeyzAllowUtilitesDefOf.KAU_HaulUrgentlyDesignation) == null) return;

        // Vanilla may have stopped before its remaining checks, so repeat them.
        __result = !t.IsForbidden(Faction.OfPlayer)
                   && !t.IsInValidBestStorage()
                   && t.ParentHolder is not IHaulSource { HaulSourceEnabled: false };
    }
}

/// <summary>Updates the haulables list when a Haul Urgently designation is added or removed.</summary>
[HarmonyPatch(typeof(DesignationManager))]
public static class DesignationManager_HaulUrgently_Patch
{
    [HarmonyPatch(nameof(DesignationManager.AddDesignation))]
    [HarmonyPostfix]
    public static void AddDesignation_Postfix(DesignationManager __instance, Designation newDes)
    {
        if (IsOnSpawnedThing(__instance, newDes))
            __instance.map.listerHaulables.HaulDesignationAdded(newDes.target.Thing);
    }

    // Checks the thing again instead of dropping it: always-haulable items, and chunks that also
    // carry the vanilla Haul designation, must stay listed (issue #24).
    [HarmonyPatch(nameof(DesignationManager.RemoveDesignation))]
    [HarmonyPostfix]
    public static void RemoveDesignation_Postfix(DesignationManager __instance, Designation des)
    {
        if (IsOnSpawnedThing(__instance, des))
            __instance.map.listerHaulables.RecalcAllInCell(des.target.Thing.Position);
    }

    private static bool IsOnSpawnedThing(DesignationManager manager, Designation des) =>
        des.def == KeyzAllowUtilitesDefOf.KAU_HaulUrgentlyDesignation
        && des.target.Thing is { Spawned: true } thing
        && thing.Map == manager.map;
}
