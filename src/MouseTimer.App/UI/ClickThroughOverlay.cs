namespace MouseTimer.App.UI;

/// <summary>
/// Базовый класс полноэкранных оверлеев, СКВОЗНЫХ для мыши (click-through).
///
/// Зачем сквозной: оверлеи отсчёта и «вспышки» показываются как раз тогда, когда мы
/// программно кликаем мышью. Если бы окно ловило мышь, наш синтетический клик попал бы
/// в сам оверлей, а не в целевое приложение. Флаг WS_EX_TRANSPARENT заставляет систему
/// «пропускать» клики сквозь окно к тому, что под ним.
///
/// Также окно не активируется и не ворует фокус (WS_EX_NOACTIVATE + ShowWithoutActivation),
/// чтобы не мешать активному приложению пользователя.
/// </summary>
internal class ClickThroughOverlay : Form
{
    protected ClickThroughOverlay()
    {
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        ControlBox = false;
        MinimizeBox = false;
        MaximizeBox = false;
        TopMost = true;
        Text = string.Empty;
    }

    /// <summary>Показывать окно, не активируя его (не забирать фокус у текущего приложения).</summary>
    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            const int WS_EX_LAYERED = 0x00080000;     // полупрозрачность (нужна вместе с Opacity)
            const int WS_EX_TRANSPARENT = 0x00000020; // мышь проходит сквозь окно
            const int WS_EX_TOOLWINDOW = 0x00000080;  // не показывать в Alt+Tab/панели задач
            const int WS_EX_NOACTIVATE = 0x08000000;  // окно не активируется при показе

            var cp = base.CreateParams;
            cp.ExStyle |= WS_EX_LAYERED | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE;
            return cp;
        }
    }
}
