using MouseTimer.Core;
using Xunit;

namespace MouseTimer.Tests;

public class SettingsFileTests
{
    [Fact]
    public void SaveThenLoad_RoundTripsThroughDisk()
    {
        // Используем временный каталог, чтобы тест не зависел от рабочей папки и был чистым.
        var dir = Path.Combine(Path.GetTempPath(), "MouseTimerTests_" + Guid.NewGuid().ToString("N"));
        var path = Path.Combine(dir, "config.json");
        try
        {
            var settings = new AppSettings { TimerSeconds = 10, DigitScale = 3.0, Point = new ClickPoint(1, 2) };

            SettingsFile.Save(path, settings);
            Assert.True(File.Exists(path));

            var loaded = SettingsFile.Load(path);
            Assert.Equal(10, loaded.TimerSeconds);
            Assert.Equal(3.0, loaded.DigitScale);
            Assert.Equal(new ClickPoint(1, 2), loaded.Point);
        }
        finally
        {
            if (Directory.Exists(dir)) Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Load_MissingFile_ReturnsDefaults()
    {
        var path = Path.Combine(Path.GetTempPath(), "MouseTimer_missing_" + Guid.NewGuid().ToString("N"), "config.json");

        var loaded = SettingsFile.Load(path);

        Assert.Equal(3, loaded.TimerSeconds);
        Assert.True(loaded.IsValid);
    }
}
