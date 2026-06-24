using MouseTimer.Core;
using Xunit;

namespace MouseTimer.Tests;

public class CountdownProgressTests
{
    [Theory]
    // total=3: «3» горит в [0,1), «2» в [1,2), «1» в [2,3)
    [InlineData(3.0, 0.0, 3)]
    [InlineData(3.0, 0.5, 3)]
    [InlineData(3.0, 0.999, 3)]
    [InlineData(3.0, 1.0, 2)]
    [InlineData(3.0, 1.5, 2)]
    [InlineData(3.0, 2.0, 1)]
    [InlineData(3.0, 2.5, 1)]
    [InlineData(3.0, 2.999, 1)]
    public void DisplayNumber_CountsDownByWholeSeconds(double total, double elapsed, int expected)
    {
        var p = CountdownProgress.At(total, elapsed);

        Assert.Equal(expected, p.DisplayNumber);
        Assert.False(p.IsElapsed);
    }

    [Theory]
    [InlineData(3.0, 3.0)]
    [InlineData(3.0, 3.5)]
    [InlineData(3.0, 100.0)]
    [InlineData(0.0, 0.0)]   // нулевой таймер — клик сразу
    public void IsElapsed_WhenTimeRanOut(double total, double elapsed)
    {
        var p = CountdownProgress.At(total, elapsed);

        Assert.True(p.IsElapsed);
        Assert.Equal(0, p.DisplayNumber);
        Assert.Equal(0.0, p.RemainingSeconds);
    }

    [Fact]
    public void Remaining_And_Fraction_AreComputed()
    {
        var p = CountdownProgress.At(4.0, 1.0);

        Assert.Equal(3.0, p.RemainingSeconds, precision: 9);
        Assert.Equal(0.25, p.Fraction, precision: 9);
    }

    [Theory]
    [InlineData(-1.0, 0.5)]   // отрицательная длительность
    [InlineData(3.0, -2.0)]   // отрицательное прошедшее время
    [InlineData(double.NaN, double.NaN)]
    public void HandlesGarbageInput_WithoutThrowing(double total, double elapsed)
    {
        var p = CountdownProgress.At(total, elapsed); // не должно бросать

        Assert.True(p.RemainingSeconds >= 0);
        Assert.InRange(p.Fraction, 0.0, 1.0);
    }
}
