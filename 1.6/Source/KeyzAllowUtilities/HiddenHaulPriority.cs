#if NET10_0_OR_GREATER
using System.Linq;
using RimWorld;
using Verse;

namespace KeyzAllowUtilities;

/// <summary>
/// While the Haul+ column is hidden, players cannot see or fix a colonist whose Haul+ is off, so
/// every colonist is set to the default priority, as Allow Tool did. Mechs never had a column and
/// are left alone. 1.7 only.
/// </summary>
public static class HiddenHaulPriority
{
    public static void Apply()
    {
        Settings settings = KeyzAllowUtilitiesMod.settings;
        if (settings.DisableHaulUrgently || !settings.HideHaulUrgentlyWorkType) return;
        if (Current.Game == null) return;

        // Settings are per client in Multiplayer, so changing priorities here would desync.
        if (Settings.SuppressDesignationPurge()) return;

        WorkTypeDef urgentHaul = KeyzAllowUtilitesDefOf.KAU_UrgentHaul;
        if (urgentHaul == null) return;

        foreach (Pawn pawn in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_Colonists.ToList())
        {
            if (pawn.workSettings is not { EverWork: true } || pawn.WorkTypeIsDisabled(urgentHaul)) continue;
            pawn.workSettings.SetPriority(urgentHaul, Pawn_WorkSettings.DefaultPriority);
        }
    }
}
#endif
