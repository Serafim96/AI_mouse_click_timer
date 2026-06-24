using Xunit;

namespace MouseTimer.Tests;

// Дымовой тест-заглушка: подтверждает, что тест-проект собирается, видит xUnit
// и ссылается на MouseTimer.Core. Реальные тесты на логику Core появятся после
// команды «старт».
public class ScaffoldSmokeTest
{
    [Fact]
    public void Scaffold_Builds_And_TestRunner_Works()
    {
        Assert.True(true);
    }
}
