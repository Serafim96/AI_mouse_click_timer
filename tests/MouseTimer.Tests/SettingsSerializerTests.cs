using MouseTimer.Core;
using Xunit;

namespace MouseTimer.Tests;

public class SettingsSerializerTests
{
    [Fact]
    public void RoundTrip_PreservesAllValues()
    {
        var original = new AppSettings
        {
            Point = new ClickPoint(640, 480),
            TimerSeconds = 5,
            DigitScale = 2.5,
            Button = ClickButton.Right,
            SeriesCount = 4,
            SeriesIntervalSeconds = 1.5,
            SoundEnabled = false,
            FlashEnabled = false,
        };

        var restored = SettingsSerializer.FromJson(SettingsSerializer.ToJson(original));

        Assert.Equal(original.Point, restored.Point);
        Assert.Equal(original.TimerSeconds, restored.TimerSeconds);
        Assert.Equal(original.DigitScale, restored.DigitScale);
        Assert.Equal(original.Button, restored.Button);
        Assert.Equal(original.SeriesCount, restored.SeriesCount);
        Assert.Equal(original.SeriesIntervalSeconds, restored.SeriesIntervalSeconds);
        Assert.False(restored.SoundEnabled);
        Assert.False(restored.FlashEnabled);
    }

    [Fact]
    public void Enum_IsWrittenAsReadableString()
    {
        var json = SettingsSerializer.ToJson(new AppSettings { Button = ClickButton.Right });

        Assert.Contains("\"Right\"", json);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("{ this is not valid json ")]
    public void BadOrEmptyJson_ReturnsDefaults(string? json)
    {
        var s = SettingsSerializer.FromJson(json);

        Assert.Equal(3, s.TimerSeconds);   // значения по умолчанию
        Assert.Equal(1.0, s.DigitScale);
        Assert.True(s.IsValid);
    }

    [Fact]
    public void OutOfRangeValuesInJson_AreNormalized()
    {
        var s = SettingsSerializer.FromJson("{ \"TimerSeconds\": 99999, \"DigitScale\": -1 }");

        Assert.Equal(AppSettings.MaxTimerSeconds, s.TimerSeconds);
        Assert.Equal(AppSettings.MinDigitScale, s.DigitScale);
        Assert.True(s.IsValid);
    }

    [Fact]
    public void UnknownFields_AreIgnored()
    {
        var s = SettingsSerializer.FromJson("{ \"TimerSeconds\": 7, \"SomethingFromFuture\": 123 }");

        Assert.Equal(7, s.TimerSeconds);
    }

    [Fact]
    public void CaseInsensitiveKeys_AreAccepted()
    {
        var s = SettingsSerializer.FromJson("{ \"timerseconds\": 8 }");

        Assert.Equal(8, s.TimerSeconds);
    }
}
