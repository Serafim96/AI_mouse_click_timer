// MouseTimer.App — приложение (WinForms, net8.0-windows).
//
// Слои проекта:
//   - MouseTimer.Core    — чистая логика (отдельный проект, тестируется xUnit);
//   - этот проект (App)   — UI и весь Win32-интероп: низкоуровневый хук мыши
//                           (захват точки + подавление реального клика), инжекция
//                           клика (SendInput), звук (winmm/Beep), полноэкранная
//                           «вспышка», экранный отсчёт 3-2-1 с настраиваемым масштабом.
//
namespace MouseTimer.App;

static class Program
{
    /// <summary>Точка входа приложения.</summary>
    [STAThread]
    static void Main()
    {
        // Инициализация WinForms (в т.ч. High-DPI Per-Monitor V2 из настроек проекта — для 4K).
        // См. https://aka.ms/applicationconfiguration
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}