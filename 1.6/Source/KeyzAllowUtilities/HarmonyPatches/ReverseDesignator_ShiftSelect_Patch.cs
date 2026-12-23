#if NET10_0_OR_GREATER
using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace KeyzAllowUtilities.HarmonyPatches;

/// <summary>
/// Vanilla builds the Hunt, Tame, Mine, Deconstruct, Strip, Cancel (and similar) buttons on a
/// selected thing through Designator.CreateReverseDesignationGizmo. Shift-click on any of them
/// now picks up that designator for dragging; a normal click is unchanged. Harvest, Chop wood and
/// Cut plants also get a right-click menu of bulk orders. 1.7 only.
/// </summary>
[HarmonyPatch(typeof(Designator), nameof(Designator.CreateReverseDesignationGizmo))]
public static class ReverseDesignator_ShiftSelect_Patch
{
    private static readonly Lazy<string> ShiftTip = new(() => "KAU_ShiftClickTip".Translate());
    private static readonly Lazy<string> RightClickTip = new(() => "KAU_RightClickPlantsTip".Translate());

    [HarmonyPostfix]
    public static void Postfix(Designator __instance, Thing t, ref Command_Action __result)
    {
        if (__result?.action == null) return;
        Action original = __result.action;
        __result.action = () =>
        {
            if (ShiftSelect.TrySelect(__instance)) return;
            original();
        };
        __result.defaultDesc = __result.defaultDesc + "\n\n" + ShiftTip.Value;

        if (t is not Plant plant || __result.GetType() != typeof(Command_Action)
            || !BulkPlantDesignation.HasMenu(__instance)) return;
        __result.defaultDesc += "\n" + RightClickTip.Value;
        __result = Command_ActionWithMenu.From(
            __result, () => BulkPlantDesignation.SelectedPlantOptions(__instance, plant));
    }
}
#endif
