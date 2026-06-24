using System.Diagnostics;
using System.Runtime.InteropServices;
using MouseTimer.Core;
using MouseTimer.App.Native;
using MouseTimer.App.UI;

namespace MouseTimer.App;

/// <summary>
/// Главное окно приложения и оркестратор всего сценария:
///   1) выбор точки клика (через <see cref="CaptureOverlayForm"/>);
///   2) настройка таймера, масштаба цифр, серии, звука/вспышки;
///   3) запуск: обратный отсчёт (оверлей) → программный клик(и) → звук + вспышка.
///
/// UI собран кодом (без .Designer.cs) намеренно — так весь интерфейс и его поведение
/// видны в одном файле и снабжены комментариями (важно для поддержки «через 10 лет»).
/// </summary>
public sealed class MainForm : Form
{
    // --- Win32: глобальный hotkey Esc для отмены отсчёта (работает, даже когда окно скрыто) ---
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private const int EscHotkeyId = 0x4D54;   // произвольный id ('MT')
    private const uint VkEscape = 0x1B;
    private const int WmHotkey = 0x0312;
    private bool _escHotkeyActive;

    // --- Состояние ---
    private AppSettings _settings = new();
    private CancellationTokenSource? _cts;     // не null, пока идёт отсчёт/серия

    // Оверлеи создаются один раз и переиспользуются.
    private readonly CountdownOverlayForm _countdown = new();
    private readonly FlashOverlayForm _flash = new();

    // --- Элементы интерфейса ---
    private readonly Label _lblPoint = new();
    private readonly Button _btnPickPoint = new();
    private readonly NumericUpDown _numSeconds = new();
    private readonly NumericUpDown _numScale = new();
    private readonly NumericUpDown _numSeriesCount = new();
    private readonly NumericUpDown _numInterval = new();
    private readonly CheckBox _chkSound = new();
    private readonly CheckBox _chkFlash = new();
    private readonly Button _btnStart = new();
    private readonly Label _lblStatus = new();

    public MainForm()
    {
        BuildUi();

        // Загружаем сохранённые настройки и переносим их в поля окна.
        _settings = SettingsFile.Load(ConfigPath());
        ApplySettingsToUi();

        FormClosed += OnClosed;
    }

    // ======================================================================
    //  Построение интерфейса
    // ======================================================================
    private void BuildUi()
    {
        Text = "Mouse Timer";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(384, 420);
        KeyPreview = true; // чтобы ловить Esc на уровне формы (запасной путь отмены)
        KeyDown += OnFormKeyDown;
        Font = new Font("Segoe UI", 9.5f);

        // Точка клика
        _lblPoint.SetBounds(16, 14, 352, 22);
        _lblPoint.Text = "Точка клика: не выбрана";

        _btnPickPoint.SetBounds(16, 40, 352, 34);
        _btnPickPoint.Text = "Указать точку клика мышью…";
        _btnPickPoint.Click += OnPickPointClick;

        // Таймер (сек) + быстрые пресеты 3 / 5 / 10
        AddLabel("Таймер до клика (сек):", 16, 92);
        ConfigureNumeric(_numSeconds, min: AppSettings.MinTimerSeconds, max: AppSettings.MaxTimerSeconds,
            decimals: 0, increment: 1m);
        _numSeconds.SetBounds(176, 88, 56, 26);
        AddPresetButton("3", 240, 87, 3);
        AddPresetButton("5", 282, 87, 5);
        AddPresetButton("10", 324, 87, 10);

        // Масштаб цифр отсчёта
        AddLabel("Масштаб цифр отсчёта:", 16, 128);
        ConfigureNumeric(_numScale, min: (decimal)AppSettings.MinDigitScale, max: (decimal)AppSettings.MaxDigitScale,
            decimals: 1, increment: 0.1m);
        _numScale.SetBounds(264, 124, 104, 26);

        // Серия
        AddLabel("Кликов подряд (серия):", 16, 162);
        ConfigureNumeric(_numSeriesCount, min: AppSettings.MinSeriesCount, max: AppSettings.MaxSeriesCount,
            decimals: 0, increment: 1m);
        _numSeriesCount.SetBounds(264, 158, 104, 26);

        AddLabel("Интервал серии (сек):", 16, 196);
        ConfigureNumeric(_numInterval, min: (decimal)AppSettings.MinSeriesInterval, max: (decimal)AppSettings.MaxSeriesInterval,
            decimals: 1, increment: 0.5m);
        _numInterval.SetBounds(264, 192, 104, 26);

        // Флажки
        _chkSound.SetBounds(16, 230, 200, 24);
        _chkSound.Text = "Звук при клике";
        _chkFlash.SetBounds(16, 256, 200, 24);
        _chkFlash.Text = "Вспышка при клике";

        // Старт
        _btnStart.SetBounds(16, 292, 352, 48);
        _btnStart.Text = "СТАРТ";
        _btnStart.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
        _btnStart.Click += OnStartOrCancelClick;

        // Статус и подсказка
        _lblStatus.SetBounds(16, 350, 352, 22);
        _lblStatus.ForeColor = Color.DimGray;
        _lblStatus.Text = "Готов к работе.";

        var hint = AddLabel("Во время отсчёта Esc — отмена.", 16, 380);
        hint.ForeColor = Color.DimGray;
        hint.AutoSize = true;

        Controls.AddRange(new Control[]
        {
            _lblPoint, _btnPickPoint, _numSeconds, _numScale, _numSeriesCount,
            _numInterval, _chkSound, _chkFlash, _btnStart, _lblStatus,
        });
    }

    private Label AddLabel(string text, int x, int y)
    {
        var lbl = new Label { AutoSize = true, Text = text };
        lbl.SetBounds(x, y, 0, 0);
        Controls.Add(lbl);
        return lbl;
    }

    private void AddPresetButton(string text, int x, int y, int seconds)
    {
        var b = new Button { Text = text };
        b.SetBounds(x, y, 38, 28);
        b.Click += (_, _) => _numSeconds.Value = seconds;
        Controls.Add(b);
    }

    private static void ConfigureNumeric(NumericUpDown n, decimal min, decimal max, int decimals, decimal increment)
    {
        n.Minimum = min;
        n.Maximum = max;
        n.DecimalPlaces = decimals;
        n.Increment = increment;
        n.TextAlign = HorizontalAlignment.Right;
    }

    // ======================================================================
    //  Настройки ↔ интерфейс
    // ======================================================================
    private static string ConfigPath()
    {
        // %AppData%\MouseTimer\config.json — корректное место для пользовательских настроек
        // (рядом с .exe в Program Files писать нельзя из-за прав доступа).
        var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "MouseTimer");
        return Path.Combine(dir, "config.json");
    }

    private void ApplySettingsToUi()
    {
        // Значения уже нормализованы при загрузке, поэтому укладываются в диапазоны контролов.
        _numSeconds.Value = _settings.TimerSeconds;
        _numScale.Value = (decimal)_settings.DigitScale;
        _numSeriesCount.Value = _settings.SeriesCount;
        _numInterval.Value = (decimal)_settings.SeriesIntervalSeconds;
        _chkSound.Checked = _settings.SoundEnabled;
        _chkFlash.Checked = _settings.FlashEnabled;
        UpdatePointLabel();
    }

    private void CollectSettingsFromUi()
    {
        _settings.TimerSeconds = (int)_numSeconds.Value;
        _settings.DigitScale = (double)_numScale.Value;
        _settings.SeriesCount = (int)_numSeriesCount.Value;
        _settings.SeriesIntervalSeconds = (double)_numInterval.Value;
        _settings.SoundEnabled = _chkSound.Checked;
        _settings.FlashEnabled = _chkFlash.Checked;
        _settings.Button = ClickButton.Left; // в этой версии всегда левая кнопка (как в ТЗ)
        // _settings.Point задаётся отдельно при выборе точки.
    }

    private void SaveSettings()
    {
        CollectSettingsFromUi();
        try
        {
            SettingsFile.Save(ConfigPath(), _settings);
        }
        catch
        {
            // Сохранение настроек не критично — не мешаем работе при ошибке записи.
        }
    }

    private void UpdatePointLabel()
    {
        _lblPoint.Text = _settings.Point is { } p
            ? $"Точка клика: X={p.X}, Y={p.Y}"
            : "Точка клика: не выбрана";
    }

    private void SetStatus(string text) => _lblStatus.Text = text;

    // ======================================================================
    //  Выбор точки
    // ======================================================================
    private void OnPickPointClick(object? sender, EventArgs e)
    {
        using var overlay = new CaptureOverlayForm();
        Hide(); // спрятать своё окно, чтобы пользователь видел экран и не ткнул в саму программу
        var dr = overlay.ShowDialog();
        Show();

        if (dr == DialogResult.OK && overlay.Result is { } pt)
        {
            _settings.Point = pt;
            UpdatePointLabel();
            SaveSettings();
            SetStatus("Точка сохранена.");
        }
        else
        {
            SetStatus("Выбор точки отменён.");
        }
    }

    // ======================================================================
    //  Запуск / отмена
    // ======================================================================
    private async void OnStartOrCancelClick(object? sender, EventArgs e)
    {
        // Если отсчёт уже идёт — эта же кнопка работает как «Отмена».
        if (_cts is not null)
        {
            _cts.Cancel();
            return;
        }

        CollectSettingsFromUi();

        if (_settings.Point is null)
        {
            SetStatus("Сначала укажите точку клика.");
            return;
        }
        var issues = _settings.Validate();
        if (issues.Count > 0)
        {
            SetStatus(issues[0]);
            return;
        }
        SaveSettings();

        _cts = new CancellationTokenSource();
        bool escRegistered = TryRegisterEscHotkey();
        // Прячем окно только если глобальная отмена по Esc точно доступна; иначе оставляем
        // окно с кнопкой «Отмена» на экране, чтобы прерывание было возможным.
        bool hideMainWindow = escRegistered;

        SetRunningUi(true);
        if (hideMainWindow) Hide();
        try
        {
            await RunCountdownThenClickAsync(_settings, _cts.Token);
            SetStatus("Готово.");
        }
        catch (OperationCanceledException)
        {
            SetStatus("Отменено.");
        }
        catch (Exception ex)
        {
            SetStatus("Ошибка: " + ex.Message);
        }
        finally
        {
            _countdown.End();
            if (escRegistered) UnregisterEscHotkey();
            if (hideMainWindow) Show();
            SetRunningUi(false);
            _cts.Dispose();
            _cts = null;
        }
    }

    private async Task RunCountdownThenClickAsync(AppSettings s, CancellationToken ct)
    {
        // --- Фаза обратного отсчёта ---
        _countdown.Begin(s.DigitScale);
        var sw = Stopwatch.StartNew();
        double total = s.TimerSeconds;
        while (true)
        {
            var progress = CountdownProgress.At(total, sw.Elapsed.TotalSeconds);
            if (progress.IsElapsed) break;
            _countdown.SetNumber(progress.DisplayNumber);
            await Task.Delay(40, ct); // частый тик → плавная смена цифр
        }

        // Убираем оверлей отсчёта ДО клика, иначе клик попал бы в него.
        _countdown.End();
        await Task.Delay(30, ct); // дать окну исчезнуть с экрана

        // --- Фаза кликов (серия) ---
        var offsets = SeriesPlan.ClickOffsets(s.SeriesCount, s.SeriesIntervalSeconds);
        var point = s.Point!.Value;
        var seriesSw = Stopwatch.StartNew();
        for (int i = 0; i < offsets.Count; i++)
        {
            double wait = offsets[i] - seriesSw.Elapsed.TotalSeconds;
            if (wait > 0) await Task.Delay(TimeSpan.FromSeconds(wait), ct);
            ct.ThrowIfCancellationRequested();

            MouseClicker.Click(point, s.Button);
            if (s.SoundEnabled) Sound.PlayClick();
            if (s.FlashEnabled) _flash.Flash();
        }
    }

    /// <summary>Переключение интерфейса между режимами «настройка» и «идёт отсчёт».</summary>
    private void SetRunningUi(bool running)
    {
        _btnPickPoint.Enabled = !running;
        _numSeconds.Enabled = !running;
        _numScale.Enabled = !running;
        _numSeriesCount.Enabled = !running;
        _numInterval.Enabled = !running;
        _chkSound.Enabled = !running;
        _chkFlash.Enabled = !running;
        _btnStart.Text = running ? "Отмена (Esc)" : "СТАРТ";
    }

    // ======================================================================
    //  Отмена по Esc
    // ======================================================================
    private bool TryRegisterEscHotkey()
    {
        _escHotkeyActive = RegisterHotKey(Handle, EscHotkeyId, 0, VkEscape);
        return _escHotkeyActive;
    }

    private void UnregisterEscHotkey()
    {
        if (_escHotkeyActive)
        {
            UnregisterHotKey(Handle, EscHotkeyId);
            _escHotkeyActive = false;
        }
    }

    protected override void WndProc(ref Message m)
    {
        // Глобальный Esc во время отсчёта/серии.
        if (m.Msg == WmHotkey && m.WParam.ToInt32() == EscHotkeyId)
            _cts?.Cancel();
        base.WndProc(ref m);
    }

    private void OnFormKeyDown(object? sender, KeyEventArgs e)
    {
        // Запасной путь: если окно видимо и в фокусе — Esc тоже отменяет.
        if (e.KeyCode == Keys.Escape) _cts?.Cancel();
    }

    // ======================================================================
    //  Завершение
    // ======================================================================
    private void OnClosed(object? sender, FormClosedEventArgs e)
    {
        _cts?.Cancel();
        UnregisterEscHotkey();
        SaveSettings();
        _countdown.Dispose();
        _flash.Dispose();
    }
}
