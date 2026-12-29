#if NET10_0_OR_GREATER
using System.Collections.Generic;
using System.Linq;
using KeyzAllowUtilities.HarmonyPatches;
using RimWorld;
using Verse;

namespace KeyzAllowUtilities;

/// <summary>
/// Right-click bulk orders for the game's own Harvest, Chop wood and Cut plants tools, and for this
/// mod's Harvest grown and Chop grown wood, like Allow Tool. Marks through the designator itself,
/// so its own rules and warnings apply. 1.7 only.
/// </summary>
public static class BulkPlantDesignation
{
    /// <summary>Label keys for one tool. AllOnMap is null when the tool has no such option.</summary>
    private readonly record struct MenuKeys(string TypeOnScreen, string TypeOnMap, string AllOnMap);

    // Exact types only: the mod's own designators inherit from these, and must not gain the
    // "selected types" options. MapKeyFor adds the grown tools' map-wide option.
    // Cut has no "all on map" because it would destroy crops along with everything else.
    private static MenuKeys? KeysFor(Designator designator)
    {
        if (designator.GetType() == typeof(Designator_PlantsHarvest))
            return new MenuKeys("KAU_HarvestTypesOnScreen", "KAU_HarvestTypesOnMap", "KAU_HarvestEverythingOnMap");
        if (designator.GetType() == typeof(Designator_PlantsHarvestWood))
            return new MenuKeys("KAU_ChopTypesOnScreen", "KAU_ChopTypesOnMap", "KAU_ChopEverythingOnMap");
        if (designator.GetType() == typeof(Designator_PlantsCut))
            return new MenuKeys("KAU_CutTypesOnScreen", "KAU_CutTypesOnMap", null);
        return null;
    }

    /// <summary>
    /// Label key for the tool's "all on map" option, or null when it has none. Cut grown has none
    /// for the same reason as Cut.
    /// </summary>
    internal static string MapKeyFor(Designator designator) => designator switch
    {
        Designator_HarvestGrown => "KAU_HarvestGrownEverythingOnMap",
        Designator_HarvestGrownWood => "KAU_ChopGrownEverythingOnMap",
        _ => KeysFor(designator)?.AllOnMap,
    };

    public static bool HasMenu(Designator designator) => KeysFor(designator) != null;

    /// <summary>Options for the button shown on a selected plant.</summary>
    public static IEnumerable<FloatMenuOption> SelectedPlantOptions(Designator designator, Plant clicked)
    {
        if (KeysFor(designator) is not { } keys || clicked.Map == null) yield break;

        Map map = clicked.Map;
        HashSet<Def> types = Plant_Patches.MergeSelectionWithInstance(clicked).ToDefSet();
        yield return Option(keys.TypeOnScreen, designator, map.SelectablePlantsOnScreen(), types);
        yield return Option(keys.TypeOnMap, designator, PlantsOnMap(map), types);
        if (keys.AllOnMap != null)
            yield return Option(keys.AllOnMap, designator, PlantsOnMap(map), null);
    }

    /// <summary>Extra options for the tool in the Architect menu, where no plant is selected.</summary>
    public static IEnumerable<FloatMenuOption> ArchitectOptions(Designator designator)
    {
        if (MapKeyFor(designator) is not { } key || designator.Map == null) yield break;
        yield return Option(key, designator, PlantsOnMap(designator.Map), null);
    }

    /// <summary>
    /// True when a bulk order may mark this plant. Special trees (the ones the game warns about)
    /// are never marked in bulk. Wild grass follows its mod setting, unless the player picked
    /// that type by selecting it.
    /// </summary>
    internal static bool IsBulkTarget(Plant plant, HashSet<Def> onlyTypes)
    {
        if (plant?.def?.plant == null || plant.def.plant.warnIfMarkedForCut) return false;
        return onlyTypes?.Contains(plant.def) ?? !Plant_Patches.SkipAsWildGrass(plant);
    }

    private static IEnumerable<Plant> PlantsOnMap(Map map) =>
        map.listerThings.ThingsInGroup(ThingRequestGroup.Plant).OfType<Plant>();

    private static FloatMenuOption Option(
        string key, Designator designator, IEnumerable<Plant> plants, HashSet<Def> onlyTypes)
    {
        // Listed when the menu opens, so the number shown is the number that will be marked.
        List<Plant> targets = plants
            .Where(p => IsBulkTarget(p, onlyTypes))
            .NotFogged()
            .Where(p => designator.CanDesignateThing(p).Accepted)
            .ToList();

        return targets.Count == 0
            ? new FloatMenuOption(key.Translate("NoneLower".Translate()), null)
            : new FloatMenuOption(key.Translate(targets.Count), () => Designate(designator, targets));
    }

    private static void Designate(Designator designator, List<Plant> targets)
    {
        int count = 0;
        foreach (Plant plant in targets)
        {
            // The game keeps running while the menu is open, so check each plant again.
            if (!plant.Spawned || !designator.CanDesignateThing(plant).Accepted) continue;
            designator.DesignateThing(plant);
            count++;
        }
        if (count > 0) designator.Finalize(true);
        Plant_Patches.ReportDesignated(count);
    }
}
#endif
