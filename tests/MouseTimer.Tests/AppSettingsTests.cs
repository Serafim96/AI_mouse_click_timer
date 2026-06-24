using MouseTimer.Core;
using Xunit;

namespace MouseTimer.Tests;

public class AppSettingsTests
{
    [Fact]
    public void Defaults_AreSensible()
    {
        var s = new AppSettings();

        Assert.Null(s.Point);
        Assert.Equal(3, s.TimerSeconds);
        Assert.Equal(1.0, s.DigitScale);
        Assert.Equal(ClickButton.Left, s.Button);
        Assert.Equal(1, s.SeriesCount);
        Assert.Equal(3.0, s.SeriesIntervalSeconds);
        Assert.True(s.SoundEnabled);
        Assert.True(s.FlashEnabled);
        Assert.True(s.IsValid);
    }

    [Fact]
    public void Normalize_ClampsValuesIntoRange()
    {
        var s = new AppSettings
        {
            TimerSeconds = 0,
            DigitScale = 99,
            SeriesCount = 0,
            SeriesIntervalSeconds = 0,
            Button = (ClickButton)42, // невалидное значение enum
        };

        s.Normalize();

        Assert.Equal(AppSettings.MinTimerSeconds, s.TimerSeconds);
        Assert.Equal(AppSettings.MaxDigitScale, s.DigitScale);
        Assert.Equal(AppSettings.MinSeriesCount, s.SeriesCount);
        Assert.Equal(AppSettings.MinSeriesInterval, s.SeriesIntervalSeconds);
        Assert.Equal(ClickButton.Left, s.Button);
        Assert.True(s.IsValid);
    }

    [Fact]
    public void Normalize_ReplacesNaNAndInfinity()
    {
        var s = new AppSettings
        {
            DigitScale = double.NaN,
            SeriesIntervalSeconds = double.PositiveInfinity,
        };

        s.Normalize();

        Assert.False(double.IsNaN(s.DigitScale));
        Assert.InRange(s.DigitScale, AppSettings.MinDigitScale, AppSettings.MaxDigitScale);
        Assert.InRange(s.SeriesIntervalSeconds, AppSettings.MinSeriesInterval, AppSettings.MaxSeriesInterval);
    }

    [Fact]
    public void Validate_ReportsEachOutOfRangeValue()
    {
        var s = new AppSettings
        {
            TimerSeconds = -5,
            DigitScale = 0,
            SeriesCount = 0,
            SeriesIntervalSeconds = 99999,
        };

        var issues = s.Validate();

        Assert.Equal(4, issues.Count);
        Assert.False(s.IsValid);
    }

    [Fact]
    public void Clone_IsIndependentCopy()
    {
        var s = new AppSettings { TimerSeconds = 7, Point = new ClickPoint(10, 20) };
        var copy = s.Clone();

        copy.TimerSeconds = 99;

        Assert.Equal(7, s.TimerSeconds);          // оригинал не изменился
        Assert.Equal(new ClickPoint(10, 20), copy.Point);
    }
}
