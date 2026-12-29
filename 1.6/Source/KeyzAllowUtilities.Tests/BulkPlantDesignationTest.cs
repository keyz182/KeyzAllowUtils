using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using RimWorld;
using Verse;
using Xunit;

namespace KeyzAllowUtilities.Tests
{
    [TestSubject(typeof(BulkPlantDesignation))]
    [Collection("ModSettings")] // shares the static KeyzAllowUtilitiesMod.settings, so must not run in parallel
    public class BulkPlantDesignationTest
    {
        // Constructors are skipped for the same reason as in WildGrassTest.
        private static int _hash = 50000;

        private static Plant MakePlant(string defName, bool special = false)
        {
            var props = (PlantProperties)RuntimeHelpers.GetUninitializedObject(typeof(PlantProperties));
            props.warnIfMarkedForCut = special;
            var def = (ThingDef)RuntimeHelpers.GetUninitializedObject(typeof(ThingDef));
            def.defName = defName;
            def.defNameHash = Interlocked.Increment(ref _hash);
            def.plant = props;
            return new Plant { def = def };
        }

        public BulkPlantDesignationTest() =>
            KeyzAllowUtilitiesMod.settings = new Settings { HarvestWildGrass = false };

        [Fact]
        public void NoTypeFilter_AcceptsOrdinaryPlant() =>
            Assert.True(BulkPlantDesignation.IsBulkTarget(MakePlant("Plant_Berry"), null));

        [Fact]
        public void NoTypeFilter_SkipsWildGrass() =>
            Assert.False(BulkPlantDesignation.IsBulkTarget(MakePlant("Plant_Grass"), null));

        [Fact]
        public void TypeFilter_AcceptsWildGrassThePlayerSelected()
        {
            Plant grass = MakePlant("Plant_Grass");
            Assert.True(BulkPlantDesignation.IsBulkTarget(grass, new HashSet<Def> { grass.def }));
        }

        [Fact]
        public void TypeFilter_RejectsOtherTypes()
        {
            Plant berry = MakePlant("Plant_Berry");
            Plant healroot = MakePlant("Plant_Healroot");
            Assert.False(BulkPlantDesignation.IsBulkTarget(berry, new HashSet<Def> { healroot.def }));
        }

        [Fact]
        public void SpecialTree_IsNeverMarkedInBulk()
        {
            Plant anima = MakePlant("Plant_TreeAnima", special: true);
            Assert.False(BulkPlantDesignation.IsBulkTarget(anima, null));
            Assert.False(BulkPlantDesignation.IsBulkTarget(anima, new HashSet<Def> { anima.def }));
        }

        [Fact]
        public void NullPlant_IsRejected() =>
            Assert.False(BulkPlantDesignation.IsBulkTarget(null, null));

        [Theory]
        [InlineData(typeof(Designator_HarvestGrown), "KAU_HarvestGrownEverythingOnMap")]
        [InlineData(typeof(Designator_HarvestGrownWood), "KAU_ChopGrownEverythingOnMap")]
        [InlineData(typeof(Designator_PlantsHarvest), "KAU_HarvestEverythingOnMap")]
        [InlineData(typeof(Designator_PlantsHarvestWood), "KAU_ChopEverythingOnMap")]
        [InlineData(typeof(Designator_PlantsCut), null)]
        [InlineData(typeof(Designator_CutGrown), null)]
        public void MapKeyFor_OffersMapOrderOnlyWhereSafe(Type tool, string expected)
        {
            var designator = (Designator)RuntimeHelpers.GetUninitializedObject(tool);
            Assert.Equal(expected, BulkPlantDesignation.MapKeyFor(designator));
        }

        // The grown tools must not count as vanilla ones, or they would also gain the
        // "selected types" menu meant for the game's own buttons.
        [Theory]
        [InlineData(typeof(Designator_HarvestGrown))]
        [InlineData(typeof(Designator_HarvestGrownWood))]
        public void HasMenu_IsFalseForGrownTools(Type tool) =>
            Assert.False(BulkPlantDesignation.HasMenu((Designator)RuntimeHelpers.GetUninitializedObject(tool)));
    }
}
