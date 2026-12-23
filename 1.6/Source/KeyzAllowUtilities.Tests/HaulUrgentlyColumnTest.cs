using JetBrains.Annotations;
using Xunit;

namespace KeyzAllowUtilities.Tests
{
    [TestSubject(typeof(Settings))]
    public class HaulUrgentlyColumnTest
    {
        [Theory]
        [InlineData(false, false, true)]
        [InlineData(false, true, false)]
        [InlineData(true, false, false)]
        [InlineData(true, true, false)]
        public void ColumnVisible_OnlyWhenEnabledAndNotHidden(bool disabled, bool hidden, bool expected)
        {
            var settings = new Settings { DisableHaulUrgently = disabled, HideHaulUrgentlyWorkType = hidden };
            Assert.Equal(expected, settings.HaulUrgentlyColumnVisible);
        }
    }
}
