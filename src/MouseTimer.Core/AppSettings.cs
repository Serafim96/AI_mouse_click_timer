namespace MouseTimer.Core;

/// <summary>
/// Пользовательские настройки приложения, сохраняемые между запусками (в config.json).
/// Класс намеренно простой (POCO с get/set) — так его удобно сериализовать в JSON и
/// связывать с элементами окна. Значения по умолчанию заданы прямо в свойствах.
///
/// Допустимые диапазоны вынесены в константы и применяются методами:
///   - <see cref="Normalize"/> — мягкая коррекция к границам (после загрузки из файла);
///   - <see cref="Validate"/>  — список понятных человеку проблем (для подсказок в UI).
/// </summary>
public sealed class AppSettings
{
    // --- Границы допустимых значений ---
    public const int MinTimerSeconds = 1;
    public const int MaxTimerSeconds = 3600;     // 1 час — заведомо с запасом
    public const double MinDigitScale = 0.2;     // мельче делать смысла нет
    public const double MaxDigitScale = 10.0;    // запас под 4K/8K и слабое зрение
    public const int MinSeriesCount = 1;
    public const int MaxSeriesCount = 100;
    public const double MinSeriesInterval = 0.1;
    public const double MaxSeriesInterval = 3600.0;

    /// <summary>Последняя выбранная точка клика. null — ещё не выбрана.</summary>
    public ClickPoint? Point { get; set; }

    /// <summary>Задержка таймера до клика, секунды. По умолчанию 3.</summary>
    public int TimerSeconds { get; set; } = 3;

    /// <summary>
    /// Масштаб цифр экранного отсчёта (множитель). 1.0 — базовый размер.
    /// Нужен, чтобы цифры оставались крупными на 4K и любом другом разрешении.
    /// </summary>
    public double DigitScale { get; set; } = 1.0;

    /// <summary>Кнопка мыши для клика. По умолчанию левая.</summary>
    public ClickButton Button { get; set; } = ClickButton.Left;

    /// <summary>Сколько кликов сделать подряд (режим серии). 1 — обычный одиночный клик.</summary>
    public int SeriesCount { get; set; } = 1;

    /// <summary>Интервал между кликами в серии, секунды.</summary>
    public double SeriesIntervalSeconds { get; set; } = 3.0;

    /// <summary>Звуковой сигнал в момент клика.</summary>
    public bool SoundEnabled { get; set; } = true;

    /// <summary>Визуальная «вспышка» в момент клика.</summary>
    public bool FlashEnabled { get; set; } = true;

    /// <summary>
    /// Мягко корректирует значения к допустимым диапазонам (без исключений).
    /// Вызывается после загрузки из файла — чтобы битый или вручную исправленный config
    /// не ломал приложение. NaN/Infinity (например, из повреждённого JSON) заменяются
    /// значениями по умолчанию ДО клампинга, иначе Math.Clamp вернул бы NaN.
    /// </summary>
    public void Normalize()
    {
        if (double.IsNaN(DigitScale) || double.IsInfinity(DigitScale)) DigitScale = 1.0;
        if (double.IsNaN(SeriesIntervalSeconds) || double.IsInfinity(SeriesIntervalSeconds)) SeriesIntervalSeconds = 3.0;

        TimerSeconds = Math.Clamp(TimerSeconds, MinTimerSeconds, MaxTimerSeconds);
        DigitScale = Math.Clamp(DigitScale, MinDigitScale, MaxDigitScale);
        SeriesCount = Math.Clamp(SeriesCount, MinSeriesCount, MaxSeriesCount);
        SeriesIntervalSeconds = Math.Clamp(SeriesIntervalSeconds, MinSeriesInterval, MaxSeriesInterval);

        if (!Enum.IsDefined(Button)) Button = ClickButton.Left;
    }

    /// <summary>
    /// Возвращает список проблем (пустой — значит всё в порядке). В отличие от
    /// <see cref="Normalize"/>, ничего не меняет — нужен, чтобы показать пользователю,
    /// что именно он ввёл неверно.
    /// </summary>
    public IReadOnlyList<string> Validate()
    {
        var issues = new List<string>();
        if (TimerSeconds < MinTimerSeconds || TimerSeconds > MaxTimerSeconds)
            issues.Add($"Таймер должен быть от {MinTimerSeconds} до {MaxTimerSeconds} с.");
        if (double.IsNaN(DigitScale) || DigitScale < MinDigitScale || DigitScale > MaxDigitScale)
            issues.Add($"Масштаб цифр должен быть от {MinDigitScale} до {MaxDigitScale}.");
        if (SeriesCount < MinSeriesCount || SeriesCount > MaxSeriesCount)
            issues.Add($"Число кликов в серии — от {MinSeriesCount} до {MaxSeriesCount}.");
        if (double.IsNaN(SeriesIntervalSeconds) || SeriesIntervalSeconds < MinSeriesInterval || SeriesIntervalSeconds > MaxSeriesInterval)
            issues.Add($"Интервал серии — от {MinSeriesInterval} до {MaxSeriesInterval} с.");
        return issues;
    }

    /// <summary>true, если все значения в допустимых рамках.</summary>
    public bool IsValid => Validate().Count == 0;

    /// <summary>Глубокая копия (чтобы UI редактировал черновик, не трогая сохранённое).</summary>
    public AppSettings Clone() => (AppSettings)MemberwiseClone();
}
