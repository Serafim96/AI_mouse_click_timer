namespace MouseTimer.App.UI;

/// <summary>
/// Полноэкранный оверлей обратного отсчёта: затемняет основной экран и показывает
/// по центру крупную цифру (3, 2, 1). Размер цифры зависит от настройки масштаба
/// (<c>DigitScale</c>) — чтобы на 4K и любом разрешении цифры были нужного размера.
///
/// Окно сквозное для мыши (см. <see cref="ClickThroughOverlay"/>) и прячется
/// непосредственно перед программным кликом.
/// </summary>
internal sealed class CountdownOverlayForm : ClickThroughOverlay
{
    private readonly Label _label;

    public CountdownOverlayForm()
    {
        // Полупрозрачный тёмный фон — цифра гарантированно читается на любом экране.
        BackColor = Color.Black;
        Opacity = 0.65;

        _label = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        Controls.Add(_label);
    }

    /// <summary>
    /// Подготовить и показать оверлей на основном экране. Шрифт цифры строится ОДИН раз
    /// на весь отсчёт (а не на каждый тик) — иначе создавалось бы множество объектов Font.
    /// </summary>
    public void Begin(double digitScale)
    {
        Bounds = Screen.PrimaryScreen!.Bounds; // на случай смены разрешения между запусками

        var old = _label.Font;
        _label.Font = BuildDigitFont(digitScale);
        old?.Dispose();

        _label.Text = string.Empty;
        if (!Visible) Show();
    }

    /// <summary>Обновить показываемую цифру.</summary>
    public void SetNumber(int number) => _label.Text = number.ToString();

    /// <summary>Скрыть оверлей (вызывается перед кликом и по завершении/отмене).</summary>
    public void End()
    {
        if (Visible) Hide();
    }

    /// <summary>
    /// Размер шрифта цифры: базово ~1/7 высоты основного экрана, умноженной на масштаб.
    /// Ограничен снизу/сверху, чтобы не получить совсем мелкую или абсурдно крупную цифру.
    /// </summary>
    private static Font BuildDigitFont(double digitScale)
    {
        double heightPx = Screen.PrimaryScreen!.Bounds.Height;
        double sizePt = heightPx * 0.14 * digitScale;
        sizePt = Math.Clamp(sizePt, 24.0, 1200.0);
        return new Font("Segoe UI", (float)sizePt, FontStyle.Bold);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _label.Font?.Dispose();
        base.Dispose(disposing);
    }
}
