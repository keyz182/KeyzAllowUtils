using HarmonyLib;
using Verse;
using Verse.AI;

namespace KeyzAllowUtilities.HarmonyPatches;

[HarmonyPatch(typeof(Toils_Haul))]
public static class Toils_Haul_Patch
{
    [HarmonyPatch(nameof(Toils_Haul.PlaceHauledThingInCell))]
    [HarmonyPostfix]
    public static void PlaceHauledThingInCell(Toil __result) => ClearHaulUrgentlyOnStart(__result);

    [HarmonyPatch(nameof(Toils_Haul.PlaceCarriedThingInCellFacing))]
    [HarmonyPostfix]
    public static void PlaceCarriedThingInCellFacing(Toil __result) => ClearHaulUrgentlyOnStart(__result);

    [HarmonyPatch(nameof(Toils_Haul.DepositHauledThingInContainer))]
    [HarmonyPostfix]
    public static void DepositHauledThingInContainer(Toil __result) => ClearHaulUrgentlyOnStart(__result);

    // A pre-init action rather than a wrapped initAction: it runs at the same point, but returns
    // before the vanilla action starts, so this mod is not on the stack while vanilla changes toils.
    private static void ClearHaulUrgentlyOnStart(Toil toil)
    {
        if ((KeyzAllowUtilitiesMod.settings?.DisableHaulUrgently ?? true) || toil == null) return;
        toil.AddPreInitAction(delegate
        {
            Thing carriedThing = toil.actor?.carryTracker?.CarriedThing;
            if (carriedThing == null) return;
            toil.actor.Map?.designationManager?.TryRemoveDesignationOn(carriedThing, KeyzAllowUtilitesDefOf.KAU_HaulUrgentlyDesignation);
        });
    }
}
