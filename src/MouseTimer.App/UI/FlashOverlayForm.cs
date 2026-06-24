namespace MouseTimer.App.UI;

/// <summary>
/// «Вспышка» как у фотоаппарата: на весь рабочий стол кратко вспыхивает белый экран
/// с плавным появлением и затуханием. Визуально подтверждает момент клика — пользователь
/// понимает, что можно расслабиться.
///
/// Окно сквозное для мыши, поэтому клики серии спокойно проходят сквозь него.
/// Анимация — на собственном таймере, метод <see cref="Flash"/> не блокирует вызывающий код.
/// </summary>
internal sealed class FlashOverlayForm : ClickThroughOverlay
{
    private readonly System.Windows.Forms.Timer _timer;
    private bool _rising;

    private const double Peak = 0.85;  // максимальная непрозрачность вспышки
    private const double Step = 0.10;  // шаг изменения непрозрачности за тик

    public FlashOverlayForm()
    {
        BackColor = Color.White;
        Opacity = 0;

        _timer = new System.Windows.Forms.Timer { Interval = 15 };
        _timer.Tick += OnTick;
    }

    /// <summary>Запустить вспышку. Можно вызывать повторно (для серии кликов).</summary>
    public void Flash()
    {
        Bounds = SystemInformation.VirtualScreen; // покрыть все мониторы
        Opacity = 0;
        _rising = true;
        if (!Visible) Show();
        _timer.Stop();
        _timer.Start();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (_rising)
        {
            Opacity += Step;
            if (Opacity >= Peak) { Opacity = Peak; _rising = false; }
        }
        else
        {
            Opacity -= Step;
            if (Opacity <= 0)
            {
                Opacity = 0;
                _timer.Stop();
                Hide();
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer.Dispose();
        base.Dispose(disposing);
    }
}
