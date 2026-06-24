using MouseTimer.Core;

namespace MouseTimer.App.UI;

/// <summary>
/// Оверлей выбора точки клика. В ОТЛИЧИЕ от оверлеев отсчёта/вспышки — НЕ сквозной:
/// он специально ловит клик мыши. Благодаря этому реальный клик попадает в наш оверлей
/// и НЕ доходит до приложения под ним (никаких побочных действий, как требует ТЗ).
///
/// Окно полупрозрачное (видно рабочий стол и окна), на весь виртуальный экран
/// (все мониторы). Esc — отмена. Координаты берём из <see cref="Control.MousePosition"/>
/// (физические пиксели экрана) — ровно то, что нужно для последующего SetCursorPos.
/// </summary>
internal sealed class CaptureOverlayForm : Form
{
    /// <summary>Выбранная точка или null, если отменили (Esc).</summary>
    public ClickPoint? Result { get; private set; }

    public CaptureOverlayForm()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = SystemInformation.VirtualScreen;
        ShowInTaskbar = false;
        TopMost = true;
        KeyPreview = true;
        DoubleBuffered = true;
        Cursor = Cursors.Cross;

        // Лёгкое затемнение: понятно, что включён режим выбора, но экран по-прежнему виден.
        BackColor = Color.Black;
        Opacity = 0.40;

        var hint = new Label
        {
            Dock = DockStyle.Top,
            Height = 90,
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 22f, FontStyle.Bold),
            Text = "Кликните в точку будущего клика.\nEsc — отмена.",
        };
        Controls.Add(hint);

        MouseDown += OnMouseDown;
        KeyDown += OnKeyDown;
    }

    private void OnMouseDown(object? sender, MouseEventArgs e)
    {
        // Берём абсолютную экранную позицию курсора (а не координаты внутри формы).
        var p = Control.MousePosition;
        Result = new ClickPoint(p.X, p.Y);
        DialogResult = DialogResult.OK;
        Close();
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            Result = null;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
