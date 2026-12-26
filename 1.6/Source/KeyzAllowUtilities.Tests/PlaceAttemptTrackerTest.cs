using JetBrains.Annotations;
using KeyzAllowUtilities.HarmonyPatches;
using Xunit;

namespace KeyzAllowUtilities.Tests
{
    [TestSubject(typeof(PlaceAttemptTracker))]
    public class PlaceAttemptTrackerTest
    {
        private const int Tick = 100;
        private const int ThingId = 7;
        private const int Stack = 75;

        private static PlaceAttemptTracker WithAttempts(int count)
        {
            var tracker = new PlaceAttemptTracker();
            for (int i = 0; i < count; i++) tracker.RecordAttempt(Tick, ThingId, Stack);
            return tracker;
        }

        [Fact]
        public void NewTracker_IsNotStuck() =>
            Assert.False(new PlaceAttemptTracker().IsStuck(Tick, ThingId, Stack));

        [Fact]
        public void BelowLimit_IsNotStuck() =>
            Assert.False(WithAttempts(PlaceAttemptTracker.MaxAttempts - 1).IsStuck(Tick, ThingId, Stack));

        [Fact]
        public void AtLimit_IsStuck() =>
            Assert.True(WithAttempts(PlaceAttemptTracker.MaxAttempts).IsStuck(Tick, ThingId, Stack));

        [Theory]
        [InlineData(Tick + 1, ThingId, Stack)]
        [InlineData(Tick, ThingId + 1, Stack)]
        [InlineData(Tick, ThingId, Stack - 1)]
        public void AtLimit_WhenAnythingChanged_IsNotStuckAndCountRestarts(int tick, int thingId, int stack)
        {
            PlaceAttemptTracker tracker = WithAttempts(PlaceAttemptTracker.MaxAttempts);
            Assert.False(tracker.IsStuck(tick, thingId, stack));

            tracker.RecordAttempt(tick, thingId, stack);
            Assert.False(tracker.IsStuck(tick, thingId, stack));
        }
    }
}
