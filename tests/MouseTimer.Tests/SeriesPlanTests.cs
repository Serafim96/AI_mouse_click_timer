using MouseTimer.Core;
using Xunit;

namespace MouseTimer.Tests;

public class SeriesPlanTests
{
    [Fact]
    public void SingleClick_HasOneZeroOffset()
    {
        var offsets = SeriesPlan.ClickOffsets(count: 1, intervalSeconds: 5);

        Assert.Equal(new[] { 0.0 }, offsets);
    }

    [Fact]
    public void MultipleClicks_AreEvenlySpaced()
    {
        var offsets = SeriesPlan.ClickOffsets(count: 3, intervalSeconds: 2);

        Assert.Equal(new[] { 0.0, 2.0, 4.0 }, offsets);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void CountBelowOne_FallsBackToSingleClick(int count)
    {
        var offsets = SeriesPlan.ClickOffsets(count, intervalSeconds: 2);

        Assert.Single(offsets);
        Assert.Equal(0.0, offsets[0]);
    }

    [Fact]
    public void NegativeOrNaNInterval_IsTreatedAsZero()
    {
        var offsets = SeriesPlan.ClickOffsets(count: 3, intervalSeconds: double.NaN);

        Assert.Equal(new[] { 0.0, 0.0, 0.0 }, offsets);
    }
}
