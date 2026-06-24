using System.Runtime.InteropServices;

namespace MouseTimer.App.Native;

/// <summary>
/// Звуковой сигнал в момент клика.
///
/// Основной путь — системный звук «Asterisk» через <c>winmm.PlaySound</c>: он
/// воспроизводится через устройство вывода по умолчанию и асинхронно (не блокирует
/// поток интерфейса). Если по какой-то причине не вышло — запасной короткий тон
/// через <c>Beep</c> (в фоновом потоке, т.к. Beep синхронный).
///
/// Звук не критичен для работы: при любой ошибке мы тихо продолжаем — визуальная
/// «вспышка» в любом случае подтвердит клик.
/// </summary>
internal static class Sound
{
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PlaySound(string? pszSound, IntPtr hmod, uint fdwSound);

    [DllImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool Beep(uint dwFreq, uint dwDuration);

    private const uint SND_ASYNC = 0x0001;      // не ждать окончания воспроизведения
    private const uint SND_NODEFAULT = 0x0002;  // не подставлять звук по умолчанию, если алиас не найден
    private const uint SND_ALIAS = 0x00010000;  // pszSound — имя системного звука

    /// <summary>Проиграть сигнал подтверждения клика. Никогда не бросает исключений.</summary>
    public static void PlayClick()
    {
        try
        {
            if (PlaySound("SystemAsterisk", IntPtr.Zero, SND_ALIAS | SND_ASYNC | SND_NODEFAULT))
                return;
        }
        catch
        {
            // переходим к запасному варианту ниже
        }

        // Запасной вариант: короткий тон. Beep синхронный — уводим в фон, чтобы не
        // подвешивать UI, и глушим любые ошибки (звук не обязателен).
        try
        {
            Task.Run(() =>
            {
                try { Beep(1000, 150); } catch { /* игнорируем */ }
            });
        }
        catch
        {
            // совсем ничего не вышло — молча продолжаем
        }
    }
}
